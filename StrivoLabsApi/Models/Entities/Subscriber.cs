using StrivoLabsApi.Models.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace StrivoLabsApi.Models.Entities
{
    public class Subscriber
    {
        [Column("subscription_id")]
        public int SubscriptionId { get; set; }
        [Column("service_id")]
        public string ServiceId { get; set; } = null!;
        [Column("phone_number")]
        public string PhoneNumber { get; set; } = null!;
        [Column("status")]
        public SubscriptionStatus Status { get; set; }
        [Column("subscribed_at")]
        public DateTime SubscribedAt { get; set; }
        [Column("unsubscribed_at")]
        public DateTime? UnsubscribedAt { get; set; }
    }
}
