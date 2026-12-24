using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.Delivery
{
    public class AuthorizationPerson
    {
        public Guid authorizperson_Guid { get; set; }

        public Guid customer_Guid { get; set; }
        public string personname { get; set; }
        public string mobileno { get; set; }
    }

}
