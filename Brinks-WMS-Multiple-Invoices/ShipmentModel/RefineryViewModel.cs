using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class RefineryViewModel
    {
        public Guid Guid { get; set; }

        public string Description { get; set; }

        public string Code { get; set; }

        public string Name { get; set; }

        public string Country { get; set; }

        public Guid Country_Guid { get; set; }

        public DateTime CreatedDate { get; set; }

        public string CreatedUser { get; set; }
    }
}
