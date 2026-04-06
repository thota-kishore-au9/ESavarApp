using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ESavarApp.Models
{
    public class ShoppingCartCreateRequest
    {
        [Required(ErrorMessage = "Please enter the description"), StringLength(500)]
        public string ProductDescription { get; set; }

        [Required(ErrorMessage = "Please enter the price")]
        public int Price { get; set; }

        [Required(ErrorMessage = "Please enter the quantity")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Please enter the TotalPrice")]
        public int TotalPrice { get; set; }

        [Required, StringLength(300)]
        public string Notes { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
