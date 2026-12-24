using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.Delivery
{
    public class UploadOutBound
    {
        public Guid OBshipmentid_Guid { get; set; }
        public Guid shipmentid_Guid { get; set; }
        public Guid hawbid_Guid { get; set; }
        public Guid packinglistid { get; set; }
        public string barno { get; set; }
        public string boxmark { get; set; }
    }
}
