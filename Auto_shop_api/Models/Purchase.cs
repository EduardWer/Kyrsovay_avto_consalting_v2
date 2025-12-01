using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Auto_shop_api.Models
{
    [Table("purchases")]
    public class Purchase
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("purchase_id")]
        public int PurchaseId { get; set; }

        [Required]
        [Column("car_id")]
        public int CarId { get; set; }

        [Required]
        [Column("buyer_id")]
        public int BuyerId { get; set; }

        [Required]
        [Column("seller_id")]
        public int SellerId { get; set; }

        [Required]
        [Column("final_price")]
        [Range(0.01, double.MaxValue)]
        public decimal FinalPrice { get; set; }

        [Column("purchase_date")]
        public DateTime PurchaseDate { get; set; } = DateTime.UtcNow;

        [Column("status")]
        [StringLength(20)]
        public string Status { get; set; } = "pending";

       
    }
}