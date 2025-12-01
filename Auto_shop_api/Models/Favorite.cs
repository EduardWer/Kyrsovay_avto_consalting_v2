using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Auto_shop_api.Models
{
    [Table("favorites")]
    public class Favorite
    {
        [Column("user_id")]
        public int UserId { get; set; }

        [Column("car_id")]
        public int CarId { get; set; }

        [Column("added_at")]
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;

        // Составной первичный ключ
        
    }
}