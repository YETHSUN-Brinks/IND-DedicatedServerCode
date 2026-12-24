using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class DeliveryOut
    {
        public int ROID { get; set; }
        public string Status { get; set; }
        public string ShipperName { get; set; }
        public string ConsigneeName { get; set; }
        public string MAWB { get; set; }
        public string HAWB { get; set; }
        public string CommodityType { get; set; }
        [Display(Name ="Release Qty")]
        public string RequestedQty { get; set; }
        [Display(Name = "Release WT")]
        public string RequestedWt { get; set; }
        public string RODate { get; set; }
        public string RoNumber { get; set; }
        public int MyProperty { get; set; }
        public string AvailableQty { get; set; }
        [Display(Name ="MAWB Date")]
        public string Date { get; set; }
        public string Commodity { get; set; }
        public string AvailableWt { get; set; }
           //Bar details of RO 
        public string  BarNumber { get; set; }
        public string  Weight { get; set; }
        public string   Qty { get; set; }

        public string  NetWeight { get; set; }
        [Display(Name ="No Of Qty")]
        public string  NoOfPiceses { get; set; }

        [Display(Name ="Ref. #")]
        public string  RoRefNo { get; set; }
        public string  BalanceStock { get; set; }
        public string Branch { get; set; }
    }
}
