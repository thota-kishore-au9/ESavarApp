namespace ESavarApp.Models
{
    public class SellerResponse
    {
        public int SellerId { get; set; }

        public string SellerName { get; set; }

        public int Products { get; set; }

        public decimal WalletBalance { get; set; }

        public decimal Revenue { get; set; }

        public decimal Rating { get; set; }
    }
}
