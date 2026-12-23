using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

public partial class UserControls_CancelPickup : System.Web.UI.UserControl
{
    CDPService objCDP;
    public int _Br
    {
        get
        {
            if (ViewState["br"] != null)
            {
                return Convert.ToInt32(ViewState["br"] + "");
            }
            else
            {
                return 0;
            }
        }
        set { ViewState["br"] = value; }
    }

    public string _sealnum
    {
        get
        {
            if (ViewState["sealnum"] != null)
            {
                return (ViewState["sealnum"] + "");
            }
            else
            {
                return "";
            }
        }
        set { ViewState["sealnum"] = value; }
    }
    public string _pickamount
    {
        get
        {
            if (ViewState["pickamount"] != null)
            {
                return (ViewState["pickamount"] + "");
            }
            else
            {
                return "";
            }
        }
        set { ViewState["pickamount"] = value; }
    }

    public string _scrachno
    {
        get
        {
            if (ViewState["scrachno"] != null)
            {
                return (ViewState["scrachno"] + "");
            }
            else
            {
                return "";
            }
        }
        set { ViewState["scrachno"] = value; }
    }
    public string _Depslip
    {
        get
        {
            if (ViewState["Depslip"] != null)
            {
                return (ViewState["Depslip"] + "");
            }
            else
            {
                return "";
            }
        }
        set { ViewState["Depslip"] = value; }
    }

    public string _stopnm
    {
        get
        {
            if (ViewState["stopnm"] != null)
            {
                return (ViewState["stopnm"] + "");
            }
            else
            {
                return "";
            }
        }
        set { ViewState["stopnm"] = value; }
    }
    public string _routeid
    {
        get
        {
            if (ViewState["routeid"] != null)
            {
                return (ViewState["routeid"] + "");
            }
            else
            {
                return "";
            }
        }
        set { ViewState["routeid"] = value; }
    }


    public string _cust
    {
        get
        {
            if (ViewState["cust"] != null)
            {
                return (ViewState["cust"] + "");
            }
            else
            {
                return "";
            }
        }
        set { ViewState["cust"] = value; }
    }
    public string _billtocust
    {
        get
        {
            if (ViewState["billtocust"] != null)
            {
                return (ViewState["billtocust"] + "");
            }
            else
            {
                return "";
            }
        }
        set { ViewState["billtocust"] = value; }
    }
    public string _Dt
    {
        get
        {
            if (ViewState["Dt1"] != null)
            {
                return (ViewState["Dt1"] + "");
            }
            else
            {
                return "";
            }
        }
        set { ViewState["Dt1"] = value; }
    }

    public DataTable _DGStopName
    {
        get
        {
            if (ViewState["DgStopname"].ToString() != "")
            {
                return (DataTable)ViewState["DgStopname"];
            }
            else
            {
                return (new DataTable());
            }
        }

        set { ViewState["DgStopname"] = value; }
    }
    public string _flag
    {
        get
        {
            if (ViewState["flag"].ToString() != "")
            {
                return ViewState["flag"] + "";
            }
            else
            {
                return "";
            }
        }

        set { ViewState["flag"] = value; }
    }
    public string _depquery
    {
        get
        {
            if (ViewState["depquery"].ToString() != "")
            {
                return ViewState["depquery"] + "";
            }
            else
            {
                return "";
            }
        }

        set { ViewState["depquery"] = value; }
    }
    public string _StopsQuery
    {
        get
        {
            if (ViewState["StopsQuery"].ToString() != "")
            {
                return ViewState["StopsQuery"] + "";
            }
            else
            {
                return "";
            }
        }

        set { ViewState["StopsQuery"] = value; }
    }
 
    public DateTime? _RunDate
    {
        get
        {
            if (ViewState["RunDate"] != null)
            {
                return Convert.ToDateTime(ViewState["RunDate"]);
            }
            else
            {
                return null;
            }
        }
        set { ViewState["RunDate"] = value; }
    }
   
    public long _Dailyrunstopid
    {
        get
        {
            if (ViewState["dailyrunstopid"] != null)
            {
                return Int64.Parse(ViewState["dailyrunstopid"] + "");
            }
            else
            {
                return 0;
            }
        }
        set { ViewState["dailyrunstopid"] = value; }
    }
    public int? _StopId
    {
        get
        {
            if (ViewState["Stopid"] != null)
            {
                return Convert.ToInt32(ViewState["Stopid"]);
            }
            else
            {
                return null;
            }
        }
        set { ViewState["Stopid"] = value; }
    }
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void BtnCancelpickup_Click(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(lblBranchCancelPickup.Text) && lblBranchCancelPickup.Text != "--Select--")
        {
            string confirmValue = Request.Form["confirm_value"];
            if (confirmValue == "Yes")
            {


                if (ddlCancelReason.SelectedIndex > 0)
                {


                    GetstopUpdateCancel(Convert.ToInt64(_Dailyrunstopid), Convert.ToInt32(ddlCancelReason.SelectedValue), lblRemarksCancelPickup.Text, Convert.ToInt32(Session["userid"]));

                }
                else
                {

                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Select Reason for cancel');", true);


                }

            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Select Branch');", true);
        }
        
    }
    private void FilllistStopNames(string _StopsQuery, string _depquery, string _flag)
    {
        DataSet dsstopname = objCDP.GetStopsnames(_StopsQuery, _depquery, _flag);
        _DGStopName = dsstopname.Tables[0];
        (Parent.FindControl("GridStopName") as GridView).DataSource = _DGStopName;

        (Parent.FindControl("GridStopName") as GridView).DataBind();
    }
    private void GetstopUpdateCancel(long dailyrunstopid, int reasonid, string remarks, int addedby)
    {
     objCDP = new CDPService();
     var val =  Convert.ToInt32(objCDP.GetstopUpdateCancel(dailyrunstopid, reasonid, remarks, addedby));

            if (val >= 0)
            {
                ScriptManager.RegisterClientScriptBlock((Control)this, GetType(), "alert", "alert('Record Saved Successfully');", true);
             // Page.ClientScript.RegisterStartupScript(GetType(), "alert", "alert('Record modified successfully');", true);
                //16112015
                BtnCancelpickup.Enabled = false;
                FilllistStopNames(_Br, _Dt, _billtocust, _cust, _routeid, _stopnm, _Depslip, _scrachno, _pickamount, _sealnum, _flag);
                //FilllistStopNames(_StopsQuery, _depquery, _flag);
                //if (!string.IsNullOrEmpty(drunstopid))
                //{
                   // FilllistStopNames(drunstopid, depquery, flag);
                //}
                //else
                //{
                    //FilllistStopNames(StopsQuery, depquery, flag);
                //}
                //rdbpickup.IsEnabled = false;
                //rdbnopickup.IsEnabled = false;
                //rdbnillpickup.IsEnabled = false;
            }
            else if (val == -1)
            {
               ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Record Already Exists.');", true);
                
            }
            else if (val == -3)
            {
                 ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Stop cannot be cancelled because Stop status has been changed.');", true);
                
            }
            else
            {
                 ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Contact Adminstrator.');", true);
                

            }
            
        }

    private void FilllistStopNames(int _Br, string _Dt, string _billtocust, string _cust, string _routeid, string _stopnm, string _Depslip, string _scrachno, string _pickamount, string _sealnum, string _flag)
    {
        DataSet dsstopname = objCDP.GetStopsnames_NEW(_Br, _Dt, _billtocust, _cust, _routeid, _stopnm, _Depslip, _scrachno, _pickamount, _sealnum,"", "ADD");
       // DataSet dsstopname = objCDP.GetStopsnames(_StopsQuery, _depquery, _flag);
        _DGStopName = dsstopname.Tables[0];
        (Parent.FindControl("GridStopName") as GridView).DataSource = _DGStopName;

        (Parent.FindControl("GridStopName") as GridView).DataBind();
    }
    
}