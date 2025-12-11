using System.Text;
using System.Security.Cryptography;

namespace ElementoDetails.API.Services
{
    public class AuthService
    {
        public string GenerateHash(string input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(input);
                byte[] hash = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }

        public string GenerateToken()
        {
            return Guid.NewGuid().ToString();
        }
    }
}
