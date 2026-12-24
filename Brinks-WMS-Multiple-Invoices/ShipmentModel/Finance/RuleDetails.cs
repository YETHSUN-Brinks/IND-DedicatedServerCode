using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.Finance
{
    public class RuleDetails
    {
        public Guid RULE_ID { get; set; } // Guid RULE_ID { get; set; }
        public string RULE_NO { get; set; }
        public string RULE_NAME { get; set; }
        public string LEVEL { get; set; } //    Guid LEVEL { get; set; }
        public string TYPE { get; set; }  // Guid TYPE { get; set; }
        public string CLASS_CODE { get; set; }  //  Guid CLASS_CODE { get; set; }
        public string mawbno { get; set; }

        public int No { get; set; }
        public string VARIABLE1 { get; set; }   // Guid VARIABLE1 { get; set; }
        public string CONDITION { get; set; }  //  Guid CONDITION { get; set; }
        public string VARIABLE2 { get; set; }

        public string DESCRIPTION { get; set; }
        public string BASIS { get; set; }
        public decimal RATE { get; set; }
        public decimal INCLUDED_AMOUNT { get; set; }
        public decimal BASE_AMOUINT { get; set; }
    }
}
