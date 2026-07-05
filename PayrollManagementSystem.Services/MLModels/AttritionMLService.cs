using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Trainers.FastTree;
using PayrollManagementSystem.Services.MLModels;

namespace PayrollManagementSystem.Services
{
    public class AttritionResult
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = "";
        public string EmployeeCode { get; set; } = "";
        public string Department { get; set; } = "";
        public float RiskScore { get; set; }
        public string RiskLevel { get; set; } = "";
        public List<string> RiskFactors { get; set; } = new();
    }

    public class AttritionMLService
    {
        private readonly MLContext _mlContext = new(seed: 42);
        private ITransformer? _model;

        public List<AttritionResult> PredictAll()
        {
            var employeeFeatures = AttritionFeatureExtractor.ExtractAllFeatures();

            if (employeeFeatures.Count < 10)
                return new List<AttritionResult>();

            // Synthetic labels generate karo (kyunki resigned employees nahi hain abhi)
            GenerateSyntheticLabels(employeeFeatures);

            // Train model
            TrainModel(employeeFeatures.Select(e => e.Data).ToList());

            // Predict har employee ke liye
            var predictor = _mlContext.Model.CreatePredictionEngine<AttritionData, AttritionPrediction>(_model);

            var results = new List<AttritionResult>();
            foreach (var emp in employeeFeatures)
            {
                var prediction = predictor.Predict(emp.Data);
                float riskScore = prediction.Probability * 100;

                results.Add(new AttritionResult
                {
                    EmployeeId = emp.EmployeeId,
                    EmployeeName = emp.EmployeeName,
                    EmployeeCode = emp.EmployeeCode,
                    Department = emp.Department,
                    RiskScore = riskScore,
                    RiskLevel = GetRiskLevel(riskScore),
                    RiskFactors = GetRiskFactors(emp.Data)
                });
            }

            return results.OrderByDescending(r => r.RiskScore).ToList();
        }

        private void GenerateSyntheticLabels(List<EmployeeFeatures> employees)
        {
            // Heuristic-based labels: low attendance + low tenure + high absent
            // = higher chance of "will leave" — ye training ke liye use hota hai
            foreach (var emp in employees)
            {
                var d = emp.Data;
                float riskPoints = 0;

                if (d.AttendanceRate < 75) riskPoints += 2;
                if (d.AbsentDaysLast3Months > 8) riskPoints += 2;
                if (d.HalfDaysLast3Months > 5) riskPoints += 1;
                if (d.TenureMonths < 6) riskPoints += 1.5f;
                if (d.LeaveFrequency > 3) riskPoints += 1;
                if (d.SalaryRatioToDeptAvg < 0.85f) riskPoints += 1.5f;
                if (d.RejectedLeaveCount > 1) riskPoints += 1;

                d.WillLeave = riskPoints >= 4;
            }
        }

        private void TrainModel(List<AttritionData> data)
        {
            var dataView = _mlContext.Data.LoadFromEnumerable(data);

            var pipeline = _mlContext.Transforms.Concatenate("Features",
                    nameof(AttritionData.TenureMonths),
                    nameof(AttritionData.AttendanceRate),
                    nameof(AttritionData.AbsentDaysLast3Months),
                    nameof(AttritionData.HalfDaysLast3Months),
                    nameof(AttritionData.LeaveFrequency),
                    nameof(AttritionData.SalaryRatioToDeptAvg),
                    nameof(AttritionData.RejectedLeaveCount))
                .Append(_mlContext.BinaryClassification.Trainers.FastTree(
                    labelColumnName: nameof(AttritionData.WillLeave),
                    featureColumnName: "Features",
                    numberOfLeaves: 10,
                    numberOfTrees: 50,
                    minimumExampleCountPerLeaf: 5));

            _model = pipeline.Fit(dataView);
        }

        private string GetRiskLevel(float score)
        {
            if (score >= 65) return "High";
            if (score >= 35) return "Medium";
            return "Low";
        }

        private List<string> GetRiskFactors(AttritionData d)
        {
            var factors = new List<string>();

            if (d.AttendanceRate < 75)
                factors.Add($"Low attendance rate ({d.AttendanceRate:F0}%)");
            if (d.AbsentDaysLast3Months > 8)
                factors.Add($"High absenteeism ({d.AbsentDaysLast3Months:F0} days in 3 months)");
            if (d.HalfDaysLast3Months > 5)
                factors.Add("Frequent half-days");
            if (d.TenureMonths < 6)
                factors.Add("New employee (less than 6 months)");
            if (d.LeaveFrequency > 3)
                factors.Add("Frequent leave requests");
            if (d.SalaryRatioToDeptAvg < 0.85f)
                factors.Add("Below-average salary for department");
            if (d.RejectedLeaveCount > 1)
                factors.Add("Multiple rejected leave requests");

            if (factors.Count == 0)
                factors.Add("No significant risk factors detected");

            return factors;
        }
    }
}