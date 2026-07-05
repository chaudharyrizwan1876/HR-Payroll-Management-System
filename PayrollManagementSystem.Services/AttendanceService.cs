using Microsoft.EntityFrameworkCore;
using PayrollManagementSystem.Data;
using PayrollManagementSystem.Models;

namespace PayrollManagementSystem.Services
{
    public class AttendanceService
    {
        public bool MarkAttendance(Attendance attendance)
        {
            try
            {
                using var db = DatabaseHelper.CreateContext();
                var existing = db.Attendances.FirstOrDefault(a =>
                    a.EmployeeId == attendance.EmployeeId &&
                    a.Date.Date == attendance.Date.Date);

                if (existing != null)
                {
                    existing.CheckOut = attendance.CheckOut;
                    existing.Status = attendance.Status;
                }
                else
                {
                    db.Attendances.Add(attendance);
                }
                db.SaveChanges();
                return true;
            }
            catch { return false; }
        }

        public List<Attendance> GetByDate(DateTime date)
        {
            using var db = DatabaseHelper.CreateContext();
            return db.Attendances
                .Include(a => a.Employee)
                .ThenInclude(e => e!.Department)
                .Where(a => a.Date.Date == date.Date)
                .ToList();
        }

        public List<Attendance> GetByEmployee(int employeeId, int month, int year)
        {
            using var db = DatabaseHelper.CreateContext();
            return db.Attendances
                .Where(a =>
                    a.EmployeeId == employeeId &&
                    a.Date.Month == month &&
                    a.Date.Year == year)
                .ToList();
        }

        public int GetPresentCount(DateTime date)
        {
            using var db = DatabaseHelper.CreateContext();
            return db.Attendances
                .Count(a => a.Date.Date == date.Date &&
                            a.Status == AttendanceStatus.Present);
        }

        public int GetAbsentCount(DateTime date)
        {
            using var db = DatabaseHelper.CreateContext();
            return db.Attendances
                .Count(a => a.Date.Date == date.Date &&
                            a.Status == AttendanceStatus.Absent);
        }

        public AttendanceSummary GetMonthlySummary(int employeeId, int month, int year)
        {
            using var db = DatabaseHelper.CreateContext();
            var records = db.Attendances
                .Where(a => a.EmployeeId == employeeId &&
                            a.Date.Month == month &&
                            a.Date.Year == year)
                .ToList();

            return new AttendanceSummary
            {
                PresentDays = records.Count(r => r.Status == AttendanceStatus.Present),
                AbsentDays = records.Count(r => r.Status == AttendanceStatus.Absent),
                LeaveDays = records.Count(r => r.Status == AttendanceStatus.OnLeave),
                HalfDays = records.Count(r => r.Status == AttendanceStatus.HalfDay)
            };
        }
    }

    public class AttendanceSummary
    {
        public int PresentDays { get; set; }
        public int AbsentDays { get; set; }
        public int LeaveDays { get; set; }
        public int HalfDays { get; set; }
    }
}