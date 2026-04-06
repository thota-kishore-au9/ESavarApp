using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ESavarApp.Models
{
    [Table("Checkout")]
    public class CheckOutDB : BaseEntity
    {   
        public int BillingInfoId { get; set; }
        public BillingInfo BillingInfo { get; set; }

        public int ShippingInfoId { get; set; }
        public ShippingInfo ShippingInfo { get; set; }

        public int PaymentInfoId { get; set; }
        public PaymentInfo PaymentInfo { get; set; }
    }
}
