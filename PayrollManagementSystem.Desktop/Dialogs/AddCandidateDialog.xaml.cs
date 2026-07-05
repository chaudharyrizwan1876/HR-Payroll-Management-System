using System.Windows;
using PayrollManagementSystem.Models;

namespace PayrollManagementSystem.Desktop.Dialogs
{
    public partial class AddCandidateDialog : Window
    {
        private readonly int _recruitmentId;

        public AddCandidateDialog(int recruitmentId)
        {
            InitializeComponent();
            _recruitmentId = recruitmentId;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtName.Text))
            {
                MessageBox.Show("Please enter candidate name.",
                    "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var candidate = new Candidate
            {
                RecruitmentId = _recruitmentId,
                FullName = TxtName.Text.Trim(),
                Email = TxtEmail.Text.Trim(),
                Phone = TxtPhone.Text.Trim(),
                Notes = TxtNotes.Text.Trim(),
                Stage = CandidateStage.Applied,
                AppliedOn = DateTime.Now
            };

            using var db = new PayrollManagementSystem.Data.AppDbContext();
            db.Candidates.Add(candidate);
            db.SaveChanges();

            MessageBox.Show("Candidate added successfully!",
                "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
            => DialogResult = false;
    }
}