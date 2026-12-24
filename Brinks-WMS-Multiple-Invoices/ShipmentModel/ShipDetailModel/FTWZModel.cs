using System;

namespace ShipmentModel.ShipDetailModel
{
    public class FTWZModel
    {
        public Guid guid { get; set; }
        public string name { get; set; }
    }

    public class ShipmentListForOutbound
    {
        public Guid Shipper_Guid { get; set; }
        public string Shipper_Name { get; set; }
    }
}
