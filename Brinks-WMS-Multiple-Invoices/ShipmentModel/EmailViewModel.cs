using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
   public class EmailViewModel
    {
        public string ToEmail { get; set; }
        public string CCEmail { get; set; }
        public string BCCEmail { get; set; }
        public string Password { get; set; }
        public string UserName { get; set; }
        public string MAWBNO { get; set; }
        public string InvoiceNo { get; set; }
        public string RORefNo { get; set; }
        public string DORefNo { get; set; }
        public decimal NetWeightKG { get; set; }
        public decimal PListNetWeightKG { get; set; }
        public decimal WeightDifference { get; set; }
        public int BranchId { get; set; }
        public int AutoMailerTypeId { get; set; }
    }
}
