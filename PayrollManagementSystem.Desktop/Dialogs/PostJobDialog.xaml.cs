using System.Windows;
using PayrollManagementSystem.Models;
using PayrollManagementSystem.Services;

namespace PayrollManagementSystem.Desktop.Dialogs
{
    public partial class PostJobDialog : Window
    {
        private readonly DepartmentService _deptService = new();

        public PostJobDialog()
        {
            InitializeComponent();
            Loaded += Dialog_Loaded;
        }

        private void Dialog_Loaded(object sender, RoutedEventArgs e)
        {
            CmbDepartment.ItemsSource = _deptService.GetAll();
            DpPosted.SelectedDate = DateTime.Today;
            DpDeadline.SelectedDate = DateTime.Today.AddDays(30);
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtJobTitle.Text))
            {
                MessageBox.Show("Please enter job title.",
                    "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (CmbDepartment.SelectedValue == null)
            {
                MessageBox.Show("Please select a department.",
                    "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var job = new Recruitment
            {
                JobTitle = TxtJobTitle.Text.Trim(),
                DepartmentId = (int)CmbDepartment.SelectedValue,
                Description = TxtDescription.Text.Trim(),
                PostedOn = DpPosted.SelectedDate ?? DateTime.Today,
                Deadline = DpDeadline.SelectedDate ?? DateTime.Today.AddDays(30),
                Status = RecruitmentStatus.Open
            };

            using var db = new PayrollManagementSystem.Data.AppDbContext();
            db.Recruitments.Add(job);
            db.SaveChanges();

            MessageBox.Show("Job posted successfully!",
                "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
            => DialogResult = false;
    }
}