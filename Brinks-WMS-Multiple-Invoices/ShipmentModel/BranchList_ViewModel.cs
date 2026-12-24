using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ShipmentModel
{
    public class BranchList_ViewModel
    {
        public Guid site_Guid { get; set; }
        [Display(Name = "Branch Name")]
        public string BranchName { get; set; }
        [Display(Name = "Branch Id")]
        public int BranchId { get; set; }
    }

    public class BranchListReport
    {
        public string BranchName { get; set; }
        public int BranchId { get; set; }
        //public int HomeBranchId { get; set; }
    }

    public class ColomnListViewModel
    {        
        public int Id { get; set; }
        public string ColomnName { get; set; }
    }
    public class UserViewModel
    {
        public int userid { get; set; }
        public string username { get; set; }
    }
}
