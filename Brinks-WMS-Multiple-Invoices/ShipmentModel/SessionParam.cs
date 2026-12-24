using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace ShipmentModel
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

        public static string Employeer_Name
        {
            get
            {
                object value = HttpContext.Current.Session["Employeer_Name"];
                return value == null ? "" : (string)value;
            }
            set
            {
                HttpContext.Current.Session["Employeer_Name"] = value;
            }
        }

        public static string User_Country
        {
            get
            {
                object value = HttpContext.Current.Session["User_Country"];
                return value == null ? "" : (string)value;
            }
            set
            {
                HttpContext.Current.Session["User_Country"] = value;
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

        public static string PermitPages
        {
            get
            {
                object value = HttpContext.Current.Session["PermitPages"];
                return value == null ? "" : (string)value;
            }
            set
            {
                HttpContext.Current.Session["PermitPages"] = value;
            }
        }
        public static string country_guid
        {
            get
            {
                object value = HttpContext.Current.Session["country_guid"];
                return value == null ? "" : (string)value;
            }
            set
            {
                HttpContext.Current.Session["country_guid"] = value;
            }
        }
    }
}
