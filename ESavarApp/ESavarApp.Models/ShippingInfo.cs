using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ESavarApp.Models
{
    public class ShippingInfo
    {
        [Key]
        public int Id { get; set; }

        [Column(TypeName = "nvarchar(100)")]
        [Required, StringLength(200)]
        public string FirstName { get; set; }

        [Column(TypeName = "nvarchar(200)")]
        [Required, StringLength(200)]
        public string LastName { get; set; }

        [Column(TypeName = "nvarchar(20)")]
        [Required, Phone]
        public string PhoneNumber { get; set; }

        [Column(TypeName = "nvarchar(1000)")]
        [Required, StringLength(1000)]
        public string Address { get; set; }

        [Column(TypeName = "nvarchar(50)")]
        [Required, StringLength(50)]
        public string City { get; set; }

        [Column(TypeName = "nvarchar(50)")]
        [Required, StringLength(50)]
        public string State { get; set; }

        [Column(TypeName = "nvarchar(10)")]
        [Required]
        public string ZipCode { get; set; }

        [Column(TypeName = "nvarchar(100)")]
        [Required, StringLength(100)]
        public string Country { get; set; }

        [Column(TypeName = "nvarchar(500)")]
        [Required, StringLength(500)]
        public string OrderNotes { get; set; }

        [Column(TypeName = "nvarchar(50)")]
        [Required, StringLength(50)]
        public string ShippingMethod { get; set; }
    }
}