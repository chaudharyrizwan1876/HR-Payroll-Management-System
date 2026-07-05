using System.Windows;
using System.Windows.Controls;
using PayrollManagementSystem.Services;

namespace PayrollManagementSystem.Desktop.Views
{
    public class TrendDisplayItem
    {
        public string EmployeeName { get; set; } = "";
        public string EmployeeCode { get; set; } = "";
        public string Department { get; set; } = "";
        public string Initial => EmployeeName.Length > 0
            ? EmployeeName.Substring(0, 1) : "?";
        public string Trend { get; set; } = "";
        public string TrendIcon { get; set; } = "";
        public string CurrentScoreText { get; set; } = "";
        public string PredictedScoreText { get; set; } = "";
        public string Recommendation { get; set; } = "";
        public double ScoreBarWidth { get; set; }
    }

    public partial class PerformanceTrendView : UserControl
    {
        private readonly PerformanceTrendService _trendService = new();

        public PerformanceTrendView()
        {
            InitializeComponent();
        }

        private async void BtnPredict_Click(object sender, RoutedEventArgs e)
        {
            BtnPredict.IsEnabled = false;
            BtnPredict.Content = "⏳ Analyzing...";
            TxtTitle.Text = "Training ML model and predicting performance trends...";

            try
            {
                var results = await System.Threading.Tasks.Task.Run(
                    () => _trendService.PredictTrends());

                if (results.Count == 0)
                {
                    TxtTitle.Text = "No employee data available for prediction";
                    return;
                }

                var displayItems = results.Select(r => new TrendDisplayItem
                {
                    EmployeeName = r.EmployeeName,
                    EmployeeCode = r.EmployeeCode,
                    Department = r.Department,
                    Trend = r.Trend,
                    TrendIcon = r.TrendIcon,
                    CurrentScoreText = $"{r.CurrentScore:F1}",
                    PredictedScoreText = $"{r.PredictedScore:F1}",
                    Recommendation = r.Recommendation,
                    ScoreBarWidth = Math.Max(4, r.PredictedScore * 0.8)
                }).ToList();

                TrendList.ItemsSource = displayItems;

                TxtDeclining.Text = results.Count(r => r.Trend == "Declining").ToString();
                TxtStable.Text = results.Count(r => r.Trend == "Stable").ToString();
                TxtImproving.Text = results.Count(r => r.Trend == "Improving").ToString();

                TxtTitle.Text = $"Analysis complete — {results.Count} employees evaluated";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                TxtTitle.Text = "Error occurred during prediction";
            }
            finally
            {
                BtnPredict.IsEnabled = true;
                BtnPredict.Content = "▶  Predict Trends";
            }
        }
    }
}