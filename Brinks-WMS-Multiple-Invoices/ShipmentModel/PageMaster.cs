using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class PageMaster
    {
        public int PageId { get; set; }
        public string PageName { get; set; }
        public int? ParentPageId { get; set; }
        public string ParentPageName { get; set; }
        public string ActionName { get; set; }
        public string Description { get; set; }
    }

    public class PagePermissionMaster
    {
        public int PageId { get; set; }
        public int PermissionId { get; set; }
        public string AccessName { get; set; }
        //public int interfaceid { get; set; }
        public string Remarks { get; set; }
        
    }
}
