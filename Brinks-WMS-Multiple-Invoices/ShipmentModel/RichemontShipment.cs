using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    class RichemontShipment
    {
    }
    public class InvoiceUploadVM
    {
        public string InvoiceNo { get; set; }
        public decimal InvoiceValue { get; set; }
        public string Commodity { get; set; }
        public Guid CommodityID { get; set; }
        public decimal NetWeight { get; set; }
        public int Quantity { get; set; }
        public string MergeBoxNo { get; set; }
        public string Brand { get; set; }
        public string NameOfConsignee { get; set; }
        public string DeliveryCustomer { get; set; }
        public string DeliveryAddress { get; set; }
        public string TypeOfDelivery { get; set; }
        public string DeliveryBranch { get; set; }
        public string DeliveryBranchId { get; set; }
        public string VaultInBranch { get; set; }
        public string VaultInBranchId { get; set; }
        public string BranchID { get; set; }
        public string Remarks { get; set; }
        public string ErrorMessage { get; set; }
    }
    public class InvoiceExcelVM
    {
        public Guid shipmentinvoiceid { get; set; } = Guid.NewGuid();

        public string invoiceno { get; set; }
        public decimal invoicevalue { get; set; }
        public string commodity { get; set; }
        public decimal netweight { get; set; }
        public int quantity { get; set; }
        public string mergeboxno { get; set; }
        public string brand { get; set; }
        public string consignee { get; set; }
        public string deliveryaddress { get; set; }
        public string typeofdelivery { get; set; }
        public string deliverybranch { get; set; }
        public string vaultinbranch { get; set; }
        public string remarks { get; set; }

        public string errormessage { get; set; }
        public bool isproblematic { get; set; }
    }

}
