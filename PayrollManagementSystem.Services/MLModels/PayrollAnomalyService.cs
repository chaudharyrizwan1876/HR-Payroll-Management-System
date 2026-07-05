using Microsoft.EntityFrameworkCore;
using PayrollManagementSystem.Data;
using PayrollManagementSystem.Models;

namespace PayrollManagementSystem.Services
{
    public class PayrollAnomaly
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = "";
        public string EmployeeCode { get; set; } = "";
        public string Department { get; set; } = "";
        public string AnomalyType { get; set; } = "";
        public string Description { get; set; } = "";
        public string Severity { get; set; } = "";
        public decimal Amount { get; set; }
    }

    public class PayrollAnomalyService
    {
        public List<PayrollAnomaly> DetectAnomalies()
        {
            using var db = new AppDbContext();
            var anomalies = new List<PayrollAnomaly>();

            var employees = db.Employees
                .Include(e => e.Department)
                .Include(e => e.SalaryStructure)
                .ToList();

            var currentMonth = DateTime.Now.Month;
            var currentYear = DateTime.Now.Year;
            var lastMonth = currentMonth == 1 ? 12 : currentMonth - 1;
            var lastMonthYear = currentMonth == 1 ? currentYear - 1 : currentYear;

            var currentSlips = db.SalarySlips
                .Where(s => s.Month == currentMonth && s.Year == currentYear)
                .ToList();

            var lastSlips = db.SalarySlips
                .Where(s => s.Month == lastMonth && s.Year == lastMonthYear)
                .ToList();

            var attendances = db.Attendances
                .Where(a => a.Date.Month == currentMonth && a.Date.Year == currentYear)
                .ToList();

            // Department salary averages
            var deptAvgSalary = employees
                .Where(e => e.SalaryStructure != null)
                .GroupBy(e => e.DepartmentId)
                .ToDictionary(g => g.Key,
                    g => g.Average(e => e.SalaryStructure!.BasicSalary));

            foreach (var emp in employees)
            {
                // ─── 1. Ghost Employee Detection ───
                // Active employee jis ka koi attendance record nahi
                var empAttendance = attendances
                    .Where(a => a.EmployeeId == emp.Id).ToList();

                var currentSlip = currentSlips
                    .FirstOrDefault(s => s.EmployeeId == emp.Id);

                if (emp.Status == EmployeeStatus.Active &&
                    empAttendance.Count == 0 &&
                    currentSlip != null)
                {
                    anomalies.Add(new PayrollAnomaly
                    {
                        EmployeeId = emp.Id,
                        EmployeeName = emp.FullName,
                        EmployeeCode = emp.EmployeeCode,
                        Department = emp.Department?.Name ?? "",
                        AnomalyType = "Ghost Employee",
                        Description = $"No attendance recorded this month but salary of Rs {currentSlip.NetSalary:N0} was processed",
                        Severity = "High",
                        Amount = currentSlip.NetSalary
                    });
                }

                // ─── 2. Overpayment Detection ───
                // Is mahine salary pichle mahine se 25% zyada
                var lastSlip = lastSlips.FirstOrDefault(s => s.EmployeeId == emp.Id);
                if (currentSlip != null && lastSlip != null)
                {
                    decimal increase = currentSlip.NetSalary - lastSlip.NetSalary;
                    decimal increasePercent = lastSlip.NetSalary > 0
                        ? (increase / lastSlip.NetSalary) * 100 : 0;

                    if (increasePercent > 25)
                    {
                        anomalies.Add(new PayrollAnomaly
                        {
                            EmployeeId = emp.Id,
                            EmployeeName = emp.FullName,
                            EmployeeCode = emp.EmployeeCode,
                            Department = emp.Department?.Name ?? "",
                            AnomalyType = "Overpayment",
                            Description = $"Salary increased by {increasePercent:F0}% vs last month (Rs {lastSlip.NetSalary:N0} → Rs {currentSlip.NetSalary:N0})",
                            Severity = increasePercent > 50 ? "High" : "Medium",
                            Amount = increase
                        });
                    }
                }

                // ─── 3. Below Average Salary Detection ───
                if (emp.SalaryStructure != null &&
                    deptAvgSalary.TryGetValue(emp.DepartmentId, out var deptAvg))
                {
                    decimal ratio = emp.SalaryStructure.BasicSalary / deptAvg;
                    if (ratio < 0.6m)
                    {
                        anomalies.Add(new PayrollAnomaly
                        {
                            EmployeeId = emp.Id,
                            EmployeeName = emp.FullName,
                            EmployeeCode = emp.EmployeeCode,
                            Department = emp.Department?.Name ?? "",
                            AnomalyType = "Under-Paid",
                            Description = $"Salary Rs {emp.SalaryStructure.BasicSalary:N0} is {(1 - ratio) * 100:F0}% below dept average of Rs {deptAvg:N0}",
                            Severity = "Medium",
                            Amount = deptAvg - emp.SalaryStructure.BasicSalary
                        });
                    }
                }

                // ─── 4. Duplicate Salary Slip Detection ───
                var duplicates = currentSlips
                    .Where(s => s.EmployeeId == emp.Id)
                    .ToList();

                if (duplicates.Count > 1)
                {
                    anomalies.Add(new PayrollAnomaly
                    {
                        EmployeeId = emp.Id,
                        EmployeeName = emp.FullName,
                        EmployeeCode = emp.EmployeeCode,
                        Department = emp.Department?.Name ?? "",
                        AnomalyType = "Duplicate Slip",
                        Description = $"{duplicates.Count} salary slips found for same month — possible duplicate payment",
                        Severity = "High",
                        Amount = duplicates.Sum(s => s.NetSalary)
                    });
                }

                // ─── 5. Excessive Loan Deduction ───
                if (emp.SalaryStructure != null && currentSlip != null)
                {
                    decimal loanRatio = emp.SalaryStructure.BasicSalary > 0
                        ? currentSlip.LoanDeduction / emp.SalaryStructure.BasicSalary
                        : 0;

                    if (loanRatio > 0.5m)
                    {
                        anomalies.Add(new PayrollAnomaly
                        {
                            EmployeeId = emp.Id,
                            EmployeeName = emp.FullName,
                            EmployeeCode = emp.EmployeeCode,
                            Department = emp.Department?.Name ?? "",
                            AnomalyType = "Excessive Loan",
                            Description = $"Loan deduction Rs {currentSlip.LoanDeduction:N0} is {loanRatio * 100:F0}% of basic salary",
                            Severity = loanRatio > 0.7m ? "High" : "Medium",
                            Amount = currentSlip.LoanDeduction
                        });
                    }
                }
            }

            return anomalies.OrderByDescending(a => a.Severity == "High")
                            .ThenByDescending(a => a.Amount)
                            .ToList();
        }
    }
}