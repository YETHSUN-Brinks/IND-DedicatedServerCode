using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Data;
using System.Web.UI.WebControls;

public partial class UserControls_HeaderDetails : System.Web.UI.UserControl
{
    private string  AT;// = DateTime.Now;
    CDPService objCDP;
        public string _ArrivalTime
        {
            get {return AT ;}
            set { AT = value;}
        }
        public string _Dailyrunid
        {
            get
            {
                if (ViewState["dailyrunid"] != null)
                {
                    return ViewState["dailyrunid"] + "";
                }
                else
                {
                    return "";
                }
            }
            set { ViewState["dailyrunid"] = value; }
        }
    protected void Page_Load(object sender, EventArgs e)
    {
      //  txtArrivalTime.Text = _ArrivalTime;
        
    }
    protected void BtnViewHeaderDetails_Click(object sender, EventArgs e)
    {
        objCDP = new CDPService();
        DataSet dsHeader = objCDP.GetHeaderDailyRun(_Dailyrunid);
        if (dsHeader.Tables[0].Rows.Count > 0)
        {
            txtRouteNo.Text = dsHeader.Tables[0].Rows[0]["runno"].ToString() + " " + "-" + " " + dsHeader.Tables[0].Rows[0]["runtype"].ToString();
             txtCrew1.Text = dsHeader.Tables[0].Rows[0]["fname"] + " " + dsHeader.Tables[0].Rows[0]["lname"];
              txtCrew2.Text =dsHeader.Tables[0].Rows[0]["atmoff2fname"] + " " + dsHeader.Tables[0].Rows[0]["atmoff2lname"];
            txtGunman1.Text = dsHeader.Tables[0].Rows[0]["g1fname"] + " " + dsHeader.Tables[0].Rows[0]["g1lname"];
             txtgunman2.Text = dsHeader.Tables[0].Rows[0]["g2fname"] + " " + dsHeader.Tables[0].Rows[0]["g2lname"];
             txtRunDate.Text = Convert.ToDateTime(dsHeader.Tables[0].Rows[0]["rundate"]).ToShortDateString();
             txtCellno .Text = dsHeader.Tables[0].Rows[0]["cellnumber1"].ToString();
            txtCellNo2.Text = dsHeader.Tables[0].Rows[0]["cellnumber2"].ToString();
             txtldr1 .Text = dsHeader.Tables[0].Rows[0]["loader1name"].ToString();
             txtldr2.Text = dsHeader.Tables[0].Rows[0]["loader2name"].ToString();

             txtVehicleNo.Text = dsHeader.Tables[0].Rows[0]["vehicleno"].ToString();
             txtDriver.Text = dsHeader.Tables[0].Rows[0]["dfname"].ToString() + " " + dsHeader.Tables[0].Rows[0]["dlname"];
             txtKmout.Text = Convert.ToString(dsHeader.Tables[0].Rows[0]["kmout"]);
             txtStrtdatetime.Text = Convert.ToString(dsHeader.Tables[0].Rows[0]["starttime"]);
           // dialog.Attributes.CssStyle.Add(HtmlTextWriterStyle.Display, "Block"); // Working
           // dialog.Visible = true;  //  working When USer Click On GridStopName then visible get false ,that is why i use it
             Headermessgebox.Show();
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('No Record Found.');", true);
        }
     
    }
    protected void ImgCancelBtn_Click(object sender, EventArgs e)
    {

        txtRouteNo.Text = "";
        txtCrew1.Text = "";
        txtCrew2.Text = "";
        txtGunman1.Text = "";
        txtgunman2.Text = "";
        txtRunDate.Text = "";
        txtCellno.Text = "";
        txtCellNo2.Text = "";
        txtldr1.Text = "";
        txtldr2.Text = "";

        txtVehicleNo.Text = "";
        txtDriver.Text = "";
        txtKmout.Text = "";
        txtStrtdatetime.Text = "";
        //dialog.Attributes.CssStyle.Add(HtmlTextWriterStyle.Display, "none");
        Headermessgebox.Hide();
    }
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        txtRouteNo.Text = "";
        txtCrew1.Text = "";
        txtCrew2.Text = "";
        txtGunman1.Text = "";
        txtgunman2.Text = "";
        txtRunDate.Text = "";
        txtCellno.Text = "";
        txtCellNo2.Text = "";
        txtldr1.Text = "";
        txtldr2.Text = "";

        txtVehicleNo.Text = "";
        txtDriver.Text = "";
        txtKmout.Text = "";
        txtStrtdatetime.Text = "";
       // dialog.Attributes.CssStyle.Add(HtmlTextWriterStyle.Display, "none");
        Headermessgebox.Hide();
    }
}