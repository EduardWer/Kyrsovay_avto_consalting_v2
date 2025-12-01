using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Auto_shop_api.Models
{
    [Table("models")]
    public class Model
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("model_id")]
        public int ModelId { get; set; }

        [Required]
        [Column("brand_id")]
        public int BrandId { get; set; }

        [Required]
        [Column("model_name")]
        [StringLength(70)]
        public string ModelName { get; set; } = string.Empty;

        [Required]
        [Column("vehicle_type")]
        [StringLength(20)]
        public string VehicleType { get; set; } = string.Empty;

        // Навигационные свойства
      
    }
}