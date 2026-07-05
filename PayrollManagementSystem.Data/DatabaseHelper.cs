using Microsoft.EntityFrameworkCore;

namespace PayrollManagementSystem.Data
{
    public static class DatabaseHelper
    {
        public static void InitializeDatabase()
        {
            using var context = new AppDbContext();
            context.Database.Migrate();
        }

        public static AppDbContext CreateContext()
        {
            return new AppDbContext();
        }
    }
}