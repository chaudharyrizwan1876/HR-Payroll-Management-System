using System.Windows;
using System.Windows.Controls;
using PayrollManagementSystem.Models;
using PayrollManagementSystem.Services;

namespace PayrollManagementSystem.Desktop.Dialogs
{
    public partial class AddAppraisalDialog : Window
    {
        private readonly EmployeeService _empService = new();

        public AddAppraisalDialog()
        {
            InitializeComponent();
            Loaded += Dialog_Loaded;
        }

        private void Dialog_Loaded(object sender, RoutedEventArgs e)
        {
            CmbEmployee.ItemsSource = _empService.GetAll()
                .Where(emp => emp.Status == EmployeeStatus.Active).ToList();

            var years = Enumerable.Range(DateTime.Now.Year - 2, 4).ToList();
            CmbYear.ItemsSource = years;
            CmbYear.SelectedItem = DateTime.Now.Year;
            CmbQuarter.SelectedIndex = 0;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (CmbEmployee.SelectedValue == null)
            {
                MessageBox.Show("Please select an employee.",
                    "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(TxtTechnical.Text, out decimal tech) ||
                !decimal.TryParse(TxtCommunication.Text, out decimal comm) ||
                !decimal.TryParse(TxtTeamwork.Text, out decimal team) ||
                !decimal.TryParse(TxtPunctuality.Text, out decimal punct) ||
                !decimal.TryParse(TxtLeadership.Text, out decimal lead))
            {
                MessageBox.Show("Please enter valid scores (0-100) for all fields.",
                    "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var appraisal = new Appraisal
            {
                EmployeeId = (int)CmbEmployee.SelectedValue,
                Year = (int)(CmbYear.SelectedItem ?? DateTime.Now.Year),
                Quarter = (CmbQuarter.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Q1",
                TechnicalSkills = tech,
                Communication = comm,
                Teamwork = team,
                Punctuality = punct,
                Leadership = lead,
                Comments = TxtComments.Text.Trim(),
                ReviewedBy = AuthService.CurrentUser?.Username ?? "Admin",
                ReviewDate = DateTime.Now
            };

            using var db = new PayrollManagementSystem.Data.AppDbContext();
            db.Appraisals.Add(appraisal);
            db.SaveChanges();

            MessageBox.Show("Performance review saved!",
                "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
            => DialogResult = false;
    }
}