using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ESavarApp.Models
{
    public class ProductUpdateRequest
    {
        [Required, StringLength(100)]
        public string ProductName { get; set; }

        [Required]
        public float Rating { get; set; }

        [Required]
        public string Category { get; set; }

        [Required]
        public int Price { get; set; }

        [Required]
        public int Quantity { get; set; }

        public DateTime UpdatedTime {  get; set; } = DateTime.Now;
    }
}
