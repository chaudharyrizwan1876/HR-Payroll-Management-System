using Microsoft.EntityFrameworkCore;
using Microsoft.ML;
using Microsoft.ML.Data;
using PayrollManagementSystem.Data;
using PayrollManagementSystem.Models;

namespace PayrollManagementSystem.Services
{
    public class PerformanceTrendData
    {
        [LoadColumn(0)] public float PreviousScore { get; set; }
        [LoadColumn(1)] public float AttendanceRate { get; set; }
        [LoadColumn(2)] public float LeaveFrequency { get; set; }
        [LoadColumn(3)] public float TenureMonths { get; set; }
        [LoadColumn(4)] public float SalaryRatio { get; set; }
        [LoadColumn(5)] public float NextScore { get; set; }
    }

    public class PerformancePrediction
    {
        [ColumnName("Score")] public float NextScore { get; set; }
    }

    public class EmployeePerformanceTrend
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = "";
        public string EmployeeCode { get; set; } = "";
        public string Department { get; set; } = "";
        public float CurrentScore { get; set; }
        public float PredictedScore { get; set; }
        public string Trend { get; set; } = "";
        public string TrendIcon { get; set; } = "";
        public List<float> ScoreHistory { get; set; } = new();
        public string Recommendation { get; set; } = "";
    }

    public class PerformanceTrendService
    {
        private readonly MLContext _mlContext = new(seed: 42);
        private ITransformer? _model;

        public List<EmployeePerformanceTrend> PredictTrends()
        {
            using var db = new AppDbContext();

            var employees = db.Employees
                .Include(e => e.Department)
                .Include(e => e.SalaryStructure)
                .Include(e => e.Appraisals)
                .Where(e => e.Status == EmployeeStatus.Active)
                .ToList();

            // Sirf wo employees jinke appraisals hain
            var empWithAppraisals = employees
                .Where(e => e.Appraisals.Any())
                .ToList();

            if (empWithAppraisals.Count < 3)
                return GenerateSyntheticTrends(employees, db);

            var trainingData = BuildTrainingData(empWithAppraisals, db);
            if (trainingData.Count >= 5)
                TrainModel(trainingData);

            return PredictAllEmployees(employees, db);
        }

        private List<PerformanceTrendData> BuildTrainingData(
            List<Employee> employees, AppDbContext db)
        {
            var data = new List<PerformanceTrendData>();
            var today = DateTime.Today;

            foreach (var emp in employees)
            {
                var appraisals = emp.Appraisals
                    .OrderBy(a => a.Year).ThenBy(a => a.Quarter)
                    .ToList();

                if (appraisals.Count < 2) continue;

                var attendance = db.Attendances
                    .Where(a => a.EmployeeId == emp.Id &&
                                a.Date >= today.AddMonths(-3))
                    .ToList();

                float attRate = attendance.Count > 0
                    ? (float)attendance.Count(a => a.Status == AttendanceStatus.Present)
                      / attendance.Count * 100
                    : 85;

                float tenure = (float)((today - emp.JoiningDate).TotalDays / 30);

                for (int i = 0; i < appraisals.Count - 1; i++)
                {
                    data.Add(new PerformanceTrendData
                    {
                        PreviousScore = (float)appraisals[i].OverallScore,
                        AttendanceRate = attRate,
                        LeaveFrequency = 2,
                        TenureMonths = tenure,
                        SalaryRatio = 1.0f,
                        NextScore = (float)appraisals[i + 1].OverallScore
                    });
                }
            }

            return data;
        }

        private void TrainModel(List<PerformanceTrendData> data)
        {
            var dataView = _mlContext.Data.LoadFromEnumerable(data);

            var pipeline = _mlContext.Transforms.Concatenate("Features",
                    nameof(PerformanceTrendData.PreviousScore),
                    nameof(PerformanceTrendData.AttendanceRate),
                    nameof(PerformanceTrendData.LeaveFrequency),
                    nameof(PerformanceTrendData.TenureMonths),
                    nameof(PerformanceTrendData.SalaryRatio))
                .Append(_mlContext.Regression.Trainers.FastTree(
                    labelColumnName: nameof(PerformanceTrendData.NextScore),
                    featureColumnName: "Features",
                    numberOfTrees: 50,
                    numberOfLeaves: 10,
                    minimumExampleCountPerLeaf: 3));

            _model = pipeline.Fit(dataView);
        }

        private List<EmployeePerformanceTrend> PredictAllEmployees(
            List<Employee> employees, AppDbContext db)
        {
            var results = new List<EmployeePerformanceTrend>();
            var today = DateTime.Today;

            var deptAvg = employees
                .Where(e => e.SalaryStructure != null)
                .GroupBy(e => e.DepartmentId)
                .ToDictionary(g => g.Key,
                    g => g.Average(e => e.SalaryStructure!.BasicSalary));

            foreach (var emp in employees)
            {
                var appraisals = db.Appraisals
                    .Where(a => a.EmployeeId == emp.Id)
                    .OrderBy(a => a.Year).ThenBy(a => a.Quarter)
                    .ToList();

                var attendance = db.Attendances
                    .Where(a => a.EmployeeId == emp.Id &&
                                a.Date >= today.AddMonths(-3))
                    .ToList();

                float attRate = attendance.Count > 0
                    ? (float)attendance.Count(a => a.Status == AttendanceStatus.Present)
                      / attendance.Count * 100
                    : 80;

                float currentScore = appraisals.Any()
                    ? (float)appraisals.Last().OverallScore
                    : attRate * 0.8f;

                float tenure = (float)((today - emp.JoiningDate).TotalDays / 30);

                deptAvg.TryGetValue(emp.DepartmentId, out var avg);
                float salaryRatio = emp.SalaryStructure != null && avg > 0
                    ? (float)(emp.SalaryStructure.BasicSalary / avg)
                    : 1.0f;

                float predictedScore;

                if (_model != null)
                {
                    var predictor = _mlContext.Model
                        .CreatePredictionEngine<PerformanceTrendData, PerformancePrediction>(_model);

                    var prediction = predictor.Predict(new PerformanceTrendData
                    {
                        PreviousScore = currentScore,
                        AttendanceRate = attRate,
                        LeaveFrequency = 2,
                        TenureMonths = tenure,
                        SalaryRatio = salaryRatio,
                        NextScore = 0
                    });
                    predictedScore = Math.Clamp(prediction.NextScore, 0, 100);
                }
                else
                {
                    // Heuristic prediction
                    predictedScore = currentScore
                        + (attRate - 80) * 0.2f
                        + (salaryRatio - 1) * 10
                        + (tenure > 12 ? 2 : -3);
                    predictedScore = Math.Clamp(predictedScore, 0, 100);
                }

                float change = predictedScore - currentScore;
                string trend = change > 3 ? "Improving" :
                               change < -3 ? "Declining" : "Stable";
                string icon = change > 3 ? "📈" :
                              change < -3 ? "📉" : "➡️";

                string recommendation = trend switch
                {
                    "Declining" when attRate < 75 =>
                        "Attendance issue — consider counseling session",
                    "Declining" when salaryRatio < 0.85f =>
                        "Below average salary may be causing disengagement",
                    "Declining" =>
                        "Schedule performance review and set improvement plan",
                    "Improving" =>
                        "On track — consider for promotion or bonus",
                    _ => "Performance is stable — maintain current engagement"
                };

                results.Add(new EmployeePerformanceTrend
                {
                    EmployeeId = emp.Id,
                    EmployeeName = emp.FullName,
                    EmployeeCode = emp.EmployeeCode,
                    Department = emp.Department?.Name ?? "",
                    CurrentScore = currentScore,
                    PredictedScore = predictedScore,
                    Trend = trend,
                    TrendIcon = icon,
                    ScoreHistory = appraisals
                        .Select(a => (float)a.OverallScore).ToList(),
                    Recommendation = recommendation
                });
            }

            return results
                .OrderBy(r => r.Trend == "Declining" ? 0 :
                              r.Trend == "Stable" ? 1 : 2)
                .ThenBy(r => r.PredictedScore)
                .ToList();
        }

        private List<EmployeePerformanceTrend> GenerateSyntheticTrends(
            List<Employee> employees, AppDbContext db)
        {
            var results = new List<EmployeePerformanceTrend>();
            var today = DateTime.Today;
            var rand = new Random(42);

            foreach (var emp in employees)
            {
                var attendance = db.Attendances
                    .Where(a => a.EmployeeId == emp.Id &&
                                a.Date >= today.AddMonths(-3))
                    .ToList();

                float attRate = attendance.Count > 0
                    ? (float)attendance.Count(a => a.Status == AttendanceStatus.Present)
                      / attendance.Count * 100
                    : 80;

                float baseScore = 50 + attRate * 0.3f + (float)rand.Next(-10, 10);
                float currentScore = Math.Clamp(baseScore, 30, 95);
                float predictedScore = Math.Clamp(
                    currentScore + (attRate > 80 ? 3 : -5) + (float)rand.Next(-3, 3),
                    30, 95);

                float change = predictedScore - currentScore;
                string trend = change > 3 ? "Improving" :
                               change < -3 ? "Declining" : "Stable";

                results.Add(new EmployeePerformanceTrend
                {
                    EmployeeId = emp.Id,
                    EmployeeName = emp.FullName,
                    EmployeeCode = emp.EmployeeCode,
                    Department = emp.Department?.Name ?? "",
                    CurrentScore = currentScore,
                    PredictedScore = predictedScore,
                    Trend = trend,
                    TrendIcon = change > 3 ? "📈" : change < -3 ? "📉" : "➡️",
                    ScoreHistory = new List<float>(),
                    Recommendation = trend == "Declining"
                        ? "Schedule performance review"
                        : trend == "Improving"
                        ? "On track — consider for recognition"
                        : "Maintain current engagement level"
                });
            }

            return results
                .OrderBy(r => r.Trend == "Declining" ? 0 :
                              r.Trend == "Stable" ? 1 : 2)
                .ToList();
        }
    }
}