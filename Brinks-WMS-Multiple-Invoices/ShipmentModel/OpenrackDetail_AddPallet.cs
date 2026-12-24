using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class OpenrackDetail_AddPallet
    {
        public Guid RackId { get; set; }
        public string RackNo { get; set; }
        public int RackMaxCapacity { get; set; }
        public int BoxCount { get; set; }
        public int ToBeaddedBox { get; set; }

    }
}
