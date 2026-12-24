using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.VaultTransfer
{
    public class DOTNumberMainListModel
    {
        public Guid DOT_HeaderGuid { get; set; }
        public string DOTNumber { get; set; }
        public int Quantity { get; set; }
        public decimal Weight { get; set; }
        public DateTime? MovementDate { get; set; }
        public string mawbno { get; set; }
        public string invoiceno { get; set; }
        public string ShipperName { get; set; }
        public string ConsigneeName { get; set; }
        public string FromBranch { get; set; }
        public string ToBranch { get; set; }
        public string MovementType { get; set; }
        public string Status { get; set; }
        public Decimal TotalCharge { get; set; }
    }

    public class DOTMainListSearchModel
    {
        public Guid? ConsigneeGuid { get; set; }
        public string Mawbno { get; set; }
        public string MovementDateFrom { get; set; }
        public string MovementDateTo { get; set; }

        public string InvoiceNo { get; set; }
        public string DOTNumber { get; set; }
        public string DOTDateFrom { get; set; }
        public string DOTDateTo { get; set; }
        public string ConsigneeGuidstr { get; set; }
        public string BranchId { get; set; }
    }
    public class DOTNumberSearchModel
    {
        public Guid ShipperGuid { get; set; }
        public Guid ConsigneeGuid { get; set; }
        public string Mawbno { get; set; }
        public string MovementDateFrom { get; set; }
        public string MovementDateTo { get; set; }

        public string InvoiceNo { get; set; }
        public string DOTNumber { get; set; }
        public string BranchId { get; set; }

        public string ShipperGuidstr { get; set; }
        public string ConsigneeGuidstr { get; set; }
        public string BranchIdstr { get; set; }

    }
    //SP - [usp_GetPendingMovementForDOT_DOT]
    public class PendingMovementForDOT_Model
    {
        public Guid shipmentid { get; set; }
        public Guid Consignee_Guid { get; set; }
        public int branchid { get; set; }
        public string mawbno { get; set; }
        public string Shipper { get; set; }
        public string Consignee { get; set; }
        public DateTime? movementdate { get; set; }
        public DateTime? transferdate { get; set; }
        public DateTime? vaultindate { get; set; }
        public string invoiceno { get; set; }
        public int contentqty { get; set; }
        public decimal netweight { get; set; }
        public string FromBranch { get; set; }
        public string ToBranch { get; set; }
        public string Commodity { get; set; }
        public string ReferenceNo { get; set; }
        public string MovementType { get; set; }
        public string invoicevalue { get; set; }
        public string AWBNO { get; set; }
        public string VehicleNo { get; set; }
    }

    //SP - usp_InsertDOTDetail_DOT
    public class DOTDetail_Model
    {
        public Guid DOT_HeaderGuid { get; set; }
        public string DOTNumber { get; set; }
        public Decimal TransportationCost { get; set; }
        public Decimal LiabilityCharge { get; set; }
        public Decimal HolidayCharge { get; set; }
        public Decimal Total_invoicevalue { get; set; }
        public string Remarks { get; set; }
        public int AddedBy { get; set; }
        public int IsApproved { get; set; }
        public string DOTDate { get; set; }
        public Guid ConsigneeGuid { get; set; }
        public string AddEditApprove { get; set; }
        public string LiabilityPercentage { get; set; }
        public Decimal handlingcharge { get; set; }
        public Decimal Windowcharge { get; set; }
        public Decimal AdditionalDelivery { get; set; }
        public Decimal localdelcharg { get; set; }
    }
    public class DOTDetail_DataTable //udt_InsertDOTDetail_DOT
    {
        public Guid shipmentid { get; set; }
        public Guid consignee_guid { get; set; }
        public int branchid { get; set; }
        public string mawbno { get; set; }
        public string invoiceno { get; set; }
        public int trf_do_qty { get; set; }
        public decimal trf_do_weight { get; set; }
        public string movementdate { get; set; }
        public string transferdate { get; set; }
        public string vaultindate { get; set; }
        public string movementtype { get; set; }
        public string referenceno { get; set; }
    }
    public class DOTDocument_DataTable //udt_InsertDOTDocument_DOT
    {
        public string filename { get; set; }
        public string filepath { get; set; }
        public string doc_type { get; set; }
        //public string remarks { get; set; }
    }

    public class SelectedMovement_DOT
    {
        public string shipmentid { get; set; }
        public string movementtype { get; set; }
    }

    public class CancelDOTDetail_Model
    {
        public Guid DOT_HeaderId { get; set; }
        public int CancelledBy { get; set; }
        public string remarks { get; set; }
    }
}
