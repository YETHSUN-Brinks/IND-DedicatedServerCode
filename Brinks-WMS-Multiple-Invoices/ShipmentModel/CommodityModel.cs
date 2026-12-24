using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class CommodityModel
    {
        public int CommodityID { get; set; }
        public Guid  guid { get; set; }

        public string Name { get; set; }
        public string Code { get; set; }
        public string CommoCode { get; set; }
        public string description { get; set; }

        public string CommodityGroup { get; set; }
        public string CommodityType { get; set; }

        public Guid CommodityGroup_Guid { get; set; }
        public Guid CommodityType_Guid { get; set; }

        public string GlobalCode { get; set; }
        public Guid? GlobalCommodity_Guid { get; set; }

        public string UOM { get; set; }
        public Guid? UOM_Guid { get; set; }


        public string Currency { get; set; }
        public Guid Currency_Guid { get; set; }

        public string Denomination { get; set; }
        public Guid? Denomination_Guid { get; set; }

        public string Refiner { get; set; }
        public Guid? Refiner_guid { get; set; }
        

        public decimal FaceValue { get; set; }
        public decimal EstimatedValue { get; set; }
        public decimal Assay { get; set; }
        public decimal Weight { get; set; }
        public decimal Height { get; set; }
        public decimal Length { get; set; }
        public decimal Width { get; set; }

        public string CreatedUser { get; set; }



    }
}
