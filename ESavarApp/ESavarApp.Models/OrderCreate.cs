using System.ComponentModel.DataAnnotations;

namespace ESavarApp.Models
{
    public class OrderCreate
    {
        [Required(ErrorMessage = "BillingName is required.")]
        public string BillingName { get; set; }

        public DateTime? Date { get; set; }

        [Required(ErrorMessage = "PaymentStatus is required.")]
        [RegularExpression("^(Paid|Awaiting Authorization|Payment Failed)$", ErrorMessage = "Status must be either 'Paid' or 'Awaiting Authorization' or 'Payment Failed' ")]
        public string PaymentStatus { get; set; }

        [Required(ErrorMessage = "Total is required.")]
        public decimal Total { get; set; }

        [Required(ErrorMessage = "PaymentMethod is required.")]
        public string PaymentMethod { get; set; }

        [Required(ErrorMessage = "OrderStatus is required.")]
        [RegularExpression("^(Processing|Shipped|Delivered|Canceled)$", ErrorMessage = "Status must be either 'Processing' or 'Shipped' or 'Delivered' or 'Canceled' ")]
        public string OrderStatus { get; set; }

        public DateOnly CreateDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);
    }
}
