using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using CDPStopEntry.Models;

namespace CDPStopEntry.Content.Authorization
{
    public class CustomAuthorizationAttribute : AuthorizeAttribute
    {
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            if (string.IsNullOrEmpty(SessionParam.empid))
            {
                filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary(new { Controller = "User", action = "SessionExpire" }));
            }
        }
    }

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class NoDirectAccessAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            //string requiredPermission = filterContext.HttpContext.Request.RequestContext.RouteData.GetRequiredString("action");

            //if (requiredPermission == "TabDeliveryIndex")
            //{
            //    requiredPermission = "DeliveryIndex";
            //}
            //if (requiredPermission == "TabReleaseOrder")
            //{
            //    requiredPermission = "ReleaseOrder";
            //}
            //if (requiredPermission == "TabShipmentCreation")
            //{
            //    requiredPermission = "ShipmentCreation";
            //}

           // string[] splittedPermission = SessionParam.PermitPages.Split(',');

            bool flag = false;
            //foreach (string permission in splittedPermission)
            //{

            //    if (permission.ToUpper() == requiredPermission.ToUpper())
            //    {
            //        flag = true;
            //        break;
            //    }
            //}
            if (!flag)
            {
                //if (filterContext.HttpContext.Request.UrlReferrer == null ||
                //  filterContext.HttpContext.Request.Url.Host != filterContext.HttpContext.Request.UrlReferrer.Host)
                //{
                filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary(new { controller = "user", action = "SessionExpire" }));
                //}
            }
        }
    }
}