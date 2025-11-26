using System.Text.Json.Serialization;

namespace StrivoLabsApi.Models.DTOs
{
    public class SubscriptionResponse
    {
        [JsonPropertyName("success")]
        public bool Success { get; set; }

        [JsonPropertyName("subscription_id")]
        public int? SubscriptionId { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; } = null!;

        [JsonPropertyName("status")]
        public string? Status { get; set; }
    }
}
