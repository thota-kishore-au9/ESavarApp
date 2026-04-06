using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ESavarApp.Models
{
    public class CheckOutUpdateRequest
    {
        public BillingInfo BillingInfo { get; set; }

        public ShippingInfo ShippingInfo { get; set; }

        public PaymentInfo PaymentInfo { get; set; }
    }
}
