using System.Windows;
using System.Windows.Controls;
using PayrollManagementSystem.Services;

namespace PayrollManagementSystem.Desktop.Views
{
    public class CandidateScoreDisplay
    {
        public string CandidateName { get; set; } = "";
        public string JobTitle { get; set; } = "";
        public string Department { get; set; } = "";
        public string Stage { get; set; } = "";
        public string FitLevel { get; set; } = "";
        public string FitScoreText { get; set; } = "";
        public string StrengthsText { get; set; } = "";
        public string ConcernsText { get; set; } = "";
        public string Recommendation { get; set; } = "";
        public double ScoreBarWidth { get; set; }
        public string Initial => CandidateName.Length > 0
            ? CandidateName.Substring(0, 1) : "?";
    }

    public partial class RecruitmentScoringView : UserControl
    {
        private readonly RecruitmentScoringService _scoringService = new();

        public RecruitmentScoringView()
        {
            InitializeComponent();
        }

        private async void BtnScore_Click(object sender, RoutedEventArgs e)
        {
            BtnScore.IsEnabled = false;
            BtnScore.Content = "⏳ Scoring...";
            TxtTitle.Text = "Analyzing candidates and calculating fit scores...";

            try
            {
                var results = await System.Threading.Tasks.Task.Run(
                    () => _scoringService.ScoreAllCandidates());

                if (results.Count == 0)
                {
                    TxtTitle.Text = "No candidates found — add candidates via Recruitment screen first";
                    return;
                }

                var displayItems = results.Select(r => new CandidateScoreDisplay
                {
                    CandidateName = r.CandidateName,
                    JobTitle = r.JobTitle,
                    Department = r.Department,
                    Stage = r.Stage,
                    FitLevel = r.FitLevel,
                    FitScoreText = $"{r.FitScore:F0}%",
                    StrengthsText = string.Join(" • ", r.Strengths.Take(2)),
                    ConcernsText = string.Join(" • ", r.Concerns.Take(1)),
                    Recommendation = r.Recommendation,
                    ScoreBarWidth = Math.Max(4, r.FitScore * 0.9)
                }).ToList();

                ScoreList.ItemsSource = displayItems;

                TxtTotal.Text = results.Count.ToString();
                TxtExcellent.Text = results.Count(r => r.FitLevel == "Excellent").ToString();
                TxtGood.Text = results.Count(r => r.FitLevel == "Good").ToString();
                TxtLow.Text = results.Count(r =>
                    r.FitLevel == "Average" || r.FitLevel == "Poor").ToString();

                TxtTitle.Text = $"Scoring complete — {results.Count} candidates ranked";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                TxtTitle.Text = "Error occurred during scoring";
            }
            finally
            {
                BtnScore.IsEnabled = true;
                BtnScore.Content = "▶  Score Candidates";
            }
        }
    }
}