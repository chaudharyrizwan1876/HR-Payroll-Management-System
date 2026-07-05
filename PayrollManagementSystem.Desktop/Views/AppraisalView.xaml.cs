using Microsoft.EntityFrameworkCore;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Globalization;

namespace PayrollManagementSystem.Desktop.Views
{
    public class ScoreConverter : IValueConverter
    {
        public static readonly ScoreConverter Instance = new();
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is decimal score)
            {
                if (score >= 80) return "High";
                if (score >= 50) return "Medium";
                return "Low";
            }
            return "Medium";
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    public partial class AppraisalView : UserControl
    {
        private bool _isLoaded = false;

        public AppraisalView()
        {
            InitializeComponent();
            Loaded += AppraisalView_Loaded;
        }

        private void AppraisalView_Loaded(object sender, RoutedEventArgs e)
        {
            var years = Enumerable.Range(DateTime.Now.Year - 3, 5).ToList();
            CmbYear.ItemsSource = years;
            CmbYear.SelectedItem = DateTime.Now.Year;
            _isLoaded = true;
            LoadAppraisals();
        }

        private void LoadAppraisals()
        {
            if (!_isLoaded) return;

            using var db = new PayrollManagementSystem.Data.AppDbContext();
            var query = db.Appraisals
                .Include(a => a.Employee)
                .ThenInclude(e => e!.Department)
                .AsQueryable();

            if (CmbYear.SelectedItem is int year)
                query = query.Where(a => a.Year == year);

            var quarterItem = CmbQuarter.SelectedItem as ComboBoxItem;
            if (quarterItem?.Tag is string quarter && quarter != "")
                query = query.Where(a => a.Quarter == quarter);

            var list = query.OrderByDescending(a => a.ReviewDate).ToList();
            DgAppraisals.ItemsSource = list;
            TxtFooter.Text = $"Total {list.Count} appraisal records";
        }

        private void Filter_Changed(object sender, SelectionChangedEventArgs e)
            => LoadAppraisals();

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
            => LoadAppraisals();

        private void BtnAddReview_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Dialogs.AddAppraisalDialog();
            if (dialog.ShowDialog() == true)
                LoadAppraisals();
        }
    }
}