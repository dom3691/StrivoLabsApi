using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace StrivoLabsApi.Models.DTOs
{
    public class SubscriptionRequest
    {
        [Column("service_id")]
        public string ServiceId { get; set; } = null!;

        [Column("token_id")]
        public string TokenId { get; set; } = null!;

        [Column("phone_number")]
        public string PhoneNumber { get; set; } = null!;
    }
}
