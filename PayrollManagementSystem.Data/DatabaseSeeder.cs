using PayrollManagementSystem.Models;

namespace PayrollManagementSystem.Data
{
    public static class DatabaseSeeder
    {
        public static void Seed()
        {
            using var db = new AppDbContext();

            // Admin user
            if (!db.AppUsers.Any())
            {
                db.AppUsers.Add(new AppUser
                {
                    Username = "admin",
                    Email = "admin@hrpayroll.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                    Role = UserRole.Admin,
                    IsActive = true,
                    CreatedOn = DateTime.Now
                });
                db.SaveChanges();
            }

            // Departments & Designations
            if (!db.Departments.Any())
            {
                var departments = new List<Department>
                {
                    new Department
                    {
                        Name = "Information Technology",
                        Description = "Software development and IT operations",
                        Designations = new List<Designation>
                        {
                            new Designation { Title = "Web Developer" },
                            new Designation { Title = "Frontend Developer" },
                            new Designation { Title = "Backend Developer" },
                            new Designation { Title = "Full Stack Developer" },
                            new Designation { Title = "Android Developer" },
                            new Designation { Title = "iOS Developer" },
                            new Designation { Title = "Software Engineer" },
                            new Designation { Title = "Senior Software Engineer" },
                            new Designation { Title = "Lead Developer" },
                            new Designation { Title = "UI/UX Designer" },
                            new Designation { Title = "QA Engineer" },
                            new Designation { Title = "DevOps Engineer" },
                            new Designation { Title = "Database Administrator" },
                            new Designation { Title = "Network Engineer" },
                            new Designation { Title = "IT Support Engineer" },
                            new Designation { Title = "Project Manager" },
                            new Designation { Title = "Technical Lead" },
                            new Designation { Title = "System Analyst" },
                        }
                    },
                    new Department
                    {
                        Name = "Human Resources",
                        Description = "HR and talent management",
                        Designations = new List<Designation>
                        {
                            new Designation { Title = "HR Manager" },
                            new Designation { Title = "HR Officer" },
                            new Designation { Title = "Recruitment Specialist" },
                            new Designation { Title = "Training Coordinator" },
                            new Designation { Title = "Payroll Officer" },
                            new Designation { Title = "HR Executive" },
                        }
                    },
                    new Department
                    {
                        Name = "Finance & Accounts",
                        Description = "Financial management and accounting",
                        Designations = new List<Designation>
                        {
                            new Designation { Title = "Finance Manager" },
                            new Designation { Title = "Accountant" },
                            new Designation { Title = "Senior Accountant" },
                            new Designation { Title = "Finance Officer" },
                            new Designation { Title = "Tax Consultant" },
                            new Designation { Title = "Audit Officer" },
                            new Designation { Title = "Budget Analyst" },
                        }
                    },
                    new Department
                    {
                        Name = "Sales & Marketing",
                        Description = "Sales operations and marketing",
                        Designations = new List<Designation>
                        {
                            new Designation { Title = "Sales Manager" },
                            new Designation { Title = "Sales Executive" },
                            new Designation { Title = "Marketing Manager" },
                            new Designation { Title = "Marketing Executive" },
                            new Designation { Title = "Business Development Manager" },
                            new Designation { Title = "Brand Manager" },
                            new Designation { Title = "Digital Marketing Specialist" },
                            new Designation { Title = "Social Media Manager" },
                        }
                    },
                    new Department
                    {
                        Name = "Operations",
                        Description = "Business operations and logistics",
                        Designations = new List<Designation>
                        {
                            new Designation { Title = "Operations Manager" },
                            new Designation { Title = "Operations Executive" },
                            new Designation { Title = "Logistics Coordinator" },
                            new Designation { Title = "Supply Chain Manager" },
                            new Designation { Title = "Admin Officer" },
                            new Designation { Title = "Office Manager" },
                        }
                    },
                    new Department
                    {
                        Name = "Customer Support",
                        Description = "Customer service and support",
                        Designations = new List<Designation>
                        {
                            new Designation { Title = "Support Manager" },
                            new Designation { Title = "Customer Support Executive" },
                            new Designation { Title = "Call Center Agent" },
                            new Designation { Title = "Technical Support Engineer" },
                            new Designation { Title = "Client Relations Officer" },
                        }
                    },
                    new Department
                    {
                        Name = "Administration",
                        Description = "General administration",
                        Designations = new List<Designation>
                        {
                            new Designation { Title = "General Manager" },
                            new Designation { Title = "Assistant Manager" },
                            new Designation { Title = "Executive Secretary" },
                            new Designation { Title = "Receptionist" },
                            new Designation { Title = "Office Boy" },
                            new Designation { Title = "Security Guard" },
                            new Designation { Title = "Peon" },
                        }
                    },
                    new Department
                    {
                        Name = "Management",
                        Description = "Top level management",
                        Designations = new List<Designation>
                        {
                            new Designation { Title = "Chief Executive Officer" },
                            new Designation { Title = "Chief Operating Officer" },
                            new Designation { Title = "Chief Financial Officer" },
                            new Designation { Title = "Chief Technology Officer" },
                            new Designation { Title = "Director" },
                            new Designation { Title = "Deputy Director" },
                            new Designation { Title = "Vice President" },
                            new Designation { Title = "General Manager" },
                        }
                    },
                };

                db.Departments.AddRange(departments);
                db.SaveChanges();
            }
        }
    }
}