using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web.UI.HtmlControls;
using AjaxControlToolkit;
using BASS.BrinksArya.BusinessLogicLayer;
using System.Collections;
using System.Threading;
public partial class STOPS_CDP_StopEntry_New : System.Web.UI.Page
{
    Common objCommon = new Common();
    public string branchids, sesbrinchid, billcustomerid, custid, routeid, branchid, dailyrunstopid, _stopclientcodeid, _subcustcodeid;
    public delegate void DelegateGridPickupDetails(object sender, EventArgs e);
    public STOPS_CDP_StopEntry_New()
    {

    }


    private void PickUpDetailsCDP(int dailyrunstopid, int stopclientcodeid, int subcustcodeid)
    {
        _ListingScreen = "LS";
        objCDP = new CDPService();
        DataSet ss = objCDP.GetPickupDetails(Convert.ToInt32(dailyrunstopid), Convert.ToInt32(stopclientcodeid), Convert.ToInt32(subcustcodeid));
        if (ss.Tables[0].Rows.Count > 0)
        {
            divDepoSLip.Visible = true;
            DivRouteSheetInfo.Visible = true;
            GridPickupDetails.DataSource = ss;
            GridPickupDetails.DataBind(); 
        }
        GridStopName_SelectedIndexChanged(null, null);
        
    }

    private void GetStopCancelReason()
    {
        objCDP = new CDPService();
        DataSet CancelreasonDs = objCDP.GetStopCancelReason();
        if (CancelreasonDs.Tables[0].Rows.Count > 0)
        {
            (UserCancelPickup.FindControl("ddlCancelReason") as DropDownList).DataTextField = "rejectedreason";
            (UserCancelPickup.FindControl("ddlCancelReason") as DropDownList).DataValueField = "rejectedreasonid";
            (UserCancelPickup.FindControl("ddlCancelReason") as DropDownList).DataSource = CancelreasonDs;
            (UserCancelPickup.FindControl("ddlCancelReason") as DropDownList).DataBind();
            (UserCancelPickup.FindControl("ddlCancelReason") as DropDownList).Items.Insert(0, new ListItem("--Select--", "0"));
        }
    }

    private void NillGetRejectedReason()
    {
        objCDP = new CDPService();
        SqlDataReader RejectedDR = objCDP.GetRejectedReason_Nill();
        if (RejectedDR.HasRows)
        {
            DataTable NopickupDataTable = new DataTable();
            NopickupDataTable.Load(RejectedDR);

            DataTable NillPickupDataTable = NopickupDataTable;
            (UserNillPickup.FindControl("ddl_Reason_NillPickup") as DropDownList).DataTextField = "rejectedreason";
            (UserNillPickup.FindControl("ddl_Reason_NillPickup") as DropDownList).DataValueField = "rejectedreasonid";
            (UserNillPickup.FindControl("ddl_Reason_NillPickup") as DropDownList).DataSource = NillPickupDataTable;
            (UserNillPickup.FindControl("ddl_Reason_NillPickup") as DropDownList).DataBind();
            (UserNillPickup.FindControl("ddl_Reason_NillPickup") as DropDownList).Items.Insert(0, new ListItem("--Select--", "0"));
            RejectedDR.Close();
        }
    }
    public delegate void delegate_rdbPickupType(object sender, EventArgs e);
    public StringBuilder stopsSearch, searchDep, dailyrunstopidquery;
    public string StopsQuery, depquery, drunstopid;
    public int kmpermin;
    public string flag, update;

    public string ByDenoAmt;
    CDPService objCDP;
# region properties
    public int _Mindepsliplength
    {
        get
        {
            if (ViewState["mindepsliplength"] != null)
            {
                return Convert.ToInt32(ViewState["mindepsliplength"] + "");
            }
            else
            {
                return 0;
            }
        }
        set { ViewState["mindepsliplength"] = value; }
    }
    public int StopTypeID
    {
        get
        {
            if (ViewState["stoptypeid"] != null)
            {
                return Convert.ToInt32(ViewState["stoptypeid"] + "");
            }
            else
            {
                return 0;
            }
        }
        set { ViewState["stoptypeid"] = value; }
    }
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

    public string  _sealnum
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
      public string  _pickamount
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

       public string  _scrachno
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
      public string  _Depslip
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
    
    public string  _stopnm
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
    public string  _routeid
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


     public string  _cust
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
    public string  _billtocust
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
     public string  _Dt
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

     public string  _StopClientCode_ID
    {
        get
        {
            if (ViewState["SCCID"] != null)
            {
                return (ViewState["SCCID"] + "");
            }
            else
            {
                return "0";
            }
        }
        set { ViewState["SCCID"] = value; }
    }
    public string  _SubCustCode_ID
    {
        get
        {
            if (ViewState["SubCCID"] != null)
            {
                return (ViewState["SubCCID"] + "");
            }
            else
            {
                return "0";
            }
        }
        set { ViewState["SubCCID"] = value; }
    }

       public string _Sub_Cust_Code
    {
        get
        {
            if (ViewState["subCC"] != null)
            {
                return ViewState["subCC"] + "";
            }
            else
            {
                return "";
            }
        }
        set { ViewState["subCC"] = value; }
    }

    public string _ClientCode
    {
        get
        {
            if (ViewState["CC"] != null)
            {
                return ViewState["CC"] + "";
            }
            else
            {
                return "";
            }
        }
        set { ViewState["CC"] = value; }
    }

    public string _ListingScreen
    {
        get
        {
            if (ViewState["LS"] != null)
            {
                return ViewState["LS"] + "";
            }
            else
            {
                return "";
            }
        }
        set { ViewState["LS"] = value; }
    }

    public string _pickupType
    {
        get
        {
            if (ViewState["pickupType"] != null)
            {
                return ViewState["pickupType"] + "";
            }
            else
            {
                return "";
            }
        }
        set { ViewState["pickupType"] = value; }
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
# endregion 
    protected void Page_Load(object sender, EventArgs e)
    {
       

        
        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "CheckGridBurial();CheckGridSelected();CheckGridBurialSelected();pageLoad();headerPageLoad();", true);
        
        string branchids;
        // UserUPICKUPNB.Attributes.Add("display", "none");
        if (!IsPostBack)
        {
            (UserUPICKUPNB.FindControl("txtDepSlipNo_PickupNB") as TextBox).Attributes.Add("Class", "AllowNumber");
            (UserUPICKUPNB.FindControl("txtDepSlipNo_PickupNB") as TextBox).MaxLength = 12;

            (UserHeaderdetails.FindControl("BtnViewHeaderDetails") as Button).Visible = false;
            ViewState["SortOn"] = "Desc";
            ViewState["SortBy"] = "stopname";
            Getkmconfig(37);
            if (string.IsNullOrEmpty(Session["branchids"] + ""))
            {
                Session["branchids"] = "1,41,3,66,7,8,9,4,5,10,11,77,9,11,15,45,56,76,23";
                branchids = Session["branchids"] + "";
            }
            else
            {
                branchids = Session["branchids"] + "";
            }
            //Session["branchids"] = "1,41,3,66,7,8,9,4,5,10,11,77,9,11,15,45,56,76,23";
            //branchids = Session["branchids"] + "";
            FillBranch(branchids);
            FillDdlBillCustomer();
            SetRadioButton();
            // GetRejectedReason();
            txtDtPickup.Text = DateTime.Now.ToString("dd/MM/yyyy");
            GridPickUpDetailsCDP_Blank();
          
            GetRouteSheetAllInfo("");

            if (!string.IsNullOrEmpty(Request.QueryString["branchid"]) && !string.IsNullOrEmpty(Request.QueryString["biltocustomerid"]))
            {
                branchid = Request.QueryString["branchid"];
                DateTime dt2;
                NillGetRejectedReason();
                if (!string.IsNullOrEmpty(Request.QueryString["pickupdate"]))
                {
                    string dt1 = Request.QueryString["pickupdate"];
                    
                    if (DateTime.TryParseExact(dt1, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out dt2))
                    {
                        txtDtPickup.Text = dt2.ToString("dd/MM/yyyy");
                    }


                }
                sesbrinchid = branchid;
                if (sesbrinchid != "")
                {
                    ddlBranch.SelectedValue = sesbrinchid;
                    ddlBranch_SelectedIndexChanged(null, null);
                    txtDtPickup_TextChanged(null, null);
                   // FillDdlBillCustomer();
                }
               
                
                if (!string.IsNullOrEmpty(Request.QueryString["customerid"]))
                {
                    custid = Convert.ToString(Request.QueryString["customerid"]);
                }
                if (!string.IsNullOrEmpty(Request.QueryString["routeid"]))
                {
                    routeid = Convert.ToString(Request.QueryString["routeid"]);
                    ddlRouteNo.SelectedValue = routeid;
                }
                if (!string.IsNullOrEmpty(Request.QueryString["dailyrunstopid"]))
                {
                    dailyrunstopid = Convert.ToString(Request.QueryString["dailyrunstopid"]);
                }
                if (!string.IsNullOrEmpty(Request.QueryString["stopclientcodeid"]))
                {
                    _stopclientcodeid = Convert.ToString(Request.QueryString["stopclientcodeid"]);
                }
                if (!string.IsNullOrEmpty(Request.QueryString["subcustcodeid"]))
                {
                    _subcustcodeid = Convert.ToString(Request.QueryString["subcustcodeid"]);
                }
                else
                {
                    _subcustcodeid = "0";
                }
                GetStopCancelReason();
                if (!string.IsNullOrEmpty(Request.QueryString["biltocustomerid"]))
                {
                    billcustomerid = Convert.ToString(Request.QueryString["biltocustomerid"]);
                    _flag = "ADD";
                    dailyrunstopidquery = new StringBuilder();
                    dailyrunstopidquery.Append("and");
                    dailyrunstopidquery.Append(" T_DailyRunStop.dailyrunstopid= " + dailyrunstopid + " and ");
                    var searchQuery = dailyrunstopidquery.ToString();
                    var splitIndex = searchQuery.ToString().LastIndexOf(" and ");
                    drunstopid = searchQuery.ToString().Substring(0, splitIndex);
                    _depquery = "";
                    objCDP = new CDPService();
                    _Br = Convert.ToInt32(branchid);
                    DateTime dt;
                    if (txtDtPickup.Text != null && DateTime.TryParseExact(txtDtPickup.Text, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out dt))
                    {

                        string date = Convert.ToString(dt);
                        _Dt = Convert.ToDateTime(date).ToString("MM/dd/yyyy ").ToString();

                        //stopsSearch.Append(" T_DailyRun.rundate='" + dd + "' and ");
                    }
                    else
                    {
                        _Dt = "";
                    }
                    _billtocust = billcustomerid;
                    _cust = custid + "";
                    _routeid = routeid + "";
                    _stopnm = "";
                    _Depslip = "";
                    _scrachno = "";
                    _pickamount = "";
                    _sealnum = "";
                    
                    DataSet dsstopname = objCDP.GetStopsnames_NEW(_Br, _Dt, _billtocust, _cust, _routeid, _stopnm, _Depslip, _scrachno, _pickamount, _sealnum, dailyrunstopid, _flag);
                    //DataSet dsstopname = objCDP.GetStopsnames(drunstopid, _depquery, _flag);
                     _DGStopName = dsstopname.Tables[0];
                    GridStopName.DataSource =  _DGStopName;
                    GridStopName.DataBind();
                    //FilllistStopNames(drunstopid, depquery, _flag);
                    FillDdlBranchCustomerName(Convert.ToInt32(sesbrinchid), Convert.ToInt32(billcustomerid));
                    PickUpDetailsCDP(Convert.ToInt32(dailyrunstopid), Convert.ToInt32(_stopclientcodeid), Convert.ToInt32(_subcustcodeid));
                    UserUPICKUPNB._Selectionchanged = true;
                    // _editasp = true;

                    (UserUPICKUPNB.FindControl("ddlCurrency") as DropDownList).SelectedIndex = 1;

                    DataTable checkDeplength = objCDP.GetDepSlipConfiguration(Convert.ToInt32(_billtocust), "",_cust);
                    if (checkDeplength.Rows.Count > 0)
                    {
                        //ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "CheckAlphaNumeric();", true);
                        if (Convert.ToBoolean(checkDeplength.Rows[0]["isalphanumeric"]) == true)
                        {
                            (UserUPICKUPNB.FindControl("txtDepSlipNo_PickupNB") as TextBox).Attributes.Add("Class", "IsAlphaNumeric");
                            (UserUPICKUPNB.FindControl("txtDepSlipNo_PickupNB") as TextBox).MaxLength = Convert.ToInt32(checkDeplength.Rows[0]["depsliplength"].ToString());
                            (UserNillPickup.FindControl("txtDepSipNo_NillPickup") as TextBox).Attributes.Add("Class", "IsAlphaNumeric");
                            (UserNillPickup.FindControl("txtDepSipNo_NillPickup") as TextBox).MaxLength = Convert.ToInt32(checkDeplength.Rows[0]["depsliplength"].ToString());
                 
                        }
                        else
                        {
                            (UserUPICKUPNB.FindControl("txtDepSlipNo_PickupNB") as TextBox).Attributes.Add("Class", "AllowNumber CheckAlpha");
                            (UserUPICKUPNB.FindControl("txtDepSlipNo_PickupNB") as TextBox).MaxLength = Convert.ToInt32(checkDeplength.Rows[0]["depsliplength"].ToString());
                            (UserNillPickup.FindControl("txtDepSipNo_NillPickup") as TextBox).Attributes.Add("Class", "AllowNumber CheckAlpha");
                            (UserNillPickup.FindControl("txtDepSipNo_NillPickup") as TextBox).MaxLength = Convert.ToInt32(checkDeplength.Rows[0]["depsliplength"].ToString());
                 
                        }

                    }
                    else
                    {
                        //ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "CheckAlphaNumeric();", true);
                        //(UserUPICKUPNB.FindControl("txtDepSlipNo_PickupNB") as TextBox).Attributes.Add("Class", "IsAlphaNumeric");
                        (UserUPICKUPNB.FindControl("txtDepSlipNo_PickupNB") as TextBox).Attributes.Add("Class", "AllowNumber CheckAlpha");
                        (UserUPICKUPNB.FindControl("txtDepSlipNo_PickupNB") as TextBox).MaxLength = 12;
                        (UserNillPickup.FindControl("txtDepSipNo_NillPickup") as TextBox).Attributes.Add("Class", "AllowNumber CheckAlpha");
                        (UserNillPickup.FindControl("txtDepSipNo_NillPickup") as TextBox).MaxLength = 12;
                 
                    }
                }

            }
            
        }
      
    }
    private void GridRouteSheetInfoAll_Blank()
    {


        DataTable dTable = new DataTable();

        dTable.Columns.Add("atmnumber");
        dTable.Columns.Add("arrivaltime");
        dTable.Columns.Add("departuretime");
        dTable.Columns.Add("km");
        dTable.Rows.Add(dTable.NewRow());
        GridRouteSheetInfoAll.DataSource = dTable;
        GridRouteSheetInfoAll.DataBind();
        int columncount = GridRouteSheetInfoAll.Rows[0].Cells.Count;
        GridRouteSheetInfoAll.Rows[0].Cells.Clear();
        GridRouteSheetInfoAll.Rows[0].Cells.Add(new TableCell());
        GridRouteSheetInfoAll.Rows[0].Cells[0].ColumnSpan = columncount;
        GridRouteSheetInfoAll.Rows[0].Cells[0].Text = "No Records Found";
    }
    private void GridPickUpDetailsCDP_Blank()
    {
        DataTable dTable = new DataTable();

        dTable.Columns.Add("depslipno");
        dTable.Columns.Add("scratchcardno");
        dTable.Columns.Add("cdpsealid");
        dTable.Columns.Add("sealno");
        dTable.Columns.Add("DetailPickupAmount");
        dTable.Rows.Add(dTable.NewRow());
        divDepoSLip.Visible = true;
        GridPickupDetails.DataSource = dTable;
        GridPickupDetails.DataBind();

        int columncount = GridPickupDetails.Rows[0].Cells.Count;
        GridPickupDetails.Rows[0].Cells.Clear();
        GridPickupDetails.Rows[0].Cells.Add(new TableCell());
        GridPickupDetails.Rows[0].Cells[0].ColumnSpan = columncount;
        GridPickupDetails.Rows[0].Cells[0].Text = "No Records Found";

    }

    private void GetRejectedReason()
    {

        objCDP = new CDPService();
        SqlDataReader RejectedDR = objCDP.GetRejectedReason();
        if (RejectedDR.HasRows)
        {
            DataTable NopickupDataTable = new DataTable();
            NopickupDataTable.Load(RejectedDR);

            DataTable NillPickupDataTable = NopickupDataTable;
            //while (RejectedDR.Read())
            //{
            // NoPickup
            (UserNoPickup.FindControl("ddlReasonType") as DropDownList).DataTextField = "rejectedreason";
            (UserNoPickup.FindControl("ddlReasonType") as DropDownList).DataValueField = "rejectedreasonid";
            (UserNoPickup.FindControl("ddlReasonType") as DropDownList).DataSource = NopickupDataTable;
            (UserNoPickup.FindControl("ddlReasonType") as DropDownList).DataBind();
            (UserNoPickup.FindControl("ddlReasonType") as DropDownList).Items.Insert(0, new ListItem("--Select--", "0"));

            // NillPickup COMMENTED ON DATE 18072016
            //(UserNillPickup.FindControl("ddl_Reason_NillPickup") as DropDownList).DataTextField = "rejectedreason";
            //(UserNillPickup.FindControl("ddl_Reason_NillPickup") as DropDownList).DataValueField = "rejectedreasonid";
            //(UserNillPickup.FindControl("ddl_Reason_NillPickup") as DropDownList).DataSource = NillPickupDataTable;
            //(UserNillPickup.FindControl("ddl_Reason_NillPickup") as DropDownList).DataBind();
            //(UserNillPickup.FindControl("ddl_Reason_NillPickup") as DropDownList).Items.Insert(0, new ListItem("--Select--", "0"));
            //COMMENTED ON DATE 18072016

            // }
            RejectedDR.Close();
        }
    }

    private void SetRadioButton()
    {
        rdbPickupType.SelectedValue = "P";
        (UserUPICKUPNB.FindControl("RDB_ByDenom_ByAmt") as RadioButtonList).SelectedIndex = 0;
        (UserUPICKUPNB.FindControl("RDB_ByDenom_ByAmt") as RadioButtonList).Visible = false;
        (UserUPICKUPNB.FindControl("trSealNo") as HtmlTableRow).Visible = true;
        (UserUPICKUPNB.FindControl("trSealNoData") as HtmlTableRow).Visible = true;
        (UserUPICKUPNB.FindControl("TableDenomination") as HtmlTable).Visible = true;
        (UserUPICKUPNB.FindControl("btnAddnewSeal") as Button).Visible = true; 
        (UserUPICKUPNB.FindControl("BtnUploadImage") as Button).Visible = true;
        if (StopTypeID == 7)
        {
            (UserUPICKUPNB.FindControl("btnSave_NB") as Button).Visible = false;
            (UserUPICKUPNB.FindControl("BtnBurialSave") as Button).Visible = true;
        }
        else
        {
            (UserUPICKUPNB.FindControl("btnSave_NB") as Button).Visible = true;
            (UserUPICKUPNB.FindControl("BtnBurialSave") as Button).Visible = false;
        }
        //(UserUPICKUPNB.FindControl("btnSave_NB") as Button).Visible = true;

        (UserUPICKUPNB.FindControl("btnAddDiscr") as Button).Visible = true;
        (UserUPICKUPNB.FindControl("btnAddNewDepositSlipNo") as Button).Visible = true;

        (UserUPICKUPNB.FindControl("btnByAmt") as Button).Visible = false;
        delegate_rdbPickupType objdel = new delegate_rdbPickupType(rdbPickupType_SelectedIndexChanged);
        objdel.Invoke(null, null);
    }

    private void Getkmconfig(int p)
    {
        objCDP = new CDPService();
        SqlDataReader drGetkmConfig = objCDP.Getkmreadingconfig(p);
        drGetkmConfig.Read();
        kmpermin = Convert.ToInt32(drGetkmConfig["pvalue"]);
        UserUPICKUPNB._kmpermin = kmpermin;
        UserNillPickup._kmpermin = kmpermin;
        drGetkmConfig.Close();
    }

    private void FillDdlBranchCustomerName(int p, int p_2)
    {
        objCDP = new CDPService();
        SqlDataReader drBranchCustomer = objCDP.GetBranchCustomer(p, p_2);
        ddlCustomer.DataTextField = "customername";
        ddlCustomer.DataValueField = "customerid";
        ddlCustomer.DataSource = drBranchCustomer;
        ddlCustomer.DataBind();
        ddlCustomer.Items.Insert(0, new ListItem("--Select--", "0"));
        drBranchCustomer.Close();
        objCDP = null;
    }

    private void FillBranch(string branchids)
    {
        objCDP = new CDPService();

        SqlDataReader drBranch = objCDP.GetBranch(branchids);
        ddlBranch.DataTextField = "branchname";
        ddlBranch.DataValueField = "branchid";
        //drBranch.Read();
        ddlBranch.DataSource = drBranch;
        ddlBranch.DataBind();
        ddlBranch.Items.Insert(0, new ListItem("--Select--", "0"));
   
        drBranch.Close();
        objCDP = null;
    }

    private void FillDdlBillCustomer()
    {
        objCDP = new CDPService();

        SqlDataReader drBilltocustomer = objCDP.BillCustomer();
        ddlBillingCustomer.DataTextField = "billtocustomer";
        ddlBillingCustomer.DataValueField = "billtocustomerid";
        //drBilltocustomer.Read();
        ddlBillingCustomer.DataSource = drBilltocustomer;
        ddlBillingCustomer.DataBind();
        ddlBillingCustomer.Items.Insert(0, new ListItem("--Select--", "0"));
        //  ddlBillingCustomer.SelectedValue = "23";
        drBilltocustomer.Close();
        objCDP = null;
    }
    protected void rdbPickupType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_AddEdit == "Edit")
        {

        }
        else
        {
            TextReadandClear();
        }
        if (rdbPickupType.SelectedItem.Value == "P")
        {

            UserCancelPickup.Visible = false;
            UserNillPickup.Visible = false;
            UserNoPickup.Visible = false;
            UserHeaderdetails.Visible = true;
            // UserUPICKUPNB.Attributes["Style"]= "visibility: visible";
            UserUPICKUPNB.Visible = true;
            (UserHeaderdetails.FindControl("ddlServiceType_Header") as DropDownList).Enabled = false;
            GetNormalPickupData();
        }
        else if (rdbPickupType.SelectedItem.Value == "NOP")
        {
            UserHeaderdetails.Visible = false;
            UserCancelPickup.Visible = false;
            UserNillPickup.Visible = false;
            UserUPICKUPNB.Visible = false;
            UserNoPickup.Visible = true;
            (UserHeaderdetails.FindControl("ddlServiceType_Header") as DropDownList).Enabled = true;
            GetRejectedReason();
          
            GetNoPickupData();

        }
        else if (rdbPickupType.SelectedItem.Value == "NillP")
        {
            UserNoPickup.Visible = false;
            UserCancelPickup.Visible = false;
            UserUPICKUPNB.Visible = false;
            UserHeaderdetails.Visible = true;
            UserNillPickup.Visible = true;
            (UserHeaderdetails.FindControl("ddlServiceType_Header") as DropDownList).Enabled = true;
            //18072016GetRejectedReason();
            NillGetRejectedReason();
            GetNillPickupData();

        }
        else if (rdbPickupType.SelectedItem.Value == "CP")
        {
            UserHeaderdetails.Visible = false;
            UserNoPickup.Visible = false;
            UserNillPickup.Visible = false;
            UserUPICKUPNB.Visible = false;
            UserCancelPickup.Visible = true;
            GetCancelPickupData();

        }
    }

    private void GetNormalPickupData()
    {
        GridPickUpDetailsCDP_Blank();

        DivRouteSheetInfo.Width = "100%";
        GetRouteSheetAllInfo("");
    }

    private void GetCancelPickupData()
    {
       
        GridPickUpDetailsCDP_Blank(); // 15/07/2016
        GridRouteSheetInfoAll_Blank();
        if (GridStopName.SelectedValue != null)
        {

            UserCancelPickup._Dailyrunstopid = Convert.ToInt64((GridStopName.SelectedRow.FindControl("hdndailyrunstopid") as HiddenField).Value);
            objCDP = new CDPService();
            DataSet CancelreasonDs = objCDP.GetStopCancelReason();
            if (CancelreasonDs.Tables[0].Rows.Count > 0)
            {
                (UserCancelPickup.FindControl("ddlCancelReason") as DropDownList).DataTextField = "rejectedreason";
                (UserCancelPickup.FindControl("ddlCancelReason") as DropDownList).DataValueField = "rejectedreasonid";
                (UserCancelPickup.FindControl("ddlCancelReason") as DropDownList).DataSource = CancelreasonDs;
                (UserCancelPickup.FindControl("ddlCancelReason") as DropDownList).DataBind();
                (UserCancelPickup.FindControl("ddlCancelReason") as DropDownList).Items.Insert(0, new ListItem("--Select--", "0"));
            }
            objCDP = new CDPService();
            DataSet dscanceldata = objCDP.GetDailyRunStop(Convert.ToInt64((GridStopName.SelectedRow.FindControl("hdndailyrunstopid") as HiddenField).Value));
            if (dscanceldata.Tables[0].Rows.Count > 0)
            {
                (UserCancelPickup.FindControl("lblRunno") as Label).Text = dscanceldata.Tables[0].Rows[0]["runno"].ToString();
            }
            UserCancelPickup._RunDate = Convert.ToDateTime((GridStopName.SelectedRow.FindControl("hdnrundate") as HiddenField).Value);
            UserCancelPickup._StopId = Convert.ToInt32((GridStopName.SelectedRow.FindControl("hdnstopid") as HiddenField).Value);
            (UserCancelPickup.FindControl("lblBranchCancelPickup") as Label).Text = ddlBranch.SelectedItem.Text;
            (UserCancelPickup.FindControl("lblDateCancelPickup") as Label).Text = Convert.ToDateTime((GridStopName.SelectedRow.FindControl("hdnrundate") as HiddenField).Value).ToString("MM/dd/yyyy");

            (UserCancelPickup.FindControl("lblStopIdCancelPickup") as Label).Text = (GridStopName.SelectedRow.FindControl("lblStopName") as Label).Text + "";


            objCDP = null;
        }
    }

    private void GetNoPickupData()
    {
        GridRouteSheetInfoAll.DataSource = null;
        GridRouteSheetInfoAll.DataBind();
       // DivRouteSheetInfo.Visible = false;

        GridPickupDetails.DataSource = null;
        GridPickupDetails.DataBind();

        GridPickUpDetailsCDP_Blank();
        GridRouteSheetInfoAll_Blank();
       
       // divDepoSLip.Visible = false;

        if (GridStopName.SelectedValue != null)
        {
            UserNoPickup._Dailyrunid = (GridStopName.SelectedRow.FindControl("hdndailyrunid") as HiddenField).Value;
            UserNoPickup._Dailyrunstopid = Convert.ToInt64((GridStopName.SelectedRow.FindControl("hdndailyrunstopid") as HiddenField).Value);
            UserNoPickup._RunDate = Convert.ToDateTime((GridStopName.SelectedRow.FindControl("hdnrundate") as HiddenField).Value);
            UserNoPickup._StopId = Convert.ToInt32((GridStopName.SelectedRow.FindControl("hdnstopid") as HiddenField).Value);
            UserNoPickup._PickupType = Convert.ToInt32((GridStopName.SelectedRow.FindControl("hdnpickuptype") as HiddenField).Value);
            UserNoPickup._CdpId = (GridStopName.SelectedRow.FindControl("hdncdpid") as HiddenField).Value + "";
            UserNoPickup._AddEdit = (GridStopName.SelectedRow.FindControl("hdnaddedit") as HiddenField).Value + "";
            UserNoPickup._branchid = Convert.ToInt32(ddlBranch.SelectedValue);
            string srvicetypeid = (GridStopName.SelectedRow.FindControl("hdnsrvicetypeid") as HiddenField).Value;
            UserNoPickup._StopClientCodeId = Convert.ToInt32((GridStopName.SelectedRow.FindControl("lblClientCodeID") as Label).Text);
            UserNoPickup._SubcustcodeId = Convert.ToInt32((GridStopName.SelectedRow.FindControl("lblSubCustcodeid") as Label).Text);
            objCDP = new CDPService();
            SqlDataReader drNoPickupServiceType = objCDP.GetServicetype(Convert.ToInt32(srvicetypeid));

            (UserNoPickup.FindControl("ddlServiceType_NoPickup") as DropDownList).DataTextField = "servicetype";
            (UserNoPickup.FindControl("ddlServiceType_NoPickup") as DropDownList).DataValueField = "servicetypeid";
            (UserNoPickup.FindControl("ddlServiceType_NoPickup") as DropDownList).DataSource = drNoPickupServiceType;
            (UserNoPickup.FindControl("ddlServiceType_NoPickup") as DropDownList).DataBind();
            (UserNoPickup.FindControl("ddlServiceType_NoPickup") as DropDownList).SelectedValue = srvicetypeid;
            (UserNoPickup.FindControl("ddlServiceType_NoPickup") as DropDownList).Items.Insert(0, new ListItem("--Select--", "0"));

            objCDP = new CDPService();
            DataSet GetPickupDs = objCDP.GetPickupDetails(Convert.ToInt64((GridStopName.SelectedRow.FindControl("hdndailyrunstopid") as HiddenField).Value), Convert.ToInt32((GridStopName.SelectedRow.FindControl("lblClientCodeID") as Label).Text), Convert.ToInt32((GridStopName.SelectedRow.FindControl("lblSubCustcodeid") as Label).Text));
            if (GetPickupDs.Tables[0].Rows.Count > 0 && _pickupType == "3")
            {
                (UserNoPickup.FindControl("ddlReasonType") as DropDownList).SelectedValue = GetPickupDs.Tables[0].Rows[0]["reasonid"].ToString();
                (UserNoPickup.FindControl("ddlServiceType_NoPickup") as DropDownList).SelectedValue = GetPickupDs.Tables[0].Rows[0]["serviceid"].ToString();
                (UserNoPickup.FindControl("txtRemarks_NoPickup") as TextBox).Text = GetPickupDs.Tables[0].Rows[0]["remarks"].ToString();
            }
            else
            {
                if (_AddEdit == "Edit")
                {

                }
                else
                {
                   // ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('Record not yet Synced,Please try after some time.')", true);
                }   
            }
            objCDP = null;
        }
        else
        {
            //   ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Select Stop.');", true);
        }
    }

    private void GetNillPickupData()
    {
        GridPickupDetails.DataSource = null;
        GridPickupDetails.DataBind();
        GridPickUpDetailsCDP_Blank(); // 15/07/2016
       // divDepoSLip.Visible = false;

        if (GridStopName.SelectedValue != null)
        {
            string dailyrunid = (GridStopName.SelectedRow.FindControl("hdndailyrunid") as HiddenField).Value + "";
            GetRouteSheetAllInfo(dailyrunid);

            UserNillPickup._branchid = Convert.ToInt32(ddlBranch.SelectedValue);
            string arrivaldate = Convert.ToDateTime((GridStopName.SelectedRow.FindControl("hdnarrivaltime") as HiddenField).Value == "" ? (GridStopName.SelectedRow.FindControl("hdnrundate") as HiddenField).Value : (GridStopName.SelectedRow.FindControl("hdnarrivaltime") as HiddenField).Value).ToShortDateString();// Convert.ToDateTime((GridStopName.SelectedRow.FindControl("hdnarrivaltime") as HiddenField).Value).ToShortDateString();
            string arrivaltime = Convert.ToDateTime((GridStopName.SelectedRow.FindControl("hdnarrivaltime") as HiddenField).Value == "" ? (GridStopName.SelectedRow.FindControl("hdnrundate") as HiddenField).Value : (GridStopName.SelectedRow.FindControl("hdnarrivaltime") as HiddenField).Value).ToShortTimeString();// Convert.ToDateTime((GridStopName.SelectedRow.FindControl("hdnarrivaltime") as HiddenField).Value).ToShortTimeString();
            string departuredate = (GridStopName.SelectedRow.FindControl("hdndeparturetime") as HiddenField).Value;
            string departuretime = (GridStopName.SelectedRow.FindControl("hdndeparturetime") as HiddenField).Value;
            UserNillPickup._Dailyrunid = (GridStopName.SelectedRow.FindControl("hdndailyrunid") as HiddenField).Value;
            UserNillPickup._Dailyrunstopid = Convert.ToInt64((GridStopName.SelectedRow.FindControl("hdndailyrunstopid") as HiddenField).Value);
            UserNillPickup._RunDate = Convert.ToDateTime((GridStopName.SelectedRow.FindControl("hdnrundate") as HiddenField).Value);
            UserNillPickup._IsClose = Convert.ToInt32((GridStopName.SelectedRow.FindControl("hdnisclose") as HiddenField).Value);
            UserNillPickup._btnCheque = false;
            UserNillPickup._StopId = Convert.ToInt32((GridStopName.SelectedRow.FindControl("hdnstopid") as HiddenField).Value);
            UserNillPickup._PickupType = Convert.ToInt32((GridStopName.SelectedRow.FindControl("hdnpickuptype") as HiddenField).Value);
            UserNillPickup._CdpId = (GridStopName.SelectedRow.FindControl("hdncdpid") as HiddenField).Value + "";
            UserNillPickup._AddEdit = (GridStopName.SelectedRow.FindControl("hdnaddedit") as HiddenField).Value + "";
            UserNillPickup._StopClientCodeId = Convert.ToInt32((GridStopName.SelectedRow.FindControl("lblClientCodeID") as Label).Text);
            UserNillPickup._SubcustcodeId = Convert.ToInt32((GridStopName.SelectedRow.FindControl("lblSubCustcodeid") as Label).Text);
            DateTime arrivaldt;
            if (DateTime.TryParse(arrivaldate.ToString(), out arrivaldt))
            {
                UserNillPickup._Arrivaldate = Convert.ToDateTime((GridStopName.SelectedRow.FindControl("hdnarrivaltime") as HiddenField).Value == "" ? (GridStopName.SelectedRow.FindControl("hdnrundate") as HiddenField).Value : (GridStopName.SelectedRow.FindControl("hdnarrivaltime") as HiddenField).Value);// Convert.ToDateTime((GridStopName.SelectedRow.FindControl("hdnarrivaltime") as HiddenField).Value);// Convert.ToDateTime(arrivaldt);
                (UserHeaderdetails.FindControl("txtArrivalTime") as TextBox).Text = Convert.ToDateTime(arrivaldt).ToString("dd/MM/yyyy");
            }
            UserNillPickup._Arrivaltime = Convert.ToDateTime((GridStopName.SelectedRow.FindControl("hdnarrivaltime") as HiddenField).Value == "" ? (GridStopName.SelectedRow.FindControl("hdnrundate") as HiddenField).Value : (GridStopName.SelectedRow.FindControl("hdnarrivaltime") as HiddenField).Value);// Convert.ToDateTime((GridStopName.SelectedRow.FindControl("hdnarrivaltime") as HiddenField).Value);// Convert.ToDateTime(arrivaltime);
            (UserHeaderdetails.FindControl("txtArrivalhoursecond") as TextBox).Text = Convert.ToDateTime(arrivaltime).ToString("hh:mm");
            // departure date and time 
            DateTime departuredt;
            if (DateTime.TryParse(departuredate.ToString(), out departuredt))
            {
                (UserHeaderdetails.FindControl("txtDepartureTime") as TextBox).Text = Convert.ToDateTime(departuredt).ToString("dd/MM/yyyy");
                (UserHeaderdetails.FindControl("txtDeparturehoursecond") as TextBox).Text = Convert.ToDateTime(departuretime).ToString("hh:mm");
            }
            else
            {
                (UserHeaderdetails.FindControl("txtDepartureTime") as TextBox).Text = "01/01/0001";
                (UserHeaderdetails.FindControl("txtDeparturehoursecond") as TextBox).Text = "00:00";
            }

        }
        else
        {
            DivRouteSheetInfo.Width = "70%";
            GetRouteSheetAllInfo("");
            //  ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Select Stop.');", true);
        }
    }
    protected void ddlBillingCustomer_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillDdlBranchCustomerName(Convert.ToInt32(ddlBranch.SelectedValue), Convert.ToInt32(ddlBillingCustomer.SelectedValue));
    }
    protected void txtDtPickup_TextChanged(object sender, EventArgs e)
    {
        DateTime pickdate;
        if (ddlBranch.SelectedIndex >= 1 && DateTime.TryParseExact(txtDtPickup.Text, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out pickdate))
        {
            DateTime date1 = DateTime.ParseExact(txtDtPickup.Text, "dd/MM/yyyy", null);
            FillDdRouteNo(date1, Convert.ToInt32(ddlBranch.SelectedValue), 1);
        }

    }

    private void FillDdRouteNo(DateTime dtpickup, int branchid, byte etclose)
    {
        objCDP = new CDPService();

        DataSet drRouteNo = objCDP.GetDailyRoute(dtpickup, branchid, etclose);
        ddlRouteNo.DataTextField = "routeno";
        ddlRouteNo.DataValueField = "routeid";
        ddlRouteNo.DataSource = drRouteNo;
        ddlRouteNo.DataBind();
        ddlRouteNo.Items.Insert(0, new ListItem("--Select--", "0"));
        ddlRouteNo.SelectedIndex = 0;
        objCDP = null;
       
       
        
    }
    private void TextReadandClear()
    {


        (UserUPICKUPNB.FindControl("txtDepSlipNo_PickupNB") as TextBox).Enabled = true;
        (UserUPICKUPNB.FindControl("txtScratchCardNo_Pickup") as TextBox).Enabled = true;
        (UserUPICKUPNB.FindControl("Challan_SRno_PickupNB") as TextBox).Enabled = true;
        (UserUPICKUPNB.FindControl("txtUniqueCode_pickupNB") as TextBox).Enabled = true;
        (UserUPICKUPNB.FindControl("txtRemarks_PickupNB") as TextBox).Enabled = true;
        (UserUPICKUPNB.FindControl("txtSealno_PickupNB") as TextBox).Enabled = true;


        # region Set Blank And Zero
        Control UserDeno = UserUPICKUPNB;

        (UserUPICKUPNB.FindControl("txtDepSlipNo_PickupNB") as TextBox).Text = "";
        (UserUPICKUPNB.FindControl("txtScratchCardNo_Pickup") as TextBox).Text = "";
        (UserUPICKUPNB.FindControl("Challan_SRno_PickupNB") as TextBox).Text = "";
        (UserUPICKUPNB.FindControl("txtUniqueCode_pickupNB") as TextBox).Text = "";
        (UserUPICKUPNB.FindControl("txtRemarks_PickupNB") as TextBox).Text = "";
        (UserUPICKUPNB.FindControl("txtSealno_PickupNB") as TextBox).Text = "";
        // Pickup Controls
        (UserDeno.FindControl("DepositTotalAmount") as TextBox).Text = "";
        // note
        (UserDeno.FindControl("ddlClientCode") as Label).Text = "";
        (UserDeno.FindControl("txtThousandRupee") as TextBox).Text = "";
        (UserDeno.FindControl("txtFiveHundredRupee") as TextBox).Text = "";
        (UserDeno.FindControl("txtHundredRupee") as TextBox).Text = "";
        (UserDeno.FindControl("txtFiftyRupee") as TextBox).Text = "";
        (UserDeno.FindControl("txtTwentyRupee") as TextBox).Text = "";
        (UserDeno.FindControl("txtTenRupee") as TextBox).Text = "";
        (UserDeno.FindControl("txtFiveRupee") as TextBox).Text = "";
        (UserDeno.FindControl("txtTwoRupee") as TextBox).Text = "";
        (UserDeno.FindControl("txtOneRupee") as TextBox).Text = "";


        (UserDeno.FindControl("txtTotalNotes") as TextBox).Text = "";




        // physical Note 
        (UserDeno.FindControl("txtThousandRupee_P") as TextBox).Text = "";
        (UserDeno.FindControl("txtFiveHundredRupee_P") as TextBox).Text = "";
        (UserDeno.FindControl("txtHundredRupee_P") as TextBox).Text = "";
        (UserDeno.FindControl("txtFiftyRupee_P") as TextBox).Text = "";
        (UserDeno.FindControl("txtTwentyRupee_P") as TextBox).Text = "";
        (UserDeno.FindControl("txtTenRupee_P") as TextBox).Text = "";
        (UserDeno.FindControl("txtFiveRupee_P") as TextBox).Text = "";
        (UserDeno.FindControl("txtTwoRupee_P") as TextBox).Text = "";
        (UserDeno.FindControl("txtOneRupee_P") as TextBox).Text = "";

        // total number of Physical note
        (UserDeno.FindControl("txtTotalNotes_P") as TextBox).Text = "";
        // Total Physical Note Amount
        (UserDeno.FindControl("txtTotalNoteAmt_P") as TextBox).Text = "";


        // coins
        (UserDeno.FindControl("txt10Coin") as TextBox).Text = "";
        (UserDeno.FindControl("txt5Coin") as TextBox).Text = "";
        (UserDeno.FindControl("txt2Coin") as TextBox).Text = "";
        (UserDeno.FindControl("txt1Coin") as TextBox).Text = "";
        (UserDeno.FindControl("txt50paisa") as TextBox).Text = "";
        (UserDeno.FindControl("txt25paisa") as TextBox).Text = "";
        (UserDeno.FindControl("txt20paisa") as TextBox).Text = "";
        (UserDeno.FindControl("txt10paisa") as TextBox).Text = "";
        (UserDeno.FindControl("txt5paisa") as TextBox).Text = "";
        (UserDeno.FindControl("txt1Paisa") as TextBox).Text = "";

        // Total Number of Coins
        (UserDeno.FindControl("txtTotalCoins") as TextBox).Text = "";

        // physical Coin
        (UserDeno.FindControl("txt10Coin_P") as TextBox).Text = "";
        (UserDeno.FindControl("txt5Coin_P") as TextBox).Text = "";
        (UserDeno.FindControl("txt2Coin_P") as TextBox).Text = "";
        (UserDeno.FindControl("txt1Coin_P") as TextBox).Text = "";
        (UserDeno.FindControl("txt50paisa_P") as TextBox).Text = "";
        (UserDeno.FindControl("txt25paisa_P") as TextBox).Text = "";
        (UserDeno.FindControl("txt20paisa_P") as TextBox).Text = "";
        (UserDeno.FindControl("txt10paisa_P") as TextBox).Text = "";
        (UserDeno.FindControl("txt5paisa_P") as TextBox).Text = "";
        (UserDeno.FindControl("txt1Paisa_P") as TextBox).Text = "";

        // Total Number of Coins in physical
        (UserDeno.FindControl("txtTotalCoins_P") as TextBox).Text = "";
        // Total Physical Coins Amount
        (UserDeno.FindControl("txtTotalCoinAmt_P") as TextBox).Text = "";


        // Calculation of Notes 

        (UserDeno.FindControl("lblThousandRupee") as TextBox).Text = "0";
        (UserDeno.FindControl("lblFiveHundredRupee") as TextBox).Text = "0";
        (UserDeno.FindControl("lblHundredRupee") as TextBox).Text = "0";
        (UserDeno.FindControl("lblFiftyRupee") as TextBox).Text = "0";
        (UserDeno.FindControl("lblTwentyRupee") as TextBox).Text = "0";
        (UserDeno.FindControl("lblTenRupee") as TextBox).Text = "0";
        (UserDeno.FindControl("lblFiveRupee") as TextBox).Text = "0";
        (UserDeno.FindControl("lblTwoRupee") as TextBox).Text = "0";
        (UserDeno.FindControl("lblOneRupee") as TextBox).Text = "0";

        // Total Note Amount
        (UserDeno.FindControl("txtTotalNoteAmt") as TextBox).Text = "0";
        // Calculation of Coins

        (UserDeno.FindControl("lbl10Coin") as TextBox).Text = "0";
        (UserDeno.FindControl("lbl5Coin") as TextBox).Text = "0";
        (UserDeno.FindControl("lbl2Coin") as TextBox).Text = "0";
        (UserDeno.FindControl("lbl1Coin") as TextBox).Text = "0";
        (UserDeno.FindControl("lbl50paisa") as TextBox).Text = "0";
        (UserDeno.FindControl("lbl25paisa") as TextBox).Text = "0";
        (UserDeno.FindControl("lbl20paisa") as TextBox).Text = "0";
        (UserDeno.FindControl("lbl10paisa") as TextBox).Text = "0";
        (UserDeno.FindControl("lbl5paisa") as TextBox).Text = "0";
        (UserDeno.FindControl("lbl1Paisa") as TextBox).Text = "0";

        (UserDeno.FindControl("txtTotalCoinAmt") as TextBox).Text = "0";

        //NotesDiffrence 
        (UserDeno.FindControl("diffThousandRupee") as TextBox).Text = "0";
        (UserDeno.FindControl("diffFiveHundredRupee") as TextBox).Text = "0";
        (UserDeno.FindControl("diffHundredRupee") as TextBox).Text = "0";
        (UserDeno.FindControl("diffFiftyRupee") as TextBox).Text = "0";
        (UserDeno.FindControl("diffTwentyRupee") as TextBox).Text = "0";
        (UserDeno.FindControl("diffTenRupee") as TextBox).Text = "0";
        (UserDeno.FindControl("diffFiveRupee") as TextBox).Text = "0";
        (UserDeno.FindControl("diffTwoRupee") as TextBox).Text = "0";
        (UserDeno.FindControl("diffOneRupee") as TextBox).Text = "0";

        // Total Note pieces Difference
        (UserDeno.FindControl("TotalNotesPieces_Diff") as TextBox).Text = "0";
        (UserDeno.FindControl("TotalAmountDifference") as TextBox).Text = "0";

        (UserDeno.FindControl("diff10Coin") as TextBox).Text = "0";
        (UserDeno.FindControl("diff5Coin") as TextBox).Text = "0";
        (UserDeno.FindControl("diff2Coin") as TextBox).Text = "0";
        (UserDeno.FindControl("diff1coin") as TextBox).Text = "0";
        (UserDeno.FindControl("diff50paisa") as TextBox).Text = "0";
        (UserDeno.FindControl("diff25paisa") as TextBox).Text = "0";
        (UserDeno.FindControl("diff20paisa") as TextBox).Text = "0";
        (UserDeno.FindControl("diff10paisa") as TextBox).Text = "0";
        (UserDeno.FindControl("diff5paisa") as TextBox).Text = "0";
        (UserDeno.FindControl("diff1Paisa") as TextBox).Text = "0";

        //Total Coin piece diff
        (UserDeno.FindControl("TotalCoinsPieces_Diff") as TextBox).Text = "0";
        // Total Coins amt diff
        (UserDeno.FindControl("TotalCoinsamountdifference") as TextBox).Text = "0";
        // Tot. Physical amt   
        (UserDeno.FindControl("PhysicalTotalAmount") as TextBox).Text = "0";
        // Total note  
        (UserDeno.FindControl("lblTotalNotes") as TextBox).Text = "0";
        // TotalCoins
        (UserDeno.FindControl("lblTotalCoins") as TextBox).Text = "0";

        // Nill Pickup  Controls
        (UserNillPickup.FindControl("txtDepSipNo_NillPickup") as TextBox).Text = "";
        (UserNillPickup.FindControl("txtScratchNo_NillPickup") as TextBox).Text = "";
        (UserNillPickup.FindControl("txtChallanNo_NillPickup") as TextBox).Text = "";
        (UserNillPickup.FindControl("txtSealNo_NillPickup") as TextBox).Text = "";
        (UserNillPickup.FindControl("txtRemarks_NillPickup") as TextBox).Text = "";
        (UserNillPickup.FindControl("txtUniqueCode_NillPickUp") as TextBox).Text = "";

        #endregion

    }
    protected void btnstopnames_Click(object sender, EventArgs e)
    {
        
             (UserUPICKUPNB.FindControl("btnMove") as Button).Visible = false;
            (UserHeaderdetails.FindControl("BtnViewHeaderDetails") as Button).Visible = false;
            (UserUPICKUPNB.FindControl("btnPendingPickups") as Button).Visible = false;
            (UserUPICKUPNB.FindControl("btnViewDiscr") as Button).Visible = false;
            (UserUPICKUPNB.FindControl("btnSave_NB") as Button).Visible = true;
            (UserUPICKUPNB.FindControl("BtnBurialSave") as Button).Visible = false;
            (UserUPICKUPNB.FindControl("btnDiscrPickups") as Button).Visible = false;
            _ListingScreen = "";
            TextReadandClear();
            SetRadioButton();
            objCDP = new CDPService();
            stopsSearch = new StringBuilder();
            searchDep = new StringBuilder();
            stopsSearch.Append("and");
            searchDep.Append("and");
            //ADD
            if (ddlBranch.SelectedIndex > 0)
            {
                stopsSearch.Append(" T_Stop.branchid=" + Convert.ToInt32(ddlBranch.SelectedValue) + " and ");
                 _Br = Convert.ToInt32(ddlBranch.SelectedValue);
            }
            else
            {
              _Br = 0;
            }
            if (ddlBillingCustomer.SelectedIndex > 0)
            {

                //stopsSearch.Append(" T_Stop.billtocustomerid=" + Convert.ToInt32(ddlBillingCustomer.SelectedValue) + " and ");
                 _billtocust  = ddlBillingCustomer.SelectedValue;
            }
            else
	        {
                 _billtocust = "";
	        }
            if (ddlCustomer.SelectedIndex > 0)
            {
               // stopsSearch.Append(" T_Stop.customerid=" + Convert.ToInt32(ddlCustomer.SelectedValue) + " and ");
                _cust = ddlCustomer.SelectedValue;
            }
            else
	        {
                _cust = "";
	        }
            if (ddlRouteNo.SelectedIndex > 0)
            {
              //  stopsSearch.Append(" T_DailyRun.routeid=" + Convert.ToString(ddlRouteNo.SelectedValue) + " and ");
                _routeid = ddlRouteNo.SelectedValue;
            }
        else
	        {
                _routeid = "";
	        }
            if (txtStopName.Text.Trim() != string.Empty)
            {
                //stopsSearch.Append(" T_Stop.stopname LIKE '%" + txtStopName.Text + "%'" + " and ");
                _stopnm = txtStopName.Text;
            }
            else
	        {
                _stopnm = "";
	        }
            DateTime dt;
            if (txtDtPickup.Text != null && DateTime.TryParseExact(txtDtPickup.Text, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out dt))
            {

                string date = Convert.ToString(dt);
                 _Dt = Convert.ToDateTime(date).ToString("MM/dd/yyyy ").ToString();

                //stopsSearch.Append(" T_DailyRun.rundate='" + dd + "' and ");
            }
            else
	        {
                _Dt = "";
	        }
            //var searchQuery = stopsSearch.ToString();
            //var splitIndex = searchQuery.ToString().LastIndexOf(" and ");
            //if (splitIndex >= 0)
            //{
            //    _StopsQuery = searchQuery.ToString().Substring(0, splitIndex);
            //}
            //else
            //{
            //    _StopsQuery = "";
            //}
            // EDit
            if (txtDepSlipNo.Text.Trim() != string.Empty)
            {
                //searchDep.Append(" T_CdpStopEntry.depslipno LIKE '%" + txtDepSlipNo.Text + "%'" + " and ");
                _Depslip =  txtDepSlipNo.Text;
            }
            else
        	{
                 _Depslip = "";
	        }
                if (txtScrachCardNo.Text.Trim() != string.Empty)
            {
               // searchDep.Append(" T_CdpStopEntry.scratchcardno LIKE '%" + txtScrachCardNo.Text + "%'" + " and ");
                    _scrachno = txtScrachCardNo.Text;
            }
            else
	        {
                    _scrachno = "";
        	}
          
            if (txtpickupAmount.Text.Trim() != string.Empty)
            {
          //        searchDep.Append(" T_CdpStopEntry.pickupamount= " + txtpickupAmount.Text + " and ");
                   _pickamount = txtpickupAmount.Text ;

            }
            else
	        {
                _pickamount ="";
	        }
            if (txtSealNo.Text.Trim() != string.Empty)
            {
               // searchDep.Append(" T_CdpStopEntry.sealno LIKE '%" + txtSealNo.Text + "%'" + " and ");
                _sealnum =  txtSealNo.Text;
            }
            else
            {
                 _sealnum =  "";
            }
            //var searchDepQuery = searchDep.ToString();
            //var splitindexdep = searchDepQuery.ToString().LastIndexOf(" and ");
            //if (splitindexdep != -1)
            //{

            //    _depquery = searchDepQuery.ToString().Substring(0, splitindexdep);
            //}
            //else
            //{
            //    _depquery = "";
            //}
            //if (!string.IsNullOrEmpty(_depquery))
            //{
            //    _flag = "Edit";

            //}
            //else
            //{
                _flag = "ADD";
            //}

        //_Br, _Dt, _billtocust, _cust, _routeid, _stopnm, _Depslip, _scrachno, _pickamount, _sealnum, "ADD");
            UserUPICKUPNB._Br = _Br;//, _depquery, _flag
            UserUPICKUPNB._Dt = _Dt;
            UserUPICKUPNB._billtocust = _billtocust;
            UserUPICKUPNB._cust = _cust;
            UserUPICKUPNB._routeid = _routeid;
            UserUPICKUPNB._stopnm = _stopnm;
            UserUPICKUPNB._Depslip = _Depslip;
            UserUPICKUPNB._scrachno = _scrachno;
            UserUPICKUPNB._pickamount = _pickamount;
            UserUPICKUPNB._sealnum = _sealnum;
            UserUPICKUPNB._flag = "ADD" ;


            UserNillPickup._Br = _Br;//, _depquery, _flag
            UserNillPickup._Dt = _Dt;
            UserNillPickup._billtocust = _billtocust;
            UserNillPickup._cust = _cust;
            UserNillPickup._routeid = _routeid;
            UserNillPickup._stopnm = _stopnm;
            UserNillPickup._Depslip = _Depslip;
            UserNillPickup._scrachno = _scrachno;
            UserNillPickup._pickamount = _pickamount;
            UserNillPickup._sealnum = _sealnum;
            UserNillPickup._flag = "ADD";

            //UserNillPickup._StopsQuery = _StopsQuery;//, _depquery, _flag
            //UserNillPickup._depquery = _depquery;
            //UserNillPickup._flag = _flag;

            UserNoPickup._Br = _Br;//, _depquery, _flag
            UserNoPickup._Dt = _Dt;
            UserNoPickup._billtocust = _billtocust;
            UserNoPickup._cust = _cust;
            UserNoPickup._routeid = _routeid;
            UserNoPickup._stopnm = _stopnm;
            UserNoPickup._Depslip = _Depslip;
            UserNoPickup._scrachno = _scrachno;
            UserNoPickup._pickamount = _pickamount;
            UserNoPickup._sealnum = _sealnum;
            UserNoPickup._flag = "ADD";

            //UserNoPickup._StopsQuery = _StopsQuery;//, _depquery, _flag
            //UserNoPickup._depquery = _depquery;
            //UserNoPickup._flag = _flag;

            UserCancelPickup._Br = _Br;//, _depquery, _flag
            UserCancelPickup._Dt = _Dt;
            UserCancelPickup._billtocust = _billtocust;
            UserCancelPickup._cust = _cust;
            UserCancelPickup._routeid = _routeid;
            UserCancelPickup._stopnm = _stopnm;
            UserCancelPickup._Depslip = _Depslip;
            UserCancelPickup._scrachno = _scrachno;
            UserCancelPickup._pickamount = _pickamount;
            UserCancelPickup._sealnum = _sealnum;
            UserCancelPickup._flag = "ADD";

            //UserCancelPickup._StopsQuery = _StopsQuery;//, _depquery, _flag
            //UserCancelPickup._depquery = _depquery;
            //UserCancelPickup._flag = _flag;

            DataSet dsstopname = objCDP.GetStopsnames_NEW(_Br, _Dt, _billtocust, _cust, _routeid, _stopnm, _Depslip, _scrachno, _pickamount, _sealnum,"", "ADD");
           // DataSet dsstopname = objCDP.GetStopsnames(_StopsQuery, _depquery, _flag);
            //List<SqlDataReader> obj = drstopname.tol
            if (dsstopname.Tables[0].Rows.Count > 0)
            {
                _DGStopName = dsstopname.Tables[0];
                GridStopName.DataSource = _DGStopName;

                GridStopName.DataBind();

                //GridStopName1.DataSource = _DGStopName;
                //GridStopName1.DataBind();
            }
            else
            {

                GridStopName.DataSource = null;
                GridStopName.DataBind();

                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('No Data');", true);
            }
            //  ScriptManager.RegisterStartupScript(Page, Page.GetType(), "alert", "alert('34sdf')", true);
            dsstopname.Clear();
            objCDP = null;
        
    }
    protected void GridStopName_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {

        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if ((e.Row.FindControl("hdncdpid") as HiddenField).Value == "")
            {
                e.Row.BackColor = System.Drawing.Color.LightSkyBlue;

            }
            else
            {
                e.Row.BackColor = System.Drawing.Color.LightGray;
            }
            e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(GridStopName, "Select$" + e.Row.RowIndex);

            e.Row.Attributes.Add("Style", "cursor:pointer");
            e.Row.Attributes.Add("onmouseover", "this.originalstyle=this.style.backgroundColor;this.style.backgroundColor='#a2c1c1'");
            e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor=this.originalstyle");
        }

    }
    protected void GridStopName_RowCommand(object sender, GridViewCommandEventArgs e)
    {

    }
    protected void GridStopName_SelectedIndexChanged(object sender, EventArgs e)
    {
        // SetRadioButton();
        
            DataTable dt1 = new DataTable();
            UserUPICKUPNB.selectedTable = dt1;
            UserUPICKUPNB.DiscrepancyTable = dt1;
            TextReadandClear();
            (UserHeaderdetails.FindControl("BtnViewHeaderDetails") as Button).Visible = true;
            //(UserHeaderdetails.FindControl("dialog") as Control).Visible = false;
            (UserCancelPickup.FindControl("BtnCancelpickup") as Button).Enabled = true;
            (UserNillPickup.FindControl("btnSave_nillPickup") as Button).Enabled = true;
            (UserNoPickup.FindControl("btnNO_Pickup") as Button).Enabled = true;
            if (_ListingScreen == "LS")
            {
                GridStopName.SelectedIndex = 0;
            }
            else
            {

            }

            //int index = GridStopName.SelectedRow.RowIndex;


            string stopname = (GridStopName.SelectedRow.FindControl("lblStopName") as Label).Text;

            string arrivaldate = Convert.ToDateTime((GridStopName.SelectedRow.FindControl("hdnarrivaltime") as HiddenField).Value == "" ? (GridStopName.SelectedRow.FindControl("hdnrundate") as HiddenField).Value : (GridStopName.SelectedRow.FindControl("hdnarrivaltime") as HiddenField).Value).ToShortDateString();
            string arrivaltime = Convert.ToDateTime((GridStopName.SelectedRow.FindControl("hdnarrivaltime") as HiddenField).Value == "" ? (GridStopName.SelectedRow.FindControl("hdnrundate") as HiddenField).Value : (GridStopName.SelectedRow.FindControl("hdnarrivaltime") as HiddenField).Value).ToShortTimeString();
            string departuredate = (GridStopName.SelectedRow.FindControl("hdndeparturetime") as HiddenField).Value;
            string departuretime = (GridStopName.SelectedRow.FindControl("hdndeparturetime") as HiddenField).Value;
            string srvicetypeid = (GridStopName.SelectedRow.FindControl("hdnsrvicetypeid") as HiddenField).Value;
            string km = (GridStopName.SelectedRow.FindControl("hdnkm") as HiddenField).Value;
            string ClientCodeid = (GridStopName.SelectedRow.FindControl("lblClientCodeID") as Label).Text;
            string ClientCode = (GridStopName.SelectedRow.FindControl("lblClientCode") as Label).Text;
            string subcustcode = (GridStopName.SelectedRow.FindControl("lblSubcustcode") as Label).Text;
            string libamount = (GridStopName.SelectedRow.FindControl("hdnlibamount") as HiddenField).Value;
            decimal TotalAmt = Convert.ToDecimal((GridStopName.SelectedRow.FindControl("lblTotalAmt") as Label).Text == string.Empty ? 0 : Convert.ToDecimal((GridStopName.SelectedRow.FindControl("lblTotalAmt") as Label).Text));
            string customer = (GridStopName.SelectedRow.FindControl("hdncustomer") as HiddenField).Value;
            string billcust = (GridStopName.SelectedRow.FindControl("hdnbillingcustomer") as HiddenField).Value;
            string billtocustid = (GridStopName.SelectedRow.FindControl("hdnbilltocustomerid") as HiddenField).Value;
            string stopdescription = (GridStopName.SelectedRow.FindControl("hdnstopdesc") as HiddenField).Value;
            string cdpsealid = (GridStopName.SelectedRow.FindControl("hdncdpsealid") as HiddenField).Value;
            string AddEdit = (GridStopName.SelectedRow.FindControl("hdnaddedit") as HiddenField).Value + "";
            string pickupType = (GridStopName.SelectedRow.FindControl("hdnpickuptype") as HiddenField).Value + "";
            string dailyrunstopid = (GridStopName.SelectedRow.FindControl("hdndailyrunstopid") as HiddenField).Value + "";
            string stopclientcodeid = (GridStopName.SelectedRow.FindControl("lblClientCodeID") as Label).Text;
            string subcustcodeid = (GridStopName.SelectedRow.FindControl("lblSubCustcodeid") as Label).Text;
            string dailyrunid = (GridStopName.SelectedRow.FindControl("hdndailyrunid") as HiddenField).Value;
            string cdpid = (GridStopName.SelectedRow.FindControl("hdncdpid") as HiddenField).Value + "";
            StopTypeID = Convert.ToInt32((GridStopName.SelectedRow.FindControl("hdnstoptypeid") as HiddenField).Value);
            string hdnburialaccountid = (GridStopName.SelectedRow.FindControl("hdnburialaccountid") as HiddenField).Value + "";
            string hdnburialbankbranchid = (GridStopName.SelectedRow.FindControl("hdnburialbankbranchid") as HiddenField).Value + "";

            objCDP = new CDPService();
            DataTable checkDeplength = objCDP.GetDepSlipConfiguration(Convert.ToInt32(billtocustid), customer, "");
            if (checkDeplength.Rows.Count > 0)
            {
                //ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "CheckAlphaNumeric();", true);
                if (Convert.ToBoolean(checkDeplength.Rows[0]["isalphanumeric"]) == true)
                {
                    (UserUPICKUPNB.FindControl("txtDepSlipNo_PickupNB") as TextBox).Attributes.Add("Class", "IsAlphaNumeric");
                    (UserUPICKUPNB.FindControl("txtDepSlipNo_PickupNB") as TextBox).MaxLength = Convert.ToInt32(checkDeplength.Rows[0]["depsliplength"].ToString());
                    (UserNillPickup.FindControl("txtDepSipNo_NillPickup") as TextBox).Attributes.Add("Class", "IsAlphaNumeric");
                    (UserNillPickup.FindControl("txtDepSipNo_NillPickup") as TextBox).MaxLength = Convert.ToInt32(checkDeplength.Rows[0]["depsliplength"].ToString());
                }
                else
                {
                    (UserUPICKUPNB.FindControl("txtDepSlipNo_PickupNB") as TextBox).Attributes.Add("Class", "AllowNumber CheckAlpha ");
                    (UserUPICKUPNB.FindControl("txtDepSlipNo_PickupNB") as TextBox).MaxLength = Convert.ToInt32(checkDeplength.Rows[0]["depsliplength"].ToString());
                    (UserNillPickup.FindControl("txtDepSipNo_NillPickup") as TextBox).Attributes.Add("Class", "AllowNumber CheckAlpha");
                    (UserNillPickup.FindControl("txtDepSipNo_NillPickup") as TextBox).MaxLength = Convert.ToInt32(checkDeplength.Rows[0]["depsliplength"].ToString());

                }
                _Mindepsliplength = Convert.ToInt32(checkDeplength.Rows[0]["mindepsliplength"]);
            }
            else
            {
                (UserUPICKUPNB.FindControl("txtDepSlipNo_PickupNB") as TextBox).Attributes.Add("Class", "AllowNumber CheckAlpha");
                (UserUPICKUPNB.FindControl("txtDepSlipNo_PickupNB") as TextBox).MaxLength = 12;
                (UserNillPickup.FindControl("txtDepSipNo_NillPickup") as TextBox).Attributes.Add("Class", "AllowNumber CheckAlpha");
                (UserNillPickup.FindControl("txtDepSipNo_NillPickup") as TextBox).MaxLength = 12;
                _Mindepsliplength = 4;

            }
            UserUPICKUPNB._Mindepsliplength = _Mindepsliplength;
            UserNillPickup._Mindepsliplength = _Mindepsliplength;
            objCDP = null;

            if (StopTypeID == 7)  // burial
            {

                (UserUPICKUPNB.FindControl("btnSave_NB") as Button).Visible = false;
                (UserUPICKUPNB.FindControl("BtnBurialSave") as Button).Visible = true;
                if (StopTypeID + "" == "7" && (srvicetypeid + "" == "16" || srvicetypeid + "" == "62"))
                {
                    (UserUPICKUPNB.FindControl("btnPendingPickups") as Button).Visible = true;
                    (UserUPICKUPNB.FindControl("btnViewDiscr") as Button).Visible = true;
                    (UserUPICKUPNB.FindControl("btnDiscrPickups") as Button).Visible = true;
                    (UserUPICKUPNB.FindControl("btnDiscrPickups") as Button).Visible = true;
                    (UserUPICKUPNB.FindControl("btnPendingPickups") as Button).Visible = true;
                    (UserUPICKUPNB.FindControl("BankAccDetails") as HtmlTableRow).Visible = true;

                    FillAccountNo();


                }
                else
                {
                    //(UserUPICKUPNB.FindControl("btnViewDiscr") as Button).Visible = true;
                    (UserUPICKUPNB.FindControl("btnPendingPickups") as Button).Visible = false;
                    (UserUPICKUPNB.FindControl("btnDiscrPickups") as Button).Visible = false;
                    (UserUPICKUPNB.FindControl("btnDiscrPickups") as Button).Visible = false;
                    (UserUPICKUPNB.FindControl("btnPendingPickups") as Button).Visible = false;
                    (UserUPICKUPNB.FindControl("BankAccDetails") as HtmlTableRow).Visible = false;
                }
            }
            else // non burial
            {
                (UserUPICKUPNB.FindControl("btnPendingPickups") as Button).Visible = false;
                (UserUPICKUPNB.FindControl("btnViewDiscr") as Button).Visible = false;
                (UserUPICKUPNB.FindControl("btnSave_NB") as Button).Visible = true;
                (UserUPICKUPNB.FindControl("BtnBurialSave") as Button).Visible = false;
                (UserUPICKUPNB.FindControl("btnDiscrPickups") as Button).Visible = false;
                (UserUPICKUPNB.FindControl("btnDiscrPickups") as Button).Visible = false;
                (UserUPICKUPNB.FindControl("btnPendingPickups") as Button).Visible = false;
                (UserUPICKUPNB.FindControl("BankAccDetails") as HtmlTableRow).Visible = false;
            }

            lblStopName2.Text = stopname;
            lblCustomer2.Text = customer;
            lblBillCust2.Text = billcust;
            lblStopDesc2.Text = stopdescription;
            UserHeaderdetails._Dailyrunid = dailyrunid;
            _AddEdit = AddEdit;
            _pickupType = pickupType;
            if (AddEdit == "Add")
            {
                ControlVisibility(srvicetypeid);
            }
            else
            {


                if (srvicetypeid == "16" || srvicetypeid == "62")
                {

                    //(UserUPICKUPNB.FindControl("BankAccDetails") as HtmlTableRow).Visible = false;
                    (UserUPICKUPNB.FindControl("RDB_ByDenom_ByAmt") as RadioButtonList).SelectedIndex = 1;
                    (UserUPICKUPNB.FindControl("RDB_ByDenom_ByAmt") as RadioButtonList).Visible = true;
                    (UserUPICKUPNB.FindControl("btnByAmt") as Button).Enabled = true;
                }
            }


            foreach (GridViewRow row in GridStopName.Rows)
            {
                if (row.RowIndex == GridStopName.SelectedIndex)
                {
                    row.Font.Underline = true;// = System.Drawing.Color.LightYellow;
                }
                else
                {
                    if ((row.Cells[0].FindControl("hdnaddedit") as HiddenField).Value == "Add")
                    {
                        row.BackColor = System.Drawing.Color.LightSkyBlue;
                        row.Font.Underline = false;
                    }
                    else
                    {
                        row.BackColor = System.Drawing.Color.LightGray;
                        row.Font.Underline = false;
                    }
                }

            }


            // km
            (UserHeaderdetails.FindControl("txtKm") as TextBox).Text = (km == "" ? "0" : km);
            (UserHeaderdetails.FindControl("txtLibilityAmount") as TextBox).Text = libamount == "" ? "0" : libamount;
            (UserHeaderdetails.FindControl("txtTotalAmt") as TextBox).Text = TotalAmt.ToString() == "" ? "0" : TotalAmt.ToString("0.00");
            (UserHeaderdetails.FindControl("ddlServiceType_Header") as DropDownList).Enabled = false;
            rdbPickupType.Enabled = true;
            objCDP = new CDPService();
            int cntCDP = objCDP.GetCountOfCDPEntry(Convert.ToInt64((GridStopName.SelectedRow.FindControl("hdndailyrunstopid") as HiddenField).Value));
            if (cntCDP > 0)
            {
                rdbPickupType.Items.FindByValue("CP").Enabled = false;
            }
            else
            {
                rdbPickupType.Items.FindByValue("CP").Enabled = true;
            }

            (UserHeaderdetails.FindControl("txtArrivalTime") as TextBox).Enabled = true;
            (UserHeaderdetails.FindControl("txtArrivalhoursecond") as TextBox).Enabled = true;
            (UserHeaderdetails.FindControl("txtDepartureTime") as TextBox).Enabled = true;
            (UserHeaderdetails.FindControl("txtDeparturehoursecond") as TextBox).Enabled = true;
            (UserHeaderdetails.FindControl("txtKm") as TextBox).Enabled = true;
            (UserHeaderdetails.FindControl("txtLibilityAmount") as TextBox).Enabled = true;

            if (pickupType == "1")
            {
                rdbPickupType.SelectedIndex = 0;
                UserCancelPickup.Visible = false;
                UserNillPickup.Visible = false;
                UserNoPickup.Visible = false;
                UserHeaderdetails.Visible = true;
                UserUPICKUPNB.Visible = true;
                //rdbPickupType.SelectedItem.Value = "P";
            }
            else if (pickupType == "2")
            {
                rdbPickupType.SelectedIndex = 1;
                UserNoPickup.Visible = false;
                UserCancelPickup.Visible = false;
                UserUPICKUPNB.Visible = false;
                UserHeaderdetails.Visible = true;
                UserNillPickup.Visible = true;
                NillGetRejectedReason();
                //GetRejectedReason();
                // rdbPickupType.SelectedItem.Value = "NillP";
            }
            else if (pickupType == "3")
            {
                rdbPickupType.SelectedIndex = 2;
                UserHeaderdetails.Visible = false;
                UserCancelPickup.Visible = false;
                UserNillPickup.Visible = false;
                UserUPICKUPNB.Visible = false;
                UserNoPickup.Visible = true;
                //rdbPickupType.SelectedItem.Value = "NOP";
            }
            else
            {
                rdbPickupType.SelectedIndex = 3;
                UserHeaderdetails.Visible = false;
                UserNoPickup.Visible = false;
                UserNillPickup.Visible = false;
                UserUPICKUPNB.Visible = false;
                UserCancelPickup.Visible = true;
            }
            // Normal Pickup

            if (rdbPickupType.SelectedItem.Value == "P")
            {
                (UserUPICKUPNB.FindControl("btnMove") as Button).Visible = false;
                _Sub_Cust_Code = subcustcode;
                _SubCustCode_ID = subcustcodeid;

                _StopClientCode_ID = stopclientcodeid;

                _ClientCode = ClientCode;
                (UserUPICKUPNB.FindControl("btnAddNewDepositSlipNo") as Button).Enabled = false;
                (UserUPICKUPNB.FindControl("btnAddnewSeal") as Button).Enabled = false;
                UserUPICKUPNB._View_Discrepancy = false;
                UserUPICKUPNB._DisFlag_Pickupdetails = false;
                UserUPICKUPNB._branchname = ddlBranch.SelectedItem + "";
                UserUPICKUPNB.StopTypeID = StopTypeID;
                UserUPICKUPNB._pickupcdpids = "";
                UserUPICKUPNB._Billtocustomerid = Convert.ToInt32(billtocustid);
                UserUPICKUPNB._Billtocustomername = billcust;
                UserUPICKUPNB._ServiceCustomer = customer;
                UserUPICKUPNB.ServiceTypeID = Convert.ToInt32(srvicetypeid);
                UserUPICKUPNB._Stopname = lblStopName2.Text;
                UserUPICKUPNB._StopDesc = lblStopDesc2.Text;
                (UserUPICKUPNB.FindControl("ddlClientCode") as Label).Text = ClientCode;
                UserUPICKUPNB._CDPID = (GridStopName.SelectedRow.FindControl("hdncdpid") as HiddenField).Value + "";
                GridPickUpDetailsCDP_Blank();
                UserUPICKUPNB._AddEdit = AddEdit;// (GridStopName.SelectedRow.FindControl("hdnaddedit") as HiddenField).Value + "";
                (UserUPICKUPNB.FindControl("txtDepSlipNo_PickupNB") as TextBox).Text = (GridStopName.SelectedRow.FindControl("hdndepslipno") as HiddenField).Value;
                UserUPICKUPNB._Vehicleid = Convert.ToInt32((GridStopName.SelectedRow.FindControl("hdnvehicleid") as HiddenField).Value);
                UserUPICKUPNB._branchid = Convert.ToInt32(ddlBranch.SelectedValue);
                UserUPICKUPNB._IsClose = Convert.ToInt32((GridStopName.SelectedRow.FindControl("hdnisclose") as HiddenField).Value);
                UserUPICKUPNB._StopId = Convert.ToInt32((GridStopName.SelectedRow.FindControl("hdnstopid") as HiddenField).Value);
                UserUPICKUPNB._Dailyrunstopid = Convert.ToInt64((GridStopName.SelectedRow.FindControl("hdndailyrunstopid") as HiddenField).Value);
                UserUPICKUPNB._RunDate = Convert.ToDateTime((GridStopName.SelectedRow.FindControl("hdnrundate") as HiddenField).Value);
                UserUPICKUPNB._Selectionchanged = true;
                UserUPICKUPNB._subcustcode = subcustcode;
                UserUPICKUPNB._subcustcodeId = Convert.ToInt32(subcustcodeid);
                UserUPICKUPNB._ClientCode = ClientCode;
                UserUPICKUPNB._Stopclientcodeid = Convert.ToInt32(stopclientcodeid);
                //UserUPICKUPNB._kmpermin = kmpermin;
                UserUPICKUPNB._btnCheque = false;
                UserUPICKUPNB._Dailyrunid = (GridStopName.SelectedRow.FindControl("hdndailyrunid") as HiddenField).Value;
                GetRouteSheetAllInfo(dailyrunid);
                (UserUPICKUPNB.FindControl("btnSIgnature") as Button).Visible = false;

                // arrivaltime and date 
                DateTime arrivaldt;
                if (DateTime.TryParse(arrivaldate.ToString(), out arrivaldt))
                {
                    UserUPICKUPNB._Arrivaldate = Convert.ToDateTime((GridStopName.SelectedRow.FindControl("hdnarrivaltime") as HiddenField).Value == "" ? (GridStopName.SelectedRow.FindControl("hdnrundate") as HiddenField).Value : (GridStopName.SelectedRow.FindControl("hdnarrivaltime") as HiddenField).Value);//Convert.ToDateTime((GridStopName.SelectedRow.FindControl("hdnarrivaltime") as HiddenField).Value);// Convert.ToDateTime(arrivaldt);
                    (UserHeaderdetails.FindControl("txtArrivalTime") as TextBox).Text = Convert.ToDateTime(arrivaldt).ToString("dd/MM/yyyy");
                }
                UserUPICKUPNB._Arrivaltime = Convert.ToDateTime((GridStopName.SelectedRow.FindControl("hdnarrivaltime") as HiddenField).Value == "" ? (GridStopName.SelectedRow.FindControl("hdnrundate") as HiddenField).Value : (GridStopName.SelectedRow.FindControl("hdnarrivaltime") as HiddenField).Value);//Convert.ToDateTime((GridStopName.SelectedRow.FindControl("hdnarrivaltime") as HiddenField).Value);// Convert.ToDateTime(arrivaltime);
                (UserHeaderdetails.FindControl("txtArrivalhoursecond") as TextBox).Text = Convert.ToDateTime(arrivaltime).Hour + ":" + Convert.ToDateTime(arrivaltime).Minute; // Convert.ToDateTime(arrivaltime).ToShortTimeString();
                // departure date and time 
                DateTime departuredt;
                if (DateTime.TryParse(departuredate.ToString(), out departuredt))
                {
                    (UserHeaderdetails.FindControl("txtDepartureTime") as TextBox).Text = Convert.ToDateTime(departuredt).ToString("dd/MM/yyyy");
                    (UserHeaderdetails.FindControl("txtDeparturehoursecond") as TextBox).Text = Convert.ToDateTime(departuretime).Hour + ":" + Convert.ToDateTime(departuretime).Minute; //Convert.ToDateTime(departuretime).ToShortTimeString();
                }
                else
                {
                    (UserHeaderdetails.FindControl("txtDepartureTime") as TextBox).Text = Convert.ToDateTime(arrivaldt).ToString("dd/MM/yyyy");// "01/01/0001";
                    (UserHeaderdetails.FindControl("txtDeparturehoursecond") as TextBox).Text = "00:00";
                }

                // (UserHeaderdetails.FindControl("txtKm") as TextBox).Text = (km == "" ? "0" : km);
                GetServiceType(Convert.ToInt32(srvicetypeid));

                //UserHeaderdetails._ArrivalTime = Convert.ToDateTime(arrivaltime).ToShortDateString() ;
                // string message = "Row Index: " + index + "\\nName: " + stopname + "\\nClientCodeid: " + ClientCodeid + "\\nClientCode: " + ClientCode + "\\nsubcustcode" + subcustcode;
                //ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('" + message + "');", true);

                SetControlDisable(StopTypeID, srvicetypeid);






                if (AddEdit == "Edit")
                {
                    (UserUPICKUPNB.FindControl("btnMove") as Button).Visible = true;
                    //18052016 rdbPickupType.Enabled = false;
                    if (StopTypeID + "" == "7" && (srvicetypeid + "" == "16" || srvicetypeid + "" == "62"))
                    {
                        if (!string.IsNullOrEmpty(hdnburialaccountid))
                        {
                            (UserUPICKUPNB.FindControl("ddlBankAccno") as DropDownList).SelectedValue = hdnburialaccountid;
                        }
                        if (!string.IsNullOrEmpty(hdnburialbankbranchid) && !string.IsNullOrEmpty(hdnburialaccountid))
                        {
                            objCDP = null;
                            objCDP = new CDPService();
                            DataTable dtbankbranch = objCDP.GetBurialbankbrinksbranchdetail(Convert.ToInt32(ddlBranch.SelectedValue), Convert.ToInt32(hdnburialaccountid));

                            (UserUPICKUPNB.FindControl("ddlDepositbankbranch") as DropDownList).DataSource = dtbankbranch;
                            (UserUPICKUPNB.FindControl("ddlDepositbankbranch") as DropDownList).DataTextField = "location";
                            (UserUPICKUPNB.FindControl("ddlDepositbankbranch") as DropDownList).DataValueField = "burialbankbranchid";
                            (UserUPICKUPNB.FindControl("ddlDepositbankbranch") as DropDownList).DataBind();
                            (UserUPICKUPNB.FindControl("ddlDepositbankbranch") as DropDownList).Items.Insert(0, new ListItem("--Select--", "0"));
                            //(UserUPICKUPNB.FindControl("ddlDepositbankbranch") as DropDownList).SelectedIndex = 0;

                            (UserUPICKUPNB.FindControl("ddlDepositbankbranch") as DropDownList).SelectedValue = hdnburialbankbranchid;
                        }
                    }

                    (UserUPICKUPNB.FindControl("btnAddNewDepositSlipNo") as Button).Enabled = true;
                    (UserUPICKUPNB.FindControl("btnAddnewSeal") as Button).Enabled = true;
                    if (cdpsealid != "")
                    {


                        UserUPICKUPNB._Sealid = Convert.ToInt32(cdpsealid);
                        DataSet GetPickupDs_P = objCDP.GetPickupDetails(Convert.ToInt64(dailyrunstopid), Convert.ToInt32(stopclientcodeid), Convert.ToInt32(subcustcodeid));
                        divDepoSLip.Visible = true;
                        if (GetPickupDs_P.Tables[0].Rows.Count > 0)
                        {

                            GridPickupDetails.DataSource = GetPickupDs_P;
                            GridPickupDetails.DataBind();
                        }

                        //(UserHeaderdetails.FindControl("txtArrivalTime") as TextBox).Enabled = false;
                        //(UserHeaderdetails.FindControl("txtArrivalhoursecond") as TextBox).Enabled = false;
                        //(UserHeaderdetails.FindControl("txtDepartureTime") as TextBox).Enabled = false;
                        //(UserHeaderdetails.FindControl("txtDeparturehoursecond") as TextBox).Enabled = false;
                        //(UserHeaderdetails.FindControl("txtKm") as TextBox).Enabled = false;
                        //(UserHeaderdetails.FindControl("txtLibilityAmount") as TextBox).Enabled = false;



                        DataSet Dspickupdetails = objCDP.GetPickupSealDetail_CDP(Convert.ToInt32(cdpsealid));

                        SetValue(Dspickupdetails);
                    }
                    else
                    {

                        ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('Record not yet Synced,Please try after some time.')", true);

                    }

                }
            }
            else if (rdbPickupType.SelectedItem.Value == "NOP")
            {

                GridRouteSheetInfoAll.DataSource = null;
                GridRouteSheetInfoAll.DataBind();
                DivRouteSheetInfo.Visible = false;

                GridPickupDetails.DataSource = null;
                GridPickupDetails.DataBind();

                divDepoSLip.Visible = false;
                // (UserNoPickup.FindControl("ddlServiceType_NoPickup") as DropDownList).Enabled = true;
                if (AddEdit == "Edit")
                {

                    //18052016 rdbPickupType.Enabled = false;
                    GetRejectedReason();
                    GetNoPickupData();

                    //objCDP = new CDPService();
                    //DataSet GetPickupDs = objCDP.GetPickupDetails(Convert.ToInt64(dailyrunstopid), Convert.ToInt32(stopclientcodeid), Convert.ToInt32(subcustcodeid));
                    //if (GetPickupDs.Tables[0].Rows.Count > 0)
                    //{
                    //    (UserNoPickup.FindControl("ddlReasonType") as DropDownList).SelectedValue = GetPickupDs.Tables[0].Rows[0]["reasonid"].ToString();
                    //    (UserNoPickup.FindControl("ddlServiceType_NoPickup") as DropDownList).SelectedValue = GetPickupDs.Tables[0].Rows[0]["serviceid"].ToString();
                    //    (UserNoPickup.FindControl("txtRemarks_NoPickup") as TextBox).Text = GetPickupDs.Tables[0].Rows[0]["remarks"].ToString();
                    //}

                }
            }
            else if (rdbPickupType.SelectedItem.Value == "NillP")
            {

                GridPickupDetails.DataSource = null;
                GridPickupDetails.DataBind();
                GridPickUpDetailsCDP_Blank();
                GetRouteSheetAllInfo(dailyrunid);
                if (AddEdit == "Edit")
                {
                    //18052016 rdbPickupType.Enabled = false;
                    NillGetRejectedReason();
                    //18072016 GetRejectedReason();
                    GetNillPickupData();
                    GetServiceType(Convert.ToInt32(srvicetypeid));

                    DataSet GetPickupDs = objCDP.GetPickupDetails(Convert.ToInt64(dailyrunstopid), Convert.ToInt32(stopclientcodeid), Convert.ToInt32(subcustcodeid));
                    if (GetPickupDs.Tables[0].Rows.Count > 0)
                    {
                        (UserNillPickup.FindControl("txtDepSipNo_NillPickup") as TextBox).Text = GetPickupDs.Tables[0].Rows[0]["depslipno"].ToString();
                        (UserNillPickup.FindControl("txtScratchNo_NillPickup") as TextBox).Text = GetPickupDs.Tables[0].Rows[0]["scratchcardno"].ToString();
                        (UserNillPickup.FindControl("txtChallanNo_NillPickup") as TextBox).Text = GetPickupDs.Tables[0].Rows[0]["challan number"].ToString();
                        (UserNillPickup.FindControl("txtSealNo_NillPickup") as TextBox).Text = GetPickupDs.Tables[0].Rows[0]["header_sealno"].ToString();
                        (UserNillPickup.FindControl("ddl_Reason_NillPickup") as DropDownList).SelectedValue = GetPickupDs.Tables[0].Rows[0]["reasonid"].ToString();
                        (UserNillPickup.FindControl("txtRemarks_NillPickup") as TextBox).Text = GetPickupDs.Tables[0].Rows[0]["remarks"].ToString();
                        (UserNillPickup.FindControl("txtUniqueCode_NillPickUp") as TextBox).Text = GetPickupDs.Tables[0].Rows[0]["uniquecode"].ToString();
                    }
                    else
                    {

                        ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('Record not yet Synced,Please try after some time.')", true);

                    }
                }
            }
            else if (rdbPickupType.SelectedItem.Value == "CP")
            {

            }
            if (StopTypeID == 7 && _AddEdit == "Edit")
            {

                objCDP = new CDPService();
                int resEOD = objCDP.CountBurialDayEnd_Branch(Convert.ToInt32(ddlBranch.SelectedValue), Convert.ToDateTime(objCommon.GetUSFormatDate(txtDtPickup.Text)));
                if (resEOD > 0)
                {
                    (UserUPICKUPNB.FindControl("btnSave_NB") as Button).Enabled = false;
                    (UserUPICKUPNB.FindControl("BtnBurialSave") as Button).Enabled = false;
                    (UserUPICKUPNB.FindControl("btnViewDiscr") as Button).Enabled = false;
                    ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('Day End Process Completed !!');", true);
                }
                else
                {
                    // (UserUPICKUPNB.FindControl("btnSave_NB") as Button).Enabled = true;
                    // (UserUPICKUPNB.FindControl("BtnBurialSave") as Button).Enabled = true;
                    // (UserUPICKUPNB.FindControl("btnViewDiscr") as Button).Enabled = true;
                }
            }
        
    }

    private void FillAccountNo()
    {
        try
        {
            objCDP = null;
            objCDP = new CDPService();
            DataTable dtAccno = objCDP.GetBurialAccountNo();

            (UserUPICKUPNB.FindControl("ddlBankAccno") as DropDownList).DataSource = dtAccno;
            (UserUPICKUPNB.FindControl("ddlBankAccno") as DropDownList).DataTextField = "accountnumber";
            (UserUPICKUPNB.FindControl("ddlBankAccno") as DropDownList).DataValueField = "burialaccountid";
            (UserUPICKUPNB.FindControl("ddlBankAccno") as DropDownList).DataBind();
            (UserUPICKUPNB.FindControl("ddlBankAccno") as DropDownList).Items.Insert(0, new ListItem("--Select--", "0"));
            (UserUPICKUPNB.FindControl("ddlBankAccno") as DropDownList).SelectedIndex = 0;

            DataTable dtbankbranch = new DataTable();
            (UserUPICKUPNB.FindControl("ddlDepositbankbranch") as DropDownList).DataSource = dtbankbranch;
            (UserUPICKUPNB.FindControl("ddlDepositbankbranch") as DropDownList).DataTextField = "location";
            (UserUPICKUPNB.FindControl("ddlDepositbankbranch") as DropDownList).DataValueField = "burialbankbranchid";
            (UserUPICKUPNB.FindControl("ddlDepositbankbranch") as DropDownList).DataBind();
            (UserUPICKUPNB.FindControl("ddlDepositbankbranch") as DropDownList).Items.Insert(0, new ListItem("--Select--", "0"));
            (UserUPICKUPNB.FindControl("ddlDepositbankbranch") as DropDownList).SelectedIndex = 0;

             dtAccno.Dispose();
        }
        catch
        {

        }
        finally
        {
            objCDP = null;
            
        }

    }

    private void SetControlDisable(int StopTypeID, string srvicetypeid)
    {
        if (StopTypeID == 7 && (srvicetypeid == "16" || srvicetypeid == "62"))
        {

            (UserUPICKUPNB.FindControl("txtThousandRupee") as TextBox).Attributes.Add("readonly", "readonly");
            (UserUPICKUPNB.FindControl("txtFiveHundredRupee") as TextBox).Attributes.Add("readonly", "readonly");
            (UserUPICKUPNB.FindControl("txtHundredRupee") as TextBox).Attributes.Add("readonly", "readonly");
            (UserUPICKUPNB.FindControl("txtFiftyRupee") as TextBox).Attributes.Add("readonly", "readonly");
            (UserUPICKUPNB.FindControl("txtTwentyRupee") as TextBox).Attributes.Add("readonly", "readonly");
            (UserUPICKUPNB.FindControl("txtTenRupee") as TextBox).Attributes.Add("readonly", "readonly");
            (UserUPICKUPNB.FindControl("txtFiveRupee") as TextBox).Attributes.Add("readonly", "readonly");
            (UserUPICKUPNB.FindControl("txtTwoRupee") as TextBox).Attributes.Add("readonly", "readonly");
            (UserUPICKUPNB.FindControl("txtOneRupee") as TextBox).Attributes.Add("readonly", "readonly");

            (UserUPICKUPNB.FindControl("txt10Coin") as TextBox).Attributes.Add("readonly", "readonly");
            (UserUPICKUPNB.FindControl("txt5Coin") as TextBox).Attributes.Add("readonly", "readonly");
            (UserUPICKUPNB.FindControl("txt2Coin") as TextBox).Attributes.Add("readonly", "readonly");
            (UserUPICKUPNB.FindControl("txt1Coin") as TextBox).Attributes.Add("readonly", "readonly");
            (UserUPICKUPNB.FindControl("txt50paisa") as TextBox).Attributes.Add("readonly", "readonly");
            (UserUPICKUPNB.FindControl("txt25paisa") as TextBox).Attributes.Add("readonly", "readonly");
            (UserUPICKUPNB.FindControl("txt20paisa") as TextBox).Attributes.Add("readonly", "readonly");
            (UserUPICKUPNB.FindControl("txt10paisa") as TextBox).Attributes.Add("readonly", "readonly");
            (UserUPICKUPNB.FindControl("txt5paisa") as TextBox).Attributes.Add("readonly", "readonly");
            (UserUPICKUPNB.FindControl("txt1Paisa") as TextBox).Attributes.Add("readonly", "readonly");
        }
        else
        {
            (UserUPICKUPNB.FindControl("txtThousandRupee") as TextBox).Attributes.Remove("readonly");
            (UserUPICKUPNB.FindControl("txtFiveHundredRupee") as TextBox).Attributes.Remove("readonly");
            (UserUPICKUPNB.FindControl("txtHundredRupee") as TextBox).Attributes.Remove("readonly");
            (UserUPICKUPNB.FindControl("txtFiftyRupee") as TextBox).Attributes.Remove("readonly");
            (UserUPICKUPNB.FindControl("txtTwentyRupee") as TextBox).Attributes.Remove("readonly");
            (UserUPICKUPNB.FindControl("txtTenRupee") as TextBox).Attributes.Remove("readonly");
            (UserUPICKUPNB.FindControl("txtFiveRupee") as TextBox).Attributes.Remove("readonly");
            (UserUPICKUPNB.FindControl("txtTwoRupee") as TextBox).Attributes.Remove("readonly");
            (UserUPICKUPNB.FindControl("txtOneRupee") as TextBox).Attributes.Remove("readonly");

            (UserUPICKUPNB.FindControl("txt10Coin") as TextBox).Attributes.Remove("readonly");
            (UserUPICKUPNB.FindControl("txt5Coin") as TextBox).Attributes.Remove("readonly");
            (UserUPICKUPNB.FindControl("txt2Coin") as TextBox).Attributes.Remove("readonly");
            (UserUPICKUPNB.FindControl("txt1Coin") as TextBox).Attributes.Remove("readonly");
            (UserUPICKUPNB.FindControl("txt50paisa") as TextBox).Attributes.Remove("readonly");
            (UserUPICKUPNB.FindControl("txt25paisa") as TextBox).Attributes.Remove("readonly");
            (UserUPICKUPNB.FindControl("txt20paisa") as TextBox).Attributes.Remove("readonly");
            (UserUPICKUPNB.FindControl("txt10paisa") as TextBox).Attributes.Remove("readonly");
            (UserUPICKUPNB.FindControl("txt5paisa") as TextBox).Attributes.Remove("readonly");
            (UserUPICKUPNB.FindControl("txt1Paisa") as TextBox).Attributes.Remove("readonly");
        }
    }


    private void ControlVisibility(string srvicetypeid)
    {
        (UserUPICKUPNB.FindControl("RDB_ByDenom_ByAmt") as RadioButtonList).Enabled = true;
        if ((srvicetypeid == "16" || srvicetypeid == "62"))  // deposit // delivery
        {
            (UserUPICKUPNB.FindControl("RDB_ByDenom_ByAmt") as RadioButtonList).SelectedIndex = 1;
            (UserUPICKUPNB.FindControl("RDB_ByDenom_ByAmt") as RadioButtonList).Visible = true;
            (UserUPICKUPNB.FindControl("trSealNo") as HtmlTableRow).Visible = false;
            (UserUPICKUPNB.FindControl("trSealNoData") as HtmlTableRow).Visible = false;
            (UserUPICKUPNB.FindControl("TableDenomination") as HtmlTable).Visible = false;
            (UserUPICKUPNB.FindControl("btnAddnewSeal") as Button).Visible = false;
            (UserUPICKUPNB.FindControl("BtnUploadImage") as Button).Visible = false;
            if ((UserUPICKUPNB.FindControl("RDB_ByDenom_ByAmt") as RadioButtonList).SelectedItem.Value == "0")
            {
                (UserUPICKUPNB.FindControl("btnDiscrPickups") as Button).Visible = true;
                (UserUPICKUPNB.FindControl("btnPendingPickups") as Button).Visible = true;
            
            }
            else
            {
                (UserUPICKUPNB.FindControl("btnDiscrPickups") as Button).Visible = false;
                (UserUPICKUPNB.FindControl("btnPendingPickups") as Button).Visible = false;
                (UserUPICKUPNB.FindControl("BankAccDetails") as HtmlTableRow).Visible = false;
            }
          
            (UserUPICKUPNB.FindControl("btnSave_NB") as Button).Visible = false;
            (UserUPICKUPNB.FindControl("BtnBurialSave") as Button).Visible = false;

            //(UserUPICKUPNB.FindControl("btnSave_NB") as Button).Visible = false;

            (UserUPICKUPNB.FindControl("btnAddDiscr") as Button).Visible = false;
            (UserUPICKUPNB.FindControl("btnAddNewDepositSlipNo") as Button).Visible = false;
            (UserUPICKUPNB.FindControl("btnByAmt") as Button).Visible = true;

        }
        else  // pickup
        {

            (UserUPICKUPNB.FindControl("RDB_ByDenom_ByAmt") as RadioButtonList).SelectedIndex = 0;
            (UserUPICKUPNB.FindControl("RDB_ByDenom_ByAmt") as RadioButtonList).Visible = false;
            (UserUPICKUPNB.FindControl("trSealNo") as HtmlTableRow).Visible = true;
            (UserUPICKUPNB.FindControl("trSealNoData") as HtmlTableRow).Visible = true;
            (UserUPICKUPNB.FindControl("TableDenomination") as HtmlTable).Visible = true;
            (UserUPICKUPNB.FindControl("btnAddnewSeal") as Button).Visible = true; 
            (UserUPICKUPNB.FindControl("BtnUploadImage") as Button).Visible = true;
            if (StopTypeID == 7)
            {
                (UserUPICKUPNB.FindControl("btnSave_NB") as Button).Visible = false;
                (UserUPICKUPNB.FindControl("BtnBurialSave") as Button).Visible = true;

            }
            else
            {
                (UserUPICKUPNB.FindControl("btnSave_NB") as Button).Visible = true;
                (UserUPICKUPNB.FindControl("BtnBurialSave") as Button).Visible = false;

            }
            //(UserUPICKUPNB.FindControl("btnSave_NB") as Button).Visible = true;

            (UserUPICKUPNB.FindControl("btnAddDiscr") as Button).Visible = true;
            (UserUPICKUPNB.FindControl("btnAddNewDepositSlipNo") as Button).Visible = true;
            (UserUPICKUPNB.FindControl("btnByAmt") as Button).Visible = false;

        }
    }

    private void GetRouteSheetAllInfo(string dailyrunid)
    {
        objCDP = new CDPService();
        DivRouteSheetInfo.Width = "100%";
        DivRouteSheetInfo.Visible = true;
        if (!string.IsNullOrEmpty(dailyrunid))
        {


            DataSet RouteSheetDS = objCDP.GetRouteSheetAllInfo(dailyrunid);
            if (RouteSheetDS.Tables[0].Rows.Count > 0)
            {

                GridRouteSheetInfoAll.DataSource = RouteSheetDS;
                GridRouteSheetInfoAll.DataBind();
            }
        }
        else
        {

            DataTable dTable = new DataTable();

            dTable.Columns.Add("atmnumber");
            dTable.Columns.Add("arrivaltime");
            dTable.Columns.Add("departuretime");
            dTable.Columns.Add("km");
            dTable.Rows.Add(dTable.NewRow());
            GridRouteSheetInfoAll.DataSource = dTable;
            GridRouteSheetInfoAll.DataBind();

            int columncount = GridRouteSheetInfoAll.Rows[0].Cells.Count;
            GridRouteSheetInfoAll.Rows[0].Cells.Clear();
            GridRouteSheetInfoAll.Rows[0].Cells.Add(new TableCell());
            GridRouteSheetInfoAll.Rows[0].Cells[0].ColumnSpan = columncount;
            GridRouteSheetInfoAll.Rows[0].Cells[0].Text = "No Records Found";
        }
        objCDP = null;

    }

    private void GetServiceType(int srvicetypeid)
    {
        objCDP = new CDPService();
        SqlDataReader drServiceType = objCDP.GetServicetype(Convert.ToInt32(srvicetypeid));

        (UserHeaderdetails.FindControl("ddlServiceType_Header") as DropDownList).DataTextField = "servicetype";
        (UserHeaderdetails.FindControl("ddlServiceType_Header") as DropDownList).DataValueField = "servicetypeid";
        (UserHeaderdetails.FindControl("ddlServiceType_Header") as DropDownList).DataSource = drServiceType;
        (UserHeaderdetails.FindControl("ddlServiceType_Header") as DropDownList).DataBind();
        (UserHeaderdetails.FindControl("ddlServiceType_Header") as DropDownList).SelectedValue = srvicetypeid.ToString();
        drServiceType.Close();
    }
    protected void GridRouteSheetInfoAll_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes.Add("Style", "cursor:pointer");
            e.Row.Attributes.Add("onmouseover", "this.originalstyle=this.style.backgroundColor;this.style.backgroundColor='#a2c1c1'");
            e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor=this.originalstyle");
        }

    }
    protected void GridPickupDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(GridPickupDetails, "Select$" + e.Row.RowIndex);
            e.Row.Attributes.Add("Style", "cursor:pointer");
            e.Row.Attributes.Add("onmouseover", "this.originalstyle=this.style.backgroundColor;this.style.backgroundColor='#a2c1c1'");
            e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor=this.originalstyle");
        }
    }
    protected void GridPickupDetails_SelectedIndexChanged(object sender, EventArgs e)
    {
        TextReadandClear();
        string cdpsealid = (GridPickupDetails.SelectedRow.FindControl("LblCdpidSealId") as Label).Text;
        (UserHeaderdetails.FindControl("txtArrivalTime") as TextBox).Enabled = true;
        (UserHeaderdetails.FindControl("txtArrivalhoursecond") as TextBox).Enabled = true;
        (UserHeaderdetails.FindControl("txtDepartureTime") as TextBox).Enabled = true;
        (UserHeaderdetails.FindControl("txtDeparturehoursecond") as TextBox).Enabled = true;
        (UserHeaderdetails.FindControl("txtKm") as TextBox).Enabled = true;
        (UserHeaderdetails.FindControl("txtLibilityAmount") as TextBox).Enabled = true;
        update = "Edit";
        int index = GridPickupDetails.SelectedRow.RowIndex;
        if (index >= 0 && GridPickupDetails.SelectedRow.Cells[0].Text != "No Records Found")
        {

            UserUPICKUPNB._DisFlag_Pickupdetails = true;
            objCDP = new CDPService();
            DataSet Dspickupdetails = objCDP.GetPickupSealDetail_CDP(Convert.ToInt32(cdpsealid));
            if (Dspickupdetails.Tables[0].Rows.Count > 0)
            {
                UserUPICKUPNB._subcustcode = _Sub_Cust_Code;
                UserUPICKUPNB._subcustcodeId = Convert.ToInt32(_SubCustCode_ID);
                UserUPICKUPNB._ClientCode = _ClientCode;
                UserUPICKUPNB._Stopclientcodeid = Convert.ToInt32(_StopClientCode_ID);
                (UserUPICKUPNB.FindControl("ddlClientCode") as Label).Text = _ClientCode;

                UserUPICKUPNB._Sealid = Convert.ToInt32(cdpsealid);
                UserUPICKUPNB._CDPID = Dspickupdetails.Tables[0].Rows[0]["cdpid"].ToString();
                SetValue(Dspickupdetails);
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, GetType(), "alert", "alert('No Record Found');", true); 
            }
           

        }
        else
        {
            GridPickUpDetailsCDP_Blank();
           
        }
    }

    public void SetValue(DataSet Dspickupdetails)
    {
        ByDenoAmt = Dspickupdetails.Tables[0].Rows[0]["ByDenoAmt"].ToString();
        //(UserUPICKUPNB.FindControl("RDB_ByDenom_ByAmt") as RadioButtonList).Enabled = false;
        (UserUPICKUPNB.FindControl("btnSIgnature") as Button).Visible = true;
        if (ByDenoAmt == "Amt")
        {
            (UserUPICKUPNB.FindControl("RDB_ByDenom_ByAmt") as RadioButtonList).SelectedIndex = 1;
            (UserUPICKUPNB.FindControl("trSealNo") as HtmlTableRow).Visible = false;
            (UserUPICKUPNB.FindControl("trSealNoData") as HtmlTableRow).Visible = false;
            (UserUPICKUPNB.FindControl("TableDenomination") as HtmlTable).Visible = false;
            (UserUPICKUPNB.FindControl("btnAddnewSeal") as Button).Visible = false;
            (UserUPICKUPNB.FindControl("BtnUploadImage") as Button).Visible = false;
            // (UserUPICKUPNB.FindControl("btnSave_NB") as Button).Visible = false;

            (UserUPICKUPNB.FindControl("btnSave_NB") as Button).Visible = false;
            (UserUPICKUPNB.FindControl("BtnBurialSave") as Button).Visible = false;

            (UserUPICKUPNB.FindControl("btnAddDiscr") as Button).Visible = false;
            (UserUPICKUPNB.FindControl("btnAddNewDepositSlipNo") as Button).Visible = false;
            (UserUPICKUPNB.FindControl("btnByAmt") as Button).Visible = true;

        }
        else
        {
            (UserUPICKUPNB.FindControl("RDB_ByDenom_ByAmt") as RadioButtonList).SelectedIndex = 0;
            (UserUPICKUPNB.FindControl("RDB_ByDenom_ByAmt") as RadioButtonList).Visible = false;
            (UserUPICKUPNB.FindControl("trSealNo") as HtmlTableRow).Visible = true;
            (UserUPICKUPNB.FindControl("trSealNoData") as HtmlTableRow).Visible = true;
            (UserUPICKUPNB.FindControl("TableDenomination") as HtmlTable).Visible = true;
            (UserUPICKUPNB.FindControl("btnAddnewSeal") as Button).Visible = true;
            (UserUPICKUPNB.FindControl("BtnUploadImage") as Button).Visible = true;
            if (StopTypeID == 7)
            {
                (UserUPICKUPNB.FindControl("btnSave_NB") as Button).Visible = false;
                (UserUPICKUPNB.FindControl("BtnBurialSave") as Button).Visible = true;

            }
            else
            {
                (UserUPICKUPNB.FindControl("btnSave_NB") as Button).Visible = true;
                (UserUPICKUPNB.FindControl("BtnBurialSave") as Button).Visible = false;

            }
            //   (UserUPICKUPNB.FindControl("btnSave_NB") as Button).Visible = true;

            (UserUPICKUPNB.FindControl("btnAddDiscr") as Button).Visible = true;
            (UserUPICKUPNB.FindControl("btnAddNewDepositSlipNo") as Button).Visible = true;
            (UserUPICKUPNB.FindControl("btnByAmt") as Button).Visible = false;

        }
        (UserUPICKUPNB.FindControl("txtDepSlipNo_PickupNB") as TextBox).Text = Dspickupdetails.Tables[0].Rows[0]["depslipno"].ToString();
        (UserUPICKUPNB.FindControl("txtScratchCardNo_Pickup") as TextBox).Text = Dspickupdetails.Tables[0].Rows[0]["scratchcardno"].ToString();
        (UserUPICKUPNB.FindControl("Challan_SRno_PickupNB") as TextBox).Text = Dspickupdetails.Tables[0].Rows[0]["ChallanNumber"].ToString();
        (UserUPICKUPNB.FindControl("txtUniqueCode_pickupNB") as TextBox).Text = Dspickupdetails.Tables[0].Rows[0]["UniqueCode"].ToString();
        (UserUPICKUPNB.FindControl("txtRemarks_PickupNB") as TextBox).Text = Dspickupdetails.Tables[0].Rows[0]["remarks"].ToString();
        (UserUPICKUPNB.FindControl("txtSealno_PickupNB") as TextBox).Text = Dspickupdetails.Tables[0].Rows[0]["sealno"].ToString();

        Control UserDeno = UserUPICKUPNB;

        decimal picupamount = Convert.ToDecimal(Dspickupdetails.Tables[0].Rows[0]["DetailPickupAmount"]);
        (UserDeno.FindControl("DepositTotalAmount") as TextBox).Text = picupamount.ToString("0.00");
        // note

        string txt1000R = (UserDeno.FindControl("txtThousandRupee") as TextBox).Text = Dspickupdetails.Tables[0].Rows[0]["Detail1000_Note"].ToString();
        string txt500R = (UserDeno.FindControl("txtFiveHundredRupee") as TextBox).Text = Dspickupdetails.Tables[0].Rows[0]["Detail500_Note"].ToString();
        string txt100R = (UserDeno.FindControl("txtHundredRupee") as TextBox).Text = Dspickupdetails.Tables[0].Rows[0]["Detail100_Note"].ToString();
        string txt50R = (UserDeno.FindControl("txtFiftyRupee") as TextBox).Text = Dspickupdetails.Tables[0].Rows[0]["Detail50_Note"].ToString();
        string txt20R = (UserDeno.FindControl("txtTwentyRupee") as TextBox).Text = Dspickupdetails.Tables[0].Rows[0]["Detail20_Note"].ToString();
        string txt10R = (UserDeno.FindControl("txtTenRupee") as TextBox).Text = Dspickupdetails.Tables[0].Rows[0]["Detail10_Note"].ToString();
        string txt5R = (UserDeno.FindControl("txtFiveRupee") as TextBox).Text = Dspickupdetails.Tables[0].Rows[0]["Detail5_Note"].ToString();
        string txt2R = (UserDeno.FindControl("txtTwoRupee") as TextBox).Text = Dspickupdetails.Tables[0].Rows[0]["Detail2_Note"].ToString();
        string txt1R = (UserDeno.FindControl("txtOneRupee") as TextBox).Text = Dspickupdetails.Tables[0].Rows[0]["Detail1_Note"].ToString();

        // total number of note
        string totnote = (UserDeno.FindControl("txtTotalNotes") as TextBox).Text = (Convert.ToInt32(txt1000R) + Convert.ToInt32(txt500R) + Convert.ToInt32(txt100R) +
                                                                   Convert.ToInt32(txt50R) + Convert.ToInt32(txt20R) + Convert.ToInt32(txt10R) +
                                                                   Convert.ToInt32(txt5R) + Convert.ToInt32(txt2R) + Convert.ToInt32(txt1R)).ToString();




        // physical Note 
        string txt1000R_P = (UserDeno.FindControl("txtThousandRupee_P") as TextBox).Text = Dspickupdetails.Tables[0].Rows[0]["Detail1000_Note_Phy"].ToString();
        string txt500R_P = (UserDeno.FindControl("txtFiveHundredRupee_P") as TextBox).Text = Dspickupdetails.Tables[0].Rows[0]["Detail500_Note_Phy"].ToString();
        string txt100R_P = (UserDeno.FindControl("txtHundredRupee_P") as TextBox).Text = Dspickupdetails.Tables[0].Rows[0]["Detail100_Note_Phy"].ToString();
        string txt50R_P = (UserDeno.FindControl("txtFiftyRupee_P") as TextBox).Text = Dspickupdetails.Tables[0].Rows[0]["Detail50_Note_Phy"].ToString();
        string txt20R_P = (UserDeno.FindControl("txtTwentyRupee_P") as TextBox).Text = Dspickupdetails.Tables[0].Rows[0]["Detail20_Note_Phy"].ToString();
        string txt10R_P = (UserDeno.FindControl("txtTenRupee_P") as TextBox).Text = Dspickupdetails.Tables[0].Rows[0]["Detail10_Note_Phy"].ToString();
        string txt5R_P = (UserDeno.FindControl("txtFiveRupee_P") as TextBox).Text = Dspickupdetails.Tables[0].Rows[0]["Detail5_Note_Phy"].ToString();
        string txt2R_P = (UserDeno.FindControl("txtTwoRupee_P") as TextBox).Text = Dspickupdetails.Tables[0].Rows[0]["Detail2_Note_Phy"].ToString();
        string txt1R_P = (UserDeno.FindControl("txtOneRupee_P") as TextBox).Text = Dspickupdetails.Tables[0].Rows[0]["Detail1_Note_Phy"].ToString();

        // total number of Physical note
        (UserDeno.FindControl("txtTotalNotes_P") as TextBox).Text = (Convert.ToInt32(txt1000R_P) + Convert.ToInt32(txt500R_P) + Convert.ToInt32(txt100R_P) +
                                                                Convert.ToInt32(txt50R_P) + Convert.ToInt32(txt20R_P) + Convert.ToInt32(txt10R_P) +
                                                                Convert.ToInt32(txt5R_P) + Convert.ToInt32(txt2R_P) + Convert.ToInt32(txt1R_P)).ToString();

        // Total Physical Note Amount
        string phy_tot_note_amt = (UserDeno.FindControl("txtTotalNoteAmt_P") as TextBox).Text = (Convert.ToInt32(txt1000R_P) * 1000 + Convert.ToInt32(txt500R_P) * 500 + Convert.ToInt32(txt100R_P) * 100 +
                                                                Convert.ToInt32(txt50R_P) * 50 + Convert.ToInt32(txt20R_P) * 20 + Convert.ToInt32(txt10R_P) * 10 +
                                                                Convert.ToInt32(txt5R_P) * 5 + Convert.ToInt32(txt2R_P) * 2 + Convert.ToInt32(txt1R_P) * 1).ToString();



        // coins
        string txt10C = (UserDeno.FindControl("txt10Coin") as TextBox).Text = Dspickupdetails.Tables[0].Rows[0]["Detail10_Coin"].ToString();
        string txt5C = (UserDeno.FindControl("txt5Coin") as TextBox).Text = Dspickupdetails.Tables[0].Rows[0]["Detail5_Coin"].ToString();
        string txt2C = (UserDeno.FindControl("txt2Coin") as TextBox).Text = Dspickupdetails.Tables[0].Rows[0]["Detail2_Coin"].ToString();
        string txt1C = (UserDeno.FindControl("txt1Coin") as TextBox).Text = Dspickupdetails.Tables[0].Rows[0]["Detail1_Coin"].ToString();
        string txt50Paisa = (UserDeno.FindControl("txt50paisa") as TextBox).Text = Dspickupdetails.Tables[0].Rows[0]["Detail050_Coin"].ToString();
        string txt25paisa = (UserDeno.FindControl("txt25paisa") as TextBox).Text = Dspickupdetails.Tables[0].Rows[0]["Detail25_Coin"].ToString();
        string txt20paisa = (UserDeno.FindControl("txt20paisa") as TextBox).Text = Dspickupdetails.Tables[0].Rows[0]["Detail020_Coin"].ToString();
        string txt10paisa = (UserDeno.FindControl("txt10paisa") as TextBox).Text = Dspickupdetails.Tables[0].Rows[0]["Detail010_Coin"].ToString();
        string txt5paisa = (UserDeno.FindControl("txt5paisa") as TextBox).Text = Dspickupdetails.Tables[0].Rows[0]["Detail005_Coin"].ToString();
        string txt1paisa = (UserDeno.FindControl("txt1Paisa") as TextBox).Text = Dspickupdetails.Tables[0].Rows[0]["Detail001_Coin"].ToString();

        // Total Number of Coins
        string totCoins = (UserDeno.FindControl("txtTotalCoins") as TextBox).Text = (Convert.ToInt32(txt10C) + Convert.ToInt32(txt5C) + Convert.ToInt32(txt2C) +
                                                                 Convert.ToInt32(txt1C) + Convert.ToInt32(txt50Paisa) + Convert.ToInt32(txt25paisa) +
                                                                 Convert.ToInt32(txt20paisa) + Convert.ToInt32(txt10paisa) + Convert.ToInt32(txt5paisa) +
                                                                 Convert.ToInt32(txt1paisa)).ToString();

        // physical Coin
        string txt10C_P = (UserDeno.FindControl("txt10Coin_P") as TextBox).Text = Dspickupdetails.Tables[0].Rows[0]["Detail10_Coin_Phy"].ToString();
        string txt5C_P = (UserDeno.FindControl("txt5Coin_P") as TextBox).Text = Dspickupdetails.Tables[0].Rows[0]["Detail5_Coin_Phy"].ToString();
        string txt2C_P = (UserDeno.FindControl("txt2Coin_P") as TextBox).Text = Dspickupdetails.Tables[0].Rows[0]["Detail2_Coin_Phy"].ToString();
        string txt1C_P = (UserDeno.FindControl("txt1Coin_P") as TextBox).Text = Dspickupdetails.Tables[0].Rows[0]["Detail1_Coin_Phy"].ToString();
        string txt50Paisa_P = (UserDeno.FindControl("txt50paisa_P") as TextBox).Text = Dspickupdetails.Tables[0].Rows[0]["Detail050_Coin_Phy"].ToString();
        string txt25paisa_P = (UserDeno.FindControl("txt25paisa_P") as TextBox).Text = Dspickupdetails.Tables[0].Rows[0]["Detail25_Coin_Phy"].ToString();
        string txt20paisa_P = (UserDeno.FindControl("txt20paisa_P") as TextBox).Text = Dspickupdetails.Tables[0].Rows[0]["Detail020_Coin_Phy"].ToString();
        string txt10paisa_P = (UserDeno.FindControl("txt10paisa_P") as TextBox).Text = Dspickupdetails.Tables[0].Rows[0]["Detail010_Coin_Phy"].ToString();
        string txt5paisa_P = (UserDeno.FindControl("txt5paisa_P") as TextBox).Text = Dspickupdetails.Tables[0].Rows[0]["Detail005_Coin_Phy"].ToString();
        string txt1paisa_P = (UserDeno.FindControl("txt1Paisa_P") as TextBox).Text = Dspickupdetails.Tables[0].Rows[0]["Detail001_Coin_Phy"].ToString();

        // Total Number of Coins in physical
        (UserDeno.FindControl("txtTotalCoins_P") as TextBox).Text = (Convert.ToInt32(txt10C_P) + Convert.ToInt32(txt5C_P) + Convert.ToInt32(txt2C_P) +
                                                                Convert.ToInt32(txt1C_P) + Convert.ToInt32(txt50Paisa_P) + Convert.ToInt32(txt25paisa_P) +
                                                                Convert.ToInt32(txt20paisa_P) + Convert.ToInt32(txt10paisa_P) + Convert.ToInt32(txt5paisa_P) +
                                                                Convert.ToInt32(txt1paisa_P)).ToString();
        // Total Physical Coins Amount
        string phy_tot_coin_amt = (UserDeno.FindControl("txtTotalCoinAmt_P") as TextBox).Text = (Convert.ToInt32(txt10C_P) * 10 + Convert.ToInt32(txt5C_P) * 5 + Convert.ToInt32(txt2C_P) * 2 +
                                                                 Convert.ToInt32(txt1C_P) * 1 + Convert.ToDecimal(Convert.ToDecimal(txt50Paisa_P) * 50) / 100 + Convert.ToDecimal(Convert.ToDecimal(txt25paisa_P) * 25) / 100 +
                                                                 Convert.ToDecimal(Convert.ToDecimal(txt20paisa_P) * 20) / 100 + Convert.ToDecimal(Convert.ToDecimal(txt10paisa_P) * 10) / 100 + Convert.ToDecimal(Convert.ToDecimal(txt5paisa_P) * 5) / 100 +
                                                                 Convert.ToDecimal(Convert.ToDecimal(txt1paisa_P) * 1) / 100).ToString();


        // Calculation of Notes 

        string _1000R = (UserDeno.FindControl("lblThousandRupee") as TextBox).Text = (Convert.ToInt64(Dspickupdetails.Tables[0].Rows[0]["Detail1000_Note"]) * 1000).ToString();
        string _500R = (UserDeno.FindControl("lblFiveHundredRupee") as TextBox).Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail500_Note"]) * 500).ToString();
        string _100R = (UserDeno.FindControl("lblHundredRupee") as TextBox).Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail100_Note"]) * 100).ToString();
        string _50R = (UserDeno.FindControl("lblFiftyRupee") as TextBox).Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail50_Note"]) * 50).ToString();
        string _20R = (UserDeno.FindControl("lblTwentyRupee") as TextBox).Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail20_Note"]) * 20).ToString();
        string _10R = (UserDeno.FindControl("lblTenRupee") as TextBox).Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail10_Note"]) * 10).ToString();
        string _5R = (UserDeno.FindControl("lblFiveRupee") as TextBox).Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail5_Note"]) * 5).ToString();
        string _2R = (UserDeno.FindControl("lblTwoRupee") as TextBox).Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail2_Note"]) * 2).ToString();
        string _1R = (UserDeno.FindControl("lblOneRupee") as TextBox).Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail1_Note"]) * 1).ToString();

        // Total Note Amount
        (UserDeno.FindControl("txtTotalNoteAmt") as TextBox).Text = (Convert.ToInt64(_1000R) + Convert.ToInt32(_500R) + Convert.ToInt32(_100R) +
                                                               Convert.ToInt32(_50R) + Convert.ToInt32(_20R) + Convert.ToInt32(_10R) +
                                                               Convert.ToInt32(_5R) + Convert.ToInt32(_2R) +
                                                               Convert.ToInt32(_1R)).ToString();

        // Calculation of Coins

        string _10C = (UserDeno.FindControl("lbl10Coin") as TextBox).Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail10_Coin"]) * 10).ToString();
        string _5C = (UserDeno.FindControl("lbl5Coin") as TextBox).Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail5_Coin"]) * 5).ToString();
        string _2C = (UserDeno.FindControl("lbl2Coin") as TextBox).Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail2_Coin"]) * 2).ToString();
        string _1C = (UserDeno.FindControl("lbl1Coin") as TextBox).Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail1_Coin"]) * 1).ToString();
        string _50paisa = (UserDeno.FindControl("lbl50paisa") as TextBox).Text = Convert.ToDecimal((Convert.ToDecimal(Dspickupdetails.Tables[0].Rows[0]["Detail050_Coin"]) * 50) / 100).ToString();
        string _25paisa = (UserDeno.FindControl("lbl25paisa") as TextBox).Text = Convert.ToDecimal((Convert.ToDecimal(Dspickupdetails.Tables[0].Rows[0]["Detail25_Coin"]) * 25) / 100).ToString();
        string _20paisa = (UserDeno.FindControl("lbl20paisa") as TextBox).Text = Convert.ToDecimal((Convert.ToDecimal(Dspickupdetails.Tables[0].Rows[0]["Detail020_Coin"]) * 20) / 100).ToString();
        string _10paisa = (UserDeno.FindControl("lbl10paisa") as TextBox).Text = Convert.ToDecimal((Convert.ToDecimal(Dspickupdetails.Tables[0].Rows[0]["Detail010_Coin"]) * 10) / 100).ToString();
        string _5paisa = (UserDeno.FindControl("lbl5paisa") as TextBox).Text = Convert.ToDecimal((Convert.ToDecimal(Dspickupdetails.Tables[0].Rows[0]["Detail005_Coin"]) * 5) / 100).ToString();
        string _1paisa = (UserDeno.FindControl("lbl1Paisa") as TextBox).Text = Convert.ToDecimal((Convert.ToDecimal(Dspickupdetails.Tables[0].Rows[0]["Detail001_Coin"]) * 1) / 100).ToString();

        (UserDeno.FindControl("txtTotalCoinAmt") as TextBox).Text = (Convert.ToInt32(_10C) + Convert.ToInt32(_5C) + Convert.ToInt32(_2C) +
                                                              Convert.ToInt32(_1C) + Convert.ToDecimal(_50paisa) + Convert.ToDecimal(_25paisa) +
                                                              Convert.ToDecimal(_20paisa) + Convert.ToDecimal(_10paisa) + Convert.ToDecimal(_5paisa) +
                                                              Convert.ToDecimal(_1paisa)).ToString();

        //NotesDiffrence 
        string diff1000 = (UserDeno.FindControl("diffThousandRupee") as TextBox).Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail1000_Note_Phy"]) - Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail1000_Note"])).ToString();
        string diff500 = (UserDeno.FindControl("diffFiveHundredRupee") as TextBox).Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail500_Note_Phy"]) - Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail500_Note"])).ToString();
        string diff100 = (UserDeno.FindControl("diffHundredRupee") as TextBox).Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail100_Note_Phy"]) - Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail100_Note"])).ToString();
        string diff50 = (UserDeno.FindControl("diffFiftyRupee") as TextBox).Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail50_Note_Phy"]) - Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail50_Note"])).ToString();
        string diff20 = (UserDeno.FindControl("diffTwentyRupee") as TextBox).Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail20_Note_Phy"]) - Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail20_Note"])).ToString();
        string diff10 = (UserDeno.FindControl("diffTenRupee") as TextBox).Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail10_Note_Phy"]) - Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail10_Note"])).ToString();
        string diff5 = (UserDeno.FindControl("diffFiveRupee") as TextBox).Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail5_Note_Phy"]) - Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail5_Note"])).ToString();
        string diff2 = (UserDeno.FindControl("diffTwoRupee") as TextBox).Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail2_Note_Phy"]) - Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail2_Note"])).ToString();
        string diff1 = (UserDeno.FindControl("diffOneRupee") as TextBox).Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail1_Note_Phy"]) - Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail1_Note"])).ToString();

        // Total Note pieces Difference
        (UserDeno.FindControl("TotalNotesPieces_Diff") as TextBox).Text = (Convert.ToInt32(diff1000) + Convert.ToInt32(diff500) + Convert.ToInt32(diff100) +
                                                              Convert.ToInt32(diff50) + Convert.ToInt32(diff20) + Convert.ToInt32(diff10) +
                                                              Convert.ToInt32(diff5) + Convert.ToInt32(diff2) + Convert.ToInt32(diff1)).ToString();
        (UserDeno.FindControl("TotalAmountDifference") as TextBox).Text = ((Convert.ToInt32(diff1000) * 1000) + (Convert.ToInt32(diff500) * 500) + (Convert.ToInt32(diff100) * 100) +
                                                              (Convert.ToInt32(diff50) * 50) + (Convert.ToInt32(diff20) * 20) + (Convert.ToInt32(diff10) * 10) +
                                                              (Convert.ToInt32(diff5) * 5) + (Convert.ToInt32(diff2) * 2) + (Convert.ToInt32(diff1) * 1)).ToString();
        // CoinDifference
        string diff10C = (UserDeno.FindControl("diff10Coin") as TextBox).Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail10_Coin_Phy"]) - Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail10_Coin"])).ToString();
        string diff5C = (UserDeno.FindControl("diff5Coin") as TextBox).Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail5_Coin_Phy"]) - Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail5_Coin"])).ToString();
        string diff2C = (UserDeno.FindControl("diff2Coin") as TextBox).Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail2_Coin_Phy"]) - Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail2_Coin"])).ToString();
        string diff1C = (UserDeno.FindControl("diff1coin") as TextBox).Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail1_Coin_Phy"]) - Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail1_Coin"])).ToString();
        string diff50paisa = (UserDeno.FindControl("diff50paisa") as TextBox).Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail050_Coin_Phy"]) - Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail050_Coin"])).ToString();
        string diff25paisa = (UserDeno.FindControl("diff25paisa") as TextBox).Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail25_Coin_Phy"]) - Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail25_Coin"])).ToString();
        string diff20paisa = (UserDeno.FindControl("diff20paisa") as TextBox).Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail020_Coin_Phy"]) - Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail020_Coin"])).ToString();
        string diff10paisa = (UserDeno.FindControl("diff10paisa") as TextBox).Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail010_Coin_Phy"]) - Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail010_Coin"])).ToString();
        string diff5paisa = (UserDeno.FindControl("diff5paisa") as TextBox).Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail005_Coin_Phy"]) - Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail005_Coin"])).ToString();
        string diff1paisa = (UserDeno.FindControl("diff1Paisa") as TextBox).Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail001_Coin_Phy"]) - Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail001_Coin"])).ToString();

        //Total Coin piece diff
        (UserDeno.FindControl("TotalCoinsPieces_Diff") as TextBox).Text = (Convert.ToInt32(diff10C) + Convert.ToInt32(diff5C) + Convert.ToInt32(diff2C) +
                                                               Convert.ToInt32(diff1C) + Convert.ToDecimal(diff50paisa) + Convert.ToDecimal(diff25paisa) +
                                                               Convert.ToDecimal(diff20paisa) + Convert.ToDecimal(diff10paisa) + Convert.ToDecimal(diff5paisa) + Convert.ToDecimal(diff1paisa)).ToString();
        // Total Coins amt diff
        (UserDeno.FindControl("TotalCoinsamountdifference") as TextBox).Text = (Convert.ToInt32(diff10C) * 10 + Convert.ToInt32(diff5C) * 5 + Convert.ToInt32(diff2C) * 2 +
                                                                Convert.ToInt32(diff1C) * 1 + Convert.ToDecimal(Convert.ToDecimal(diff50paisa) * 50) / 100 + Convert.ToDecimal(Convert.ToDecimal(diff25paisa) * 25) / 100 +
                                                                Convert.ToDecimal(Convert.ToDecimal(diff20paisa) * 20) / 100 + Convert.ToDecimal(Convert.ToDecimal(diff10paisa) * 10) / 100 + Convert.ToDecimal(Convert.ToDecimal(diff5paisa) * 5) / 100 +
                                                                Convert.ToDecimal(Convert.ToDecimal(diff1paisa) * 1) / 100).ToString();
        // Tot. Physical amt   
        (UserDeno.FindControl("PhysicalTotalAmount") as TextBox).Text = (Convert.ToInt32(phy_tot_note_amt) + Convert.ToDecimal(phy_tot_coin_amt)).ToString();
        // Total note  
        (UserDeno.FindControl("lblTotalNotes") as TextBox).Text = Convert.ToInt32(totnote).ToString();
        // TotalCoins
        (UserDeno.FindControl("lblTotalCoins") as TextBox).Text = Convert.ToInt32(totCoins).ToString();

    }
    protected void GridStopName_Sorting(object sender, GridViewSortEventArgs e)
    {
        //DataSet ds1;
        DataTable dt;
        DataView dv;
        Page.Validate();
        if (Page.IsValid == true)
        {


            string strSort = e.SortExpression;
            ViewState["SortBy"] = strSort;
            if (_DGStopName.Rows.Count > 0)
            {
                dt = _DGStopName;
            }
            else
            {
                objCDP = new CDPService();
                DataSet dsstopname = objCDP.GetStopsnames_NEW(_Br, _Dt, _billtocust, _cust, _routeid, _stopnm, _Depslip, _scrachno, _pickamount, _sealnum, "", _flag);                  
                //DataSet dsstopname = objCDP.GetStopsnames(_StopsQuery, _depquery, _flag);
                _DGStopName = dsstopname.Tables[0];
                dt = _DGStopName;
            }
            dv = new DataView(dt);
            if (ViewState["SortOn"].ToString() == "Asc")
            {
                ViewState["SortOn"] = "Desc";
                dv.Sort = ViewState["SortBy"] + " " + getSortDirectionString(SortDirection.Descending);
            }
            else
            {
                ViewState["SortOn"] = "Asc";
                dv.Sort = ViewState["SortBy"] + "  " + getSortDirectionString(SortDirection.Ascending);
            }

            if (dv.Table.Rows.Count > 0)
            {
                dt = new DataTable();
                dt = dv.ToTable();
                _DGStopName = dt;
                GridStopName.DataSource = _DGStopName;

                GridStopName.DataBind();

            }

        }
    }
    private string getSortDirectionString(SortDirection sortDirection)
    {
        string newSortDirection = String.Empty;
        if (sortDirection == SortDirection.Ascending)
        {
            newSortDirection = "ASC";
        }
        else
        {
            newSortDirection = "DESC";
        }
        return newSortDirection;
    }
    protected void ddlBranch_SelectedIndexChanged(object sender, EventArgs e)
    {
        DateTime pickdate;
        if (ddlBranch.SelectedIndex >= 1 && DateTime.TryParseExact(txtDtPickup.Text, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out pickdate))
        {
            objCDP = new CDPService();
            DateTime date = DateTime.ParseExact(txtDtPickup.Text, "dd/MM/yyyy", null);
            DataSet dsdailyroute = objCDP.GetDailyRoute(date, Convert.ToInt32(ddlBranch.SelectedValue), 1);
            if (dsdailyroute.Tables[0].Rows.Count > 0)
            {

                ddlRouteNo.DataSource = dsdailyroute;
                ddlRouteNo.DataTextField = "routeno";
                ddlRouteNo.DataValueField = "routeid";
                ddlRouteNo.DataBind();
                //if (ddlRouteNo.SelectedValue != "0")
                //{
                ddlRouteNo.Items.Insert(0, new ListItem("--Select--", "0"));
                //}

            }
            else
            {
                ddlRouteNo.DataSource = dsdailyroute;
                ddlRouteNo.DataTextField = "routeno";
                ddlRouteNo.DataValueField = "routeid";
                ddlRouteNo.DataBind();
                ddlRouteNo.Items.Insert(0, new ListItem("--Select--", "0"));
                //if (ddlRouteNo.SelectedValue != "0")
                //{
                //    ddlRouteNo.Items.Insert(0, new ListItem("--Select--", "0"));
                //}

            }
          
            ddlRouteNo.SelectedIndex = 0;
        }
    }
    protected void GridStopName1_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "Select")
        {
            //foreach (RepeaterItem item in GridStopName1.Items)
            //{
            //    HtmlTableRow row = (HtmlTableRow)item.FindControl("row");
            //    row.Attributes["style"] = "background-color:white";
            //}
            int index = Convert.ToInt32(e.CommandArgument.ToString());
            RepeaterItem selectitem = (RepeaterItem)(((LinkButton)e.CommandSource).NamingContainer);
            HtmlTableRow currentrow = (HtmlTableRow)selectitem.FindControl("row");
            currentrow.Attributes["style"] = "background-color:yellow";


              

        }

    }


    protected void GridStopName_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridStopName.PageIndex = e.NewPageIndex;
        DataTable dt;
        if (_DGStopName.Rows.Count > 0)
        {
            dt = _DGStopName;
        }
        else
        {
            objCDP = new CDPService();
            DataSet dsstopname = objCDP.GetStopsnames_NEW(_Br, _Dt, _billtocust, _cust, _routeid, _stopnm, _Depslip, _scrachno, _pickamount, _sealnum, "", _flag);
            //DataSet dsstopname = objCDP.GetStopsnames(_StopsQuery, _depquery, _flag);
            _DGStopName = dsstopname.Tables[0];
            dt = _DGStopName;

        }
        _DGStopName = dt;
        GridStopName.DataSource = _DGStopName;

        GridStopName.DataBind();
    }
}