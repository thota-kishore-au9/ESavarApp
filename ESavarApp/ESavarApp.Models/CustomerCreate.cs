using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ESavarApp.Models
{
    public class CustomerCreate
    {
        [Required(ErrorMessage = "Customer Name should not be empty")]
        [Column(TypeName = "nvarchar(100)")]
        public string CustomerName { get; set; }

        [Required(ErrorMessage = "Phone Number should not be empty")]
        [Column(TypeName = "nvarchar(20)")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Balance should not be empty")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Balance { get; set; }

        [Required(ErrorMessage = "Orders count should not be empty")]
        public int Orders { get; set; }

        public DateOnly CreateDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);

        [Required(ErrorMessage = "Status should not be empty")]
        [RegularExpression("^(Active|Blocked)$", ErrorMessage = "Status must be either 'Active' or 'Blocked'")]
        [Column(TypeName = "nvarchar(20)")]
        public string Status { get; set; }
    }
}
