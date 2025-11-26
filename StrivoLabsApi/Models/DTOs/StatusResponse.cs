using System.Text.Json.Serialization;

namespace StrivoLabsApi.Models.DTOs
{
    public class StatusResponse
    {
        [JsonPropertyName("success")]
        public bool Success { get; set; }

        [JsonPropertyName("phone_number")]
        public string PhoneNumber { get; set; } = null!;

        [JsonPropertyName("status")]
        public string Status { get; set; } = null!;

        [JsonPropertyName("subscribed_at")]
        public DateTime? SubscribedAt { get; set; }

        [JsonPropertyName("unsubscribed_at")]
        public DateTime? UnsubscribedAt { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; } = null!;
    }
}
