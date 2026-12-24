using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class VaultTransferNewRequest
    {

        public int ShipmentID { get; set; }
        public string  status { get; set; }
        public string Shipmentstatus { get; set; }
        public int TransferFromVaultID { get; set; }
        public int TransferToVaultID { get; set; }
        public int TransferFromCustID { get; set; }
        public int TransferToCustID { get; set; }
        public int CarrierId { get; set; }
        public DateTime ScheduledDate { get; set; }
        public string HAWBNo { get; set; }
        public int MAWBNo { get; set; }
        public string Remarks { get; set; }

        public int NoOfPkg { get; set; }
        public string CommodityDesc { get; set; }
        public int ContentQuantity { get; set; }
        public decimal CommodityWT { get; set; }
        public decimal NetWtKG { get; set; }
        public decimal GrossWtKG { get; set; }
        public int commodityID { get; set; }
        public int CommodityUOMID { get; set; }
        public int TypeID { get; set; }
    }

}
