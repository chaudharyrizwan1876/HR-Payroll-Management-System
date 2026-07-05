using System.Windows;
using System.Windows.Controls;
using PayrollManagementSystem.Models;
using PayrollManagementSystem.Services;

namespace PayrollManagementSystem.Desktop.Dialogs
{
    public partial class ApplyLeaveDialog : Window
    {
        private readonly LeaveService _leaveService = new();
        private readonly EmployeeService _empService = new();

        public ApplyLeaveDialog()
        {
            InitializeComponent();
            Loaded += Dialog_Loaded;
        }

        private void Dialog_Loaded(object sender, RoutedEventArgs e)
        {
            var employees = _empService.GetAll()
                .Where(emp => emp.Status == EmployeeStatus.Active)
                .ToList();
            CmbEmployee.ItemsSource = employees;

            DpFrom.SelectedDate = DateTime.Today;
            DpTo.SelectedDate = DateTime.Today;
            CmbLeaveType.SelectedIndex = 0;
        }

        private void BtnSubmit_Click(object sender, RoutedEventArgs e)
        {
            if (CmbEmployee.SelectedValue == null)
            {
                MessageBox.Show("Please select an employee.",
                    "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (DpFrom.SelectedDate == null || DpTo.SelectedDate == null)
            {
                MessageBox.Show("Please select from and to dates.",
                    "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (DpTo.SelectedDate < DpFrom.SelectedDate)
            {
                MessageBox.Show("To date cannot be before from date.",
                    "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var leaveTypeStr = (CmbLeaveType.SelectedItem as ComboBoxItem)
                ?.Content?.ToString() ?? "Annual";
            Enum.TryParse<LeaveType>(leaveTypeStr, out var leaveType);

            var request = new LeaveRequest
            {
                EmployeeId = (int)CmbEmployee.SelectedValue,
                LeaveType = leaveType,
                FromDate = DpFrom.SelectedDate.Value,
                ToDate = DpTo.SelectedDate.Value,
                Reason = TxtReason.Text.Trim(),
                Status = LeaveStatus.Pending,
                AppliedOn = DateTime.Now
            };

            _leaveService.Apply(request);

            MessageBox.Show("Leave request submitted successfully!",
                "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
            => DialogResult = false;
    }
}