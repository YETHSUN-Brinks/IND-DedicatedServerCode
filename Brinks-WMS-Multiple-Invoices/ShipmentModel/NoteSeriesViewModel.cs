using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class NoteSeriesViewModel
    {
        public Guid Guid { get; set; }

        public string Code { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string SeriesYear { get; set; }

        public string ExpiredDate { get; set; }

        public string Currency { get; set; }      

        public string Denomination { get; set; }

        public Guid Denomination_Guid { get; set; }

        public Guid Currency_Guid { get; set; }

        public DateTime CreatedDate { get; set; }

        public string CreatedUser { get; set; }
    }
}
