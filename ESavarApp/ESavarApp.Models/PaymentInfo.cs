using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ESavarApp.Models
{
    public class PaymentInfo
    {
        [Key]
        public int Id { get; set; }

        [Column(TypeName = "nvarchar(50)")]
        [Required, StringLength(40)]
        public string PaymentSection { get; set; }

        [Required]
        [Column(TypeName = "char(16)")]
        public string CardNumber { get; set; }

        [Required]
        [Column(TypeName = "nvarchar(100)")]
        public string NameOnCard { get; set; }

        [Required]
        public DateTime ExpiryDate { get; set; }

        [Required]
        [Column(TypeName = "char(3)")]
        public string CVVCode { get; set; }

        public bool IsCashOnDelivery { get; set; }
    }
}