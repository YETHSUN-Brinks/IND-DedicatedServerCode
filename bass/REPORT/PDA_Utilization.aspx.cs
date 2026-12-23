using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BASS;
using System.Data;


public partial class REPORT_PDA_Utilization : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            txtDate.Text = (DateTime.Now.AddDays(-1).ToString("dd/MM/yyyy"));
            txtDate.Enabled = false;

            string branchid = Session["branchid"].ToString();
            string branchids = Session["branchids"].ToString();
            if (branchid == "1" || branchid == "0")
            {
                RdnAllIndia.Visible = true;
                RdnBranchwise.Visible = false;
                RdnRegionWise.Visible = false;
                RdnLOBWise.Visible = false;
            }
            else
            {
                RdnAllIndia.Visible = false;
                RdnBranchwise.Visible = true;
                RdnRegionWise.Visible = true;
                RdnLOBWise.Visible = true;
            }
        }
    }


    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (RdnAllIndia.Checked==true)
        {
            Response.Redirect("IndentRPT.aspx?type=PDA&report=ALL"); 
        }
        else if (RdnBranchwise.Checked == true || RdnRegionWise.Checked == true || RdnLOBWise.Checked == true)
        {
            if (RdnBranchwise.Checked == true )
	        {
               Response.Redirect("IndentRPT.aspx?type=PDA&report=Branch"); 
            }
            else if (RdnRegionWise.Checked == true)
	        {
                Response.Redirect("IndentRPT.aspx?type=PDA&report=Region"); 
           	}
            else if (RdnLOBWise.Checked == true)
            {
                Response.Redirect("IndentRPT.aspx?type=PDA&report=LOB");
            }
        }
        else
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select Report Type')", true);
        }
    }
}