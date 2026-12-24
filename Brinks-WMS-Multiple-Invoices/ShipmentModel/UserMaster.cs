using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class UserMaster
    {
        public int Userid { get; set; }
        public string UserName { get; set; }
        public int GroupId { get; set; }
        public string GroupName { get; set; }
        public int BranchId { get; set; }
        public string BranchIds { get; set; }
        public string BranchName { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeCode { get; set; }
        public string Country { get; set; }        
        public string Password { get; set; }
        public string UserStatus { get; set; }
        public string Remarks { get; set; }
        public string CountryName { get; set; }
        public string CountryGuid { get; set; }

    }
}
