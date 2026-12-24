using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
  public   class DeliveryOutSearch
    {
        public string ShipmentID { get; set; }
        [Display(Name = "Customer Name")]
        public string ShipperName { get; set; }
        [Display(Name = "Delivery Party")]
        public string ConsigneeName { get; set; }
      
        public string ScheduleDate { get; set; }
        [Display(Name ="MAWB#")]
        public string MAWB { get; set; }
        public string HAWB { get; set; }
        [Display(Name = "No. of Pices")]
        public string Qty { get; set; }
        public string Weight { get; set; }
        public string Commodity { get; set; }
        public string Status { get; set; }
        public string ExecutionDate { get; set; }
        public string GrossWt { get; set; }
        public string NetWt { get; set; }
        public string DestinationSideCode { get; set; }
        public string OrigineSideCode { get; set; }
        public string ServiceType { get; set; }
        public string DeliveryStatus { get; set; }
        public string DeliveryType { get; set; }
        public string VehicleNo { get; set; }
    }
}
