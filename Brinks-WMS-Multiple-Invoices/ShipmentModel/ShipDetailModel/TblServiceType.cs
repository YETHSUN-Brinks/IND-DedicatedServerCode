using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.ShipDetailModel
{
   public  class TblServiceType
    {
      public Guid guid { get; set; }
        [Display(Name = "Service Type")]
        public string  description { get; set; }
}
}
