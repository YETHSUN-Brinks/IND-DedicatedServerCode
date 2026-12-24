using System;

namespace ShipmentModel
{
    public class StateViewModel
    {
        public Guid Guid { get; set; }
        public string Name { get; set; }
        public string Country { get; set; }
        public Guid Country_Guid { get; set; }
        public Guid State_Guid { get; set; }

        public string StateName { get; set; }
        public string StateCode { get; set; }
        public string CreatedUser { get; set; }
    }
}
