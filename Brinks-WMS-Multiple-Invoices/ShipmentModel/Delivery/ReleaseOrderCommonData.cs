using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.Delivery
{
  public class ReleaseOrderCommonData
    {
        public InsertReleaseOrderHeader header { get; set; }
        public List<ReleaseOrderPackingList> pckList { get; set; }
        public ReleaseOrderDocument docs { get; set; }
        public CancelReleaseOrderHeader Cancelheader { get; set; }
    }
}
