using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.VaultTransfer
{
    public class VaultTransferPackingList
    {

        public Guid Transfer_From_PackingList_Guid { get; set; }
        public Guid Transfer_To_PackingList_Guid { get; set; }
        public Guid Transfer_From_Shipment_Guid { get; set; }
        public Guid Transfer_To_Shipment_Guid { get; set; }
        public Guid Transfer_From_HAWB_Guid { get; set; }
        public Guid Transfer_To_HAWB_Guid { get; set; }

        public Guid shipmentid_Guid { get; set; }
        public Guid vaulttransfer_Guid { get; set; }
        public Guid hawbid_Guid { get; set; }
        public string barno { get; set; }
        public decimal weight { get; set; }
        public Guid weight_UOM_Guid { get; set; }
        public string brand { get; set; }
        public string boxmark { get; set; }
        public string fineness { get; set; }
        public int statusid { get; set; }
        public string action { get; set; }
        public string dbStatus { get; set; }
        public string Code { get; set; }
        public Guid bar_type_Guid { get; set; }
        public string Barname { get; set; }
        public string RO_NO { get; set; }
    }

    public class VaultMovePackingList
    {
        public Guid Transfer_From_PackingList_Guid { get; set; }
        public Guid packinglistid { get; set; }
        public Guid shipmentid_Guid { get; set; }
        public Guid hawbid_Guid { get; set; }
        public string barno { get; set; }
        public decimal weight { get; set; }
        public string brand { get; set; }
        public string boxmark { get; set; }
        public string fineness { get; set; }
        public int statusid { get; set; }
        public string Code { get; set; }
        public string Barname { get; set; }
        public Guid weight_UOM_Guid { get; set; }
        public Guid bar_type_Guid { get; set; }
        public string RO_NO { get; set; }
    }
}
