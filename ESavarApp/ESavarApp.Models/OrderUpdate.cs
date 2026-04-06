using System.ComponentModel.DataAnnotations;

namespace ESavarApp.Models
{
    public class OrderUpdate
    {
        public string? BillingName { get; set; }

        public DateTime? Date { get; set; }

        [RegularExpression("^(Paid|Awaiting Authorization|Payment Failed)$", ErrorMessage = "Status must be either 'Paid' or 'Awaiting Authorization' or 'Payment Failed' ")]
        public string? PaymentStatus { get; set; }

        public decimal? Total { get; set; }

        public string? PaymentMethod { get; set; }

        [RegularExpression("^(Processing|Shipped|Delivered|Canceled)$", ErrorMessage = "Status must be either 'Processing' or 'Shipped' or 'Delivered' or 'Canceled' ")]
        public string? OrderStatus { get; set; }

        public DateOnly UpdateDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);
    }
}
