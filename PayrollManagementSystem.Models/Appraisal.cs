namespace PayrollManagementSystem.Models
{
    public class Appraisal
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }

        public int Year { get; set; }
        public string Quarter { get; set; } = string.Empty;

        public decimal TechnicalSkills { get; set; }
        public decimal Communication { get; set; }
        public decimal Teamwork { get; set; }
        public decimal Punctuality { get; set; }
        public decimal Leadership { get; set; }

        public decimal OverallScore => (TechnicalSkills + Communication +
                                        Teamwork + Punctuality + Leadership) / 5;

        public string ReviewedBy { get; set; } = string.Empty;
        public string Comments { get; set; } = string.Empty;
        public DateTime ReviewDate { get; set; } = DateTime.Now;
    }
}