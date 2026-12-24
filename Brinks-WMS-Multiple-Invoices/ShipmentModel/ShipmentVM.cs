using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class ShipmentVM
    {
        public Guid Shipmentid_Guid { get; set; }
        public int branchid { get; set; }

        public string InvoiceDate { get; set; }
        public string DateOfReq { get; set; }
        public string Pickup_Address { get; set; }
        public string pickupdate { get; set; }

        public int status { get; set; } = 2;
        public int addedby { get; set; }
        public int noOfPallets { get; set; }


        public string invoicetype { get; set; }
        public string liablitycoverdby { get; set; }
        public string pickupby { get; set; }
        public string routeno_pickup { get; set; }
        public string pickupdocketno { get; set; }

        public Guid? BillToCustomer_Guid { get; set; }
        public Guid? NetWeightUomGuid { get; set; }
        public Guid? shipper_customer_guid { get; set; }

        public string remarks { get; set; }
        public string action { get; set; }

        public List<InvoiceRowDTO> InvoiceTable { get; set; }
    }

    public class InvoiceRowDTO
    {
        public Guid shipmentinvoiceid { get; set; }
        public Guid shipmentInvocecommodityid { get; set; }
        public string InvoiceNo { get; set; }
        public decimal InvoiceValue { get; set; }
        public string Commodity { get; set; }
        public Guid CommodityId { get; set; }
        public decimal NetWeight { get; set; }
        public int noofqty { get; set; }
        public string Brand { get; set; }
        public string Typeofdelivery { get; set; }
        public string DeliveryBranch { get; set; }
        public string DeliveryBranchId { get; set; }
        public string VaultInBranch { get; set; }
        public string VaultInBranchId { get; set; }
        public string action { get; set; }
        public string remarks { get; set; }
        public string BranchId { get; set; }
        public string DeliveryAddress { get; set; }
        public string DeliveryCustomer { get; set; }
        public string contentqty { get; set; }
        public string ConsigneeName { get; set; }
        public string MergeBoxNo { get; set; }
        public string Quantity { get; set; }
    }

}
