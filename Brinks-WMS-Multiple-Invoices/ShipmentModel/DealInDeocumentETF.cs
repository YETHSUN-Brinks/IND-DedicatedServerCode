using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class DealInDeocumentETF
    {
        public Guid DealInId { get; set; }
        public string DocumentName { get; set; }
        public string Path { get; set; }
        public string FileName { get; set; }
    }
    public class DealInDocUploadModel
    {
        public Guid Deal_Guid { get; set; }
        public long documentid { get; set; }
        public string path { get; set; }
        public string filename { get; set; }
        public int addedby { get; set; }
        public string remarks { get; set; }
    }
}
