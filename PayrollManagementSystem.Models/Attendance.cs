namespace PayrollManagementSystem.Models
{
    public class Attendance
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan? CheckIn { get; set; }
        public TimeSpan? CheckOut { get; set; }
        public AttendanceStatus Status { get; set; } = AttendanceStatus.Present;
        public string Remarks { get; set; } = string.Empty;
    }

    public enum AttendanceStatus
    {
        Present,
        Absent,
        HalfDay,
        OnLeave,
        Holiday
    }
}