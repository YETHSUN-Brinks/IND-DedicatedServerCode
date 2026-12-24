using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.ShipDetailModel
{
    public class FinnessViewModel
    {

        public Guid finnessid { get; set; }
        public string Finness { get; set; }
    }

    public class BranchViewModel
    {
        public Guid site_Guid { get; set; }
        public int branchid { get; set; }
        public string branchname { get; set; }
    }
}
