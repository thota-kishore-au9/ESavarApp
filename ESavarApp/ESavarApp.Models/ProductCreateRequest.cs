using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ESavarApp.Models
{
    public class ProductCreateRequest
    {
        [Required(ErrorMessage = "Please enter the productname"), StringLength(100)]
        public string ProductName { get; set; }

        [Required(ErrorMessage = "Please enter the rating")]
        public float Rating { get; set; }

        [Required(ErrorMessage = "Please enter the category")]
        public string Category { get; set; }

        [Required(ErrorMessage = "Please enter the price")]
        public int Price { get; set; }

        [Required(ErrorMessage = "Please enter the quantity")]
        public int Quantity { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
