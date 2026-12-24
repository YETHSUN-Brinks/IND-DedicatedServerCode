using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace ShipmentModel
{
    public class ExportDocUpload
    {
        public Guid Document_Guid { get; set; }
        public Guid DeliveryOut_Guid { get; set; }
        public string document_type { get; set; }
        public HttpFileCollectionBase files { get; set; }
        public string path { get; set; }
        public string filename { get; set; }
        public string remarks { get; set; }
        public int CreatedBy { get; set; }
    }
}
