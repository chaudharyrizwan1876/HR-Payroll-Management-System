using Microsoft.EntityFrameworkCore;
using PayrollManagementSystem.Data;
using PayrollManagementSystem.Models;

namespace PayrollManagementSystem.Services.MLModels
{
    public class EmployeeFeatures
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = "";
        public string EmployeeCode { get; set; } = "";
        public string Department { get; set; } = "";
        public AttritionData Data { get; set; } = new();
    }

    public static class AttritionFeatureExtractor
    {
        public static List<EmployeeFeatures> ExtractAllFeatures()
        {
            using var db = new AppDbContext();

            var employees = db.Employees
                .Include(e => e.Department)
                .Include(e => e.SalaryStructure)
                .Where(e => e.Status == EmployeeStatus.Active ||
                            e.Status == EmployeeStatus.Resigned)
                .ToList();

            // Department average salary calculate karo
            var deptAverages = employees
                .Where(e => e.SalaryStructure != null)
                .GroupBy(e => e.DepartmentId)
                .ToDictionary(g => g.Key,
                    g => g.Average(e => e.SalaryStructure!.BasicSalary));

            var result = new List<EmployeeFeatures>();
            var today = DateTime.Today;
            var threeMonthsAgo = today.AddMonths(-3);

            foreach (var emp in employees)
            {
                // Tenure (months)
                float tenureMonths = (float)((today - emp.JoiningDate).TotalDays / 30);

                // Attendance last 3 months
                var attendances = db.Attendances
                    .Where(a => a.EmployeeId == emp.Id && a.Date >= threeMonthsAgo)
                    .ToList();

                int totalDays = attendances.Count;
                int presentDays = attendances.Count(a => a.Status == AttendanceStatus.Present);
                int absentDays = attendances.Count(a => a.Status == AttendanceStatus.Absent);
                int halfDays = attendances.Count(a => a.Status == AttendanceStatus.HalfDay);

                float attendanceRate = totalDays > 0
                    ? (float)presentDays / totalDays * 100
                    : 100;

                // Leave frequency
                var leaves = db.LeaveRequests
                    .Where(l => l.EmployeeId == emp.Id && l.AppliedOn >= threeMonthsAgo)
                    .ToList();

                int leaveCount = leaves.Count;
                int rejectedCount = leaves.Count(l => l.Status == LeaveStatus.Rejected);

                // Salary ratio vs dept average
                float salaryRatio = 1.0f;
                if (emp.SalaryStructure != null &&
                    deptAverages.TryGetValue(emp.DepartmentId, out var avg) && avg > 0)
                {
                    salaryRatio = (float)(emp.SalaryStructure.BasicSalary / avg);
                }

                // Label — Resigned/Terminated employees ko "WillLeave = true" treat karo (training ke liye)
                bool willLeave = emp.Status == EmployeeStatus.Resigned ||
                                  emp.Status == EmployeeStatus.Terminated;

                result.Add(new EmployeeFeatures
                {
                    EmployeeId = emp.Id,
                    EmployeeName = emp.FullName,
                    EmployeeCode = emp.EmployeeCode,
                    Department = emp.Department?.Name ?? "",
                    Data = new AttritionData
                    {
                        TenureMonths = tenureMonths,
                        AttendanceRate = attendanceRate,
                        AbsentDaysLast3Months = absentDays,
                        HalfDaysLast3Months = halfDays,
                        LeaveFrequency = leaveCount,
                        SalaryRatioToDeptAvg = salaryRatio,
                        RejectedLeaveCount = rejectedCount,
                        WillLeave = willLeave
                    }
                });
            }

            return result;
        }
    }
}