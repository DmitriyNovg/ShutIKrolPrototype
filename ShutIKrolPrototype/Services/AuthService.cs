using System;
using System.Linq;
using ShutIKrolPrototype.Models;

namespace ShutIKrolPrototype.Services
{
    public static class AuthService
    {
        public static Users CurrentUser { get; set; }

        public static bool Login(string login, string passwordHash)
        {
            using (var db = new ShutIKrolAppEntities())
            {
                var user = db.Users.FirstOrDefault(u => u.Login == login && u.PasswordHash == passwordHash);
                if (user != null)
                {
                    CurrentUser = user;
                    return true;
                }
                return false;
            }
        }

        public static bool Register(string login, string passwordHash, string email, string displayName)
        {
            using (var db = new ShutIKrolAppEntities())
            {
                if (db.Users.Any(u => u.Login == login || u.Email == email))
                    return false;

                db.Users.Add(new Users
                {
                    Login = login,
                    PasswordHash = passwordHash,
                    Email = email,
                    DisplayName = displayName,
                    RoleId = 1,
                    RegistrationDate = DateTime.Now,
                    IsFrozen = false
                });
                db.SaveChanges();
                return true;
            }
        }

        public static void RefreshUser()
        {
            if (CurrentUser == null) return;
            using (var db = new ShutIKrolAppEntities())
            {
                CurrentUser = db.Users.Find(CurrentUser.UserId);
            }
        }
    }
}