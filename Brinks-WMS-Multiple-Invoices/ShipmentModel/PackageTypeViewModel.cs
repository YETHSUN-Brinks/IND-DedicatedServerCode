using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class PackageTypeViewModel
    {
        public Guid Guid { get; set; }

        public string Code { get; set; }

        public string Name { get; set; }

        public string Unitvalue { get; set; }

        public string Description { get; set; }

        public DateTime CreatedDate { get; set; }

        public string CreatedUser { get; set; }
    }
}
