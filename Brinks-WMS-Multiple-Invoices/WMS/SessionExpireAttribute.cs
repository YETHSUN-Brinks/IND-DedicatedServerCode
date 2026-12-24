using System;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

public class SessionExpireAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext filterContext)
    {
        var controller = filterContext.ActionDescriptor.ControllerDescriptor.ControllerName;

        if (controller.Equals("Login", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var session = filterContext.HttpContext.Session;

        if (session == null || string.IsNullOrEmpty(session["UserID"] as string))
        {
            var request = filterContext.HttpContext.Request;

            if (request.IsAjaxRequest())
            {
                filterContext.Result = new HttpStatusCodeResult(401);
            }
            else
            {
                filterContext.Result = new RedirectToRouteResult(
                    new RouteValueDictionary
                    {
                        { "controller", "Login" },
                        { "action", "Index" }
                    });
            }
        }

        base.OnActionExecuting(filterContext);
    }
}