using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Auto_shop_api.Models
{
    [Table("generations")]
    public class Generation
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("generation_id")]
        public int GenerationId { get; set; }

        [Required]
        [Column("model_id")]
        public int ModelId { get; set; }

        [Required]
        [Column("generation_name")]
        [StringLength(50)]
        public string GenerationName { get; set; } = string.Empty;

        [Required]
        [Column("production_start")]
        public int ProductionStart { get; set; }

        [Column("production_end")]
        public int? ProductionEnd { get; set; }

        // Навигационные свойства
       
    }
}