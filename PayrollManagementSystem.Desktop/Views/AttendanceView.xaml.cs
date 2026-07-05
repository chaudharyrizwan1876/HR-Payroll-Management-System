using System.Windows;
using System.Windows.Controls;
using PayrollManagementSystem.Models;
using PayrollManagementSystem.Services;

namespace PayrollManagementSystem.Desktop.Views
{
    public partial class AttendanceView : UserControl
    {
        private readonly AttendanceService _attService = new();
        private readonly EmployeeService _empService = new();
        private readonly DepartmentService _deptService = new();
        private bool _isLoaded = false;

        public AttendanceView()
        {
            InitializeComponent();
            Loaded += AttendanceView_Loaded;
        }

        private void AttendanceView_Loaded(object sender, RoutedEventArgs e)
        {
            _isLoaded = true;

            // Set today
            DpAttDate.SelectedDate = DateTime.Today;

            // Load departments
            var depts = _deptService.GetAll();
            depts.Insert(0, new Department { Id = 0, Name = "All Departments" });
            CmbDeptFilter.ItemsSource = depts;
            CmbDeptFilter.DisplayMemberPath = "Name";
            CmbDeptFilter.SelectedValuePath = "Id";
            CmbDeptFilter.SelectedIndex = 0;

            LoadAttendance();
        }

        private void LoadAttendance()
        {
            if (!_isLoaded) return;

            var date = DpAttDate.SelectedDate ?? DateTime.Today;
            var records = _attService.GetByDate(date);

            // Department filter
            if (CmbDeptFilter.SelectedValue is int deptId && deptId != 0)
                records = records.Where(a => a.Employee?.DepartmentId == deptId).ToList();

            DgAttendance.ItemsSource = records;

            // Stats
            TxtPresent.Text = records.Count(r => r.Status == AttendanceStatus.Present).ToString();
            TxtAbsent.Text = records.Count(r => r.Status == AttendanceStatus.Absent).ToString();
            TxtLeave.Text = records.Count(r => r.Status == AttendanceStatus.OnLeave).ToString();
            TxtTotal.Text = records.Count.ToString();
            TxtFooter.Text = $"Showing {records.Count} records for {date:dd MMM yyyy}";
        }

        private void DpAttDate_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (!_isLoaded) return;
            LoadAttendance();
        }

        private void CmbDeptFilter_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (!_isLoaded) return;
            LoadAttendance();
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
            => LoadAttendance();

        private void BtnMarkAttendance_Click(object sender, RoutedEventArgs e)
        {
            var date = DpAttDate.SelectedDate ?? DateTime.Today;
            var dialog = new Dialogs.MarkAttendanceDialog(date);
            if (dialog.ShowDialog() == true)
                LoadAttendance();
        }
    }
}