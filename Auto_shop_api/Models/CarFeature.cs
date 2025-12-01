using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Auto_shop_api.Models
{
    [Table("car_features")]
    public class CarFeature
    {
        [Column("car_id")]
        public int CarId { get; set; }

        [Column("feature_id")]
        public int FeatureId { get; set; }

        [Required]
        [Column("feature_value")]
        [StringLength(100)]
        public string FeatureValue { get; set; } = string.Empty;

        // Составной первичный ключ
       
    }
}