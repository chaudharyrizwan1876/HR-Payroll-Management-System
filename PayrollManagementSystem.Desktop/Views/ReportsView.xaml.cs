using Microsoft.EntityFrameworkCore;
using System.Windows;
using System.Windows.Controls;
using PayrollManagementSystem.Models;
using PayrollManagementSystem.Services;

namespace PayrollManagementSystem.Desktop.Views
{
    public partial class ReportsView : UserControl
    {
        private readonly EmployeeService _empService = new();
        private readonly AttendanceService _attService = new();
        private readonly PayrollService _payrollService = new();
        private readonly LoanService _loanService = new();

        public ReportsView()
        {
            InitializeComponent();
            Loaded += (s, e) => LoadStats();
        }

        private void LoadStats()
        {
            TxtTotalEmp.Text = _empService.GetTotalCount().ToString();
            TxtPresentToday.Text = _attService.GetPresentCount(DateTime.Today).ToString();

            var payroll = _payrollService.GetMonthlyPayrollTotal(
                DateTime.Now.Month, DateTime.Now.Year);
            TxtMonthlyPayroll.Text = $"Rs {payroll:N0}";

            using var db = new PayrollManagementSystem.Data.AppDbContext();
            TxtPendingLeaves.Text = db.LeaveRequests
                .Count(l => l.Status == LeaveStatus.Pending).ToString();
            TxtActiveLoans.Text = $"Rs {_loanService.GetTotalOutstanding():N0}";
        }

        private void BtnEmpReport_Click(object sender, RoutedEventArgs e)
        {
            using var db = new PayrollManagementSystem.Data.AppDbContext();
            var emps = db.Employees
                .Include(e => e.Department)
                .Include(e => e.Designation)
                .Include(e => e.SalaryStructure)
                .Where(e => e.Status == EmployeeStatus.Active)
                .ToList();

            var dialog = new Dialogs.ReportViewerDialog(
                "Employee Report",
                new[] { "Code", "Name", "Department", "Designation", "Basic Salary", "Status" },
                emps.Select(e => new object[]
                {
                    e.EmployeeCode,
                    e.FullName,
                    e.Department?.Name ?? "",
                    e.Designation?.Title ?? "",
                    $"Rs {e.SalaryStructure?.BasicSalary:N0}",
                    e.Status.ToString()
                }).ToList());
            dialog.ShowDialog();
        }

        private void BtnAttReport_Click(object sender, RoutedEventArgs e)
        {
            using var db = new PayrollManagementSystem.Data.AppDbContext();
            var records = db.Attendances
                .Include(a => a.Employee)
                .Where(a => a.Date.Month == DateTime.Now.Month
                         && a.Date.Year == DateTime.Now.Year)
                .ToList();

            var dialog = new Dialogs.ReportViewerDialog(
                $"Attendance Report — {DateTime.Now:MMMM yyyy}",
                new[] { "Name", "Date", "Check In", "Check Out", "Status" },
                records.Select(a => new object[]
                {
                    a.Employee?.FullName ?? "",
                    a.Date.ToString("dd MMM yyyy"),
                    a.CheckIn?.ToString(@"hh\:mm") ?? "—",
                    a.CheckOut?.ToString(@"hh\:mm") ?? "—",
                    a.Status.ToString()
                }).ToList());
            dialog.ShowDialog();
        }

        private void BtnPayrollReport_Click(object sender, RoutedEventArgs e)
        {
            using var db = new PayrollManagementSystem.Data.AppDbContext();
            var slips = db.SalarySlips
                .Include(s => s.Employee)
                .Where(s => s.Month == DateTime.Now.Month
                         && s.Year == DateTime.Now.Year)
                .ToList();

            var dialog = new Dialogs.ReportViewerDialog(
                $"Payroll Report — {DateTime.Now:MMMM yyyy}",
                new[] { "Code", "Name", "Gross", "Deductions", "Net Salary" },
                slips.Select(s => new object[]
                {
                    s.Employee?.EmployeeCode ?? "",
                    s.Employee?.FullName ?? "",
                    $"Rs {s.GrossSalary:N0}",
                    $"Rs {s.TotalDeductions:N0}",
                    $"Rs {s.NetSalary:N0}"
                }).ToList());
            dialog.ShowDialog();
        }

        private void BtnLeaveReport_Click(object sender, RoutedEventArgs e)
        {
            using var db = new PayrollManagementSystem.Data.AppDbContext();
            var leaves = db.LeaveRequests
                .Include(l => l.Employee)
                .Where(l => l.AppliedOn.Year == DateTime.Now.Year)
                .ToList();

            var dialog = new Dialogs.ReportViewerDialog(
                $"Leave Report — {DateTime.Now.Year}",
                new[] { "Employee", "Type", "From", "To", "Days", "Status" },
                leaves.Select(l => new object[]
                {
                    l.Employee?.FullName ?? "",
                    l.LeaveType.ToString(),
                    l.FromDate.ToString("dd MMM"),
                    l.ToDate.ToString("dd MMM"),
                    l.TotalDays.ToString(),
                    l.Status.ToString()
                }).ToList());
            dialog.ShowDialog();
        }

        private void BtnLoanReport_Click(object sender, RoutedEventArgs e)
        {
            using var db = new PayrollManagementSystem.Data.AppDbContext();
            var loans = db.LoanRecords
                .Include(l => l.Employee)
                .ToList();

            var dialog = new Dialogs.ReportViewerDialog(
                "Loan Report",
                new[] { "Employee", "Amount", "EMI", "Remaining", "Status" },
                loans.Select(l => new object[]
                {
                    l.Employee?.FullName ?? "",
                    $"Rs {l.LoanAmount:N0}",
                    $"Rs {l.MonthlyInstallment:N0}",
                    $"Rs {l.RemainingAmount:N0}",
                    l.Status.ToString()
                }).ToList());
            dialog.ShowDialog();
        }

        private void BtnAppraisalReport_Click(object sender, RoutedEventArgs e)
        {
            using var db = new PayrollManagementSystem.Data.AppDbContext();
            var appraisals = db.Appraisals
                .Include(a => a.Employee)
                .Where(a => a.Year == DateTime.Now.Year)
                .ToList();

            var dialog = new Dialogs.ReportViewerDialog(
                $"Appraisal Report — {DateTime.Now.Year}",
                new[] { "Employee", "Quarter", "Technical", "Communication", "Overall" },
                appraisals.Select(a => new object[]
                {
                    a.Employee?.FullName ?? "",
                    a.Quarter,
                    a.TechnicalSkills.ToString("F1"),
                    a.Communication.ToString("F1"),
                    a.OverallScore.ToString("F1")
                }).ToList());
            dialog.ShowDialog();
        }
    }
}