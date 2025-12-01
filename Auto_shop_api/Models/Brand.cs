using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Auto_shop_api.Models
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("brands")]
    public class Brand
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("brand_id")]
        public int BrandId { get; set; }

        [Required]
        [Column("brand_name")]
        [StringLength(50)]
        public string BrandName { get; set; } = string.Empty;

        [Column("country")] [StringLength(20)] public string Country { get; set; } = "international";

        [Column("class")] [StringLength(20)] public string Class { get; set; } = "business";

        [Column("description")] public string Description { get; set; } = "Качественный автомобиль";

        [Column("min_price", TypeName = "decimal(12,2)")]
        public decimal MinPrice { get; set; } = 1000000;

        [Column("car_count")] public int CarCount { get; set; } = 50;

        [Column("logo_url")]
        [StringLength(255)]
        public string LogoUrl { get; set; } = string.Empty;

       

        [Column("created_at")] public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Навигационное свойство
        
    }
}