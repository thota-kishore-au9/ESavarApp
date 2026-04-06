namespace ESavarApp.Models
{
    public class CustomerResponse
    {
        public int CustomerId { get; set; }

        public string CustomerName { get; set; }

        public string PhoneNumber { get; set; }

        public decimal Balance { get; set; }

        public int Orders { get; set; }

        public DateTime LastOrder { get; set; }

        public string Status { get; set; }
    }
}
