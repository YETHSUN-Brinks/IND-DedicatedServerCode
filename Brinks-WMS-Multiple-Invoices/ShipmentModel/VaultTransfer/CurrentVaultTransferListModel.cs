using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.VaultTransfer
{
    public class CurrentVaultTransferListModel
    {
        public string shipmentid { get; set; }
        public string TransferFromVault { get; set; }
        public string vaulttransferid { get; set; }
        //  [Display(Name = "Shipper Name")]
        public string shippername { get; set; }
        public string consigneename { get; set; }
        public string Invoiceno { get; set; }
        
        //  [Display(Name = "MAWB#")]
        public string mawbno { get; set; }
        public string commodity { get; set; }
        public int balShipperQty { get; set; }
        public string balShipperWt { get; set; }
        public int balConsigneeQty { get; set; }
        public string balConsigneeWt { get; set; }
        public int balVaultQty { get; set; }
        public string balVaultWT { get; set; }

        public string DOQty_Todays { get; set; }
        public string DOWT_Todays { get; set; }
        public string Noofdeliveries_Todays { get; set; }
        public string NoofWindowdeliveries_Todays { get; set; }
        public string NoofDoorDeliveries_Todays { get; set; }
        public string VTQtyVaultOut_Todays { get; set; }
        public string VTWTVaultOut_Todays { get; set; }

        public int BranchId { get; set; }
        public string shipmentinvoiceid { get; set; }
        public string shipmentinvoicecommodityid { get; set; }
        public string Intransit_Qty_VT_OB { get; set; }
        public string Intransit_Weight_VT_OB { get; set; }
        public string Intransit_Qty_DO { get; set; }
        public string Intransit_Weight_DO { get; set; }
        public string branchname { get; set; }
        public string REPORTDATE { get; set; }
        public DateTime vaultindate { get; set; }
        public string VaultInQty_Today { get; set; }
        public string VaultInWeight_Today { get; set; }
        public string RO_QTY_Today { get; set; }
        public string RO_Weight_Today { get; set; }
        public string Vault_Opening_Bal_Qty { get; set; }
        public string Vault_Opening_Bal_Weight { get; set; }
        public string shipment_Bal_Qty { get; set; }
        public string shipment_Bal_Weight { get; set; }
        // public string BALVAULTQTY { get; set; }
        // public string BALVAULTWT { get; set; }
        //public string BALVAULTQTY { get; set; }
        //public string BALVAULTWT { get; set; }
        //public string RO_QTY_Today { get; set; }
        //public string RO_Weight_Today { get; set; }
        //public string Vault_Opening_Bal_Qty { get; set; }
        //public string Vault_Opening_Bal_Weight { get; set; }









    }
    public class CompleteEOD_UDT
    {
        public string shipmentid { get; set; }
        //  [Display(Name = "Shipper Name")]
        public string shippername { get; set; }
        public string consigneename { get; set; }
        //  [Display(Name = "MAWB#")]
        public string mawbno { get; set; }
        public string commodity { get; set; }
        public int balShipperQty { get; set; }
        public string balShipperWt { get; set; }
        public int balConsigneeQty { get; set; }
        public string balConsigneeWt { get; set; }
        public int balVaultQty { get; set; }
        public string balVaultWT { get; set; }
     
        public string DOQty_Todays { get; set; }
        public string DOWT_Todays { get; set; }
        public string Noofdeliveries_Todays { get; set; }
        public string NoofWindowdeliveries_Todays { get; set; }
        public string NoofDoorDeliveries_Todays { get; set; }
        public string VTQtyVaultOut_Todays { get; set; }
        public string VTWTVaultOut_Todays { get; set; }
        public string Intransit_Qty_VT_OB { get; set; }
        public string Intransit_Weight_VT_OB { get; set; }
        public string Intransit_Qty_DO { get; set; }
        public string Intransit_Weight_DO { get; set; }
        public string Invoiceno { get; set; }
        public string VaultInQty_Today { get; set; }
        public string VaultInWeight_Today { get; set; }


        public string Vault_Opening_Bal_Qty { get; set; }
        public string Vault_Opening_Bal_Weight { get; set; }
        public string RO_QTY_Today { get; set; }
        public string RO_Weight_Today { get; set; }



    }
}
