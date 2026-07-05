using PayrollManagementSystem.Data;
using PayrollManagementSystem.Models;

namespace PayrollManagementSystem.Services
{
    public class AuthService
    {
        public static AppUser? CurrentUser { get; private set; }

        public bool Login(string email, string password)
        {
            using var db = DatabaseHelper.CreateContext();
            var user = db.AppUsers
                .FirstOrDefault(u => u.Email == email && u.IsActive);

            if (user == null) return false;

            bool valid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
            if (valid) CurrentUser = user;
            return valid;
        }

        public void Logout()
        {
            CurrentUser = null;
        }

        public bool IsAdmin() => CurrentUser?.Role == UserRole.Admin;
        public bool IsHR() => CurrentUser?.Role == UserRole.HR || IsAdmin();
        public bool IsManager() => CurrentUser?.Role == UserRole.Manager || IsHR();

        public bool ChangePassword(string oldPassword, string newPassword)
        {
            if (CurrentUser == null) return false;
            using var db = DatabaseHelper.CreateContext();
            var user = db.AppUsers.Find(CurrentUser.Id);
            if (user == null) return false;
            if (!BCrypt.Net.BCrypt.Verify(oldPassword, user.PasswordHash)) return false;
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
            db.SaveChanges();
            return true;
        }

        public bool AddUser(AppUser newUser, string plainPassword)
        {
            try
            {
                using var db = DatabaseHelper.CreateContext();
                newUser.PasswordHash = BCrypt.Net.BCrypt.HashPassword(plainPassword);
                db.AppUsers.Add(newUser);
                db.SaveChanges();
                return true;
            }
            catch { return false; }
        }
    }
}