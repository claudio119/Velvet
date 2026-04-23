using System.Collections.Concurrent;
using System.Threading.Tasks;

namespace Velvet_Enterprise.Services
{
    public record SupabaseUser(string Email, string Name, string Lastname, string PasswordHashed, string Phone, string Birthday);

    public class UserRegistration
    {
        public string Name { get; set; } = string.Empty;
        public string Lastname { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Birthday { get; set; } = string.Empty;
    }

    public class InMemorySupabaseUserService : IUserService
    {
        private static ConcurrentDictionary<string, SupabaseUser> _users = new ConcurrentDictionary<string, SupabaseUser>(System.StringComparer.OrdinalIgnoreCase);

        public InMemorySupabaseUserService()
        {
            // seed one user
            var u = new SupabaseUser("demo@example.com", "Demo", "User", Hash("password123"), "+1234567890", "1990-01-01");
            _users.TryAdd(u.Email, u);
        }

        public Task<SupabaseUser?> GetUserByEmailAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return Task.FromResult<SupabaseUser?>(null);
            _users.TryGetValue(email, out var user);
            return Task.FromResult(user);
        }

        public Task<bool> ValidatePasswordAsync(string email, string password)
        {
            if (!_users.TryGetValue(email, out var user)) return Task.FromResult(false);
            return Task.FromResult(user.PasswordHashed == Hash(password ?? string.Empty));
        }

        public Task<bool> CreateUserAsync(UserRegistration reg)
        {
            var su = new SupabaseUser(reg.Email, reg.Name, reg.Lastname, Hash(reg.Password), reg.Phone, reg.Birthday);
            var added = _users.TryAdd(su.Email, su);
            return Task.FromResult(added);
        }

        private static string Hash(string s)
        {
            // DO NOT use this in production. This is a placeholder simple hash.
            using var sha = System.Security.Cryptography.SHA256.Create();
            var data = System.Text.Encoding.UTF8.GetBytes(s ?? string.Empty);
            var hash = sha.ComputeHash(data);
            return System.Convert.ToBase64String(hash);
        }
    }
}
