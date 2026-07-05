using PayrollManagementSystem.Models;

namespace PayrollManagementSystem.Data
{
    public static class EmployeeSeeder
    {
        private static readonly Random _rand = new(42);

        private static readonly string[] FirstNames = {
            "Ahmed", "Ali", "Hassan", "Hussain", "Bilal", "Usman", "Farhan",
            "Imran", "Kamran", "Saad", "Faisal", "Asad", "Zain", "Hamza",
            "Sara", "Ayesha", "Fatima", "Maria", "Hira", "Sana", "Zainab",
            "Mehwish", "Komal", "Nida", "Rabia", "Iqra", "Mahnoor", "Anum",
            "Tariq", "Waqas", "Shahid", "Naveed", "Jawad", "Adnan", "Salman"
        };

        private static readonly string[] LastNames = {
            "Khan", "Malik", "Ahmed", "Raza", "Hussain", "Sheikh", "Butt",
            "Chaudhry", "Qureshi", "Awan", "Mirza", "Baig", "Iqbal", "Farooq",
            "Hashmi", "Siddiqui", "Abbasi", "Bhatti", "Gondal", "Ansari"
        };

        public static void SeedEmployees()
        {
            using var db = new AppDbContext();

            // Sirf 1 baar chale — agar already 10+ employees hain to skip
            if (db.Employees.Count() >= 40) return;

            var departments = db.Departments.ToList();
            if (!departments.Any()) return;

            int empCounter = db.Employees.Count() + 1;
            var newEmployees = new List<Employee>();

            for (int i = 0; i < 35; i++)
            {
                var dept = departments[_rand.Next(departments.Count)];
                var designations = db.Designations
                    .Where(d => d.DepartmentId == dept.Id)
                    .ToList();
                if (!designations.Any()) continue;

                var designation = designations[_rand.Next(designations.Count)];
                string firstName = FirstNames[_rand.Next(FirstNames.Length)];
                string lastName = LastNames[_rand.Next(LastNames.Length)];
                string gender = _rand.Next(2) == 0 ? "Male" : "Female";

                // Joining date — pichle 4 saal ke andar random
                var joiningDate = DateTime.Now.AddDays(-_rand.Next(60, 1460));

                // Basic salary — designation ke hisaab se range
                decimal basicSalary = 35000 + _rand.Next(0, 25) * 5000;

                var employee = new Employee
                {
                    EmployeeCode = $"EMP-{empCounter:D4}",
                    FirstName = firstName,
                    LastName = lastName,
                    CNIC = $"42101-{_rand.Next(1000000, 9999999)}-{_rand.Next(0, 9)}",
                    Phone = $"03{_rand.Next(0, 9)}{_rand.Next(0, 9)}-{_rand.Next(1000000, 9999999)}",
                    Email = $"{firstName.ToLower()}.{lastName.ToLower()}{empCounter}@company.com",
                    Address = "Rawalpindi, Punjab, Pakistan",
                    DateOfBirth = DateTime.Now.AddYears(-_rand.Next(22, 45)),
                    JoiningDate = joiningDate,
                    Gender = gender,
                    Status = EmployeeStatus.Active,
                    DepartmentId = dept.Id,
                    DesignationId = designation.Id,
                    SalaryStructure = new SalaryStructure
                    {
                        BasicSalary = basicSalary,
                        HouseAllowance = basicSalary * 0.15m,
                        TransportAllowance = 5000,
                        MedicalAllowance = 3000,
                        EOBI = 850,
                        EffectiveFrom = joiningDate
                    }
                };

                newEmployees.Add(employee);
                empCounter++;
            }

            db.Employees.AddRange(newEmployees);
            db.SaveChanges();

            // Ab attendance generate karo last 6 months ki
            SeedAttendance(db, newEmployees);

            // Kuch leave records generate karo
            SeedLeaves(db, newEmployees);
        }

        private static void SeedAttendance(AppDbContext db, List<Employee> employees)
        {
            var attendances = new List<Attendance>();
            var today = DateTime.Today;

            foreach (var emp in employees)
            {
                // Har employee ka apna "reliability score" — kuch employees jyada absent hote hain
                double reliabilityScore = _rand.NextDouble(); // 0 = unreliable, 1 = reliable

                for (int daysAgo = 0; daysAgo < 180; daysAgo++)
                {
                    var date = today.AddDays(-daysAgo);

                    // Weekend skip
                    if (date.DayOfWeek == DayOfWeek.Saturday ||
                        date.DayOfWeek == DayOfWeek.Sunday)
                        continue;

                    // Joining date se pehle ka attendance nahi hoga
                    if (date < emp.JoiningDate) continue;

                    double roll = _rand.NextDouble();
                    AttendanceStatus status;

                    if (roll < reliabilityScore * 0.85)
                        status = AttendanceStatus.Present;
                    else if (roll < reliabilityScore * 0.85 + 0.05)
                        status = AttendanceStatus.HalfDay;
                    else if (roll < reliabilityScore * 0.85 + 0.10)
                        status = AttendanceStatus.OnLeave;
                    else
                        status = AttendanceStatus.Absent;

                    attendances.Add(new Attendance
                    {
                        EmployeeId = emp.Id,
                        Date = date,
                        Status = status,
                        CheckIn = status == AttendanceStatus.Present || status == AttendanceStatus.HalfDay
                            ? new TimeSpan(9, _rand.Next(0, 45), 0) : null,
                        CheckOut = status == AttendanceStatus.Present
                            ? new TimeSpan(17, _rand.Next(0, 45), 0) : null
                    });
                }
            }

            // Batch insert — bulk add for performance
            db.Attendances.AddRange(attendances);
            db.SaveChanges();
        }

        private static void SeedLeaves(AppDbContext db, List<Employee> employees)
        {
            var leaves = new List<LeaveRequest>();
            var leaveTypes = new[] { LeaveType.Annual, LeaveType.Sick, LeaveType.Casual };

            foreach (var emp in employees)
            {
                int leaveCount = _rand.Next(0, 5);
                for (int i = 0; i < leaveCount; i++)
                {
                    var fromDate = DateTime.Now.AddDays(-_rand.Next(10, 170));
                    var days = _rand.Next(1, 4);

                    leaves.Add(new LeaveRequest
                    {
                        EmployeeId = emp.Id,
                        LeaveType = leaveTypes[_rand.Next(leaveTypes.Length)],
                        FromDate = fromDate,
                        ToDate = fromDate.AddDays(days),
                        Reason = "Personal reasons",
                        Status = _rand.Next(10) > 1 ? LeaveStatus.Approved : LeaveStatus.Rejected,
                        AppliedOn = fromDate.AddDays(-3)
                    });
                }
            }

            db.LeaveRequests.AddRange(leaves);
            db.SaveChanges();
        }
    }
}