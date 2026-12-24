using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
  public class DenominationViewModel
    {
        public Guid guid { get; set; }
        

        public string name { get; set; }

        public string Currency { get; set; }

        public string Description { get; set; }

        public string Value { get; set; }

        public Guid Currency_Guid { get; set; }

        public DateTime CreatedDate { get; set; }

        public string CreatedUser { get; set; }
    }
}
