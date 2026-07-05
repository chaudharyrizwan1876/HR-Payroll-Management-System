using Microsoft.EntityFrameworkCore;
using PayrollManagementSystem.Data;
using PayrollManagementSystem.Models;

namespace PayrollManagementSystem.Services
{
    public class EmployeeService
    {
        public List<Employee> GetAll()
        {
            using var db = DatabaseHelper.CreateContext();
            return db.Employees
                .Include(e => e.Department)
                .Include(e => e.Designation)
                .ToList();
        }

        public Employee? GetById(int id)
        {
            using var db = DatabaseHelper.CreateContext();
            return db.Employees
                .Include(e => e.Department)
                .Include(e => e.Designation)
                .Include(e => e.SalaryStructure)
                .FirstOrDefault(e => e.Id == id);
        }

        public List<Employee> Search(string keyword)
        {
            using var db = DatabaseHelper.CreateContext();
            keyword = keyword.ToLower();
            return db.Employees
                .Include(e => e.Department)
                .Include(e => e.Designation)
                .Where(e =>
                    e.FirstName.ToLower().Contains(keyword) ||
                    e.LastName.ToLower().Contains(keyword) ||
                    e.EmployeeCode.ToLower().Contains(keyword) ||
                    e.CNIC.Contains(keyword))
                .ToList();
        }

        public List<Employee> GetByDepartment(int departmentId)
        {
            using var db = DatabaseHelper.CreateContext();
            return db.Employees
                .Include(e => e.Department)
                .Include(e => e.Designation)
                .Where(e => e.DepartmentId == departmentId)
                .ToList();
        }

        public bool Add(Employee employee)
        {
            try
            {
                using var db = DatabaseHelper.CreateContext();
                employee.EmployeeCode = GenerateEmployeeCode(db);
                db.Employees.Add(employee);
                db.SaveChanges();
                return true;
            }
            catch { return false; }
        }

        public bool Update(Employee employee)
        {
            try
            {
                using var db = DatabaseHelper.CreateContext();
                db.Employees.Update(employee);
                db.SaveChanges();
                return true;
            }
            catch { return false; }
        }

        public bool Delete(int id)
        {
            try
            {
                using var db = DatabaseHelper.CreateContext();
                var emp = db.Employees.Find(id);
                if (emp == null) return false;
                emp.Status = EmployeeStatus.Terminated;
                db.SaveChanges();
                return true;
            }
            catch { return false; }
        }

        public int GetTotalCount() 
        {
            using var db = DatabaseHelper.CreateContext();
            return db.Employees.Count(e => e.Status == EmployeeStatus.Active);
        }

        private string GenerateEmployeeCode(AppDbContext db)
        {
            int count = db.Employees.Count() + 1;
            return $"EMP-{count:D4}";
        }
    }
}