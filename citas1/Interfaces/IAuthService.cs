using Citas1.Shared.Request;

namespace citas1.Interfaces
{
    public interface IAuthService
    {
        Task<string?> LoginAdminAsync(LoginRequest request);
        Task<string?> LoginUserAsync(LoginRequest request);
    }
}
