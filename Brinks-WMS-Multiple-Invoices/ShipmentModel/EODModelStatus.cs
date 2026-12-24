using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class EODModelStatus
    {
        public string response { get; set; }
        public string responseMessage { get; set; }
        public List<BranchEODModel> BranchEODList { get; set; }
    }
    public class BranchEODModel
    {
        public string BranchName { get; set; }
        public string EODDate { get; set; }
    }
}
