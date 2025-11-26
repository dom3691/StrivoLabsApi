using StrivoLabsApi.Models.DTOs;
using StrivoLabsApi.Models.Entities;

namespace StrivoLabsApi.Services
{
    public interface ITokenService
    {
        Task<LoginResponse> LoginAsync(LoginRequest request);
        Task<bool> ValidateTokenAsync(string serviceId, string token);
        Task<Token?> GetValidTokenAsync(string serviceId, string token);
    }
}
