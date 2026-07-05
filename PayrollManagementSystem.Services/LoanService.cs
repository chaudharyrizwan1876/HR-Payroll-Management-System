using Microsoft.EntityFrameworkCore;
using PayrollManagementSystem.Data;
using PayrollManagementSystem.Models;

namespace PayrollManagementSystem.Services
{
    public class LoanService
    {
        public bool AddLoan(LoanRecord loan)
        {
            try
            {
                using var db = DatabaseHelper.CreateContext();
                loan.RemainingAmount = loan.LoanAmount;
                loan.PaidInstallments = 0;
                db.LoanRecords.Add(loan);
                db.SaveChanges();
                return true;
            }
            catch { return false; }
        }

        public List<LoanRecord> GetByEmployee(int employeeId)
        {
            using var db = DatabaseHelper.CreateContext();
            return db.LoanRecords
                .Where(l => l.EmployeeId == employeeId)
                .OrderByDescending(l => l.IssuedDate)
                .ToList();
        }

        public List<LoanRecord> GetAllActive()
        {
            using var db = DatabaseHelper.CreateContext();
            return db.LoanRecords
                .Include(l => l.Employee)
                .Where(l => l.Status == LoanStatus.Active)
                .ToList();
        }

        public decimal GetTotalOutstanding()
        {
            using var db = DatabaseHelper.CreateContext();
            return db.LoanRecords
                .Where(l => l.Status == LoanStatus.Active)
                .Sum(l => l.RemainingAmount);
        }

        public bool UpdateLoan(LoanRecord loan)
        {
            try
            {
                using var db = DatabaseHelper.CreateContext();
                db.LoanRecords.Update(loan);
                db.SaveChanges();
                return true;
            }
            catch { return false; }
        }
    }
}