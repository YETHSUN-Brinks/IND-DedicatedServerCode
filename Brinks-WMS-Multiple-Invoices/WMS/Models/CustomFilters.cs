using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace WMS.Models
{
    public class CustomFilters : ActionFilterAttribute, IExceptionFilter
    {
        //public override void OnActionExecuting(ActionExecutingContext filterContext)
        //{
        //    string msg = "\n" + DateTime.Now.ToString() + "--" + filterContext.ActionDescriptor.ControllerDescriptor.ControllerName + "----" + filterContext.ActionDescriptor.ActionName + "--" + "OnActionExecuting";
        //    LogErrors(msg);
        //    //base.OnActionExecuting(filterContext);
        //}
        //public override void OnActionExecuted(ActionExecutedContext filterContext)
        //{
        //    string msg = "\n" + DateTime.Now.ToString() + "--" + filterContext.ActionDescriptor.ControllerDescriptor.ControllerName + "----" + filterContext.ActionDescriptor.ActionName + "--" + "OnActionExecuted";
        //    LogErrors(msg);
        //}

        private void LogErrors(string logData)
        {
            if (!File.Exists(HttpContext.Current.Server.MapPath("~/Log" + DateTime.Now.ToString("ddMMMyyyy") + ".txt")))
            {
                FileStream str = File.Create(HttpContext.Current.Server.MapPath("~/Log" + DateTime.Now.ToString("ddMMMyyyy") + ".txt"));
                str.Close();
            }
            //File.AppendAllText(HttpContext.Current.Server.MapPath("~/Data/Error"+DateTime.Now.ToString("ddMMMyyyy")+".txt"), data);
            File.AppendAllLines(HttpContext.Current.Server.MapPath("~/Log" + DateTime.Now.ToString("ddMMMyyyy") + ".txt"), new[] { logData }, Encoding.UTF8);

            //File.AppendAllText(HttpContext.Current.Server.MapPath("~/Log.txt"), logData);
        }

        public void OnException(ExceptionContext filterContext)
        {
           // SessionProvider sess = new SessionProvider();
            LogErrors("---------------------------------------------------" + Environment.NewLine);
            LogErrors("Controller : " + filterContext.RouteData.Values["controller"].ToString() + Environment.NewLine);
            LogErrors("Action : " + filterContext.RouteData.Values["action"].ToString() + Environment.NewLine);
            LogErrors("Date Time : " + DateTime.Now.ToString() + Environment.NewLine);
            LogErrors("Exception : " + filterContext.Exception.Message + Environment.NewLine);
            LogErrors("Exception Detail: " + Convert.ToString(filterContext.Exception.InnerException) + Environment.NewLine);
            //if (sess != null)
            //{
            //    LogErrors("User : " + Convert.ToString(Convert.ToString(sess.userid) + "    " + sess.username) + Environment.NewLine);
            //}
            LogErrors("---------------------------------------------------" + Environment.NewLine);
            //Maximum request length exceeded."}
            LogErrors(Environment.NewLine);
            LogErrors(Environment.NewLine);
        }

        
    }

}