namespace PayrollManagementSystem.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string EmployeeCode { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FullName => $"{FirstName} {LastName}";
        public string CNIC { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public DateTime JoiningDate { get; set; }
        public DateTime? LeavingDate { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string ProfilePhoto { get; set; } = string.Empty;
        public EmployeeStatus Status { get; set; } = EmployeeStatus.Active;

        public int DepartmentId { get; set; }
        public Department? Department { get; set; }

        public int DesignationId { get; set; }
        public Designation? Designation { get; set; }

        public SalaryStructure? SalaryStructure { get; set; }
        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
        public ICollection<LeaveRequest> LeaveRequests { get; set; } = new List<LeaveRequest>();
        public ICollection<LoanRecord> Loans { get; set; } = new List<LoanRecord>();
        public ICollection<SalarySlip> SalarySlips { get; set; } = new List<SalarySlip>();
        public ICollection<Appraisal> Appraisals { get; set; } = new List<Appraisal>();
    }

    public enum EmployeeStatus
    {
        Active,
        OnLeave,
        Resigned,
        Terminated
    }
}