namespace PayrollManagementSystem.Models
{
    public class LoanRecord
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }

        public decimal LoanAmount { get; set; }
        public decimal MonthlyInstallment { get; set; }
        public decimal RemainingAmount { get; set; }
        public int TotalInstallments { get; set; }
        public int PaidInstallments { get; set; }

        public DateTime IssuedDate { get; set; } = DateTime.Now;
        public LoanStatus Status { get; set; } = LoanStatus.Active;
        public string Remarks { get; set; } = string.Empty;
    }

    public enum LoanStatus
    {
        Active,
        Paid,
        Cancelled
    }
}