using System;
using System.Security.Cryptography;
using System.Text;
using GeophysicalSEP.Models;

namespace GeophysicalSEP.Services
{
    public class AuthenticationService
    {
        private DatabaseService _db;

        public AuthenticationService()
        {
            _db = new DatabaseService();
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    sb.Append(bytes[i].ToString("x2"));
                }
                return sb.ToString();
            }
        }

        public User Authenticate(string username, string password)
        {
            string hash = HashPassword(password);
            return _db.GetUser(username, hash);
        }
    }
}