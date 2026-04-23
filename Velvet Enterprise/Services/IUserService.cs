using System.Threading.Tasks;

namespace Velvet_Enterprise.Services
{
    public interface IUserService
    {
        Task<SupabaseUser?> GetUserByEmailAsync(string email);
        Task<bool> ValidatePasswordAsync(string email, string password);
        Task<bool> CreateUserAsync(UserRegistration reg);
    }
}
