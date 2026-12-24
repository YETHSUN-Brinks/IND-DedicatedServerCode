using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class AddRackGridDetails
    {
        public List<AddRackDetailToGrid> ListOpenrackETFDetail { get; set; }
        public string NewBoxNumber { get; set; }
        public string RetStatus { get; set; }
        public string RetMessage { get; set; }
    }
}
