using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class CustomerViewModel
    {
        public Guid Guid { get; set; }

        public string CustomerName { get; set; }

        public bool IscustomerUltimate { get; set; }
        // public int IsUltimateCustomer1 { get; set; }

        public string CustomerCodeExternalReference { get; set; }


        public string CityName { get; set; }

        public Guid City_Guid { get; set; }

        public string CustomerAddress { get; set; }

        public string Email { get; set; }

        public string PostalCode { get; set; }

        public string TelephoneNo { get; set; }

        public string FaxNo { get; set; }

        public Guid MasterStite_Guid { get; set; }

        public Guid Country_Guid { get; set; }

        public string SiteCountry { get; set; }

        public string SiteName { get; set; }

        public string SiteCode { get; set; }

        public Guid State_Guid { get; set; }

        public string StateName { get; set; }

        public dynamic StateList { get; set; }
        public List<CityViewModel> CityList { get; set; } = new List<CityViewModel>();

        public Guid CustomerGroup_Guid { get; set; }
        public string CustomerType { get; set; }
        public int Added_By { get; set; }

        // public string modifiedUser { get; set; }
    }
}
