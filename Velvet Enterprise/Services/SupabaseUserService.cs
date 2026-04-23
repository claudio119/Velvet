using System.Net.Http.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Velvet_Enterprise.Services
{
    // Supabase (PostgREST) simple implementation using HttpClient.
    // Requires SUPABASE_URL and SUPABASE_KEY configured as the HttpClient BaseAddress and default headers.
    public class SupabaseUserService : IUserService
    {
        private readonly HttpClient _http;
        private readonly ILogger<SupabaseUserService> _log;

        public SupabaseUserService(HttpClient http, ILogger<SupabaseUserService> log)
        {
            _http = http;
            _log = log;
        }

        // PostgREST returns arrays for GET queries; use a small DTO to map returned JSON.
        private class UserDto
        {
            public int id { get; set; }
            public string? name { get; set; }
            public string? lastname { get; set; }
            public string? email { get; set; }
            public string? password { get; set; }
            public string? phone { get; set; }
            public string? birthday { get; set; }
        }

        public async Task<SupabaseUser?> GetUserByEmailAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return null;

            // Query users by email using PostgREST filter: users?email=eq.{email}
            var encoded = System.Net.WebUtility.UrlEncode(email.Trim());
            // PostgREST endpoint under /rest/v1/
            var path = $"rest/v1/users?email=eq.{encoded}";
            try
            {
                // Ensure Accept header
                using var req = new HttpRequestMessage(HttpMethod.Get, path);
                req.Headers.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
                var resp = await _http.SendAsync(req);
                if (!resp.IsSuccessStatusCode) return null;
                var list = await resp.Content.ReadFromJsonAsync<List<UserDto>>();
                var dto = list?.FirstOrDefault();
                if (dto == null) return null;
                return new SupabaseUser(dto.email ?? string.Empty, dto.name ?? string.Empty, dto.lastname ?? string.Empty, dto.password ?? string.Empty, dto.phone ?? string.Empty, dto.birthday ?? string.Empty);
            }
            catch
            {
                return null;
            }
        }

        public async Task<bool> ValidatePasswordAsync(string email, string password)
        {
            var user = await GetUserByEmailAsync(email);
            if (user == null) return false;
            // Compare hashes (client-side hashing must match backend hashing scheme)
            return user.PasswordHashed == Hash(password ?? string.Empty);
        }

        public async Task<bool> CreateUserAsync(UserRegistration reg)
        {
            if (reg == null) return false;
            var payload = new
            {
                name = reg.Name,
                lastname = reg.Lastname,
                email = reg.Email,
                password = Hash(reg.Password),
                phone = reg.Phone,
                birthday = reg.Birthday
            };

            // Post to /rest/v1/users and ask PostgREST to return representation
            try
            {
                using var req = new HttpRequestMessage(HttpMethod.Post, "rest/v1/users");
                req.Headers.Add("Prefer", "return=representation");
                req.Content = JsonContent.Create(payload);
                var resp = await _http.SendAsync(req);
                var body = resp.Content != null ? await resp.Content.ReadAsStringAsync() : string.Empty;
                if (!resp.IsSuccessStatusCode)
                {
                    _log?.LogWarning("CreateUserAsync: insert failed {Status} {Body}", resp.StatusCode, body);
                    return false;
                }

                _log?.LogInformation("CreateUserAsync: success {Body}", body);
                return true;
            }
            catch (System.Exception ex)
            {
                _log?.LogError(ex, "CreateUserAsync failed");
                return false;
            }
        }

        private static string Hash(string s)
        {
            using var sha = System.Security.Cryptography.SHA256.Create();
            var data = System.Text.Encoding.UTF8.GetBytes(s ?? string.Empty);
            var hash = sha.ComputeHash(data);
            return System.Convert.ToBase64String(hash);
        }
    }
}
