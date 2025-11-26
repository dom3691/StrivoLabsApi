using System.Text.Json.Serialization;

namespace StrivoLabsApi.Models.DTOs
{
    public class LoginResponse
    {
        [JsonPropertyName("success")]
        public bool Success { get; set; }

        [JsonPropertyName("token")]
        public string? Token { get; set; }

        [JsonPropertyName("expires_at")]
        public DateTime? ExpiresAt { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; } = null!;
    }
}
