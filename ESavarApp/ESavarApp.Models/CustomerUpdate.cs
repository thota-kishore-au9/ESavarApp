using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ESavarApp.Models
{
    public class CustomerUpdate
    {
        [Column(TypeName = "nvarchar(100)")]
        public string? CustomerName { get; set; }

        [Column(TypeName = "nvarchar(20)")]
        public string? PhoneNumber { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? Balance { get; set; }

        public int? Orders { get; set; }

        [RegularExpression("^(Active|Blocked)$", ErrorMessage = "Status must be either 'Active' or 'Blocked'")]
        [Column(TypeName = "nvarchar(20)")]
        public string? Status { get; set; }

        public DateOnly UpdatedDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);
    }
}
