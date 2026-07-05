using System.Windows;
using System.Windows.Controls;
using PayrollManagementSystem.Services;

namespace PayrollManagementSystem.Desktop.Views
{
    public class AlertDisplayItem
    {
        public string AlertType { get; set; } = "";
        public string Description { get; set; } = "";
        public string Severity { get; set; } = "";
        public string AlertIcon { get; set; } = "";
        public string AlertBg { get; set; } = "";
        public string AlertFg { get; set; } = "";
    }

    public class PatternDisplayItem
    {
        public string EmployeeName { get; set; } = "";
        public string EmployeeCode { get; set; } = "";
        public string Department { get; set; } = "";
        public string AttendanceRateText { get; set; } = "";
        public string LateRateText { get; set; } = "";
        public string MondayFridayPattern { get; set; } = "";
        public string OverallStatus { get; set; } = "";
        public string StatusColor { get; set; } = "";
        public string StatusBadgeBg { get; set; } = "";
        public List<AlertDisplayItem> AlertsDisplay { get; set; } = new();
        public string Initial { get; set; } = "";
    }

    public partial class AttendancePatternView : UserControl
    {
        private readonly AttendancePatternService _patternService = new();

        public AttendancePatternView()
        {
            InitializeComponent();
        }

        private async void BtnAnalyze_Click(object sender, RoutedEventArgs e)
        {
            BtnAnalyze.IsEnabled = false;
            BtnAnalyze.Content = "⏳ Analyzing...";
            TxtTitle.Text = "Detecting attendance patterns and anomalies...";

            try
            {
                var results = await System.Threading.Tasks.Task.Run(
                    () => _patternService.AnalyzePatterns());

                if (results.Count == 0)
                {
                    TxtTitle.Text = "No attendance data found — mark attendance first";
                    return;
                }

                var displayItems = results.Select(r => new PatternDisplayItem
                {
                    EmployeeName = r.EmployeeName,
                    EmployeeCode = r.EmployeeCode,
                    Department = r.Department,
                    AttendanceRateText = $"{r.AttendanceRate:F0}%",
                    LateRateText = $"{r.LateArrivalRate:F0}%",
                    MondayFridayPattern = r.MondayFridayPattern,
                    OverallStatus = r.OverallStatus,
                    StatusColor = r.StatusColor,
                    StatusBadgeBg = r.OverallStatus switch
                    {
                        "Critical" => "#FFF5F5",
                        "Warning"  => "#FFF9F0",
                        "Excellent" => "#F0FFF4",
                        _ => "#F0F2F5"
                    },
                    Initial = r.EmployeeName.Length > 0
                        ? r.EmployeeName.Substring(0, 1) : "?",
                    AlertsDisplay = r.Alerts.Select(a => new AlertDisplayItem
                    {
                        AlertType = a.AlertType,
                        Description = a.Description,
                        Severity = a.Severity,
                        AlertIcon = a.Severity switch
                        {
                            "High" => "🔴",
                            "Medium" => "🟡",
                            "Low" => "🔵",
                            "Good" => "🟢",
                            _ => "⚪"
                        },
                        AlertBg = a.Severity switch
                        {
                            "High" => "#FFF5F5",
                            "Medium" => "#FFF9F0",
                            "Good" => "#F0FFF4",
                            _ => "#F0F8FF"
                        },
                        AlertFg = a.Severity switch
                        {
                            "High" => "#A32D2D",
                            "Medium" => "#856404",
                            "Good" => "#3B6D11",
                            _ => "#185FA5"
                        }
                    }).ToList()
                }).ToList();

                PatternList.ItemsSource = displayItems;

                TxtCritical.Text = results.Count(r => r.OverallStatus == "Critical").ToString();
                TxtWarning.Text = results.Count(r => r.OverallStatus == "Warning").ToString();
                TxtNormal.Text = results.Count(r => r.OverallStatus == "Normal").ToString();
                TxtExcellent.Text = results.Count(r => r.OverallStatus == "Excellent").ToString();

                TxtTitle.Text = $"Analysis complete — {results.Count} employees analyzed";
            }
            catch (Exception ex)
            {
                var inner = ex;
                while (inner.InnerException != null) inner = inner.InnerException;
                MessageBox.Show($"Error: {inner.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                TxtTitle.Text = "Error occurred during analysis";
            }
            finally
            {
                BtnAnalyze.IsEnabled = true;
                BtnAnalyze.Content = "▶  Analyze Patterns";
            }
        }
    }
}