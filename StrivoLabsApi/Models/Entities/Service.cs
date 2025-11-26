using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace StrivoLabsApi.Models.Entities
{
    public class Service
    {
        [Column("service_id")]
        public string ServiceId { get; set; } = null!;
        [Column("password_hash")]
        public string PasswordHash { get; set; } = null!;
        [Column("service_name")] 
        public string ServiceName { get; set; } = null!;
        [Column("created_at")]
        public DateTime CreatedAt { get; set; }
    }
}
