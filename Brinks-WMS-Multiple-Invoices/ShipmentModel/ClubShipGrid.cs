using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class ClubShipGrid
    {
        public long clubmovementdetailid { get; set; }
        public long clubmovementheaderid { get; set; }
        public Guid shipmentId { get; set; }
        public Guid billToCustomerGuid { get; set; }
        public string billToCustomer { get; set; }
        public string DocketNo { get; set; }
        public string InvoiceNo { get; set; }
        public DateTime InvoiceDate { get; set; }
        public string CustomerFullName { get; set; }

        public int noofpackages { get; set; }
        public decimal NetWeight { get; set; }
        public string Commodity { get; set; }
        public string TypeOfDelivery { get; set; }
        public string branchName { get; set; }
        public string Type { get; set; }
    }

    public class ClubShipSearch
    {
        public string ShipmentDate { get; set; }
        public string BranchId { get; set; }
        public Guid ShipperCustGuid { get; set; }
        public Guid BillToCustGuid { get; set; }
        public string Type { get; set; }
    }
}
