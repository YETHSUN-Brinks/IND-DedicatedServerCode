using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class EODStatusInConsigneeReportModel
    {
        public string response { get; set; }
        public string responseMessage { get; set; }
        public List<BranchListModel> BranchList { get; set; }
    }
    public class BranchListModel
    {
        public string BranchName { get; set; }
        public string InventoryDate { get; set; }
    }
}
