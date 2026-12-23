using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

public partial class UserControls_NoPickup : System.Web.UI.UserControl
{
    public bool _editasp;
    public string Status;
    string tbstopName;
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
 
    public int _StopClientCodeId
    {
        get
        {
            if (ViewState["StopClientCodeId"] != null)
            {
                return Convert.ToInt32(ViewState["StopClientCodeId"]);
            }
            else
            {
                return 0;
            }
        }
        set { ViewState["StopClientCodeId"] = value; }
    } 
    public int _SubcustcodeId
    {
        get
        {
            if (ViewState["SubcustcodeId"] != null)
            {
                return Convert.ToInt32(ViewState["SubcustcodeId"]);
            }
            else
            {
                return 0;
            }
        }
        set { ViewState["SubcustcodeId"] = value; }
    } 
    public int _PickupType
    {
        get
        {
            if (ViewState["PickupType"] != null)
            {
                return Convert.ToInt32(ViewState["PickupType"]);
            }
            else
            {
                return 0;
            }
        }
        set { ViewState["PickupType"] = value; }
    }
    public string _CdpId
    {
        get
        {
            if (ViewState["cdpid"] != null)
            {
                return ViewState["cdpid"] + "";
            }
            else
            {
                return "";
            }
        }
        set { ViewState["cdpid"] = value; }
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
    public string _AddEdit
    {
        get
        {
            if (ViewState["AddEdit"] != null)
            {
                return ViewState["AddEdit"] + "";
            }
            else
            {
                return "";
            }
        }
        set { ViewState["AddEdit"] = value; }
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
    public int _branchid
    {
        get { return Convert.ToInt32(ViewState["branchid"]); }
        set { ViewState["branchid"] = value; }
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

    }
    protected void btnNO_Pickup_Click(object sender, EventArgs e)
    {

        tbstopName = (Parent.FindControl("lblStopName2") as Label).Text;
        Status = _AddEdit;
        _branchid = Convert.ToInt32((Parent.FindControl("ddlBranch") as DropDownList).SelectedValue);
        if (_branchid == 0)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Select Branch.');", true);
        }
        else
        {
            if (tbstopName.Length > 0)
            {
                if (ddlReasonType.SelectedIndex >= 1)
                {
                    if (ddlServiceType_NoPickup.SelectedIndex >= 1)
                    {
                        NillpickupStopEntry nopickupdata = new NillpickupStopEntry();
                        nopickupparameters(nopickupdata);
                        nopickupdata.reasonid = Convert.ToInt32(ddlReasonType.SelectedValue);
                        nopickupdata.remarks = txtRemarks_NoPickup.Text;
                        nopickupdata.servicetypeid = Convert.ToInt32(ddlServiceType_NoPickup.SelectedValue);
                        if (Status == "Add" || _editasp || _PickupType != 3)
                        {
                            InsertNoPickupDetails(nopickupdata);

                             //FilllistStopNames(StopsQuery, depquery, flag);
                        }

                        if ((Status == "Edit" && _PickupType == 3) || _editasp)
                        {
                            if (_editasp)
                            {
                                //  nopickupdata.cdpid = row.CDPID;
                            }
                            else
                            {
                                nopickupdata.cdpid = _CdpId;
                            }

                            UpdateNoPickupDetails(nopickupdata);

                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Select ServiceType.');", true);
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Select Reason.');", true);
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Select StopName.');", true);
            }
        }
    }

    private void UpdateNoPickupDetails(NillpickupStopEntry nopickupdata)
    {
        objCDP = new CDPService();
        string updateNostatus =  objCDP.UpdateNoPickup(nopickupdata);
         if (updateNostatus == "1")
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('UPDATE SUCCESSFULLY.');", true);
                FilllistStopNames(_Br, _Dt, _billtocust, _cust, _routeid, _stopnm, _Depslip, _scrachno, _pickamount, _sealnum, _flag);
            }
            else if (updateNostatus == "-1")
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('NOT UPDATE.');", true);
            }
         objCDP = null;
    }

    private void InsertNoPickupDetails(NillpickupStopEntry nopickupdata)
    {
        objCDP = new CDPService();
      string result= objCDP.InsertNoPickup(nopickupdata);
        if (result == "1")
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('RECORD SAVE SUCCESSFULLY.');", true);
           
            btnNO_Pickup.Enabled = false;
            FilllistStopNames(_Br, _Dt, _billtocust, _cust, _routeid, _stopnm, _Depslip, _scrachno, _pickamount, _sealnum, _flag );
            //FilllistStopNames(_StopsQuery, _depquery, _flag);
        }
        else if (result == "-1")
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('RECORD NOT SAVED.');", true);
           
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Contact Admin.');", true);
        }
        objCDP = null;
    }

    private void FilllistStopNames(int _Br, string _Dt, string _billtocust, string _cust, string _routeid, string _stopnm, string _Depslip, string _scrachno, string _pickamount, string _sealnum,string _flag)
    {
        DataSet dsstopname = objCDP.GetStopsnames_NEW(_Br, _Dt, _billtocust, _cust, _routeid, _stopnm, _Depslip, _scrachno, _pickamount, _sealnum, "",_flag);
       //DataSet dsstopname = objCDP.GetStopsnames(_StopsQuery, _depquery, _flag);
        _DGStopName = dsstopname.Tables[0];
        (Parent.FindControl("GridStopName") as GridView).DataSource = _DGStopName;

        (Parent.FindControl("GridStopName") as GridView).DataBind(); 
    }
    private void FilllistStopNames(string _StopsQuery, string _depquery, string _flag)
    {
        DataSet dsstopname = objCDP.GetStopsnames(_StopsQuery, _depquery, _flag);
        _DGStopName = dsstopname.Tables[0];
        (Parent.FindControl("GridStopName") as GridView).DataSource = _DGStopName;

        (Parent.FindControl("GridStopName") as GridView).DataBind();
    }
    private void nopickupparameters(NillpickupStopEntry data)
    {
        if (_editasp)
        {
           // data.StopId = row.Stopid;
          //  data.dailyrunstopid = row.Dailyrunstopid;
        }
        else
        {
            data.StopId = _StopId;
            data.dailyrunstopid = _Dailyrunstopid;
        }

        //data.pickupdate = datepick.SelectedDate.Value;
        data.pickupdate = _RunDate;
        data.depslipno = "";// txtdepslipnonill.Text;
        data.scratchcardno = "";// txtscratchnonill.Text;
        data.branchid = _branchid;
        data.sealno = "";//txtsealnonill.Text;
        data.addedby = Convert.ToInt32(Session["userid"]);
        data.remarks = txtRemarks_NoPickup.Text;
        data.challannumber = "";// txtchallannonill.Text;
        data.uniquecode ="";//txtuniqueCodenill.Text;
        data.stopclientcodeid = _StopClientCodeId;
        data.subcustcodeId = _SubcustcodeId;
    }
}