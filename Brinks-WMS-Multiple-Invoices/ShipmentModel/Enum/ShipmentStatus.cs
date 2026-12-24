using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.Enum
{
    public static class ShipmentStatus
    {
        public const int SaveAsDraft = 2;
        public const int Requested = 3;
        public const int Open = 4;
        public const int Ready = 5;
        public const int ArrivedAtAirport = 6;
        public const int CustomCleared = 7;
        public const int InTransit =8;
        public const int VaultIn = 9;
        public const int Cancel = 10;
        public const int Close = 11;
    }
}
