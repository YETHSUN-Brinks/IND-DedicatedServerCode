using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class ViewShipRemarks
    {
        public Guid Shipment_Guid { get; set; }

        public string statusname { get; set; }

        public Nullable<DateTime> StatusDate { get; set; }

        public string remark { get; set; }

        public Nullable<DateTime> added_on { get; set; }

        public string username { get; set; }

        public string mawbno { get; set; }
    }
}
