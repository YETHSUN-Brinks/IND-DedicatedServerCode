using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.Delivery
{
   public class ReleaseOrderSearch
    {
        public int StatusId { get; set; }
        public Guid ConsigneeGuid { get; set; }
        public Guid ShipperGuid { get; set; }
        public string Branchid { get; set; }
        public string Mawbno { get; set; }
		//updated on 21052024 for release order
public int IncludeStatusid { get; set; }
public string ReleaseFromDate { get; set; }
public string ReleaseToDate { get; set; }
    }
}
