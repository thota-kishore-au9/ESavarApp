using System.ComponentModel.DataAnnotations.Schema;

namespace ESavarApp.Models
{
    public class SellerUpdate
    {
        [Column(TypeName = "nvarchar(100)")]
        public string SellerName { get; set; }

        [Column(TypeName = "int")]
        public int Products { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal WalletBalance { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Revenue { get; set; }

        [Column(TypeName = "decimal(3,2)")]
        public decimal Rating { get; set; }

        public DateOnly UpdatedDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);
    }
}
