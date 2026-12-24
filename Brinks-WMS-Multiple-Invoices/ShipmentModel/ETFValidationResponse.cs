using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class ETFValidationResponse
    {
        public List<ETFBarDealInValidationResult> Results { get; set; }
        public string ReturnStatus { get; set; }
        public string ReturnMessage { get; set; }
        public string IsProlematic { get; set; }
        public string ProblematicDispMessage { get; set; }
    }

    public class ETFValidationResponseSilver
    {
        public List<PalletValidationResult> Results { get; set; }
        public string ReturnStatus { get; set; }
        public string ReturnMessage { get; set; }
        public DataTable DataTable { get; set; }
    }
}
