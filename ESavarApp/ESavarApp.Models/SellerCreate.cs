using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ESavarApp.Models
{
    public class SellerCreate
    {
        [Column(TypeName = "nvarchar(100)")]
        [Required(ErrorMessage = "Seller name should not be empty")]
        public string SellerName { get; set; }

        [Column(TypeName = "int")]
        [Required(ErrorMessage = "Products count should not be empty")]
        public int Products { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Required(ErrorMessage = "Wallet balance should not be empty")]
        public decimal WalletBalance { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Required(ErrorMessage = "Revenue should not be empty")]
        public decimal Revenue { get; set; }

        [Column(TypeName = "decimal(3,2)")]
        [Required(ErrorMessage = "Rating should not be empty")]
        public decimal Rating { get; set; }

        public DateOnly CreatedDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);
    }
}
