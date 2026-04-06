using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ESavarApp.Models
{
    public class Order : BaseEntity
    {   
        [Key]
        public int Id { get; set; }

        [Column(TypeName = "nvarchar(100)")]
        public string BillingName { get; set; }

        public DateTime? Date { get; set; }

        [Column(TypeName = "nvarchar(50)")]
        [RegularExpression("^(Paid|Awaiting Authorization|Payment Failed)$", ErrorMessage = "Status must be either 'Paid' or 'Awaiting Authorization' or 'Payment Failed' ")]
        public string PaymentStatus { get; set; }

        [Range(0, double.MaxValue)]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Total { get; set; }

        [Column(TypeName = "nvarchar(20)")]
        public string PaymentMethod { get; set; }

        [Column(TypeName = "nvarchar(20)")]
        [RegularExpression("^(Processing|Shipped|Delivered|Canceled)$", ErrorMessage = "Status must be either 'Processing' or 'Shipped' or 'Delivered' or 'Canceled' ")]
        public string OrderStatus { get; set; }
    }
}
