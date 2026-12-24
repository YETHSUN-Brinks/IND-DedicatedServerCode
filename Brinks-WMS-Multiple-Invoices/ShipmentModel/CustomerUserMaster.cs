using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class CustomerUserMaster
    {
        public int UserMasterUserId { get; set; }
        public Guid GUID { get; set; }
        public Guid Customer_GUID { get; set; }
        public string Customer_Group_Name { get; set; }
        public string UserName { get; set; }
        public string Userid { get; set; }
        public string Password { get; set; }
        public string EmailID { get; set; }
        public string ContactNo { get; set; }
        public string EmployeeCode { get; set; }        
        public string isauthonticationval { get; set; }
        public int isauthontication { get; set; }
        public string isauthonticationstatus { get; set; }
        public string IsOTPRequiredval { get; set; }
        public int isOTPRequired { get; set; }

    }
}
