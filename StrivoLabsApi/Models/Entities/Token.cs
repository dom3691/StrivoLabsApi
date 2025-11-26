using System.ComponentModel.DataAnnotations.Schema;

namespace StrivoLabsApi.Models.Entities
{
    public class Token
    {
        [Column ("token_id")]
        public string TokenId { get; set; } = null!;
        [Column ("service_id")]
        public string ServiceId { get; set; } = null!;
        [Column("token_hash")] 
        public string TokenHash { get; set; } = null!;
        [Column("expires_at")]
        public DateTime ExpiresAt { get; set; }
        [Column("created_at")]
        public DateTime CreatedAt { get; set; }
    }
}
