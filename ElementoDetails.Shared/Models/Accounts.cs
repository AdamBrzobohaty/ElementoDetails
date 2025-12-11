
namespace ElementoDetails.Shared.Models
{
   public class Account
   {
        public string Name {  get; set; }
        public int PasswordHash { get; set; }
        public DateTime LastLoginTime { get; set; }

        public Account(string name, int passwordHash, DateTime lastLoginTime)
        {
            Name = name;
            PasswordHash = passwordHash;
            LastLoginTime = lastLoginTime;
        }
   }
}
