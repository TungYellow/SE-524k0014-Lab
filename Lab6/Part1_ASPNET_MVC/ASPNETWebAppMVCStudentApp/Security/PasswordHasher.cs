using System.Security.Cryptography;
using System.Text;

namespace ASPNETWebAppMVCStudentApp.Security
{
    /// <summary>SHA-256 → upper-case hex; matches CONVERT(NVARCHAR(64), HASHBYTES('SHA2_256', N'...'), 2) in Lab6_Part1_MVC.sql.</summary>
    public static class PasswordHasher
    {
        public static string Hash(string password)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = sha.ComputeHash(Encoding.Unicode.GetBytes(password ?? ""));   // NVARCHAR = UTF-16LE
                var sb = new StringBuilder(64);
                foreach (var b in bytes) sb.Append(b.ToString("X2"));
                return sb.ToString();
            }
        }
    }
}
