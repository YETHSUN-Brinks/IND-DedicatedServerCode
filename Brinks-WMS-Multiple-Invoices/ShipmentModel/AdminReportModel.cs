using System.Collections.Generic;

namespace ShipmentModel
{
    public class AdminReportModel
    {
        public AdminReportModel()
        {
            ReportTypes = new Dictionary<string, string>
                       {
                { "Active Users Report","Active Users Report"},
                { "Inactive Users Report","Inactive Users Report"},
                { "Admin Account Report","Admin Account Report"},
                { "Dormant Account Report","Dormant Account Report"},
                { "Group Permission Report","Group Permission Report" }
            };
            Days = 0;
        }

        public string year { get; set; }
        public string month { get; set; }
        public string yearmonth { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public int Days { get; set; }
        public Dictionary<string, string> ReportTypes { get; set; }
        public string SelectedReportType { get; set; }
    }
}
