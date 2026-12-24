using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class Customer_ViewModel
    {
        [DisplayName("Guid")]
        public string GUID { get; set; }
        [DisplayName("Customer Code")]
        public string CustomerCodeExternalReference { get; set; }
        [DisplayName("Customer Name")]
        public string CustomerFullName { get; set; }
        [DisplayName("City")]
        public string CitryName { get; set; }
        [DisplayName("Address")]
        public string CustomerAddress { get; set; }
        [DisplayName("Email")]
        public string CustomerEmail { get; set; }
        [DisplayName("Postel Code")]
        public string PostelCode { get; set; }
        [DisplayName("Telephone")]
        public string TelephoneNo { get; set; }
        [DisplayName("Fax")]
        public string FaxNo { get; set; }
        [DisplayName("Country")]
        public string MasterCountryName { get; set; }
        public string MasterStite_Guid { get; set; }
        [DisplayName("SiteCode")]
        public int sitecode { get; set; }

        public string gstnumber { get; set; }
    }

    public class PrimaryPickup
    {
        public string shipmentid { get; set; }
        public string consignee_name { get; set; }
        public string consignee_address { get; set; }
        public string branchname { get; set; }
        public string invoiceno { get; set; }

    }
}
