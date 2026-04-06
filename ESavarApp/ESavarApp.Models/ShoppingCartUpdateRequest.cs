using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ESavarApp.Models
{
    public class ShoppingCartUpdateRequest
    {
        [Required,StringLength(500)]
        public string ProductDescription { get; set; }

        [Required]
        public int Price { get; set; }

        [Required]
        public int Quantity { get; set; }

        [Required]
        public int TotalPrice { get; set; }

        [Required, StringLength(300)]
        public string Notes { get; set; }

        public DateTime UpdatedTime { get; set; } = DateTime.Now;
    }
}
