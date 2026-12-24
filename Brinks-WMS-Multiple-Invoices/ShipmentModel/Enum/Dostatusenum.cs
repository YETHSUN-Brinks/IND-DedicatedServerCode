using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.Enum
{
    public static class Dostatusenum
    {
        public const int SaveASDraft = 19;
        public const int Requested = 20;
        public const int Open = 21;
        public const int Cancel = 22;

        public const int DeliveryOut = 23;
        public const int InTransit = 24;
        public const int Delivered = 25;
        public const int SaveasDraftDeliveryOut = 33;
        public const int ReadyDeliveryOut = 34;
        public const int Brachid = 43;
    }

}