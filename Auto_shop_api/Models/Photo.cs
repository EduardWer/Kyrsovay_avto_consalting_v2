using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Auto_shop_api.Models
{
    [Table("photos")]
    public class Photo
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("photo_id")]
        public int PhotoId { get; set; }

        [Required]
        [Column("car_id")]
        public int CarId { get; set; }

        [Required]
        [Column("photo_url")]
        [StringLength(500)]
        public string PhotoUrl { get; set; } = string.Empty;

        [Column("is_main")]
        public bool IsMain { get; set; } = false;

        [Column("sort_order")]
        public int SortOrder { get; set; } = 0;

        [Column("uploaded_at")]
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

      
       
    }
}