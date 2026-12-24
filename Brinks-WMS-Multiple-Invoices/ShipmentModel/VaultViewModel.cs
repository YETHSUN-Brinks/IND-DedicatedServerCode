using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class VaultViewModel
    {

        public Guid guid { get; set; }

        public string code { get; set; }

        public string name { get; set; }

        public string VaultCode { get; set; }

        public string VaultName { get; set; }

        public string VaultType { get; set; }

        public string description { get; set; }

        public DateTime CreatedDate { get; set; }

        public string CreatedUser { get; set; }

    }
}
