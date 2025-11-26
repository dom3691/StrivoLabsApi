using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace StrivoLabsApi.Models.DTOs
{
    public class LoginRequest
    {
        [Column("service_id")]
        public string service_id { get; set; } = null!;

        [Column("password")]
        public string password { get; set; } = null!;
    }
}
