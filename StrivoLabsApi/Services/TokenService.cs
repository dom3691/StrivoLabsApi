using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using StrivoLabsApi.Data;
using StrivoLabsApi.Models.DTOs;
using StrivoLabsApi.Models.Entities;

namespace StrivoLabsApi.Services
{
    public class TokenService : ITokenService
    {
        private readonly AppDbContext _context;
        private readonly TokenSettings _settings;

        public TokenService(AppDbContext context, IOptions<TokenSettings> settings)
        {
            _context = context;
            _settings = settings.Value;
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            var service = await _context.Services
                .FirstOrDefaultAsync(s => s.ServiceId == request.service_id);

            if (service == null || !BCrypt.Net.BCrypt.Verify(request.password, service.PasswordHash))
            {
                return new LoginResponse
                {
                    Success = false,
                    Message = "Invalid service ID or password"
                };
            }

            // Check if valid token already exists
            var existingToken = await _context.Tokens
                .FirstOrDefaultAsync(t => t.ServiceId == request.service_id&& t.ExpiresAt > DateTime.UtcNow);

            if (existingToken != null)
            {
                return new LoginResponse
                {
                    Success = true,
                    Token = existingToken.TokenId,
                    ExpiresAt = existingToken.ExpiresAt,
                    Message = "Login successful"
                };
            }

            // Generate new token
            var tokenId = Guid.NewGuid().ToString();
            var tokenHash = BCrypt.Net.BCrypt.HashPassword(tokenId);
            var expiresAt = DateTime.UtcNow.AddHours(_settings.TokenExpiryHours);

            var token = new Token
            {
                TokenId = tokenId,
                ServiceId = request.service_id,
                TokenHash = tokenHash,
                ExpiresAt = expiresAt,
                CreatedAt = DateTime.UtcNow
            };

            _context.Tokens.Add(token);
            await _context.SaveChangesAsync();

            return new LoginResponse
            {
                Success = true,
                Token = tokenId,
                ExpiresAt = expiresAt,
                Message = "Login successful"
            };
        }

        public async Task<bool> ValidateTokenAsync(string serviceId, string token)
        {
            var tokenEntity = await GetValidTokenAsync(serviceId, token);
            return tokenEntity != null;
        }

        public async Task<Token?> GetValidTokenAsync(string serviceId, string token)
        {
            var tokens = await _context.Tokens
                .Where(t => t.ServiceId == serviceId && t.ExpiresAt > DateTime.UtcNow)
                .ToListAsync();

            return tokens.FirstOrDefault(t => BCrypt.Net.BCrypt.Verify(token, t.TokenHash));
        }
    }
    public class TokenSettings
    {
        public int TokenExpiryHours { get; set; } = 24;
    }
}
