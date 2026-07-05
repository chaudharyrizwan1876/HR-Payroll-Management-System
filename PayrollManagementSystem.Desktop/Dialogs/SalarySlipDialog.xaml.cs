using System.Windows;
using PayrollManagementSystem.Models;

namespace PayrollManagementSystem.Desktop.Dialogs
{
    public partial class SalarySlipDialog : Window
    {
        private readonly SalarySlip _slip;

        public SalarySlipDialog(SalarySlip slip)
        {
            InitializeComponent();
            _slip = slip;
            Loaded += Dialog_Loaded;
        }

        private void Dialog_Loaded(object sender, RoutedEventArgs e)
        {
            var monthName = System.Globalization.CultureInfo
                .CurrentCulture.DateTimeFormat.GetMonthName(_slip.Month);

            TxtPeriod.Text = $"Salary Slip — {monthName} {_slip.Year}";
            TxtEmpName.Text = _slip.Employee?.FullName ?? "";
            TxtEmpCode.Text = _slip.Employee?.EmployeeCode ?? "";
            TxtDept.Text = _slip.Employee?.Department?.Name ?? "";
            TxtPresentDays.Text = $"{_slip.PresentDays} days";

            TxtBasic.Text = $"Rs {_slip.BasicSalary:N0}";
            TxtHouse.Text = $"Rs {_slip.HouseAllowance:N0}";
            TxtTransport.Text = $"Rs {_slip.TransportAllowance:N0}";
            TxtGross.Text = $"Rs {_slip.GrossSalary:N0}";

            TxtTax.Text = $"- Rs {_slip.IncomeTax:N0}";
            TxtEOBI.Text = $"- Rs {_slip.EOBI:N0}";
            TxtLoan.Text = $"- Rs {_slip.LoanDeduction:N0}";
            TxtTotalDed.Text = $"- Rs {_slip.TotalDeductions:N0}";

            TxtNet.Text = $"Rs {_slip.NetSalary:N0}";
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
            => Close();

        private void BtnPrint_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Print feature will be added with QuestPDF in next update.",
                "Coming Soon", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}