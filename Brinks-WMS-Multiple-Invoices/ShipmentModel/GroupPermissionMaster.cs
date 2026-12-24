using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class GroupPermissionMaster
    {
        public int GroupID { get; set; }
        public int PageID { get; set; }
        public int PermissionID { get; set; }
        public string PageName { get; set; }
        public string GroupName { get; set; }
        public string PermissionName { get; set; }
    }

    public class ColomnPermissionMaster
    {
        public int userid { get; set; }
        public string username { get; set; }
        public string ColomnAccess { get; set; }
        public string ColomnName { get; set; }
    }
}
