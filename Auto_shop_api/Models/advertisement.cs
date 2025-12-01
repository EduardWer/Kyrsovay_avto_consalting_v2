using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Auto_shop_api.Models
{
    [Table("advertisements")]
    public class Advertisement
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ad_id")]
        public int AdId { get; set; }

        [Required]
        [Column("car_id")]
        public int CarId { get; set; }

        [Required]
        [Column("user_id")]
        public int UserId { get; set; }

        [Required]
        [Column("title")]
        [StringLength(255)]
        public string Title { get; set; } = string.Empty;

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("published_at")]
        public DateTime PublishedAt { get; set; } = DateTime.UtcNow;

        [Column("views_count")]
        public int ViewsCount { get; set; } = 0;

        // Навигационные свойства
        
    }
}