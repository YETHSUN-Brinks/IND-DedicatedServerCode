using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.Enum
{
    public static class ParentStatus
    {
        public const int Shipment = 1;
        public const int ReleaseOrder = 12;
        public const int DeliveryOrder = 18;
        public const int VaultTransfer = 35;
        public const int OwnershipChange = 50;
    }
}
