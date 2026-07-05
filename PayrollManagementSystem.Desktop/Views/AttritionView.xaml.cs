using System.Windows;
using System.Windows.Controls;
using PayrollManagementSystem.Services;

namespace PayrollManagementSystem.Desktop.Views
{
    public class AttritionDisplayItem
    {
        public string EmployeeName { get; set; } = "";
        public string EmployeeCode { get; set; } = "";
        public string Department { get; set; } = "";
        public string Initial => EmployeeName.Length > 0 ? EmployeeName.Substring(0, 1) : "?";
        public string RiskLevel { get; set; } = "";
        public string RiskScoreText { get; set; } = "";
        public double BarWidth { get; set; }
        public string RiskFactorsText { get; set; } = "";
    }

    public partial class AttritionView : UserControl
    {
        private readonly AttritionMLService _mlService = new();

        public AttritionView()
        {
            InitializeComponent();
        }

        private async void BtnRunModel_Click(object sender, RoutedEventArgs e)
        {
            BtnRunModel.IsEnabled = false;
            BtnRunModel.Content = "⏳ Training Model...";
            TxtResultTitle.Text = "Training ML model on employee data — please wait...";

            try
            {
                var results = await System.Threading.Tasks.Task.Run(() => _mlService.PredictAll());

                if (results.Count == 0)
                {
                    TxtResultTitle.Text = "Not enough data to train model (minimum 10 employees needed)";
                    return;
                }

                var displayItems = results.Select(r => new AttritionDisplayItem
                {
                    EmployeeName = r.EmployeeName,
                    EmployeeCode = r.EmployeeCode,
                    Department = r.Department,
                    RiskLevel = r.RiskLevel,
                    RiskScoreText = $"{r.RiskScore:F0}% — {r.RiskLevel}",
                    BarWidth = Math.Max(5, r.RiskScore),
                    RiskFactorsText = string.Join(" • ", r.RiskFactors.Take(2))
                }).ToList();

                ResultsList.ItemsSource = displayItems;

                int high = results.Count(r => r.RiskLevel == "High");
                int medium = results.Count(r => r.RiskLevel == "Medium");
                int low = results.Count(r => r.RiskLevel == "Low");

                TxtHighRisk.Text = high.ToString();
                TxtMediumRisk.Text = medium.ToString();
                TxtLowRisk.Text = low.ToString();

                TxtResultTitle.Text = $"Analysis complete — {results.Count} employees evaluated";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error running ML model: {ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                TxtResultTitle.Text = "Error occurred during prediction";
            }
            finally
            {
                BtnRunModel.IsEnabled = true;
                BtnRunModel.Content = "▶  Run Prediction Model";
            }
        }
    }
}