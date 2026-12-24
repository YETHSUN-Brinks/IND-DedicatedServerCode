using System;

namespace ShipmentModel
{
    public class CustomerGroupModel
    {
        public Guid GUID { get; set; }
        public string Customer_Group_Code { get; set; } = string.Empty;
        public string Customer_Group_Name { get; set; } = string.Empty;
        public int Added_By { get; set; }
    }
}
