using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ShipmentModel;
using ShipmentBAL;
using System.Text;
using log4net;

namespace WMS.Controllers
{
    public class LoginController : Controller
    {
        private static ILog Log = LogManager.GetLogger("WMSMultipleInvoices");
        public DataInfo _dataBal;
        DataInfo _shipmentmodel = new DataInfo();
        CommonBAL _commonbal = new CommonBAL();
        // GET: Login
        public LoginController()
        {
            _shipmentmodel = new DataInfo();
        }

        public ActionResult Index()
        {
            Session.Abandon();
            return View();
        }

        public ActionResult SessionExpire()
        {
            Session.Abandon();
            return View();
        }

        public ActionResult Logout()
        {
            Session.Abandon();
            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult Index(string UserName, string Password, string ddlCountry)
        {
            try
            {
                var Message = "";
            if (ModelState.IsValid)
            {
                if (UserName != "" && Password != "")
                {
                    GADServiceRef.GADLoginServiceClient client = new GADServiceRef.GADLoginServiceClient();
                    var Result = _shipmentmodel.Login(UserName, Password, ddlCountry);
                    if (Result.Count != 0)
                    {
                            string Isauthenticated = client.AuthenticateUser(UserName, Password, 0, 0).ToString();
                           // string Isauthenticated = "1";
                            if (Convert.ToInt32(Isauthenticated) == 1 || Result[0].GADUser == false)
                        {
                            SessionParam.UserID = Result[0].UserID.ToString();
                            SessionParam.User_BranchID = Result[0].BranchID.ToString();
                            SessionParam.User_BranchIDs = Result[0].BranchIDs.ToString();
                            SessionParam.User_GroupID = Result[0].UserGroupID.ToString();
                            SessionParam.User_Country = Result[0].Country.ToString();
                            SessionParam.Employeer_Name = Result[0].EmployeeName.ToString();
                            SessionParam.User_Name = Result[0].UserName.ToString();
                            SessionParam.country_guid = Result[0].country_guid.ToString();
                            var list = _commonbal.GetPagePermissions(SessionParam.User_GroupID);
                            StringBuilder a = new StringBuilder();
                            for (int i = 0; i <= list.Count - 1; i++)
                            {
                                if (i == 0)
                                {
                                    a.Append(list[i].PageName);
                                }
                                else
                                {
                                    a.Append(",");
                                    a.Append(list[i].PageName);
                                }
                            }
                            SessionParam.PermitPages = a.ToString();
                            return RedirectToAction("Index", "Home");
                        }
                        else
                        {
                            switch (Convert.ToInt32(Isauthenticated))
                            {
                                case 2:
                                    ViewBag.Error = "Invalid Password";
                                    break;
                                case 3:
                                    ViewBag.Error = "Contact Admin";
                                    break;
                                case 4:
                                    ViewBag.Error = "Your Account is locked.Please Contact to Administrator to unlock the account";
                                    break;
                                case 5:
                                    ViewBag.Error = "Other Error - Contact Admin";
                                    break;
                                case 6:
                                    ViewBag.Error = "User is not present in GAD";
                                    break;
                                case 7:
                                    ViewBag.Error = "Your password is expired.Please change your windows account password";
                                    break;
                                default:
                                    ViewBag.Error = "Invalid user name or password";
                                    break;
                            }
                            return View();
                        }
                    }
                    else
                    {
                        Message = "Invalid Username & Password";
                    }
                }
                else
                {
                    Message = "Please enter Username & Password";
                }
                ViewBag.Error = Message;
            }
            return View();
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }

        [HttpGet]
        public string SessionExpired()
        {
            if (string.IsNullOrEmpty(SessionParam.UserID))
            {
                return "true";
            }
            else {
                return "false";
            }                
        }
    }
}