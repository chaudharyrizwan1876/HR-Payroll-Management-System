using System.Windows;
using System.Windows.Controls;
using PayrollManagementSystem.Services;

namespace PayrollManagementSystem.Desktop.Views
{
    public class AnomalyDisplayItem
    {
        public string EmployeeName { get; set; } = "";
        public string EmployeeCode { get; set; } = "";
        public string Department { get; set; } = "";
        public string AnomalyType { get; set; } = "";
        public string Description { get; set; } = "";
        public string Severity { get; set; } = "";
        public string AmountText { get; set; } = "";
        public string AnomalyIcon => AnomalyType switch
        {
            "Ghost Employee" => "👻",
            "Overpayment" => "💸",
            "Under-Paid" => "📉",
            "Duplicate Slip" => "📋",
            "Excessive Loan" => "🪙",
            _ => "⚠️"
        };
    }

    public partial class PayrollAnomalyView : UserControl
    {
        private readonly PayrollAnomalyService _anomalyService = new();

        public PayrollAnomalyView()
        {
            InitializeComponent();
        }

        private async void BtnScan_Click(object sender, RoutedEventArgs e)
        {
            BtnScan.IsEnabled = false;
            BtnScan.Content = "⏳ Scanning...";
            TxtTitle.Text = "Scanning payroll data for anomalies...";

            try
            {
                var results = await System.Threading.Tasks.Task.Run(
                    () => _anomalyService.DetectAnomalies());

                if (results.Count == 0)
                {
                    TxtTitle.Text = "✅ No anomalies detected — payroll data looks clean!";
                    TxtTotal.Text = "0";
                    TxtHigh.Text = "0";
                    TxtMedium.Text = "0";
                    TxtAmount.Text = "Rs 0";
                    AnomalyList.ItemsSource = null;
                    return;
                }

                var displayItems = results.Select(r => new AnomalyDisplayItem
                {
                    EmployeeName = r.EmployeeName,
                    EmployeeCode = r.EmployeeCode,
                    Department = r.Department,
                    AnomalyType = r.AnomalyType,
                    Description = r.Description,
                    Severity = r.Severity,
                    AmountText = $"Rs {r.Amount:N0}"
                }).ToList();

                AnomalyList.ItemsSource = displayItems;

                TxtTotal.Text = results.Count.ToString();
                TxtHigh.Text = results.Count(r => r.Severity == "High").ToString();
                TxtMedium.Text = results.Count(r => r.Severity == "Medium").ToString();
                TxtAmount.Text = $"Rs {results.Sum(r => r.Amount):N0}";
                TxtTitle.Text = $"{results.Count} anomalies detected — review required";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                TxtTitle.Text = "Error occurred during scan";
            }
            finally
            {
                BtnScan.IsEnabled = true;
                BtnScan.Content = "🔍  Scan Payroll";
            }
        }
    }
}