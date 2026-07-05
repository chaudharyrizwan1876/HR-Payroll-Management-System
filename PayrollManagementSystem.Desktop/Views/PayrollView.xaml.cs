using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using PayrollManagementSystem.Services;

namespace PayrollManagementSystem.Desktop.Views
{
    public partial class PayrollView : UserControl
    {
        private readonly PayrollService _payrollService = new();
        private bool _isLoaded = false;

        public PayrollView()
        {
            InitializeComponent();
            Loaded += PayrollView_Loaded;
        }

        private void PayrollView_Loaded(object sender, RoutedEventArgs e)
        {
            // Years load karo
            var years = Enumerable.Range(DateTime.Now.Year - 3,
                6).ToList();
            CmbYear.ItemsSource = years;
            CmbYear.SelectedItem = DateTime.Now.Year;

            // Current month select karo
            CmbMonth.SelectedIndex = DateTime.Now.Month - 1;

            _isLoaded = true;
            LoadPayroll();
        }

        private void LoadPayroll()
        {
            if (!_isLoaded) return;

            int month = GetSelectedMonth();
            int year = (int)(CmbYear.SelectedItem ?? DateTime.Now.Year);

            using var db = new PayrollManagementSystem.Data.AppDbContext();
            var slips = db.SalarySlips
                .Where(s => s.Month == month && s.Year == year)
                .Join(db.Employees.Include(e => e.Department),
                    s => s.EmployeeId,
                    e => e.Id,
                    (s, e) => new { Slip = s, Employee = e })
                .ToList()
                .Select(x => {
                    x.Slip.Employee = x.Employee;
                    return x.Slip;
                })
                .ToList();

            DgPayroll.ItemsSource = slips;

            // Stats
            TxtTotalPayroll.Text = $"Rs {slips.Sum(s => s.GrossSalary):N0}";
            TxtEmpPaid.Text = slips.Count.ToString();
            TxtTotalDeductions.Text = $"Rs {slips.Sum(s => s.TotalDeductions):N0}";
            TxtNetPayable.Text = $"Rs {slips.Sum(s => s.NetSalary):N0}";

            var monthName = System.Globalization.CultureInfo.CurrentCulture
                .DateTimeFormat.GetMonthName(month);
            TxtTableTitle.Text = $"Payroll — {monthName} {year}";
            TxtFooter.Text = $"Total {slips.Count} salary slips generated";
        }

        private int GetSelectedMonth()
        {
            if (CmbMonth.SelectedItem is ComboBoxItem item &&
                item.Tag is string tag &&
                int.TryParse(tag, out int month))
                return month;
            return DateTime.Now.Month;
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
            => LoadPayroll();

        private void BtnRunPayroll_Click(object sender, RoutedEventArgs e)
        {
            int month = GetSelectedMonth();
            int year = (int)(CmbYear.SelectedItem ?? DateTime.Now.Year);

            var monthName = System.Globalization.CultureInfo.CurrentCulture
                .DateTimeFormat.GetMonthName(month);

            var result = MessageBox.Show(
                $"Run payroll for {monthName} {year}?\n\nThis will generate salary slips for all active employees.",
                "Confirm Payroll Run",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var slips = _payrollService.RunPayroll(month, year);
                    MessageBox.Show(
                        $"Payroll completed!\n{slips.Count} salary slips generated successfully.",
                        "Success",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                    LoadPayroll();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}",
                        "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}