using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class ClubMovementSearchDOM
    {
        public string BilltoCustomerId { get; set; }
        public string ClientId { get; set; }
        public int BranchId { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string StatusId { get; set; }

    }
}
