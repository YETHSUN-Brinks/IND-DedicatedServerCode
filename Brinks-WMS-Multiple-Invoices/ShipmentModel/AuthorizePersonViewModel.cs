using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
   public class AuthorizePersonViewModel
    {
        public Guid Guid { get; set; }
        public Guid Customer_Guid { get; set; }
        public string CustomerName { get; set; }
        public string AuthorizePerson { get; set; }        
        public string CityName { get; set; }
        public string CustomerAddress { get; set; }
        public string Contact { get; set; }
        public string CreatedUser { get; set; }
        public string modifiedUser { get; set; }
        


    }
}
