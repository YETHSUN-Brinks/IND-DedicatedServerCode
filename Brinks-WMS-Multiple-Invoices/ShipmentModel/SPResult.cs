using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class SPResult
    {
        public Dictionary<string, string> OutputParams { get; set; }
        public DataSet Data { get; set; }
        public DataSet SilverGrid { get; set; }
        public DataSet DealOutBars { get; set; }
    }
}
