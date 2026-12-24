using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class UserModel
    {
        public string EmployeeName { get; set; }
        public string Country { get; set; }
        public string UserName { get; set; }
        public int UserID { get; set; }
        public int UserGroupID { get; set; }
        public int BranchID { get; set; }
        public string BranchIDs { get; set; }
        public bool GADUser { get; set; }
        public string country_guid { get; set; }
    }

    public class UserGADModel
    {
        public string username { get; set; }
        public string empname { get; set; }
        public string email { get; set; }
        public string employeeid { get; set; }
    }
}
