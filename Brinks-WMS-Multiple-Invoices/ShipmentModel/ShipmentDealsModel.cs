using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class Shipemtaddrackpallet
    {
        public Guid rackguid { get; set; }
        public Guid palletguid { get; set; }
        public Guid shipmentguid { get; set; }
        public string rackno { get; set; }
        public string palletno { get; set; }
        public string quantity { get; set; }
        public string weight { get; set; }
        public string availableweight { get; set; }
        public string availblequantity { get; set; }
        public string addedon { get; set; }
    }
    public class ShipmentDealsModel
    {
        public Guid ShipmentDealGuid { get; set; }
        public string CustodianName { get; set; }
        public string MutualFundName { get; set; }
        public string AuthorizedParty { get; set; }
        public string Commodity { get; set; }
        public int DealQty { get; set; }
        public decimal DealWeight { get; set; }
        public int RemainingQty { get; set; }
        public decimal RemainingWeight
        {
            get; set;
        }
    }
    public class ShipmentDealDetailModel
    {
        public Guid DealId { get; set; }
        public string DealDate { get; set; }
        public string RefNo { get; set; }
        public string Dealqty { get; set; }
        public string Deatweight { get; set; }
        public int RemainingQty { get; set; }
        public decimal RemainingWeight { get; set; }
        // public List<ListEtf> etfList { get; set; }
        public int isInternalVaultIn { get; set; }
        public string shipmentdealoutid { get; set; }
        public string remarks { get; set; }
        public string branch { get; set; }
        public string commodity { get; set; }
        public string Custodian { get; set; }
        public string Mutualfund { get; set; }
        public string SubCommodity { get; set; }
        public string Dealrefno { get; set; }
        public string AutorizeParty { get; set; }
        public string statusid { get; set; }
        public string addedit { get; set; }
        public string VTInRefeNo { get; set; }
    }
    public class ShipmentDealPackinglistModel
    {
        public Guid Packinglist_Guid { get; set; }
        public string Brand { get; set; }
        public string BarNo { get; set; }
        public decimal Weight { get; set; }
        public Guid Weight_Unit { get; set; }
        [Display(Name = "Pallet Number")]
        public string PalletName { get; set; }
        [Display(Name = "Rack Number")]
        public string RackName { get; set; }
        public Guid PalletGuid { get; set; }
        public Guid RackGuid { get; set; }
        public string DealInDate { get; set; }
        public string DealInRefNo { get; set; }
        [Display(Name = "DealIn Authorized Party")]
        public string DealInAP { get; set; }
        public string Mawbno { get; set; }
        public string Invoiceno { get; set; }

    }

    public class ShipmentDealOutPackinglistModel
    {
        public string Packinglist_Guid { get; set; }
    }
    public class DealDocUploadModel
    {
        public Guid Deal_Guid { get; set; }
        public long documentid { get; set; }
        public string path { get; set; }
        public string filename { get; set; }
        public int addedby { get; set; }
        public string remarks { get; set; }
    }
    public class ShipmentDeal_DODetail
    {
        public Guid ShipmentId { get; set; }
        public Guid DO_Guid { get; set; }
        public string DODate { get; set; }
        public string DORefNo { get; set; }
        public int DOQty { get; set; }
        public decimal DOWeight { get; set; }
        public string DeliveryDate { get; set; }
        public string MAWBNo { get; set; }
        public string InvoiceNo { get; set; }
    }
    public class ViewOrNewPalletModel
    {
        public Guid Pallet_Guid { get; set; }
        public Guid Rack_Guid { get; set; }
        public string Pallet_Number { get; set; }
        public string Rack_Number { get; set; }
        public decimal Total_Weight { get; set; }
        public decimal Available_Weight { get; set; }
        public string AddedOn { get; set; }
        public string StatusName { get; set; }
        public string custodian { get; set; }
        public string Athrizeparty { get; set; }
        public string mutualfund { get; set; }
        public string rackweight { get; set; }
        public string pallet_weight { get; set; }
        public string pallet_qty { get; set; }
    }
    public class ViewOrNewRackModel
    {
        public Guid Rack_Guid { get; set; }
        public string Rack_Number { get; set; }
        public decimal Total_Weight { get; set; }
        public decimal Available_Weight { get; set; }
        public string AddedOn { get; set; }
        public string StatusName { get; set; }
    }
    public class ShipmentSelection
    {
        public string UniqueId { get; set; }
        public string branch { get; set; }
        public string shippername { get; set; }
        public string consignee { get; set; }
        public string MAWNO { get; set; }
        public string Invoiceno { get; set; }
        public string Vaultindate { get; set; }
        public string Commodity { get; set; }
        public string ShipmentQty { get; set; }
        public string shipmentWeight { get; set; }
        public string AvailableQty { get; set; }
        public string AvailableWeight { get; set; }
        public string SelectedQuantity { get; set; }
        public string SelectedWeight { get; set; }
    }
    public class ShipmentDealOutModel
    {
        public Guid DealId { get; set; }
        public string DealDate { get; set; }
        public string RefNo { get; set; }
        public string Dealqty { get; set; }
        public string Deatweight { get; set; }
        public int RemainingQty { get; set; }
        public decimal RemainingWeight { get; set; }
        public int isInternalVaultIn { get; set; }
        public string shipmentdealoutid { get; set; }
        public string remarks { get; set; }
        public string branch { get; set; }
        public Guid commodity { get; set; }
        public Guid Custodian { get; set; }
        public Guid Mutualfund { get; set; }
        public Guid SubCommodity { get; set; }
        public string Dealrefno { get; set; }
        public int addedby { get; set; }
        public string action { get; set; }
        public string statusid { get; set; }
        public string FromDate { get; set; }
        public string Todate { get; set; }
        public Guid Authrizeparty { get; set; }
        public string CustodianName { get; set; }
        public string Authorizepartyname { get; set; }
        public string commodityname { get; set; }
        public string Mutualfundname { get; set; }
        public string clickButton { get; set; }
        public string purity { get; set; }
        public string barno { get; set; }
        public string boxno { get; set; }
        public string rackno { get; set; }
        public string VTInRefeNo { get; set; }

    }

    public class TblCustodian
    {
        public Guid guid { get; set; }
        public string Custodian_Name { get; set; }
        public string Custodian_Code { get; set; }
    }
    public class tblCustDetails
    {
        public Guid CustodianId { get; set; }
        public string Custodian_Name { get; set; }
    }
    public class TblMutualFund
    {
        public Guid guid { get; set; }
        public string MutualFund_Code { get; set; }
        public string MutualFund_Name { get; set; }
        public string etfavailableweight { get; set; }
        public string etfavailableqty { get; set; }
    }
    public class TblSubCommodity
    {
        public Guid ETFShipmentID { get; set; }
        public Guid SubCommodity_Guid { get; set; }
        public string SubCommodity { get; set; }
        public string GroupNo { get; set; }
        public string palletNo { get; set; }
        public int AvailableCapacity { get; set; }
        public string etfavailableweight { get; set; }
        public string etfavailableqty { get; set; }
    }
    public class TblMutualFundQRETF
    {
        public Guid ETFShipmentID { get; set; }
        public Guid MutualFund_Guid { get; set; }
        public string MutualFund_Name { get; set; }
        public string GroupNo { get; set; }
    }
    public class TblAuthorize
    {
        public Guid guid { get; set; }
        public string Customer_Code { get; set; }
        public string Customer_Name { get; set; }
    }

    public class TblCommodity
    {
        public Guid guid { get; set; }
        public string Name { get; set; }
    }
    public class TblBranch
    {
        public Guid guid { get; set; }
        public int BranchId { get; set; }
        public string branchName { get; set; }
    }

    public class ListEtf
    {
        public string DealInId { get; set; }
        public Guid ShipmentId { get; set; }
        public string Mawbno { get; set; }
        public string InvoiceNo { get; set; }
        public string vaultindate { get; set; }
        public int ShipmentNetQty { get; set; }
        public decimal ShipmentNetWeight { get; set; }
        public int ShipmentAvlQty { get; set; }
        public decimal ShipmentAvlWt { get; set; }
        public int SelectedQuantity { get; set; }
        public decimal SelectedWeight { get; set; }
        public int isInternalVaultIn { get; set; }
        public string DealId { get; set; }
        public string DealDate { get; set; }
        public string RefNo { get; set; }
        public int Dealqty { get; set; }
        public string Dealweight { get; set; }
        public string ETFShipmentId { get; set; }
        public string remarks { get; set; }
        public string DONumber { get; set; }
        public string AutorizeParty { get; set; }
        public int statusid { get; set; }
        public string Action { get; set; }
    }

    public class DealInDetailModel
    {
        public Guid DealId { get; set; }
        public string DealDate { get; set; }
        public string RefNo { get; set; }
        public int Dealqty { get; set; }
        public string Dealweight { get; set; }
        public Guid ETFShipmentId { get; set; }
        public string remarks { get; set; }
        public string DONumber { get; set; }
        public Guid AutorizeParty { get; set; }
        public int statusid { get; set; }
        public string Action { get; set; }
        public int addedby { get; set; }
    }

    public class DIBarNumber
    {
        public Guid ShipmentGuid { get; set; }
        public string InvoiceNo { get; set; }
        public Guid ShipmentIdGuid { get; set; }
        public string brand { get; set; }
        public string BarNo { get; set; }
        public decimal Weight { get; set; }
    }
    public class DIETFDeatail
    {
        public Guid ETFShipmentId { get; }
        public Guid DealInId { get; }
        public Guid CustodianId { get; set; }
        public Guid MutualFundId { get; set; }
        public Guid CommodityId { get; set; }
        public int Branchid { get; set; }
        public Guid Customer_Group_Guid { get; set; }
        public int statusId { get; }
        public int addedby { get; set; }
        public string RefernceNo { get; set; }
        public int Qty { get; set; }
        public decimal Weight { get; set; }
        public string DealIndate { get; }
        public List<ETFGriddeatil> EtfInvoiceDetail { get; set; }
    }
    public class ETFGriddeatil
    {
        public Guid ShipmentId { get; set; }
        public string Mawbno { get; set; }
        public string InvoiceNo { get; set; }
        //public string VaultInDate { get; set; }
        public int ShipmentNetQty { get; set; }
        public decimal ShipmentNetWeight { get; set; }
        public int ShipmentAvlQty { get; set; }
        public decimal ShipmentAvlWt { get; set; }
        public int SelectedQuantity { get; set; }
        public decimal SelectedWeight { get; set; }
    }

    public class QRCodeType
    {
        public Guid guid { get; set; }
        public string Name { get; set; }
    }

    public class TblQrMutualFund
    {
        public Guid guid { get; set; }
        public string MutualFund_Code { get; set; }
        public string MutualFund_Name { get; set; }
    }
    public class TblCust
    {
        public Guid Guid { get; set; }
        public string Custodian_Code { get; set; }
        public string Custodian_Name { get; set; }

    }
}

