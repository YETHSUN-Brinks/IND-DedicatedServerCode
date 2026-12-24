using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class RO_RequestViewModel
    {
        public string  MAWB { get; set; }
        public string  HAWB { get; set; }
        public string  Shipper { get; set; }
        public string  Consignee { get; set; }
        public string  AvaliableQty { get; set; }
        public string  AvaliableWt { get; set; }
        [Display(Name ="Net Qty")]
        public string GrossQty { get; set; }
        [Display(Name = "Net Wt")]
        public string GrossWt { get; set; }
        public string  Branch { get; set; }
        public string  ExecutionDate { get; set; }
        public string BalanceStock { get; set; }
    }
}
