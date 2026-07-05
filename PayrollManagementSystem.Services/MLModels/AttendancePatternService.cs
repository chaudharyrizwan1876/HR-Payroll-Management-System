using Microsoft.EntityFrameworkCore;
using PayrollManagementSystem.Data;
using PayrollManagementSystem.Models;

namespace PayrollManagementSystem.Services
{
    public class AttendanceAlert
    {
        public string AlertType { get; set; } = "";
        public string Severity { get; set; } = "";
        public string Description { get; set; } = "";
    }

    public class EmployeeAttendancePattern
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = "";
        public string EmployeeCode { get; set; } = "";
        public string Department { get; set; } = "";
        public float AttendanceRate { get; set; }
        public float LateArrivalRate { get; set; }
        public int ConsecutiveAbsences { get; set; }
        public string MondayFridayPattern { get; set; } = "";
        public List<AttendanceAlert> Alerts { get; set; } = new();
        public string OverallStatus { get; set; } = "";
        public string StatusColor { get; set; } = "";
    }

    public class AttendancePatternService
    {
        public List<EmployeeAttendancePattern> AnalyzePatterns()
        {
            using var db = new AppDbContext();

            var employees = db.Employees
                .Include(e => e.Department)
                .Where(e => e.Status == EmployeeStatus.Active)
                .ToList();

            var today = DateTime.Today;
            var threeMonthsAgo = today.AddMonths(-3);

            var allAttendances = db.Attendances
                .Where(a => a.Date >= threeMonthsAgo && a.Date <= today)
                .ToList();

            var results = new List<EmployeeAttendancePattern>();

            foreach (var emp in employees)
            {
                var empAtt = allAttendances
                    .Where(a => a.EmployeeId == emp.Id)
                    .OrderBy(a => a.Date)
                    .ToList();

                if (!empAtt.Any()) continue;

                var alerts = new List<AttendanceAlert>();

                // ─── 1. Overall Attendance Rate ───
                int totalDays = empAtt.Count;
                int presentDays = empAtt.Count(a =>
                    a.Status == AttendanceStatus.Present ||
                    a.Status == AttendanceStatus.HalfDay);
                float attRate = totalDays > 0
                    ? (float)presentDays / totalDays * 100 : 100;

                if (attRate < 70)
                    alerts.Add(new AttendanceAlert
                    {
                        AlertType = "Critical Absenteeism",
                        Severity = "High",
                        Description = $"Attendance rate is only {attRate:F0}% — below acceptable threshold"
                    });
                else if (attRate < 80)
                    alerts.Add(new AttendanceAlert
                    {
                        AlertType = "Low Attendance",
                        Severity = "Medium",
                        Description = $"Attendance rate {attRate:F0}% is below company average"
                    });

                // ─── 2. Late Arrival Pattern ───
                var presentRecords = empAtt.Where(a =>
                    a.Status == AttendanceStatus.Present &&
                    a.CheckIn.HasValue).ToList();

                int lateArrivals = presentRecords.Count(a =>
                    a.CheckIn!.Value.Hours > 9 ||
                    (a.CheckIn!.Value.Hours == 9 && a.CheckIn!.Value.Minutes > 15));

                float lateRate = presentRecords.Count > 0
                    ? (float)lateArrivals / presentRecords.Count * 100 : 0;

                if (lateRate > 40)
                    alerts.Add(new AttendanceAlert
                    {
                        AlertType = "Frequent Late Arrivals",
                        Severity = lateRate > 60 ? "High" : "Medium",
                        Description = $"Late {lateRate:F0}% of the time — {lateArrivals} late arrivals in 3 months"
                    });

                // ─── 3. Consecutive Absences ───
                int maxConsecutive = 0;
                int current = 0;
                foreach (var att in empAtt)
                {
                    if (att.Status == AttendanceStatus.Absent)
                    {
                        current++;
                        maxConsecutive = Math.Max(maxConsecutive, current);
                    }
                    else current = 0;
                }

                if (maxConsecutive >= 3)
                    alerts.Add(new AttendanceAlert
                    {
                        AlertType = "Consecutive Absences",
                        Severity = maxConsecutive >= 5 ? "High" : "Medium",
                        Description = $"Had {maxConsecutive} consecutive absent days — possible disengagement"
                    });

                // ─── 4. Monday/Friday Pattern ───
                var absentDays = empAtt.Where(a =>
                    a.Status == AttendanceStatus.Absent).ToList();

                int mondayAbsences = absentDays.Count(a =>
                    a.Date.DayOfWeek == DayOfWeek.Monday);
                int fridayAbsences = absentDays.Count(a =>
                    a.Date.DayOfWeek == DayOfWeek.Friday);

                string monFriPattern = "Normal";
                if (mondayAbsences >= 3 && fridayAbsences >= 3)
                {
                    monFriPattern = "Mon & Fri Skipper";
                    alerts.Add(new AttendanceAlert
                    {
                        AlertType = "Monday-Friday Pattern",
                        Severity = "Medium",
                        Description = $"Absent {mondayAbsences} Mondays & {fridayAbsences} Fridays — weekend extension pattern detected"
                    });
                }
                else if (mondayAbsences >= 3)
                {
                    monFriPattern = "Monday Skipper";
                    alerts.Add(new AttendanceAlert
                    {
                        AlertType = "Monday Absence Pattern",
                        Severity = "Medium",
                        Description = $"Absent {mondayAbsences} Mondays in 3 months — possible weekend overextension"
                    });
                }
                else if (fridayAbsences >= 3)
                {
                    monFriPattern = "Friday Skipper";
                    alerts.Add(new AttendanceAlert
                    {
                        AlertType = "Friday Absence Pattern",
                        Severity = "Low",
                        Description = $"Absent {fridayAbsences} Fridays — extended weekend pattern"
                    });
                }

                // ─── 5. Half Day Overuse ───
                int halfDays = empAtt.Count(a =>
                    a.Status == AttendanceStatus.HalfDay);
                float halfDayRate = totalDays > 0
                    ? (float)halfDays / totalDays * 100 : 0;

                if (halfDayRate > 20)
                    alerts.Add(new AttendanceAlert
                    {
                        AlertType = "Excessive Half Days",
                        Severity = "Low",
                        Description = $"{halfDays} half-days in 3 months ({halfDayRate:F0}% of working days)"
                    });

                // ─── 6. Perfect Attendance ───
                if (!alerts.Any() && attRate >= 95 && lateRate < 10)
                    alerts.Add(new AttendanceAlert
                    {
                        AlertType = "Excellent Attendance",
                        Severity = "Good",
                        Description = $"Outstanding {attRate:F0}% attendance with minimal late arrivals"
                    });

                // Overall status
                bool hasHigh = alerts.Any(a => a.Severity == "High");
                bool hasMedium = alerts.Any(a => a.Severity == "Medium");
                bool isGood = alerts.Any(a => a.Severity == "Good");

                string status = hasHigh ? "Critical" :
                               hasMedium ? "Warning" :
                               isGood ? "Excellent" : "Normal";

                results.Add(new EmployeeAttendancePattern
                {
                    EmployeeId = emp.Id,
                    EmployeeName = emp.FullName,
                    EmployeeCode = emp.EmployeeCode,
                    Department = emp.Department?.Name ?? "",
                    AttendanceRate = attRate,
                    LateArrivalRate = lateRate,
                    ConsecutiveAbsences = maxConsecutive,
                    MondayFridayPattern = monFriPattern,
                    Alerts = alerts,
                    OverallStatus = status,
                    StatusColor = status switch
                    {
                        "Critical" => "#E53935",
                        "Warning" => "#F59E0B",
                        "Excellent" => "#22C55E",
                        _ => "#8892A4"
                    }
                });
            }

            return results
                .OrderBy(r => r.OverallStatus == "Critical" ? 0 :
                              r.OverallStatus == "Warning" ? 1 :
                              r.OverallStatus == "Normal" ? 2 : 3)
                .ThenBy(r => r.AttendanceRate)
                .ToList();
        }
    }
}