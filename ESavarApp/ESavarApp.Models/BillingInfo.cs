using System.ComponentModel.DataAnnotations;

namespace ESavarApp.Models
{
    public class BillingInfo
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(200)]
        public string FirstName { get; set; }

        [Required, StringLength(200)]
        public string LastName { get; set; }

        [Required, Phone]
        public string PhoneNumber { get; set; }

        [Required, StringLength(1000)]
        public string Address { get; set; }

        [Required, StringLength(50)]
        public string City { get; set; }

        [Required, StringLength(50)]
        public string State { get; set; }

        [Required]
        public string ZipCode { get; set; }

        [Required, StringLength(100)]
        public string Country { get; set; }

        [Required, StringLength(500)]
        public string OrderNotes { get; set; }
    }
}