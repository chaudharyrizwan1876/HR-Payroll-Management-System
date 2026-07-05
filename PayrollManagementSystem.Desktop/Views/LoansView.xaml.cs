using Microsoft.EntityFrameworkCore;
using System.Windows;
using System.Windows.Controls;
using PayrollManagementSystem.Services;

namespace PayrollManagementSystem.Desktop.Views
{
    public partial class LoansView : UserControl
    {
        private readonly LoanService _loanService = new();

        public LoansView()
        {
            InitializeComponent();
            Loaded += (s, e) => LoadLoans();
        }

        private void LoadLoans()
        {
            using var db = new PayrollManagementSystem.Data.AppDbContext();
            var loans = db.LoanRecords
                .Include(l => l.Employee)
                .OrderByDescending(l => l.IssuedDate)
                .ToList();

            DgLoans.ItemsSource = loans;

            TxtActiveLoans.Text = loans.Count(l =>
                l.Status == PayrollManagementSystem.Models.LoanStatus.Active).ToString();
            TxtOutstanding.Text = $"Rs {_loanService.GetTotalOutstanding():N0}";
            TxtPaidLoans.Text = loans.Count(l =>
                l.Status == PayrollManagementSystem.Models.LoanStatus.Paid).ToString();
            TxtFooter.Text = $"Total {loans.Count} loan records";
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
            => LoadLoans();

        private void BtnIssueLoan_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Dialogs.IssueLoanDialog();
            if (dialog.ShowDialog() == true)
                LoadLoans();
        }
    }
}