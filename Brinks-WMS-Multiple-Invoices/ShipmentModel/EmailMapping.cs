using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class EmailMapping
    {
        public int EmailId { get; set; }
        public string Email { get; set; }
        public string Branch { get; set; }
        public string EmailSendOption { get; set; }

    }

    public class EmailMappingSaveData
    {
        public List<EmailMapping> EmailMappingList {get; set;}
        public int EmailTypeId { get; set; }
        public int EmailGroupId { get; set; }
    }

    public class EmailMappingGridList
    {
        public string EmailTypeId { get; set; }
        public string EmailType { get; set; }
        public string EmailIdCount { get; set; }
    }

    public class EmailMappingEmailType
    {
        public string automailertypeid { get; set; }
        public string automailertype { get; set; }
    }
    public class EmailMappingEmailGroup
    {
        public string automailergroupid { get; set; }
        public string automailergroup { get; set; }
    }
    public class EmailMappingEmailSendOption
    {
        public string automailerSentOptionId { get; set; }
        public string automailerSentOption { get; set; }
    }

    //List of all email details
    public class EmailMappingAllMailDetailList
    {
        public int EmailId { get; set; }
        public string Email { get; set; }
        public string Branch { get; set; }
        public string EmailType { get; set; }
        public string EmailGroup { get; set; }
        public string EmailSendOption { get; set; }

    }


}
