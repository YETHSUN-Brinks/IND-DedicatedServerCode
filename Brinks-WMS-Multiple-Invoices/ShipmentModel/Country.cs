using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
   public class Country
    {

       public string Abbreviation { get; set; }
       public string Name { get; set; }
       public string ISOCode { get; set; }
       public string WeightUnit { get; set; }
       public string Language { get; set; }
       public string Currency { get; set; }
       public bool Active { get; set; }
    }
}
