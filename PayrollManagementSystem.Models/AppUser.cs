namespace PayrollManagementSystem.Models
{
    public class AppUser
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public UserRole Role { get; set; } = UserRole.Employee;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public int? EmployeeId { get; set; }
        public Employee? Employee { get; set; }
    }

    public enum UserRole
    {
        Admin,
        HR,
        Manager,
        Employee
    }
}