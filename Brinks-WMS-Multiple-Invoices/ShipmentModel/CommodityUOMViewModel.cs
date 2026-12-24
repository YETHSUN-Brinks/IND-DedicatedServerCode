using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class CommodityUOMViewModel
    {
        public Guid guid { get; set; }

        public string code { get; set; }

        public string name { get; set; }      

        public string description { get; set; }  

        public DateTime CreatedDate { get; set; }

        public string CreatedUser { get; set; }
    }
}
