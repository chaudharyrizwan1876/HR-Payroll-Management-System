using System.Windows;
using System.Windows.Controls;
using PayrollManagementSystem.Models;
using PayrollManagementSystem.Services;

namespace PayrollManagementSystem.Desktop.Views
{
    public partial class EmployeesView : UserControl
    {
        private readonly EmployeeService _empService = new();
        private List<Employee> _allEmployees = new();
        private bool _isLoaded = false;

        public EmployeesView()
        {
            InitializeComponent();
            Loaded += EmployeesView_Loaded;
        }

        private void EmployeesView_Loaded(object sender, RoutedEventArgs e)
        {
            _isLoaded = true;
            TxtSearch.TextChanged += (s, ev) =>
                TxtSearchHint.Visibility = string.IsNullOrEmpty(TxtSearch.Text)
                    ? Visibility.Visible : Visibility.Collapsed;
            LoadEmployees();
        }

        private void LoadEmployees()
        {
            _allEmployees = _empService.GetAll();
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            if (!_isLoaded) return;

            var filtered = _allEmployees.AsEnumerable();

            string search = TxtSearch.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(search))
            {
                filtered = filtered.Where(e =>
                    e.FullName.ToLower().Contains(search) ||
                    e.EmployeeCode.ToLower().Contains(search) ||
                    e.CNIC.Contains(search) ||
                    e.Phone.Contains(search));
            }

            var selected = (CmbStatus.SelectedItem as ComboBoxItem)?.Content?.ToString();
            if (selected != "All" && !string.IsNullOrEmpty(selected))
            {
                if (Enum.TryParse<EmployeeStatus>(selected, out var status))
                    filtered = filtered.Where(e => e.Status == status);
            }

            var list = filtered.ToList();
            DgEmployees.ItemsSource = list;
            TxtEmpCount.Text = list.Count.ToString();
            TxtFooter.Text = $"Showing {list.Count} of {_allEmployees.Count} employees";
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!_isLoaded) return;
            ApplyFilter();
        }

        private void CmbStatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!_isLoaded) return;
            ApplyFilter();
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            TxtSearch.Text = string.Empty;
            LoadEmployees();
        }

        private void BtnAddEmployee_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Dialogs.AddEditEmployeeDialog();
            if (dialog.ShowDialog() == true)
                LoadEmployees();
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int id)
            {
                var emp = _empService.GetById(id);
                if (emp != null)
                {
                    var dialog = new Dialogs.AddEditEmployeeDialog(emp);
                    if (dialog.ShowDialog() == true)
                        LoadEmployees();
                }
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int id)
            {
                var result = MessageBox.Show(
                    "Are you sure you want to terminate this employee?",
                    "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    _empService.Delete(id);
                    LoadEmployees();
                }
            }
        }

        private void DgEmployees_SelectionChanged(object sender, SelectionChangedEventArgs e) { }
    }
}