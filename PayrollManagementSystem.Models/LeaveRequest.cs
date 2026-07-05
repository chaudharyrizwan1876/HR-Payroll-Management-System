namespace PayrollManagementSystem.Models
{
    public class LeaveRequest
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }
        public LeaveType LeaveType { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public int TotalDays => (ToDate - FromDate).Days + 1;
        public string Reason { get; set; } = string.Empty;
        public LeaveStatus Status { get; set; } = LeaveStatus.Pending;
        public string ApprovedBy { get; set; } = string.Empty;
        public DateTime AppliedOn { get; set; } = DateTime.Now;
    }

    public enum LeaveType
    {
        Annual,
        Sick,
        Casual,
        Maternity,
        Unpaid
    }

    public enum LeaveStatus
    {
        Pending,
        Approved,
        Rejected,
        Cancelled
    }
}