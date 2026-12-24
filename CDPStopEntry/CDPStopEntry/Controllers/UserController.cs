using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Text;
using CDPStopEntry.Models;
using CDPStopEntry.CDP_BAL;
using System.Web.Security;

namespace CDPStopEntry.Controllers
{
    public class UserController : Controller
    {
        // GET: User
        public ActionResult Index()
        {
            Session.Abandon();
            FormsAuthentication.SignOut();
            return RedirectToAction("Login");
        }


        public ActionResult SessionExpire()
        {
            Session.Abandon();
            FormsAuthentication.SignOut();
            return RedirectToAction("Login");
        }
        
        public ActionResult Logout()
        {
            Session.Abandon();
            FormsAuthentication.SignOut();
            return RedirectToAction("Login");
        }
        //public ActionResult checkSession()
        //{ }
        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string loginID, string Password)
        {
            try
            {
                var Message = "";
                if (ModelState.IsValid)
                {
                    if (loginID != "" && Password != "")
                    {
                        loginBAL bal = new loginBAL();
                        //GADServiceRef.GADLoginServiceClient client = new GADServiceRef.GADLoginServiceClient();
                        //GADLogin.GADLoginServiceClient client = new GADLogin.GADLoginServiceClient();
                        var Result = bal.Login(loginID);
                        if (Result.Count != 0)
                        {
                            //string Isauthenticated = client.AuthenticateUser(loginID, Password, 0, 0).ToString();
                            string Isauthenticated = "1";
                            if (Convert.ToInt32(Isauthenticated) == 1)
                            {
                                SessionParam.UserID = Result[0].userid.ToString();
                                SessionParam.User_BranchID = Result[0].branchid.ToString();
                                SessionParam.User_BranchIDs = Result[0].branchids.ToString();
                                SessionParam.User_Name = Result[0].username.ToString();
                                SessionParam.empid = Result[0].empid.ToString();
                                SessionParam.groupid = Result[0].groupid.ToString();
                                //SessionParam.branchname = Result[0].branchname.ToString();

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
                errorLogging.logError("Login Error : " + ex.Message);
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
            else
            {
                return "false";
            }
        }
    }
}