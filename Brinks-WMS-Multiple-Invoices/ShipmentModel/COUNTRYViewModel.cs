using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class COUNTRYViewModel
    {
        public Guid Guid { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string ISOCode { get; set; }
        public string WeightUnit { get; set; }
        public string Language { get; set; }
        public string Currency { get; set; }

        public Guid Langauge_Guid { get; set; }

        public Guid UOM_Guid { get; set; }
        

        public Guid Currency_Guid { get; set; }

        public string CreatedUser { get; set; }
        public string CreatedDate { get; set; }
        public string ModifiedDate { get; set; }


    }
}
