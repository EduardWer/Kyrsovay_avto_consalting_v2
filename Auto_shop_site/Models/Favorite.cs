using System.Text.Json.Serialization;

namespace Auto_shop_site.Models
{
    public class Favorite
    {
        [JsonPropertyName("userId")]
        public int UserId { get; set; }

        [JsonPropertyName("carId")]
        public int CarId { get; set; }

        [JsonPropertyName("addedAt")]
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;
    }
}