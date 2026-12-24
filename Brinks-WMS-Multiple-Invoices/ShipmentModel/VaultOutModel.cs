using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class VaultOutModel
    {
        public string ShipmentID { get; set; }
        public string ShipperName { get; set; }
        public string Status { get; set; }

        [Display(Name = "Transfer From Vault")]
        public string Date_From_Valut { get; set; }
        [Display(Name = "Transfer TO Vault")]
        public string Date_To_Valut { get; set; }

        [Display(Name = "Transfer Date")]
        public string ScheduleDate { get; set; }

        [Display(Name = "MAWB#")]
        public string Mawb { get; set; }

        [Display(Name = "Shipment Status")]
        public string Shipmentstatus { get; set; }

        public string Requester { get; set; }
        public string Carrier { get; set; }
        public string DeleiveryTo { get; set; }
        public string Contact { get; set; }
        public string HAWB { get; set; }
        public string Customer { get; set; }
        public string DelieveryType { get; set; }

        public string  Consignee { get; set; }
        public string DOREFNo { get; set; }
        public string DeliveryDate { get; set; }
      
        public string Qty { get; set; }
        public string AviliableQty { get; set; }
        public string AviliableWt { get; set; }
        public string Weight { get; set; }
        public string  Commodity { get; set; }
        public string TransferFromBranch { get; set; }
        public string TransferToBranch { get; set; }

        public string NetWeight { get; set; }
        public string NoOfPiceses { get; set; }
        public string Branch { get; set; }

        public string TransferToCustomer { get; set; }
        public string TransferFromCustomer { get; set; }
        public string TransferQty { get; set; }
        public string TransferWt { get; set; }
    }
}
