using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class SendRptMFGrd
    {
        public string MutualFund { get; set; }
    }

    public class SendReportMFGrdBind
    {
        public Guid mutualfund_guid { get; set; }
        public string MutualFund_Name { get; set; }
        public int isSendReportIconEnable { get; set; }
    }
    public class SendRptGrd
    {
        public string Custodian { get; set; }
        public string MutualFund { get; set; }
        public string RequestedOn { get; set; }
        public string SendOn { get; set; }
    }
}
