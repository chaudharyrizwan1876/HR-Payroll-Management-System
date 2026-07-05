using System.Windows;
using System.Windows.Controls;
using PayrollManagementSystem.Models;
using PayrollManagementSystem.Services;

namespace PayrollManagementSystem.Desktop.Dialogs
{
    public partial class IssueLoanDialog : Window
    {
        private readonly LoanService _loanService = new();
        private readonly EmployeeService _empService = new();

        public IssueLoanDialog()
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
            DpIssueDate.SelectedDate = DateTime.Today;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (CmbEmployee.SelectedValue == null)
            {
                MessageBox.Show("Please select an employee.",
                    "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(TxtAmount.Text, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Please enter a valid loan amount.",
                    "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(TxtEMI.Text, out decimal emi) || emi <= 0)
            {
                MessageBox.Show("Please enter a valid monthly EMI.",
                    "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(TxtInstallments.Text, out int installments) || installments <= 0)
            {
                MessageBox.Show("Please enter total installments.",
                    "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var loan = new LoanRecord
            {
                EmployeeId = (int)CmbEmployee.SelectedValue,
                LoanAmount = amount,
                MonthlyInstallment = emi,
                TotalInstallments = installments,
                RemainingAmount = amount,
                PaidInstallments = 0,
                IssuedDate = DpIssueDate.SelectedDate ?? DateTime.Today,
                Status = LoanStatus.Active,
                Remarks = TxtRemarks.Text.Trim()
            };

            _loanService.AddLoan(loan);

            MessageBox.Show("Loan issued successfully!",
                "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
            => DialogResult = false;
    }
}