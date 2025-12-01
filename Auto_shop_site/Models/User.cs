namespace Auto_shop_site.Models;

// Models/User.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class User
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("user_id")]
    public int UserId { get; set; }

    [Required]
    [EmailAddress]
    [Column("email")]
    [StringLength(255)]
    public string Email { get; set; }

    [Required]
    [Column("phone")]
    [StringLength(20)]
    public string Phone { get; set; }

    [Required]
    [Column("full_name")]
    [StringLength(100)]
    public string FullName { get; set; }

    [Required]
    [Column("user_type")]
    [StringLength(10)]
    public string UserType { get; set; } // "private" или "dealer"

    [Required]
    [Column("password")]
    [StringLength(255)]
    public string Password { get; set; }

    [Required]
    [Column("city")]
    [StringLength(50)]
    public string City { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Навигационные свойства
    public virtual ICollection<Car> Cars { get; set; }
}

// Enum для типов пользователей
public enum UserType
{
    Private,
    Dealer
}