using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CDPStopEntry.Models
{
    public class AuditTrialModel
    {
        public string UniqueLeadId { get; set; }
        public DateTime? RequestReceivedOn { get; set; }
        public DateTime? ResponseUpdatedOn { get; set; }
        public DateTime? ResponseSentOnAPI { get; set; }
        public string APIMessage { get; set; }
        public string APIStatus { get; set; }
    }
}