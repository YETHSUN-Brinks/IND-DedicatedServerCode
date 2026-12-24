using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.Enum
{
    public static class VaultTransferStatus
    {
        public const int SaveAsDraft = 36;
        public const int Requested = 37;
        public const int Open = 38;
        public const int Ready = 39;
        public const int VaultOut = 40;
        public const int InTransit = 41;
        public const int ArrivedAtBranch = 42;
        public const int QualityCheck = 43;
        public const int VaultIn = 44;
        public const int Cancel = 45;
        public const int Close = 46;
    }
}
