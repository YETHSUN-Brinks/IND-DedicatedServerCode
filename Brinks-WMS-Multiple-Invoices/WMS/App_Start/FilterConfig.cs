using System.Web;
using System.Web.Mvc;
using WMS.CustomAuthentication;

namespace WMS
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
           //filters.Add(new CustomAuthorizationAttribute());
            filters.Add(new HandleErrorAttribute());
        }
    }
}
