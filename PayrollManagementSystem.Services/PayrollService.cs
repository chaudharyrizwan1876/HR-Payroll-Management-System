using Microsoft.EntityFrameworkCore;
using PayrollManagementSystem.Data;
using PayrollManagementSystem.Models;

namespace PayrollManagementSystem.Services
{
    public class PayrollService
    {
        private readonly AttendanceService _attendanceService = new();
        private readonly LeaveService _leaveService = new();

        public SalarySlip GenerateSlip(int employeeId, int month, int year)
        {
            using var db = DatabaseHelper.CreateContext();

            var employee = db.Employees
                .Include(e => e.SalaryStructure)
                .Include(e => e.Loans)
                .FirstOrDefault(e => e.Id == employeeId)
                ?? throw new Exception("Employee not found");

            var structure = employee.SalaryStructure
                ?? throw new Exception("Salary structure not defined");

            var summary = _attendanceService.GetMonthlySummary(employeeId, month, year);
            var loanDeduction = employee.Loans
                .Where(l => l.Status == LoanStatus.Active)
                .Sum(l => l.MonthlyInstallment);

            var tax = CalculateIncomeTax(structure.BasicSalary * 12);

            var slip = new SalarySlip
            {
                EmployeeId = employeeId,
                Month = month,
                Year = year,
                BasicSalary = structure.BasicSalary,
                HouseAllowance = structure.HouseAllowance,
                TransportAllowance = structure.TransportAllowance,
                MedicalAllowance = structure.MedicalAllowance,
                OtherAllowances = structure.OtherAllowances,
                GrossSalary = structure.GrossSalary,
                EOBI = structure.EOBI,
                PESSI = structure.PESSI,
                IncomeTax = Math.Round(tax / 12, 2),
                LoanDeduction = loanDeduction,
                PresentDays = summary.PresentDays,
                AbsentDays = summary.AbsentDays,
                LeaveDays = summary.LeaveDays,
                GeneratedOn = DateTime.Now
            };

            slip.TotalDeductions = slip.EOBI + slip.PESSI + slip.IncomeTax + slip.LoanDeduction;
            slip.NetSalary = slip.GrossSalary - slip.TotalDeductions;

            // Save slip
            var existing = db.SalarySlips.FirstOrDefault(s =>
                s.EmployeeId == employeeId && s.Month == month && s.Year == year);

            if (existing != null)
                db.SalarySlips.Remove(existing);

            db.SalarySlips.Add(slip);

            // Update loan installments
            foreach (var loan in employee.Loans.Where(l => l.Status == LoanStatus.Active))
            {
                loan.PaidInstallments++;
                loan.RemainingAmount -= loan.MonthlyInstallment;
                if (loan.RemainingAmount <= 0)
                {
                    loan.RemainingAmount = 0;
                    loan.Status = LoanStatus.Paid;
                }
            }

            db.SaveChanges();
            return slip;
        }

        public List<SalarySlip> RunPayroll(int month, int year)
        {
            using var db = DatabaseHelper.CreateContext();
            var employees = db.Employees
                .Where(e => e.Status == EmployeeStatus.Active)
                .Select(e => e.Id)
                .ToList();

            var slips = new List<SalarySlip>();
            foreach (var empId in employees)
            {
                try
                {
                    var slip = GenerateSlip(empId, month, year);
                    slips.Add(slip);
                }
                catch { }
            }
            return slips;
        }

        public List<SalarySlip> GetSlipsByEmployee(int employeeId)
        {
            using var db = DatabaseHelper.CreateContext();
            return db.SalarySlips
                .Include(s => s.Employee)
                .Where(s => s.EmployeeId == employeeId)
                .OrderByDescending(s => s.Year)
                .ThenByDescending(s => s.Month)
                .ToList();
        }

        public decimal GetMonthlyPayrollTotal(int month, int year)
        {
            using var db = DatabaseHelper.CreateContext();
            return db.SalarySlips
                .Where(s => s.Month == month && s.Year == year)
                .Sum(s => s.NetSalary);
        }

        public decimal CalculateIncomeTax(decimal annualSalary)
        {
            // Pakistan FBR Tax Slabs 2024-25
            if (annualSalary <= 600000) return 0;
            if (annualSalary <= 1200000) return (annualSalary - 600000) * 0.05m;
            if (annualSalary <= 2400000) return 30000 + (annualSalary - 1200000) * 0.15m;
            if (annualSalary <= 3600000) return 210000 + (annualSalary - 2400000) * 0.25m;
            if (annualSalary <= 6000000) return 510000 + (annualSalary - 3600000) * 0.30m;
            return 1230000 + (annualSalary - 6000000) * 0.35m;
        }
    }
}