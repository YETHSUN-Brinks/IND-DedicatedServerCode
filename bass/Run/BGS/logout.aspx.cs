using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class management_cit_StopClientCodeMobileOTP_logout : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

            Server.Transfer("~/logout.aspx");
            //}
            //string dailyrunid = Request.QueryString["id"];
            //GetRouteStop(dailyrunid);
        }
    }
}