using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Auto_shop_api.Models
{
    [Table("cars")]
    public class Car
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("car_id")]
        public int CarId { get; set; }

        [Required]
        [Column("model_id")]
        public int ModelId { get; set; }

        [Column("generation_id")]
        public int? GenerationId { get; set; }

        [Required]
        [Column("vin")]
        [StringLength(17)]
        public string Vin { get; set; } = string.Empty;

        [Required]
        [Column("manufacture_year")]
        public int ManufactureYear { get; set; }

        [Required]
        [Column("mileage")]
        [Range(0, int.MaxValue)]
        public int Mileage { get; set; }

        [Required]
        [Column("color")]
        [StringLength(30)]
        public string Color { get; set; } = string.Empty;

        [Required]
        [Column("price")]
        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }

        [Required]
        [Column("engine_volume")]
        public decimal EngineVolume { get; set; }

        [Required]
        [Column("power_hp")]
        public int PowerHp { get; set; }

        [Required]
        [Column("transmission")]
        [StringLength(20)]
        public string Transmission { get; set; } = string.Empty;

        [Required]
        [Column("drive_type")]
        [StringLength(10)]
        public string DriveType { get; set; } = string.Empty;

        [Column("description")]
        public string? Description { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("is_sold")]
        public bool IsSold { get; set; } = false;

        // Навигационные свойства
       
    }
}