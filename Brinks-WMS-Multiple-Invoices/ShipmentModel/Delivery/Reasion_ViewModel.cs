using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.Delivery
{
   public  class Reasion_ViewModel
    {
        public class Resion_Model
        {
            public string remarks { get; set; }
            public int rejectedreasonid { get; set; }
            public Guid guid { get; set; }
            public int rejectedby { get; set; }
        }

       public  class ResionList
        {
            public int reasonid { get; set; }

            public int parentid { get; set; }
            public string reason { get; set; }
            
        }

    }
}
