using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Configuration;
using System.Text;

public partial class OTP_OTPDetailPopUp : System.Web.UI.Page
{
    CDPService objCDP;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Page.IsPostBack == false)
        {
            string Type = Request.QueryString["Type"].ToString();
            DateTime date1 = DateTime.ParseExact(Request.QueryString["RunDate"].ToString(), "dd/MM/yyyy", null);
            string MobileNo = Request.QueryString["MobileNo"].ToString();
            string StopName = Request.QueryString["StopName"].ToString();
            string dailyrunstopid = Request.QueryString["dailyrunstopid"].ToString();
            objCDP = new CDPService();

            if (Type == "Child")
            {
                
                DataSet dsParent = objCDP.GetOTPViewDetail(dailyrunstopid,date1, MobileNo, StopName);

                if (dsParent.Tables[0].Rows.Count > 0)
                {
                    gvDetail.DataSource = dsParent.Tables[0];
                    gvDetail.DataBind();
                }
                else
                {
                    DataTable dt = new DataTable();
                    dt.Columns.Add("personname");
                    dt.Columns.Add("mobilenumber");
                    dt.Columns.Add("messagetext");
                    dt.Columns.Add("deliveredon");
                    dt.Columns.Add("senton");
                    dt.Columns.Add("carrierstatus");

                    DataRow dr = dt.NewRow();
                    dr["personname"] = string.Empty;
                    dr["mobilenumber"] = string.Empty;
                    dr["messagetext"] = string.Empty;
                    dr["deliveredon"] = string.Empty;
                    dr["senton"] = string.Empty;
                    dr["carrierstatus"] = string.Empty;
                    dt.Rows.Add(dr);

                    gvDetail.DataSource = dt;
                    gvDetail.DataBind();

                    int Col = gvDetail.Rows[0].Cells.Count;
                    gvDetail.Rows[0].Cells.Clear();
                    gvDetail.Rows[0].Cells.Add(new TableCell());
                    gvDetail.Rows[0].Cells[0].ColumnSpan = Col;
                    gvDetail.Rows[0].Cells[0].Text = "No Record Found..";
                }
            }
            else
            {
                DataSet dsParent = objCDP.GetOTPViewDetail_Parent(dailyrunstopid,date1, StopName);

                if (dsParent.Tables[0].Rows.Count > 0)
                {
                    gvDetail.DataSource = dsParent.Tables[0];
                    gvDetail.DataBind();
                }
                else
                {
                    DataTable dt = new DataTable();
                    dt.Columns.Add("personname");
                    dt.Columns.Add("mobilenumber");
                    dt.Columns.Add("messagetext");
                    dt.Columns.Add("deliveredon");
                    dt.Columns.Add("senton");
                    dt.Columns.Add("carrierstatus");

                    DataRow dr = dt.NewRow();
                    dr["personname"] = string.Empty;
                    dr["mobilenumber"] = string.Empty;
                    dr["messagetext"] = string.Empty;
                    dr["deliveredon"] = string.Empty;
                    dr["senton"] = string.Empty;
                    dr["carrierstatus"] = string.Empty;
                    dt.Rows.Add(dr);

                    gvDetail.DataSource = dt;
                    gvDetail.DataBind();

                    int Col = gvDetail.Rows[0].Cells.Count;
                    gvDetail.Rows[0].Cells.Clear();
                    gvDetail.Rows[0].Cells.Add(new TableCell());
                    gvDetail.Rows[0].Cells[0].ColumnSpan = Col;
                    gvDetail.Rows[0].Cells[0].Text = "No Record Found..";
                }
            }
        }
    }
}