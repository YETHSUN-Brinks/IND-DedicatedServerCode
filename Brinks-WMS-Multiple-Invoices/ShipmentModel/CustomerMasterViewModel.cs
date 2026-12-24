using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
   public class CustomerMasterViewModel
    {
        public Guid Guid { get; set; }
        public Guid Customer_Guid { get; set; }
        public string CustomerName { get; set; }
        public string username { get; set; }
        public string userid { get; set; }
        public string password { get; set; }
        public string addedby { get; set; }
        public DateTime addedon { get; set; }
        public string modifiedby { get; set; }
        public DateTime modifiedon { get; set; }
    }
}
