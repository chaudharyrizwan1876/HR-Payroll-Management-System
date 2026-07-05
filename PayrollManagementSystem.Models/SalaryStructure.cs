namespace PayrollManagementSystem.Models
{
    public class SalaryStructure
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }

        // Earnings
        public decimal BasicSalary { get; set; }
        public decimal HouseAllowance { get; set; }
        public decimal TransportAllowance { get; set; }
        public decimal MedicalAllowance { get; set; }
        public decimal OtherAllowances { get; set; }

        // Deductions
        public decimal EOBI { get; set; }
        public decimal PESSI { get; set; }
        public decimal IncomeTax { get; set; }

        public decimal GrossSalary => BasicSalary + HouseAllowance +
                                      TransportAllowance + MedicalAllowance +
                                      OtherAllowances;

        public decimal TotalDeductions => EOBI + PESSI + IncomeTax;
        public decimal NetSalary => GrossSalary - TotalDeductions;

        public DateTime EffectiveFrom { get; set; } = DateTime.Now;
    }
}