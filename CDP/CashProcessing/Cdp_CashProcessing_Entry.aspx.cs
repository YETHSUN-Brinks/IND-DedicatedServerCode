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

public partial class STOPS_Cdp_CashProcessing_Entry : System.Web.UI.Page
{
    
        Common objCommon = new Common();
        public string branchids, sesbrinchid, billcustomerid, custid, routeid, branchid, dailyrunstopid, _stopclientcodeid, _subcustcodeid, isLoginFirst;
    public delegate void DelegateGridPickupDetails(object sender, EventArgs e);
  
    public delegate void delegate_rdbPickupType(object sender, EventArgs e);
    public StringBuilder stopsSearch, searchDep, dailyrunstopidquery;
    public string StopsQuery, depquery, drunstopid;
    public int kmpermin;
    public string flag, update,chkClickonGrid;
    public String operationflag;
    public string ByDenoAmt;
    public string EXCESS_N_2000_, EXCESS_N_1000_, EXCESS_N_500_, EXCESS_N_100_, EXCESS_N_50_, EXCESS_N_20_, EXCESS_N_10_, EXCESS_N_5_,
          EXCESS_N_2_, EXCESS_N_1_, EXCESS_C_20Rupee_, EXCESS_C_10_, EXCESS_C_5_, EXCESS_C_2_, EXCESS_C_1_, EXCESS_C_50_, EXCESS_C_25_, EXCESS_C_020_, EXCESS_C_010_, EXCESS_C_05_,
           SHORT_N_1000_, SHORT_N_2000_,SHORT_N_500_, SHORT_N_100_, SHORT_N_50_, SHORT_N_20_, SHORT_N_10_, SHORT_N_5_, SHORT_N_2_, SHORT_N_1_,
          SHORT_C_20Rupee_,SHORT_C_10_, SHORT_C_5_, SHORT_C_2_, SHORT_C_1_, SHORT_C_50_, SHORT_C_25_, SHORT_C_010_, SHORT_C_05_, SHORT_C_01_,
          SHORT_C_020_;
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
    public string _CCV_NONCCV
    {
        get
        {
            if (ViewState["CCV_NONCCV"] != null)
            {
                return (ViewState["CCV_NONCCV"] + "");
            }
            else
            {
                return "";
            }
        }
        set { ViewState["CCV_NONCCV"] = value; }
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

        string branchids;
    
        EXCESS_N_2000_ = Request.Form.Get(txtTwoThousandRupee_Excess.UniqueID);
        EXCESS_N_1000_ = Request.Form.Get(txtThousandRupee_Excess.UniqueID);
        EXCESS_N_500_ = Request.Form.Get(txtFiveHundradeRupee_Excess.UniqueID);
        EXCESS_N_100_ = Request.Form.Get(txtHundredRupee_Excess.UniqueID);
        EXCESS_N_50_ = Request.Form.Get(txtFiftyRupee_Excess.UniqueID);
        EXCESS_N_20_ = Request.Form.Get(txtTwentyRupee_Excess.UniqueID);
        EXCESS_N_10_ = Request.Form.Get(txtTenRupee_Excess.UniqueID);
        EXCESS_N_5_ = Request.Form.Get(txtFiveRupee_Excess.UniqueID);
        EXCESS_N_2_ = Request.Form.Get(txtTwoRupee_Excess.UniqueID);
        EXCESS_N_1_ = Request.Form.Get(txtOneRupee_Excess.UniqueID);
        EXCESS_C_10_ = Request.Form.Get(txt10Coin_Excess.UniqueID);
        EXCESS_C_5_ = Request.Form.Get(txt5Coin_Excess.UniqueID);
        EXCESS_C_2_ = Request.Form.Get(txt2Coin_Excess.UniqueID);
        EXCESS_C_1_ = Request.Form.Get(txt1Coin_Excess.UniqueID);
        EXCESS_C_50_ = Request.Form.Get(txt50paisa_Excess.UniqueID);
        EXCESS_C_25_ = Request.Form.Get(txt25paisa_Excess.UniqueID);
        EXCESS_C_020_ = Request.Form.Get(txt20paisa_Excess.UniqueID);
        EXCESS_C_010_ = Request.Form.Get(txt10paisa_Excess.UniqueID);
        EXCESS_C_05_ = Request.Form.Get(txt5paisa_Excess.UniqueID);



        SHORT_N_1000_ = Request.Form.Get(txtThousandRupee_Short.UniqueID);
        SHORT_N_2000_  = Request.Form.Get(txtTwoThousandRupee_Short.UniqueID);
        SHORT_N_500_ = Request.Form.Get(txtFiveHundradeRupee_Short.UniqueID);
        SHORT_N_100_ = Request.Form.Get(txtHundredRupee_Short.UniqueID);
        SHORT_N_50_ = Request.Form.Get(txtFiftyRupee_Short.UniqueID);
        SHORT_N_20_  = Request.Form.Get(txtTwentyRupee_Short.UniqueID);
        SHORT_N_10_ = Request.Form.Get(txtTenRupee_Short.UniqueID);
        SHORT_N_5_  = Request.Form.Get(txtFiveRupee_Short.UniqueID);
        SHORT_N_2_ = Request.Form.Get(txtTwoRupee_Short.UniqueID);
        SHORT_N_1_  = Request.Form.Get(txtOneRupee_Short.UniqueID);
        SHORT_C_10_ = Request.Form.Get(txt10Coin_Short.UniqueID);
        SHORT_C_5_  = Request.Form.Get(txt5Coin_Short.UniqueID);
        SHORT_C_2_ = Request.Form.Get(txt2Coin_Short.UniqueID);
        SHORT_C_1_= Request.Form.Get(txt1Coin_Short.UniqueID);
        SHORT_C_50_ =  Request.Form.Get(txt50paisa_Short.UniqueID);
        SHORT_C_25_  =  Request.Form.Get(txt25paisa_Short.UniqueID);
        SHORT_C_020_ = Request.Form.Get(txt20paisa_Short.UniqueID);
        SHORT_C_010_  = Request.Form.Get(txt10paisa_Short.UniqueID);
        SHORT_C_05_   = Request.Form.Get(txt5paisa_Short.UniqueID);
                                                                       
        if (!IsPostBack)                                                        
        {
           SelectedDropdown();
		   if (Request.QueryString["nevigateflag"] == "1")
            {
                BindGridStopNamefromStopentrypage();
                txtDtPickup.Text = Request.QueryString["pickupdate"].ToString();
            }
            else
            {
                txtDtPickup.Text = DateTime.Now.ToString("dd/MM/yyyy");
            }
            ViewState["SortOn"] = "Desc";                                       
            ViewState["SortBy"] = "stopname";
           
            if (string.IsNullOrEmpty(Session["branchids"] + ""))
            {
                Session["branchids"] = "1,41,3,66,7,8,9,4,5,10,11,77,9,11,15,45,56,76,23";
                branchids = Session["branchids"] + "";
            }
            else
            {
                branchids = Session["branchids"] + "";
               
                int intuserid = Convert.ToInt16(Session["UserId"]);
                objCDP = new CDPService();
                DataSet dsbranchids = objCDP.GetsharinhBranch(intuserid);
               if (dsbranchids.Tables[0].Rows.Count > 0)
                {
                    String strSharingBranchName = dsbranchids.Tables[0].Rows[0]["sharingbranchid"].ToString();
            
                    
					if (!string.IsNullOrEmpty(strSharingBranchName))
                    {
                        branchids = string.Concat(branchids,",", strSharingBranchName);
                    }
                 
                }




            }
            //Session["branchids"] = "1,41,3,66,7,8,9,4,5,10,11,77,9,11,15,45,56,76,23";
            //branchids = Session["branchids"] + "";
            FillBranch(branchids);
            FillDdlBillCustomer();
          
         
            txtDtPickup.Text = DateTime.Now.ToString("dd/MM/yyyy");
          //  datepicker.Text = DateTime.Now.ToString("dd/MM/yyyy");
          //  timepicker.Text = DateTime.Now.ToString("hh:mm");
          //      //DateTime.Now.ToString("dd/MM/yyyy");
          ////  SerachData();
          
           

            if (!string.IsNullOrEmpty(Request.QueryString["branchid"]) && !string.IsNullOrEmpty(Request.QueryString["biltocustomerid"]))
            {
                branchid = Request.QueryString["branchid"];
                DateTime dt2;
                //NillGetRejectedReason();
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
              
            
                   
                }

            }
            
        }
      
    }
   private void SelectedDropdown()
    {
        txtTwoThousandRupee_DRP.SelectedIndex = 2;
        txtThousandRupee_DRP.SelectedIndex = 2;
        txtFiveHundradeRupee_DRP.SelectedIndex = 2;
        txtHundredRupee_DRP.SelectedIndex = 2;
        txtFiftyRupee_DRP.SelectedIndex = 2;
        txtTwentyRupee_DRP.SelectedIndex = 2;
        txtTenRupee_DRP.SelectedIndex = 2;
        txtFiveRupee_DRP.SelectedIndex = 2;
        txtTwoRupee_DRP.SelectedIndex = 2;
        txtOneRupee_DRP.SelectedIndex = 2;
        txt20Coin_DRP.SelectedIndex = 2;
        txt10Coin_DRP.SelectedIndex = 2;
        txt5Coin_DRP.SelectedIndex = 2;
        txt2Coin_DRP.SelectedIndex = 2;
        txt1Coin_DRP.SelectedIndex = 2;
        txt50paisa_DRP.SelectedIndex = 2;
        txt25paisa_DRP.SelectedIndex = 2;
        txt20paisa_DRP.SelectedIndex = 2;
        txt10paisa_DRP.SelectedIndex = 2;
        txt5paisa_DRP.SelectedIndex = 2;
    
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


       
        # region Set Blank And Zero
       
        #endregion

    }
    protected void btnstopnames_Click(object sender, EventArgs e)
    {
        ClearOtherControls();
        Session["chkClickonGrid"] = "0";

        if (string.IsNullOrEmpty(Session["branchids"] + ""))
        {
            Session["branchids"] = "1,41,3,66,7,8,9,4,5,10,11,77,9,11,15,45,56,76,23";
            branchids = Session["branchids"] + "";
        }
        else
        {
            branchids = Session["branchids"] + "";
            int intuserid = Convert.ToInt16(Session["UserId"]);
                objCDP = new CDPService();
                DataSet dsbranchids = objCDP.GetsharinhBranch(intuserid);
                if (dsbranchids.Tables[0].Rows.Count > 0)
                {
                    String strSharingBranchName = dsbranchids.Tables[0].Rows[0]["sharingbranchid"].ToString();
                    if (!string.IsNullOrEmpty(strSharingBranchName))
                    {
                        branchids = string.Concat(branchids,",", strSharingBranchName);
                    }
                
				}
                 
        }


         _ListingScreen = "";
            TextReadandClear();
        
            objCDP = new CDPService();
            stopsSearch = new StringBuilder();
            searchDep = new StringBuilder();
            stopsSearch.Append("and");
            searchDep.Append("and");
       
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
                _Dt = Convert.ToString(DateTime.UtcNow.Date);
            }
        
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
          
                _flag = "ADD";



                if (isLoginFirst == "NO" && _Br > 0)
            {

                branchids = _Br.ToString();
                }

        _CCV_NONCCV = this.ddlccvnonccv.SelectedItem.Text;

                DataSet dsstopname = objCDP.GetSealNoForCashProcessing(_Br, _Dt, _billtocust, _cust, _routeid, _stopnm, _Depslip, _scrachno, _pickamount, _sealnum, branchids, "ADD", _CCV_NONCCV);
                DataSet dsstopname1 = objCDP.GetSealNoForCashProcessingCompleted(_Br, _Dt, _billtocust, _cust, _routeid, _stopnm, _Depslip, _scrachno, _pickamount, _sealnum, branchids, "ADD", _CCV_NONCCV);
   
            if (dsstopname.Tables[0].Rows.Count > 0)
           {
                _DGStopName = dsstopname.Tables[0];
                GridStopName.DataSource = _DGStopName;

                GridStopName.DataBind();

            }
            else
            {

                GridStopName.DataSource = null;
                GridStopName.DataBind();

            }


            if (dsstopname1.Tables[0].Rows.Count > 0)
            {
                _DGStopName = dsstopname1.Tables[0];
                GridStopName1.DataSource = _DGStopName;

                GridStopName1.DataBind();

            }
            else
            {

                GridStopName1.DataSource = null;
                GridStopName1.DataBind();

            }

         
            dsstopname.Clear();
            ClrControl();
            objCDP = null;
        
    }
    protected void GridStopName_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    Label lblTotalAmt = (Label)e.Row.FindControl("lblTotalAmt");

        //    e.Row.Attributes["onclick"] = string.Format("showTotalInTextBox('{0}')", lblTotalAmt.ClientID);
        //    e.Row.Style["cursor"] = "pointer"; 
        //}

        if (e.Row.RowType == DataControlRowType.Header)
        {

        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
      
            e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(GridStopName, "Select$" + e.Row.RowIndex);

            e.Row.Attributes.Add("Style", "cursor:pointer");
            e.Row.Attributes.Add("onmouseover", "this.originalstyle=this.style.backgroundColor;this.style.backgroundColor='#a2c1c1'");
            e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor=this.originalstyle");
        }

    }

    protected void GridStopName1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {

        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(GridStopName1, "Select$" + e.Row.RowIndex);

            e.Row.Attributes.Add("Style", "cursor:pointer");
            e.Row.Attributes.Add("onmouseover", "this.originalstyle=this.style.backgroundColor;this.style.backgroundColor='#a2c1c1'");
            e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor=this.originalstyle");
        }

    }
    protected void GridStopName_SelectedIndexChanged(object sender, EventArgs e)
        {

        DataTable dt1 = new DataTable();

        

        objCDP = new CDPService();


        Int64 intsealid = Convert.ToInt64((GridStopName.SelectedRow.FindControl("hdncdpsealid") as HiddenField).Value);
        hdnsealid.Value =Convert.ToInt32(intsealid).ToString();

        operationflag = "ADD";
        ViewState["Var"] = operationflag;

        DataSet Dspickupdetails = objCDP.GetPickupSealDetail_CashProcessing(Convert.ToInt32(intsealid));
        ClearChildControlState();
        ClearChildState();
        ClearChildViewState();
        TextReadandClear();
        ClrControl();
        if (Dspickupdetails.Tables[0].Rows.Count > 0)
        {
            this.lblDepSlpNo.Text = Dspickupdetails.Tables[0].Rows[0]["depslipno"].ToString();
            lblBranchName.Text = Dspickupdetails.Tables[0].Rows[0]["branchname"].ToString();
            lblScratchCardNo.Text = Dspickupdetails.Tables[0].Rows[0]["scratchcardNo"].ToString();
            lbldsbName.Text = Dspickupdetails.Tables[0].Rows[0]["stopname"].ToString();
            lblSealNo.Text = Dspickupdetails.Tables[0].Rows[0]["sealno"].ToString();
            lblClientCode.Text = Dspickupdetails.Tables[0].Rows[0]["ClientCode"].ToString();
            lblccv.Text = Dspickupdetails.Tables[0].Rows[0]["ccv"].ToString();
            txtThousandRupee.Text = Dspickupdetails.Tables[0].Rows[0]["dsn1000"].ToString();
            txtFiveHundredRupee.Text = Dspickupdetails.Tables[0].Rows[0]["dsn500"].ToString();
            txtHundredRupee.Text = Dspickupdetails.Tables[0].Rows[0]["dsn100"].ToString();
            txtFiftyRupee.Text = Dspickupdetails.Tables[0].Rows[0]["dsn50"].ToString();
            txtTwentyRupee.Text = Dspickupdetails.Tables[0].Rows[0]["dsn20"].ToString();
            txtTenRupee.Text = Dspickupdetails.Tables[0].Rows[0]["dsn10"].ToString();
            txtFiveRupee.Text = Dspickupdetails.Tables[0].Rows[0]["dsn5"].ToString();
            txtTwoRupee.Text = Dspickupdetails.Tables[0].Rows[0]["dsn2"].ToString();
            txtOneRupee.Text = Dspickupdetails.Tables[0].Rows[0]["dsn1"].ToString();
            txt20Coin.Text = Dspickupdetails.Tables[0].Rows[0]["dsc20rupee"].ToString();
            txt10Coin.Text = Dspickupdetails.Tables[0].Rows[0]["dsc10"].ToString();
            txt5Coin.Text = Dspickupdetails.Tables[0].Rows[0]["dsc5"].ToString();
            txt2Coin.Text = Dspickupdetails.Tables[0].Rows[0]["dsc2"].ToString();
            txt1Coin.Text = Dspickupdetails.Tables[0].Rows[0]["dsc1"].ToString();
            txt50paisa.Text = Dspickupdetails.Tables[0].Rows[0]["dsc50"].ToString();
            txt25paisa.Text = Dspickupdetails.Tables[0].Rows[0]["dsc25"].ToString();
            txt20paisa.Text = Dspickupdetails.Tables[0].Rows[0]["dsc020"].ToString();
            txt10paisa.Text = Dspickupdetails.Tables[0].Rows[0]["dsc010"].ToString();
            txt5paisa.Text = Dspickupdetails.Tables[0].Rows[0]["dsc05"].ToString();
            this.lblCustName.Text = Dspickupdetails.Tables[0].Rows[0]["customername"].ToString();
            this.lblBillToCustomer.Text = Dspickupdetails.Tables[0].Rows[0]["billtocustomer"].ToString();
            txtTwoThousandRupee.Text = Dspickupdetails.Tables[0].Rows[0]["dsn2000"].ToString();

            var saveVisible = Dspickupdetails.Tables[0].Rows[0]["isSaveIconVisible"].ToString();
            if (saveVisible == "1")
            {
                btnSave.Enabled = true;
                MessageSavebtn.Visible = false;
            }
            else
            {
                btnSave.Enabled = false;
                MessageSavebtn.Visible = true;
                MessageSavebtn.Text = "Disc. Entry save not allowed since EOD completed for the day.";
            }




            txtThousandRupee_P.Text = Dspickupdetails.Tables[0].Rows[0]["dsn1000"].ToString();
            txtFiveHundredRupee_P.Text = Dspickupdetails.Tables[0].Rows[0]["dsn500"].ToString();
            txtHundredRupee_P.Text = Dspickupdetails.Tables[0].Rows[0]["dsn100"].ToString();
            txtFiftyRupee_P.Text = Dspickupdetails.Tables[0].Rows[0]["dsn50"].ToString();
            txtTwentyRupee_P.Text = Dspickupdetails.Tables[0].Rows[0]["dsn20"].ToString();
            txtTenRupee_P.Text = Dspickupdetails.Tables[0].Rows[0]["dsn10"].ToString();
            txtFiveRupee_P.Text = Dspickupdetails.Tables[0].Rows[0]["dsn5"].ToString();
            txtTwoRupee_P.Text = Dspickupdetails.Tables[0].Rows[0]["dsn2"].ToString();
            txtOneRupee_P.Text = Dspickupdetails.Tables[0].Rows[0]["dsn1"].ToString();
            txt20Coin_P.Text = Dspickupdetails.Tables[0].Rows[0]["dsc20rupee"].ToString();
            txt10Coin_P.Text = Dspickupdetails.Tables[0].Rows[0]["dsc10"].ToString();
            txt5Coin_P.Text = Dspickupdetails.Tables[0].Rows[0]["dsc5"].ToString();
            txt2Coin_P.Text = Dspickupdetails.Tables[0].Rows[0]["dsc2"].ToString();
            txt1Coin_P.Text = Dspickupdetails.Tables[0].Rows[0]["dsc1"].ToString();
            txt50paisa_P.Text = Dspickupdetails.Tables[0].Rows[0]["dsc50"].ToString();
            txt25paisa_P.Text = Dspickupdetails.Tables[0].Rows[0]["dsc25"].ToString();
            txt20paisa_P.Text = Dspickupdetails.Tables[0].Rows[0]["dsc020"].ToString();
            txt10paisa_P.Text = Dspickupdetails.Tables[0].Rows[0]["dsc010"].ToString();
            txt5paisa_P.Text = Dspickupdetails.Tables[0].Rows[0]["dsc05"].ToString();
            txtTwoThousandRupee_P.Text = Dspickupdetails.Tables[0].Rows[0]["dsn2000"].ToString();



            txtTwoThousandRupee_M.Text = "0";
            txtThousandRupee_M.Text = "0";
            txtFiveHundradeRupee_M.Text =   "0";
            txtHundredRupee_M.Text = "0";
            txtFiftyRupee_M.Text = "0";
            txtTwentyRupee_M.Text = "0";
            txtTenRupee_M.Text = "0";
            txtFiveRupee_M.Text = "0";
            txtTwoRupee_M.Text = "0";
            txtOneRupee_M.Text = "0";
            txt20Coin_M.Text = "0";
            txt10Coin_M.Text = "0";
            txt5Coin_M.Text = "0";
            txt2Coin_M.Text = "0";
            txt1Coin_M.Text = "0";
            txt50paisa_M.Text = "0";
            txt25paisa_M.Text = "0";
            txt20paisa_M.Text = "0";
            txt10paisa_M.Text = "0";
            txt5paisa_M.Text = "0";


            txtTwoThousandRupee_CF.Text = "0";
            txtThousandRupee_CF.Text = "0";
            txtFiveHundradeRupee_CF.Text = "0";
            txtHundredRupee_CF.Text = "0";
            txtFiftyRupee_CF.Text =  "0";
            txtTwentyRupee_CF.Text = "0";
            txtTenRupee_CF.Text  =  "0";
            txtFiveRupee_CF.Text =  "0";
            txtTwoRupee_CF.Text =  "0";
            txtOneRupee_CF.Text =  "0";
            txt20Coin_CF.Text = "0";
            txt10Coin_CF.Text =  "0";
            txt5Coin_CF.Text =  "0";
            txt2Coin_CF.Text =  "0";
            txt1Coin_CF.Text = "0";
            txt50paisa_CF.Text = "0";
            txt25paisa_CF.Text = "0";
            txt20paisa_CF.Text = "0";
            txt10paisa_CF.Text = "0";
            txt5paisa_CF.Text = "0";

            txtTwoThousandRupee_Short.Text = "0";
            txtThousandRupee_Short.Text = "0";
            txtFiveHundradeRupee_Short.Text = "0";
            txtHundredRupee_Short.Text =  "0";
            txtFiftyRupee_Short.Text = "0";
            txtTwentyRupee_Short.Text =  "0";
            txtTenRupee_Short.Text =  "0";
            txtFiveRupee_Short.Text =  "0";
            txtTwoRupee_Short.Text =  "0";
            txtOneRupee_Short.Text = "0";
            txt20Coin_Short.Text = "0";
            txt10Coin_Short.Text =  "0";
            txt5Coin_Short.Text =  "0";
            txt2Coin_Short.Text =  "0";
            txt1Coin_Short.Text =  "0";
            txt50paisa_Short.Text =  "0";
            txt25paisa_Short.Text =  "0";
            txt20paisa_Short.Text =  "0";
            txt10paisa_Short.Text =  "0";
            txt5paisa_Short.Text = "0";

            txtTwoThousandRupee_Excess.Text = "0";
            txtThousandRupee_Excess.Text = "0";
            txtFiveHundradeRupee_Excess.Text = "0";
            txtHundredRupee_Excess.Text = "0";
            txtFiftyRupee_Excess.Text =  "0";
            txtTwentyRupee_Excess.Text =  "0";
            txtTenRupee_Excess.Text =  "0";
            txtFiveRupee_Excess.Text =  "0";
            txtTwoRupee_Excess.Text =  "0";
            txtOneRupee_Excess.Text =  "0";
            txt20Coin_Excess.Text = "0";
            txt10Coin_Excess.Text =  "0";
            txt5Coin_Excess.Text =  "0";
            txt2Coin_Excess.Text =  "0";
            txt1Coin_Excess.Text =  "0";
            txt50paisa_Excess.Text =  "0";
            txt25paisa_Excess.Text =  "0";
            txt20paisa_Excess.Text =  "0";
            txt10paisa_Excess.Text =  "0";
            txt5paisa_Excess.Text = "0";

            datepicker.Text = "";
            timepicker.Text = "";
           
            txtCameraNo.Text = "";
            txtRemarks.Text = "";
            DateTime a = Convert.ToDateTime(Dspickupdetails.Tables[0].Rows[0]["addedon"]);
            Session["addedon"] = a.ToString("dd/MM/yyyy");
            Session["addedonTime"] = a.ToString("HH:mm");
            lblpickupTime.Text = a.ToString("HH:mm");
            Session["chkClickonGrid"] = "1";

            ClientScript.RegisterStartupScript(GetType(), "Javascript", "javascript:Cal_TotalAmount();CalPhyamt();", true);


        }
    }

    protected void GridStopName1_SelectedIndexChanged(object sender, EventArgs e)
    {

        DataTable dt1 = new DataTable();


        operationflag = "EDIT";
        ViewState["Var"] = operationflag;

        objCDP = new CDPService();


        Int64 intsealid = Convert.ToInt64((GridStopName1.SelectedRow.FindControl("hdncdpsealid") as HiddenField).Value);
        hdnsealid.Value = Convert.ToInt32(intsealid).ToString();


        DataSet Dspickupdetails = objCDP.GetPickupSealDetail_CashProcessing(Convert.ToInt32(intsealid));
        ClearChildControlState();
        ClearChildState();
        ClearChildViewState();
        TextReadandClear();
        if (Dspickupdetails.Tables[0].Rows.Count > 0)
        {
            this.lblDepSlpNo.Text = Dspickupdetails.Tables[0].Rows[0]["depslipno"].ToString();
            lblBranchName.Text = Dspickupdetails.Tables[0].Rows[0]["branchname"].ToString();
            lblScratchCardNo.Text = Dspickupdetails.Tables[0].Rows[0]["scratchcardNo"].ToString();
            lbldsbName.Text = Dspickupdetails.Tables[0].Rows[0]["stopname"].ToString();
            lblSealNo.Text = Dspickupdetails.Tables[0].Rows[0]["sealno"].ToString();
            lblClientCode.Text = Dspickupdetails.Tables[0].Rows[0]["ClientCode"].ToString();
            lblBillToCustomer.Text = Dspickupdetails.Tables[0].Rows[0]["billtocustomer"].ToString();
            lblccv.Text = Dspickupdetails.Tables[0].Rows[0]["ccv"].ToString();

            lblCustName.Text = Dspickupdetails.Tables[0].Rows[0]["customername"].ToString();
            lblBranchName.Text = Dspickupdetails.Tables[0].Rows[0]["branchname"].ToString();

            txtTwoThousandRupee.Text = Dspickupdetails.Tables[0].Rows[0]["dsn2000"].ToString();
            txtThousandRupee.Text = Dspickupdetails.Tables[0].Rows[0]["dsn1000"].ToString();
            txtFiveHundredRupee.Text = Dspickupdetails.Tables[0].Rows[0]["dsn500"].ToString();
            txtHundredRupee.Text = Dspickupdetails.Tables[0].Rows[0]["dsn100"].ToString();
            txtFiftyRupee.Text = Dspickupdetails.Tables[0].Rows[0]["dsn50"].ToString();
            txtTwentyRupee.Text = Dspickupdetails.Tables[0].Rows[0]["dsn20"].ToString();
            txtTenRupee.Text = Dspickupdetails.Tables[0].Rows[0]["dsn10"].ToString();
            txtFiveRupee.Text = Dspickupdetails.Tables[0].Rows[0]["dsn5"].ToString();
            txtTwoRupee.Text = Dspickupdetails.Tables[0].Rows[0]["dsn2"].ToString();
            txtOneRupee.Text = Dspickupdetails.Tables[0].Rows[0]["dsn1"].ToString();
            txt20Coin.Text = Dspickupdetails.Tables[0].Rows[0]["dsc20Rupee"].ToString();
            txt10Coin.Text = Dspickupdetails.Tables[0].Rows[0]["dsc10"].ToString();
            txt5Coin.Text = Dspickupdetails.Tables[0].Rows[0]["dsc5"].ToString();
            txt2Coin.Text = Dspickupdetails.Tables[0].Rows[0]["dsc2"].ToString();
            txt1Coin.Text = Dspickupdetails.Tables[0].Rows[0]["dsc1"].ToString();
            txt50paisa.Text = Dspickupdetails.Tables[0].Rows[0]["dsc50"].ToString();
            txt25paisa.Text = Dspickupdetails.Tables[0].Rows[0]["dsc25"].ToString();
            txt20paisa.Text = Dspickupdetails.Tables[0].Rows[0]["dsc020"].ToString();
            txt10paisa.Text = Dspickupdetails.Tables[0].Rows[0]["dsc010"].ToString();
            txt5paisa.Text = Dspickupdetails.Tables[0].Rows[0]["dsc05"].ToString();

            txtTwoThousandRupee_P.Text = Dspickupdetails.Tables[0].Rows[0]["pcn2000"].ToString();
            txtThousandRupee_P.Text = Dspickupdetails.Tables[0].Rows[0]["pcn1000"].ToString();
            txtFiveHundredRupee_P.Text = Dspickupdetails.Tables[0].Rows[0]["pcn500"].ToString();
            txtHundredRupee_P.Text = Dspickupdetails.Tables[0].Rows[0]["pcn100"].ToString();
            txtFiftyRupee_P.Text = Dspickupdetails.Tables[0].Rows[0]["pcn50"].ToString();
            txtTwentyRupee_P.Text = Dspickupdetails.Tables[0].Rows[0]["pcn20"].ToString();
            txtTenRupee_P.Text = Dspickupdetails.Tables[0].Rows[0]["pcn10"].ToString();
            txtFiveRupee_P.Text = Dspickupdetails.Tables[0].Rows[0]["pcn5"].ToString();
            txtTwoRupee_P.Text = Dspickupdetails.Tables[0].Rows[0]["pcn2"].ToString();
            txtOneRupee_P.Text = Dspickupdetails.Tables[0].Rows[0]["pcn1"].ToString();
            txt20Coin_P.Text = Dspickupdetails.Tables[0].Rows[0]["pcc20Rupee"].ToString();
            txt10Coin_P.Text = Dspickupdetails.Tables[0].Rows[0]["pcc10"].ToString();
            txt5Coin_P.Text = Dspickupdetails.Tables[0].Rows[0]["pcc5"].ToString();
            txt2Coin_P.Text = Dspickupdetails.Tables[0].Rows[0]["pcc2"].ToString();
            txt1Coin_P.Text = Dspickupdetails.Tables[0].Rows[0]["pcc1"].ToString();
            txt50paisa_P.Text = Dspickupdetails.Tables[0].Rows[0]["pcc50"].ToString();
            txt25paisa_P.Text = Dspickupdetails.Tables[0].Rows[0]["pcc25"].ToString();
            txt20paisa_P.Text = Dspickupdetails.Tables[0].Rows[0]["pcc020"].ToString();
            txt10paisa_P.Text = Dspickupdetails.Tables[0].Rows[0]["pcc010"].ToString();
            txt5paisa_P.Text = Dspickupdetails.Tables[0].Rows[0]["pcc05"].ToString();

            txtTwoThousandRupee_M.Text = Dspickupdetails.Tables[0].Rows[0]["MUTILATED_N_2000"].ToString();
            txtThousandRupee_M.Text = Dspickupdetails.Tables[0].Rows[0]["MUTILATED_N_1000"].ToString();
            txtFiveHundradeRupee_M.Text = Dspickupdetails.Tables[0].Rows[0]["MUTILATED_N_500"].ToString();
            txtHundredRupee_M.Text = Dspickupdetails.Tables[0].Rows[0]["MUTILATED_N_100"].ToString();
            txtFiftyRupee_M.Text = Dspickupdetails.Tables[0].Rows[0]["MUTILATED_N_50"].ToString();
            txtTwentyRupee_M.Text = Dspickupdetails.Tables[0].Rows[0]["MUTILATED_N_20"].ToString();
            txtTenRupee_M.Text = Dspickupdetails.Tables[0].Rows[0]["MUTILATED_N_10"].ToString();
            txtFiveRupee_M.Text = Dspickupdetails.Tables[0].Rows[0]["MUTILATED_N_5"].ToString();
            txtTwoRupee_M.Text = Dspickupdetails.Tables[0].Rows[0]["MUTILATED_N_2"].ToString();
            txtOneRupee_M.Text = Dspickupdetails.Tables[0].Rows[0]["MUTILATED_N_1"].ToString();
            txt20Coin_M.Text = Dspickupdetails.Tables[0].Rows[0]["MUTILATED_C_20Rupee"].ToString();
            txt10Coin_M.Text = Dspickupdetails.Tables[0].Rows[0]["MUTILATED_C_10"].ToString();
            txt5Coin_M.Text = Dspickupdetails.Tables[0].Rows[0]["MUTILATED_C_5"].ToString();
            txt2Coin_M.Text = Dspickupdetails.Tables[0].Rows[0]["MUTILATED_C_2"].ToString();
            txt1Coin_M.Text = Dspickupdetails.Tables[0].Rows[0]["MUTILATED_C_1"].ToString();
            txt50paisa_M.Text = Dspickupdetails.Tables[0].Rows[0]["MUTILATED_C_50"].ToString();
            txt25paisa_M.Text = Dspickupdetails.Tables[0].Rows[0]["MUTILATED_C_25"].ToString();
            txt20paisa_M.Text = Dspickupdetails.Tables[0].Rows[0]["MUTILATED_C_020"].ToString();
            txt10paisa_M.Text = Dspickupdetails.Tables[0].Rows[0]["MUTILATED_C_010"].ToString();
            txt5paisa_M.Text = Dspickupdetails.Tables[0].Rows[0]["MUTILATED_C_05"].ToString();


            txtTwoThousandRupee_CF.Text = Dspickupdetails.Tables[0].Rows[0]["COUNTERFEIT_N_2000"].ToString();
            txtThousandRupee_CF.Text = Dspickupdetails.Tables[0].Rows[0]["COUNTERFEIT_N_1000"].ToString();
            txtFiveHundradeRupee_CF.Text = Dspickupdetails.Tables[0].Rows[0]["COUNTERFEIT_N_500"].ToString();
            txtHundredRupee_CF.Text = Dspickupdetails.Tables[0].Rows[0]["COUNTERFEIT_N_100"].ToString();
            txtFiftyRupee_CF.Text = Dspickupdetails.Tables[0].Rows[0]["COUNTERFEIT_N_50"].ToString();
            txtTwentyRupee_CF.Text = Dspickupdetails.Tables[0].Rows[0]["COUNTERFEIT_N_20"].ToString();
            txtTenRupee_CF.Text = Dspickupdetails.Tables[0].Rows[0]["COUNTERFEIT_N_10"].ToString();
            txtFiveRupee_CF.Text = Dspickupdetails.Tables[0].Rows[0]["COUNTERFEIT_N_5"].ToString();
            txtTwoRupee_CF.Text = Dspickupdetails.Tables[0].Rows[0]["COUNTERFEIT_N_2"].ToString();
            txtOneRupee_CF.Text = Dspickupdetails.Tables[0].Rows[0]["COUNTERFEIT_N_1"].ToString();
            txt20Coin_CF.Text = Dspickupdetails.Tables[0].Rows[0]["COUNTERFEIT_C_20Rupee"].ToString();
            txt10Coin_CF.Text = Dspickupdetails.Tables[0].Rows[0]["COUNTERFEIT_C_10"].ToString();
            txt5Coin_CF.Text = Dspickupdetails.Tables[0].Rows[0]["COUNTERFEIT_C_5"].ToString();
            txt2Coin_CF.Text = Dspickupdetails.Tables[0].Rows[0]["COUNTERFEIT_C_2"].ToString();
            txt1Coin_CF.Text = Dspickupdetails.Tables[0].Rows[0]["COUNTERFEIT_C_1"].ToString();
            txt50paisa_CF.Text = Dspickupdetails.Tables[0].Rows[0]["COUNTERFEIT_C_50"].ToString();
            txt25paisa_CF.Text = Dspickupdetails.Tables[0].Rows[0]["COUNTERFEIT_C_25"].ToString();
            txt20paisa_CF.Text = Dspickupdetails.Tables[0].Rows[0]["COUNTERFEIT_C_020"].ToString();
            txt10paisa_CF.Text = Dspickupdetails.Tables[0].Rows[0]["COUNTERFEIT_C_010"].ToString();
            txt5paisa_CF.Text = Dspickupdetails.Tables[0].Rows[0]["COUNTERFEIT_C_05"].ToString();

            txtTwoThousandRupee_Short.Text = Dspickupdetails.Tables[0].Rows[0]["SHORT_N_2000"].ToString();
            txtThousandRupee_Short.Text = Dspickupdetails.Tables[0].Rows[0]["SHORT_N_1000"].ToString();
            txtFiveHundradeRupee_Short.Text = Dspickupdetails.Tables[0].Rows[0]["SHORT_N_500"].ToString();
            txtHundredRupee_Short.Text = Dspickupdetails.Tables[0].Rows[0]["SHORT_N_100"].ToString();
            txtFiftyRupee_Short.Text = Dspickupdetails.Tables[0].Rows[0]["SHORT_N_50"].ToString();
            txtTwentyRupee_Short.Text = Dspickupdetails.Tables[0].Rows[0]["SHORT_N_20"].ToString();
            txtTenRupee_Short.Text = Dspickupdetails.Tables[0].Rows[0]["SHORT_N_10"].ToString();
            txtFiveRupee_Short.Text = Dspickupdetails.Tables[0].Rows[0]["SHORT_N_5"].ToString();
            txtTwoRupee_Short.Text = Dspickupdetails.Tables[0].Rows[0]["SHORT_N_2"].ToString();
            txtOneRupee_Short.Text = Dspickupdetails.Tables[0].Rows[0]["SHORT_N_1"].ToString();
            txt20Coin_Short.Text = Dspickupdetails.Tables[0].Rows[0]["SHORT_C_20Rupee"].ToString();
            txt10Coin_Short.Text = Dspickupdetails.Tables[0].Rows[0]["SHORT_C_10"].ToString();
            txt5Coin_Short.Text = Dspickupdetails.Tables[0].Rows[0]["SHORT_C_5"].ToString();
            txt2Coin_Short.Text = Dspickupdetails.Tables[0].Rows[0]["SHORT_C_2"].ToString();
            txt1Coin_Short.Text = Dspickupdetails.Tables[0].Rows[0]["SHORT_C_1"].ToString();
            txt50paisa_Short.Text = Dspickupdetails.Tables[0].Rows[0]["SHORT_C_50"].ToString();
            txt25paisa_Short.Text = Dspickupdetails.Tables[0].Rows[0]["SHORT_C_25"].ToString();
            txt20paisa_Short.Text = Dspickupdetails.Tables[0].Rows[0]["SHORT_C_020"].ToString();
            txt10paisa_Short.Text = Dspickupdetails.Tables[0].Rows[0]["SHORT_C_010"].ToString();
            txt5paisa_Short.Text = Dspickupdetails.Tables[0].Rows[0]["SHORT_C_05"].ToString();


            txtTwoThousandRupee_Excess.Text = Dspickupdetails.Tables[0].Rows[0]["EXCESS_N_2000"].ToString();
            txtThousandRupee_Excess.Text = Dspickupdetails.Tables[0].Rows[0]["EXCESS_N_1000"].ToString();
            txtFiveHundradeRupee_Excess.Text = Dspickupdetails.Tables[0].Rows[0]["EXCESS_N_500"].ToString();
            txtHundredRupee_Excess.Text = Dspickupdetails.Tables[0].Rows[0]["EXCESS_N_100"].ToString();
            txtFiftyRupee_Excess.Text = Dspickupdetails.Tables[0].Rows[0]["EXCESS_N_50"].ToString();
            txtTwentyRupee_Excess.Text = Dspickupdetails.Tables[0].Rows[0]["EXCESS_N_20"].ToString();
            txtTenRupee_Excess.Text = Dspickupdetails.Tables[0].Rows[0]["EXCESS_N_10"].ToString();
            txtFiveRupee_Excess.Text = Dspickupdetails.Tables[0].Rows[0]["EXCESS_N_5"].ToString();
            txtTwoRupee_Excess.Text = Dspickupdetails.Tables[0].Rows[0]["EXCESS_N_2"].ToString();
            txtOneRupee_Excess.Text = Dspickupdetails.Tables[0].Rows[0]["EXCESS_N_1"].ToString();
            txt20Coin_Excess.Text = Dspickupdetails.Tables[0].Rows[0]["EXCESS_C_20Rupee"].ToString();
            txt10Coin_Excess.Text = Dspickupdetails.Tables[0].Rows[0]["EXCESS_C_10"].ToString();
            txt5Coin_Excess.Text = Dspickupdetails.Tables[0].Rows[0]["EXCESS_C_5"].ToString();
            txt2Coin_Excess.Text = Dspickupdetails.Tables[0].Rows[0]["EXCESS_C_2"].ToString();
            txt1Coin_Excess.Text = Dspickupdetails.Tables[0].Rows[0]["EXCESS_C_1"].ToString();
            txt50paisa_Excess.Text = Dspickupdetails.Tables[0].Rows[0]["EXCESS_C_50"].ToString();
            txt25paisa_Excess.Text = Dspickupdetails.Tables[0].Rows[0]["EXCESS_C_25"].ToString();
            txt20paisa_Excess.Text = Dspickupdetails.Tables[0].Rows[0]["EXCESS_C_020"].ToString();
            txt10paisa_Excess.Text = Dspickupdetails.Tables[0].Rows[0]["EXCESS_C_010"].ToString();
            txt5paisa_Excess.Text = Dspickupdetails.Tables[0].Rows[0]["EXCESS_C_05"].ToString();


            txtTwoThousandRupee_DRP.SelectedIndex = Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["CASHTYPEID_N_2000"]);
            txtThousandRupee_DRP.SelectedIndex = Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["CASHTYPEID_N_1000"]);
            txtFiveHundradeRupee_DRP.SelectedIndex = Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["CASHTYPEID_N_500"]);
            txtHundredRupee_DRP.SelectedIndex = Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["CASHTYPEID_N_100"]);
            txtFiftyRupee_DRP.SelectedIndex =Convert.ToInt32( Dspickupdetails.Tables[0].Rows[0]["CASHTYPEID_N_50"]);
            txtTwentyRupee_DRP.SelectedIndex =Convert.ToInt32( Dspickupdetails.Tables[0].Rows[0]["CASHTYPEID_N_20"]);
            txtTenRupee_DRP.SelectedIndex = Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["CASHTYPEID_N_10"]);
            txtFiveRupee_DRP.SelectedIndex = Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["CASHTYPEID_N_5"]);
            txtTwoRupee_DRP.SelectedIndex =Convert.ToInt32( Dspickupdetails.Tables[0].Rows[0]["CASHTYPEID_N_2"]);
            txtOneRupee_DRP.SelectedIndex =Convert.ToInt32( Dspickupdetails.Tables[0].Rows[0]["CASHTYPEID_C_1"]);
            txt20Coin_DRP.SelectedIndex = Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["CASHTYPEID_C_20Rupee"]);
            txt10Coin_DRP.SelectedIndex = Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["CASHTYPEID_C_10"]);
            txt5Coin_DRP.SelectedIndex =Convert.ToInt32( Dspickupdetails.Tables[0].Rows[0]["CASHTYPEID_C_5"]);
            txt2Coin_DRP.SelectedIndex =Convert.ToInt32( Dspickupdetails.Tables[0].Rows[0]["CASHTYPEID_C_2"]);
            txt1Coin_DRP.SelectedIndex =Convert.ToInt32( Dspickupdetails.Tables[0].Rows[0]["CASHTYPEID_C_1"]);
            txt50paisa_DRP.SelectedIndex =Convert.ToInt32( Dspickupdetails.Tables[0].Rows[0]["CASHTYPEID_C_50"]);
            txt25paisa_DRP.SelectedIndex =Convert.ToInt32( Dspickupdetails.Tables[0].Rows[0]["CASHTYPEID_C_25"]);
            txt20paisa_DRP.SelectedIndex = Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["CASHTYPEID_C_020"]);
            txt10paisa_DRP.SelectedIndex =Convert.ToInt32( Dspickupdetails.Tables[0].Rows[0]["CASHTYPEID_C_010"]);
            txt5paisa_DRP.SelectedIndex = Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["CASHTYPEID_C_05"]);

            DateTime a = Convert.ToDateTime(Dspickupdetails.Tables[0].Rows[0]["addedon"]);
            Session["addedon"] = a.ToString("dd/MM/yyyy");
            Session["addedonTime"] = a.ToString("HH:mm");
            lblpickupTime.Text = a.ToString("HH:mm");

            datepicker.Text = Dspickupdetails.Tables[0].Rows[0]["StartDate"].ToString();
            timepicker.Text = Dspickupdetails.Tables[0].Rows[0]["StartTime"].ToString();

            txtCameraNo.Text = Dspickupdetails.Tables[0].Rows[0]["camerano"].ToString();
            txtRemarks.Text = Dspickupdetails.Tables[0].Rows[0]["cashprocessing_remarks"].ToString();
            Session["chkClickonGrid"] = "1";

            int denom2000 = Convert.ToInt32(txtTwoThousandRupee_Short.Text) + Convert.ToInt32(txtTwoThousandRupee_Excess.Text) + Convert.ToInt32(txtTwoThousandRupee_M.Text) + Convert.ToInt32(txtTwoThousandRupee_CF.Text);
            txtTwoThousandRupee_TA.Text = (denom2000 * 2000).ToString();
            txtTwoThousandRupee_TP.Text = denom2000.ToString();

            int denom500 = Convert.ToInt32(txtFiveHundradeRupee_Short.Text) + Convert.ToInt32(txtFiveHundradeRupee_Excess.Text) + Convert.ToInt32(txtFiveHundradeRupee_M.Text) + Convert.ToInt32(txtFiveHundradeRupee_CF.Text);
            txtFiveHundradeRupee_TA.Text = (denom500 * 500).ToString();
            txtFiveHundradeRupee_TP.Text = denom500.ToString();

            int denom200 = Convert.ToInt32(txtThousandRupee_Short.Text) + Convert.ToInt32(txtThousandRupee_Excess.Text) + Convert.ToInt32(txtThousandRupee_M.Text) + Convert.ToInt32(txtThousandRupee_CF.Text);
            txtThousandRupee_TA.Text = (denom200 * 200).ToString();
            txtThousandRupee_TP.Text = denom200.ToString();

            int denom100 = Convert.ToInt32(txtHundredRupee_Short.Text) + Convert.ToInt32(txtHundredRupee_Excess.Text) + Convert.ToInt32(txtHundredRupee_M.Text) + Convert.ToInt32(txtHundredRupee_CF.Text);
            txtHundredRupee_TA.Text = (denom100 * 100).ToString();
            txtHundredRupee_TP.Text = denom100.ToString();

            int denom50 = Convert.ToInt32(txtFiftyRupee_Short.Text) + Convert.ToInt32(txtFiftyRupee_Excess.Text) + Convert.ToInt32(txtFiftyRupee_M.Text) + Convert.ToInt32(txtFiftyRupee_CF.Text);
            txtFiftyRupee_TA.Text = (denom50 * 50).ToString();
            txtFiftyRupee_TP.Text = denom50.ToString();

            int denom20 = Convert.ToInt32(txtTwentyRupee_Short.Text) + Convert.ToInt32(txtTwentyRupee_Excess.Text) + Convert.ToInt32(txtTwentyRupee_M.Text) + Convert.ToInt32(txtTwentyRupee_CF.Text);
            txtTwentyRupee_TA.Text = (denom20 * 20).ToString();
            txtTwentyRupee_TP.Text = denom20.ToString();

            int denom10 = Convert.ToInt32(txtTenRupee_Short.Text) + Convert.ToInt32(txtTenRupee_Excess.Text) + Convert.ToInt32(txtTenRupee_M.Text) + Convert.ToInt32(txtTenRupee_CF.Text);
            txtTenRupee_TA.Text = (denom10 * 10).ToString();
            txtTenRupee_TP.Text = denom10.ToString();

            int denom5 = Convert.ToInt32(txtFiveRupee_Short.Text) + Convert.ToInt32(txtFiveRupee_Excess.Text) + Convert.ToInt32(txtFiveRupee_M.Text) + Convert.ToInt32(txtFiveRupee_CF.Text);
            txtFiveRupee_TA.Text = (denom5 * 5).ToString();
            txtFiveRupee_TP.Text = denom5.ToString();

            int denom2 = Convert.ToInt32(txtTwoRupee_Short.Text) + Convert.ToInt32(txtTwoRupee_Excess.Text) + Convert.ToInt32(txtTwoRupee_M.Text) + Convert.ToInt32(txtTwoRupee_CF.Text);
            txtTwoRupee_TA.Text = (denom2 * 2).ToString();
            txtTwoRupee_TP.Text = denom2.ToString();

            int denom1 = Convert.ToInt32(txtOneRupee_Short.Text) + Convert.ToInt32(txtOneRupee_Excess.Text) + Convert.ToInt32(txtOneRupee_M.Text) + Convert.ToInt32(txtOneRupee_CF.Text);
            txtOneRupee_TA.Text = (denom1 * 1).ToString();
            txtOneRupee_TP.Text = denom1.ToString();

            int denom20Coin = Convert.ToInt32(txt20Coin_Short.Text) + Convert.ToInt32(txt20Coin_Excess.Text) + Convert.ToInt32(txt20Coin_M.Text) + Convert.ToInt32(txt20Coin_CF.Text);
            txt20Coin_TA.Text = (denom20Coin * 20).ToString();
            txt20Coin_TP.Text = denom20Coin.ToString();

            int denom10Coin = Convert.ToInt32(txt10Coin_Short.Text) + Convert.ToInt32(txt10Coin_Excess.Text) + Convert.ToInt32(txt10Coin_M.Text) + Convert.ToInt32(txt10Coin_CF.Text);
            txt10Coin_TA.Text = (denom10Coin * 10).ToString();
            txt10Coin_TP.Text = denom10Coin.ToString();

            int denom5Coin = Convert.ToInt32(txt5Coin_Short.Text) + Convert.ToInt32(txt5Coin_Excess.Text) + Convert.ToInt32(txt5Coin_M.Text) + Convert.ToInt32(txt5Coin_CF.Text);
            txt5Coin_TA.Text = (denom5Coin * 5).ToString();
            txt5Coin_TP.Text = denom5Coin.ToString();

            int denom2Coin = Convert.ToInt32(txt2Coin_Short.Text) + Convert.ToInt32(txt2Coin_Excess.Text) + Convert.ToInt32(txt2Coin_M.Text) + Convert.ToInt32(txt2Coin_CF.Text);
            txt2Coin_TA.Text = (denom2Coin * 2).ToString();
            txt2Coin_TP.Text = denom2Coin.ToString();

            int denom1Coin = Convert.ToInt32(txt1Coin_Short.Text) + Convert.ToInt32(txt1Coin_Excess.Text) + Convert.ToInt32(txt1Coin_M.Text) + Convert.ToInt32(txt1Coin_CF.Text);
            txt1Coin_TA.Text = (denom1Coin * 1).ToString();
            txt1Coin_TP.Text = denom1Coin.ToString();
			
			var saveVisible = Dspickupdetails.Tables[0].Rows[0]["isSaveIconVisible"].ToString();
			if (saveVisible == "1")
			{
				btnSave.Enabled = true;
				MessageSavebtn.Visible = false;
			}
			else
			{
				btnSave.Enabled = false;
				MessageSavebtn.Visible = true;
				MessageSavebtn.Text = "Disc. Entry save not allowed since EOD completed for the day.";
			}



            //if (txtTwoThousandRupee_Excess.Text != "0")
            //{
            //    txtTwoThousandRupee_TP.Text = txtTwoThousandRupee_Excess.Text;
            //    int denom2000 = Convert.ToInt32(txtTwoThousandRupee_Excess.Text);
            //    txtTwoThousandRupee_TA.Text = (2000 * denom2000).ToString();
            //}
            //else
            //{
            //    txtTwoThousandRupee_TP.Text = "0";
            //    txtTwoThousandRupee_TA.Text = "0";
            //}

            //if (txtFiveHundradeRupee_Short.Text != "0")
            //{
            //    txtFiveHundradeRupee_TP.Text = txtFiveHundradeRupee_Short.Text;
            //    int denom500 = Convert.ToInt32(txtFiveHundradeRupee_Short.Text);
            //    txtFiveHundradeRupee_TA.Text = (500 * denom500).ToString();
            //}
            //else
            //{
            //    txtFiveHundradeRupee_TP.Text = "0";
            //    txtFiveHundradeRupee_TA.Text = "0";
            //}


            //if (txtFiveHundradeRupee_Excess.Text != "0")
            //{
            //    txtFiveHundradeRupee_TP.Text = txtFiveHundradeRupee_Excess.Text;
            //    int denom500 = Convert.ToInt32(txtFiveHundradeRupee_Excess.Text);
            //    txtFiveHundradeRupee_TA.Text = (500 * denom500).ToString();
            //}
            //else
            //{
            //    txtFiveHundradeRupee_TP.Text = "0";
            //    txtFiveHundradeRupee_TA.Text = "0";
            //}

            //if (txtThousandRupee_Short.Text != "0")
            //{
            //    txtThousandRupee_TP.Text = txtThousandRupee_Short.Text;
            //    int denom200 = Convert.ToInt32(txtThousandRupee_Short.Text);
            //    txtThousandRupee_TA.Text = (200 * denom200).ToString();
            //}
            //else
            //{
            //    txtThousandRupee_TP.Text = "0";
            //    txtThousandRupee_TA.Text = "0";
            //}
            //if (txtThousandRupee_Excess.Text != "0")
            //{
            //    txtThousandRupee_TP.Text = txtThousandRupee_Excess.Text;
            //    int denom200 = Convert.ToInt32(txtThousandRupee_Excess.Text);
            //    txtThousandRupee_TA.Text = (200 * denom200).ToString();
            //}
            //else
            //{
            //    txtThousandRupee_TP.Text = "0";
            //    txtThousandRupee_TA.Text = "0";
            //}


            //if (txtHundredRupee_Short.Text != "0")
            //{
            //    txtHundredRupee_TP.Text = txtHundredRupee_Short.Text;
            //    int denom100 = Convert.ToInt32(txtHundredRupee_Short.Text);
            //    txtHundredRupee_TA.Text = (100 * denom100).ToString();
            //}
            //else
            //{
            //    txtHundredRupee_TP.Text = "0";
            //    txtHundredRupee_TA.Text = "0";
            //}
            //if (txtHundredRupee_Excess.Text != "0")
            //{
            //    txtHundredRupee_TP.Text = txtHundredRupee_Excess.Text;
            //    int denom100 = Convert.ToInt32(txtHundredRupee_Excess.Text);
            //    txtHundredRupee_TA.Text = (100 * denom100).ToString();
            //}
            //else
            //{
            //    txtHundredRupee_TP.Text = "0";
            //    txtHundredRupee_TA.Text = "0";
            //}

            //if (txtFiftyRupee_Short.Text != "0")
            //{
            //    txtFiftyRupee_TP.Text = txtFiftyRupee_Short.Text;
            //    int denom50 = Convert.ToInt32(txtFiftyRupee_Short.Text);
            //    txtFiftyRupee_TA.Text = (50 * denom50).ToString();
            //}
            //else
            //{
            //    txtFiftyRupee_TP.Text = "0";
            //    txtFiftyRupee_TA.Text = "0";
            //}

            //if (txtFiftyRupee_Excess.Text != "0")
            //{
            //    txtFiftyRupee_TP.Text = txtFiftyRupee_Excess.Text;
            //    int denom50 = Convert.ToInt32(txtFiftyRupee_Excess.Text);
            //    txtFiftyRupee_TA.Text = (50 * denom50).ToString();
            //}
            //else
            //{
            //    txtFiftyRupee_TP.Text = "0";
            //    txtFiftyRupee_TA.Text = "0";
            //}

            //if (txtTwentyRupee_Short.Text != "0")
            //{
            //    txtTwentyRupee_TP.Text = txtTwentyRupee_Short.Text;
            //    int denom20 = Convert.ToInt32(txtTwentyRupee_Short.Text);
            //    txtTwentyRupee_TA.Text = (20 * denom20).ToString();
            //}
            //else
            //{
            //    txtTwentyRupee_TP.Text = "0";
            //    txtTwentyRupee_TA.Text = "0";
            //}

            //if (txtTwentyRupee_Excess.Text != "0")
            //{
            //    txtTwentyRupee_TP.Text = txtTwentyRupee_Excess.Text;
            //    int denom20 = Convert.ToInt32(txtTwentyRupee_Excess.Text);
            //    txtTwentyRupee_TA.Text = (20 * denom20).ToString();
            //}
            //else
            //{
            //    txtTwentyRupee_TP.Text = "0";
            //    txtTwentyRupee_TA.Text = "0";
            //}

            //if (txtTenRupee_Short.Text != "0")
            //{
            //    txtTenRupee_TP.Text = txtTenRupee_Short.Text;
            //    int denom10 = Convert.ToInt32(txtTenRupee_Short.Text);
            //    txtTenRupee_TA.Text = (10 * denom10).ToString();

            //}
            //else
            //{
            //    txtTenRupee_TP.Text = "0";
            //    txtTenRupee_TA.Text = "0";
            //}
            //if (txtTenRupee_Excess.Text != "0")
            //{
            //    txtTenRupee_TP.Text = txtTenRupee_Excess.Text;
            //    int denom10 = Convert.ToInt32(txtTenRupee_Excess.Text);
            //    txtTenRupee_TA.Text = (10 * denom10).ToString();
            //}
            //else
            //{
            //    txtTenRupee_TP.Text = "0";
            //    txtTenRupee_TA.Text = "0";
            //}

            //if (txtFiveRupee_Short.Text != "0")
            //{
            //    txtFiveRupee_TP.Text = txtFiveRupee_Short.Text;
            //    int denom5 = Convert.ToInt32(txtFiveRupee_Short.Text);
            //    txtFiveRupee_TA.Text = (5 * denom5).ToString();
            //}
            //else
            //{
            //    txtFiveRupee_TP.Text = "0";
            //    txtFiveRupee_TA.Text = "0";
            //}
            //if (txtFiveRupee_Excess.Text != "0")
            //{
            //    txtFiveRupee_TP.Text = txtFiveRupee_Excess.Text;
            //    int denom5 = Convert.ToInt32(txtFiveRupee_Excess.Text);
            //    txtFiveRupee_TA.Text = (5 * denom5).ToString();
            //}
            //else
            //{
            //    txtFiveRupee_TP.Text = "0";
            //    txtFiveRupee_TA.Text = "0";
            //}
            //if (txtTwoRupee_Short.Text != "0")
            //{
            //    txtTwoRupee_TP.Text = txtTwoRupee_Short.Text;
            //    int denom2 = Convert.ToInt32(txtTwoRupee_Short.Text);
            //    txtTwoRupee_TA.Text = (2 * denom2).ToString();
            //}
            //else
            //{
            //    txtTwoRupee_TP.Text = "0";
            //    txtTwoRupee_TA.Text = "0";
            //}
            //if (txtTwoRupee_Excess.Text != "0")
            //{
            //    txtTwoRupee_TP.Text = txtTwoRupee_Excess.Text;
            //    int denom2 = Convert.ToInt32(txtTwoRupee_Excess.Text);
            //    txtTwoRupee_TA.Text = (2 * denom2).ToString();
            //}
            //else
            //{
            //    txtTwoRupee_TP.Text = "0";
            //    txtTwoRupee_TA.Text = "0";
            //}
            //if (txtOneRupee_Short.Text != "0")
            //{
            //    txtOneRupee_TP.Text = txtOneRupee_Short.Text;
            //    int denom1 = Convert.ToInt32(txtOneRupee_Short.Text);
            //    txtOneRupee_TA.Text = (1 * denom1).ToString();
            //}
            //else
            //{
            //    txtOneRupee_TP.Text = "0";
            //    txtOneRupee_TA.Text = "0";
            //}
            //if (txtOneRupee_Excess.Text != "0")
            //{
            //    txtOneRupee_TP.Text = txtOneRupee_Excess.Text;
            //    int denom1 = Convert.ToInt32(txtOneRupee_Excess.Text);
            //    txtOneRupee_TA.Text = (1 * denom1).ToString();
            //}
            //else
            //{
            //    txtOneRupee_TP.Text = "0";
            //    txtOneRupee_TA.Text = "0";
            //}

            ClientScript.RegisterStartupScript(GetType(), "Javascript", "javascript:CalPhyamt();Cal_M();Cal_CF();Cal_Short();Cal_Excess();Cal_TotalAmount(); Cal_TP();", true);

            //ClientScript.RegisterStartupScript(GetType(), "Javascript", "javascript:CalPhyamt();Cal_M();Cal_CF();Cal_Short();Cal_Excess();Cal_TotalAmount();Validate2000Amt();ValidateAmount();ValidateAmount500();ValidateAmount100();ValidateAmount50();ValidateAmount20();ValidateAmount10();ValidateAmount5();ValidateAmount2();ValidateAmount1();; ValidateAmountCoin10();ValidateAmountCoin5() ;ValidateAmountCoin22();ValidateAmountCoin1() ;ValidateAmountCoin50() ;ValidateAmountCoin25() ;ValidateAmountCoin20() ;ValidateAmountCoin10Paisa() ;ValidateAmountCoin5Paisa() ; Cal_TP();", true);

        }
    }

    public void SetValue(DataSet Dspickupdetails)
    {
      
        lblDepSlpNo.Text = Dspickupdetails.Tables[0].Rows[0]["depslipno"].ToString();
        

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


    protected void GridStopName1_Sorting(object sender, GridViewSortEventArgs e)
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
                GridStopName1.DataSource = _DGStopName;

                GridStopName1.DataBind();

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
       BindGridStopName();
        //DataTable dt;
        ////if (_DGStopName.Rows.Count > 0)
        ////{
        ////    dt = _DGStopName;
        ////}
        ////else
        ////{
        //DateTime dt1;
        //dt1 = Convert.ToDateTime("01/01/2013");

        //String a;
        //a = Convert.ToString(dt1).ToString();
        //    objCDP = new CDPService();
        //    DataSet dsstopname = objCDP.GetSealNoForCashProcessing(_Br, a, _billtocust, _cust, _routeid, _stopnm, _Depslip, _scrachno, _pickamount, _sealnum, "", _flag);
        //    //DataSet dsstopname = objCDP.GetStopsnames(_StopsQuery, _depquery, _flag);
        //    _DGStopName = dsstopname.Tables[0];
        //    dt = _DGStopName;

        ////}
        //_DGStopName = dt;
        //GridStopName.DataSource = _DGStopName;

        //GridStopName.DataBind();
    }
	 public void BindGridStopName()
    {
        ClearOtherControls();
        Session["chkClickonGrid"] = "0";

        if (string.IsNullOrEmpty(Session["branchids"] + ""))
        {
            Session["branchids"] = "1,41,3,66,7,8,9,4,5,10,11,77,9,11,15,45,56,76,23";
            branchids = Session["branchids"] + "";
        }
        else
        {
            branchids = Session["branchids"] + "";
            int intuserid = Convert.ToInt16(Session["UserId"]);
            objCDP = new CDPService();
            DataSet dsbranchids = objCDP.GetsharinhBranch(intuserid);
            if (dsbranchids.Tables[0].Rows.Count > 0)
            {
                String strSharingBranchName = dsbranchids.Tables[0].Rows[0]["sharingbranchid"].ToString();

                if (!string.IsNullOrEmpty(strSharingBranchName))
                    {
                        branchids = string.Concat(branchids,",", strSharingBranchName);
                    }
            
			}

        }


        _ListingScreen = "";
        TextReadandClear();

        objCDP = new CDPService();
        stopsSearch = new StringBuilder();
        searchDep = new StringBuilder();
        stopsSearch.Append("and");
        searchDep.Append("and");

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
            _billtocust = ddlBillingCustomer.SelectedValue;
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
            _Dt = Convert.ToString(DateTime.UtcNow.Date);
        }

        if (txtDepSlipNo.Text.Trim() != string.Empty)
        {
            //searchDep.Append(" T_CdpStopEntry.depslipno LIKE '%" + txtDepSlipNo.Text + "%'" + " and ");
            _Depslip = txtDepSlipNo.Text;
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
            _pickamount = txtpickupAmount.Text;

        }
        else
        {
            _pickamount = "";
        }
        if (txtSealNo.Text.Trim() != string.Empty)
        {
            // searchDep.Append(" T_CdpStopEntry.sealno LIKE '%" + txtSealNo.Text + "%'" + " and ");
            _sealnum = txtSealNo.Text;
        }
        else
        {
            _sealnum = "";
        }
        _CCV_NONCCV = this.ddlccvnonccv.SelectedItem.Text;

        _flag = "ADD";



        if (isLoginFirst == "NO" && _Br > 0)
        {

            branchids = _Br.ToString();
        }

        DataSet dsstopname = objCDP.GetSealNoForCashProcessing(_Br, _Dt, _billtocust, _cust, _routeid, _stopnm, _Depslip, _scrachno, _pickamount, _sealnum, branchids, "ADD", _CCV_NONCCV);
        //DataSet dsstopname1 = objCDP.GetSealNoForCashProcessingCompleted(_Br, _Dt, _billtocust, _cust, _routeid, _stopnm, _Depslip, _scrachno, _pickamount, _sealnum, branchids, "ADD");

        if (dsstopname.Tables[0].Rows.Count > 0)
        {    //pending grid
            _DGStopName = dsstopname.Tables[0];
            GridStopName.DataSource = _DGStopName;

            GridStopName.DataBind();

        }
        else
        {

            GridStopName.DataSource = null;
            GridStopName.DataBind();

        }
        //if (dsstopname1.Tables[0].Rows.Count > 0)
        //{
        //    //completed grid
        //    _DGStopName = dsstopname1.Tables[0];
        //    GridStopName1.DataSource = _DGStopName;

        //    GridStopName1.DataBind();

        //}
        //else
        //{

        //    GridStopName1.DataSource = null;
        //    GridStopName1.DataBind();

        //}


        dsstopname.Clear();
        ClrControl();
        objCDP = null;
        

    }

    public void BindCompeleteGridStopName()
    {
        ClearOtherControls();
        Session["chkClickonGrid"] = "0";

        if (string.IsNullOrEmpty(Session["branchids"] + ""))
        {
            Session["branchids"] = "1,41,3,66,7,8,9,4,5,10,11,77,9,11,15,45,56,76,23";
            branchids = Session["branchids"] + "";
        }
        else
        {
            branchids = Session["branchids"] + "";
            int intuserid = Convert.ToInt16(Session["UserId"]);
            objCDP = new CDPService();
            DataSet dsbranchids = objCDP.GetsharinhBranch(intuserid);
            if (dsbranchids.Tables[0].Rows.Count > 0)
            {
                String strSharingBranchName = dsbranchids.Tables[0].Rows[0]["sharingbranchid"].ToString();

                if (!string.IsNullOrEmpty(strSharingBranchName))
                    {
                        branchids = string.Concat(branchids,",", strSharingBranchName);
                    }
            
			}

        }


        _ListingScreen = "";
        TextReadandClear();

        objCDP = new CDPService();
        stopsSearch = new StringBuilder();
        searchDep = new StringBuilder();
        stopsSearch.Append("and");
        searchDep.Append("and");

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
            _billtocust = ddlBillingCustomer.SelectedValue;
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
            _Dt = Convert.ToString(DateTime.UtcNow.Date);
        }

        if (txtDepSlipNo.Text.Trim() != string.Empty)
        {
            //searchDep.Append(" T_CdpStopEntry.depslipno LIKE '%" + txtDepSlipNo.Text + "%'" + " and ");
            _Depslip = txtDepSlipNo.Text;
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
            _pickamount = txtpickupAmount.Text;

        }
        else
        {
            _pickamount = "";
        }
        if (txtSealNo.Text.Trim() != string.Empty)
        {
            // searchDep.Append(" T_CdpStopEntry.sealno LIKE '%" + txtSealNo.Text + "%'" + " and ");
            _sealnum = txtSealNo.Text;
        }
        else
        {
            _sealnum = "";
        }

        _flag = "ADD";



        if (isLoginFirst == "NO" && _Br > 0)
        {

            branchids = _Br.ToString();
        }

        _CCV_NONCCV = this.ddlccvnonccv.SelectedItem.Text;

        //DataSet dsstopname = objCDP.GetSealNoForCashProcessing(_Br, _Dt, _billtocust, _cust, _routeid, _stopnm, _Depslip, _scrachno, _pickamount, _sealnum, branchids, "ADD");
        DataSet dsstopname1 = objCDP.GetSealNoForCashProcessingCompleted(_Br, _Dt, _billtocust, _cust, _routeid, _stopnm, _Depslip, _scrachno, _pickamount, _sealnum, branchids, "ADD",_CCV_NONCCV);

        //if (dsstopname.Tables[0].Rows.Count > 0)
        //{    //pending grid
        //    _DGStopName = dsstopname.Tables[0];
        //    GridStopName.DataSource = _DGStopName;

        //    GridStopName.DataBind();

        //}
        //else
        //{

        //    GridStopName.DataSource = null;
        //    GridStopName.DataBind();

        //}
        if (dsstopname1.Tables[0].Rows.Count > 0)
        {
            //completed grid
            _DGStopName = dsstopname1.Tables[0];
            GridStopName1.DataSource = _DGStopName;

            GridStopName1.DataBind();

        }
        else
        {

            GridStopName1.DataSource = null;
            GridStopName1.DataBind();

        }


        dsstopname1.Clear();
        ClrControl();
        objCDP = null;
        
    }

    public void BindGridStopNamefromStopentrypage()
    {
        ClearOtherControls();
        Session["chkClickonGrid"] = "0";

        if (string.IsNullOrEmpty(Session["branchids"] + ""))
        {
            Session["branchids"] = "1,41,3,66,7,8,9,4,5,10,11,77,9,11,15,45,56,76,23";
            branchids = Session["branchids"] + "";
        }
        else
        {
            branchids = Session["branchids"] + "";
            int intuserid = Convert.ToInt16(Session["UserId"]);
            objCDP = new CDPService();
            DataSet dsbranchids = objCDP.GetsharinhBranch(intuserid);
            if (dsbranchids.Tables[0].Rows.Count > 0)
            {
                String strSharingBranchName = dsbranchids.Tables[0].Rows[0]["sharingbranchid"].ToString();

                if (!string.IsNullOrEmpty(strSharingBranchName))
                    {
                        branchids = string.Concat(branchids,",", strSharingBranchName);
                    }
				
            }

        }


        _ListingScreen = "";
        TextReadandClear();

        objCDP = new CDPService();
        stopsSearch = new StringBuilder();
        searchDep = new StringBuilder();
        stopsSearch.Append("and");
        searchDep.Append("and");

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
            _billtocust = ddlBillingCustomer.SelectedValue;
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
        //if (txtStopName.Text.Trim() != string.Empty)
        //{
        //    //stopsSearch.Append(" T_Stop.stopname LIKE '%" + txtStopName.Text + "%'" + " and ");
        //    _stopnm = txtStopName.Text;
        //}
        //else
        //{
        //    _stopnm = "";
        //}
        string stopname = Request.QueryString["stopname"].ToString();
        
        string pickupdate1 = Request.QueryString["pickupdate"].ToString();
        //string pickupdate2 = ExtractDate(pickupdate1);
        //DateTime pickupdate3 = DateTime.ParseExact(pickupdate1, "MM/dd/yyyy", null);

        //string pickupdate = Convert.ToString(pickupdate3.ToString("MM/dd/yyyy"));

        DateTime dt;

        if (DateTime.TryParseExact(pickupdate1, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out dt))
        {

            string date = Convert.ToString(dt);
            _Dt = Convert.ToDateTime(date).ToString("MM/dd/yyyy ").ToString();

            //stopsSearch.Append(" T_DailyRun.rundate='" + dd + "' and ");
        }
        else
        {
            _Dt = Convert.ToString(DateTime.UtcNow.Date);
        }

        if (txtDepSlipNo.Text.Trim() != string.Empty)
        {
            //searchDep.Append(" T_CdpStopEntry.depslipno LIKE '%" + txtDepSlipNo.Text + "%'" + " and ");
            _Depslip = txtDepSlipNo.Text;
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
            _pickamount = txtpickupAmount.Text;

        }
        else
        {
            _pickamount = "";
        }
        if (txtSealNo.Text.Trim() != string.Empty)
        {
            // searchDep.Append(" T_CdpStopEntry.sealno LIKE '%" + txtSealNo.Text + "%'" + " and ");
            _sealnum = txtSealNo.Text;
        }
        else
        {
            _sealnum = "";
        }

        _flag = "ADD";



        if (isLoginFirst == "NO" && _Br > 0)
        {

            branchids = _Br.ToString();
        }

        _CCV_NONCCV = this.ddlccvnonccv.SelectedItem.Text;

        DataSet dsstopname = objCDP.GetSealNoForCashProcessing(_Br, _Dt, _billtocust, _cust, _routeid, stopname, _Depslip, _scrachno, _pickamount, _sealnum, branchids, "ADD", _CCV_NONCCV);
        DataSet dsstopname1 = objCDP.GetSealNoForCashProcessingCompleted(_Br, _Dt, _billtocust, _cust, _routeid, stopname, _Depslip, _scrachno, _pickamount, _sealnum, branchids, "ADD", _CCV_NONCCV);

        if (dsstopname.Tables[0].Rows.Count > 0)
        {    //pending grid
            _DGStopName = dsstopname.Tables[0];
            GridStopName.DataSource = _DGStopName;

            GridStopName.DataBind();

        }
        else
        {

            GridStopName.DataSource = null;
            GridStopName.DataBind();

        }
        if (dsstopname1.Tables[0].Rows.Count > 0)
        {
            //completed grid
            _DGStopName = dsstopname1.Tables[0];
            GridStopName1.DataSource = _DGStopName;

            GridStopName1.DataBind();

        }
        else
        {

            GridStopName1.DataSource = null;
            GridStopName1.DataBind();

        }


        dsstopname.Clear();
        ClrControl();
        objCDP = null;


    }
    protected void GridStopName1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {


        GridStopName1.PageIndex = e.NewPageIndex;
       BindCompeleteGridStopName();
        //DataTable dt;
        //if (_DGStopName.Rows.Count > 0)
        //{
        //    dt = _DGStopName;
        //}
        //else
        //{

        //    DateTime dt1;
        //    dt1 = Convert.ToDateTime("01/01/2013");

        //    String a;
        //    a = Convert.ToString(dt1).ToString();
        //    objCDP = new CDPService();
        //    DataSet dsstopname = objCDP.GetSealNoForCashProcessingCompleted(_Br, a, _billtocust, _cust, _routeid, _stopnm, _Depslip, _scrachno, _pickamount, _sealnum, "", _flag);
          
        //    _DGStopName = dsstopname.Tables[0];
        //    dt = _DGStopName;

        //}
        //_DGStopName = dt;
        //GridStopName1.DataSource = _DGStopName;

        //GridStopName1.DataBind();
    }

    protected void btnSave_Click(object sender, System.EventArgs e)
        {
        CDPService objCDP = new CDPService();
        int cdpsealid = 0, pcn1000 = 0, pcn500 = 0, pcn100 = 0, pcn50 = 0, pcn20 = 0, pcn10 = 0, pcn5 = 0, pcn2 = 0, pcn1 = 0, pcc5 = 0, pcc2 = 0, pcc1 = 0,
            pcc50 = 0, pcc25 = 0, pcc010 = 0, pcc05 = 0, pcc01 = 0, pcc020 = 0, pcc20Rupee = 0, pcc10 = 0,
         physicalcash = 0, COUNTERFEIT_N_1000 = 0, COUNTERFEIT_N_500 = 0, COUNTERFEIT_N_100 = 0, COUNTERFEIT_N_50 = 0, COUNTERFEIT_N_20 = 0,
         COUNTERFEIT_N_10 = 0, COUNTERFEIT_N_5 = 0, COUNTERFEIT_N_2 = 0,COUNTERFEIT_N_1 = 0, COUNTERFEIT_C_20Rupee = 0, COUNTERFEIT_C_10 = 0, COUNTERFEIT_C_5 = 0, COUNTERFEIT_C_2 = 0,
         COUNTERFEIT_C_1 = 0, COUNTERFEIT_C_50 = 0, COUNTERFEIT_C_25 = 0, COUNTERFEIT_C_010 = 0, COUNTERFEIT_C_05 = 0, COUNTERFEIT_C_01 = 0,
         COUNTERFEIT_C_020 = 0, MUTILATED_N_1000 = 0, MUTILATED_N_500 = 0, MUTILATED_N_100 = 0, MUTILATED_N_50 = 0, MUTILATED_N_20 = 0, MUTILATED_N_10 = 0,
         MUTILATED_N_5 = 0, MUTILATED_N_2 = 0, MUTILATED_N_1 = 0, MUTILATED_C_20Rupee = 0, MUTILATED_C_10 = 0, MUTILATED_C_5 = 0, MUTILATED_C_2 = 0, MUTILATED_C_1 = 0,
         MUTILATED_C_50 = 0, MUTILATED_C_25 = 0, MUTILATED_C_010 = 0, MUTILATED_C_05 = 0, MUTILATED_C_01 = 0, MUTILATED_C_020 = 0,
          SHORT_N_1000 = 0, SHORT_N_500 = 0, SHORT_N_100 = 0, SHORT_N_50 = 0, SHORT_N_20 = 0, SHORT_N_10 = 0, SHORT_N_5 = 0, SHORT_N_2 = 0, SHORT_N_1 = 0,
          SHORT_C_20Rupee = 0, SHORT_C_10 = 0, SHORT_C_5 = 0, SHORT_C_2 = 0, SHORT_C_1 = 0, SHORT_C_50 = 0, SHORT_C_25 = 0, SHORT_C_010 = 0, SHORT_C_05 = 0, SHORT_C_01 = 0,
          SHORT_C_020 = 0, EXCESS_N_1000 = 0, EXCESS_N_500 = 0, EXCESS_N_100 = 0, EXCESS_N_50 = 0, EXCESS_N_20 = 0, EXCESS_N_10 = 0, EXCESS_N_5 = 0,
          EXCESS_N_2 = 0, EXCESS_N_1 = 0, EXCESS_C_20Rupee = 0, EXCESS_C_10 = 0, EXCESS_C_5 = 0, EXCESS_C_2 = 0, EXCESS_C_1 = 0, EXCESS_C_50 = 0, EXCESS_C_25 = 0, EXCESS_C_010 = 0, EXCESS_C_05 = 0,
          EXCESS_C_01 = 0, EXCESS_C_020 = 0, CASHTYPEID_N_1000 = 0, CASHTYPEID_N_500 = 0, CASHTYPEID_N_100 = 0, CASHTYPEID_N_50 = 0, CASHTYPEID_N_20 = 0,
          CASHTYPEID_N_10 = 0, CASHTYPEID_N_5 = 0, CASHTYPEID_N_2 = 0, CASHTYPEID_N_1 = 0, CASHTYPEID_C_20Rupee = 0, CASHTYPEID_C_10 = 0, CASHTYPEID_C_5 = 0, CASHTYPEID_C_2 = 0,
          CASHTYPEID_C_1 = 0, CASHTYPEID_C_50 = 0, CASHTYPEID_C_25 = 0, CASHTYPEID_C_020 = 0, CASHTYPEID_C_010 = 0, CASHTYPEID_C_05 = 0, CASHTYPEID_C_01 = 0,
        addedby = 0, pcn2000 = 0, COUNTERFEIT_N_2000 = 0, MUTILATED_N_2000 = 0, SHORT_N_2000 = 0, EXCESS_N_2000 = 0, CASHTYPEID_N_2000;
        String dtStartDate,StartTime = "";
        
      String camerano = "", cashprocessing_remarks = "";

        try
        {
        
            //-------------------------PhyStart---------------------------------------------------------
            if (txtTwoThousandRupee_P.Text != "")
            {
                pcn2000 = Convert.ToInt32(txtTwoThousandRupee_P.Text);
            }
            if(txtThousandRupee_P.Text != "")
            {
            pcn1000 = Convert.ToInt32(txtThousandRupee_P.Text);
            }

         
            if (txtFiveHundredRupee_P.Text != "")
            {
                pcn500 = Convert.ToInt32(txtFiveHundredRupee_P.Text);
            }

            if (txtHundredRupee_P.Text != "")
            {
                pcn100 = Convert.ToInt32(txtHundredRupee_P.Text);
            }
            if (txtFiftyRupee_P.Text != "")
            {
                pcn50 = Convert.ToInt32(txtFiftyRupee_P.Text);
            }
            if (txtTwentyRupee_P.Text != "")
            {
                pcn20 = Convert.ToInt32(txtTwentyRupee_P.Text);
            }
            if (txtTenRupee_P.Text != "")
            {
                pcn10 = Convert.ToInt32(txtTenRupee_P.Text);
            }
            if (txtFiveRupee_P.Text != "")
            {
                pcn5 = Convert.ToInt32(txtFiveRupee_P.Text);
            }
            if (txtFiveRupee_P.Text != "")
            {
                pcn2 = Convert.ToInt32(txtTwoRupee_P.Text);
            }
            if (txtFiveRupee_P.Text != "")
            {
                pcn1 = Convert.ToInt32(txtOneRupee_P.Text);
            }
            if (txt20Coin_P.Text != "")
            {
                pcc20Rupee = Convert.ToInt32(txt20Coin_P.Text);
            }
            if (txt10Coin_P.Text != "")
            {
                pcc10 = Convert.ToInt32(txt10Coin_P.Text);
            }
            if (txt5Coin_P.Text != "")
            {
                pcc5 = Convert.ToInt32(txt5Coin_P.Text);
            }
            if (txt2Coin_P.Text != "")
            {
                pcc2 = Convert.ToInt32(txt2Coin_P.Text);
            }
            if (txt1Coin_P.Text != "")
            {
                pcc1 = Convert.ToInt32(txt1Coin_P.Text);
            }
            if (txt50paisa_P.Text != "")
            {
                pcc50 = Convert.ToInt32(txt50paisa_P.Text);
            }

            if (txt25paisa_P.Text != "")
            {
                pcc25 = Convert.ToInt32(txt25paisa_P.Text);
            }
            if (txt20paisa_P.Text != "")
            {
                pcc020 = Convert.ToInt32(txt20paisa_P.Text);
            }
            if (txt10paisa_P.Text != "")
            {
                pcc010 = Convert.ToInt32(txt10paisa_P.Text);
            }
            if (txt5paisa_P.Text != "")
            {
                pcc05 = Convert.ToInt32(txt5paisa_P.Text);
            }
            if (txtTotal_P.Text != "")
            {
                physicalcash = Convert.ToInt32(txtTotal_P.Text);
            }


            //--------------------------------------------------------PhyEnd-----------------------------------
            if (txtTwoThousandRupee_CF.Text != "")
            {
                COUNTERFEIT_N_2000 = Convert.ToInt32(txtTwoThousandRupee_CF.Text);
            }
            if (txtThousandRupee_CF.Text != "")
            {
                COUNTERFEIT_N_1000 = Convert.ToInt32(txtThousandRupee_CF.Text);
            }

            if (txtFiveHundradeRupee_CF.Text != "")
            {
                COUNTERFEIT_N_500 = Convert.ToInt32(txtFiveHundradeRupee_CF.Text);
            }

            if (txtHundredRupee_CF.Text != "")
            {
                COUNTERFEIT_N_100 = Convert.ToInt32(txtHundredRupee_CF.Text);
            }
            if (txtFiftyRupee_CF.Text != "")
            {
                COUNTERFEIT_N_50 = Convert.ToInt32(txtFiftyRupee_CF.Text);
            }
            if (txtFiftyRupee_CF.Text != "")
            {
                COUNTERFEIT_N_20 = Convert.ToInt32(txtTwentyRupee_CF.Text);
            }
            if (txtTenRupee_CF.Text != "")
            {
                COUNTERFEIT_N_10 = Convert.ToInt32(txtTenRupee_CF.Text);
            }
            if (txtFiveRupee_CF.Text != "")
            {
                COUNTERFEIT_N_5 = Convert.ToInt32(txtFiveRupee_CF.Text);
            }
            if (txtFiveRupee_CF.Text != "")
            {
                COUNTERFEIT_N_2 = Convert.ToInt32(txtTwoRupee_CF.Text);
            }
            if (txtFiveRupee_CF.Text != "")
            {
                COUNTERFEIT_N_1 = Convert.ToInt32(txtOneRupee_CF.Text);
            }
            if (txt20Coin_CF.Text != "")
            {
                COUNTERFEIT_C_20Rupee = Convert.ToInt32(txt20Coin_CF.Text);
            }
            if (txt10Coin_CF.Text != "")
            {
                COUNTERFEIT_C_10 = Convert.ToInt32(txt10Coin_CF.Text);
            }
            if (txt5Coin_CF.Text != "")
            {
                COUNTERFEIT_C_5 = Convert.ToInt32(txt5Coin_CF.Text);
            }
            if (txt2Coin_CF.Text != "")
            {
                COUNTERFEIT_C_2 = Convert.ToInt32(txt2Coin_CF.Text);
            }
            if (txt1Coin_CF.Text != "")
            {
                COUNTERFEIT_C_1 = Convert.ToInt32(txt1Coin_CF.Text);
            }
            if (txt50paisa_CF.Text != "")
            {
                COUNTERFEIT_C_50 = Convert.ToInt32(txt50paisa_CF.Text);
            }

            if (txt25paisa_CF.Text != "")
            {
                COUNTERFEIT_C_25 = Convert.ToInt32(txt25paisa_CF.Text);
            }
            if (txt20paisa_CF.Text != "")
            {
                COUNTERFEIT_C_020 = Convert.ToInt32(txt20paisa_CF.Text);
            }
            if (txt10paisa_CF.Text != "")
            {
                COUNTERFEIT_C_010 = Convert.ToInt32(txt10paisa_CF.Text);
            }
            if (txt5paisa_CF.Text != "")
            {
                COUNTERFEIT_C_05 = Convert.ToInt32(txt5paisa_CF.Text);
            }
       
//-----------------------------CF END---------------------------------------------
            if (txtTwoThousandRupee_M.Text != "")
            {
                MUTILATED_N_2000 = Convert.ToInt32(txtTwoThousandRupee_M.Text);
            }
            if (txtThousandRupee_M.Text != "")
            {
                MUTILATED_N_1000 = Convert.ToInt32(txtThousandRupee_M.Text);
            }

            if (txtFiveHundradeRupee_M.Text != "")
            {
                MUTILATED_N_500 = Convert.ToInt32(txtFiveHundradeRupee_M.Text);
            }

            if (txtHundredRupee_M.Text != "")
            {
                MUTILATED_N_100 = Convert.ToInt32(txtHundredRupee_M.Text);
            }
            if (txtFiftyRupee_M.Text != "")
            {
                MUTILATED_N_50 = Convert.ToInt32(txtFiftyRupee_M.Text);
            }
            if (txtFiftyRupee_M.Text != "")
            {
                MUTILATED_N_20 = Convert.ToInt32(txtTwentyRupee_M.Text);
            }
            if (txtTenRupee_M.Text != "")
            {
                MUTILATED_N_10 = Convert.ToInt32(txtTenRupee_M.Text);
            }
            if (txtFiveRupee_M.Text != "")
            {
                MUTILATED_N_5 = Convert.ToInt32(txtFiveRupee_M.Text);
            }
            if (txtTwoRupee_M.Text != "")
            {
                MUTILATED_N_2 = Convert.ToInt32(txtTwoRupee_M.Text);
            }
            if (txtOneRupee_M.Text != "")
            {
                MUTILATED_N_1 = Convert.ToInt32(txtOneRupee_M.Text);
            }
            if (txt20Coin_M.Text != "")
            {
                MUTILATED_C_20Rupee = Convert.ToInt32(txt20Coin_M.Text);
            }
            if (txt10Coin_M.Text != "")
            {
                MUTILATED_C_10 = Convert.ToInt32(txt10Coin_M.Text);
            }
            if (txt5Coin_M.Text != "")
            {
                MUTILATED_C_5 = Convert.ToInt32(txt5Coin_M.Text);
            }
            if (txt2Coin_M.Text != "")
            {
                MUTILATED_C_2 = Convert.ToInt32(txt2Coin_M.Text);
            }
            if (txt1Coin_M.Text != "")
            {
                MUTILATED_C_1 = Convert.ToInt32(txt1Coin_M.Text);
            }
            if (txt50paisa_M.Text != "")
            {
                MUTILATED_C_50 = Convert.ToInt32(txt50paisa_M.Text);
            }

            if (txt25paisa_M.Text != "")
            {
                MUTILATED_C_25 = Convert.ToInt32(txt25paisa_M.Text);
            }
            if (txt20paisa_M.Text != "")
            {
                MUTILATED_C_020 = Convert.ToInt32(txt20paisa_M.Text);
            }
            if (txt10paisa_M.Text != "")
            {
                MUTILATED_C_010 = Convert.ToInt32(txt10paisa_M.Text);
            }
            if (txt5paisa_M.Text != "")
            {
                MUTILATED_C_05 = Convert.ToInt32(txt5paisa_M.Text);
            }
         
        
            //---------------------------------Mutilated  END-----------------------------------
            if (txtTwoThousandRupee_Short.Text != "")
            {
                SHORT_N_2000 = Convert.ToInt32(SHORT_N_2000_);
            }
            if (txtThousandRupee_Short.Text != "")
            {
                SHORT_N_1000 = Convert.ToInt32(SHORT_N_1000_);
            }

            if (txtFiveHundradeRupee_Short.Text != "")
            {
                SHORT_N_500 = Convert.ToInt32(SHORT_N_500_);
            }

            if (txtHundredRupee_Short.Text != "")
            {
                SHORT_N_100 = Convert.ToInt32(SHORT_N_100_);
            }
            if (txtFiftyRupee_Short.Text != "")
            {
                SHORT_N_50 = Convert.ToInt32(SHORT_N_50_);
            }
            if (txtFiftyRupee_Short.Text != "")
            {
                SHORT_N_20 = Convert.ToInt32(SHORT_N_20_);
            }
            if (txtTenRupee_Short.Text != "")
            {
                SHORT_N_10 = Convert.ToInt32(SHORT_N_10_);
            }
            if (txtFiveRupee_Short.Text != "")
            {
                SHORT_N_5 = Convert.ToInt32(SHORT_N_5_);
            }
            if (txtTwoRupee_Short.Text != "")
            {
                SHORT_N_2 = Convert.ToInt32(SHORT_N_2_);
            }
            if (txtOneRupee_Short.Text != "")
            {
                SHORT_N_1 = Convert.ToInt32(SHORT_N_1_);
            }
            if (txt20Coin_Short.Text != "")
            {
                SHORT_C_20Rupee = Convert.ToInt32(SHORT_C_20Rupee_);
            }
            if (txt10Coin_Short.Text != "")
            {
                SHORT_C_10 = Convert.ToInt32(SHORT_C_10_);
            }
            if (txt5Coin_Short.Text != "")
            {
                SHORT_C_5 = Convert.ToInt32(SHORT_C_5_);
            }
            if (txt2Coin_Short.Text != "")
            {
                SHORT_C_2 = Convert.ToInt32(SHORT_C_2_);
            }
            if (txt1Coin_Short.Text != "")
            {
                SHORT_C_1 = Convert.ToInt32(SHORT_C_1_);
            }
            if (txt50paisa_Short.Text != "")
            {
                SHORT_C_50 = Convert.ToInt32(SHORT_C_50_);
            }

            if (txt25paisa_Short.Text != "")
            {
                SHORT_C_25 = Convert.ToInt32(SHORT_C_25_);
            }
            if (txt20paisa_Short.Text != "")
            {
                SHORT_C_020 = Convert.ToInt32(SHORT_C_020_);
            }
            if (txt10paisa_Short.Text != "")
            {
                SHORT_C_010 = Convert.ToInt32(SHORT_C_010_);
            }
            if (txt5paisa_Short.Text != "")
            {
                SHORT_C_05 = Convert.ToInt32(SHORT_C_05_);
            }


            //---------------------------------Mutilated  END-----------------------------------
            if (txtTwoThousandRupee_Excess.Text != "")
            {
                //EXCESS_N_2000 = Convert.ToInt32(txtTwoThousandRupee_Excess.Text);  
                EXCESS_N_2000 = Convert.ToInt32(EXCESS_N_2000_);
            }
            if (txtThousandRupee_Excess.Text != "")
            {
                EXCESS_N_1000 = Convert.ToInt32(EXCESS_N_1000_);
            }

            if (txtFiveHundradeRupee_Excess.Text != "")
            {
                EXCESS_N_500 = Convert.ToInt32(EXCESS_N_500_);
            }

            if (txtHundredRupee_Excess.Text != "")
            {
                EXCESS_N_100 = Convert.ToInt32(EXCESS_N_100_);
            }
            if (txtFiftyRupee_Excess.Text != "")
            {
                EXCESS_N_50 = Convert.ToInt32(EXCESS_N_50_);
            }
            if (txtFiftyRupee_Excess.Text != "")
            {
                EXCESS_N_20 = Convert.ToInt32(EXCESS_N_20_);
            }
            if (txtTenRupee_Excess.Text != "")
            {
                EXCESS_N_10 = Convert.ToInt32(EXCESS_N_10_);
            }
            if (txtFiveRupee_Excess.Text != "")
            {
                EXCESS_N_5 = Convert.ToInt32(EXCESS_N_5_);
            }
            if (txtTwoRupee_Excess.Text != "")
            {
                EXCESS_N_2 = Convert.ToInt32(EXCESS_N_2_);
            }
            if (txtOneRupee_Excess.Text != "")
            {
                EXCESS_N_1 = Convert.ToInt32(EXCESS_N_1_);
            }
            if (txt20Coin_Excess.Text != "")
            {
                EXCESS_C_20Rupee = Convert.ToInt32(EXCESS_C_20Rupee_);
            }
            if (txt10Coin_Excess.Text != "")
            {
                EXCESS_C_10 = Convert.ToInt32(EXCESS_C_10_);
            }
            if (txt5Coin_Excess.Text != "")
            {
                EXCESS_C_5 = Convert.ToInt32(EXCESS_C_5_);
            }
            if (txt2Coin_Excess.Text != "")
            {
                EXCESS_C_2 = Convert.ToInt32(EXCESS_C_2_);
            }
            if (txt1Coin_Excess.Text != "")
            {
                EXCESS_C_1 = Convert.ToInt32(EXCESS_C_1_);
            }
            if (txt50paisa_Excess.Text != "")
            {
                EXCESS_C_50 = Convert.ToInt32(EXCESS_C_50_);
            }

            if (txt25paisa_Excess.Text != "")
            {
                EXCESS_C_25 = Convert.ToInt32(EXCESS_C_25_);
            }
            if (txt20paisa_Excess.Text != "")
            {
                EXCESS_C_020 = Convert.ToInt32(EXCESS_C_020_);
            }
            if (txt10paisa_Excess.Text != "")
            {
                EXCESS_C_010 = Convert.ToInt32(EXCESS_C_010_);
            }
            if (txt5paisa_Excess.Text != "")
            {
                EXCESS_C_05 = Convert.ToInt32(EXCESS_C_05_);
            }

//-----------------------------------------Excess End--------------------------------------------
            CASHTYPEID_N_2000 = Convert.ToInt32(txtTwoThousandRupee_DRP.SelectedIndex);
            CASHTYPEID_N_1000 = Convert.ToInt32(txtThousandRupee_DRP.SelectedIndex);
            CASHTYPEID_N_500 = Convert.ToInt32(txtFiveHundradeRupee_DRP.SelectedIndex);
            CASHTYPEID_N_100 = Convert.ToInt32(txtHundredRupee_DRP.SelectedIndex);
             CASHTYPEID_N_50 = Convert.ToInt32(txtFiftyRupee_DRP.SelectedIndex);
            CASHTYPEID_N_20 = Convert.ToInt32(txtTwentyRupee_DRP.SelectedIndex);
            CASHTYPEID_N_10 = Convert.ToInt32(txtTwentyRupee_DRP.SelectedIndex);
            CASHTYPEID_N_5 = Convert.ToInt32(txtFiveRupee_DRP.SelectedIndex);
            CASHTYPEID_N_2 = Convert.ToInt32(txtTwoRupee_DRP.SelectedIndex);
            CASHTYPEID_N_1 = Convert.ToInt32(txtOneRupee_DRP.SelectedIndex);

            CASHTYPEID_C_20Rupee = Convert.ToInt32(txt20Coin_DRP.SelectedIndex);
            CASHTYPEID_C_10 = Convert.ToInt32(txt10Coin_DRP.SelectedIndex);

            CASHTYPEID_C_5 = Convert.ToInt32(txt5Coin_DRP.SelectedIndex);

            CASHTYPEID_C_2 = Convert.ToInt32(txt2Coin_DRP.SelectedIndex);

            CASHTYPEID_C_1 = Convert.ToInt32(txt1Coin_DRP.SelectedIndex);

            CASHTYPEID_C_50 = Convert.ToInt32(txt50paisa_DRP.SelectedIndex);

            CASHTYPEID_C_25 = Convert.ToInt32(txt25paisa_DRP.SelectedIndex);

            CASHTYPEID_C_020 = Convert.ToInt32(txt20paisa_DRP.SelectedIndex);

            CASHTYPEID_C_010 = Convert.ToInt32(txt10paisa_DRP.SelectedIndex);

            CASHTYPEID_C_05 = Convert.ToInt32(txt5paisa_DRP.SelectedIndex);
            //-=---------------------------cash type end------------------------------------
            camerano = txtCameraNo.Text;
            cashprocessing_remarks = txtRemarks.Text;

             dtStartDate = (datepicker.Text);
             StartTime = (timepicker.Text);
           
             string addedon = Session["addedon"].ToString();
             cdpsealid = Convert.ToInt32(hdnsealid.Value);

            string a = (ViewState["Var"]).ToString();
             addedby =Convert.ToInt16((Session["Userid"].ToString()));
            if  (a == "ADD")
            {
                ViewState["CDPID"] = cdpsealid; 
                objCDP.InsertCDPCashProcessing(cdpsealid, pcn1000, pcn500, pcn100, pcn50, pcn20, pcn10, pcn5, pcn2, pcn1, pcc5, pcc2, pcc1, pcc50, pcc25, pcc010, pcc05, pcc01, pcc020, pcc10,
            physicalcash, COUNTERFEIT_N_1000, COUNTERFEIT_N_500, COUNTERFEIT_N_100, COUNTERFEIT_N_50, COUNTERFEIT_N_20, COUNTERFEIT_N_10, COUNTERFEIT_N_5, COUNTERFEIT_N_2,
           COUNTERFEIT_N_1, COUNTERFEIT_C_10, COUNTERFEIT_C_5, COUNTERFEIT_C_2, COUNTERFEIT_C_1, COUNTERFEIT_C_50, COUNTERFEIT_C_25, COUNTERFEIT_C_010, COUNTERFEIT_C_05, COUNTERFEIT_C_01,
           COUNTERFEIT_C_020, MUTILATED_N_1000, MUTILATED_N_500, MUTILATED_N_100, MUTILATED_N_50, MUTILATED_N_20, MUTILATED_N_10, MUTILATED_N_5, MUTILATED_N_2, MUTILATED_N_1, MUTILATED_C_10
            , MUTILATED_C_5, MUTILATED_C_2, MUTILATED_C_1, MUTILATED_C_50, MUTILATED_C_25, MUTILATED_C_010, MUTILATED_C_05, MUTILATED_C_01, MUTILATED_C_020,
            SHORT_N_1000, SHORT_N_500, SHORT_N_100, SHORT_N_50, SHORT_N_20, SHORT_N_10, SHORT_N_5, SHORT_N_2, SHORT_N_1, SHORT_C_10, SHORT_C_5, SHORT_C_2, SHORT_C_1, SHORT_C_50
           , SHORT_C_25, SHORT_C_010, SHORT_C_05, SHORT_C_01, SHORT_C_020,
          EXCESS_N_1000, EXCESS_N_500, EXCESS_N_100, EXCESS_N_50, EXCESS_N_20, EXCESS_N_10, EXCESS_N_5, EXCESS_N_2, EXCESS_N_1, EXCESS_C_10, EXCESS_C_5, EXCESS_C_2, EXCESS_C_1, EXCESS_C_50
          , EXCESS_C_25, EXCESS_C_010, EXCESS_C_05, EXCESS_C_01, EXCESS_C_020,
          CASHTYPEID_N_1000, CASHTYPEID_N_500, CASHTYPEID_N_100, CASHTYPEID_N_50, CASHTYPEID_N_20, CASHTYPEID_N_10, CASHTYPEID_N_5, CASHTYPEID_N_2, CASHTYPEID_N_1, CASHTYPEID_C_10
          , CASHTYPEID_C_5, CASHTYPEID_C_2, CASHTYPEID_C_1, CASHTYPEID_C_50, CASHTYPEID_C_25, CASHTYPEID_C_020, CASHTYPEID_C_010, CASHTYPEID_C_05, CASHTYPEID_C_01,
          addedby, cashprocessing_remarks, camerano, dtStartDate, StartTime, pcn2000, COUNTERFEIT_N_2000, MUTILATED_N_2000, SHORT_N_2000, EXCESS_N_2000, CASHTYPEID_N_2000,
          pcc20Rupee, COUNTERFEIT_C_20Rupee, MUTILATED_C_20Rupee, SHORT_C_20Rupee, EXCESS_C_20Rupee, CASHTYPEID_C_20Rupee);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Messagebox", "alert('Cash Processing insert Successfully');", true);
               
               // ClearOtherControls();
                SerachData();
                LoadData();

            }
            if (a == "EDIT")
            {

                ViewState["CDPID"] = cdpsealid; 

                objCDP.UpdateCDPCashProcessing(cdpsealid, pcn1000, pcn500, pcn100, pcn50, pcn20, pcn10, pcn5, pcn2, pcn1, pcc5, pcc2, pcc1, pcc50, pcc25, pcc010, pcc05, pcc01, pcc020, pcc10
     , physicalcash, COUNTERFEIT_N_1000, COUNTERFEIT_N_500, COUNTERFEIT_N_100, COUNTERFEIT_N_50, COUNTERFEIT_N_20, COUNTERFEIT_N_10, COUNTERFEIT_N_5, COUNTERFEIT_N_2,
     COUNTERFEIT_N_1, COUNTERFEIT_C_10, COUNTERFEIT_C_5, COUNTERFEIT_C_2, COUNTERFEIT_C_1, COUNTERFEIT_C_50, COUNTERFEIT_C_25, COUNTERFEIT_C_010, COUNTERFEIT_C_05, COUNTERFEIT_C_01,
     COUNTERFEIT_C_020, MUTILATED_N_1000, MUTILATED_N_500, MUTILATED_N_100, MUTILATED_N_50, MUTILATED_N_20, MUTILATED_N_10, MUTILATED_N_5, MUTILATED_N_2, MUTILATED_N_1, MUTILATED_C_10
      , MUTILATED_C_5, MUTILATED_C_2, MUTILATED_C_1, MUTILATED_C_50, MUTILATED_C_25, MUTILATED_C_010, MUTILATED_C_05, MUTILATED_C_01, MUTILATED_C_020,
      SHORT_N_1000, SHORT_N_500, SHORT_N_100, SHORT_N_50, SHORT_N_20, SHORT_N_10, SHORT_N_5, SHORT_N_2, SHORT_N_1, SHORT_C_10, SHORT_C_5, SHORT_C_2, SHORT_C_1, SHORT_C_50
     , SHORT_C_25, SHORT_C_010, SHORT_C_05, SHORT_C_01, SHORT_C_020,
    EXCESS_N_1000, EXCESS_N_500, EXCESS_N_100, EXCESS_N_50, EXCESS_N_20, EXCESS_N_10, EXCESS_N_5, EXCESS_N_2, EXCESS_N_1, EXCESS_C_10, EXCESS_C_5, EXCESS_C_2, EXCESS_C_1, EXCESS_C_50
    , EXCESS_C_25, EXCESS_C_010, EXCESS_C_05, EXCESS_C_01, EXCESS_C_020,
    CASHTYPEID_N_1000, CASHTYPEID_N_500, CASHTYPEID_N_100, CASHTYPEID_N_50, CASHTYPEID_N_20, CASHTYPEID_N_10, CASHTYPEID_N_5, CASHTYPEID_N_2, CASHTYPEID_N_1, CASHTYPEID_C_10
    , CASHTYPEID_C_5, CASHTYPEID_C_2, CASHTYPEID_C_1, CASHTYPEID_C_50, CASHTYPEID_C_25, CASHTYPEID_C_020, CASHTYPEID_C_010, CASHTYPEID_C_05, CASHTYPEID_C_01,
    addedby, cashprocessing_remarks, camerano, dtStartDate, StartTime, pcn2000, COUNTERFEIT_N_2000, MUTILATED_N_2000, SHORT_N_2000, EXCESS_N_2000, CASHTYPEID_N_2000);

                ScriptManager.RegisterStartupScript(this, this.GetType(), "Messagebox", "alert('Cash Processing Update Successfully');", true);
             
              //  ClearOtherControls();
                SerachData();
                LoadData();

            }

          

        }
        catch (Exception exception)
        {
            throw exception;
        }


      
    }

    protected void btnCancel_Click(object sender, System.EventArgs e)
    {
        Server.Transfer("~/Default.aspx");
    }

    public void ClearOtherControls()
    {
        lblCustName.Text = "";
        lblBillToCustomer.Text = "";
        lbldsbName.Text = "";
        lblScratchCardNo.Text = "";
        lblccv.Text = "NA";
        lblSealNo.Text = "";
        lblBranchName.Text = "";
        txtCameraNo.Text = "";
        txtRemarks.Text = "";
        lblClientCode.Text = "";
        lblDepSlpNo.Text = "";
        lblpickupTime.Text = "";
        

    }
      
 public void ClrControl()
 {

  txtTwoThousandRupee_DRP.SelectedValue = "Bundle";
  txtThousandRupee_DRP.SelectedValue = "Bundle";
  txtFiveHundradeRupee_DRP.SelectedValue = "Bundle";
  txtHundredRupee_DRP.SelectedValue = "Bundle";
  txtFiftyRupee_DRP.SelectedValue = "Bundle";
  txtTwentyRupee_DRP.SelectedValue = "Bundle";
  txtTenRupee_DRP.SelectedValue = "Bundle";
  txtFiveRupee_DRP.SelectedValue = "Bundle";
  txtTwoRupee_DRP.SelectedValue = "Bundle";
  txtOneRupee_DRP.SelectedValue = "Bundle";
  txt10Coin_DRP.SelectedValue = "Bundle";
  txt5Coin_DRP.SelectedValue = "Bundle";
  txt2Coin_DRP.SelectedValue = "Bundle";
  txt1Coin_DRP.SelectedValue = "Bundle";
  txt50paisa_DRP.SelectedValue = "Bundle";
  txt25paisa_DRP.SelectedValue = "Bundle";
  txt20paisa_DRP.SelectedValue = "Bundle";
  txt10paisa_DRP.SelectedValue = "Bundle";
  txt5paisa_DRP.SelectedValue = "Bundle";


  datepicker.Text = "";
  timepicker.Text = "";


  txtTwoThousandRupee_TP.Text = "0";
  txtThousandRupee_TP.Text = "0";
  txtFiveHundradeRupee_TP.Text = "0";
  txtHundredRupee_TP.Text = "0";
  txtFiftyRupee_TP.Text = "0";
  txtTwentyRupee_TP.Text = "0";
  txtTenRupee_TP.Text = "0";
  txtFiveRupee_TP.Text = "0";
  txtTwoRupee_TP.Text = "0";
  txtOneRupee_TP.Text = "0";
  txt20Coin_TP.Text = "0";
  txt10Coin_TP.Text = "0";
  txt5Coin_TP.Text = "0";
  txt2Coin_TP.Text = "0";
  txt1Coin_TP.Text = "0";
  txt50paisa_TP.Text = "0";
  txt25paisa_TP.Text = "0";
  txt20paisa_TP.Text = "0";
  txt10paisa_TP.Text = "0";
  txt5paisa_TP.Text = "0";

  txtTwoThousandRupee_TA.Text = "0";
  txtThousandRupee_TA.Text = "0";
  txtFiveHundradeRupee_TA.Text = "0";
  txtHundredRupee_TA.Text = "0";
  txtFiftyRupee_TA.Text = "0";
  txtTwentyRupee_TA.Text = "0";
  txtTenRupee_TA.Text = "0";
  txtFiveRupee_TA.Text = "0";
  txtTwoRupee_TA.Text = "0";
  txtOneRupee_TA.Text = "0";
  txt20Coin_TA.Text = "0";
  txt10Coin_TA.Text = "0";
  txt5Coin_TA.Text = "0";
  txt2Coin_TA.Text = "0";
  txt1Coin_TA.Text = "0";
  txt50paisa_TA.Text = "0";
  txt25paisa_TA.Text = "0";
  txt20paisa_TA.Text = "0";
  txt10paisa_TA.Text = "0";
  txt5paisa_TA.Text = "0";




  txtTwoThousandRupee_M.Text = "0";
txtThousandRupee_M.Text = "0";
txtFiveHundradeRupee_M.Text = "0";
txtHundredRupee_M.Text = "0";
txtFiftyRupee_M.Text = "0";
txtTwentyRupee_M.Text = "0";
txtTenRupee_M.Text = "0";
txtFiveRupee_M.Text = "0";
txtTwoRupee_M.Text = "0";
txtOneRupee_M.Text = "0";
  txt20Coin_M.Text = "0";
  txt10Coin_M.Text = "0";
txt5Coin_M.Text = "0";
txt2Coin_M.Text = "0";
txt1Coin_M.Text = "0";
txt50paisa_M.Text = "0";
txt25paisa_M.Text = "0";
txt20paisa_M.Text = "0";
txt10paisa_M.Text = "0";
txt5paisa_M.Text = "0";


txtTwoThousandRupee_CF.Text = "0";
txtThousandRupee_CF.Text = "0";
txtFiveHundradeRupee_CF.Text = "0";
txtHundredRupee_CF.Text = "0";
txtFiftyRupee_CF.Text = "0";
txtTwentyRupee_CF.Text = "0";
txtTenRupee_CF.Text = "0";
txtFiveRupee_CF.Text = "0";
txtTwoRupee_CF.Text = "0";
txtOneRupee_CF.Text = "0";
  txt20Coin_CF.Text = "0";
  txt10Coin_CF.Text = "0";
txt5Coin_CF.Text = "0";
txt2Coin_CF.Text = "0";
txt1Coin_CF.Text = "0";
txt50paisa_CF.Text = "0";
txt25paisa_CF.Text = "0";
txt20paisa_CF.Text = "0";
txt10paisa_CF.Text = "0";
txt5paisa_CF.Text = "0";

txtTwoThousandRupee_Short.Text = "0";
txtThousandRupee_Short.Text = "0";
txtFiveHundradeRupee_Short.Text = "0";
txtHundredRupee_Short.Text = "0";
txtFiftyRupee_Short.Text = "0";
txtTwentyRupee_Short.Text = "0";
txtTenRupee_Short.Text = "0";
txtFiveRupee_Short.Text = "0";
txtTwoRupee_Short.Text = "0";
txtOneRupee_Short.Text = "0";
  txt20Coin_Short.Text = "0";
  txt10Coin_Short.Text = "0";
txt5Coin_Short.Text = "0";
txt2Coin_Short.Text = "0";
txt1Coin_Short.Text = "0";
txt50paisa_Short.Text = "0";
txt25paisa_Short.Text = "0";
txt20paisa_Short.Text = "0";
txt10paisa_Short.Text = "0";
txt5paisa_Short.Text = "0";

txtTwoThousandRupee_Excess.Text = "0";
txtThousandRupee_Excess.Text = "0";
txtFiveHundradeRupee_Excess.Text = "0";
txtHundredRupee_Excess.Text = "0";
txtFiftyRupee_Excess.Text = "0";
txtTwentyRupee_Excess.Text = "0";
txtTenRupee_Excess.Text = "0";
txtFiveRupee_Excess.Text = "0";
txtTwoRupee_Excess.Text = "0";
txtOneRupee_Excess.Text = "0";
  txt20Coin_Excess.Text = "0";
  txt10Coin_Excess.Text = "0";
txt5Coin_Excess.Text = "0";
txt2Coin_Excess.Text = "0";
txt1Coin_Excess.Text = "0";
txt50paisa_Excess.Text = "0";
txt25paisa_Excess.Text = "0";
txt20paisa_Excess.Text = "0";
txt10paisa_Excess.Text = "0";
txt5paisa_Excess.Text = "0";



this.lblDepSlpNo.Text = "0";
lblBranchName.Text = "0";
lblScratchCardNo.Text = "0";
  lblccv.Text = "NA";
lbldsbName.Text = "0";
lblSealNo.Text = "0";
lblClientCode.Text = "0";
txtThousandRupee.Text = "0";
txtFiveHundredRupee.Text = "0";
txtHundredRupee.Text = "0";
txtFiftyRupee.Text = "0";
txtTwentyRupee.Text = "0";
txtTenRupee.Text = "0";
txtFiveRupee.Text = "0";
txtTwoRupee.Text = "0";
txtOneRupee.Text = "0";
  txt20Coin.Text = "0";
  txt10Coin.Text = "0";
txt5Coin.Text = "0";
txt2Coin.Text = "0";
txt1Coin.Text = "0";
txt50paisa.Text = "0";
txt25paisa.Text = "0";
txt20paisa.Text = "0";
txt10paisa.Text = "0";
txt5paisa.Text = "0";
this.lblCustName.Text = "0";
this.lblBillToCustomer.Text = "0";
txtTwoThousandRupee.Text = "0";

txtThousandRupee_P.Text = "0";
txtFiveHundredRupee_P.Text = "0";
txtHundredRupee_P.Text = "0";
txtFiftyRupee_P.Text = "0";
txtTwentyRupee_P.Text = "0";
txtTenRupee_P.Text = "0";
txtFiveRupee_P.Text = "0";
txtTwoRupee_P.Text = "0";
txtOneRupee_P.Text = "0";
  txt20Coin_P.Text = "0";
  txt10Coin_P.Text = "0";
txt5Coin_P.Text = "0";
txt2Coin_P.Text = "0";
txt1Coin_P.Text = "0";
txt50paisa_P.Text = "0";
txt25paisa_P.Text = "0";
txt20paisa_P.Text = "0";
txt10paisa_P.Text = "0";
txt5paisa_P.Text = "0";
txtTwoThousandRupee_P.Text = "0";

 }


    
    void SerachData()
    {
        isLoginFirst = "Yes";
        btnstopnames_Click(null, EventArgs.Empty);
        Session["chkClickonGrid"] = "1";
       
    }
    void LoadData()
    {
        try
        {
          int  cdpsealid =Convert.ToInt32( ViewState["CDPID"]);
          objCDP = new CDPService();

            DataSet Dspickupdetails = objCDP.GetPickupSealDetail_CashProcessing(cdpsealid);
            //ClearChildControlState();
            //ClearChildState();
            //ClearChildViewState();
            //TextReadandClear();
            if (Dspickupdetails.Tables[0].Rows.Count > 0)
            {
                this.lblDepSlpNo.Text = Dspickupdetails.Tables[0].Rows[0]["depslipno"].ToString();
                lblBranchName.Text = Dspickupdetails.Tables[0].Rows[0]["branchname"].ToString();
                lblScratchCardNo.Text = Dspickupdetails.Tables[0].Rows[0]["scratchcardNo"].ToString();
                lbldsbName.Text = Dspickupdetails.Tables[0].Rows[0]["stopname"].ToString();
                lblSealNo.Text = Dspickupdetails.Tables[0].Rows[0]["sealno"].ToString();
                lblClientCode.Text = Dspickupdetails.Tables[0].Rows[0]["ClientCode"].ToString();
                lblccv.Text = Dspickupdetails.Tables[0].Rows[0]["ccv"].ToString();
                lblBillToCustomer.Text = Dspickupdetails.Tables[0].Rows[0]["billtocustomer"].ToString();

                lblCustName.Text = Dspickupdetails.Tables[0].Rows[0]["customername"].ToString();
                lblBranchName.Text = Dspickupdetails.Tables[0].Rows[0]["branchname"].ToString();
                txtTwoThousandRupee.Text = Dspickupdetails.Tables[0].Rows[0]["dsn2000"].ToString();
                txtThousandRupee.Text = Dspickupdetails.Tables[0].Rows[0]["dsn1000"].ToString();
                txtFiveHundredRupee.Text = Dspickupdetails.Tables[0].Rows[0]["dsn500"].ToString();
                txtHundredRupee.Text = Dspickupdetails.Tables[0].Rows[0]["dsn100"].ToString();
                txtFiftyRupee.Text = Dspickupdetails.Tables[0].Rows[0]["dsn50"].ToString();
                txtTwentyRupee.Text = Dspickupdetails.Tables[0].Rows[0]["dsn20"].ToString();
                txtTenRupee.Text = Dspickupdetails.Tables[0].Rows[0]["dsn10"].ToString();
                txtFiveRupee.Text = Dspickupdetails.Tables[0].Rows[0]["dsn5"].ToString();
                txtTwoRupee.Text = Dspickupdetails.Tables[0].Rows[0]["dsn2"].ToString();
                txtOneRupee.Text = Dspickupdetails.Tables[0].Rows[0]["dsn1"].ToString();
                txt20Coin.Text = Dspickupdetails.Tables[0].Rows[0]["dsc20Rupee"].ToString();
                txt10Coin.Text = Dspickupdetails.Tables[0].Rows[0]["dsc10"].ToString();
                txt5Coin.Text = Dspickupdetails.Tables[0].Rows[0]["dsc5"].ToString();
                txt2Coin.Text = Dspickupdetails.Tables[0].Rows[0]["dsc2"].ToString();
                txt1Coin.Text = Dspickupdetails.Tables[0].Rows[0]["dsc1"].ToString();
                txt50paisa.Text = Dspickupdetails.Tables[0].Rows[0]["dsc50"].ToString();
                txt25paisa.Text = Dspickupdetails.Tables[0].Rows[0]["dsc25"].ToString();
                txt20paisa.Text = Dspickupdetails.Tables[0].Rows[0]["dsc020"].ToString();
                txt10paisa.Text = Dspickupdetails.Tables[0].Rows[0]["dsc010"].ToString();
                txt5paisa.Text = Dspickupdetails.Tables[0].Rows[0]["dsc05"].ToString();

                txtTwoThousandRupee_P.Text = Dspickupdetails.Tables[0].Rows[0]["pcn2000"].ToString();
                txtThousandRupee_P.Text = Dspickupdetails.Tables[0].Rows[0]["pcn1000"].ToString();
                txtFiveHundredRupee_P.Text = Dspickupdetails.Tables[0].Rows[0]["pcn500"].ToString();
                txtHundredRupee_P.Text = Dspickupdetails.Tables[0].Rows[0]["pcn100"].ToString();
                txtFiftyRupee_P.Text = Dspickupdetails.Tables[0].Rows[0]["pcn50"].ToString();
                txtTwentyRupee_P.Text = Dspickupdetails.Tables[0].Rows[0]["pcn20"].ToString();
                txtTenRupee_P.Text = Dspickupdetails.Tables[0].Rows[0]["pcn10"].ToString();
                txtFiveRupee_P.Text = Dspickupdetails.Tables[0].Rows[0]["pcn5"].ToString();
                txtTwoRupee_P.Text = Dspickupdetails.Tables[0].Rows[0]["pcn2"].ToString();
                txtOneRupee_P.Text = Dspickupdetails.Tables[0].Rows[0]["pcn1"].ToString();
                txt20Coin_P.Text = Dspickupdetails.Tables[0].Rows[0]["pcc20Rupee"].ToString();
                txt10Coin_P.Text = Dspickupdetails.Tables[0].Rows[0]["pcc10"].ToString();
                txt5Coin_P.Text = Dspickupdetails.Tables[0].Rows[0]["pcc5"].ToString();
                txt2Coin_P.Text = Dspickupdetails.Tables[0].Rows[0]["pcc2"].ToString();
                txt1Coin_P.Text = Dspickupdetails.Tables[0].Rows[0]["pcc1"].ToString();
                txt50paisa_P.Text = Dspickupdetails.Tables[0].Rows[0]["pcc50"].ToString();
                txt25paisa_P.Text = Dspickupdetails.Tables[0].Rows[0]["pcc25"].ToString();
                txt20paisa_P.Text = Dspickupdetails.Tables[0].Rows[0]["pcc020"].ToString();
                txt10paisa_P.Text = Dspickupdetails.Tables[0].Rows[0]["pcc010"].ToString();
                txt5paisa_P.Text = Dspickupdetails.Tables[0].Rows[0]["pcc05"].ToString();

                txtTwoThousandRupee_M.Text = Dspickupdetails.Tables[0].Rows[0]["MUTILATED_N_2000"].ToString();
                txtThousandRupee_M.Text = Dspickupdetails.Tables[0].Rows[0]["MUTILATED_N_1000"].ToString();
                txtFiveHundradeRupee_M.Text = Dspickupdetails.Tables[0].Rows[0]["MUTILATED_N_500"].ToString();
                txtHundredRupee_M.Text = Dspickupdetails.Tables[0].Rows[0]["MUTILATED_N_100"].ToString();
                txtFiftyRupee_M.Text = Dspickupdetails.Tables[0].Rows[0]["MUTILATED_N_50"].ToString();
                txtTwentyRupee_M.Text = Dspickupdetails.Tables[0].Rows[0]["MUTILATED_N_20"].ToString();
                txtTenRupee_M.Text = Dspickupdetails.Tables[0].Rows[0]["MUTILATED_N_10"].ToString();
                txtFiveRupee_M.Text = Dspickupdetails.Tables[0].Rows[0]["MUTILATED_N_5"].ToString();
                txtTwoRupee_M.Text = Dspickupdetails.Tables[0].Rows[0]["MUTILATED_N_2"].ToString();
                txtOneRupee_M.Text = Dspickupdetails.Tables[0].Rows[0]["MUTILATED_N_1"].ToString();
                txt20Coin_M.Text = Dspickupdetails.Tables[0].Rows[0]["MUTILATED_C_20Rupee"].ToString();
                txt10Coin_M.Text = Dspickupdetails.Tables[0].Rows[0]["MUTILATED_C_10"].ToString();
                txt5Coin_M.Text = Dspickupdetails.Tables[0].Rows[0]["MUTILATED_C_5"].ToString();
                txt2Coin_M.Text = Dspickupdetails.Tables[0].Rows[0]["MUTILATED_C_2"].ToString();
                txt1Coin_M.Text = Dspickupdetails.Tables[0].Rows[0]["MUTILATED_C_1"].ToString();
                txt50paisa_M.Text = Dspickupdetails.Tables[0].Rows[0]["MUTILATED_C_50"].ToString();
                txt25paisa_M.Text = Dspickupdetails.Tables[0].Rows[0]["MUTILATED_C_25"].ToString();
                txt20paisa_M.Text = Dspickupdetails.Tables[0].Rows[0]["MUTILATED_C_020"].ToString();
                txt10paisa_M.Text = Dspickupdetails.Tables[0].Rows[0]["MUTILATED_C_010"].ToString();
                txt5paisa_M.Text = Dspickupdetails.Tables[0].Rows[0]["MUTILATED_C_05"].ToString();


                txtTwoThousandRupee_CF.Text = Dspickupdetails.Tables[0].Rows[0]["COUNTERFEIT_N_2000"].ToString();
                txtThousandRupee_CF.Text = Dspickupdetails.Tables[0].Rows[0]["COUNTERFEIT_N_1000"].ToString();
                txtFiveHundradeRupee_CF.Text = Dspickupdetails.Tables[0].Rows[0]["COUNTERFEIT_N_500"].ToString();
                txtHundredRupee_CF.Text = Dspickupdetails.Tables[0].Rows[0]["COUNTERFEIT_N_100"].ToString();
                txtFiftyRupee_CF.Text = Dspickupdetails.Tables[0].Rows[0]["COUNTERFEIT_N_50"].ToString();
                txtTwentyRupee_CF.Text = Dspickupdetails.Tables[0].Rows[0]["COUNTERFEIT_N_20"].ToString();
                txtTenRupee_CF.Text = Dspickupdetails.Tables[0].Rows[0]["COUNTERFEIT_N_10"].ToString();
                txtFiveRupee_CF.Text = Dspickupdetails.Tables[0].Rows[0]["COUNTERFEIT_N_5"].ToString();
                txtTwoRupee_CF.Text = Dspickupdetails.Tables[0].Rows[0]["COUNTERFEIT_N_2"].ToString();
                txtOneRupee_CF.Text = Dspickupdetails.Tables[0].Rows[0]["COUNTERFEIT_N_1"].ToString();
                txt20Coin_CF.Text = Dspickupdetails.Tables[0].Rows[0]["COUNTERFEIT_C_20Rupee"].ToString();
                txt10Coin_CF.Text = Dspickupdetails.Tables[0].Rows[0]["COUNTERFEIT_C_10"].ToString();
                txt5Coin_CF.Text = Dspickupdetails.Tables[0].Rows[0]["COUNTERFEIT_C_5"].ToString();
                txt2Coin_CF.Text = Dspickupdetails.Tables[0].Rows[0]["COUNTERFEIT_C_2"].ToString();
                txt1Coin_CF.Text = Dspickupdetails.Tables[0].Rows[0]["COUNTERFEIT_C_1"].ToString();
                txt50paisa_CF.Text = Dspickupdetails.Tables[0].Rows[0]["COUNTERFEIT_C_50"].ToString();
                txt25paisa_CF.Text = Dspickupdetails.Tables[0].Rows[0]["COUNTERFEIT_C_25"].ToString();
                txt20paisa_CF.Text = Dspickupdetails.Tables[0].Rows[0]["COUNTERFEIT_C_020"].ToString();
                txt10paisa_CF.Text = Dspickupdetails.Tables[0].Rows[0]["COUNTERFEIT_C_010"].ToString();
                txt5paisa_CF.Text = Dspickupdetails.Tables[0].Rows[0]["COUNTERFEIT_C_05"].ToString();

                txtTwoThousandRupee_Short.Text = Dspickupdetails.Tables[0].Rows[0]["SHORT_N_2000"].ToString();
                txtThousandRupee_Short.Text = Dspickupdetails.Tables[0].Rows[0]["SHORT_N_1000"].ToString();
                txtFiveHundradeRupee_Short.Text = Dspickupdetails.Tables[0].Rows[0]["SHORT_N_500"].ToString();
                txtHundredRupee_Short.Text = Dspickupdetails.Tables[0].Rows[0]["SHORT_N_100"].ToString();
                txtFiftyRupee_Short.Text = Dspickupdetails.Tables[0].Rows[0]["SHORT_N_50"].ToString();
                txtTwentyRupee_Short.Text = Dspickupdetails.Tables[0].Rows[0]["SHORT_N_20"].ToString();
                txtTenRupee_Short.Text = Dspickupdetails.Tables[0].Rows[0]["SHORT_N_10"].ToString();
                txtFiveRupee_Short.Text = Dspickupdetails.Tables[0].Rows[0]["SHORT_N_5"].ToString();
                txtTwoRupee_Short.Text = Dspickupdetails.Tables[0].Rows[0]["SHORT_N_2"].ToString();
                txtOneRupee_Short.Text = Dspickupdetails.Tables[0].Rows[0]["SHORT_N_1"].ToString();
                txt20Coin_Short.Text = Dspickupdetails.Tables[0].Rows[0]["SHORT_C_20Rupee"].ToString();
                txt10Coin_Short.Text = Dspickupdetails.Tables[0].Rows[0]["SHORT_C_10"].ToString();
                txt5Coin_Short.Text = Dspickupdetails.Tables[0].Rows[0]["SHORT_C_5"].ToString();
                txt2Coin_Short.Text = Dspickupdetails.Tables[0].Rows[0]["SHORT_C_2"].ToString();
                txt1Coin_Short.Text = Dspickupdetails.Tables[0].Rows[0]["SHORT_C_1"].ToString();
                txt50paisa_Short.Text = Dspickupdetails.Tables[0].Rows[0]["SHORT_C_50"].ToString();
                txt25paisa_Short.Text = Dspickupdetails.Tables[0].Rows[0]["SHORT_C_25"].ToString();
                txt20paisa_Short.Text = Dspickupdetails.Tables[0].Rows[0]["SHORT_C_020"].ToString();
                txt10paisa_Short.Text = Dspickupdetails.Tables[0].Rows[0]["SHORT_C_010"].ToString();
                txt5paisa_Short.Text = Dspickupdetails.Tables[0].Rows[0]["SHORT_C_05"].ToString();


                txtTwoThousandRupee_Excess.Text = Dspickupdetails.Tables[0].Rows[0]["EXCESS_N_2000"].ToString();
                txtThousandRupee_Excess.Text = Dspickupdetails.Tables[0].Rows[0]["EXCESS_N_1000"].ToString();
                txtFiveHundradeRupee_Excess.Text = Dspickupdetails.Tables[0].Rows[0]["EXCESS_N_500"].ToString();
                txtHundredRupee_Excess.Text = Dspickupdetails.Tables[0].Rows[0]["EXCESS_N_100"].ToString();
                txtFiftyRupee_Excess.Text = Dspickupdetails.Tables[0].Rows[0]["EXCESS_N_50"].ToString();
                txtTwentyRupee_Excess.Text = Dspickupdetails.Tables[0].Rows[0]["EXCESS_N_20"].ToString();
                txtTenRupee_Excess.Text = Dspickupdetails.Tables[0].Rows[0]["EXCESS_N_10"].ToString();
                txtFiveRupee_Excess.Text = Dspickupdetails.Tables[0].Rows[0]["EXCESS_N_5"].ToString();
                txtTwoRupee_Excess.Text = Dspickupdetails.Tables[0].Rows[0]["EXCESS_N_2"].ToString();
                txtOneRupee_Excess.Text = Dspickupdetails.Tables[0].Rows[0]["EXCESS_N_1"].ToString();
                txt20Coin_Excess.Text = Dspickupdetails.Tables[0].Rows[0]["EXCESS_C_20Rupee"].ToString();
                txt10Coin_Excess.Text = Dspickupdetails.Tables[0].Rows[0]["EXCESS_C_10"].ToString();
                txt5Coin_Excess.Text = Dspickupdetails.Tables[0].Rows[0]["EXCESS_C_5"].ToString();
                txt2Coin_Excess.Text = Dspickupdetails.Tables[0].Rows[0]["EXCESS_C_2"].ToString();
                txt1Coin_Excess.Text = Dspickupdetails.Tables[0].Rows[0]["EXCESS_C_1"].ToString();
                txt50paisa_Excess.Text = Dspickupdetails.Tables[0].Rows[0]["EXCESS_C_50"].ToString();
                txt25paisa_Excess.Text = Dspickupdetails.Tables[0].Rows[0]["EXCESS_C_25"].ToString();
                txt20paisa_Excess.Text = Dspickupdetails.Tables[0].Rows[0]["EXCESS_C_020"].ToString();
                txt10paisa_Excess.Text = Dspickupdetails.Tables[0].Rows[0]["EXCESS_C_010"].ToString();
                txt5paisa_Excess.Text = Dspickupdetails.Tables[0].Rows[0]["EXCESS_C_05"].ToString();


                txtThousandRupee_DRP.SelectedIndex = Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["CASHTYPEID_N_1000"]);
                txtFiveHundradeRupee_DRP.SelectedIndex = Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["CASHTYPEID_N_500"]);
                txtHundredRupee_DRP.SelectedIndex = Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["CASHTYPEID_N_100"]);
                txtFiftyRupee_DRP.SelectedIndex = Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["CASHTYPEID_N_50"]);
                txtTwentyRupee_DRP.SelectedIndex = Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["CASHTYPEID_N_20"]);
                txtTenRupee_DRP.SelectedIndex = Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["CASHTYPEID_N_10"]);
                txtFiveRupee_DRP.SelectedIndex = Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["CASHTYPEID_N_5"]);
                txtTwoRupee_DRP.SelectedIndex = Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["CASHTYPEID_N_2"]);
                txtOneRupee_DRP.SelectedIndex = Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["CASHTYPEID_C_1"]);
                txt20Coin_DRP.SelectedIndex = Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["CASHTYPEID_C_20Rupee"]);
                txt10Coin_DRP.SelectedIndex = Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["CASHTYPEID_C_10"]);
                txt5Coin_DRP.SelectedIndex = Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["CASHTYPEID_C_5"]);
                txt2Coin_DRP.SelectedIndex = Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["CASHTYPEID_C_2"]);
                txt1Coin_DRP.SelectedIndex = Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["CASHTYPEID_C_1"]);
                txt50paisa_DRP.SelectedIndex = Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["CASHTYPEID_C_50"]);
                txt25paisa_DRP.SelectedIndex = Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["CASHTYPEID_C_25"]);
                txt20paisa_DRP.SelectedIndex = Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["CASHTYPEID_C_020"]);
                txt10paisa_DRP.SelectedIndex = Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["CASHTYPEID_C_010"]);
                txt5paisa_DRP.SelectedIndex = Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["CASHTYPEID_C_05"]);
                txtTwoThousandRupee_DRP.SelectedIndex = Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["CASHTYPEID_N_2000"]);


                datepicker.Text = Dspickupdetails.Tables[0].Rows[0]["StartDate"].ToString();
                timepicker.Text = Dspickupdetails.Tables[0].Rows[0]["StartTime"].ToString();

                txtCameraNo.Text = Dspickupdetails.Tables[0].Rows[0]["camerano"].ToString();
                txtRemarks.Text = Dspickupdetails.Tables[0].Rows[0]["cashprocessing_remarks"].ToString();


                ClientScript.RegisterStartupScript(GetType(), "Javascript", "javascript:CalPhyamt();Cal_M();Cal_CF();Cal_Short();Cal_Excess();Cal_TotalAmount();Validate2000Amt();ValidateAmount();ValidateAmount500();ValidateAmount100();ValidateAmount50();ValidateAmount20();ValidateAmount10();ValidateAmount5();ValidateAmount2();ValidateAmount1();; ValidateAmountCoin10();ValidateAmountCoin5() ;ValidateAmountCoin22();ValidateAmountCoin1() ;ValidateAmountCoin50() ;ValidateAmountCoin25() ;ValidateAmountCoin20() ;ValidateAmountCoin10Paisa() ;ValidateAmountCoin5Paisa() ; Cal_TP();", true);
            }
        }
            catch(Exception ex)
            {
                throw ex;

            }
        
    }
    protected void UpdateButton_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(5000);
    }

   
}