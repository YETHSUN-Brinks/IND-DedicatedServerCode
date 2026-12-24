using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.Delivery
{
   public class ExportOBPackingListExcelData
    {
        public string invoice { get; set; }
        public string commoditytype { get; set; }
        public string mawbno { get; set; }
        public string barno { get; set; }
        public string containerno { get; set; }
        public decimal weight { get; set; }
        public string weighttype { get; set; }
        public string brand { get; set; }
        public string boxmark { get; set; }
        public string fineness { get; set; }
        public string bartype { get; set; }
        public decimal InKgs { get; set; }
        public decimal InOz { get; set; }
    }
}
