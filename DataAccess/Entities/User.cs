using Microsoft.AspNetCore.Identity;

namespace DataAccess.Entities
{
    public class User:IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public List<RefreshToken> RefreshTokens { get; set; }= new List<RefreshToken>();
    }
}
