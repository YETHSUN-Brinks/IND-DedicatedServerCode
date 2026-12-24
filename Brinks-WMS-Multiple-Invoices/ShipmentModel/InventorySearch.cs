using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class InventorySearch
    {
        public Guid ConsigneeGuid { get; set; }
        public Guid ShipperGuid { get; set; }
        public string Branchid { get; set; }
        public string Mawbno { get; set; }
        public Guid DeliveryToGuid { get; set; }
        public Guid CommoditygrpId { get; set; }
        public Guid CommodityTypegrpId { get; set; }
        public string Intransit { get; set; }
        public string ZeroHand { get; set; }       
        public string TransactionFromDate { get; set; }
        public string TransactionToDate { get; set; }
    }
    public class Inventry
    {
        public Guid shipmentid { get; set; }
        public Guid hawbid { get; set; }
        public string mawbno { get; set; }
        public string executiondate { get; set; }
        public string ShipperName { get; set; }
        public string ConsigneeName { get; set; }
        public string branchname { get; set; }
        public string commodity { get; set; }
       
        public string commoditytype { get; set; }
        public decimal qty { get; set; }
        public string NetWeight { get; set; }
        public string GrossWeight { get; set; }
        public decimal Reserve_Qty { get; set; }
        public string Reserve_Weight { get; set; }
        public decimal InHand_Qty { get; set; }
        public string InHand_Weight { get; set; }
        public string headerid { get; set; }
        public string BranchName { get; set; }
        public string EOD_Date { get; set; }
        public string EodGenerated_on { get; set; }
        public string EodGenerated_By { get; set; }




     
    }

    public class Inventrydata
    {
        public string eoddate { get; set; }
        public string branchname { get; set; }
        public string Shipper { get; set; }
        public string Consignee { get; set; }
        public string MAWB { get; set; }
        public int CommodityType { get; set; }
        public string InvoiceNo { get; set; }
        public string COMMODITY { get; set; }
        public int OPENING_BAL_QTY { get; set; }
        public string OPENING_BAL_WT { get; set; }
        public int DOQty_Todays { get; set; }
        public string DOWT_Todays { get; set; }
        public int NoOfDeliveries_Todays { get; set; }
        public string NoOfWindowDeliveries_Todays { get; set; }
        public string NoOfDoorDeliveries_Todays { get; set; }

        public string VTQty_Todays { get; set; }

        public string VTWT_Todays { get; set; }


        public string VTWT_Total_AsOnEodDate { get; set; }
        public string VTQTY_Total_AsOnEodDate { get; set; }
        public int ROWT_Total_AsOnEodDate { get; set; }

        public string ROQTY_Total_AsOnEodDate { get; set; }
        public string DOWT_Total_AsOnEodDate { get; set; }
        public string DOQTY_Total_AsOnEodDate { get; set; }

        public string VaultOpening_Balance_in_Qty_Virtual { get; set; }

        public string VaultOpeningBalance_in_Weight_Virtual { get; set; }
        public string VaultClosingBalance_in_Qty_Virtual { get; set; }
        public string VaultClosingBalance_in_Weight_Virtual { get; set; }
        public int Shipper_Customer_Group_Guid { get; set; }

        public string BALVAULTQTY { get; set; }

        public string BALVAULTWT { get; set; }

        public string ROQty_Todays { get; set; }

        public string ROWT_Todays { get; set; }


        public string BALSHIPPERQTY { get; set; }


        public string BALSHIPPERWT { get; set; }

        public string BALCONSIGNEEQTY { get; set; }

        public string BALCONSIGNEEWT { get; set; }

}
    public class Customer
    {
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
    }

    public class Site
    {
        public int SiteID { get; set; }
        public string SiteName { get; set; }
    }

    public class Vault
    {
        public int VaultID { get; set; }
        public string VaultName { get; set; }
    }
    public class Area
    {
        public int AreaID { get; set; }
        public string AreaName { get; set; }
    }
    public class Position
    {
        public int PositionID { get; set; }
        public string PositionName { get; set; }
    }
   
    public class Stack
    {
        public int StackID { get; set; }
        public string StackName { get; set; }
    }
    public class CommodityGroup
    {
        public int CommodityGroupID { get; set; }
        public string CommodityGroupName { get; set; }
    }
    public class CommodityType
    {
        public Guid CommodityTypeID { get; set; }
        public string CommodityTypeName { get; set; }
    }

    public class EODSearch
    {
        public string eoddate { get; set; }
        public string branchids { get; set; }
        public string headerid { get; set; }

    }
    
}
