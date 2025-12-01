using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Auto_shop_api.Models
{
    [Table("features")] // Явно указываем имя таблицы
    public class Feature
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("feature_id")]
        public int FeatureId { get; set; }

        [Required]
        [Column("feature_name")]
        [StringLength(100)]
        public string FeatureName { get; set; } = string.Empty;

        [Required]
        [Column("feature_type")]
        [StringLength(10)]
        public string FeatureType { get; set; } = string.Empty; // boolean, numeric, text
        
        // Navigation properties
       
    }
}