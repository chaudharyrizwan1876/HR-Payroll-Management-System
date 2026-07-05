using PayrollManagementSystem.Data;
using PayrollManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace PayrollManagementSystem.Services
{
    public class DepartmentService
    {
        public List<Department> GetAll()
        {
            using var db = DatabaseHelper.CreateContext();
            return db.Departments
                .Include(d => d.Designations)
                .Include(d => d.Employees)
                .ToList();
        }

        public Department? GetById(int id)
        {
            using var db = DatabaseHelper.CreateContext();
            return db.Departments
                .Include(d => d.Employees)
                .Include(d => d.Designations)
                .FirstOrDefault(d => d.Id == id);
        }

        public bool Add(Department department)
        {
            try
            {
                using var db = DatabaseHelper.CreateContext();
                db.Departments.Add(department);
                db.SaveChanges();
                return true;
            }
            catch { return false; }
        }

        public bool Update(Department department)
        {
            try
            {
                using var db = DatabaseHelper.CreateContext();
                db.Departments.Update(department);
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
                var dept = db.Departments.Find(id);
                if (dept == null) return false;
                db.Departments.Remove(dept);
                db.SaveChanges();
                return true;
            }
            catch { return false; }
        }

        // Designations
        public List<Designation> GetDesignationsByDepartment(int departmentId)
        {
            using var db = DatabaseHelper.CreateContext();
            return db.Designations
                .Where(d => d.DepartmentId == departmentId)
                .ToList();
        }

        public bool AddDesignation(Designation designation)
        {
            try
            {
                using var db = DatabaseHelper.CreateContext();
                db.Designations.Add(designation);
                db.SaveChanges();
                return true;
            }
            catch { return false; }
        }

        public bool UpdateDesignation(Designation designation)
        {
            try
            {
                using var db = DatabaseHelper.CreateContext();
                db.Designations.Update(designation);
                db.SaveChanges();
                return true;
            }
            catch { return false; }
        }
    }
}