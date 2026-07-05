using Microsoft.EntityFrameworkCore;
using PayrollManagementSystem.Models;

namespace PayrollManagementSystem.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Designation> Designations { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<LeaveRequest> LeaveRequests { get; set; }
        public DbSet<SalaryStructure> SalaryStructures { get; set; }
        public DbSet<SalarySlip> SalarySlips { get; set; }
        public DbSet<LoanRecord> LoanRecords { get; set; }
        public DbSet<Appraisal> Appraisals { get; set; }
        public DbSet<AppUser> AppUsers { get; set; }
        public DbSet<Recruitment> Recruitments { get; set; }
        public DbSet<Candidate> Candidates { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string dbPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "PayrollSystem.db"
            );
            optionsBuilder
                .UseSqlite($"Data Source={dbPath}")
                .ConfigureWarnings(w => w.Ignore(
                    Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Employee
            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Department)
                .WithMany(d => d.Employees)
                .HasForeignKey(e => e.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Designation)
                .WithMany(d => d.Employees)
                .HasForeignKey(e => e.DesignationId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Employee>()
                .HasOne(e => e.SalaryStructure)
                .WithOne(s => s.Employee)
                .HasForeignKey<SalaryStructure>(s => s.EmployeeId);

            // AppUser → Employee
            modelBuilder.Entity<AppUser>()
                .HasOne(u => u.Employee)
                .WithMany()
                .HasForeignKey(u => u.EmployeeId)
                .OnDelete(DeleteBehavior.SetNull);

            // Decimal precision
            modelBuilder.Entity<SalaryStructure>(e =>
            {
                e.Property(s => s.BasicSalary).HasColumnType("decimal(18,2)");
                e.Property(s => s.HouseAllowance).HasColumnType("decimal(18,2)");
                e.Property(s => s.TransportAllowance).HasColumnType("decimal(18,2)");
                e.Property(s => s.MedicalAllowance).HasColumnType("decimal(18,2)");
                e.Property(s => s.OtherAllowances).HasColumnType("decimal(18,2)");
                e.Property(s => s.EOBI).HasColumnType("decimal(18,2)");
                e.Property(s => s.PESSI).HasColumnType("decimal(18,2)");
                e.Property(s => s.IncomeTax).HasColumnType("decimal(18,2)");
            });

            modelBuilder.Entity<SalarySlip>(e =>
            {
                e.Property(s => s.BasicSalary).HasColumnType("decimal(18,2)");
                e.Property(s => s.GrossSalary).HasColumnType("decimal(18,2)");
                e.Property(s => s.NetSalary).HasColumnType("decimal(18,2)");
                e.Property(s => s.TotalDeductions).HasColumnType("decimal(18,2)");
                e.Property(s => s.LoanDeduction).HasColumnType("decimal(18,2)");
                e.Property(s => s.EOBI).HasColumnType("decimal(18,2)");
                e.Property(s => s.PESSI).HasColumnType("decimal(18,2)");
                e.Property(s => s.IncomeTax).HasColumnType("decimal(18,2)");
            });

            modelBuilder.Entity<LoanRecord>(e =>
            {
                e.Property(l => l.LoanAmount).HasColumnType("decimal(18,2)");
                e.Property(l => l.MonthlyInstallment).HasColumnType("decimal(18,2)");
                e.Property(l => l.RemainingAmount).HasColumnType("decimal(18,2)");
            });

            modelBuilder.Entity<Appraisal>(e =>
            {
                e.Property(a => a.TechnicalSkills).HasColumnType("decimal(5,2)");
                e.Property(a => a.Communication).HasColumnType("decimal(5,2)");
                e.Property(a => a.Teamwork).HasColumnType("decimal(5,2)");
                e.Property(a => a.Punctuality).HasColumnType("decimal(5,2)");
                e.Property(a => a.Leadership).HasColumnType("decimal(5,2)");
            });
        }
    }
}