using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace CDPStopEntry.Models
{
    public class SessionParam
    {
        public static string User_GroupID
        {
            get
            {
                object value = HttpContext.Current.Session["User_GroupID"];
                return value == null ? "" : (string)value;
            }
            set
            {
                HttpContext.Current.Session["User_GroupID"] = value;
            }
        }

        public static string UserID
        {
            get
            {
                object value = HttpContext.Current.Session["UserID"];
                return value == null ? "" : (string)value;
            }
            set
            {
                HttpContext.Current.Session["UserID"] = value;
            }
        }

        public static string User_Name
        {
            get
            {
                object value = HttpContext.Current.Session["User_Name"];
                return value == null ? "" : (string)value;
            }
            set
            {
                HttpContext.Current.Session["User_Name"] = value;
            }
        }

        public static string branchname
        {
            get
            {
                object value = HttpContext.Current.Session["branchname"];
                return value == null ? "" : (string)value;
            }
            set
            {
                HttpContext.Current.Session["branchname"] = value;
            }
        }

        public static string empid
        {
            get
            {
                object value = HttpContext.Current.Session["empid"];
                return value == null ? "" : (string)value;
            }
            set
            {
                HttpContext.Current.Session["empid"] = value;
            }
        }

        public static string User_BranchIDs
        {
            get
            {
                object value = HttpContext.Current.Session["User_BranchIDs"];
                return value == null ? "" : (string)value;
            }
            set
            {
                HttpContext.Current.Session["User_BranchIDs"] = value;
            }
        }

        public static string User_BranchID
        {
            get
            {
                object value = HttpContext.Current.Session["User_BranchID"];
                return value == null ? "" : (string)value;
            }
            set
            {
                HttpContext.Current.Session["User_BranchID"] = value;
            }
        }

        public static string Permission
        {
            get
            {
                object value = HttpContext.Current.Session["Permission"];
                return value == null ? "" : (string)value;
            }
            set
            {
                HttpContext.Current.Session["Permission"] = value;
            }
        }

        public static string groupid
        {
            get
            {
                object value = HttpContext.Current.Session["groupid"];
                return value == null ? "" : (string)value;
            }
            set
            {
                HttpContext.Current.Session["groupid"] = value;
            }
        }
    }


    public class UserModel
    {
        [Required(ErrorMessage = "Please Enter a Username")]
        public string loginID { get; set; }

        [Required(ErrorMessage = "Please Enter a Password")]
        [DataType(DataType.Password)]
        [StringLength(150, MinimumLength = 6)]
        [Display(Name = "Password: ")]
        public string Password { get; set; }

        public string userid { get; set; }
        public string agencyid { get; set; }
        public string agencyname { get; set; }
        public string branchid { get; set; }
        public string groupid { get; set; }
        public string usertypeid { get; set; }
        public string username { get; set; }
        public string branchids { get; set; }
        public string branchname { get; set; }
        public string empid { get; set; }
    }
}
