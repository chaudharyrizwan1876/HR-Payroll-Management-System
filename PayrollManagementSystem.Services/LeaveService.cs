using Microsoft.EntityFrameworkCore;
using PayrollManagementSystem.Data;
using PayrollManagementSystem.Models;

namespace PayrollManagementSystem.Services
{
    public class LeaveService
    {
        public bool Apply(LeaveRequest request)
        {
            try
            {
                using var db = DatabaseHelper.CreateContext();
                db.LeaveRequests.Add(request);
                db.SaveChanges();
                return true;
            }
            catch { return false; }
        }

        public bool Approve(int leaveId, string approvedBy)
        {
            try
            {
                using var db = DatabaseHelper.CreateContext();
                var leave = db.LeaveRequests.Find(leaveId);
                if (leave == null) return false;
                leave.Status = LeaveStatus.Approved;
                leave.ApprovedBy = approvedBy;
                db.SaveChanges();
                return true;
            }
            catch { return false; }
        }

        public bool Reject(int leaveId, string rejectedBy)
        {
            try
            {
                using var db = DatabaseHelper.CreateContext();
                var leave = db.LeaveRequests.Find(leaveId);
                if (leave == null) return false;
                leave.Status = LeaveStatus.Rejected;
                leave.ApprovedBy = rejectedBy;
                db.SaveChanges();
                return true;
            }
            catch { return false; }
        }

        public List<LeaveRequest> GetPending()
        {
            using var db = DatabaseHelper.CreateContext();
            return db.LeaveRequests
                .Include(l => l.Employee)
                .Where(l => l.Status == LeaveStatus.Pending)
                .OrderByDescending(l => l.AppliedOn)
                .ToList();
        }

        public List<LeaveRequest> GetByEmployee(int employeeId)
        {
            using var db = DatabaseHelper.CreateContext();
            return db.LeaveRequests
                .Where(l => l.EmployeeId == employeeId)
                .OrderByDescending(l => l.AppliedOn)
                .ToList();
        }

        public LeaveBalance GetBalance(int employeeId, int year)
        {
            using var db = DatabaseHelper.CreateContext();
            var approved = db.LeaveRequests
                .Where(l => l.EmployeeId == employeeId &&
                            l.Status == LeaveStatus.Approved &&
                            l.FromDate.Year == year)
                .ToList();

            return new LeaveBalance
            {
                AnnualUsed = approved.Where(l => l.LeaveType == LeaveType.Annual).Sum(l => l.TotalDays),
                SickUsed = approved.Where(l => l.LeaveType == LeaveType.Sick).Sum(l => l.TotalDays),
                CasualUsed = approved.Where(l => l.LeaveType == LeaveType.Casual).Sum(l => l.TotalDays),
                AnnualTotal = 21,
                SickTotal = 10,
                CasualTotal = 7
            };
        }
    }

    public class LeaveBalance
    {
        public int AnnualTotal { get; set; }
        public int AnnualUsed { get; set; }
        public int AnnualRemaining => AnnualTotal - AnnualUsed;

        public int SickTotal { get; set; }
        public int SickUsed { get; set; }
        public int SickRemaining => SickTotal - SickUsed;

        public int CasualTotal { get; set; }
        public int CasualUsed { get; set; }
        public int CasualRemaining => CasualTotal - CasualUsed;
    }
}