using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ESavarApp.Models
{
    public class ProductResponse
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; }

        public float Rating { get; set; }

        public string Category { get; set; }

        public int Price { get; set; }

        public int Quantity { get; set; }
    }
}
