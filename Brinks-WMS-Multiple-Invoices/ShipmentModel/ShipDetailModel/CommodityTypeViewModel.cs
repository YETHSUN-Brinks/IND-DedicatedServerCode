using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.ShipDetailModel
{
    public  class CommodityTypeViewModel
    {
      public Guid guid { get; set; }

        public string  description { get; set; }

        public string code { get; set; }

        public string name { get; set; }

        public string group { get; set; }

        public string type { get; set; }

        public Guid CommodityGroup_Guid { get; set; }

        public DateTime CreatedDate { get; set; }

        public string CreatedUser { get; set; }
    }
}
