using Microsoft.EntityFrameworkCore;
using System.Windows;
using System.Windows.Controls;
using PayrollManagementSystem.Models;
using PayrollManagementSystem.Services;

namespace PayrollManagementSystem.Desktop.Views
{
    public class SalarySlipDisplay : SalarySlip
    {
        public string Period => $"{System.Globalization.CultureInfo
            .CurrentCulture.DateTimeFormat.GetMonthName(Month)} {Year}";
    }

    public partial class SalarySlipsView : UserControl
    {
        private readonly EmployeeService _empService = new();
        private bool _isLoaded = false;

        public SalarySlipsView()
        {
            InitializeComponent();
            Loaded += SalarySlipsView_Loaded;
        }

        private void SalarySlipsView_Loaded(object sender, RoutedEventArgs e)
        {
            // Employees load karo
            var employees = _empService.GetAll();
            employees.Insert(0, new Employee
            {
                Id = 0,
                FirstName = "All",
                LastName = "Employees"
            });
            CmbEmployee.ItemsSource = employees;
            CmbEmployee.SelectedIndex = 0;

            // Years
            var years = Enumerable.Range(DateTime.Now.Year - 3, 6).ToList();
            CmbYear.ItemsSource = years;
            CmbYear.SelectedItem = DateTime.Now.Year;

            _isLoaded = true;
            LoadSlips();
        }

        private void LoadSlips()
        {
            if (!_isLoaded) return;

            using var db = new PayrollManagementSystem.Data.AppDbContext();

            var query = db.SalarySlips
                .Include(s => s.Employee)
                .ThenInclude(e => e!.Department)
                .AsQueryable();

            // Employee filter
            if (CmbEmployee.SelectedValue is int empId && empId != 0)
                query = query.Where(s => s.EmployeeId == empId);

            // Month filter
            var monthItem = CmbMonth.SelectedItem as ComboBoxItem;
            if (monthItem?.Tag is string tag && int.TryParse(tag, out int month))
                query = query.Where(s => s.Month == month);

            // Year filter
            if (CmbYear.SelectedItem is int year)
                query = query.Where(s => s.Year == year);

            var slips = query
                .OrderByDescending(s => s.Year)
                .ThenByDescending(s => s.Month)
                .ToList()
                .Select(s => new SalarySlipDisplay
                {
                    Id = s.Id,
                    EmployeeId = s.EmployeeId,
                    Employee = s.Employee,
                    Month = s.Month,
                    Year = s.Year,
                    BasicSalary = s.BasicSalary,
                    GrossSalary = s.GrossSalary,
                    TotalDeductions = s.TotalDeductions,
                    NetSalary = s.NetSalary,
                    GeneratedOn = s.GeneratedOn
                }).ToList();

            DgSlips.ItemsSource = slips;
            TxtFooter.Text = $"Showing {slips.Count} salary slips";
        }

        private void Filter_Changed(object sender, SelectionChangedEventArgs e)
            => LoadSlips();

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
            => LoadSlips();

        private void BtnViewSlip_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int id)
            {
                using var db = new PayrollManagementSystem.Data.AppDbContext();
                var slip = db.SalarySlips
                    .Include(s => s.Employee)
                    .ThenInclude(e => e!.Department)
                    .ThenInclude(d => d!.Designations)
                    .FirstOrDefault(s => s.Id == id);

                if (slip != null)
                {
                    var dialog = new Dialogs.SalarySlipDialog(slip);
                    dialog.ShowDialog();
                }
            }
        }
    }
}