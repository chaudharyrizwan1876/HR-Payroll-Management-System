using System.Windows;
using System.Windows.Controls;
using PayrollManagementSystem.Models;
using PayrollManagementSystem.Services;

namespace PayrollManagementSystem.Desktop.Dialogs
{
    public class AttendanceRow
    {
        public int EmployeeId { get; set; }
        public string EmployeeCode { get; set; } = "";
        public string FullName { get; set; } = "";
        public string SelectedStatus { get; set; } = "Present";
        public string CheckIn { get; set; } = "09:00";
        public string CheckOut { get; set; } = "17:00";
    }

    public partial class MarkAttendanceDialog : Window
    {
        private readonly AttendanceService _attService = new();
        private readonly EmployeeService _empService = new();
        private readonly DateTime _date;
        private List<AttendanceRow> _rows = new();

        public MarkAttendanceDialog(DateTime date)
        {
            InitializeComponent();
            _date = date;
            TxtTitle.Text = $"Mark Attendance — {date:dddd, dd MMM yyyy}";
            Loaded += Dialog_Loaded;
        }

        private void Dialog_Loaded(object sender, RoutedEventArgs e)
        {
            var employees = _empService.GetAll()
                .Where(emp => emp.Status == EmployeeStatus.Active)
                .ToList();

            // Existing attendance us date ki load karo
            var existingRecords = _attService.GetByDate(_date);

            _rows = employees.Select(emp =>
            {
                // Check karo is employee ki attendance already hai is date ke liye
                var existing = existingRecords
                    .FirstOrDefault(a => a.EmployeeId == emp.Id);

                if (existing != null)
                {
                    // Existing attendance show karo
                    return new AttendanceRow
                    {
                        EmployeeId = emp.Id,
                        EmployeeCode = emp.EmployeeCode,
                        FullName = emp.FullName,
                        SelectedStatus = existing.Status.ToString(),
                        CheckIn = existing.CheckIn?.ToString(@"hh\:mm") ?? "09:00",
                        CheckOut = existing.CheckOut?.ToString(@"hh\:mm") ?? "17:00"
                    };
                }
                else
                {
                    // Naya employee — default values
                    return new AttendanceRow
                    {
                        EmployeeId = emp.Id,
                        EmployeeCode = emp.EmployeeCode,
                        FullName = emp.FullName,
                        SelectedStatus = "Present",
                        CheckIn = "09:00",
                        CheckOut = "17:00"
                    };
                }
            }).ToList();

            DgMark.ItemsSource = _rows;
        }

        private void BtnMarkAllPresent_Click(object sender, RoutedEventArgs e)
        {
            foreach (var row in _rows)
                row.SelectedStatus = "Present";
            DgMark.ItemsSource = null;
            DgMark.ItemsSource = _rows;
        }

        private void BtnMarkAllAbsent_Click(object sender, RoutedEventArgs e)
        {
            foreach (var row in _rows)
                row.SelectedStatus = "Absent";
            DgMark.ItemsSource = null;
            DgMark.ItemsSource = _rows;
        }

        private void BtnMarkAllHalfDay_Click(object sender, RoutedEventArgs e)
        {
            foreach (var row in _rows)
                row.SelectedStatus = "HalfDay";
            DgMark.ItemsSource = null;
            DgMark.ItemsSource = _rows;
        }

        private void BtnMarkAllLeave_Click(object sender, RoutedEventArgs e)
        {
            foreach (var row in _rows)
                row.SelectedStatus = "OnLeave";
            DgMark.ItemsSource = null;
            DgMark.ItemsSource = _rows;
        }

        private void BtnMarkAllHoliday_Click(object sender, RoutedEventArgs e)
        {
            foreach (var row in _rows)
                row.SelectedStatus = "Holiday";
            DgMark.ItemsSource = null;
            DgMark.ItemsSource = _rows;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            foreach (var row in _rows)
            {
                Enum.TryParse<AttendanceStatus>(row.SelectedStatus, out var status);

                TimeSpan? checkIn = null;
                TimeSpan? checkOut = null;

                if (TimeSpan.TryParse(row.CheckIn, out var ci))
                    checkIn = ci;
                if (TimeSpan.TryParse(row.CheckOut, out var co))
                    checkOut = co;

                // MarkAttendance already update karta hai agar record exist kare
                _attService.MarkAttendance(new Attendance
                {
                    EmployeeId = row.EmployeeId,
                    Date = _date,
                    Status = status,
                    CheckIn = checkIn,
                    CheckOut = checkOut
                });
            }

            MessageBox.Show("Attendance saved successfully!",
                "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
            => DialogResult = false;
    }
}