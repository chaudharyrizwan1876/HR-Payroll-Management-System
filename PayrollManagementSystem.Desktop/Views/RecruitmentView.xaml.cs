using Microsoft.EntityFrameworkCore;
using System.Windows;
using System.Windows.Controls;
using PayrollManagementSystem.Models;

namespace PayrollManagementSystem.Desktop.Views
{
    public partial class RecruitmentView : UserControl
    {
        private int? _selectedJobId = null;
        private bool _isLoaded = false;

        public RecruitmentView()
        {
            InitializeComponent();
            Loaded += (s, e) => { _isLoaded = true; LoadJobs(); };
        }

        private void LoadJobs()
        {
            using var db = new PayrollManagementSystem.Data.AppDbContext();
            var jobs = db.Recruitments
                .Include(r => r.Department)
                .Include(r => r.Candidates)
                .OrderByDescending(r => r.PostedOn)
                .ToList();

            DgJobs.ItemsSource = jobs;
            TxtJobFooter.Text = $"Total {jobs.Count} job postings";
        }

        private void LoadCandidates(int jobId)
        {
            using var db = new PayrollManagementSystem.Data.AppDbContext();
            var candidates = db.Candidates
                .Where(c => c.RecruitmentId == jobId)
                .OrderByDescending(c => c.AppliedOn)
                .ToList();

            DgCandidates.ItemsSource = candidates;
            TxtCandidateFooter.Text = $"Total {candidates.Count} candidates";
        }

        private void DgJobs_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!_isLoaded) return;
            if (DgJobs.SelectedItem is Recruitment job)
            {
                _selectedJobId = job.Id;
                TxtSelectedJob.Text = $"Candidates for: {job.JobTitle}";
                BtnAddCandidate.IsEnabled = true;
                LoadCandidates(job.Id);
            }
        }

        private void BtnPostJob_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Dialogs.PostJobDialog();
            if (dialog.ShowDialog() == true)
                LoadJobs();
        }

        private void BtnAddCandidate_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedJobId == null) return;
            var dialog = new Dialogs.AddCandidateDialog(_selectedJobId.Value);
            if (dialog.ShowDialog() == true)
                LoadCandidates(_selectedJobId.Value);
        }

        private void BtnUpdateStage_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int id)
            {
                using var db = new PayrollManagementSystem.Data.AppDbContext();
                var candidate = db.Candidates.Find(id);
                if (candidate == null) return;

                var stages = new[] { "Applied", "Shortlisted", "Interview", "Hired", "Rejected" };
                var current = candidate.Stage.ToString();
                var next = stages.SkipWhile(s => s != current).Skip(1).FirstOrDefault() ?? current;

                var result = MessageBox.Show(
                    $"Move candidate to: {next}?",
                    "Update Stage", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    candidate.Stage = Enum.Parse<CandidateStage>(next);
                    db.SaveChanges();
                    if (_selectedJobId.HasValue)
                        LoadCandidates(_selectedJobId.Value);
                }
            }
        }
    }
}