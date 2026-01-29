namespace citas1.Services
{
    using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

    public class TokenStorageService
    {
        private readonly ProtectedSessionStorage _storage;
        private const string KEY = "jwt";

        public TokenStorageService(ProtectedSessionStorage storage)
        {
            _storage = storage;
        }

        public async Task SetTokenAsync(string token)
            => await _storage.SetAsync(KEY, token);

        public async Task<string?> GetTokenAsync()
        {
            var result = await _storage.GetAsync<string>(KEY);
            return result.Success ? result.Value : null;
        }

        public async Task ClearAsync()
            => await _storage.DeleteAsync(KEY);
    }
}
