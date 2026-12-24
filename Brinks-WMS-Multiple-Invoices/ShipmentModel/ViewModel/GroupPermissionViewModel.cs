using ShipmentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShipmentModel.ViewModel
{
    public class GroupPermissionViewModel
    {
        public GroupPermissionMaster model { get; set; }
        public PageMaster pageMaster { get; set; }
        public PagePermissionMaster pagepermissionMaster { get; set; }
        public List<PageMaster> pageList { get; set; }
        public List<PageMaster> permissionpageList { get; set; }
        public List<PagePermissionMaster> permissionList { get; set; }

        public List<string> PagePermissionIds { get; set; }
    }
}