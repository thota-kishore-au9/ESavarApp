namespace ESavarApp.Models
{
    public class OrderResponse
    {
        public int OrderId { get; set; }

        public string BillingName { get; set; }

        public DateTime? Date { get; set; }

        public string PaymentStatus { get; set; }

        public decimal Total { get; set; }

        public string PaymentMethod { get; set; }

        public string OrderStatus { get; set; }
    }
}
