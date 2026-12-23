using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.IO;
using System.Web.UI.HtmlControls;
using System.Web.Services;
using BASS.BrinksArya.BusinessLogicLayer;
//using System.Drawing;
public delegate string FillRightGriddel(string name);
public partial class UserControls_Pickup_NB : System.Web.UI.UserControl
{
    delegate void DelbtnViewDepSlip_Click(object sender, EventArgs e);
    public readonly String ONLY_NUMBER = "javascript:if((event.keyCode < 48) ||(event.keyCode > 57)){alert('Only Enter Number');event.returnValue = false;}";
  
    string branchids;
    List<Imglst> Images;
    DateTime ADatet, DDatet;
    //  public bool statusofaddnewdepseal;
    public string depslipnoall;
    //bool _selectionchanged;
    public string addcdpid;
    public bool btnbulkdep = false;
    public string SealFlg, DepositFlg;
    public string update;
    public string Status;
    public string drunstopid;
    StopEntry data;
    CDPService objCDP;
    #region properties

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

    



    public FileUpload _FileUpload
    {
        get
        {

            return (FileUpload)ViewState["FileUpload"];

        }
        set { ViewState["FileUpload"] = value; }
    }
    public int _servicetype
    {
        get
        {
            if (ViewState["servicetype"] != null)
            {
                return int.Parse(ViewState["servicetype"] + "");
            }
            else
            {
                return 0;
            }
        }
        set { ViewState["servicetype"] = value; }
    }
    public Boolean _View_Discrepancy
    {
        get
        {
            if (ViewState["View_Discrepancy"] != null)
            {
                return (Boolean)ViewState["View_Discrepancy"];
            }
            else
            {
                return false;
            }
        }
        set { ViewState["View_Discrepancy"] = value; }
    }

    public Boolean _burialdisc_flg
    {
        get
        {
            if (ViewState["burialdisc_flg"] != null)
            {
                return (Boolean)ViewState["burialdisc_flg"];
            }
            else
            {
                return false;
            }
        }
        set { ViewState["burialdisc_flg"] = value; }
    }

    public Boolean _ADDDISCRFLAG
    {
        get
        {
            if (ViewState["ADDDISCRFLAG"] != null)
            {
                return (Boolean)ViewState["ADDDISCRFLAG"];
            }
            else
            {
                return false;
            }
        }
        set { ViewState["ADDDISCRFLAG"] = value; }
    }
    
    public Boolean _DisFlag_Pickupdetails
    {
        get
        {
            if (ViewState["DisFlag_Pickupdetails"] != null)
            {
                return (Boolean)ViewState["DisFlag_Pickupdetails"];
            }
            else
            {
                return false;
            }
        }
        set { ViewState["DisFlag_Pickupdetails"] = value; }
    }

    public decimal tot_amount_phy
    {
        get
        {
            if (ViewState["tot_amount_phy1"] != null)
            {
                return Convert.ToInt32(ViewState["tot_amount_phy1"] + "");
            }
            else
            {
                return 0;
            }
        }
        set { ViewState["tot_amount_phy1"] = value; }
    }
    public decimal tot_amount_phy_discr
    {
        get
        {
            if (ViewState["tot_amount_phy1_discr"] != null)
            {
                return Convert.ToDecimal(ViewState["tot_amount_phy1_discr"] + "");
            }
            else
            {
                return 0;
            }
        }
        set { ViewState["tot_amount_phy1_discr"] = value; }
    }
    public static DataTable dt_table;
    public static GridView _gv;
    public DataTable _LeftTable
    {
        get { return (DataTable)ViewState["LeftTable"]; }

        set { ViewState["LeftTable"] = value; }
    }
    public DataTable selectedTable
    {
        get { return (DataTable)ViewState["selectedTable"]; }
        set { ViewState["selectedTable"] = value; }
    }
    public DataTable DiscrepancyTable
    {
        get { return (DataTable)ViewState["DiscrepancyTable"]; }
        set { ViewState["DiscrepancyTable"] = value; }
    }
    public DataTable UpdateDiscrepancyTable
    {
        get { return (DataTable)ViewState["UpdateDiscrepancyTable"]; }
        set { ViewState["UpdateDiscrepancyTable"] = value; }
    }
    public decimal Selectted_tot_amount_phy
    {
        get
        {
            if (ViewState["Selected_tot_amount_phy"] != null)
            {
                return Convert.ToInt32(ViewState["Selected_tot_amount_phy"] + "");
            }
            else
            {
                return 0;
            }
        }
        set { ViewState["Selected_tot_amount_phy"] = value; }
    }

    public decimal Selectted_tot_amount_phy_discr
    {
        get
        {
            if (ViewState["Selected_tot_amount_phy_dis"] != null)
            {
                return Convert.ToDecimal(ViewState["Selected_tot_amount_phy_dis"] + "");
            }
            else
            {
                return 0;
            }
        }
        set { ViewState["Selected_tot_amount_phy_dis"] = value; }
    }
    public string _ServiceCustomer
    {
        get
        {
            if (ViewState["customer"].ToString() != "")
            {
                return ViewState["customer"] + "";
            }
            else
            {
                return "";
            }
        }

        set { ViewState["customer"] = value; }
    }
    public string _Billtocustomername
    {
        get
        {
            if (ViewState["Billtocustomername"].ToString() != "")
            {
                return ViewState["Billtocustomername"] + "";
            }
            else
            {
                return "";
            }
        }

        set { ViewState["Billtocustomername"] = value; }
    }
    public int _Billtocustomerid
    {
        get
        {
            if (ViewState["billtocustomerid"] != null)
            {
                return Convert.ToInt32(ViewState["billtocustomerid"] + "");
            }
            else
            {
                return 0;
            }
        }
        set { ViewState["billtocustomerid"] = value; }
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
    public int ServiceTypeID
    {
        get
        {
            if (ViewState["servicetypeid"] != null)
            {
                return Convert.ToInt32(ViewState["servicetypeid"] + "");
            }
            else
            {
                return 0;
            }
        }
        set { ViewState["servicetypeid"] = value; }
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
    public string _pickupcdpids
    {
        get
        {
            if (ViewState["pickupcdpids"].ToString() != "")
            {
                return ViewState["pickupcdpids"] + "";
            }
            else
            {
                return "";
            }
        }

        set { ViewState["pickupcdpids"] = value; }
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
    public int _Sealid
    {

        get
        {
            if (ViewState["cdpsealid"] != null)
            {
                return Int32.Parse(ViewState["cdpsealid"] + "");
            }
            else
            {
                return 0;
            }
        }
        set { ViewState["cdpsealid"] = value; }
    }
    public string _CDPID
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
    public bool _Statusofaddnewdepseal
    {
        get
        {
            if (ViewState["statusofaddnewdepseal"] != null)
            {
                return Convert.ToBoolean(ViewState["statusofaddnewdepseal"]);
            }
            else
            {
                return false;
            }
        }
        set { ViewState["statusofaddnewdepseal"] = value; }
    }
    public string _adddeposit
    {
        get
        {
            if (ViewState["adddeposit"] != null)
            {
                return ViewState["adddeposit"] + "";
            }
            else
            {
                return "";
            }
        }

        set { ViewState["adddeposit"] = value; }
    }

    public int _Stopclientcodeid
    {
        get
        {
            if (ViewState["stopclientcodeid"] != null)
            {
                return Int32.Parse(ViewState["stopclientcodeid"] + "");
            }
            else
            {
                return 0;
            }
        }
        set { ViewState["stopclientcodeid"] = value; }
    }
    public int? _subcustcodeId
    {
        get
        {
            if (ViewState["subcustcode"] != null)
            {
                return Int32.Parse(ViewState["subcustcode"] + "");
            }
            else
            {
                return null;
            }
        }
        set { ViewState["subcustcode"] = value; }
    }
    public string _subcustcode
    {
        get
        {
            if (ViewState["subcustcode"] != null)
            {
                return ViewState["subcustcode"] + "";
            }
            else
            {
                return "";
            }
        }
        set { ViewState["subcustcode"] = value; }
    }
    public string _ClientCode
    {
        get
        {
            if (ViewState["clientcode"] != null)
            {
                return ViewState["clientcode"] + "";
            }
            else
            {
                return "";
            }
        }
        set { ViewState["clientcode"] = value; }
    }
    public int _Vehicleid
    {
        get { return Convert.ToInt32(ViewState["Vehicleid"]); }
        set { ViewState["Vehicleid"] = value; }
    }
    public int _branchid
    {
        get { return Convert.ToInt32(ViewState["branchid"]); }
        set { ViewState["branchid"] = value; }
    }
    public string _branchname
    {
        get { return ViewState["branchname"] + ""; }
        set { ViewState["branchname"] = value; }
    }
    public string _Stopname
    {
        get { return ViewState["stopname"] + ""; }
        set { ViewState["stopname"] = value; }
    }
    public string _StopDesc
    {
        get { return ViewState["stopdesc"] + ""; }
        set { ViewState["stopdesc"] = value; }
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
    public int? _IsClose
    {
        get
        {
            if (ViewState["IsClose"] != null)
            {
                return Int32.Parse(ViewState["IsClose"] + "");
            }
            else
            {
                return null;
            }
        }
        set { ViewState["IsClose"] = value; }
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
    public bool _Selectionchanged
    {
        get
        {
            if (ViewState["Selectionchanged"] != null)
            {
                return Convert.ToBoolean(ViewState["Selectionchanged"]);
            }
            else
            {
                return false;
            }
        }
        set { ViewState["Selectionchanged"] = value; }
    }
    public DateTime? _Arrivaldate
    {
        get
        {
            if (ViewState["Arrivaldate"] != null)
            {
                return Convert.ToDateTime(ViewState["Arrivaldate"]);
            }
            else
            {
                return null;
            }
            ;
        }
        set { ViewState["Arrivaldate"] = value; }
    }
    public DateTime? _Arrivaltime
    {
        get
        {
            if (ViewState["Arrivaltime"] != null)
            {
                return Convert.ToDateTime(ViewState["Arrivaltime"]);
            }
            else
            {
                return null;
            }
        }
        set { ViewState["Arrivaltime"] = value; }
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
    public int _kmpermin
    {
        get
        {
            if (ViewState["kmpermin"] != null)
            {
                return Convert.ToInt32(ViewState["kmpermin"]);
            }
            else
            {
                return 0;
            }
        }
        set { ViewState["kmpermin"] = value; }
    }
    public bool _btnCheque
    {
        get
        {
            if (ViewState["btnCheque"] != null)
            {
                return (bool)ViewState["btnCheque"];
            }
            else
            {
                return false;
            }
        }
        set { ViewState["btnCheque"] = value; }
    }
    # endregion
    string txtbulkdeamt, txtamt, tparri, datepickdep, tpdep, billtocustomer, cmbservicetype, txtkm, txtchallanno, tbstopName, txtdepslipno, txtscratchno, txtsealno;
    string datepickarri, branchname;
    Common objCommon = new Common();
    protected void Page_Load(object sender, EventArgs e)
    {
        //  ScriptManager.RegisterStartupScript(this, GetType(), "alert", "CheckGridBurial();CheckGridSelected();",true);

        ///        (Parent.FindControl("ScriptManager1") as ScriptManager).EnablePageMethods = true;
        ///        


        if (!IsPostBack)
        {

            ViewState["PendingPickups"] = "";
            ViewState["SelectedPickups"] = "";
            ViewState["BurialSelectedPickups"] = "";
            ViewState["DiscrPendingPickups"] = "";
            ViewState["DiscrSelectedPickups"] = "";
            ViewState["DiscrInsertedPickups"] = "";
            ViewState["viewdepslipno"] = false;
            btnOK.Click += new EventHandler(btnOK_Click);

            ValidateTextBox();
        }
        else
        {

            if ((bool)ViewState["viewdepslipno"] == true)
            {
                depslipPopup.Show();
                DelbtnViewDepSlip_Click objdel = new DelbtnViewDepSlip_Click(btnViewDepSlip_Click);
                objdel.Invoke(null, null);
            }
        }
        SealFlg = "";
        DepositFlg = "";
        DepositTotalAmount.Attributes.Add("readonly", "readonly");
        PhysicalTotalAmount.Attributes.Add("readonly", "readonly");
        lblThousandRupee.Attributes.Add("readonly", "readonly");
        lblFiveHundredRupee.Attributes.Add("readonly", "readonly");
        lblHundredRupee.Attributes.Add("readonly", "readonly");
        lblFiftyRupee.Attributes.Add("readonly", "readonly");
        lblTwentyRupee.Attributes.Add("readonly", "readonly");
        lblTenRupee.Attributes.Add("readonly", "readonly");
        lblFiveRupee.Attributes.Add("readonly", "readonly");
        lblTwoRupee.Attributes.Add("readonly", "readonly");
        lblOneRupee.Attributes.Add("readonly", "readonly");


        diffThousandRupee.Attributes.Add("readonly", "readonly");
        diffFiveHundredRupee.Attributes.Add("readonly", "readonly");
        diffHundredRupee.Attributes.Add("readonly", "readonly");
        diffFiftyRupee.Attributes.Add("readonly", "readonly");
        diffTwentyRupee.Attributes.Add("readonly", "readonly");
        diffTenRupee.Attributes.Add("readonly", "readonly");
        diffFiveRupee.Attributes.Add("readonly", "readonly");
        diffTwoRupee.Attributes.Add("readonly", "readonly");
        diffOneRupee.Attributes.Add("readonly", "readonly");

        lbl10Coin.Attributes.Add("readonly", "readonly");
        lbl5Coin.Attributes.Add("readonly", "readonly");
        lbl2Coin.Attributes.Add("readonly", "readonly");
        lbl1Coin.Attributes.Add("readonly", "readonly");
        lbl50paisa.Attributes.Add("readonly", "readonly");
        lbl25paisa.Attributes.Add("readonly", "readonly");
        lbl20paisa.Attributes.Add("readonly", "readonly");
        lbl10paisa.Attributes.Add("readonly", "readonly");
        lbl5paisa.Attributes.Add("readonly", "readonly");
        lbl1Paisa.Attributes.Add("readonly", "readonly");

        diff10Coin.Attributes.Add("readonly", "readonly");
        diff5Coin.Attributes.Add("readonly", "readonly");
        diff2Coin.Attributes.Add("readonly", "readonly");
        diff1coin.Attributes.Add("readonly", "readonly");
        diff50paisa.Attributes.Add("readonly", "readonly");
        diff25paisa.Attributes.Add("readonly", "readonly");
        diff20paisa.Attributes.Add("readonly", "readonly");
        diff10paisa.Attributes.Add("readonly", "readonly");
        diff5paisa.Attributes.Add("readonly", "readonly");
        diff1Paisa.Attributes.Add("readonly", "readonly");


    }

    private void ValidateTextBox()
    {




        Text1000M.Attributes.Add("OnKeypress", ONLY_NUMBER);
        Text500M.Attributes.Add("OnKeypress", ONLY_NUMBER);
        Text100M.Attributes.Add("OnKeypress", ONLY_NUMBER);
        Text50M.Attributes.Add("OnKeypress", ONLY_NUMBER);
        Text20M.Attributes.Add("OnKeypress", ONLY_NUMBER);
        Text10M.Attributes.Add("OnKeypress", ONLY_NUMBER);
        Text5M.Attributes.Add("OnKeypress", ONLY_NUMBER);
        Text2M.Attributes.Add("OnKeypress", ONLY_NUMBER);
        Text1M.Attributes.Add("OnKeypress", ONLY_NUMBER);

        // CounterFiet

        Text1000C.Attributes.Add("OnKeypress", ONLY_NUMBER);
        Text500C.Attributes.Add("OnKeypress", ONLY_NUMBER);
        Text100C.Attributes.Add("OnKeypress", ONLY_NUMBER);
        Text50C.Attributes.Add("OnKeypress", ONLY_NUMBER);
        Text20C.Attributes.Add("OnKeypress", ONLY_NUMBER);
        Text10C.Attributes.Add("OnKeypress", ONLY_NUMBER);
        Text5C.Attributes.Add("OnKeypress", ONLY_NUMBER);
        Text2C.Attributes.Add("OnKeypress", ONLY_NUMBER);
        Text1C.Attributes.Add("OnKeypress", ONLY_NUMBER);

        // S/E

        Text1000s.Attributes.Add("OnKeypress", ONLY_NUMBER);
        Text500s.Attributes.Add("OnKeypress", ONLY_NUMBER);
        Text100s.Attributes.Add("OnKeypress", ONLY_NUMBER);
        Text50s.Attributes.Add("OnKeypress", ONLY_NUMBER);
        Text20s.Attributes.Add("OnKeypress", ONLY_NUMBER);
        Text10s.Attributes.Add("OnKeypress", ONLY_NUMBER);
        Text5s.Attributes.Add("OnKeypress", ONLY_NUMBER);
        Text2s.Attributes.Add("OnKeypress", ONLY_NUMBER);
        Text1s.Attributes.Add("OnKeypress", ONLY_NUMBER);


        Text1000e.Attributes.Add("OnKeypress", ONLY_NUMBER);
        Text500e.Attributes.Add("OnKeypress", ONLY_NUMBER);
        Text100e.Attributes.Add("OnKeypress", ONLY_NUMBER);
        Text50e.Attributes.Add("OnKeypress", ONLY_NUMBER);
        Text20e.Attributes.Add("OnKeypress", ONLY_NUMBER);
        Text10e.Attributes.Add("OnKeypress", ONLY_NUMBER);
        Text5e.Attributes.Add("OnKeypress", ONLY_NUMBER);
        Text2e.Attributes.Add("OnKeypress", ONLY_NUMBER);
        Text1e.Attributes.Add("OnKeypress", ONLY_NUMBER);


        Text1000M.Attributes.Add("onchange", "return updateamt();");
        Text500M.Attributes.Add("onchange", "return updateamt();");
        Text100M.Attributes.Add("onchange", "return updateamt();");
        Text50M.Attributes.Add("onchange", "return updateamt();");
        Text20M.Attributes.Add("onchange", "return updateamt();");
        Text10M.Attributes.Add("onchange", "return updateamt();");
        Text5M.Attributes.Add("onchange", "return updateamt();");
        Text2M.Attributes.Add("onchange", "return updateamt();");
        Text1M.Attributes.Add("onchange", "return updateamt();");


        Text1000C.Attributes.Add("onchange", "return updateamt();");
        Text500C.Attributes.Add("onchange", "return updateamt();");
        Text100C.Attributes.Add("onchange", "return updateamt();");
        Text50C.Attributes.Add("onchange", "return updateamt();");
        Text20C.Attributes.Add("onchange", "return updateamt();");
        Text10C.Attributes.Add("onchange", "return updateamt();");
        Text5C.Attributes.Add("onchange", "return updateamt();");
        Text2C.Attributes.Add("onchange", "return updateamt();");
        Text1C.Attributes.Add("onchange", "return updateamt();");

        Text1000s.Attributes.Add("onchange", "return updateamt();");
        Text500s.Attributes.Add("onchange", "return updateamt();");
        Text100s.Attributes.Add("onchange", "return updateamt();");
        Text50s.Attributes.Add("onchange", "return updateamt();");
        Text20s.Attributes.Add("onchange", "return updateamt();");
        Text10s.Attributes.Add("onchange", "return updateamt();");
        Text5s.Attributes.Add("onchange", "return updateamt();");
        Text2s.Attributes.Add("onchange", "return updateamt();");
        Text1s.Attributes.Add("onchange", "return updateamt();");

        Text1000e.Attributes.Add("onchange", "return updateamt();");
        Text500e.Attributes.Add("onchange", "return updateamt();");
        Text100e.Attributes.Add("onchange", "return updateamt();");
        Text50e.Attributes.Add("onchange", "return updateamt();");
        Text20e.Attributes.Add("onchange", "return updateamt();");
        Text10e.Attributes.Add("onchange", "return updateamt();");
        Text5e.Attributes.Add("onchange", "return updateamt();");
        Text2e.Attributes.Add("onchange", "return updateamt();");
        Text1e.Attributes.Add("onchange", "return updateamt();");

    }
    private DataTable CreateDiscrDataTable()
    {
        DataTable dTable = new DataTable();

        dTable.Columns.Add("depositDiscrmappingid");
        dTable.Columns.Add("depositcdpid");
        dTable.Columns.Add("discr_Cdpid");
        dTable.Columns.Add("stopname");
        dTable.Columns.Add("pickupdate");
        dTable.Columns.Add("Remaining_Amt");
        dTable.Columns.Add("Discr_Total_Amt");
        dTable.Columns.Add("N1000");
        dTable.Columns.Add("N500");
        dTable.Columns.Add("N100");
        dTable.Columns.Add("N50");
        dTable.Columns.Add("N20");
        dTable.Columns.Add("N10");
        dTable.Columns.Add("N5");
        dTable.Columns.Add("N2");
        dTable.Columns.Add("N1");


        dTable.Rows.Add(dTable.NewRow());
        return dTable;
    }
    private DataTable CreateDataTable()
    {
        DataTable dTable = new DataTable();


        dTable.Columns.Add("cdpid");
        dTable.Columns.Add("dailyrunstopid");
        dTable.Columns.Add("rundate");
        dTable.Columns.Add("servicetype");
        dTable.Columns.Add("stopname");
        dTable.Columns.Add("routeno");
        dTable.Columns.Add("billtocustomer");
        dTable.Columns.Add("Customername");
        dTable.Columns.Add("pickupamount_depslip");
        dTable.Columns.Add("pickupamount_actual");
        dTable.Columns.Add("note_1000");
        dTable.Columns.Add("note_500");
        dTable.Columns.Add("note_100");
        dTable.Columns.Add("note_50");
        dTable.Columns.Add("note_20");
        dTable.Columns.Add("note_10");
        dTable.Columns.Add("note_5");
        dTable.Columns.Add("note_2");
        dTable.Columns.Add("note_1");

        dTable.Columns.Add("coin_5");
        dTable.Columns.Add("coin_2");
        dTable.Columns.Add("coin_1");

        dTable.Columns.Add("coin_050");
        dTable.Columns.Add("coin_025");
        dTable.Columns.Add("coin_010");
        dTable.Columns.Add("coin_005");
        dTable.Columns.Add("coin_001");
        dTable.Columns.Add("coin_020");
        dTable.Columns.Add("coin_10");
        dTable.Columns.Add("ischeck");
        dTable.Columns.Add("depositcdpid");
        dTable.Columns.Add("depslipno");
        dTable.Columns.Add("stoptypename");


        dTable.Rows.Add(dTable.NewRow());
        return dTable;
    }
    protected void btnSave_NB_Click(object sender, EventArgs e)
    {
        //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "<script type='text/javascript'>pageLoad();</script>", false);
        datepickarri = DateTime.ParseExact((Parent.FindControl("UserHeaderdetails").FindControl("txtArrivalTime") as TextBox).Text, "dd/MM/yyyy", null).ToString("MM/dd/yyyy");
        tparri = (Parent.FindControl("UserHeaderdetails").FindControl("txtArrivalhoursecond") as TextBox).Text;
        datepickdep = DateTime.ParseExact((Parent.FindControl("UserHeaderdetails").FindControl("txtDepartureTime") as TextBox).Text, "dd/MM/yyyy", null).ToString("MM/dd/yyyy");
        tpdep = (Parent.FindControl("UserHeaderdetails").FindControl("txtDeparturehoursecond") as TextBox).Text;
        billtocustomer = (Parent.FindControl("ddlBillingCustomer") as DropDownList).SelectedValue;
        cmbservicetype = (Parent.FindControl("UserHeaderdetails").FindControl("ddlServiceType_Header") as DropDownList).SelectedValue;
        txtkm = (Parent.FindControl("UserHeaderdetails").FindControl("txtKm") as TextBox).Text;
        txtamt = (Parent.FindControl("UserHeaderdetails").FindControl("txtLibilityAmount") as TextBox).Text;
        txtchallanno = Challan_SRno_PickupNB.Text;
        tbstopName = (Parent.FindControl("lblStopName2") as Label).Text;
        txtdepslipno = txtDepSlipNo_PickupNB.Text;
        txtscratchno = txtScratchCardNo_Pickup.Text;
        txtsealno = txtSealno_PickupNB.Text;
        //   StopResult obj22 = new StopResult.GetObject();
        _branchid = Convert.ToInt32((Parent.FindControl("ddlBranch") as DropDownList).SelectedValue);
        _servicetype = Convert.ToInt32(cmbservicetype);
        // _branchname = (Parent.FindControl("ddlBranch") as DropDownList).SelectedItem+"";
        string tbtotalamount = DepositTotalAmount.Text; //(UserDeno.FindControl("DepositTotalAmount") as TextBox).Text;
        if (_branchid == 0)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Select Branch.');", true);
        }
        else
        {


            if (!string.IsNullOrEmpty(datepickarri.ToString()) && !string.IsNullOrEmpty(tparri.ToString()))
            {
                DateTime starttime = new DateTime(Convert.ToDateTime(_Arrivaldate).Year, Convert.ToDateTime(_Arrivaldate).Month, Convert.ToDateTime(_Arrivaldate).Day, Convert.ToDateTime(_Arrivaltime).Hour, Convert.ToDateTime(_Arrivaltime).Minute, Convert.ToDateTime(_Arrivaltime).Second);
                TimeSpan tparrtime = TimeSpan.Parse(tparri.ToString());
                //  DateTime tparrtime = Convert.ToDateTime(tparri.ToString());
                DateTime arrdate = Convert.ToDateTime(datepickarri);// Convert.ToDateTime(datepickarri.ToString());
                ADatet = new DateTime(arrdate.Year, arrdate.Month, arrdate.Day, tparrtime.Hours, tparrtime.Minutes, tparrtime.Seconds);
                if (!string.IsNullOrEmpty(datepickdep.ToString()) && !string.IsNullOrEmpty(tpdep.ToString()))
                {

                    DateTime depdate = Convert.ToDateTime(datepickdep);
                    TimeSpan tpdeptime = TimeSpan.Parse(tpdep.ToString()); // Convert.ToDateTime(tpdep);
                    DDatet = new DateTime(depdate.Year, depdate.Month, depdate.Day, tpdeptime.Hours, tpdeptime.Minutes, tpdeptime.Seconds);


                    if (billtocustomer.ToLower().Contains("kotak ") && string.IsNullOrEmpty(txtchallanno))
                    {
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please Fill Challan/SR no.');", true);

                        //txtchallanno.Focus()
                        return;
                    }
                    //06012016 ddlServiceType_Header
                    //var srvctyplst = servicetypelist.Where(i => i.servicetypeid == Convert.ToInt32(cmbservicetype)).ToList();
                    //bool isamtreq = false;
                    //if (srvctyplst.Count > 0)
                    //{
                    //    isamtreq = (bool)srvctyplst[0].isamtrequired;
                    //}
                    //if ((cmbClientCode.SelectedValue + "" == "" || cmbClientCode.SelectedValue + "" == "0") && rowdatastopsnames.Operat == "1" && Convert.ToInt32(cmbservicetype.SelectedValue) == 61 && isamtreq == true) //  && rowdatastopsnames.Isamtrequired == "1"  Convert.ToInt32(cmbservicetype.SelectedValue) 19012016 && rowdatastopsnames.Servicetypeid == 61
                    //{
                    //    ClassAlert.ShowAlert("Please Select Client Code.");
                    //    cmbClientCode.Focus();
                    //    return;
                    //}


                    if (!string.IsNullOrEmpty(txtkm))
                    {
                        if (Convert.ToInt32(txtkm) > 0)
                        {
                            if (ADatet >= starttime)
                            {

                                if (Convert.ToDateTime(ADatet) <= DDatet)
                                {
                                    if (Convert.ToDateTime(DDatet) >= ADatet)
                                    {


                                        if (tbstopName.Length > 0)
                                        {
                                            if (txtdepslipno.Length > 0)
                                            {
                                                if (txtdepslipno.Length >= _Mindepsliplength)
                                                {
                                                    if (txtscratchno.Length > 0)
                                                    {

                                                        if (txtdepslipno.Length > 0 && txtsealno.Length > 0 && txtscratchno.Length > 0)
                                                        {
                                                            // NotesCalculation();
                                                            // CoinsCalculation();
                                                            if (Convert.ToDecimal(tbtotalamount == string.Empty || tbtotalamount == null ? "0" : tbtotalamount) > 0)
                                                            {
                                                                if (Convert.ToInt32(cmbservicetype) >= 0)
                                                                {
                                                                    if (_Statusofaddnewdepseal || Convert.ToInt32(_IsClose) == 1)
                                                                    {
                                                                        btncall();

                                                                    }

                                                                    else
                                                                    {
                                                                        depslipnoall = txtdepslipno;
                                                                        Getprevkmreading(_Dailyrunid, _Dailyrunstopid, ADatet, DDatet, Convert.ToInt32(txtkm));



                                                                    }
                                                                }
                                                                else
                                                                {

                                                                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Select Servicetype.');", true);
                                                                }
                                                            }
                                                            else
                                                            {

                                                                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Enter Denominations.');", true);
                                                            }


                                                        }

                                                        else
                                                        {
                                                            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Fill SealNo.');", true);
                                                            txtSealno_PickupNB.Focus();
                                                            //    txtsealno.Focus();
                                                        }



                                                    }
                                                    else
                                                    {
                                                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Fill ScartchCardNo.');", true);
                                                        txtScratchCardNo_Pickup.Focus();
                                                        //txtscratchno.Focus();

                                                    }
                                                }
                                                else
                                                {
                                                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert(' DepslipNo Should Be Minimum "+ _Mindepsliplength +" Digits. ');", true);
                                                    txtDepSlipNo_PickupNB.Focus();
                                                    //txtdepslipno.Focus();
                                                }
                                            }
                                            else
                                            {
                                                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Fill DepslipNo.');", true);
                                                txtDepSlipNo_PickupNB.Focus();
                                                //txtdepslipno.Focus();
                                            }
                                        }
                                        else
                                        {

                                            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Select StopName.');", true);
                                        }
                                    }
                                    else
                                    {
                                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Departure Time time should be grater than or equal to Arrival  Time. ');", true);

                                    }

                                }
                                else
                                {
                                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Arrival Time should be less than or equal to  Departure Time. ');", true);

                                }

                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Arrival Time should be grater than or equal to  Route Start Time. ');", true);

                            }
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Km Can  not be Zero. ');", true);

                        }
                    }
                    else
                    {

                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Enter Km.');", true);
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Select Departure Date and Time ');", true);

                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Select Arrival Date and Time');", true);

            }
        }
    }

    private void Getprevkmreading(string _Dailyrunid, long _Dailyrunstopid, DateTime ADatet1, DateTime DDatet, int p)
    {
        objCDP = new CDPService();
        DataSet ds = objCDP.Getprevkmreading(_Dailyrunid, _Dailyrunstopid, ADatet1);
        
        if (ds.Tables[0].Rows.Count > 0)
        {
            int kmpre = Convert.ToInt32(ds.Tables[0].Rows[0]["km"].ToString());

            DateTime priviousdeptime = Convert.ToDateTime(ds.Tables[0].Rows[0]["departuretime"].ToString());
            TimeSpan TimeDifference = ADatet - priviousdeptime;
            int days = Convert.ToInt32(TimeDifference.Days);
            int hours = Convert.ToInt32(TimeDifference.Hours);
            int mints = Convert.ToInt32(TimeDifference.Minutes);
            int totalmints = Convert.ToInt32(TimeDifference.TotalMinutes);
            int kmuserenter = Convert.ToInt32(txtkm);
            int kmdiff = kmuserenter - kmpre;
            int travelkmexpect = totalmints * _kmpermin;
            if (kmdiff <= travelkmexpect)
            {
                if (_btnCheque)
                {
                    // ChequeStatus();
                }
                else
                {
                    Getstopsatus(Convert.ToInt32(_branchid), txtDepSlipNo_PickupNB.Text, _RunDate);
                }

            }

            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('You Have Travelled " + kmdiff + " Km with in " + totalmints + " minutes.Please verify and input correct km reading or Arrivaltime to Complete this entry.   ');", true);
                //ClassAlert.ShowAlert(" As per Brinks policy it is not possible for Vehicle to travel " + kmdiff  + " km  with in " +  totalmints  + " minits ");
            }

        }
        else
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Contact Admin ');", true);
        }
    }

    private void Getstopsatus(int branchid, string depslipno, DateTime? _RunDate)
    {
        DataSet ds = objCDP.Getstopstatus(branchid, depslipno, _RunDate);
        if (_AddEdit == "Add")
        {
            if (btnbulkdep)
            {
                GetRouteSheetTimeCheck(_Dailyrunid, Convert.ToInt32(txtkm), DDatet, ADatet, _Dailyrunstopid, _Vehicleid);
            }
            else
            {


                if (ds.Tables[0].Rows.Count > 0)
                {
                    ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('Depslipno already Exisist ');", true);
                }
                else
                {
                    if (StopTypeID + "" == "7" && (ServiceTypeID + "" == "16" || ServiceTypeID + "" == "62") && (Convert.ToDouble(DepositTotalAmount.Text) != Convert.ToDouble(PhysicalTotalAmount.Text)))
                    {
                        GetRouteSheetTimeCheck_burial(_Dailyrunid, Convert.ToInt32(txtkm), DDatet, ADatet, _Dailyrunstopid, _Vehicleid);
                    }
                    else
                    {
                        GetRouteSheetTimeCheck(_Dailyrunid, Convert.ToInt32(txtkm), DDatet, ADatet, _Dailyrunstopid, _Vehicleid);
                    }


                }
            }
        }
        else
        {
            if (StopTypeID + "" == "7" && (ServiceTypeID + "" == "16" || ServiceTypeID + "" == "62") && (Convert.ToDouble(DepositTotalAmount.Text) != Convert.ToDouble(PhysicalTotalAmount.Text)))
            {
                GetRouteSheetTimeCheck_burial(_Dailyrunid, Convert.ToInt32(txtkm), DDatet, ADatet, _Dailyrunstopid, _Vehicleid);
            }
            else
            {
                GetRouteSheetTimeCheck(_Dailyrunid, Convert.ToInt32(txtkm), DDatet, ADatet, _Dailyrunstopid, _Vehicleid);
            }

        }
    }
    private void GetRouteSheetTimeCheck_burial(string _Dailyrunid, int p, DateTime DDatet, DateTime ADatet, long _Dailyrunstopid, int _Vehicleid)
    {
        objCDP = new CDPService();
        int? i = objCDP.RoutesheetTimeKmCheck(_Dailyrunid, p, DDatet, ADatet, _Dailyrunstopid, _Vehicleid);
        if (i == 0 || i == null)
        {
            Text1000M.Text = "0";
            Text500M.Text = "0";
            Text100M.Text = "0";
            Text50M.Text = "0";
            Text20M.Text = "0";
            Text10M.Text = "0";
            Text5M.Text = "0";
            Text2M.Text = "0";
            Text1M.Text = "0";

            Text1000C.Text = "0";
            Text500C.Text = "0";
            Text100C.Text = "0";
            Text50C.Text = "0";
            Text20C.Text = "0";
            Text10C.Text = "0";
            Text5C.Text = "0";
            Text2C.Text = "0";
            Text1C.Text = "0";

            Text1000s.Text = "0";
            Text500s.Text = "0";
            Text100s.Text = "0";
            Text50s.Text = "0";
            Text20s.Text = "0";
            Text10s.Text = "0";
            Text5s.Text = "0";
            Text2s.Text = "0";
            Text1s.Text = "0";

            Text1000e.Text = "0";
            Text500e.Text = "0";
            Text100e.Text = "0";
            Text50e.Text = "0";
            Text20e.Text = "0";
            Text10e.Text = "0";
            Text5e.Text = "0";
            Text2e.Text = "0";
            Text1e.Text = "0";




            TextBoxMNotes.Text = "0";
            TextBoxNotesF.Text = "0";
            TextBoxNotes.Text = "0";
            TextBoxNotee.Text = "0";


            TextBoxMAmt.Text = "0";
            TextBoxAmtF.Text = "0";
            TextBoxAmts.Text = "0";
            TextBoxAmtExcess.Text = "0";

            TextBoxMNotes.Attributes.Add("readonly", "readonly");
            TextBoxNotesF.Attributes.Add("readonly", "readonly");
            TextBoxNotes.Attributes.Add("readonly", "readonly");
            TextBoxNotee.Attributes.Add("readonly", "readonly");

            TextBoxMAmt.Attributes.Add("readonly", "readonly");
            TextBoxAmtF.Attributes.Add("readonly", "readonly");
            TextBoxAmts.Attributes.Add("readonly", "readonly");
            TextBoxAmtExcess.Attributes.Add("readonly", "readonly");


            txtdsnote.Text = "0";
            txtdsnoteamt.Text = "0";
            TxtRemarks.Text = "";
            txtdsnote.Attributes.Add("readonly", "readonly");
            txtdsnoteamt.Attributes.Add("readonly", "readonly");

            lblbranchname.Text = _branchname;
            LblBillingCust.Text = _Billtocustomername;
            LblServiseCust.Text = _ServiceCustomer;
            Lblstopid.Text = _Stopname;
            Lblpickupdate.Text = Convert.ToDateTime(_Arrivaldate).ToString("dd/MM/yyyy");
            LblDepNo.Text = txtDepSlipNo_PickupNB.Text;
            LblSealNo.Text = txtSealno_PickupNB.Text;
            LblActualamount.Text = PhysicalTotalAmount.Text;
            LblSlipAmt.Text = DepositTotalAmount.Text;
            lblDiff.ForeColor = System.Drawing.Color.Red;
            lblDiff.Text = (Convert.ToDecimal(DepositTotalAmount.Text) - Convert.ToDecimal(PhysicalTotalAmount.Text)) + "";
            _burialdisc_flg = true;

            objCDP = new CDPService();
            if (_CDPID != "")
            {

                DataSet discrds = objCDP.GetDiscrepancyDetails(_CDPID);
                if (discrds.Tables[0].Rows.Count > 0)
                {
                    lblbranchname.Text = _branchname;
                    LblBillingCust.Text = _Billtocustomername;
                    LblServiseCust.Text = _ServiceCustomer;
                    Lblstopid.Text = _Stopname;
                    Lblpickupdate.Text = Convert.ToDateTime(_Arrivaldate).ToString("dd/MM/yyyy");
                    LblDepNo.Text = txtDepSlipNo_PickupNB.Text;
                    LblSealNo.Text = txtSealno_PickupNB.Text;
                    LblActualamount.Text = PhysicalTotalAmount.Text;
                    LblSlipAmt.Text = DepositTotalAmount.Text;
                    lblDiff.ForeColor = System.Drawing.Color.Red;
                    lblDiff.Text = (Convert.ToDecimal(DepositTotalAmount.Text) - Convert.ToDecimal(PhysicalTotalAmount.Text)) + "";
                    Text1000M.Text = discrds.Tables[0].Rows[0]["M1000"].ToString();
                    Text500M.Text = discrds.Tables[0].Rows[0]["M500"].ToString();
                    Text100M.Text = discrds.Tables[0].Rows[0]["M100"].ToString();
                    Text50M.Text = discrds.Tables[0].Rows[0]["M50"].ToString();
                    Text20M.Text = discrds.Tables[0].Rows[0]["M20"].ToString();
                    Text10M.Text = discrds.Tables[0].Rows[0]["M10"].ToString();
                    Text5M.Text = discrds.Tables[0].Rows[0]["M5"].ToString();
                    Text2M.Text = discrds.Tables[0].Rows[0]["M2"].ToString();
                    Text1M.Text = discrds.Tables[0].Rows[0]["M1"].ToString();

                    // CounterFiet

                    Text1000C.Text = discrds.Tables[0].Rows[0]["F1000"].ToString();
                    Text500C.Text = discrds.Tables[0].Rows[0]["F500"].ToString();
                    Text100C.Text = discrds.Tables[0].Rows[0]["F100"].ToString();
                    Text50C.Text = discrds.Tables[0].Rows[0]["F50"].ToString();
                    Text20C.Text = discrds.Tables[0].Rows[0]["F20"].ToString();
                    Text10C.Text = discrds.Tables[0].Rows[0]["F10"].ToString();
                    Text5C.Text = discrds.Tables[0].Rows[0]["F5"].ToString();
                    Text2C.Text = discrds.Tables[0].Rows[0]["F2"].ToString();
                    Text1C.Text = discrds.Tables[0].Rows[0]["F1"].ToString();

                    // S/E

                    Text1000s.Text = discrds.Tables[0].Rows[0]["SH1000"].ToString();
                    Text500s.Text = discrds.Tables[0].Rows[0]["SH500"].ToString();
                    Text100s.Text = discrds.Tables[0].Rows[0]["SH100"].ToString();
                    Text50s.Text = discrds.Tables[0].Rows[0]["SH50"].ToString();
                    Text20s.Text = discrds.Tables[0].Rows[0]["SH20"].ToString();
                    Text10s.Text = discrds.Tables[0].Rows[0]["SH10"].ToString();
                    Text5s.Text = discrds.Tables[0].Rows[0]["SH5"].ToString();
                    Text2s.Text = discrds.Tables[0].Rows[0]["SH2"].ToString();
                    Text1s.Text = discrds.Tables[0].Rows[0]["SH1"].ToString();


                    Text1000e.Text = discrds.Tables[0].Rows[0]["EX1000"].ToString();
                    Text500e.Text = discrds.Tables[0].Rows[0]["EX500"].ToString();
                    Text100e.Text = discrds.Tables[0].Rows[0]["EX100"].ToString();
                    Text50e.Text = discrds.Tables[0].Rows[0]["EX50"].ToString();
                    Text20e.Text = discrds.Tables[0].Rows[0]["EX20"].ToString();
                    Text10e.Text = discrds.Tables[0].Rows[0]["EX10"].ToString();
                    Text5e.Text = discrds.Tables[0].Rows[0]["EX5"].ToString();
                    Text2e.Text = discrds.Tables[0].Rows[0]["EX2"].ToString();
                    Text1e.Text = discrds.Tables[0].Rows[0]["EX1"].ToString();


                    TextBoxMNotes.Text = discrds.Tables[0].Rows[0]["MTotal"].ToString();
                    TextBoxNotesF.Text = discrds.Tables[0].Rows[0]["FTotal"].ToString();
                    TextBoxNotes.Text = discrds.Tables[0].Rows[0]["SHTotal"].ToString();
                    TextBoxNotee.Text = discrds.Tables[0].Rows[0]["EXTotal"].ToString();

                    TxtRemarks.Text = discrds.Tables[0].Rows[0]["remarks"].ToString();
                    //TextBoxMAmt.Text = "0";
                    //TextBoxAmtF.Text = "0";
                    //TextBoxAmts.Text = "0";
                    TextBoxAmtExcess.Text = "0";
                    txtdsnote.Text = (Convert.ToInt32(TextBoxMNotes.Text) + Convert.ToInt32(TextBoxNotesF.Text) + Convert.ToInt32(TextBoxNotesF.Text) + Convert.ToInt32(TextBoxNotee.Text)) + "";


                }
            }


            ModalPopupHdnDiscr.Show();
            //  GetUpdatedailyroutesheetstop(_Dailyrunstopid, _Dailyrunid, Convert.ToInt32(txtkm), ADatet, DDatet, 1, Convert.ToDecimal(0),
            //     Convert.ToDecimal(txtamt), 1, Convert.ToInt32(cmbservicetype), Convert.ToInt32(Session["userid"]), true);
        }
        else if (i == 1)
        {
            ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('Departure Date and Time and Km can not be greater then Routesheet Header');", true);
        }
        else
        {
            ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('Departure Date and Time and Km can not be greater or less then previous or earlier data entry date and time and Km');", true);
        }
    }
    private void GetRouteSheetTimeCheck(string _Dailyrunid, int p, DateTime DDatet, DateTime ADatet, long _Dailyrunstopid, int _Vehicleid)
    {
        objCDP = new CDPService();
        int? i = objCDP.RoutesheetTimeKmCheck(_Dailyrunid, p, DDatet, ADatet, _Dailyrunstopid, _Vehicleid);
        if (i == 0 || i == null)
        {
            GetUpdatedailyroutesheetstop(_Dailyrunstopid, _Dailyrunid, Convert.ToInt32(txtkm), ADatet, DDatet, 1, Convert.ToDecimal(0),
                                                   Convert.ToDecimal(txtamt), 1, Convert.ToInt32(cmbservicetype), Convert.ToInt32(Session["userid"]), true);
        }
        else if (i == 1)
        {
            ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('Departure Date and Time and Km can not be greater then Routesheet Header');", true);
        }
        else
        {
            ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('Departure Date and Time and Km can not be greater or less then previous or earlier data entry date and time and Km');", true);
        }
    }

    private void GetUpdatedailyroutesheetstop(long _Dailyrunstopid, string _Dailyrunid, int km, DateTime ADatet, DateTime DDatet, int comodityid, decimal parcelvalue, decimal amount, int quantity, int servicetypeid, int addedby, bool counted)
    {
        objCDP = new CDPService();
        int? j = objCDP.UpdateDailyRouteSheetStop(_Dailyrunstopid, _Dailyrunid, km, ADatet, DDatet, comodityid, parcelvalue, amount, quantity, servicetypeid, addedby, counted);
        if (j == 0)
        {
            if (btnbulkdep)
            {
                btnbulkevivery();

            }
            else
            {
                //if (btnillstatus)
                //{
                //    btnnillpickup();
                //    btnillstatus = false;
                //}
                //else if (btnCheque)
                //{
                //    btnchequeinserupadate();

                //}
                //else
                //{
                btncall();

                // }
            }
            GetRouteSheetAllInfo(_Dailyrunid);
        }
        else if (j == -3)
        {
            ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('Time Already Exists');", true);

        }
        else if (j == -1)
        {
            ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('Record Already Exists');", true);


        }
        else
        {
            ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('Contact Adminstrator');", true);

        }
    }

    private void btnbulkevivery()
    {
        Status = _AddEdit;
        if (Status == "Edit")
        {

            CDPUpdatechecking();

        }
        else
        {
            data = new StopEntry();
            data.StopId = Convert.ToInt32(_StopId); ;
            data.dailyrunstopid = Convert.ToInt32(_Dailyrunstopid);
            data.flag = "ADD";
            data.pickupamt = txtbulkdeamt;
            CDPInsertParameter(data);
            CDPinsertchecking();
        }
    }

    private void GetRouteSheetAllInfo(string _Dailyrunid)
    {
        objCDP = new CDPService();
        //(Parent.FindControl("DivRouteSheetInfo") as Table).Width = 100;
        //DivRouteSheetInfo.Width = "100%";
        // (Parent.FindControl("DivRouteSheetInfo") as Table).Visible = true;
        //DivRouteSheetInfo.Visible = true;
        if (!string.IsNullOrEmpty(_Dailyrunid))
        {


            DataSet RouteSheetDS = objCDP.GetRouteSheetAllInfo(_Dailyrunid);
            if (RouteSheetDS.Tables[0].Rows.Count > 0)
            {
                (Parent.FindControl("GridRouteSheetInfoAll") as GridView).DataSource = RouteSheetDS;
                //GridRouteSheetInfoAll.DataSource = RouteSheetDS;
                (Parent.FindControl("GridRouteSheetInfoAll") as GridView).DataBind();
                //GridRouteSheetInfoAll.DataBind();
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
            (Parent.FindControl("GridRouteSheetInfoAll") as GridView).DataSource = dTable;
            (Parent.FindControl("GridRouteSheetInfoAll") as GridView).DataBind();
            //GridRouteSheetInfoAll.DataSource = dTable;
            //GridRouteSheetInfoAll.DataBind();
        }
        objCDP = null;

    }

    private void btncall()
    {
        //  _Selectionchanged = (bool)ViewState["_selectionchanged"];
        Status = _AddEdit + "";
        //   var opeservice = servicetypelist.Where(o => o.servicetypeid == rowdatastopsnames.DRServicetypeid).ToList();
        //    bool servicetype = (bool)opeservice[0].@operator;


        // NotesCalculation();
        // CoinsCalculation();
        txtpclear();
        // Editdataasp();
        btnAddnewSeal.Enabled = true;
        // cmbservicetype.IsEnabled = true;
        data = new StopEntry();

        if (_Selectionchanged)
        {



            if ((Status == "Add" && txtDepSlipNo_PickupNB.ReadOnly != true && _adddeposit == ""))
            {

                data.StopId = Convert.ToInt32(_StopId);
                data.dailyrunstopid = Convert.ToInt32(_Dailyrunstopid);
                data.flag = "ADD";
                CDPInsertParameter(data);
                CDPinsertchecking();




            }

            else if (Status == "Edit" && txtDepSlipNo_PickupNB.Enabled == true && _adddeposit == "")  // && txtSealno_PickupNB.Text  == _Sealno && txtDepSlipNo_PickupNB.Enabled != true && stopdeposit == "update"
            {
                //UpdateSlipStopsgrid();
                CDPUpdatechecking();

            }
            //else if (Status == "Edit" && txtsealno.Text != rowdatastopsnames.Sealno && txtdepslipno.Text == rowdatastopsnames.DepSlipNo && txtdepslipno.IsReadOnly != true && stopdeposit == "update")
            //{

            //    //UpdateSlipStopsgrid();
            //    CDPUpdatechecking();

            //}
            //else if (Status == "Edit" && stopdeposit == "update" && servicetype == false && statusBurialAddnewsealclick == false)
            //{
            //    CDPUpdatechecking();
            //}

            else if (txtDepSlipNo_PickupNB.Enabled == false && _Statusofaddnewdepseal == true && Status == "Edit")
            {

                data.flag = null;
                if (Status == "Add")
                {
                    //data.cdpid = addcdpid;
                }
                else
                {
                    data.cdpid = _CDPID;
                }
                CDPInsertParameter(data);
                CDPinsertchecking();
                //InsertCDPStops(data);

            }
            //else if (txtsealno.Text != rowdatastopsnames.Sealno && txtdepslipno.Text != rowdatastopsnames.DepSlipNo)
            //{


            //    data.StopId = rowdatastopsnames.Stopid;
            //    data.dailyrunstopid = rowdatastopsnames.Dailyrunstopid;
            //    data.flag = "ADD";
            //    CDPInsertParamer(data);
            //    CDPinsertchecking();
            //    //InsertCDPStops(data);

            //}
            else if (_adddeposit == "ADD")
            {
                data.StopId = Convert.ToInt32(_StopId);
                data.dailyrunstopid = Convert.ToInt32(_Dailyrunstopid);
                data.flag = "ADD";
                CDPInsertParameter(data);
                CDPinsertchecking();
                //InsertCDPStops(data);

            }


        }

        //if (_pikup) for other gridview 
        //{

        //    if (txtsealno.Text != Convert.ToString(rowpickup.sealno) && txtdepslipno.Text == rowpickup.depslipno && txtdepslipno.IsReadOnly != true && txtscratchno.Text == rowpickup.scratchcardno && update == "Edit")
        //    {

        //        UpdateSlip();

        //    }

        //    else if (txtdepslipno.Text != rowpickup.depslipno && txtsealno.Text == Convert.ToString(rowpickup.sealno) && txtscratchno.Text == rowpickup.scratchcardno && update == "Edit")
        //    {
        //        UpdateSlip();

        //    }
        //    else if (txtdepslipno.Text == rowpickup.depslipno && txtsealno.Text == Convert.ToString(rowpickup.sealno) && txtscratchno.Text == rowpickup.scratchcardno && update == "Edit" && txtdepslipno.IsReadOnly != true)
        //    {
        //        UpdateSlip();

        //    }
        //    else if (txtdepslipno.Text == rowpickup.depslipno && txtsealno.Text == Convert.ToString(rowpickup.sealno) && txtscratchno.Text != rowpickup.scratchcardno && update == "Edit")
        //    {
        //        UpdateSlip();

        //    }

        //    else if (txtdepslipno.IsReadOnly == true)
        //    {
        //        data.flag = null;
        //        data.cdpid = Convert.ToString(rowpickup.cdpid);
        //        CDPInsertParamer(data);
        //        CDPinsertchecking();
        //        //InsertCDPStops(data);

        //    }
        //    else if (txtdepslipno.Text != rowpickup.depslipno && txtsealno.Text != Convert.ToString(rowpickup.sealno) && txtscratchno.Text != rowpickup.scratchcardno)
        //    {


        //        data.StopId = rowpickup.stopid;
        //        data.dailyrunstopid = Convert.ToInt32(rowpickup.dailyrunstopid);


        //        data.flag = "ADD";
        //        CDPInsertParamer(data);
        //        CDPinsertchecking();
        //        //InsertCDPStops(data);


        //    }


        //    else if (adddeposit == "ADD")
        //    {

        //        data.StopId = rowpickup.stopid;
        //        data.dailyrunstopid = Convert.ToInt32(rowpickup.dailyrunstopid);
        //        data.flag = "ADD";
        //        CDPInsertParamer(data);
        //        CDPinsertchecking();
        //        //InsertCDPStops(data);


        //    }

        //}




    }

    private void CDPUpdatechecking()
    {
        if (btnbulkdep)
        {

        }
        else
        {
            if ((txtTotalNoteAmt.Text != txtTotalNoteAmt_P.Text) || (txtTotalCoins.Text != txtTotalCoins_P.Text))
            {
                //MessageBoxResult res = MessageBox.Show("Deposit Slip Amount and Physical Amount Are Not Same. \n \n If You Want to Save Click Ok", "Alert", MessageBoxButton.OKCancel);
                ScriptManager.RegisterStartupScript(Page, GetType(), "alert", "return confirm('Deposit Slip Amount and Physical Amount Are Not Same. \n \n If You Want to Save Click Ok');", true);

                //if (res == MessageBoxResult.OK)
                //{
                if (StopTypeID + "" == "7" && (ServiceTypeID + "" == "16" || ServiceTypeID + "" == "62"))
                {
                    UpdateSlipStopsgrid_BurialDiscr();
                }
                else
                {
                    UpdateSlipStopsgrid();
                }

                // }
            }
            else
            {
                UpdateSlipStopsgrid();
            }
        }
    }
    private void UpdateSlipStopsgrid_BurialDiscr()
    {
        StopEntry data = new StopEntry();
        data.cdpid = _CDPID;
        data.Cdpsealid = _Sealid;
        //data.dsc10 = 0;
        //data.pcc10 = 0;

        if (StopTypeID + "" == "7" && (ServiceTypeID + "" == "16" || ServiceTypeID + "" == "62"))
        {
            CDPInsertParameter_DiscrBurial(data);
            UpdateCDPPickup_BurialDiscr(data);
        }
        else
        {
            CDPInsertParameter(data);
            UpdateCDPPickup(data);
        }

    }
    private void UpdateSlipStopsgrid()
    {
        StopEntry data = new StopEntry();
        data.cdpid = _CDPID;
        data.Cdpsealid = _Sealid;
        //data.dsc10 = 0;
        //data.pcc10 = 0;
        CDPInsertParameter(data);
        if (StopTypeID + "" == "7" && (ServiceTypeID + "" == "16" || ServiceTypeID + "" == "62"))
        {

            UpdateCDPPickup_Burial(data);

        }
        else
        {
            UpdateCDPPickup(data);
        }

    }

    private void UpdateCDPPickup_Burial(StopEntry data)
    {
        objCDP = new CDPService();
        string updatestatus = "-1";
        if (DiscrepancyTable.Rows.Count == 0)
        {
            updatestatus = objCDP.UpdateCDPStopEntry_CDP_burial(data);
        }
        else
        {
            updatestatus = objCDP.UpdateBurialDeposit_pendingDiscr(data, DiscrepancyTable);
        }

        if (updatestatus == "-1")
        {
            ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('CONTACT ADMIN');", true);

        }
        else if (updatestatus == "-6")
        {
            ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('DEPOSIT SLIP NO ALREADY EXISTS');", true);
        }
        else if (updatestatus == "-7")
        {
            ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert( 'SEALNO IS ALREADY EXISTS ');", true);

        }
        else if (updatestatus == "-8")
        {
            ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('PLEASE CONTACT ADMIN');", true);


        }
        else
        {

            ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('UPDATE SUCCESSFULLY');", true);
            ViewState["PendingPickups"] = "";
            ViewState["SelectedPickups"] = "";
            ViewState["BurialSelectedPickups"] = "";

            ViewState["DiscrPendingPickups"] = "";
            ViewState["DiscrSelectedPickups"] = "";
            ViewState["DiscrInsertedPickups"] = "";
            btnMove.Visible = true;
            if (!string.IsNullOrEmpty(drunstopid))
            {

                FilllistStopNames(_Br, _Dt, _billtocust, _cust, _routeid, _stopnm, _Depslip, _scrachno, _pickamount, _sealnum, _flag);
                //FilllistStopNames(_StopsQuery, _depquery, _flag);
                PickUpDetailsCDP();
                // PickUpDetailsCDP(row.Dailyrunstopid);
            }
            else
            {
                FilllistStopNames(_Br, _Dt, _billtocust, _cust, _routeid, _stopnm, _Depslip, _scrachno, _pickamount, _sealnum, _flag);
                //FilllistStopNames(_StopsQuery, _depquery, _flag);
                // PickUpDetailsCDP(rowdatastopsnames.Dailyrunstopid);
                PickUpDetailsCDP();
            }

        }
    }
    private void UpdateCDPPickup_BurialDiscr(StopEntry data)
    {
        objCDP = new CDPService();
        string updatestatus = objCDP.UpdateBurialCdpDiscrepStopEntry(data);
        if (updatestatus == "-1")
        {
            ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('CONTACT ADMIN');", true);

        }
        else if (updatestatus == "-6")
        {
            ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('DEPOSIT SLIP NO ALREADY EXISTS');", true);
        }
        else if (updatestatus == "-7")
        {
            ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert( 'SEALNO IS ALREADY EXISTS ');", true);

        }
        else if (updatestatus == "-8")
        {
            ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('PLEASE CONTACT ADMIN');", true);


        }
        else
        {

            ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('UPDATE SUCCESSFULLY');", true);
            ViewState["PendingPickups"] = "";
            ViewState["SelectedPickups"] = "";
            ViewState["BurialSelectedPickups"] = "";

            ViewState["DiscrPendingPickups"] = "";
            ViewState["DiscrSelectedPickups"] = "";
            ViewState["DiscrInsertedPickups"] = "";
            btnMove.Visible = true;
            if (!string.IsNullOrEmpty(drunstopid))
            {

                FilllistStopNames(_Br, _Dt, _billtocust, _cust, _routeid, _stopnm, _Depslip, _scrachno, _pickamount, _sealnum, _flag);
                //FilllistStopNames(_StopsQuery, _depquery, _flag);
                PickUpDetailsCDP();
                // PickUpDetailsCDP(row.Dailyrunstopid);
            }
            else
            {
                FilllistStopNames(_Br, _Dt, _billtocust, _cust, _routeid, _stopnm, _Depslip, _scrachno, _pickamount, _sealnum, _flag);
                //FilllistStopNames(_StopsQuery, _depquery, _flag);
                PickUpDetailsCDP();
                // PickUpDetailsCDP(rowdatastopsnames.Dailyrunstopid);
            }

        }
    }
    private void UpdateCDPPickup(StopEntry data)
    {
        objCDP = new CDPService();
        string updatestatus = objCDP.UpdateCDPStopEntry(data);
        if (updatestatus == "-1")
        {
            ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('CONTACT ADMIN');", true);

        }
        else if (updatestatus == "-6")
        {
            ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('DEPOSIT SLIP NO ALREADY EXISTS');", true);
        }
        else if (updatestatus == "-7")
        {
            ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert( 'SEALNO IS ALREADY EXISTS ');", true);

        }
        else if (updatestatus == "-8")
        {
            ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('PLEASE CONTACT ADMIN');", true);


        }
        else
        {

            ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('UPDATE SUCCESSFULLY');", true);
            ViewState["PendingPickups"] = "";
            ViewState["SelectedPickups"] = "";
            ViewState["BurialSelectedPickups"] = "";

            ViewState["DiscrPendingPickups"] = "";
            ViewState["DiscrSelectedPickups"] = "";
            ViewState["DiscrInsertedPickups"] = "";
            btnMove.Visible = true;
            if (!string.IsNullOrEmpty(drunstopid))
            {

                FilllistStopNames(_Br, _Dt, _billtocust, _cust, _routeid, _stopnm, _Depslip, _scrachno, _pickamount, _sealnum, _flag);
                //FilllistStopNames(_StopsQuery, _depquery, _flag);
                PickUpDetailsCDP();
                // PickUpDetailsCDP(row.Dailyrunstopid);
            }
            else
            {
                FilllistStopNames(_Br, _Dt, _billtocust, _cust, _routeid, _stopnm, _Depslip, _scrachno, _pickamount, _sealnum, _flag);
                //FilllistStopNames(_StopsQuery, _depquery, _flag);
                PickUpDetailsCDP();
                // PickUpDetailsCDP(rowdatastopsnames.Dailyrunstopid);
            }

        }
    }
    private void CDPInsertParameter_DiscrBurial(StopEntry data)
    {
        if (!string.IsNullOrEmpty(_RunDate.ToString()))
        {
            data.pickupdate = Convert.ToDateTime(_RunDate);
        }
        else
        {
            data.pickupdate = Convert.ToDateTime((Parent.FindControl("txtDtPickup") as TextBox).Text);// datepick.SelectedDate.Value.Date;
        }

        data.depslipno = txtDepSlipNo_PickupNB.Text;
        data.scratchcardno = txtScratchCardNo_Pickup.Text;
        // data.branchid = branchid;
        data.sealno = txtSealno_PickupNB.Text;
        data.dsn1000 = (txtThousandRupee.Text == string.Empty ? 0 : Convert.ToInt32(txtThousandRupee.Text));
        data.pcn1000 = (txtThousandRupee_P.Text == string.Empty ? 0 : Convert.ToInt32(txtThousandRupee_P.Text));
        data.dsn500 = (txtFiveHundredRupee.Text == string.Empty ? 0 : Convert.ToInt32(txtFiveHundredRupee.Text));
        data.pcn500 = (txtFiveHundredRupee_P.Text == string.Empty ? 0 : Convert.ToInt32(txtFiveHundredRupee_P.Text));
        data.dsn100 = (txtHundredRupee.Text == string.Empty ? 0 : Convert.ToInt32(txtHundredRupee.Text));
        data.pcn100 = (txtHundredRupee_P.Text == string.Empty ? 0 : Convert.ToInt32(txtHundredRupee_P.Text));
        data.dsn50 = (txtFiftyRupee.Text == string.Empty ? 0 : Convert.ToInt32(txtFiftyRupee.Text));
        data.pcn50 = (txtFiftyRupee_P.Text == string.Empty ? 0 : Convert.ToInt32(txtFiftyRupee_P.Text));
        data.dsn20 = (txtTwentyRupee.Text == string.Empty ? 0 : Convert.ToInt32(txtTwentyRupee.Text));
        data.pcn20 = (txtTwentyRupee_P.Text == string.Empty ? 0 : Convert.ToInt32(txtTwentyRupee_P.Text));
        data.dsn10 = (txtTenRupee.Text == string.Empty ? 0 : Convert.ToInt32(txtTenRupee.Text));
        data.pcn10 = (txtTenRupee_P.Text == string.Empty ? 0 : Convert.ToInt32(txtTenRupee_P.Text));
        data.dsn5 = (txtFiveRupee.Text == string.Empty ? 0 : Convert.ToInt32(txtFiveRupee.Text));
        data.pcn5 = (txtFiveRupee_P.Text == string.Empty ? 0 : Convert.ToInt32(txtFiveRupee_P.Text));
        data.dsn2 = (txtTwoRupee.Text == string.Empty ? 0 : Convert.ToInt32(txtTwoRupee.Text));
        data.pcn2 = (txtTwoRupee_P.Text == string.Empty ? 0 : Convert.ToInt32(txtTwoRupee_P.Text));
        data.dsn1 = (txtOneRupee.Text == string.Empty ? 0 : Convert.ToInt32(txtOneRupee.Text));
        data.pcn1 = (txtOneRupee_P.Text == string.Empty ? 0 : Convert.ToInt32(txtOneRupee_P.Text));
        data.dsc5 = (txt5Coin.Text == string.Empty ? 0 : Convert.ToInt32(txt5Coin.Text));
        data.pcc5 = (txt5Coin_P.Text == string.Empty ? 0 : Convert.ToInt32(txt5Coin_P.Text));
        data.dsc2 = (txt2Coin.Text == string.Empty ? 0 : Convert.ToInt32(txt2Coin.Text));
        data.pcc2 = (txt2Coin_P.Text == string.Empty ? 0 : Convert.ToInt32(txt2Coin_P.Text));
        data.dsc1 = (txt1Coin.Text == string.Empty ? 0 : Convert.ToInt32(txt1Coin.Text));
        data.pcc1 = (txt1Coin_P.Text == string.Empty ? 0 : Convert.ToInt32(txt1Coin_P.Text));
        data.dsc50 = (txt50paisa.Text == string.Empty ? 0 : Convert.ToInt32(txt50paisa.Text));
        data.pcc50 = (txt50paisa_P.Text == string.Empty ? 0 : Convert.ToInt32(txt50paisa_P.Text));
        data.dsc25 = (txt25paisa.Text == string.Empty ? 0 : Convert.ToInt32(txt25paisa.Text));
        data.pcc25 = (txt25paisa_P.Text == string.Empty ? 0 : Convert.ToInt32(txt25paisa_P.Text));
        data.dsc020 = (txt20paisa.Text == string.Empty ? 0 : Convert.ToInt32(txt20paisa.Text));
        data.pcc020 = (txt20paisa_P.Text == string.Empty ? 0 : Convert.ToInt32(txt20paisa_P.Text));
        data.dsc010 = (txt10paisa.Text == string.Empty ? 0 : Convert.ToInt32(txt10paisa.Text));
        data.pcc010 = (txt10paisa_P.Text == string.Empty ? 0 : Convert.ToInt32(txt10paisa_P.Text));
        data.dsc05 = (txt5paisa.Text == string.Empty ? 0 : Convert.ToInt32(txt5paisa.Text));
        data.pcc05 = (txt5paisa_P.Text == string.Empty ? 0 : Convert.ToInt32(txt5paisa_P.Text));
        data.dsc01 = (txt1Paisa.Text == string.Empty ? 0 : Convert.ToInt32(txt1Paisa.Text));
        data.pcc01 = (txt1Paisa_P.Text == string.Empty ? 0 : Convert.ToInt32(txt1Paisa_P.Text));
        data.dsc10 = (txt10Coin.Text == string.Empty ? 0 : Convert.ToInt32(txt10Coin.Text));
        data.pcc10 = (txt10Coin_P.Text == string.Empty ? 0 : Convert.ToInt32(txt10Coin_P.Text));

        data.M1000 = (Text1000M.Text == string.Empty ? 0 : Convert.ToInt32(Text1000M.Text));
        data.M500 = (Text500M.Text == string.Empty ? 0 : Convert.ToInt32(Text500M.Text));
        data.M100 = (Text100M.Text == string.Empty ? 0 : Convert.ToInt32(Text100M.Text));
        data.M50 = (Text50M.Text == string.Empty ? 0 : Convert.ToInt32(Text50M.Text));
        data.M20 = (Text20M.Text == string.Empty ? 0 : Convert.ToInt32(Text20M.Text));
        data.M10 = (Text10M.Text == string.Empty ? 0 : Convert.ToInt32(Text10M.Text));
        data.M5 = (Text5M.Text == string.Empty ? 0 : Convert.ToInt32(Text5M.Text));
        data.M2 = (Text2M.Text == string.Empty ? 0 : Convert.ToInt32(Text2M.Text));
        data.M1 = (Text1M.Text == string.Empty ? 0 : Convert.ToInt32(Text1M.Text));
        data.MTotal = (TextBoxMNotes.Text == string.Empty ? 0 : Convert.ToInt32(TextBoxMNotes.Text));

        data.F1000 = (Text1000C.Text == string.Empty ? 0 : Convert.ToInt32(Text1000C.Text));
        data.F500 = (Text500C.Text == string.Empty ? 0 : Convert.ToInt32(Text500C.Text));
        data.F100 = (Text100C.Text == string.Empty ? 0 : Convert.ToInt32(Text100C.Text));
        data.F50 = (Text50C.Text == string.Empty ? 0 : Convert.ToInt32(Text50C.Text));
        data.F20 = (Text20C.Text == string.Empty ? 0 : Convert.ToInt32(Text20C.Text));
        data.F10 = (Text10C.Text == string.Empty ? 0 : Convert.ToInt32(Text10C.Text));
        data.F5 = (Text5C.Text == string.Empty ? 0 : Convert.ToInt32(Text5C.Text));
        data.F2 = (Text2C.Text == string.Empty ? 0 : Convert.ToInt32(Text2C.Text));
        data.F1 = (Text1C.Text == string.Empty ? 0 : Convert.ToInt32(Text1C.Text));
        data.FTotal = (TextBoxNotesF.Text == string.Empty ? 0 : Convert.ToInt32(TextBoxNotesF.Text));

        data.SH1000 = (Text1000s.Text == string.Empty ? 0 : Convert.ToInt32(Text1000s.Text));
        data.SH500 = (Text500s.Text == string.Empty ? 0 : Convert.ToInt32(Text500s.Text));
        data.SH100 = (Text100s.Text == string.Empty ? 0 : Convert.ToInt32(Text100s.Text));
        data.SH50 = (Text50s.Text == string.Empty ? 0 : Convert.ToInt32(Text50s.Text));
        data.SH20 = (Text20s.Text == string.Empty ? 0 : Convert.ToInt32(Text20s.Text));
        data.SH10 = (Text10s.Text == string.Empty ? 0 : Convert.ToInt32(Text10s.Text));
        data.SH5 = (Text5s.Text == string.Empty ? 0 : Convert.ToInt32(Text5s.Text));
        data.SH2 = (Text2s.Text == string.Empty ? 0 : Convert.ToInt32(Text2s.Text));
        data.SH1 = (Text1s.Text == string.Empty ? 0 : Convert.ToInt32(Text1s.Text));
        data.SHTotal = (TextBoxNotes.Text == string.Empty ? 0 : Convert.ToInt32(TextBoxNotes.Text));

        data.EX1000 = (Text1000e.Text == string.Empty ? 0 : Convert.ToInt32(Text1000e.Text));
        data.EX500 = (Text500e.Text == string.Empty ? 0 : Convert.ToInt32(Text500e.Text));
        data.EX100 = (Text100e.Text == string.Empty ? 0 : Convert.ToInt32(Text100e.Text));
        data.EX50 = (Text50e.Text == string.Empty ? 0 : Convert.ToInt32(Text50e.Text));
        data.EX20 = (Text20e.Text == string.Empty ? 0 : Convert.ToInt32(Text20e.Text));
        data.EX10 = (Text10e.Text == string.Empty ? 0 : Convert.ToInt32(Text10e.Text));
        data.EX5 = (Text5e.Text == string.Empty ? 0 : Convert.ToInt32(Text5e.Text));
        data.EX2 = (Text2e.Text == string.Empty ? 0 : Convert.ToInt32(Text2e.Text));
        data.EX1 = (Text1e.Text == string.Empty ? 0 : Convert.ToInt32(Text1e.Text));
        data.EXTotal = (TextBoxNotee.Text == string.Empty ? 0 : Convert.ToInt32(TextBoxNotee.Text));

        data.isDiscrepency = "1";
        data.isdeleted = "0";
        data.disremarks = TxtRemarks.Text;



        data.remarks = txtRemarks_PickupNB.Text;
        data.currencyid = 1;
        data.addedby = Convert.ToInt32(Session["userid"]); //Convert.ToInt32(Session["userid"]);
        data.challannumber = Challan_SRno_PickupNB.Text;
        //  data.servicetypeid = Convert.ToInt32(cmbservicetype.SelectedValue);
        data.servicetypeid = Convert.ToInt32(_servicetype);
        data.uniquecode = txtUniqueCode_pickupNB.Text;
        //05012016
        data.stopclientcodeId = _Stopclientcodeid;
        data.branchid = _branchid;
        data.pickupamt = DepositTotalAmount.Text;
        //  data.burialaccountid = 0;
        //  data.burialbankbranchid = 0;
        if (StopTypeID + "" == "7" && (ServiceTypeID + "" == "16" || ServiceTypeID + "" == "62"))
        {
            data._pickupCdpids = _pickupcdpids;
            data.burialaccountid = Convert.ToInt32(ddlBankAccno.SelectedValue);
            data.burialbankbranchid = Convert.ToInt32(ddlDepositbankbranch.SelectedValue);
        }
        else
        {
            data._pickupCdpids = "";
            data.burialaccountid = 0;
            data.burialbankbranchid = 0;
        }

        data.subcustcodeid = _subcustcodeId;
    }
    private void CDPInsertParameter(StopEntry data)
    {
        if (!string.IsNullOrEmpty(_RunDate.ToString()))
        {
            data.pickupdate = Convert.ToDateTime(_RunDate);
        }
        else
        {
            data.pickupdate = Convert.ToDateTime((Parent.FindControl("txtDtPickup") as TextBox).Text);// datepick.SelectedDate.Value.Date;
        }

        data.depslipno = txtDepSlipNo_PickupNB.Text;
        data.scratchcardno = txtScratchCardNo_Pickup.Text;
        // data.branchid = branchid;
        data.sealno = txtSealno_PickupNB.Text;
        data.dsn1000 = (txtThousandRupee.Text == string.Empty ? 0 : Convert.ToInt32(txtThousandRupee.Text));
        data.pcn1000 = (txtThousandRupee_P.Text == string.Empty ? 0 : Convert.ToInt32(txtThousandRupee_P.Text));
        data.dsn500 = (txtFiveHundredRupee.Text == string.Empty ? 0 : Convert.ToInt32(txtFiveHundredRupee.Text));
        data.pcn500 = (txtFiveHundredRupee_P.Text == string.Empty ? 0 : Convert.ToInt32(txtFiveHundredRupee_P.Text));
        data.dsn100 = (txtHundredRupee.Text == string.Empty ? 0 : Convert.ToInt32(txtHundredRupee.Text));
        data.pcn100 = (txtHundredRupee_P.Text == string.Empty ? 0 : Convert.ToInt32(txtHundredRupee_P.Text));
        data.dsn50 = (txtFiftyRupee.Text == string.Empty ? 0 : Convert.ToInt32(txtFiftyRupee.Text));
        data.pcn50 = (txtFiftyRupee_P.Text == string.Empty ? 0 : Convert.ToInt32(txtFiftyRupee_P.Text));
        data.dsn20 = (txtTwentyRupee.Text == string.Empty ? 0 : Convert.ToInt32(txtTwentyRupee.Text));
        data.pcn20 = (txtTwentyRupee_P.Text == string.Empty ? 0 : Convert.ToInt32(txtTwentyRupee_P.Text));
        data.dsn10 = (txtTenRupee.Text == string.Empty ? 0 : Convert.ToInt32(txtTenRupee.Text));
        data.pcn10 = (txtTenRupee_P.Text == string.Empty ? 0 : Convert.ToInt32(txtTenRupee_P.Text));
        data.dsn5 = (txtFiveRupee.Text == string.Empty ? 0 : Convert.ToInt32(txtFiveRupee.Text));
        data.pcn5 = (txtFiveRupee_P.Text == string.Empty ? 0 : Convert.ToInt32(txtFiveRupee_P.Text));
        data.dsn2 = (txtTwoRupee.Text == string.Empty ? 0 : Convert.ToInt32(txtTwoRupee.Text));
        data.pcn2 = (txtTwoRupee_P.Text == string.Empty ? 0 : Convert.ToInt32(txtTwoRupee_P.Text));
        data.dsn1 = (txtOneRupee.Text == string.Empty ? 0 : Convert.ToInt32(txtOneRupee.Text));
        data.pcn1 = (txtOneRupee_P.Text == string.Empty ? 0 : Convert.ToInt32(txtOneRupee_P.Text));
        data.dsc5 = (txt5Coin.Text == string.Empty ? 0 : Convert.ToInt32(txt5Coin.Text));
        data.pcc5 = (txt5Coin_P.Text == string.Empty ? 0 : Convert.ToInt32(txt5Coin_P.Text));
        data.dsc2 = (txt2Coin.Text == string.Empty ? 0 : Convert.ToInt32(txt2Coin.Text));
        data.pcc2 = (txt2Coin_P.Text == string.Empty ? 0 : Convert.ToInt32(txt2Coin_P.Text));
        data.dsc1 = (txt1Coin.Text == string.Empty ? 0 : Convert.ToInt32(txt1Coin.Text));
        data.pcc1 = (txt1Coin_P.Text == string.Empty ? 0 : Convert.ToInt32(txt1Coin_P.Text));
        data.dsc50 = (txt50paisa.Text == string.Empty ? 0 : Convert.ToInt32(txt50paisa.Text));
        data.pcc50 = (txt50paisa_P.Text == string.Empty ? 0 : Convert.ToInt32(txt50paisa_P.Text));
        data.dsc25 = (txt25paisa.Text == string.Empty ? 0 : Convert.ToInt32(txt25paisa.Text));
        data.pcc25 = (txt25paisa_P.Text == string.Empty ? 0 : Convert.ToInt32(txt25paisa_P.Text));
        data.dsc020 = (txt20paisa.Text == string.Empty ? 0 : Convert.ToInt32(txt20paisa.Text));
        data.pcc020 = (txt20paisa_P.Text == string.Empty ? 0 : Convert.ToInt32(txt20paisa_P.Text));
        data.dsc010 = (txt10paisa.Text == string.Empty ? 0 : Convert.ToInt32(txt10paisa.Text));
        data.pcc010 = (txt10paisa_P.Text == string.Empty ? 0 : Convert.ToInt32(txt10paisa_P.Text));
        data.dsc05 = (txt5paisa.Text == string.Empty ? 0 : Convert.ToInt32(txt5paisa.Text));
        data.pcc05 = (txt5paisa_P.Text == string.Empty ? 0 : Convert.ToInt32(txt5paisa_P.Text));
        data.dsc01 = (txt1Paisa.Text == string.Empty ? 0 : Convert.ToInt32(txt1Paisa.Text));
        data.pcc01 = (txt1Paisa_P.Text == string.Empty ? 0 : Convert.ToInt32(txt1Paisa_P.Text));
        data.dsc10 = (txt10Coin.Text == string.Empty ? 0 : Convert.ToInt32(txt10Coin.Text));
        data.pcc10 = (txt10Coin_P.Text == string.Empty ? 0 : Convert.ToInt32(txt10Coin_P.Text));
        data.remarks = txtRemarks_PickupNB.Text;
        data.currencyid = 1;
        data.addedby = Convert.ToInt32(Session["userid"]); //Convert.ToInt32(Session["userid"]);
        data.challannumber = Challan_SRno_PickupNB.Text;
        //  data.servicetypeid = Convert.ToInt32(cmbservicetype.SelectedValue);
        data.servicetypeid = Convert.ToInt32(cmbservicetype);
        data.uniquecode = txtUniqueCode_pickupNB.Text;
        //05012016
        data.stopclientcodeId = _Stopclientcodeid;
        data.branchid = _branchid;

        //data.burialaccountid = 0;
        //data.burialbankbranchid = 0;
        if (StopTypeID + "" == "7" && (ServiceTypeID + "" == "16" || ServiceTypeID + "" == "62"))
        {
            data._pickupCdpids = _pickupcdpids;
            data.burialaccountid = Convert.ToInt32(ddlBankAccno.SelectedValue);
            data.burialbankbranchid = Convert.ToInt32(ddlDepositbankbranch.SelectedValue);
        }
        else
        {
            data._pickupCdpids = "";
            data.burialaccountid = 0;
            data.burialbankbranchid = 0;
        }

        data.subcustcodeid = _subcustcodeId;
    }

    private void CDPinsertchecking()
    {

        if (btnbulkdep)
        {
            InserCDPStopsBulkDekiver(data);
        }
        else
        {
            objCDP = new CDPService();
            string cdpstopreturnvalue;
            if ((txtTotalNoteAmt.Text != txtTotalNoteAmt_P.Text) || (txtTotalCoinAmt.Text != txtTotalCoinAmt_P.Text))
            {
                // ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "return confirm('Deposit Slip Amount and Physical Amount Are Not Same. \n \n If You Want to Save Click Ok');", true);

                // MessageBoxResult res = MessageBox.Show("Deposit Slip Amount and Physical Amount Are Not Same. \n \n If You Want to Save Click Ok", "Alert", MessageBoxButton.OKCancel);
                //if (res == MessageBoxResult.OK)
                //{


                if (StopTypeID == 7)
                {
                    if (StopTypeID + "" == "7" && (ServiceTypeID + "" == "16" || ServiceTypeID + "" == "62"))
                    {
                        if (DiscrepancyTable.Rows.Count == 0)
                        {
                            if (_burialdisc_flg == true)
                            {
                                cdpstopreturnvalue = objCDP.InsertBurialCdpDiscrepStopEntry(data);
                                _burialdisc_flg = false;
                            }
                            else
                            {
                                cdpstopreturnvalue = objCDP.InsertCDPStopEntryBurial(data);
                            } 
                           
                        }
                        else
                        {
                            cdpstopreturnvalue = objCDP.InsertBurialDeposit_pendingdiscr(data, DiscrepancyTable);
                        }

                    }
                    else
                    {
                        cdpstopreturnvalue = objCDP.InsertCDPStopEntry(data);
                    }
                }
                else
                {
                    cdpstopreturnvalue = objCDP.InsertCDPStopEntry(data);
                }
            }
            else
            {
                cdpstopreturnvalue = objCDP.InsertCDPStopEntry(data);
            }

            if (cdpstopreturnvalue == "-1")
            {
                ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('CONTACT ADMIN');", true);


            }
            else if (cdpstopreturnvalue == "-2")
            {
                ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('SEAL NO ALREADY EXISTS');", true);

            }
            else if (cdpstopreturnvalue == "-3")
            {
                ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('CONTACT ADMIN');", true);

            }
            else if (cdpstopreturnvalue == "-4")
            {
                ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('CONTACT ADMIN');", true);

            }
            else if (cdpstopreturnvalue == "-6")
            {
                ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('DEPOSIT SLIP NO ALREADY EXISTS');", true);

            }
            else if (cdpstopreturnvalue == "-7")
            {
                ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('CONTACT ADMIN');", true);

            }

            else if (cdpstopreturnvalue == "-8")
            {
                ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('CONTACT ADMIN');", true);

            }
            else
            {
                _CDPID = cdpstopreturnvalue;
                ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('SAVE SUCCESSFULLY');", true);
                ViewState["PendingPickups"] = "";
                ViewState["SelectedPickups"] = "";
                ViewState["BurialSelectedPickups"] = "";

                ViewState["DiscrPendingPickups"] = "";
                ViewState["DiscrSelectedPickups"] = "";
                ViewState["DiscrInsertedPickups"] = "";
                btnMove.Visible = true;
                btnAddDiscr.Enabled = true;
                if (!string.IsNullOrEmpty(drunstopid))
                {

                    FilllistStopNames(_Br, _Dt, _billtocust, _cust, _routeid, _stopnm, _Depslip, _scrachno, _pickamount, _sealnum, _flag);
                    //FilllistStopNames(_StopsQuery, _depquery, _flag);
                    // PickUpDetailsCDP(row.Dailyrunstopid);
                    PickUpDetailsCDP();

                }
                else
                {
                    FilllistStopNames(_Br, _Dt, _billtocust, _cust, _routeid, _stopnm, _Depslip, _scrachno, _pickamount, _sealnum, _flag);
                    //FilllistStopNames(_StopsQuery, _depquery, _flag);
                    // PickUpDetailsCDP(rowdatastopsnames.Dailyrunstopid);
                    PickUpDetailsCDP();

                }

                btnAddNewDepositSlipNo.Enabled = true;
                btnAddnewSeal.Enabled = true;
                _Statusofaddnewdepseal = false;
                _adddeposit = "";
                update = "Edit";
                // addcdpid = cdpstopreturnvalue;

            }

            // }


        }
    }
    private void PickUpDetailsCDP()
    {

        objCDP = new CDPService();
        DataSet ss = objCDP.GetPickupDetails(Convert.ToInt32(_Dailyrunstopid), Convert.ToInt32(_Stopclientcodeid), Convert.ToInt32(_subcustcodeId));
        if (ss.Tables[0].Rows.Count > 0)
        {
            // divDepoSLip.Visible = true;
            // DivRouteSheetInfo.Visible = true;
            (Parent.FindControl("GridPickupDetails") as GridView).DataSource = ss;
            (Parent.FindControl("GridPickupDetails") as GridView).DataBind();

        }

    }
    private void FilllistStopNames(string _StopsQuery, string _depquery, string _flag)
    {
        
        DataSet dsstopname = objCDP.GetStopsnames(_StopsQuery, _depquery, _flag);
        _DGStopName = dsstopname.Tables[0];
        (Parent.FindControl("GridStopName") as GridView).DataSource = _DGStopName;

        (Parent.FindControl("GridStopName") as GridView).DataBind();
    }

    private void InserCDPStopsBulkDekiver(StopEntry cdpinsert)
    {
        objCDP = new CDPService();
        string cdpstopreturnvalue = objCDP.InsertCDPStopEntryDeliver(cdpinsert);
        if (cdpstopreturnvalue == "-1")
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('CONTACT ADMINY');", true);


        }
        else if (cdpstopreturnvalue == "-2")
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('SEAL NO ALREADY EXISTS');", true);

        }
        else if (cdpstopreturnvalue == "-3")
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('CONTACT ADMIN');", true);

        }
        else if (cdpstopreturnvalue == "-4")
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('CONTACT ADMIN');", true);

        }
        else if (cdpstopreturnvalue == "-6")
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('DEPOSIT SLIP NO ALREADY EXISTS');", true);

        }
        else if (cdpstopreturnvalue == "-7")
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('CONTACT ADMIN');", true);

        }

        else if (cdpstopreturnvalue == "-8")
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('CONTACT ADMINY');", true);

        }
        else
        {

            addcdpid = cdpstopreturnvalue;

            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('SAVE SUCCESSFULLY');", true);
            //btnsavedeposit.IsEnabled = true;
            ViewState["PendingPickups"] = "";
            ViewState["SelectedPickups"] = "";
            ViewState["BurialSelectedPickups"] = "";

            ViewState["DiscrPendingPickups"] = "";
            ViewState["DiscrSelectedPickups"] = "";
            ViewState["DiscrInsertedPickups"] = "";
            btnMove.Visible = true;
            if (!string.IsNullOrEmpty(drunstopid))
            {

                // FilllistStopNames(drunstopid, depquery, flag);
                FilllistStopNames(_Br, _Dt, _billtocust, _cust, _routeid, _stopnm, _Depslip, _scrachno, _pickamount, _sealnum, _flag);
        
              //  FilllistStopNames(_StopsQuery, _depquery, _flag);
                // PickUpDetailsCDP(row.Dailyrunstopid);
                PickUpDetailsCDP();
            }
            else
            {
                FilllistStopNames(_Br, _Dt, _billtocust, _cust, _routeid, _stopnm, _Depslip, _scrachno, _pickamount, _sealnum, _flag);
                //FilllistStopNames(_StopsQuery, _depquery, _flag);
                // PickUpDetailsCDP(rowdatastopsnames.Dailyrunstopid);
                PickUpDetailsCDP();
            }

            btnByAmt.Enabled = false;
            btnbulkdep = false;




        }

    }

    private void FilllistStopNames(int _Br, string _Dt, string _billtocust, string _cust, string _routeid, string _stopnm, string _Depslip, string _scrachno, string _pickamount, string _sealnum, string p)
    {
        DataSet dsstopname = objCDP.GetStopsnames_NEW(_Br, _Dt, _billtocust, _cust, _routeid, _stopnm, _Depslip, _scrachno, _pickamount, _sealnum,"", _flag);
        //DataSet dsstopname = objCDP.GetStopsnames(_StopsQuery, _depquery, _flag);
        _DGStopName = dsstopname.Tables[0];
        (Parent.FindControl("GridStopName") as GridView).DataSource = _DGStopName;

        (Parent.FindControl("GridStopName") as GridView).DataBind();
    }

    private void txtpclear()
    {

        if (string.IsNullOrEmpty((txtThousandRupee.Text)))
        {
            txtThousandRupee_P.Text = "";
            diffThousandRupee.Text = "";
        }

        if (string.IsNullOrEmpty((txtFiveHundredRupee.Text)))
        {
            txtFiveHundredRupee_P.Text = "";
            diffFiveHundredRupee.Text = "";

        }
        if (string.IsNullOrEmpty((txtHundredRupee.Text)))
        {
            txtHundredRupee_P.Text = "";
            diffHundredRupee.Text = "";
        }
        if (string.IsNullOrEmpty((txtFiftyRupee.Text)))
        {
            txtFiftyRupee_P.Text = "";
            diffFiftyRupee.Text = "";


        }
        if (string.IsNullOrEmpty((txtTwentyRupee.Text)))
        {
            txtTwentyRupee_P.Text = "";
            diffTwentyRupee.Text = "";

        }
        if (string.IsNullOrEmpty((txtTenRupee.Text)))
        {
            txtTenRupee_P.Text = "";
            diffTenRupee.Text = "";

        }
        if (string.IsNullOrEmpty((txtFiveRupee.Text)))
        {
            txtFiveRupee_P.Text = "";
            diffFiveRupee.Text = "";


        }
        if (string.IsNullOrEmpty((txtTwoRupee.Text)))
        {
            txtTwoRupee_P.Text = "";
            diffTwoRupee.Text = "";

        }
        if (string.IsNullOrEmpty((txtOneRupee.Text)))
        {
            txtOneRupee_P.Text = "";
            diffOneRupee.Text = "";

        }
        if (string.IsNullOrEmpty((txt10Coin.Text)))
        {
            txt10Coin_P.Text = "";
            diff10Coin.Text = "";


        }
        if (string.IsNullOrEmpty((txt5Coin.Text)))
        {
            txt5Coin_P.Text = "";
            diff5Coin.Text = "";


        }
        if (string.IsNullOrEmpty((txt2Coin.Text)))
        {
            txt2Coin_P.Text = "";
            diff2Coin.Text = "";



        }
        if (string.IsNullOrEmpty((txt1Coin.Text)))
        {
            txt1Coin_P.Text = "";
            diff1coin.Text = "";


        }
        if (string.IsNullOrEmpty((txt50paisa.Text)))
        {
            txt50paisa_P.Text = "";
            diff50paisa.Text = "";


        }
        if (string.IsNullOrEmpty((txt25paisa.Text)))
        {
            txt25paisa_P.Text = "";
            diff25paisa.Text = "";

        }
        if (string.IsNullOrEmpty((txt20paisa.Text)))
        {
            txt20paisa_P.Text = "";
            diff20paisa.Text = "";

        }

        if (string.IsNullOrEmpty((txt10paisa.Text)))
        {

            txt10paisa_P.Text = "";
            diff10paisa.Text = "";


        }
        if (string.IsNullOrEmpty((txt5paisa.Text)))
        {
            txt5paisa_P.Text = "";
            diff5paisa.Text = "";


        }
        if (string.IsNullOrEmpty((txt1Paisa.Text)))
        {

            txt1Paisa_P.Text = "";
            diff1Paisa.Text = "";

        }


    }

    //private void CoinsCalculation()
    //{
    //    throw new NotImplementedException();
    //}

    //private void NotesCalculation()
    //{

    //    TextBox txtthousands = Parent.FindControl("UserDeno").FindControl("txtThousandRupee") as TextBox;
    //    TextBox tbthousands = Parent.FindControl("UserDeno").FindControl("lblThousandRupee") as TextBox;

    //    TextBox txtfiveh = Parent.FindControl("UserDeno").FindControl("txtFiveHundredRupee") as TextBox;
    //    TextBox tbfivehund = Parent.FindControl("UserDeno").FindControl("lblFiveHundredRupee") as TextBox;


    //    TextBox txtoneh = Parent.FindControl("UserDeno").FindControl("txtHundredRupee") as TextBox;
    //    TextBox tbhundred = Parent.FindControl("UserDeno").FindControl("lblHundredRupee") as TextBox;

    //    TextBox txtfifty = Parent.FindControl("UserDeno").FindControl("txtFiftyRupee") as TextBox;
    //    TextBox tbfifty = Parent.FindControl("UserDeno").FindControl("lblFiftyRupee") as TextBox;

    //    TextBox txttwenty = Parent.FindControl("UserDeno").FindControl("txtTwentyRupee") as TextBox;
    //    TextBox tbtwenty = Parent.FindControl("UserDeno").FindControl("lblTwentyRupee") as TextBox;

    //    TextBox txtten = Parent.FindControl("UserDeno").FindControl("txtTenRupee") as TextBox;
    //    TextBox tbten = Parent.FindControl("UserDeno").FindControl("lblTenRupee") as TextBox;

    //    TextBox txtfive = Parent.FindControl("UserDeno").FindControl("txtFiveRupee") as TextBox;
    //    TextBox tbfive = Parent.FindControl("UserDeno").FindControl("lblFiveRupee") as TextBox;

    //    TextBox txttwo = Parent.FindControl("UserDeno").FindControl("txtTwoRupee") as TextBox;
    //    TextBox tbtwo = Parent.FindControl("UserDeno").FindControl("lblTwoRupee") as TextBox;

    //    TextBox txtone = Parent.FindControl("UserDeno").FindControl("txtOneRupee") as TextBox;
    //    TextBox tbone = Parent.FindControl("UserDeno").FindControl("lblOneRupee") as TextBox;

    //    TextBox txttotalnotes = Parent.FindControl("UserDeno").FindControl("txtTotalNotes") as TextBox;
    //    TextBox txttotalntamt = Parent.FindControl("UserDeno").FindControl("txtTotalNoteAmt") as TextBox;

    //    //notes
    //    tbthousands.Text = txtthousands.Text == string.Empty || txtthousands.Text == null ? "0 " : Convert.ToInt64((Convert.ToInt64(txtthousands.Text) * 1000)).ToString();
    //    tbfivehund.Text = txtfiveh.Text == string.Empty || txtfiveh.Text == null ? "0" : Convert.ToInt32((Convert.ToInt32(txtfiveh.Text) * 500)).ToString();
    //    int dd = Convert.ToInt32(tbfivehund.Text);
    //    tbhundred.Text = txtoneh.Text == string.Empty || txtoneh.Text == null ? "0" : Convert.ToInt32((Convert.ToInt32(txtoneh.Text) * 100)).ToString();
    //    tbfifty.Text = txtfifty.Text == string.Empty || txtfifty.Text == null ? "0" : Convert.ToInt32((Convert.ToInt32(txtfifty.Text) * 50)).ToString();
    //    tbtwenty.Text = txttwenty.Text == string.Empty || txttwenty.Text == null ? "0" : Convert.ToInt32((Convert.ToInt32(txttwenty.Text) * 20)).ToString();
    //    tbten.Text = txtten.Text == string.Empty || txtten.Text == null ? "0" : Convert.ToInt32((Convert.ToInt32(txtten.Text) * 10)).ToString();
    //    tbfive.Text = txtfive.Text == string.Empty || txtfive.Text == null ? "0" : Convert.ToInt32((Convert.ToInt32(txtfive.Text) * 5)).ToString();
    //    tbtwo.Text = txttwo.Text == string.Empty || txttwo.Text == null ? "0" : Convert.ToInt32((Convert.ToInt32(txttwo.Text) * 2)).ToString();
    //    tbone.Text = txtone.Text == string.Empty || txtone.Text == null ? "0" : Convert.ToInt32((Convert.ToInt32(txtone.Text) * 1)).ToString();

    //    int totalnotes = (txtthousands.Text == string.Empty || txtthousands.Text == null ? 0 : Convert.ToInt32(txtthousands.Text)) +
    //        (txtfiveh.Text == string.Empty || txtfiveh.Text == null ? 0 : Convert.ToInt32(txtfiveh.Text)) +
    //        (txtoneh.Text == string.Empty || txtoneh.Text == null ? 0 : Convert.ToInt32(txtoneh.Text)) +
    //        (txtfifty.Text == string.Empty || txtfifty.Text == null ? 0 : Convert.ToInt32(txtfifty.Text)) +
    //        (txttwenty.Text == string.Empty || txttwenty.Text == null ? 0 : Convert.ToInt32(txttwenty.Text)) +
    //        (txtten.Text == string.Empty || txtten.Text == null ? 0 : Convert.ToInt32(txtten.Text)) +
    //        (txtfive.Text == string.Empty || txtfive.Text == null ? 0 : Convert.ToInt32(txtfive.Text)) +
    //        (txttwo.Text == string.Empty || txttwo.Text == null ? 0 : Convert.ToInt32(txttwo.Text)) +
    //        (txtone.Text == string.Empty || txtone.Text == null ? 0 : Convert.ToInt32(txtone.Text));

    //    string totalamount = (Convert.ToInt64(tbthousands.Text) +
    //                           Convert.ToInt32(tbfivehund.Text) +
    //                        Convert.ToInt32(tbhundred.Text) +
    //                        Convert.ToInt32(tbfifty.Text) +
    //                        Convert.ToInt32(tbtwenty.Text) +
    //                        Convert.ToInt32(tbten.Text) +
    //                        Convert.ToInt32(tbfive.Text) +
    //                        Convert.ToInt32(tbtwo.Text) +
    //                        Convert.ToInt32(tbone.Text)
    //                        ).ToString();


    //    txttotalnotes.Text = totalnotes.ToString();
    //    txttotalntamt.Text = totalamount;
    //    //endnotes

    //    //physical

    //    TextBox txtpthousands = Parent.FindControl("UserDeno").FindControl("txtThousandRupee_P") as TextBox;
    //    TextBox txtpfhundred = Parent.FindControl("UserDeno").FindControl("txtFiveHundredRupee_P") as TextBox;
    //    TextBox txtponeh = Parent.FindControl("UserDeno").FindControl("txtHundredRupee_P") as TextBox;
    //    TextBox txtpfifty = Parent.FindControl("UserDeno").FindControl("txtFiftyRupee_P") as TextBox;
    //    TextBox txtptwenty = Parent.FindControl("UserDeno").FindControl("txtTwentyRupee_P") as TextBox;
    //    TextBox txtpten = Parent.FindControl("UserDeno").FindControl("txtTenRupee_P") as TextBox;
    //    TextBox txtpfive = Parent.FindControl("UserDeno").FindControl("txtFiveRupee_P") as TextBox;
    //    TextBox txtptwo = Parent.FindControl("UserDeno").FindControl("txtThousandRupee_P") as TextBox;
    //    TextBox txtpone = Parent.FindControl("UserDeno").FindControl("txtThousandRupee_P") as TextBox;

    //    if (string.IsNullOrEmpty(txtpthousands.Text) && !string.IsNullOrEmpty(txtthousands.Text))
    //    {
    //        txtpthousands.Text = txtthousands.Text;

    //    }



    //    if ((txtpfhundred.Tag == null) && !string.IsNullOrEmpty(txtfiveh.Text))
    //    {
    //        txtpfhundred.Text = txtfiveh.Text;

    //    }



    //    if (txtponeh.Tag == null && !string.IsNullOrEmpty(txtoneh.Text))
    //    {
    //        txtponeh.Text = txtoneh.Text;

    //    }


    //    if (txtpfifty.Tag == null && !string.IsNullOrEmpty(txtfifty.Text))
    //    {
    //        txtpfifty.Text = txtfifty.Text;

    //    }



    //    if (txtptwenty.Tag == null && !string.IsNullOrEmpty(txttwenty.Text))
    //    {
    //        txtptwenty.Text = txttwenty.Text;

    //    }



    //    if (txtpten.Tag == null && !string.IsNullOrEmpty(txtten.Text))
    //    {
    //        txtpten.Text = txtten.Text;

    //    }



    //    if (txtpfive.Tag == null && !string.IsNullOrEmpty(txtfive.Text))
    //    {
    //        txtpfive.Text = txtfive.Text;

    //    }




    //    if (txtptwo.Tag == null && !string.IsNullOrEmpty(txttwo.Text))
    //    {
    //        txtptwo.Text = txttwo.Text;

    //    }


    //    if (txtpone.Tag == null && !string.IsNullOrEmpty(txtone.Text))
    //    {
    //        txtpone.Text = txtone.Text;

    //    }



    //    int totalpnotes = (txtpthousands.Text == string.Empty || txtpthousands.Text == null ? 0 : Convert.ToInt32(txtpthousands.Text)) +
    //                            (txtpfhundred.Text == string.Empty || txtpfhundred.Text == null ? 0 : Convert.ToInt32(txtpfhundred.Text)) +
    //                            (txtponeh.Text == string.Empty || txtponeh.Text == null ? 0 : Convert.ToInt32(txtponeh.Text)) +
    //                            (txtpfifty.Text == string.Empty || txtpfifty.Text == null ? 0 : Convert.ToInt32(txtpfifty.Text)) +
    //                            (txtptwenty.Text == string.Empty || txtptwenty.Text == null ? 0 : Convert.ToInt32(txtptwenty.Text)) +
    //                            (txtpten.Text == string.Empty || txtpten.Text == null ? 0 : Convert.ToInt32(txtpten.Text)) +
    //                            (txtpfive.Text == string.Empty || txtpfive.Text == null ? 0 : Convert.ToInt32(txtpfive.Text)) +
    //                            (txtptwo.Text == string.Empty || txtptwo.Text == null ? 0 : Convert.ToInt32(txtptwo.Text)) +
    //                            (txtpone.Text == string.Empty || txtpone.Text == null ? 0 : Convert.ToInt32(txtpone.Text));

    //    string txtpth = txtpthousands.Text == string.Empty || txtpthousands.Text == null ? "0" : Convert.ToInt64((Convert.ToInt64(txtpthousands.Text) * 1000)).ToString();
    //    string txtpfh = txtpfhundred.Text == string.Empty || txtpfhundred.Text == null ? "0" : Convert.ToString(Convert.ToInt32((Convert.ToInt32(txtpfhundred.Text) * 500)));
    //    string txtph = txtponeh.Text == string.Empty || txtponeh.Text == null ? "0" : Convert.ToString(Convert.ToInt32((Convert.ToInt32(txtponeh.Text) * 100)));
    //    string txtpfty = txtpfifty.Text == string.Empty || txtpfifty.Text == null ? "0" : Convert.ToInt32((Convert.ToInt32(txtpfifty.Text) * 50)).ToString();
    //    string txtptwn = txtptwenty.Text == string.Empty || txtptwenty.Text == null ? "0" : Convert.ToInt32((Convert.ToInt32(txtptwenty.Text) * 20)).ToString();
    //    string txtptn = txtpten.Text == string.Empty || txtpten.Text == null ? "0" : Convert.ToInt32((Convert.ToInt32(txtpten.Text) * 10)).ToString();
    //    string txtpf = txtpfive.Text == string.Empty || txtpfive.Text == null ? "0" : Convert.ToInt32((Convert.ToInt32(txtpfive.Text) * 5)).ToString();
    //    string txtpto = txtptwo.Text == string.Empty || txtptwo.Text == null ? "0" : Convert.ToInt32((Convert.ToInt32(txtptwo.Text) * 2)).ToString();
    //    string txtpon = txtpone.Text == string.Empty || txtpone.Text == null ? "0" : Convert.ToInt32((Convert.ToInt32(txtpone.Text) * 1)).ToString();

    //    string totalpamount = (Convert.ToInt64(txtpth) +
    //                           Convert.ToInt32(txtpfh) + Convert.ToInt32(txtph) +
    //                           Convert.ToInt32(txtpfty) + Convert.ToInt32(txtptwn) +
    //                           Convert.ToInt32(txtptn) + Convert.ToInt32(txtpf) +
    //                           Convert.ToInt32(txtpto) + Convert.ToInt32(txtpon)).ToString();
    //    txtptotalnotes.Text = totalpnotes.ToString();
    //    txtptotalamount.Text = totalpamount;

    //    //endphysical

    //    //differencess txttotalnotes
    //    txtdthousands.Text = Convert.ToString((txtpthousands.Text == string.Empty || txtpthousands.Text == null ? 0 : (Convert.ToInt32(txtpthousands.Text)) - (txtthousands.Text == string.Empty || txtthousands.Text == null ? 0 : Convert.ToInt32(txtthousands.Text))));
    //    txtdfh.Text = Convert.ToString((txtpfhundred.Text == string.Empty || txtpfhundred.Text == null ? 0 : (Convert.ToInt32(txtpfhundred.Text)) - (txtfiveh.Text == string.Empty || txtfiveh.Text == null ? 0 : Convert.ToInt32(txtfiveh.Text))));
    //    txtdoneh.Text = Convert.ToString((txtponeh.Text == string.Empty || txtponeh.Text == null ? 0 : (Convert.ToInt32(txtponeh.Text)) - (txtoneh.Text == string.Empty || txtoneh.Text == null ? 0 : Convert.ToInt32(txtoneh.Text))));
    //    txtdfifty.Text = Convert.ToString((txtpfifty.Text == string.Empty || txtpfifty.Text == null ? 0 : (Convert.ToInt32(txtpfifty.Text)) - (txtfifty.Text == string.Empty || txtfifty.Text == null ? 0 : Convert.ToInt32(txtfifty.Text))));
    //    txtdtwenty.Text = Convert.ToString((txtptwenty.Text == string.Empty || txtptwenty.Text == null ? 0 : (Convert.ToInt32(txtptwenty.Text)) - (txttwenty.Text == string.Empty || txttwenty.Text == null ? 0 : Convert.ToInt32(txttwenty.Text))));
    //    txtdten.Text = Convert.ToString((txtpten.Text == string.Empty || txtpten.Text == null ? 0 : (Convert.ToInt32(txtpten.Text)) - (txtten.Text == string.Empty || txtten.Text == null ? 0 : Convert.ToInt32(txtten.Text))));
    //    txtdfive.Text = Convert.ToString((txtpfive.Text == string.Empty || txtpfive.Text == null ? 0 : (Convert.ToInt32(txtpfive.Text)) - (txtfive.Text == string.Empty || txtfive.Text == null ? 0 : Convert.ToInt32(txtfive.Text))));
    //    txtdtwo.Text = Convert.ToString((txtptwo.Text == string.Empty || txtptwo.Text == null ? 0 : (Convert.ToInt32(txtptwo.Text)) - (txttwo.Text == string.Empty || txttwo.Text == null ? 0 : Convert.ToInt32(txttwo.Text))));
    //    txtdone.Text = Convert.ToString((txtpone.Text == string.Empty || txtpone.Text == null ? 0 : (Convert.ToInt32(txtpone.Text)) - (txtone.Text == string.Empty || txtone.Text == null ? 0 : Convert.ToInt32(txtone.Text))));
    //    txtdtnotes.Text = (Convert.ToInt64(txtptotalnotes.Text) - Convert.ToInt64(txttotalnotes.Text)).ToString();
    //    txtdamt.Text = (Convert.ToInt64(txtptotalamount.Text) - Convert.ToInt64(txttotalntamt.Text)).ToString();
    //    //end differencess



    //    //******endnotes*****************






    //}
    private void TextReadandClear()
    {
        if (SealFlg != "Seal")
        {
            txtDepSlipNo_PickupNB.Text = "";
            if (DepositFlg != "Depo")
            {
                txtScratchCardNo_Pickup.Text = "";
            }
            Challan_SRno_PickupNB.Text = "";
            txtUniqueCode_pickupNB.Text = "";
            txtRemarks_PickupNB.Text = "";
        }
        if (DepositFlg == "Depo")
        {

        }
        else
        {
            if (SealFlg != "Seal")
            {
                txtScratchCardNo_Pickup.Text = "";
            }
            txtSealno_PickupNB.Text = "";
        }
        //txtSealno_PickupNB.Text = "";
        // Pickup Controls
        DepositTotalAmount.Text = "";
        // note

        txtThousandRupee.Text = "";
        txtFiveHundredRupee.Text = "";
        txtHundredRupee.Text = "";
        txtFiftyRupee.Text = "";
        txtTwentyRupee.Text = "";
        txtTenRupee.Text = "";
        txtFiveRupee.Text = "";
        txtTwoRupee.Text = "";
        txtOneRupee.Text = "";


        txtTotalNotes.Text = "";




        // physical Note 
        txtThousandRupee_P.Text = "";
        txtFiveHundredRupee_P.Text = "";
        txtHundredRupee_P.Text = "";
        txtFiftyRupee_P.Text = "";
        txtTwentyRupee_P.Text = "";
        txtTenRupee_P.Text = "";
        txtFiveRupee_P.Text = "";
        txtTwoRupee_P.Text = "";
        txtOneRupee_P.Text = "";

        // total number of Physical note
        txtTotalNotes_P.Text = "";
        // Total Physical Note Amount
        txtTotalNoteAmt_P.Text = "";


        // coins
        txt10Coin.Text = "";
        txt5Coin.Text = "";
        txt2Coin.Text = "";
        txt1Coin.Text = "";
        txt50paisa.Text = "";
        txt25paisa.Text = "";
        txt20paisa.Text = "";
        txt10paisa.Text = "";
        txt5paisa.Text = "";
        txt1Paisa.Text = "";

        // Total Number of Coins
        txtTotalCoins.Text = "";

        // physical Coin
        txt10Coin_P.Text = "";
        txt5Coin_P.Text = "";
        txt2Coin_P.Text = "";
        txt1Coin_P.Text = "";
        txt50paisa_P.Text = "";
        txt25paisa_P.Text = "";
        txt20paisa_P.Text = "";
        txt10paisa_P.Text = "";
        txt5paisa_P.Text = "";
        txt1Paisa_P.Text = "";

        // Total Number of Coins in physical
        txtTotalCoins_P.Text = "";
        // Total Physical Coins Amount
        txtTotalCoinAmt_P.Text = "";


        // Calculation of Notes 

        lblThousandRupee.Text = "0";
        lblFiveHundredRupee.Text = "0";
        lblHundredRupee.Text = "0";
        lblFiftyRupee.Text = "0";
        lblTwentyRupee.Text = "0";
        lblTenRupee.Text = "0";
        lblFiveRupee.Text = "0";
        lblTwoRupee.Text = "0";
        lblOneRupee.Text = "0";

        // Total Note Amount
        txtTotalNoteAmt.Text = "0";
        // Calculation of Coins

        lbl10Coin.Text = "0";
        lbl5Coin.Text = "0";
        lbl2Coin.Text = "0";
        lbl1Coin.Text = "0";
        lbl50paisa.Text = "0";
        lbl25paisa.Text = "0";
        lbl20paisa.Text = "0";
        lbl10paisa.Text = "0";
        lbl5paisa.Text = "0";
        lbl1Paisa.Text = "0";

        txtTotalCoinAmt.Text = "0";

        //NotesDiffrence 
        diffThousandRupee.Text = "0";
        diffFiveHundredRupee.Text = "0";
        diffHundredRupee.Text = "0";
        diffFiftyRupee.Text = "0";
        diffTwentyRupee.Text = "0";
        diffTenRupee.Text = "0";
        diffFiveRupee.Text = "0";
        diffTwoRupee.Text = "0";
        diffOneRupee.Text = "0";

        // Total Note pieces Difference
        TotalNotesPieces_Diff.Text = "0";
        TotalAmountDifference.Text = "0";

        diff10Coin.Text = "0";
        diff5Coin.Text = "0";
        diff2Coin.Text = "0";
        diff1coin.Text = "0";
        diff50paisa.Text = "0";
        diff25paisa.Text = "0";
        diff20paisa.Text = "0";
        diff10paisa.Text = "0";
        diff5paisa.Text = "0";
        diff1Paisa.Text = "0";

        //Total Coin piece diff
        TotalCoinsPieces_Diff.Text = "0";
        // Total Coins amt diff
        TotalCoinsamountdifference.Text = "0";
        // Tot. Physical amt   
        PhysicalTotalAmount.Text = "0";
        // Total note  
        lblTotalNotes.Text = "0";
        // TotalCoins
        lblTotalCoins.Text = "0";



    }
    public void ResetDenomination()
    {

        // note

        txtThousandRupee.Text = "";
        txtFiveHundredRupee.Text = "";
        txtHundredRupee.Text = "";
        txtFiftyRupee.Text = "";
        txtTwentyRupee.Text = "";
        txtTenRupee.Text = "";
        txtFiveRupee.Text = "";
        txtTwoRupee.Text = "";
        txtOneRupee.Text = "";


        txtTotalNotes.Text = "";




        // physical Note 
        txtThousandRupee_P.Text = "";
        txtFiveHundredRupee_P.Text = "";
        txtHundredRupee_P.Text = "";
        txtFiftyRupee_P.Text = "";
        txtTwentyRupee_P.Text = "";
        txtTenRupee_P.Text = "";
        txtFiveRupee_P.Text = "";
        txtTwoRupee_P.Text = "";
        txtOneRupee_P.Text = "";

        // total number of Physical note
        txtTotalNotes_P.Text = "";
        // Total Physical Note Amount
        txtTotalNoteAmt_P.Text = "";


        // coins
        txt10Coin.Text = "";
        txt5Coin.Text = "";
        txt2Coin.Text = "";
        txt1Coin.Text = "";
        txt50paisa.Text = "";
        txt25paisa.Text = "";
        txt20paisa.Text = "";
        txt10paisa.Text = "";
        txt5paisa.Text = "";
        txt1Paisa.Text = "";

        // Total Number of Coins
        txtTotalCoins.Text = "";

        // physical Coin
        txt10Coin_P.Text = "";
        txt5Coin_P.Text = "";
        txt2Coin_P.Text = "";
        txt1Coin_P.Text = "";
        txt50paisa_P.Text = "";
        txt25paisa_P.Text = "";
        txt20paisa_P.Text = "";
        txt10paisa_P.Text = "";
        txt5paisa_P.Text = "";
        txt1Paisa_P.Text = "";

        // Total Number of Coins in physical
        txtTotalCoins_P.Text = "";
        // Total Physical Coins Amount
        txtTotalCoinAmt_P.Text = "";


        // Calculation of Notes 

        lblThousandRupee.Text = "0";
        lblFiveHundredRupee.Text = "0";
        lblHundredRupee.Text = "0";
        lblFiftyRupee.Text = "0";
        lblTwentyRupee.Text = "0";
        lblTenRupee.Text = "0";
        lblFiveRupee.Text = "0";
        lblTwoRupee.Text = "0";
        lblOneRupee.Text = "0";

        // Total Note Amount
        txtTotalNoteAmt.Text = "0";
        // Calculation of Coins

        lbl10Coin.Text = "0";
        lbl5Coin.Text = "0";
        lbl2Coin.Text = "0";
        lbl1Coin.Text = "0";
        lbl50paisa.Text = "0";
        lbl25paisa.Text = "0";
        lbl20paisa.Text = "0";
        lbl10paisa.Text = "0";
        lbl5paisa.Text = "0";
        lbl1Paisa.Text = "0";

        txtTotalCoinAmt.Text = "0";

        //NotesDiffrence 
        diffThousandRupee.Text = "0";
        diffFiveHundredRupee.Text = "0";
        diffHundredRupee.Text = "0";
        diffFiftyRupee.Text = "0";
        diffTwentyRupee.Text = "0";
        diffTenRupee.Text = "0";
        diffFiveRupee.Text = "0";
        diffTwoRupee.Text = "0";
        diffOneRupee.Text = "0";

        // Total Note pieces Difference
        TotalNotesPieces_Diff.Text = "0";
        TotalAmountDifference.Text = "0";

        diff10Coin.Text = "0";
        diff5Coin.Text = "0";
        diff2Coin.Text = "0";
        diff1coin.Text = "0";
        diff50paisa.Text = "0";
        diff25paisa.Text = "0";
        diff20paisa.Text = "0";
        diff10paisa.Text = "0";
        diff5paisa.Text = "0";
        diff1Paisa.Text = "0";

        //Total Coin piece diff
        TotalCoinsPieces_Diff.Text = "0";
        // Total Coins amt diff
        TotalCoinsamountdifference.Text = "0";
        // Tot. Physical amt   
        PhysicalTotalAmount.Text = "0";
        // Total note  
        lblTotalNotes.Text = "0";
        // TotalCoins
        lblTotalCoins.Text = "0";

    }

    protected void btnViewDiscr_Click(object sender, EventArgs e)
    {
        if (_CDPID != "")
        {

            
            Text1000M.Text = "0";
            Text500M.Text = "0";
            Text100M.Text = "0";
            Text50M.Text = "0";
            Text20M.Text = "0";
            Text10M.Text = "0";
            Text5M.Text = "0";
            Text2M.Text = "0";
            Text1M.Text = "0";

            Text1000C.Text = "0";
            Text500C.Text = "0";
            Text100C.Text = "0";
            Text50C.Text = "0";
            Text20C.Text = "0";
            Text10C.Text = "0";
            Text5C.Text = "0";
            Text2C.Text = "0";
            Text1C.Text = "0";

            Text1000s.Text = "0";
            Text500s.Text = "0";
            Text100s.Text = "0";
            Text50s.Text = "0";
            Text20s.Text = "0";
            Text10s.Text = "0";
            Text5s.Text = "0";
            Text2s.Text = "0";
            Text1s.Text = "0";

            Text1000e.Text = "0";
            Text500e.Text = "0";
            Text100e.Text = "0";
            Text50e.Text = "0";
            Text20e.Text = "0";
            Text10e.Text = "0";
            Text5e.Text = "0";
            Text2e.Text = "0";
            Text1e.Text = "0";




            TextBoxMNotes.Text = "0";
            TextBoxNotesF.Text = "0";
            TextBoxNotes.Text = "0";
            TextBoxNotee.Text = "0";


            TextBoxMAmt.Text = "0";
            TextBoxAmtF.Text = "0";
            TextBoxAmts.Text = "0";
            TextBoxAmtExcess.Text = "0";

            TextBoxMNotes.Attributes.Add("readonly", "readonly");
            TextBoxNotesF.Attributes.Add("readonly", "readonly");
            TextBoxNotes.Attributes.Add("readonly", "readonly");
            TextBoxNotee.Attributes.Add("readonly", "readonly");

            TextBoxMAmt.Attributes.Add("readonly", "readonly");
            TextBoxAmtF.Attributes.Add("readonly", "readonly");
            TextBoxAmts.Attributes.Add("readonly", "readonly");
            TextBoxAmtExcess.Attributes.Add("readonly", "readonly");


            txtdsnote.Text = "0";
            txtdsnoteamt.Text = "0";
            TxtRemarks.Text = "";
            txtdsnote.Attributes.Add("readonly", "readonly");
            txtdsnoteamt.Attributes.Add("readonly", "readonly");

            objCDP = new CDPService();
            DataSet discrds = objCDP.GetDiscrepancyDetails(_CDPID);
            if (discrds.Tables[0].Rows.Count > 0)
            {
                lblbranchname.Text = _branchname;
                LblBillingCust.Text = _Billtocustomername;
                LblServiseCust.Text = _ServiceCustomer;
                Lblstopid.Text = _Stopname;
                Lblpickupdate.Text = Convert.ToDateTime(_Arrivaldate).ToString("dd/MM/yyyy");
                LblDepNo.Text = txtDepSlipNo_PickupNB.Text;
                LblSealNo.Text = txtSealno_PickupNB.Text;
                LblActualamount.Text = PhysicalTotalAmount.Text;
                LblSlipAmt.Text = DepositTotalAmount.Text;
                lblDiff.ForeColor = System.Drawing.Color.Red;
                lblDiff.Text = (Convert.ToDecimal(DepositTotalAmount.Text) - Convert.ToDecimal(PhysicalTotalAmount.Text)) + "";
                Text1000M.Text = discrds.Tables[0].Rows[0]["M1000"].ToString();
                Text500M.Text = discrds.Tables[0].Rows[0]["M500"].ToString();
                Text100M.Text = discrds.Tables[0].Rows[0]["M100"].ToString();
                Text50M.Text = discrds.Tables[0].Rows[0]["M50"].ToString();
                Text20M.Text = discrds.Tables[0].Rows[0]["M20"].ToString();
                Text10M.Text = discrds.Tables[0].Rows[0]["M10"].ToString();
                Text5M.Text = discrds.Tables[0].Rows[0]["M5"].ToString();
                Text2M.Text = discrds.Tables[0].Rows[0]["M2"].ToString();
                Text1M.Text = discrds.Tables[0].Rows[0]["M1"].ToString();

                // CounterFiet

                Text1000C.Text = discrds.Tables[0].Rows[0]["F1000"].ToString();
                Text500C.Text = discrds.Tables[0].Rows[0]["F500"].ToString();
                Text100C.Text = discrds.Tables[0].Rows[0]["F100"].ToString();
                Text50C.Text = discrds.Tables[0].Rows[0]["F50"].ToString();
                Text20C.Text = discrds.Tables[0].Rows[0]["F20"].ToString();
                Text10C.Text = discrds.Tables[0].Rows[0]["F10"].ToString();
                Text5C.Text = discrds.Tables[0].Rows[0]["F5"].ToString();
                Text2C.Text = discrds.Tables[0].Rows[0]["F2"].ToString();
                Text1C.Text = discrds.Tables[0].Rows[0]["F1"].ToString();

                // S/E

                Text1000s.Text = discrds.Tables[0].Rows[0]["SH1000"].ToString();
                Text500s.Text = discrds.Tables[0].Rows[0]["SH500"].ToString();
                Text100s.Text = discrds.Tables[0].Rows[0]["SH100"].ToString();
                Text50s.Text = discrds.Tables[0].Rows[0]["SH50"].ToString();
                Text20s.Text = discrds.Tables[0].Rows[0]["SH20"].ToString();
                Text10s.Text = discrds.Tables[0].Rows[0]["SH10"].ToString();
                Text5s.Text = discrds.Tables[0].Rows[0]["SH5"].ToString();
                Text2s.Text = discrds.Tables[0].Rows[0]["SH2"].ToString();
                Text1s.Text = discrds.Tables[0].Rows[0]["SH1"].ToString();


                Text1000e.Text = discrds.Tables[0].Rows[0]["EX1000"].ToString();
                Text500e.Text = discrds.Tables[0].Rows[0]["EX500"].ToString();
                Text100e.Text = discrds.Tables[0].Rows[0]["EX100"].ToString();
                Text50e.Text = discrds.Tables[0].Rows[0]["EX50"].ToString();
                Text20e.Text = discrds.Tables[0].Rows[0]["EX20"].ToString();
                Text10e.Text = discrds.Tables[0].Rows[0]["EX10"].ToString();
                Text5e.Text = discrds.Tables[0].Rows[0]["EX5"].ToString();
                Text2e.Text = discrds.Tables[0].Rows[0]["EX2"].ToString();
                Text1e.Text = discrds.Tables[0].Rows[0]["EX1"].ToString();


                TextBoxMNotes.Text = discrds.Tables[0].Rows[0]["MTotal"].ToString();
                TextBoxNotesF.Text = discrds.Tables[0].Rows[0]["FTotal"].ToString();
                TextBoxNotes.Text = discrds.Tables[0].Rows[0]["SHTotal"].ToString();
                TextBoxNotee.Text = discrds.Tables[0].Rows[0]["EXTotal"].ToString();

                TxtRemarks.Text = discrds.Tables[0].Rows[0]["remarks"].ToString();
                //TextBoxMAmt.Text = "0";
                //TextBoxAmtF.Text = "0";
                //TextBoxAmts.Text = "0";
                TextBoxAmtExcess.Text = "0";
                txtdsnote.Text = (Convert.ToInt32(TextBoxMNotes.Text) + Convert.ToInt32(TextBoxNotesF.Text) + Convert.ToInt32(TextBoxNotesF.Text) + Convert.ToInt32(TextBoxNotee.Text))+"";

                _View_Discrepancy = true;
                ModalPopupHdnDiscr.Show();
            }
            else
            {
                _View_Discrepancy = false;
                ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('No Discrepancy Exist');", true);
            }

        }
        else
        {
            _View_Discrepancy = false;
            ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('No Discrepancy Exist');", true);
        }
    }
    protected void btnAddNewDepositSlipNo_Click(object sender, EventArgs e)
    {
        DepositFlg = "Depo";
        (Parent.FindControl("UserHeaderdetails").FindControl("txtArrivalTime") as TextBox).Enabled = false;
        (Parent.FindControl("UserHeaderdetails").FindControl("txtArrivalhoursecond") as TextBox).Enabled = false;
        (Parent.FindControl("UserHeaderdetails").FindControl("txtDepartureTime") as TextBox).Enabled = false;
        (Parent.FindControl("UserHeaderdetails").FindControl("txtDeparturehoursecond") as TextBox).Enabled = false;
        (Parent.FindControl("UserHeaderdetails").FindControl("txtKm") as TextBox).Enabled = false;
        (Parent.FindControl("UserHeaderdetails").FindControl("txtLibilityAmount") as TextBox).Enabled = false;
        TextReadandClear();
        SetEnable("Depo");
        _adddeposit = "ADD";
        update = "";
    }
    protected void btnAddnewSeal_Click(object sender, EventArgs e)
    {
        SealFlg = "Seal";
        if (txtDepSlipNo_PickupNB.Text != "")
        {


            _Statusofaddnewdepseal = true;
            (Parent.FindControl("UserHeaderdetails").FindControl("txtArrivalTime") as TextBox).Enabled = false;
            (Parent.FindControl("UserHeaderdetails").FindControl("txtArrivalhoursecond") as TextBox).Enabled = false;
            (Parent.FindControl("UserHeaderdetails").FindControl("txtDepartureTime") as TextBox).Enabled = false;
            (Parent.FindControl("UserHeaderdetails").FindControl("txtDeparturehoursecond") as TextBox).Enabled = false;
            (Parent.FindControl("UserHeaderdetails").FindControl("txtKm") as TextBox).Enabled = false;
            (Parent.FindControl("UserHeaderdetails").FindControl("txtLibilityAmount") as TextBox).Enabled = false;

            SetEnable("Seal");

            TextReadandClear();
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Select Data to Add New Seal.');", true);
        }
    }

    private void SetEnable(string res)
    {
        if (res == "Depo")
        {
            txtDepSlipNo_PickupNB.Enabled = true;
            txtScratchCardNo_Pickup.Enabled = true;
            Challan_SRno_PickupNB.Enabled = true;
            txtUniqueCode_pickupNB.Enabled = true;
            txtRemarks_PickupNB.Enabled = true;
        }
        else
        {
            txtDepSlipNo_PickupNB.Enabled = false;
            txtScratchCardNo_Pickup.Enabled = false;
            Challan_SRno_PickupNB.Enabled = false;
            txtUniqueCode_pickupNB.Enabled = false;
            txtRemarks_PickupNB.Enabled = false;
        }
    }

    protected void BtndiscrSubmit_Click(object sender, EventArgs e)
    {
        if (Convert.ToInt32(txtdsnote.Text == "" ? "0" : txtdsnote.Text) == 0 || Convert.ToInt32(txtdsnoteamt.Text == "" ? "0" : txtdsnoteamt.Text) == 0)
        {
            //ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert(" + Text1000M.Text + ");", true);
            ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('Please Enter Amount')", true);
            ModalPopupHdnDiscr.Show();
        }
        else
        {
            Status = _AddEdit + "";
            if (_View_Discrepancy == true)
            {
                if (Convert.ToInt64(txtdsnoteamt.Text) > Convert.ToInt64(Convert.ToDecimal(lblDiff.Text)))
                {


                    ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('Discrepancy amount and Toal amount should be equal');", true);
                    ModalPopupHdnDiscr.Show();
                }
                else
                {
                    string res = "";
                    if (_ADDDISCRFLAG == true)
                    {
                        data = new StopEntry();
                        data.cdpid = _CDPID;
                        data.Cdpsealid = _Sealid;

                        objCDP = new CDPService();
                        CDPInsertParameter_DiscrBurial(data);


                        res = objCDP.InsertCDPDiscrStopEntry(data);
                        _ADDDISCRFLAG = false;
                    }
                    else
                    {


                        data = new StopEntry();
                        data.cdpid = _CDPID;
                        data.flag = "AddDisc";
                        CDPInsertParameter_DiscrBurial(data);
                        objCDP = new CDPService();
                        res = objCDP.UpdateCDPDIdcrepancy(data);
                    }
                    if (res == "0")
                    {
                        _View_Discrepancy = false;
                        ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('SAVE SUCCESSFULLY');", true);
                        ViewState["PendingPickups"] = "";
                        ViewState["SelectedPickups"] = "";
                        ViewState["BurialSelectedPickups"] = "";

                        ViewState["DiscrPendingPickups"] = "";
                        ViewState["DiscrSelectedPickups"] = "";
                        ViewState["DiscrInsertedPickups"] = "";
                        btnMove.Visible = true;
                        if (StopTypeID + "" == "7" && (ServiceTypeID + "" != "16" || ServiceTypeID + "" != "62"))
                        {
                            btnAddDiscr.Enabled = false;
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('CONTACT ADMIN');", true);
                    }
                }

            }
            else
            {

                if (_Selectionchanged)
                {

                    if (Convert.ToInt64(txtdsnoteamt.Text) > Convert.ToInt64(Convert.ToDecimal(lblDiff.Text)))
                    {


                        ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('Discrepancy amount and Toal amount should be equal');", true);
                        ModalPopupHdnDiscr.Show();
                    }
                    else
                    {
                        if ((Status == "Add" && txtDepSlipNo_PickupNB.ReadOnly != true && _adddeposit == ""))
                        {
                            data = new StopEntry();
                            data.StopId = Convert.ToInt32(_StopId);
                            data.dailyrunstopid = Convert.ToInt32(_Dailyrunstopid);
                            data.flag = "ADD";
                            CDPInsertParameter_DiscrBurial(data);
                            CDPinsertchecking();




                        }

                        else if (Status == "Edit" && txtDepSlipNo_PickupNB.Enabled == true && _adddeposit == "")  // && txtSealno_PickupNB.Text  == _Sealno && txtDepSlipNo_PickupNB.Enabled != true && stopdeposit == "update"
                        {
                            //UpdateSlipStopsgrid();
                            CDPUpdatechecking();

                        }
                        //else if (Status == "Edit" && txtsealno.Text != rowdatastopsnames.Sealno && txtdepslipno.Text == rowdatastopsnames.DepSlipNo && txtdepslipno.IsReadOnly != true && stopdeposit == "update")
                        //{

                        //    //UpdateSlipStopsgrid();
                        //    CDPUpdatechecking();

                        //}
                        //else if (Status == "Edit" && stopdeposit == "update" && servicetype == false && statusBurialAddnewsealclick == false)
                        //{
                        //    CDPUpdatechecking();
                        //}

                        else if (txtDepSlipNo_PickupNB.Enabled == false && _Statusofaddnewdepseal == true && Status == "Edit")
                        {

                            data.flag = null;
                            if (Status == "Add")
                            {
                                //data.cdpid = addcdpid;
                            }
                            else
                            {
                                data.cdpid = _CDPID;
                            }
                            CDPInsertParameter_DiscrBurial(data);
                            CDPinsertchecking();
                            //InsertCDPStops(data);

                        }
                        //else if (txtsealno.Text != rowdatastopsnames.Sealno && txtdepslipno.Text != rowdatastopsnames.DepSlipNo)
                        //{


                        //    data.StopId = rowdatastopsnames.Stopid;
                        //    data.dailyrunstopid = rowdatastopsnames.Dailyrunstopid;
                        //    data.flag = "ADD";
                        //    CDPInsertParamer(data);
                        //    CDPinsertchecking();
                        //    //InsertCDPStops(data);

                        //}
                        else if (_adddeposit == "ADD")
                        {
                            data.StopId = Convert.ToInt32(_StopId);
                            data.dailyrunstopid = Convert.ToInt32(_Dailyrunstopid);
                            data.flag = "ADD";
                            CDPInsertParameter_DiscrBurial(data);
                            CDPinsertchecking();
                            //InsertCDPStops(data);

                        }
                    }

                }

            }
            //   ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert(" + txtThousandRupee.Text + ");", true);
        }
         //ModalPopupHdnDiscr.Show();
    }
    protected void btnByAmt_Click(object sender, EventArgs e)
    {
        datepickarri = DateTime.ParseExact((Parent.FindControl("UserHeaderdetails").FindControl("txtArrivalTime") as TextBox).Text, "dd/MM/yyyy", null).ToString("MM/dd/yyyy");
        tparri = (Parent.FindControl("UserHeaderdetails").FindControl("txtArrivalhoursecond") as TextBox).Text;
        datepickdep = DateTime.ParseExact((Parent.FindControl("UserHeaderdetails").FindControl("txtDepartureTime") as TextBox).Text, "dd/MM/yyyy", null).ToString("MM/dd/yyyy");
        tpdep = (Parent.FindControl("UserHeaderdetails").FindControl("txtDeparturehoursecond") as TextBox).Text;
        billtocustomer = (Parent.FindControl("ddlBillingCustomer") as DropDownList).SelectedValue;
        cmbservicetype = (Parent.FindControl("UserHeaderdetails").FindControl("ddlServiceType_Header") as DropDownList).SelectedValue;
        txtkm = (Parent.FindControl("UserHeaderdetails").FindControl("txtKm") as TextBox).Text;
        txtamt = (Parent.FindControl("UserHeaderdetails").FindControl("txtLibilityAmount") as TextBox).Text;
        txtbulkdeamt = (Parent.FindControl("UserHeaderdetails").FindControl("txtTotalAmt") as TextBox).Text;
        txtchallanno = Challan_SRno_PickupNB.Text;
        tbstopName = (Parent.FindControl("lblStopName2") as Label).Text;
        txtdepslipno = txtDepSlipNo_PickupNB.Text;
        txtscratchno = txtScratchCardNo_Pickup.Text;
        txtsealno = txtSealno_PickupNB.Text;

        if (!string.IsNullOrEmpty(datepickarri) && !string.IsNullOrEmpty(tparri.ToString()))
        {
            DateTime starttime = new DateTime(Convert.ToDateTime(_Arrivaldate).Year, Convert.ToDateTime(_Arrivaldate).Month, Convert.ToDateTime(_Arrivaldate).Day, Convert.ToDateTime(_Arrivaltime).Hour, Convert.ToDateTime(_Arrivaltime).Minute, Convert.ToDateTime(_Arrivaltime).Second);
            TimeSpan tparrtime = TimeSpan.Parse(tparri.ToString());
            //  DateTime tparrtime = Convert.ToDateTime(tparri.ToString());
            DateTime arrdate = Convert.ToDateTime(datepickarri);// Convert.ToDateTime(datepickarri.ToString());
            ADatet = new DateTime(arrdate.Year, arrdate.Month, arrdate.Day, tparrtime.Hours, tparrtime.Minutes, tparrtime.Seconds);
            if (!string.IsNullOrEmpty(datepickdep.ToString()) && !string.IsNullOrEmpty(tpdep.ToString()))
            {
                DateTime depdate = Convert.ToDateTime(datepickdep);
                TimeSpan tpdeptime = TimeSpan.Parse(tpdep.ToString()); // Convert.ToDateTime(tpdep);
                DDatet = new DateTime(depdate.Year, depdate.Month, depdate.Day, tpdeptime.Hours, tpdeptime.Minutes, tpdeptime.Seconds);
                if (!string.IsNullOrEmpty(txtkm))
                {
                    if (Convert.ToInt32(txtkm) > 0)
                    {
                        if (ADatet >= starttime)
                        {

                            if (Convert.ToDateTime(ADatet) <= DDatet)
                            {
                                if (Convert.ToDateTime(DDatet) >= ADatet)
                                {


                                    if (tbstopName.Length > 0)
                                    {

                                        if (Convert.ToInt32(cmbservicetype) >= 0)
                                        {

                                            if (txtbulkdeamt.Length > 0)
                                            {
                                                decimal pickupamount = Convert.ToDecimal(txtbulkdeamt);
                                                if (pickupamount > 0)
                                                {
                                                    btnbulkdep = true;
                                                    Getprevkmreading(_Dailyrunid, _Dailyrunstopid, ADatet, DDatet, Convert.ToInt32(txtkm));


                                                }
                                                else
                                                {
                                                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Enter Total Amount.');", true);
                                                }
                                            }
                                            else
                                            {
                                                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Enter Total Amount.');", true);
                                            }
                                        }
                                        else
                                        {
                                            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please elect Service Type.');", true);
                                        }

                                    }
                                    else
                                    {

                                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Select StopName.');", true);
                                    }
                                }
                                else
                                {
                                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Departure Time time should be grater than or equal to Arrival  Time. ');", true);

                                }
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Arrival Time should be less than or equal to  Departure Time. ');", true);

                            }
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Arrival Time should be grater than or equal to  Route Start Time. ');", true);

                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Km Can  not be Zero. ');", true);

                    }
                }
                else
                {

                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Enter Km.');", true);
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Select Departure Date and Time ');", true);

            }

        }
        else
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Select Arrival Date and Time');", true);

        }
    }
    protected void RDB_ByDenom_ByAmt_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (RDB_ByDenom_ByAmt.SelectedValue == "0")
        {
            trSealNo.Visible = true;
            trSealNoData.Visible = true;
            TableDenomination.Visible = true;
            if (_AddEdit == "Add")
            {
                btnAddnewSeal.Visible = false;
                btnAddDiscr.Visible = false;
                btnAddNewDepositSlipNo.Visible = false;
            }
            else
            {
                btnAddnewSeal.Visible = true;
                btnAddDiscr.Visible = true;
                btnAddNewDepositSlipNo.Visible = true;
            }
            btnDiscrPickups.Visible = true;
            btnPendingPickups.Visible = true;
            BtnUploadImage.Visible = true;
            if (StopTypeID == 7)
            {
                btnSave_NB.Visible = false;
                BtnBurialSave.Visible = true;
                if (StopTypeID == 7 && ServiceTypeID == 16 || ServiceTypeID == 62)
                {
                    BankAccDetails.Visible = true;    
                }
                
            }
            else
            {
                btnSave_NB.Visible = true;
                BtnBurialSave.Visible = false;
                btnDiscrPickups.Visible = false;
                btnPendingPickups.Visible = false;
                BankAccDetails.Visible = false;
            }
            //btnSave_NB.Visible = true;

            btnByAmt.Visible = false;
        }
        else
        {
            trSealNo.Visible = false;
            trSealNoData.Visible = false;
            TableDenomination.Visible = false;
            btnAddnewSeal.Visible = false;
            BtnUploadImage.Visible = false;
            btnSave_NB.Visible = false;
            BtnBurialSave.Visible = false;
            btnDiscrPickups.Visible = false;
            btnPendingPickups.Visible = false;
            // btnSave_NB.Visible = false;
            btnAddDiscr.Visible = false;
            btnAddNewDepositSlipNo.Visible = false;
            btnByAmt.Visible = true;
            BankAccDetails.Visible = false;
        }
    }
    protected void btnSIgnature_Click(object sender, EventArgs e)
    {
        if (txtDepSlipNo_PickupNB.Text != "")
        {


            objCDP = new CDPService();
            byte[] img = objCDP.GetSigimage(txtDepSlipNo_PickupNB.Text);

            if (img.Count() > 0)
            {
                //System.Drawing.Image imge =   byteArrayToImage(img);
                Image1.ImageUrl = "data:image/png;base64," + Convert.ToBase64String(img, 0, img.Length);
                //Image Image1 = imge;

                Image1.Visible = true;
                Imagebox.Show();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('No Signature Found.');", true);
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Select Data To View Signature.');", true);
        }
    }
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        Imagebox.Hide();
    }
    private System.Drawing.Image byteArrayToImage(byte[] img)
    {
        MemoryStream ms = new MemoryStream(img);
        ms.Position = 0;
        System.Drawing.Image returnImage = System.Drawing.Image.FromStream(ms, true);
        return returnImage;
    }
    protected void btnViewDepSlip_Click(object sender, EventArgs e)
    {
        int j = 0;
        ViewState["viewdepslipno"] = true;
        // long dailyrunstopid = Convert.ToInt64("3174203");
        // _Dailyrunstopid = dailyrunstopid;
        if (_Dailyrunstopid == 0)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Dep-Slip number image is not captured');", true);
            depslipPopup.Hide();
            ViewState["viewdepslipno"] = false;
        }
        else
        {


            objCDP = new CDPService();
            
            DataSet dsImagePath = objCDP.Getimgesfromphypath(_Dailyrunstopid);
            
            string imgpath = "";

            Images = new List<Imglst>();

            //System.Web.UI.HtmlControls.HtmlGenericControl createDiv =
            // new System.Web.UI.HtmlControls.HtmlGenericControl("DIV");
            //createDiv.ID = "createDiv";


            HtmlTable tbProductImage = new HtmlTable();
            HtmlTableRow trImageRow = new HtmlTableRow();

            int i = 0;
            if (dsImagePath.Tables[0].Rows.Count == 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Dep-Slip number image is not captured');", true);
                depslipPopup.Hide();
                ViewState["viewdepslipno"] = false;
            }
            else
            {


                foreach (DataRow img in dsImagePath.Tables[0].Rows)
                {
                    j++;
                    Uri url1 = Request.Url;// HtmlPage.Document.DocumentUri.ToString();
                    string url = url1.Scheme;
                    if (url.Contains("https://"))
                    {
                        imgpath = "https://";
                    }
                    else
                    {
                        imgpath = "http://";
                    }

                    imgpath += img["localip"] + "/";
                    imgpath += img["virtualdirectory"];
                    string virtualpathold = img["virtualpath"].ToString();
                    string virrep = virtualpathold.Replace('\\', '/');
                    imgpath += virrep;
                    imgpath += img["PhotoName"];

                    HtmlTableCell tdImageCell = new HtmlTableCell();


                    Label depSlip = new Label();
                    depSlip.ID = "depslip" + i;
                    depSlip.Text = "Dep-Slip no :" + img["depslipno"].ToString() + "</BR>";
                    depSlip.Font.Size = 12;
                    depSlip.ForeColor = System.Drawing.Color.Red;
                    tdImageCell.Controls.Add(depSlip);
                    trImageRow.Cells.Add(tdImageCell);

                    Label syncdate = new Label();
                    syncdate.ID = "sync" + i;
                    syncdate.Text = "Sync Date :" + img["SyncDate"].ToString() + "</BR>";
                    syncdate.Font.Size = 9;
                    syncdate.ForeColor = System.Drawing.Color.White;
                    tdImageCell.Controls.Add(syncdate);
                    trImageRow.Cells.Add(tdImageCell);



                    Label capturedate = new Label();
                    capturedate.ID = "capture" + i;
                    capturedate.Text = "Captured Date :" + img["capturedon"].ToString() + "</BR>";
                    capturedate.Font.Size = 9;
                    capturedate.ForeColor = System.Drawing.Color.White;
                    tdImageCell.Controls.Add(capturedate);
                    trImageRow.Cells.Add(tdImageCell);

                    Label phototype = new Label();
                    phototype.ID = "PhotoType" + i;
                    phototype.Text = "PhotoType :" + img["phototype"].ToString() + "</BR>";
                    phototype.Font.Size = 9;
                    phototype.ForeColor = System.Drawing.Color.White;
                    tdImageCell.Controls.Add(phototype);
                    trImageRow.Cells.Add(tdImageCell);

                    Label lblsealno = new Label();
                    lblsealno.ID = "sealno" + i;
                    lblsealno.Text = "Seal No :" + img["sealno"].ToString();
                    lblsealno.Font.Size = 9;
                    lblsealno.ForeColor = System.Drawing.Color.White;

                    tdImageCell.Controls.Add(lblsealno);
                    trImageRow.Cells.Add(tdImageCell);

                    Button btn = new Button();
                    btn.ID = "btn" + i;

                    btn.Text = "Download";
                   
                    btn.OnClientClick = "getpage('" + _Dailyrunstopid + "','" + imgpath + "')";

                    depslipPopup.BehaviorID = "btn" + i;
                    tdImageCell.Controls.Add(btn);
                    trImageRow.Cells.Add(tdImageCell);

                    ImageButton Image3 = new ImageButton();
                    Image3.BorderColor = System.Drawing.Color.Black;
                    Image3.ID = "ID" + i;
                    Image3.BorderWidth = 2;
                    Image3.ImageUrl = imgpath;
                    //Image3.AutoPostBack = true;
                    Image3.Height = 350;
                    Image3.Width = 230;
                    Image3.ToolTip = "Dep-Slip no :" + img["depslipno"].ToString();
                    // Image3.PostBackUrl = "StopImageWindow.aspx?dailystopid="+_Dailyrunstopid;
                    // Image3.Attributes.Add("onclick", "getpage('"+_Dailyrunstopid+"')");
                    //Image3.Click += new ImageClickEventHandler(Image3_Click);
                    tdImageCell.Controls.Add(Image3);
                    trImageRow.Cells.Add(tdImageCell);

                    // LiteralControl LC = new LiteralControl("<br/>");

                    i++;

                    Imglst imagelist = new Imglst()
                    {
                        dailystopid = _Dailyrunstopid.ToString(),
                        depslipno = img["depslipno"].ToString(),
                        imgid = Image3.ID,
                        imgname = imgpath,

                    };

                    Images.Add(imagelist);
                }
               
                tbProductImage.Rows.Add(trImageRow);
                attach.Controls.Add(tbProductImage);
                depslipPopup.Show();

            }

        }
    }

    void btn_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Select Data To View Signature.');", true);
        DelbtnViewDepSlip_Click objdel = new DelbtnViewDepSlip_Click(btnViewDepSlip_Click);
        objdel.Invoke(null, null);
    }

    void Image3_Click(object sender, ImageClickEventArgs e)
    {

        for (int i = 0; i < Images.Count; i++)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Select Data To View Signature.');", true);
        }

    }
    protected void btnCancel1_Click(object sender, EventArgs e)
    {
        depslipPopup.Hide();
        ViewState["viewdepslipno"] = false;
    }
    protected void btnDownload_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Select Data To View Signature.');", true);
        DelbtnViewDepSlip_Click objdel = new DelbtnViewDepSlip_Click(btnViewDepSlip_Click);
        objdel.Invoke(null, null);

    }
    protected void BtnBurialSave_Click(object sender, EventArgs e)
    {
        //TextBox1.Text = "0";
        //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "<script type='text/javascript'>pageLoad();</script>", false);
        datepickarri = DateTime.ParseExact((Parent.FindControl("UserHeaderdetails").FindControl("txtArrivalTime") as TextBox).Text, "dd/MM/yyyy", null).ToString("MM/dd/yyyy");
        tparri = (Parent.FindControl("UserHeaderdetails").FindControl("txtArrivalhoursecond") as TextBox).Text;
        datepickdep = DateTime.ParseExact((Parent.FindControl("UserHeaderdetails").FindControl("txtDepartureTime") as TextBox).Text, "dd/MM/yyyy", null).ToString("MM/dd/yyyy");
        tpdep = (Parent.FindControl("UserHeaderdetails").FindControl("txtDeparturehoursecond") as TextBox).Text;
        billtocustomer = (Parent.FindControl("ddlBillingCustomer") as DropDownList).SelectedValue;
        cmbservicetype = (Parent.FindControl("UserHeaderdetails").FindControl("ddlServiceType_Header") as DropDownList).SelectedValue;
        txtkm = (Parent.FindControl("UserHeaderdetails").FindControl("txtKm") as TextBox).Text;
        txtamt = (Parent.FindControl("UserHeaderdetails").FindControl("txtLibilityAmount") as TextBox).Text;
        txtchallanno = Challan_SRno_PickupNB.Text;
        tbstopName = (Parent.FindControl("lblStopName2") as Label).Text;
        txtdepslipno = txtDepSlipNo_PickupNB.Text;
        txtscratchno = txtScratchCardNo_Pickup.Text;
        txtsealno = txtSealno_PickupNB.Text;
        _servicetype = Convert.ToInt32(cmbservicetype);
        //   StopResult obj22 = new StopResult.GetObject();
        _branchid = Convert.ToInt32((Parent.FindControl("ddlBranch") as DropDownList).SelectedValue);

        string tbtotalamount = DepositTotalAmount.Text; //(UserDeno.FindControl("DepositTotalAmount") as TextBox).Text;
        if (_branchid == 0)
        {
            ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('Please Select Branch.');", true);
        }
        else
        {


            if (!string.IsNullOrEmpty(datepickarri.ToString()) && !string.IsNullOrEmpty(tparri.ToString()))
            {
                DateTime starttime = new DateTime(Convert.ToDateTime(_Arrivaldate).Year, Convert.ToDateTime(_Arrivaldate).Month, Convert.ToDateTime(_Arrivaldate).Day, Convert.ToDateTime(_Arrivaltime).Hour, Convert.ToDateTime(_Arrivaltime).Minute, Convert.ToDateTime(_Arrivaltime).Second);
                TimeSpan tparrtime = TimeSpan.Parse(tparri.ToString());
                //  DateTime tparrtime = Convert.ToDateTime(tparri.ToString());
                DateTime arrdate = Convert.ToDateTime(datepickarri);// Convert.ToDateTime(datepickarri.ToString());
                ADatet = new DateTime(arrdate.Year, arrdate.Month, arrdate.Day, tparrtime.Hours, tparrtime.Minutes, tparrtime.Seconds);
                if (!string.IsNullOrEmpty(datepickdep.ToString()) && !string.IsNullOrEmpty(tpdep.ToString()))
                {

                    DateTime depdate = Convert.ToDateTime(datepickdep);
                    TimeSpan tpdeptime = TimeSpan.Parse(tpdep.ToString()); // Convert.ToDateTime(tpdep);
                    DDatet = new DateTime(depdate.Year, depdate.Month, depdate.Day, tpdeptime.Hours, tpdeptime.Minutes, tpdeptime.Seconds);


                    if (billtocustomer.ToLower().Contains("kotak ") && string.IsNullOrEmpty(txtchallanno))
                    {
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please Fill Challan/SR no.');", true);

                        //txtchallanno.Focus()
                        return;
                    }
                    //06012016 ddlServiceType_Header
                    //var srvctyplst = servicetypelist.Where(i => i.servicetypeid == Convert.ToInt32(cmbservicetype)).ToList();
                    //bool isamtreq = false;
                    //if (srvctyplst.Count > 0)
                    //{
                    //    isamtreq = (bool)srvctyplst[0].isamtrequired;
                    //}
                    //if ((cmbClientCode.SelectedValue + "" == "" || cmbClientCode.SelectedValue + "" == "0") && rowdatastopsnames.Operat == "1" && Convert.ToInt32(cmbservicetype.SelectedValue) == 61 && isamtreq == true) //  && rowdatastopsnames.Isamtrequired == "1"  Convert.ToInt32(cmbservicetype.SelectedValue) 19012016 && rowdatastopsnames.Servicetypeid == 61
                    //{
                    //    ClassAlert.ShowAlert("Please Select Client Code.");
                    //    cmbClientCode.Focus();
                    //    return;
                    //}
                    if (StopTypeID == 7 && (ServiceTypeID == 16 || ServiceTypeID == 62))
                    {

                        if (ddlBankAccno.SelectedIndex > 0)
                        {
                            if (ddlDepositbankbranch.SelectedIndex > 0)
                            {

                            }
                            else
                            {
                                ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('Please Select Bank Branch Name. ');", true);
                                return;
                            }
                        }
                        else
                        {
                            ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('Please Select Bank Account No ');", true);
                            return;
                        }
                    }

                    if (!string.IsNullOrEmpty(txtkm))
                    {
                        if (Convert.ToInt32(txtkm) > 0)
                        {
                            if (ADatet >= starttime)
                            {

                                if (Convert.ToDateTime(ADatet) <= DDatet)
                                {
                                    if (Convert.ToDateTime(DDatet) >= ADatet)
                                    {


                                        if (tbstopName.Length > 0)
                                        {
                                            if (txtdepslipno.Length > 0)
                                            {
                                                if (txtdepslipno.Length >= _Mindepsliplength)
                                                {
                                                    //if (ddlBankAccno.SelectedIndex > 0)
                                                    // {
                                                   // if (ddlDepositbankbranch.SelectedIndex > 0)
                                                    //{
                                                        if (txtscratchno.Length > 0)
                                                        {

                                                            if (txtdepslipno.Length > 0 && txtsealno.Length > 0 && txtscratchno.Length > 0)
                                                            {
                                                                // NotesCalculation();
                                                                // CoinsCalculation();
                                                                if (Convert.ToDecimal(tbtotalamount == string.Empty || tbtotalamount == null ? "0" : tbtotalamount) > 0)
                                                                {
                                                                    if (Convert.ToInt32(cmbservicetype) >= 0)
                                                                    {
                                                                        if (Convert.ToDouble(DepositTotalAmount.Text) == Convert.ToDouble(PhysicalTotalAmount.Text))
                                                                        {
                                                                            if (_Statusofaddnewdepseal || Convert.ToInt32(_IsClose) == 1)
                                                                            {
                                                                                btncall();

                                                                            }

                                                                            else
                                                                            {


                                                                                depslipnoall = txtdepslipno;
                                                                                Getprevkmreading(_Dailyrunid, _Dailyrunstopid, ADatet, DDatet, Convert.ToInt32(txtkm));

                                                                            }
                                                                        }
                                                                        else
                                                                        {
                                                                            depslipnoall = txtdepslipno;
                                                                            Getprevkmreading(_Dailyrunid, _Dailyrunstopid, ADatet, DDatet, Convert.ToInt32(txtkm));

                                                                        }

                                                                    }
                                                                    else
                                                                    {

                                                                        ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('Please Select Servicetype.');", true);
                                                                    }
                                                                }
                                                                else
                                                                {

                                                                    ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('Please Enter Denominations.');", true);
                                                                }


                                                            }

                                                            else
                                                            {
                                                                ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('Please Fill SealNo.');", true);
                                                                txtSealno_PickupNB.Focus();
                                                                //    txtsealno.Focus();
                                                            }



                                                        }
                                                        else
                                                        {
                                                            ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('Please Fill ScartchCardNo.');", true);
                                                            txtScratchCardNo_Pickup.Focus();
                                                            //txtscratchno.Focus();

                                                        }
                                                   // }
                                                   // else
                                                   // {
                                                  //      ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('Please Select Bank Branch Name. ');", true);

                                                  //  }
                                                    //}
                                                    //else
                                                    //{
                                                    //     ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('Please Select Bank Account No ');", true);

                                                    // }
                                                }
                                                else
                                                {
                                                    ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert(' DepslipNo Should Be Minimum "+ _Mindepsliplength + " Digits. ');", true);
                                                    txtDepSlipNo_PickupNB.Focus();
                                                    //txtdepslipno.Focus();
                                                }
                                            }
                                            else
                                            {
                                                ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('Please Fill DepslipNo.');", true);
                                                txtDepSlipNo_PickupNB.Focus();
                                                //txtdepslipno.Focus();
                                            }
                                        }
                                        else
                                        {

                                            ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('Please Select StopName.');", true);
                                        }
                                    }
                                    else
                                    {
                                        ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('Departure Time time should be grater than or equal to Arrival  Time. ');", true);

                                    }

                                }
                                else
                                {
                                    ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('Arrival Time should be less than or equal to  Departure Time. ');", true);

                                }

                            }
                            else
                            {
                                ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('Arrival Time should be grater than or equal to  Route Start Time. ');", true);

                            }
                        }
                        else
                        {
                            ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('Km Can  not be Zero. ');", true);

                        }
                    }
                    else
                    {

                        ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('Please Enter Km.');", true);
                    }
                }
                else
                {
                    ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('Please Select Departure Date and Time ');", true);

                }
            }
            else
            {
                ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('Please Select Arrival Date and Time');", true);

            }
        }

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
        ddlbilltocust.DataTextField = "billtocustomer";
        ddlbilltocust.DataValueField = "billtocustomerid";
        //drBilltocustomer.Read();
        ddlbilltocust.DataSource = drBilltocustomer;
        ddlbilltocust.DataBind();
        ddlbilltocust.Items.Insert(0, new ListItem("--Select--", "0"));
        //  ddlBillingCustomer.SelectedValue = "23";
        drBilltocustomer.Close();
        objCDP = null;
    }
    private void FillDdlBranchCustomerName(int p, int p_2)
    {
        objCDP = new CDPService();
        SqlDataReader drBranchCustomer = objCDP.GetBranchCustomer(p, p_2);
        ddlcust.DataTextField = "customername";
        ddlcust.DataValueField = "customerid";
        ddlcust.DataSource = drBranchCustomer;
        ddlcust.DataBind();
        ddlcust.Items.Insert(0, new ListItem("--Select--", "0"));
        drBranchCustomer.Close();
        objCDP = null;
    }
    protected void rdbBurial_CIT_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rdbBurial_CIT.SelectedItem.Value == "C")
        {
            LBL_BURIAL.Visible = false;
            LBL_CIT.Visible = true;
            objCDP = new CDPService();
            DataSet PendingDS = objCDP.GetPendingPickups_CIT(_RunDate, _RunDate, _branchid, ddlbilltocust.SelectedValue + "", ddlcust.SelectedValue + "");
            if (PendingDS.Tables[0].Rows.Count > 0)
            {
                ViewState["PendingPickups"] = PendingDS.Tables[0];

                DataTable dt = (DataTable)ViewState["PendingPickups"];
                dt_table = dt;

                GridBurial.DataSource = PendingDS;
                GridBurial.DataBind();
                _gv = GridBurial;

                if (GridSelected.Rows[0].Cells[0].Text == "No Records Found")
                {
                    DataTable rightdt = dt.Clone();
                    ViewState["SelectedPickups"] = rightdt;
                }


            }
            else
            {

                DataTable dTable = CreateDataTable();
                GridBurial.DataSource = dTable;
                GridBurial.DataBind();

                ViewState["PendingPickups"] = "";
                int columncount = GridBurial.Rows[0].Cells.Count;
                GridBurial.Rows[0].Cells.Clear();
                GridBurial.Rows[0].Cells.Add(new TableCell());
                GridBurial.Rows[0].Cells[0].ColumnSpan = columncount;
                GridBurial.Rows[0].Cells[0].Text = "No Records Found";



            }
            objCDP = null;

        }
        else
        {
            LBL_BURIAL.Visible = true;
            LBL_CIT.Visible = false;
            objCDP = new CDPService();
            DataSet PendingDS = objCDP.GetPendingPickups_Burial(_RunDate, _RunDate, _branchid, ddlbilltocust.SelectedValue + "", ddlcust.SelectedValue + "");
            if (PendingDS.Tables[0].Rows.Count > 0)
            {
                ViewState["PendingPickups"] = PendingDS.Tables[0];

                DataTable dt = (DataTable)ViewState["PendingPickups"];
                dt_table = dt;

                GridBurial.DataSource = PendingDS;
                GridBurial.DataBind();
                _gv = GridBurial;

                if (GridSelected.Rows[0].Cells[0].Text == "No Records Found")
                {
                    DataTable rightdt = dt.Clone();
                    ViewState["SelectedPickups"] = rightdt;
                }


            }
            else
            {

                DataTable dTable = CreateDataTable();
                GridBurial.DataSource = dTable;
                GridBurial.DataBind();

                ViewState["PendingPickups"] = "";
                int columncount = GridBurial.Rows[0].Cells.Count;
                GridBurial.Rows[0].Cells.Clear();
                GridBurial.Rows[0].Cells.Add(new TableCell());
                GridBurial.Rows[0].Cells[0].ColumnSpan = columncount;
                GridBurial.Rows[0].Cells[0].Text = "No Records Found";



            }
            objCDP = null;
        }
        ModalPopupPendingPickups.Show();
    }
    protected void ddlbilltocust_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillDdlBranchCustomerName(Convert.ToInt32(ddlBranch.SelectedValue), Convert.ToInt32(ddlbilltocust.SelectedValue));
        ModalPopupPendingPickups.Show();
    }
    protected void btnDiscrSearch_Click(object sender, EventArgs e)
    {
        if (DiscrFromDate.Text == "" || DiscrTodate.Text == "")
        {
            ScriptManager.RegisterStartupScript(Page, GetType(), "alert", "alert('Please Enter Date');", true);
        }

        else
        {
            DateTime frmdate, todate;
            if (DateTime.TryParseExact(DiscrFromDate.Text, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out frmdate) && DateTime.TryParseExact(DiscrTodate.Text, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out todate))
            {

                objCDP = new CDPService();
                DataSet discr_ds = objCDP.PendingDiscrepancy_Burial(Convert.ToDateTime(objCommon.GetUSFormatDate(DiscrFromDate.Text)), Convert.ToDateTime(objCommon.GetUSFormatDate(DiscrTodate.Text)), Convert.ToInt32(ddldiscrbranch.SelectedValue + ""));
                if (discr_ds.Tables[0].Rows.Count > 0)
                {
                    ViewState["DiscrPendingPickups"] = discr_ds.Tables[0];

                    DataTable dt = (DataTable)ViewState["DiscrPendingPickups"];
                    dt_table = dt;

                    gridDiscrPickups.DataSource = discr_ds;
                    gridDiscrPickups.DataBind();
                    //  _gv = GridBurial;

                    if (gridDiscrSelected.Rows[0].Cells[0].Text == "No Records Found")
                    {
                        DataTable rightdt = dt.Clone();
                        ViewState["DiscrSelectedPickups"] = rightdt;
                    }


                }
                else
                {

                    DataTable dTable = CreateDiscrDataTable();
                    gridDiscrPickups.DataSource = dTable;
                    gridDiscrPickups.DataBind();

                    ViewState["DiscrPendingPickups"] = "";
                    int columncount = gridDiscrPickups.Rows[0].Cells.Count;
                    gridDiscrPickups.Rows[0].Cells.Clear();
                    gridDiscrPickups.Rows[0].Cells.Add(new TableCell());
                    gridDiscrPickups.Rows[0].Cells[0].ColumnSpan = columncount;
                    gridDiscrPickups.Rows[0].Cells[0].Text = "No Records Found";



                }

                if (gridDiscrSelected.Rows[0].Cells[0].Text == "No Records Found")
                {
                    int columncount = gridDiscrSelected.Rows[0].Cells.Count;
                    gridDiscrSelected.Rows[0].Cells.Clear();
                    gridDiscrSelected.Rows[0].Cells.Add(new TableCell());
                    gridDiscrSelected.Rows[0].Cells[0].ColumnSpan = columncount;
                    gridDiscrSelected.Rows[0].Cells[0].Text = "No Records Found";

                }
                if (GridDiscrEntered.Rows[0].Cells[0].Text == "No Records Found")
                {
                    int columncount = GridDiscrEntered.Rows[0].Cells.Count;
                    GridDiscrEntered.Rows[0].Cells.Clear();
                    GridDiscrEntered.Rows[0].Cells.Add(new TableCell());
                    GridDiscrEntered.Rows[0].Cells[0].ColumnSpan = columncount;
                    GridDiscrEntered.Rows[0].Cells[0].Text = "No Records Found";

                }
                objCDP = null;
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, GetType(), "alert", "alert('Please Enter Date in dd/MM/yyyy format');", true);
            }
        }
        ModalpopupDiscrPickups.Show();
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {

        if (rdbBurial_CIT.SelectedValue == "B")
        {
            DateTime frmdate, todate;
            if (ddlBranch.SelectedValue == "" || ddlBranch.SelectedValue + "" == "0")
            {
                ScriptManager.RegisterStartupScript(Page, GetType(), "alert", "alert('Please Select Branch');", true);
            }
            else if (ddlbilltocust.SelectedValue == "" || ddlbilltocust.SelectedValue + "" == "0")
            {
                ScriptManager.RegisterStartupScript(Page, GetType(), "alert", "alert('Please Select Billing Customer');", true);
            }
            else if (txtfromdatepopup.Text == "" || txtTodatepopup.Text == "")
            {
                ScriptManager.RegisterStartupScript(Page, GetType(), "alert", "alert('Please Enter Date');", true);
            }

            else
            {
                if (DateTime.TryParseExact(txtfromdatepopup.Text, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out frmdate) && DateTime.TryParseExact(txtTodatepopup.Text, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out todate))
                {
                    objCDP = new CDPService();
                    DataSet PendingDS = objCDP.GetPendingPickups_Burial(Convert.ToDateTime(objCommon.GetUSFormatDate(txtfromdatepopup.Text)), Convert.ToDateTime(objCommon.GetUSFormatDate(txtTodatepopup.Text)), Convert.ToInt32(ddlBranch.SelectedValue), ddlbilltocust.SelectedValue + "", ddlcust.SelectedValue + "");
                    if (PendingDS.Tables[0].Rows.Count > 0)
                    {
                        ViewState["PendingPickups"] = PendingDS.Tables[0];

                        DataTable dt = (DataTable)ViewState["PendingPickups"];
                        dt_table = dt;

                        GridBurial.DataSource = PendingDS;
                        GridBurial.DataBind();
                        _gv = GridBurial;

                        if (GridSelected.Rows[0].Cells[0].Text == "No Records Found")
                        {
                            DataTable rightdt = dt.Clone();
                            ViewState["SelectedPickups"] = rightdt;
                        }


                    }
                    else
                    {

                        DataTable dTable = CreateDataTable();
                        GridBurial.DataSource = dTable;
                        GridBurial.DataBind();

                        ViewState["PendingPickups"] = "";
                        int columncount = GridBurial.Rows[0].Cells.Count;
                        GridBurial.Rows[0].Cells.Clear();
                        GridBurial.Rows[0].Cells.Add(new TableCell());
                        GridBurial.Rows[0].Cells[0].ColumnSpan = columncount;
                        GridBurial.Rows[0].Cells[0].Text = "No Records Found";



                    }
                    objCDP = null;
                }
                else
                {
                    ScriptManager.RegisterStartupScript(Page, GetType(), "alert", "alert('Please Enter Date in dd/MM/yyyy format');", true);
                }
            }

        }
        else
        {
            DateTime frmdate, todate;
            if (ddlBranch.SelectedValue == "" || ddlBranch.SelectedValue + "" == "0")
            {
                ScriptManager.RegisterStartupScript(Page, GetType(), "alert", "alert('Please Select Branch');", true);
            }
            else if (ddlbilltocust.SelectedValue == "" || ddlbilltocust.SelectedValue + "" == "0")
            {
                ScriptManager.RegisterStartupScript(Page, GetType(), "alert", "alert('Please Select Billing Customer');", true);
            }
            else if (txtfromdatepopup.Text == "" || txtTodatepopup.Text == "")
            {
                ScriptManager.RegisterStartupScript(Page, GetType(), "alert", "alert('Please Enter Date');", true);
            }

            else
            {
                if (DateTime.TryParseExact(txtfromdatepopup.Text, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out frmdate) && DateTime.TryParseExact(txtTodatepopup.Text, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out todate))
                {
                    objCDP = new CDPService();
                    DataSet PendingDS = objCDP.GetPendingPickups_CIT(Convert.ToDateTime(objCommon.GetUSFormatDate(txtfromdatepopup.Text)), Convert.ToDateTime(objCommon.GetUSFormatDate(txtTodatepopup.Text)), Convert.ToInt32(ddlBranch.SelectedValue), ddlbilltocust.SelectedValue + "", ddlcust.SelectedValue + "");
                    if (PendingDS.Tables[0].Rows.Count > 0)
                    {
                        ViewState["PendingPickups"] = PendingDS.Tables[0];

                        DataTable dt = (DataTable)ViewState["PendingPickups"];
                        dt_table = dt;

                        GridBurial.DataSource = PendingDS;
                        GridBurial.DataBind();
                        _gv = GridBurial;

                        if (GridSelected.Rows[0].Cells[0].Text == "No Records Found")
                        {
                            DataTable rightdt = dt.Clone();
                            ViewState["SelectedPickups"] = rightdt;
                        }


                    }
                    else
                    {

                        DataTable dTable = CreateDataTable();
                        GridBurial.DataSource = dTable;
                        GridBurial.DataBind();

                        ViewState["PendingPickups"] = "";
                        int columncount = GridBurial.Rows[0].Cells.Count;
                        GridBurial.Rows[0].Cells.Clear();
                        GridBurial.Rows[0].Cells.Add(new TableCell());
                        GridBurial.Rows[0].Cells[0].ColumnSpan = columncount;
                        GridBurial.Rows[0].Cells[0].Text = "No Records Found";



                    }
                    objCDP = null;
                }
                else
                {
                    ScriptManager.RegisterStartupScript(Page, GetType(), "alert", "alert('Please Enter Date in dd/MM/yyyy format');", true);
                }
            }


        }
        ModalPopupPendingPickups.Show();

    }
    protected void btnPendingPickups_Click(object sender, EventArgs e)
    {
        Selectted_tot_amount_phy = 0;
        tot_amount_phy = 0;
        if (_CDPID == "")
        {
            rdbBurial_CIT.SelectedIndex = 0;
            rdbBurial_CIT.SelectedValue = "B";
            ViewState["PendingPickups"] = "";
            ViewState["SelectedPickups"] = "";
            objCDP = new CDPService();
            DataSet PendingDS = objCDP.GetPendingPickups_Burial(_RunDate, _RunDate, _branchid, ddlbilltocust.SelectedValue + "", ddlcust.SelectedValue + "");
            txtBranch.Text = _branchname;
            txtStopName.Text = _Stopname;
            txtStopDesc.Text = _StopDesc;
            txtfromdatepopup.Text = Convert.ToDateTime(_RunDate).ToString("dd/MM/yyyy");
            txtTodatepopup.Text = Convert.ToDateTime(_RunDate).ToString("dd/MM/yyyy");
            if (string.IsNullOrEmpty(Session["branchids"] + ""))
            {
                Session["branchids"] = "1,41,3,66,7,8,9,4,5,10,11,77,9,11,15,45,56,76,23";
                branchids = Session["branchids"] + "";
            }
            else
            {
                branchids = Session["branchids"] + "";
            }

            FillBranch(branchids);
            FillDdlBillCustomer();
            if (PendingDS.Tables[0].Rows.Count > 0)
            {
                ViewState["PendingPickups"] = PendingDS.Tables[0];

                DataTable dt = (DataTable)ViewState["PendingPickups"];
                dt_table = dt;

                GridBurial.DataSource = PendingDS;
                GridBurial.DataBind();
                _gv = GridBurial;


                DataTable dTable1 = CreateDataTable();
                GridSelected.DataSource = dTable1;
                GridSelected.DataBind();


                int columncount1 = GridSelected.Rows[0].Cells.Count;
                GridSelected.Rows[0].Cells.Clear();
                GridSelected.Rows[0].Cells.Add(new TableCell());
                GridSelected.Rows[0].Cells[0].ColumnSpan = columncount1;
                GridSelected.Rows[0].Cells[0].Text = "No Records Found";

                if (GridSelected.Rows[0].Cells[0].Text == "No Records Found")
                {
                    DataTable rightdt = dt.Clone();
                    ViewState["SelectedPickups"] = rightdt;
                }


            }
            else
            {

                DataTable dTable = CreateDataTable();
                GridBurial.DataSource = dTable;
                GridBurial.DataBind();

                ViewState["PendingPickups"] = "";
                int columncount = GridBurial.Rows[0].Cells.Count;
                GridBurial.Rows[0].Cells.Clear();
                GridBurial.Rows[0].Cells.Add(new TableCell());
                GridBurial.Rows[0].Cells[0].ColumnSpan = columncount;
                GridBurial.Rows[0].Cells[0].Text = "No Records Found";

                DataTable dTable1 = CreateDataTable();
                GridSelected.DataSource = dTable1;
                GridSelected.DataBind();


                int columncount1 = GridSelected.Rows[0].Cells.Count;
                GridSelected.Rows[0].Cells.Clear();
                GridSelected.Rows[0].Cells.Add(new TableCell());
                GridSelected.Rows[0].Cells[0].ColumnSpan = columncount1;
                GridSelected.Rows[0].Cells[0].Text = "No Records Found";




            }
            DataTable dTable2 = CreateDataTable();
            GrdBurialSelected.DataSource = dTable2;
            GrdBurialSelected.DataBind();

            int columncount2 = GrdBurialSelected.Rows[0].Cells.Count;
            GrdBurialSelected.Rows[0].Cells.Clear();
            GrdBurialSelected.Rows[0].Cells.Add(new TableCell());
            GrdBurialSelected.Rows[0].Cells[0].ColumnSpan = columncount2;
            GrdBurialSelected.Rows[0].Cells[0].Text = "No Records Found";
            ModalPopupPendingPickups.Show();
        }
        else
        {
            rdbBurial_CIT.SelectedIndex = 0;
            rdbBurial_CIT.SelectedValue = "B";
            ViewState["PendingPickups"] = "";
            ViewState["SelectedPickups"] = "";
            objCDP = new CDPService();
            DataSet PendingDS = objCDP.GetPendingPickups_Burial(_RunDate, _RunDate, _branchid, ddlbilltocust.SelectedValue + "", ddlcust.SelectedValue + "");
            txtBranch.Text = _branchname;
            txtStopName.Text = _Stopname;
            txtStopDesc.Text = _StopDesc;
            txtfromdatepopup.Text = Convert.ToDateTime(_RunDate).ToString("dd/MM/yyyy");
            txtTodatepopup.Text = Convert.ToDateTime(_RunDate).ToString("dd/MM/yyyy");
            if (string.IsNullOrEmpty(Session["branchids"] + ""))
            {
                Session["branchids"] = "1,41,3,66,7,8,9,4,5,10,11,77,9,11,15,45,56,76,23";
                branchids = Session["branchids"] + "";
            }
            else
            {
                branchids = Session["branchids"] + "";
            }

            FillBranch(branchids);
            FillDdlBillCustomer();
            if (PendingDS.Tables[0].Rows.Count > 0)
            {
                ViewState["PendingPickups"] = PendingDS.Tables[0];

                DataTable dt = (DataTable)ViewState["PendingPickups"];
                dt_table = dt;

                GridBurial.DataSource = PendingDS;
                GridBurial.DataBind();
                _gv = GridBurial;


                DataTable dTable1 = CreateDataTable();
                GridSelected.DataSource = dTable1;
                GridSelected.DataBind();


                int columncount1 = GridSelected.Rows[0].Cells.Count;
                GridSelected.Rows[0].Cells.Clear();
                GridSelected.Rows[0].Cells.Add(new TableCell());
                GridSelected.Rows[0].Cells[0].ColumnSpan = columncount1;
                GridSelected.Rows[0].Cells[0].Text = "No Records Found";

                if (GridSelected.Rows[0].Cells[0].Text == "No Records Found")
                {
                    DataTable rightdt = dt.Clone();
                    ViewState["SelectedPickups"] = rightdt;
                }


            }
            else
            {

                DataTable dTable = CreateDataTable();
                GridBurial.DataSource = dTable;
                GridBurial.DataBind();

                ViewState["PendingPickups"] = "";
                int columncount = GridBurial.Rows[0].Cells.Count;
                GridBurial.Rows[0].Cells.Clear();
                GridBurial.Rows[0].Cells.Add(new TableCell());
                GridBurial.Rows[0].Cells[0].ColumnSpan = columncount;
                GridBurial.Rows[0].Cells[0].Text = "No Records Found";

                DataTable dTable1 = CreateDataTable();
                GridSelected.DataSource = dTable1;
                GridSelected.DataBind();


                int columncount1 = GridSelected.Rows[0].Cells.Count;
                GridSelected.Rows[0].Cells.Clear();
                GridSelected.Rows[0].Cells.Add(new TableCell());
                GridSelected.Rows[0].Cells[0].ColumnSpan = columncount1;
                GridSelected.Rows[0].Cells[0].Text = "No Records Found";




            }

            if (_CDPID.ToString() != "00000000-0000-0000-0000-000000000000")
            {
                if (objCDP != null)
                {

                }
                else
                {
                    objCDP = new CDPService();
                }

                DataSet selectedDS = objCDP.GetSelectedPickups_Burial(_CDPID + "");
                if (selectedDS.Tables[0].Rows.Count > 0)
                {
                    ViewState["BurialSelectedPickups"] = selectedDS.Tables[0];


                    GrdBurialSelected.DataSource = selectedDS;
                    GrdBurialSelected.DataBind();

                    DataTable burial_dt = (DataTable)ViewState["BurialSelectedPickups"];

                    Selectted_tot_amount_phy = 0;
                    for (int i = 0; i < burial_dt.Rows.Count; i++)
                    {
                        Selectted_tot_amount_phy = Selectted_tot_amount_phy + Convert.ToInt64(burial_dt.Rows[i]["Pickupamount_Actual"]);
                    }
                    txtTotPhyAmount.Text = tot_amount_phy + Selectted_tot_amount_phy + "";



                }
                else
                {
                    DataTable dTable = CreateDataTable();
                    GrdBurialSelected.DataSource = dTable;
                    GrdBurialSelected.DataBind();

                    int columncount1 = GrdBurialSelected.Rows[0].Cells.Count;
                    GrdBurialSelected.Rows[0].Cells.Clear();
                    GrdBurialSelected.Rows[0].Cells.Add(new TableCell());
                    GrdBurialSelected.Rows[0].Cells[0].ColumnSpan = columncount1;
                    GrdBurialSelected.Rows[0].Cells[0].Text = "No Records Found";
                }
            }
            ModalPopupPendingPickups.Show();
        }

    }
    protected void GrdBurialSelected_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            CheckBox chk = (e.Row.FindControl("CheckRowBurSelected") as CheckBox);
            Label lbl = (e.Row.FindControl("lbl_isCheck") as Label);

        }

    }
    protected void btnLeftDiscr_Click(object sender, EventArgs e)
    {

        if (ViewState["DiscrPendingPickups"] != "" || ViewState["DiscrSelectedPickups"] != "")
        {
            DataTable dtRight = (DataTable)ViewState["DiscrSelectedPickups"];
            DataTable dtleft;
            if (ViewState["DiscrPendingPickups"].ToString() != "")
            {
                dtleft = (DataTable)ViewState["DiscrPendingPickups"];
            }
            else
            {
                dtleft = dtRight.Clone();
            }
            int tmp = 0;
            DataRow dr;
            foreach (GridViewRow Righttrows in gridDiscrSelected.Rows)
            {
                CheckBox chk = (Righttrows.FindControl("CheckRowSelected_Dis") as CheckBox);

                if (chk != null && chk.Checked)
                {
                    dr = dtleft.NewRow();
                    dr[0] = (Righttrows.FindControl("lbl_depositDiscrmappingid") as Label).Text;
                    dr[1] = (Righttrows.FindControl("lbl_TOTAL_dISCREPANCY") as Label).Text;
                    dr[2] = (Righttrows.FindControl("lbl_cdpdisid") as Label).Text;
                    dr[3] = (Righttrows.FindControl("lbl_cdpid") as Label).Text;
                    dr[4] = (Righttrows.FindControl("lbl_stopname") as Label).Text;
                    dr[5] = Convert.ToDateTime(DateTime.ParseExact((Righttrows.FindControl("lbl_pickupdate") as Label).Text, "dd/MM/yyyy", null));
                    dr[6] = (Righttrows.FindControl("lbl_Remaining_Amt") as Label).Text;
                    dr[7] = (Righttrows.FindControl("lbl_THOUSAND") as Label).Text;
                    dr[8] = (Righttrows.FindControl("lbl_FIVEHUNDRED") as Label).Text;
                    dr[9] = (Righttrows.FindControl("lbl_HUNDRED") as Label).Text;
                    dr[10] = (Righttrows.FindControl("lbl_FIFTY") as Label).Text;
                    dr[11] = (Righttrows.FindControl("lbl_TWENTY") as Label).Text;
                    dr[12] = (Righttrows.FindControl("lbl_TEN") as Label).Text;
                    dr[13] = (Righttrows.FindControl("lbl_FIVE") as Label).Text;
                    dr[14] = (Righttrows.FindControl("lbl_TWO") as Label).Text;
                    dr[15] = (Righttrows.FindControl("lbl_ONE") as Label).Text;
                    dtleft.Rows.InsertAt(dr, tmp);

                    dtRight.Rows.RemoveAt(Righttrows.DataItemIndex - tmp);
                    tmp++;
                }
            }
            if (dtleft.Rows.Count == 0)
            {
                DataTable dTable = CreateDiscrDataTable();
                gridDiscrPickups.DataSource = dTable;
                gridDiscrPickups.DataBind();
                int columncount = gridDiscrPickups.Rows[0].Cells.Count;
                gridDiscrPickups.Rows[0].Cells.Clear();
                gridDiscrPickups.Rows[0].Cells.Add(new TableCell());
                gridDiscrPickups.Rows[0].Cells[0].ColumnSpan = columncount;
                gridDiscrPickups.Rows[0].Cells[0].Text = "No Records Found";
            }
            else
            {
                gridDiscrPickups.DataSource = dtleft;
                gridDiscrPickups.DataBind();

            }

            if (dtRight.Rows.Count == 0)
            {
                DataTable dTable = CreateDiscrDataTable();
                gridDiscrSelected.DataSource = dTable;
                gridDiscrSelected.DataBind();
                int columncount = gridDiscrSelected.Rows[0].Cells.Count;
                gridDiscrSelected.Rows[0].Cells.Clear();
                gridDiscrSelected.Rows[0].Cells.Add(new TableCell());
                gridDiscrSelected.Rows[0].Cells[0].ColumnSpan = columncount;
                gridDiscrSelected.Rows[0].Cells[0].Text = "No Records Found";
            }
            else
            {
                gridDiscrSelected.DataSource = dtRight;
                gridDiscrSelected.DataBind();
            }

            ViewState.Add("DiscrPendingPickups", dtleft);
            ViewState.Add("DiscrSelectedPickups", dtRight);
            tot_amount_phy_discr = 0;
            for (int i = 0; i < dtRight.Rows.Count; i++)
            {
                tot_amount_phy_discr = tot_amount_phy_discr + (Convert.ToInt64(dtRight.Rows[i]["N100"]) * 1000 + Convert.ToInt64(dtRight.Rows[i]["N500"]) * 500 + Convert.ToInt64(dtRight.Rows[i]["N100"]) * 100 + Convert.ToInt64(dtRight.Rows[i]["N50"]) * 50 + Convert.ToInt64(dtRight.Rows[i]["N20"]) * 20 + Convert.ToInt64(dtRight.Rows[i]["N10"]) * 10 + Convert.ToInt64(dtRight.Rows[i]["N5"]) * 5 + Convert.ToInt64(dtRight.Rows[i]["N2"]) * 2 + Convert.ToInt64(dtRight.Rows[i]["N1"]) * 1);
            }
            Total_Amount_Discr.Text = Selectted_tot_amount_phy_discr + tot_amount_phy_discr + "";
        }

        ModalpopupDiscrPickups.Show();
    }
    protected void btnLeft_Click(object sender, EventArgs e)
    {
        if (ViewState["PendingPickups"] != "" || ViewState["SelectedPickups"] != "")
        {
            DataTable dtRight = (DataTable)ViewState["SelectedPickups"];
            DataTable dtleft;
            if (ViewState["PendingPickups"].ToString() != "")
            {
                dtleft = (DataTable)ViewState["PendingPickups"];
            }
            else
            {
                dtleft = dtRight.Clone();
            }
            int tmp = 0;
            DataRow dr;
            foreach (GridViewRow Righttrows in GridSelected.Rows)
            {
                CheckBox chk = (Righttrows.FindControl("CheckRowSelected") as CheckBox);

                if (chk != null && chk.Checked)
                {
                    dr = dtleft.NewRow();
                    dr[0] = (Righttrows.FindControl("lblcdpid") as Label).Text;
                    dr[1] = (Righttrows.FindControl("lbldailyrunstopid") as Label).Text;
                    dr[2] = Convert.ToDateTime(DateTime.ParseExact((Righttrows.FindControl("lbl_rundate") as Label).Text, "dd/MM/yyyy", null));
                    dr[3] = (Righttrows.FindControl("lbl_servicetype") as Label).Text;
                    dr[4] = (Righttrows.FindControl("lblstopname") as Label).Text;
                    dr[5] = (Righttrows.FindControl("lbl_routeno") as Label).Text;
                    dr[6] = (Righttrows.FindControl("lbl_billtocust") as Label).Text;
                    dr[7] = (Righttrows.FindControl("lblCustomername") as Label).Text;
                    dr[8] = (Righttrows.FindControl("lbl_pickupamount_depslip") as Label).Text;
                    dr[9] = (Righttrows.FindControl("lbl_pickupamount_actual") as Label).Text;
                    dr[10] = (Righttrows.FindControl("lbl_note_1000") as Label).Text;
                    dr[11] = (Righttrows.FindControl("lbl_note_500") as Label).Text;
                    dr[12] = (Righttrows.FindControl("lbl_note_100") as Label).Text;
                    dr[13] = (Righttrows.FindControl("lbl_note_50") as Label).Text;
                    dr[14] = (Righttrows.FindControl("lbl_note_20") as Label).Text;
                    dr[15] = (Righttrows.FindControl("lbl_note_10") as Label).Text;
                    dr[16] = (Righttrows.FindControl("lbl_note_5") as Label).Text;
                    dr[17] = (Righttrows.FindControl("lbl_note_2") as Label).Text;
                    dr[18] = (Righttrows.FindControl("lbl_note_1") as Label).Text;
                    dr[19] = (Righttrows.FindControl("lbl_coin_5") as Label).Text;
                    dr[20] = (Righttrows.FindControl("lbl_coin_2") as Label).Text;
                    dr[21] = (Righttrows.FindControl("lbl_coin_1") as Label).Text;
                    dr[22] = (Righttrows.FindControl("lbl_coin_050") as Label).Text;
                    dr[23] = (Righttrows.FindControl("lbl_coin_025") as Label).Text;
                    dr[24] = (Righttrows.FindControl("lbl_coin_010") as Label).Text;
                    dr[25] = (Righttrows.FindControl("lbl_coin_005") as Label).Text;
                    dr[26] = (Righttrows.FindControl("lbl_coin_001") as Label).Text;
                    dr[27] = (Righttrows.FindControl("lbl_coin_020") as Label).Text;

                    dr[28] = (Righttrows.FindControl("lbl_coin_10") as Label).Text;
                    dr[29] = (Righttrows.FindControl("lbl_isCheck") as Label).Text;
                    dr[30] = (Righttrows.FindControl("lbl_depositcdpid") as Label).Text;
                    dr[31] = (Righttrows.FindControl("lbl_depslipno") as Label).Text;
                    dr[32] = (Righttrows.FindControl("lbl_stoptypename") as Label).Text;
                    dtleft.Rows.InsertAt(dr, tmp);

                    dtRight.Rows.RemoveAt(Righttrows.DataItemIndex - tmp);
                    tmp++;
                }
            }
            if (dtleft.Rows.Count == 0)
            {
                DataTable dTable = CreateDataTable();
                GridBurial.DataSource = dTable;
                GridBurial.DataBind();
                int columncount = GridBurial.Rows[0].Cells.Count;
                GridBurial.Rows[0].Cells.Clear();
                GridBurial.Rows[0].Cells.Add(new TableCell());
                GridBurial.Rows[0].Cells[0].ColumnSpan = columncount;
                GridBurial.Rows[0].Cells[0].Text = "No Records Found";
            }
            else
            {
                GridBurial.DataSource = dtleft;
                GridBurial.DataBind();

            }

            if (dtRight.Rows.Count == 0)
            {
                DataTable dTable = CreateDataTable();
                GridSelected.DataSource = dTable;
                GridSelected.DataBind();
                int columncount = GridSelected.Rows[0].Cells.Count;
                GridSelected.Rows[0].Cells.Clear();
                GridSelected.Rows[0].Cells.Add(new TableCell());
                GridSelected.Rows[0].Cells[0].ColumnSpan = columncount;
                GridSelected.Rows[0].Cells[0].Text = "No Records Found";
            }
            else
            {
                GridSelected.DataSource = dtRight;
                GridSelected.DataBind();
            }

            ViewState.Add("PendingPickups", dtleft);
            ViewState.Add("SelectedPickups", dtRight);
            tot_amount_phy = 0;
            for (int i = 0; i < dtRight.Rows.Count; i++)
            {
                tot_amount_phy = tot_amount_phy + Convert.ToInt64(dtRight.Rows[i]["Pickupamount_Actual"]);
            }
            txtTotPhyAmount.Text = Selectted_tot_amount_phy + tot_amount_phy + "";
        }

        ModalPopupPendingPickups.Show();
        // ScriptManager.RegisterStartupScript(this, GetType(), "alert", "CheckGridBurial();CheckGridSelected();", true);
    }
    protected void btnLeft_S_Click(object sender, EventArgs e)
    {
        ModalPopupPendingPickups.Show();
    }
    protected void btnRightDiscr_Click(object sender, EventArgs e)
    {
        if (ViewState["DiscrPendingPickups"] != "" && ViewState["DiscrSelectedPickups"] != "")
        {
            DataTable dtleft = (DataTable)ViewState["DiscrPendingPickups"];
            DataTable dtRight = (DataTable)ViewState["DiscrSelectedPickups"];
            int tmp = 0;
            DataRow dr;

            foreach (GridViewRow leftrows in gridDiscrPickups.Rows)
            {
                CheckBox chk = (leftrows.FindControl("CheckRowDiscr") as CheckBox);

                if (chk != null && chk.Checked)
                {
                    dr = dtRight.NewRow();
                    dr[0] = (leftrows.FindControl("lbl_depositDiscrmappingid") as Label).Text;
                    dr[1] = (leftrows.FindControl("lbl_TOTAL_dISCREPANCY") as Label).Text;
                    dr[2] = (leftrows.FindControl("lbl_cdpdisid") as Label).Text;
                    dr[3] = (leftrows.FindControl("lbl_cdpid") as Label).Text;
                    dr[4] = (leftrows.FindControl("lbl_stopname") as Label).Text;
                    dr[5] = Convert.ToDateTime(DateTime.ParseExact((leftrows.FindControl("lbl_pickupdate") as Label).Text, "dd/MM/yyyy", null));

                    dr[6] = (leftrows.FindControl("lbl_Remaining_Amt") as Label).Text;
                    dr[7] = (leftrows.FindControl("txt_THOUSAND") as TextBox).Text;
                    dr[8] = (leftrows.FindControl("txt_FIVEHUNDRED") as TextBox).Text;
                    dr[9] = (leftrows.FindControl("txt_HUNDRED") as TextBox).Text;
                    dr[10] = (leftrows.FindControl("txt_FIFTY") as TextBox).Text;
                    dr[11] = (leftrows.FindControl("txt_TWENTY") as TextBox).Text;
                    dr[12] = (leftrows.FindControl("txt_TEN") as TextBox).Text;
                    dr[13] = (leftrows.FindControl("txt_FIVE") as TextBox).Text;
                    dr[14] = (leftrows.FindControl("txt_TWO") as TextBox).Text;
                    dr[15] = (leftrows.FindControl("txt_ONE") as TextBox).Text;

                    dtRight.Rows.InsertAt(dr, tmp);

                    dtleft.Rows.RemoveAt(leftrows.DataItemIndex - tmp);
                    tmp++;
                }
            }
            if (dtRight.Rows.Count == 0)
            {
                DataTable dTable = CreateDiscrDataTable();
                gridDiscrSelected.DataSource = dTable;
                gridDiscrSelected.DataBind();
                int columncount = gridDiscrSelected.Rows[0].Cells.Count;
                gridDiscrSelected.Rows[0].Cells.Clear();
                gridDiscrSelected.Rows[0].Cells.Add(new TableCell());
                gridDiscrSelected.Rows[0].Cells[0].ColumnSpan = columncount;
                gridDiscrSelected.Rows[0].Cells[0].Text = "No Records Found";
            }
            else
            {
                gridDiscrSelected.DataSource = dtRight;
                gridDiscrSelected.DataBind();
            }

            if (dtleft.Rows.Count == 0)
            {
                DataTable dTable = CreateDiscrDataTable();
                gridDiscrPickups.DataSource = dTable;
                gridDiscrPickups.DataBind();
                int columncount = gridDiscrPickups.Rows[0].Cells.Count;
                gridDiscrPickups.Rows[0].Cells.Clear();
                gridDiscrPickups.Rows[0].Cells.Add(new TableCell());
                gridDiscrPickups.Rows[0].Cells[0].ColumnSpan = columncount;
                gridDiscrPickups.Rows[0].Cells[0].Text = "No Records Found";
            }
            else
            {
                gridDiscrPickups.DataSource = dtleft;
                gridDiscrPickups.DataBind();
            }

            ViewState.Add("DiscrPendingPickups", dtleft);
            ViewState.Add("DiscrSelectedPickups", dtRight);

            tot_amount_phy_discr = 0;
            for (int i = 0; i < dtRight.Rows.Count; i++)
            {
                tot_amount_phy_discr = tot_amount_phy_discr + (Convert.ToInt64(dtRight.Rows[i]["N1000"]) * 1000 + Convert.ToInt64(dtRight.Rows[i]["N500"]) * 500 + Convert.ToInt64(dtRight.Rows[i]["N100"]) * 100 + Convert.ToInt64(dtRight.Rows[i]["N50"]) * 50 + Convert.ToInt64(dtRight.Rows[i]["N20"]) * 20 + Convert.ToInt64(dtRight.Rows[i]["N10"]) * 10 + Convert.ToInt64(dtRight.Rows[i]["N5"]) * 5 + Convert.ToInt64(dtRight.Rows[i]["N2"]) * 2 + Convert.ToInt64(dtRight.Rows[i]["N1"]) * 1);
            }
            Total_Amount_Discr.Text = Selectted_tot_amount_phy_discr + tot_amount_phy_discr + "";
        }


        ModalpopupDiscrPickups.Show();
    }
    protected void btnRight_Click(object sender, EventArgs e)
    {
        if (ViewState["PendingPickups"] != "" && ViewState["SelectedPickups"] != "")
        {
            DataTable dtleft = (DataTable)ViewState["PendingPickups"];
            DataTable dtRight = (DataTable)ViewState["SelectedPickups"];
            int tmp = 0;
            DataRow dr;

            foreach (GridViewRow leftrows in GridBurial.Rows)
            {
                CheckBox chk = (leftrows.FindControl("CheckRow") as CheckBox);

                if (chk != null && chk.Checked)
                {
                    dr = dtRight.NewRow();
                    dr[0] = (leftrows.FindControl("lblcdpid") as Label).Text;
                    dr[1] = (leftrows.FindControl("lbldailyrunstopid") as Label).Text;
                    dr[2] = Convert.ToDateTime(DateTime.ParseExact((leftrows.FindControl("lbl_rundate") as Label).Text, "dd/MM/yyyy", null));
                    dr[3] = (leftrows.FindControl("lbl_servicetype") as Label).Text;
                    dr[4] = (leftrows.FindControl("lblstopname") as Label).Text;
                    dr[5] = (leftrows.FindControl("lbl_routeno") as Label).Text;
                    dr[6] = (leftrows.FindControl("lbl_billtocust") as Label).Text;
                    dr[7] = (leftrows.FindControl("lblCustomername") as Label).Text;
                    dr[8] = (leftrows.FindControl("lbl_pickupamount_depslip") as Label).Text;
                    dr[9] = (leftrows.FindControl("lbl_pickupamount_actual") as Label).Text;
                    dr[10] = (leftrows.FindControl("lbl_note_1000") as Label).Text;
                    dr[11] = (leftrows.FindControl("lbl_note_500") as Label).Text;
                    dr[12] = (leftrows.FindControl("lbl_note_100") as Label).Text;
                    dr[13] = (leftrows.FindControl("lbl_note_50") as Label).Text;
                    dr[14] = (leftrows.FindControl("lbl_note_20") as Label).Text;
                    dr[15] = (leftrows.FindControl("lbl_note_10") as Label).Text;
                    dr[16] = (leftrows.FindControl("lbl_note_5") as Label).Text;
                    dr[17] = (leftrows.FindControl("lbl_note_2") as Label).Text;
                    dr[18] = (leftrows.FindControl("lbl_note_1") as Label).Text;
                    dr[19] = (leftrows.FindControl("lbl_coin_5") as Label).Text;
                    dr[20] = (leftrows.FindControl("lbl_coin_2") as Label).Text;
                    dr[21] = (leftrows.FindControl("lbl_coin_1") as Label).Text;
                    dr[22] = (leftrows.FindControl("lbl_coin_050") as Label).Text;
                    dr[23] = (leftrows.FindControl("lbl_coin_025") as Label).Text;
                    dr[24] = (leftrows.FindControl("lbl_coin_010") as Label).Text;
                    dr[25] = (leftrows.FindControl("lbl_coin_005") as Label).Text;
                    dr[26] = (leftrows.FindControl("lbl_coin_001") as Label).Text;
                    dr[27] = (leftrows.FindControl("lbl_coin_020") as Label).Text;

                    dr[28] = (leftrows.FindControl("lbl_coin_10") as Label).Text;
                    dr[29] = (leftrows.FindControl("lbl_isCheck") as Label).Text;
                    dr[30] = (leftrows.FindControl("lbl_depositcdpid") as Label).Text;
                    dr[31] = (leftrows.FindControl("lbl_depslipno") as Label).Text;
                    dr[32] = (leftrows.FindControl("lbl_stoptypename") as Label).Text;
                    dtRight.Rows.InsertAt(dr, tmp);

                    dtleft.Rows.RemoveAt(leftrows.DataItemIndex - tmp);
                    tmp++;
                }
            }
            if (dtRight.Rows.Count == 0)
            {
                DataTable dTable = CreateDataTable();
                GridSelected.DataSource = dTable;
                GridSelected.DataBind();
                int columncount = GridSelected.Rows[0].Cells.Count;
                GridSelected.Rows[0].Cells.Clear();
                GridSelected.Rows[0].Cells.Add(new TableCell());
                GridSelected.Rows[0].Cells[0].ColumnSpan = columncount;
                GridSelected.Rows[0].Cells[0].Text = "No Records Found";
            }
            else
            {
                GridSelected.DataSource = dtRight;
                GridSelected.DataBind();
            }

            if (dtleft.Rows.Count == 0)
            {
                DataTable dTable = CreateDataTable();
                GridBurial.DataSource = dTable;
                GridBurial.DataBind();
                int columncount = GridBurial.Rows[0].Cells.Count;
                GridBurial.Rows[0].Cells.Clear();
                GridBurial.Rows[0].Cells.Add(new TableCell());
                GridBurial.Rows[0].Cells[0].ColumnSpan = columncount;
                GridBurial.Rows[0].Cells[0].Text = "No Records Found";
            }
            else
            {
                GridBurial.DataSource = dtleft;
                GridBurial.DataBind();
            }
            ViewState.Add("PendingPickups", dtleft);
            ViewState.Add("SelectedPickups", dtRight);
            tot_amount_phy = 0;
            for (int i = 0; i < dtRight.Rows.Count; i++)
            {
                tot_amount_phy = tot_amount_phy + Convert.ToInt64(dtRight.Rows[i]["Pickupamount_Actual"]);
            }
            txtTotPhyAmount.Text = Selectted_tot_amount_phy + tot_amount_phy + "";
        }


        ModalPopupPendingPickups.Show();

        //  FillRightGrid();
        // ScriptManager.RegisterStartupScript(this, GetType(), "alert", "CheckGridBurial();CheckGridSelected();", true);

    }

    protected void btnRight_S_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterClientScriptBlock(this, GetType(), "alert", "alert('edsd');", true);
        ModalPopupPendingPickups.Show();

    }
    private void SetValue(DataSet Dspickupdetails)
    {
        string ByDenoAmt = Dspickupdetails.Tables[0].Rows[0]["ByDenoAmt"].ToString();
        //(UserUPICKUPNB.FindControl("RDB_ByDenom_ByAmt") as RadioButtonList).Enabled = false;
        btnSIgnature.Visible = true;
        if (ByDenoAmt == "Amt")
        {
            RDB_ByDenom_ByAmt.SelectedIndex = 1;
            trSealNo.Visible = false;
            trSealNoData.Visible = false;
            TableDenomination.Visible = false;
            btnAddnewSeal.Visible = false;
            BtnUploadImage.Visible = false;

            btnSave_NB.Visible = false;
            BtnBurialSave.Visible = false;

            btnAddDiscr.Visible = false;
            btnAddNewDepositSlipNo.Visible = false;
            btnByAmt.Visible = true;

        }
        else
        {
            RDB_ByDenom_ByAmt.SelectedIndex = 0;
            RDB_ByDenom_ByAmt.Visible = false;
            trSealNo.Visible = true;
            trSealNoData.Visible = true;
            TableDenomination.Visible = true;
            btnAddnewSeal.Visible = true;
            BtnUploadImage.Visible = true;
            if (StopTypeID == 7)
            {
                btnSave_NB.Visible = false;
                BtnBurialSave.Visible = true;

            }
            else
            {
                btnSave_NB.Visible = true;
                BtnBurialSave.Visible = false;

            }
            //   (UserUPICKUPNB.FindControl("btnSave_NB") as Button).Visible = true;

            btnAddDiscr.Visible = true;
            btnAddNewDepositSlipNo.Visible = true;
            btnByAmt.Visible = false;

        }
        txtDepSlipNo_PickupNB.Text = Dspickupdetails.Tables[0].Rows[0]["depslipno"].ToString();
        txtScratchCardNo_Pickup.Text = Dspickupdetails.Tables[0].Rows[0]["scratchcardno"].ToString();
        Challan_SRno_PickupNB.Text = Dspickupdetails.Tables[0].Rows[0]["ChallanNumber"].ToString();
        txtUniqueCode_pickupNB.Text = Dspickupdetails.Tables[0].Rows[0]["UniqueCode"].ToString();
        txtRemarks_PickupNB.Text = Dspickupdetails.Tables[0].Rows[0]["remarks"].ToString();
        txtSealno_PickupNB.Text = Dspickupdetails.Tables[0].Rows[0]["sealno"].ToString();

        //  Control UserDeno = UserUPICKUPNB;

        decimal picupamount = Convert.ToDecimal(Dspickupdetails.Tables[0].Rows[0]["DetailPickupAmount"]);
        DepositTotalAmount.Text = picupamount.ToString("0.00");
        // note

        string txt1000R = txtThousandRupee.Text = Dspickupdetails.Tables[0].Rows[0]["Detail1000_Note"].ToString();
        string txt500R = txtFiveHundredRupee.Text = Dspickupdetails.Tables[0].Rows[0]["Detail500_Note"].ToString();
        string txt100R = txtHundredRupee.Text = Dspickupdetails.Tables[0].Rows[0]["Detail100_Note"].ToString();
        string txt50R = txtFiftyRupee.Text = Dspickupdetails.Tables[0].Rows[0]["Detail50_Note"].ToString();
        string txt20R = txtTwentyRupee.Text = Dspickupdetails.Tables[0].Rows[0]["Detail20_Note"].ToString();
        string txt10R = txtTenRupee.Text = Dspickupdetails.Tables[0].Rows[0]["Detail10_Note"].ToString();
        string txt5R = txtFiveRupee.Text = Dspickupdetails.Tables[0].Rows[0]["Detail5_Note"].ToString();
        string txt2R = txtTwoRupee.Text = Dspickupdetails.Tables[0].Rows[0]["Detail2_Note"].ToString();
        string txt1R = txtOneRupee.Text = Dspickupdetails.Tables[0].Rows[0]["Detail1_Note"].ToString();

        // total number of note
        string totnote = txtTotalNotes.Text = (Convert.ToInt32(txt1000R) + Convert.ToInt32(txt500R) + Convert.ToInt32(txt100R) +
                                                                   Convert.ToInt32(txt50R) + Convert.ToInt32(txt20R) + Convert.ToInt32(txt10R) +
                                                                   Convert.ToInt32(txt5R) + Convert.ToInt32(txt2R) + Convert.ToInt32(txt1R)).ToString();




        // physical Note 
        string txt1000R_P = txtThousandRupee_P.Text = Dspickupdetails.Tables[0].Rows[0]["Detail1000_Note_Phy"].ToString();
        string txt500R_P = txtFiveHundredRupee_P.Text = Dspickupdetails.Tables[0].Rows[0]["Detail500_Note_Phy"].ToString();
        string txt100R_P = txtHundredRupee_P.Text = Dspickupdetails.Tables[0].Rows[0]["Detail100_Note_Phy"].ToString();
        string txt50R_P = txtFiftyRupee_P.Text = Dspickupdetails.Tables[0].Rows[0]["Detail50_Note_Phy"].ToString();
        string txt20R_P = txtTwentyRupee_P.Text = Dspickupdetails.Tables[0].Rows[0]["Detail20_Note_Phy"].ToString();
        string txt10R_P = txtTenRupee_P.Text = Dspickupdetails.Tables[0].Rows[0]["Detail10_Note_Phy"].ToString();
        string txt5R_P = txtFiveRupee_P.Text = Dspickupdetails.Tables[0].Rows[0]["Detail5_Note_Phy"].ToString();
        string txt2R_P = txtTwoRupee_P.Text = Dspickupdetails.Tables[0].Rows[0]["Detail2_Note_Phy"].ToString();
        string txt1R_P = txtOneRupee_P.Text = Dspickupdetails.Tables[0].Rows[0]["Detail1_Note_Phy"].ToString();

        // total number of Physical note
        txtTotalNotes_P.Text = (Convert.ToInt32(txt1000R_P) + Convert.ToInt32(txt500R_P) + Convert.ToInt32(txt100R_P) +
                                                                Convert.ToInt32(txt50R_P) + Convert.ToInt32(txt20R_P) + Convert.ToInt32(txt10R_P) +
                                                                Convert.ToInt32(txt5R_P) + Convert.ToInt32(txt2R_P) + Convert.ToInt32(txt1R_P)).ToString();

        // Total Physical Note Amount
        string phy_tot_note_amt = txtTotalNoteAmt_P.Text = (Convert.ToInt32(txt1000R_P) * 1000 + Convert.ToInt32(txt500R_P) * 500 + Convert.ToInt32(txt100R_P) * 100 +
                                                                Convert.ToInt32(txt50R_P) * 50 + Convert.ToInt32(txt20R_P) * 20 + Convert.ToInt32(txt10R_P) * 10 +
                                                                Convert.ToInt32(txt5R_P) * 5 + Convert.ToInt32(txt2R_P) * 2 + Convert.ToInt32(txt1R_P) * 1).ToString();



        // coins
        string txt10C = txt10Coin.Text = Dspickupdetails.Tables[0].Rows[0]["Detail10_Coin"].ToString();
        string txt5C = txt5Coin.Text = Dspickupdetails.Tables[0].Rows[0]["Detail5_Coin"].ToString();
        string txt2C = txt2Coin.Text = Dspickupdetails.Tables[0].Rows[0]["Detail2_Coin"].ToString();
        string txt1C = txt1Coin.Text = Dspickupdetails.Tables[0].Rows[0]["Detail1_Coin"].ToString();
        string txt50Paisa = txt50paisa.Text = Dspickupdetails.Tables[0].Rows[0]["Detail050_Coin"].ToString();
        string txt25Paisa = txt25paisa.Text = Dspickupdetails.Tables[0].Rows[0]["Detail25_Coin"].ToString();
        string txt20Paisa = txt20paisa.Text = Dspickupdetails.Tables[0].Rows[0]["Detail020_Coin"].ToString();
        string txt10Paisa = txt10paisa.Text = Dspickupdetails.Tables[0].Rows[0]["Detail010_Coin"].ToString();
        string txt5Paisa = txt5paisa.Text = Dspickupdetails.Tables[0].Rows[0]["Detail005_Coin"].ToString();
        string txt1paisa = txt1Paisa.Text = Dspickupdetails.Tables[0].Rows[0]["Detail001_Coin"].ToString();

        // Total Number of Coins
        string totCoins = txtTotalCoins.Text = (Convert.ToInt32(txt10C) + Convert.ToInt32(txt5C) + Convert.ToInt32(txt2C) +
                                                                 Convert.ToInt32(txt1C) + Convert.ToInt32(txt50Paisa) + Convert.ToInt32(txt25Paisa) +
                                                                 Convert.ToInt32(txt20Paisa) + Convert.ToInt32(txt10Paisa) + Convert.ToInt32(txt5Paisa) +
                                                                 Convert.ToInt32(txt1paisa)).ToString();

        // physical Coin
        string txt10C_P = txt10Coin_P.Text = Dspickupdetails.Tables[0].Rows[0]["Detail10_Coin_Phy"].ToString();
        string txt5C_P = txt5Coin_P.Text = Dspickupdetails.Tables[0].Rows[0]["Detail5_Coin_Phy"].ToString();
        string txt2C_P = txt2Coin_P.Text = Dspickupdetails.Tables[0].Rows[0]["Detail2_Coin_Phy"].ToString();
        string txt1C_P = txt1Coin_P.Text = Dspickupdetails.Tables[0].Rows[0]["Detail1_Coin_Phy"].ToString();
        string txt50Paisa_P = txt50paisa_P.Text = Dspickupdetails.Tables[0].Rows[0]["Detail050_Coin_Phy"].ToString();
        string txt25Paisa_P = txt25paisa_P.Text = Dspickupdetails.Tables[0].Rows[0]["Detail25_Coin_Phy"].ToString();
        string txt20Paisa_P = txt20paisa_P.Text = Dspickupdetails.Tables[0].Rows[0]["Detail020_Coin_Phy"].ToString();
        string txt10Paisa_P = txt10paisa_P.Text = Dspickupdetails.Tables[0].Rows[0]["Detail010_Coin_Phy"].ToString();
        string txt5Paisa_P = txt5paisa_P.Text = Dspickupdetails.Tables[0].Rows[0]["Detail005_Coin_Phy"].ToString();
        string txt1paisa_P = txt1Paisa_P.Text = Dspickupdetails.Tables[0].Rows[0]["Detail001_Coin_Phy"].ToString();

        // Total Number of Coins in physical
        txtTotalCoins_P.Text = (Convert.ToInt32(txt10C_P) + Convert.ToInt32(txt5C_P) + Convert.ToInt32(txt2C_P) +
                                                                Convert.ToInt32(txt1C_P) + Convert.ToInt32(txt50Paisa_P) + Convert.ToInt32(txt25Paisa_P) +
                                                                Convert.ToInt32(txt20Paisa_P) + Convert.ToInt32(txt10Paisa_P) + Convert.ToInt32(txt5Paisa_P) +
                                                                Convert.ToInt32(txt1paisa_P)).ToString();
        // Total Physical Coins Amount
        string phy_tot_coin_amt = txtTotalCoinAmt_P.Text = (Convert.ToInt32(txt10C_P) * 10 + Convert.ToInt32(txt5C_P) * 5 + Convert.ToInt32(txt2C_P) * 2 +
                                                                 Convert.ToInt32(txt1C_P) * 1 + Convert.ToDecimal(Convert.ToDecimal(txt50Paisa_P) * 50) / 100 + Convert.ToDecimal(Convert.ToDecimal(txt25Paisa_P) * 25) / 100 +
                                                                 Convert.ToDecimal(Convert.ToDecimal(txt20Paisa_P) * 20) / 100 + Convert.ToDecimal(Convert.ToDecimal(txt10Paisa_P) * 10) / 100 + Convert.ToDecimal(Convert.ToDecimal(txt5Paisa_P) * 5) / 100 +
                                                                 Convert.ToDecimal(Convert.ToDecimal(txt1paisa_P) * 1) / 100).ToString();


        // Calculation of Notes 

        string _1000R = lblThousandRupee.Text = (Convert.ToInt64(Dspickupdetails.Tables[0].Rows[0]["Detail1000_Note"]) * 1000).ToString();
        string _500R = lblFiveHundredRupee.Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail500_Note"]) * 500).ToString();
        string _100R = lblHundredRupee.Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail100_Note"]) * 100).ToString();
        string _50R = lblFiftyRupee.Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail50_Note"]) * 50).ToString();
        string _20R = lblTwentyRupee.Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail20_Note"]) * 20).ToString();
        string _10R = lblTenRupee.Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail10_Note"]) * 10).ToString();
        string _5R = lblFiveRupee.Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail5_Note"]) * 5).ToString();
        string _2R = lblTwoRupee.Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail2_Note"]) * 2).ToString();
        string _1R = lblOneRupee.Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail1_Note"]) * 1).ToString();

        // Total Note Amount
        txtTotalNoteAmt.Text = (Convert.ToInt64(_1000R) + Convert.ToInt32(_500R) + Convert.ToInt32(_100R) +
                                                               Convert.ToInt32(_50R) + Convert.ToInt32(_20R) + Convert.ToInt32(_10R) +
                                                               Convert.ToInt32(_5R) + Convert.ToInt32(_2R) +
                                                               Convert.ToInt32(_1R)).ToString();

        // Calculation of Coins

        string _10C = lbl10Coin.Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail10_Coin"]) * 10).ToString();
        string _5C = lbl5Coin.Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail5_Coin"]) * 5).ToString();
        string _2C = lbl2Coin.Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail2_Coin"]) * 2).ToString();
        string _1C = lbl1Coin.Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail1_Coin"]) * 1).ToString();
        string _50paisa = lbl50paisa.Text = Convert.ToDecimal((Convert.ToDecimal(Dspickupdetails.Tables[0].Rows[0]["Detail050_Coin"]) * 50) / 100).ToString();
        string _25paisa = lbl25paisa.Text = Convert.ToDecimal((Convert.ToDecimal(Dspickupdetails.Tables[0].Rows[0]["Detail25_Coin"]) * 25) / 100).ToString();
        string _20paisa = lbl20paisa.Text = Convert.ToDecimal((Convert.ToDecimal(Dspickupdetails.Tables[0].Rows[0]["Detail020_Coin"]) * 20) / 100).ToString();
        string _10paisa = lbl10paisa.Text = Convert.ToDecimal((Convert.ToDecimal(Dspickupdetails.Tables[0].Rows[0]["Detail010_Coin"]) * 10) / 100).ToString();
        string _5paisa = lbl5paisa.Text = Convert.ToDecimal((Convert.ToDecimal(Dspickupdetails.Tables[0].Rows[0]["Detail005_Coin"]) * 5) / 100).ToString();
        string _1paisa = lbl1Paisa.Text = Convert.ToDecimal((Convert.ToDecimal(Dspickupdetails.Tables[0].Rows[0]["Detail001_Coin"]) * 1) / 100).ToString();

        txtTotalCoinAmt.Text = (Convert.ToInt32(_10C) + Convert.ToInt32(_5C) + Convert.ToInt32(_2C) +
                                                              Convert.ToInt32(_1C) + Convert.ToDecimal(_50paisa) + Convert.ToDecimal(_25paisa) +
                                                              Convert.ToDecimal(_20paisa) + Convert.ToDecimal(_10paisa) + Convert.ToDecimal(_5paisa) +
                                                              Convert.ToDecimal(_1paisa)).ToString();

        //NotesDiffrence 
        string diff1000 = diffThousandRupee.Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail1000_Note_Phy"]) - Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail1000_Note"])).ToString();
        string diff500 = diffFiveHundredRupee.Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail500_Note_Phy"]) - Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail500_Note"])).ToString();
        string diff100 = diffHundredRupee.Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail100_Note_Phy"]) - Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail100_Note"])).ToString();
        string diff50 = diffFiftyRupee.Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail50_Note_Phy"]) - Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail50_Note"])).ToString();
        string diff20 = diffTwentyRupee.Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail20_Note_Phy"]) - Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail20_Note"])).ToString();
        string diff10 = diffTenRupee.Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail10_Note_Phy"]) - Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail10_Note"])).ToString();
        string diff5 = diffFiveRupee.Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail5_Note_Phy"]) - Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail5_Note"])).ToString();
        string diff2 = diffTwoRupee.Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail2_Note_Phy"]) - Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail2_Note"])).ToString();
        string diff1 = diffOneRupee.Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail1_Note_Phy"]) - Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail1_Note"])).ToString();

        // Total Note pieces Difference
        TotalNotesPieces_Diff.Text = (Convert.ToInt32(diff1000) + Convert.ToInt32(diff500) + Convert.ToInt32(diff100) +
                                                              Convert.ToInt32(diff50) + Convert.ToInt32(diff20) + Convert.ToInt32(diff10) +
                                                              Convert.ToInt32(diff5) + Convert.ToInt32(diff2) + Convert.ToInt32(diff1)).ToString();
        TotalAmountDifference.Text = ((Convert.ToInt32(diff1000) * 1000) + (Convert.ToInt32(diff500) * 500) + (Convert.ToInt32(diff100) * 100) +
                                                              (Convert.ToInt32(diff50) * 50) + (Convert.ToInt32(diff20) * 20) + (Convert.ToInt32(diff10) * 10) +
                                                              (Convert.ToInt32(diff5) * 5) + (Convert.ToInt32(diff2) * 2) + (Convert.ToInt32(diff1) * 1)).ToString();
        // CoinDifference
        string diff10C = diff10Coin.Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail10_Coin_Phy"]) - Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail10_Coin"])).ToString();
        string diff5C = diff5Coin.Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail5_Coin_Phy"]) - Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail5_Coin"])).ToString();
        string diff2C = diff2Coin.Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail2_Coin_Phy"]) - Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail2_Coin"])).ToString();
        string diff1C = diff1coin.Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail1_Coin_Phy"]) - Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail1_Coin"])).ToString();
        string diff50Paisa = diff50paisa.Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail050_Coin_Phy"]) - Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail050_Coin"])).ToString();
        string diff25Paisa = diff25paisa.Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail25_Coin_Phy"]) - Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail25_Coin"])).ToString();
        string diff20Paisa = diff20paisa.Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail020_Coin_Phy"]) - Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail020_Coin"])).ToString();
        string diff10Paisa = diff10paisa.Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail010_Coin_Phy"]) - Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail010_Coin"])).ToString();
        string diff5Paisa = diff5paisa.Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail005_Coin_Phy"]) - Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail005_Coin"])).ToString();
        string diff1paisa = diff1Paisa.Text = (Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail001_Coin_Phy"]) - Convert.ToInt32(Dspickupdetails.Tables[0].Rows[0]["Detail001_Coin"])).ToString();

        //Total Coin piece diff
        TotalCoinsPieces_Diff.Text = (Convert.ToInt32(diff10C) + Convert.ToInt32(diff5C) + Convert.ToInt32(diff2C) +
                                                               Convert.ToInt32(diff1C) + Convert.ToDecimal(diff50Paisa) + Convert.ToDecimal(diff25Paisa) +
                                                               Convert.ToDecimal(diff20Paisa) + Convert.ToDecimal(diff10Paisa) + Convert.ToDecimal(diff5Paisa) + Convert.ToDecimal(diff1paisa)).ToString();
        // Total Coins amt diff
        TotalCoinsamountdifference.Text = (Convert.ToInt32(diff10C) * 10 + Convert.ToInt32(diff5C) * 5 + Convert.ToInt32(diff2C) * 2 +
                                                                Convert.ToInt32(diff1C) * 1 + Convert.ToDecimal(Convert.ToDecimal(diff50Paisa) * 50) / 100 + Convert.ToDecimal(Convert.ToDecimal(diff25Paisa) * 25) / 100 +
                                                                Convert.ToDecimal(Convert.ToDecimal(diff20Paisa) * 20) / 100 + Convert.ToDecimal(Convert.ToDecimal(diff10Paisa) * 10) / 100 + Convert.ToDecimal(Convert.ToDecimal(diff5Paisa) * 5) / 100 +
                                                                Convert.ToDecimal(Convert.ToDecimal(diff1paisa) * 1) / 100).ToString();
        // Tot. Physical amt   
        PhysicalTotalAmount.Text = (Convert.ToInt32(phy_tot_note_amt) + Convert.ToDecimal(phy_tot_coin_amt)).ToString();
        // Total note  
        lblTotalNotes.Text = Convert.ToInt32(totnote).ToString();
        // TotalCoins
        lblTotalCoins.Text = Convert.ToInt32(totCoins).ToString();

    }
    protected void btndiscrOK_Click(object sender, EventArgs e)
    {
        if (_CDPID != "")
        {
            //ViewState["DiscrInsertedPickups"]

            objCDP = new CDPService();
            DataSet Dspickupdetails = objCDP.GetPickupSealDetail_CDP(Convert.ToInt32(_Sealid));
            SetValue(Dspickupdetails);
            if (selectedTable.Rows.Count == 0 && ViewState["DiscrSelectedPickups"] != "")
            {
                DiscrepancyTable = (DataTable)ViewState["DiscrSelectedPickups"];
                foreach (GridViewRow Rows in gridDiscrSelected.Rows)
                {
                    if (Rows.Cells[0].Text != "No Records Found")
                    {

                        txtThousandRupee.Text = (Convert.ToInt32(txtThousandRupee.Text == "" ? "0" : txtThousandRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_THOUSAND") as Label).Text)) + "";
                        txtFiveHundredRupee.Text = (Convert.ToInt32(txtFiveHundredRupee.Text == "" ? "0" : txtFiveHundredRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_FIVEHUNDRED") as Label).Text)) + "";
                        txtHundredRupee.Text = (Convert.ToInt32(txtHundredRupee.Text == "" ? "0" : txtHundredRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_HUNDRED") as Label).Text)) + "";
                        txtFiftyRupee.Text = (Convert.ToInt32(txtFiftyRupee.Text == "" ? "0" : txtFiftyRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_FIFTY") as Label).Text)) + "";
                        txtTwentyRupee.Text = (Convert.ToInt32(txtTwentyRupee.Text == "" ? "0" : txtTwentyRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_TWENTY") as Label).Text)) + "";
                        txtTenRupee.Text = (Convert.ToInt32(txtTenRupee.Text == "" ? "0" : txtTenRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_TEN") as Label).Text)) + "";
                        txtFiveRupee.Text = (Convert.ToInt32(txtFiveRupee.Text == "" ? "0" : txtFiveRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_FIVE") as Label).Text)) + "";
                        txtTwoRupee.Text = (Convert.ToInt32(txtTwoRupee.Text == "" ? "0" : txtTwoRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_TWO") as Label).Text)) + "";
                        txtOneRupee.Text = (Convert.ToInt32(txtOneRupee.Text == "" ? "0" : txtOneRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_ONE") as Label).Text)) + "";
                    }
                }
            }
            else
            {
                if (ViewState["DiscrSelectedPickups"] != "")
                {
                    DiscrepancyTable = (DataTable)ViewState["DiscrSelectedPickups"];
                }

                foreach (GridViewRow Rows in gridDiscrSelected.Rows)
                {
                    if (Rows.Cells[0].Text != "No Records Found")
                    {
                        txtThousandRupee.Text = (Convert.ToInt32(txtThousandRupee.Text == "" ? "0" : txtThousandRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_THOUSAND") as Label).Text)) + "";
                        txtFiveHundredRupee.Text = (Convert.ToInt32(txtFiveHundredRupee.Text == "" ? "0" : txtFiveHundredRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_FIVEHUNDRED") as Label).Text)) + "";
                        txtHundredRupee.Text = (Convert.ToInt32(txtHundredRupee.Text == "" ? "0" : txtHundredRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_HUNDRED") as Label).Text)) + "";
                        txtFiftyRupee.Text = (Convert.ToInt32(txtFiftyRupee.Text == "" ? "0" : txtFiftyRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_FIFTY") as Label).Text)) + "";
                        txtTwentyRupee.Text = (Convert.ToInt32(txtTwentyRupee.Text == "" ? "0" : txtTwentyRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_TWENTY") as Label).Text)) + "";
                        txtTenRupee.Text = (Convert.ToInt32(txtTenRupee.Text == "" ? "0" : txtTenRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_TEN") as Label).Text)) + "";
                        txtFiveRupee.Text = (Convert.ToInt32(txtFiveRupee.Text == "" ? "0" : txtFiveRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_FIVE") as Label).Text)) + "";
                        txtTwoRupee.Text = (Convert.ToInt32(txtTwoRupee.Text == "" ? "0" : txtTwoRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_TWO") as Label).Text)) + "";
                        txtOneRupee.Text = (Convert.ToInt32(txtOneRupee.Text == "" ? "0" : txtOneRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_ONE") as Label).Text)) + "";
                    }
                }
                if (ViewState["SelectedPickups"] != "" && selectedTable.Rows.Count > 0)
                {

                    DataTable SPP = (DataTable)ViewState["SelectedPickups"];
                    foreach (DataRow Rows in SPP.Rows)
                    {
                        txtThousandRupee.Text = (Convert.ToInt32(txtThousandRupee.Text == "" ? "0" : txtThousandRupee.Text) + Convert.ToInt32(Rows["note_1000"].ToString())) + "";
                        txtFiveHundredRupee.Text = (Convert.ToInt32(txtFiveHundredRupee.Text == "" ? "0" : txtFiveHundredRupee.Text) + Convert.ToInt32(Rows["note_500"].ToString())) + "";
                        txtHundredRupee.Text = (Convert.ToInt32(txtHundredRupee.Text == "" ? "0" : txtHundredRupee.Text) + Convert.ToInt32(Rows["note_100"].ToString())) + "";
                        txtFiftyRupee.Text = (Convert.ToInt32(txtFiftyRupee.Text == "" ? "0" : txtFiftyRupee.Text) + Convert.ToInt32(Rows["note_50"].ToString())) + "";
                        txtTwentyRupee.Text = (Convert.ToInt32(txtTwentyRupee.Text == "" ? "0" : txtTwentyRupee.Text) + Convert.ToInt32(Rows["note_20"].ToString())) + "";
                        txtTenRupee.Text = (Convert.ToInt32(txtTenRupee.Text == "" ? "0" : txtTenRupee.Text) + Convert.ToInt32(Rows["note_10"].ToString())) + "";
                        txtFiveRupee.Text = (Convert.ToInt32(txtFiveRupee.Text == "" ? "0" : txtFiveRupee.Text) + Convert.ToInt32(Rows["note_5"].ToString())) + "";
                        txtTwoRupee.Text = (Convert.ToInt32(txtTwoRupee.Text == "" ? "0" : txtTwoRupee.Text) + Convert.ToInt32(Rows["note_2"].ToString())) + "";
                        txtOneRupee.Text = (Convert.ToInt32(txtOneRupee.Text == "" ? "0" : txtOneRupee.Text) + Convert.ToInt32(Rows["note_1"].ToString())) + "";

                    }
                }
            }
            if (ViewState["DiscrInsertedPickups"] != "")
            {
                if (DiscrepancyTable.Rows.Count == 0)
                {
                    DiscrepancyTable = ((DataTable)ViewState["DiscrInsertedPickups"]);
                    DiscrepancyTable.Columns.Remove("isCheck");
                    DiscrepancyTable.Columns.Remove("curr_CDPID");
                }
                else
                {
                    foreach (DataRow item in ((DataTable)ViewState["DiscrInsertedPickups"]).Rows) //Iterate through each row of 2nd data table
                    {
                        DiscrepancyTable.ImportRow(item);
                    }

                    //DiscrepancyTable.Rows.Add(((DataTable)ViewState["DiscrInsertedPickups"]).Rows);
                }

                DataRow dr;
                int tmp = 0;
                foreach (GridViewRow Rows in GridDiscrEntered.Rows)
                {
                    CheckBox chk = (Rows.FindControl("CheckRowSelected") as CheckBox);
                    if (chk.Checked == false)
                    {
                        dr = DiscrepancyTable.NewRow();
                        //dr = dttable.NewRow();
                        dr[0] = (Rows.FindControl("lbl_depositDiscrmappingid") as Label).Text;
                        dr[1] = (Rows.FindControl("lbl_TOTAL_dISCREPANCY") as Label).Text;
                        dr[2] = (Rows.FindControl("lbl_cdpdisid") as Label).Text;
                        dr[3] = (Rows.FindControl("lbl_cdpid") as Label).Text;
                        dr[4] = (Rows.FindControl("lbl_stopname") as Label).Text;
                        dr[5] = Convert.ToDateTime(DateTime.ParseExact((Rows.FindControl("lbl_pickupdate") as Label).Text, "dd/MM/yyyy", null));
                        dr[6] = (Rows.FindControl("lbl_Remaining_Amt") as Label).Text;
                        dr[7] = (Rows.FindControl("lbl_THOUSAND") as Label).Text;
                        dr[8] = (Rows.FindControl("lbl_FIVEHUNDRED") as Label).Text;
                        dr[9] = (Rows.FindControl("lbl_HUNDRED") as Label).Text;
                        dr[10] = (Rows.FindControl("lbl_FIFTY") as Label).Text;
                        dr[11] = (Rows.FindControl("lbl_TWENTY") as Label).Text;
                        dr[12] = (Rows.FindControl("lbl_TEN") as Label).Text;
                        dr[13] = (Rows.FindControl("lbl_FIVE") as Label).Text;
                        dr[14] = (Rows.FindControl("lbl_TWO") as Label).Text;
                        dr[15] = (Rows.FindControl("lbl_ONE") as Label).Text;
                        //dttable.Rows.InsertAt(dr, tmp);
                        // DiscrepancyTable.Rows.Add(dr);

                        DiscrepancyTable.Rows.RemoveAt(Rows.DataItemIndex - tmp);
                        tmp++;

                        txtThousandRupee.Text = (Convert.ToInt32(txtThousandRupee.Text == "" ? "0" : txtThousandRupee.Text) - Convert.ToInt32((Rows.FindControl("lbl_THOUSAND") as Label).Text)) + "";
                        txtFiveHundredRupee.Text = (Convert.ToInt32(txtFiveHundredRupee.Text == "" ? "0" : txtFiveHundredRupee.Text) - Convert.ToInt32((Rows.FindControl("lbl_FIVEHUNDRED") as Label).Text)) + "";
                        txtHundredRupee.Text = (Convert.ToInt32(txtHundredRupee.Text == "" ? "0" : txtHundredRupee.Text) - Convert.ToInt32((Rows.FindControl("lbl_HUNDRED") as Label).Text)) + "";
                        txtFiftyRupee.Text = (Convert.ToInt32(txtFiftyRupee.Text == "" ? "0" : txtFiftyRupee.Text) - Convert.ToInt32((Rows.FindControl("lbl_FIFTY") as Label).Text)) + "";
                        txtTwentyRupee.Text = (Convert.ToInt32(txtTwentyRupee.Text == "" ? "0" : txtTwentyRupee.Text) - Convert.ToInt32((Rows.FindControl("lbl_TWENTY") as Label).Text)) + "";
                        txtTenRupee.Text = (Convert.ToInt32(txtTenRupee.Text == "" ? "0" : txtTenRupee.Text) - Convert.ToInt32((Rows.FindControl("lbl_TEN") as Label).Text)) + "";
                        txtFiveRupee.Text = (Convert.ToInt32(txtFiveRupee.Text == "" ? "0" : txtFiveRupee.Text) - Convert.ToInt32((Rows.FindControl("lbl_FIVE") as Label).Text)) + "";
                        txtTwoRupee.Text = (Convert.ToInt32(txtTwoRupee.Text == "" ? "0" : txtTwoRupee.Text) - Convert.ToInt32((Rows.FindControl("lbl_TWO") as Label).Text)) + "";
                        txtOneRupee.Text = (Convert.ToInt32(txtOneRupee.Text == "" ? "0" : txtOneRupee.Text) - Convert.ToInt32((Rows.FindControl("lbl_ONE") as Label).Text)) + "";

                    }



                }



                // DiscrepancyTable.Rows.Add(dttable.Rows);
            }

            lblThousandRupee.Text = Convert.ToInt64(txtThousandRupee.Text) * 1000 + "";
            lblFiveHundredRupee.Text = Convert.ToInt64(txtFiveHundredRupee.Text) * 500 + "";
            lblHundredRupee.Text = Convert.ToInt64(txtHundredRupee.Text) * 100 + "";
            lblFiftyRupee.Text = Convert.ToInt64(txtFiftyRupee.Text) * 50 + "";
            lblTwentyRupee.Text = Convert.ToInt64(txtTwentyRupee.Text) * 20 + "";
            lblTenRupee.Text = Convert.ToInt64(txtTenRupee.Text) * 10 + "";
            lblFiveRupee.Text = Convert.ToInt64(txtFiveRupee.Text) * 5 + "";
            lblTwoRupee.Text = Convert.ToInt64(txtTwoRupee.Text) * 2 + "";
            lblOneRupee.Text = Convert.ToInt64(txtOneRupee.Text) * 1 + "";
            txtTotalNoteAmt.Text = (Convert.ToInt64(lblThousandRupee.Text) + Convert.ToInt64(lblFiveHundredRupee.Text) + Convert.ToInt64(lblHundredRupee.Text) + Convert.ToInt64(lblFiftyRupee.Text) + Convert.ToInt64(lblTwentyRupee.Text) + Convert.ToInt64(lblTenRupee.Text) + Convert.ToInt64(lblFiveRupee.Text) + Convert.ToInt64(lblTwoRupee.Text) + Convert.ToInt64(lblOneRupee.Text)) + "";

            DepositTotalAmount.Text = (Convert.ToDecimal(txtTotalNoteAmt.Text) + Convert.ToDecimal(txtTotalCoinAmt.Text)) + "";
            if (diffThousandRupee.Text == "0")
            {
                txtThousandRupee_P.Text = txtThousandRupee.Text;
            }
            else
            {
                txtThousandRupee_P.Text = (Convert.ToInt64(txtThousandRupee.Text) + Convert.ToInt64(diffThousandRupee.Text)) + "";
            }
            if (diffFiveHundredRupee.Text == "0")
            {
                txtFiveHundredRupee_P.Text = txtFiveHundredRupee.Text;
            }
            else
            {
                txtFiveHundredRupee_P.Text = (Convert.ToInt64(txtFiveHundredRupee.Text) + Convert.ToInt64(diffFiveHundredRupee.Text)) + "";
            }
            if (diffHundredRupee.Text == "0")
            {
                txtHundredRupee_P.Text = txtHundredRupee.Text;
            }
            else
            {
                txtHundredRupee_P.Text = (Convert.ToInt64(txtHundredRupee.Text) + Convert.ToInt64(diffHundredRupee.Text)) + "";
            }
            if (diffFiftyRupee.Text == "0")
            {
                txtFiftyRupee_P.Text = txtFiftyRupee.Text;
            }
            else
            {
                txtFiftyRupee_P.Text = (Convert.ToInt64(txtFiftyRupee.Text) + Convert.ToInt64(diffFiftyRupee.Text)) + "";
            }
            if (diffTwentyRupee.Text == "0")
            {
                txtTwentyRupee_P.Text = txtTwentyRupee.Text;
            }
            else
            {

                txtTwentyRupee_P.Text = (Convert.ToInt64(txtTwentyRupee.Text) + Convert.ToInt64(diffTwentyRupee.Text)) + "";
            }
            if (diffTenRupee.Text == "0")
            {
                txtTenRupee_P.Text = txtTenRupee.Text;
            }
            else
            {
                txtTenRupee_P.Text = (Convert.ToInt64(txtTenRupee.Text) + Convert.ToInt64(diffTenRupee.Text)) + "";
            }
            if (diffFiveRupee.Text == "0")
            {
                txtFiveRupee_P.Text = txtFiveRupee.Text;
            }
            else
            {
                txtFiveRupee_P.Text = (Convert.ToInt64(txtFiveRupee.Text) + Convert.ToInt64(diffFiveRupee.Text)) + "";
            }
            if (diffTwoRupee.Text == "0")
            {
                txtTwoRupee_P.Text = txtTwoRupee.Text;
            }
            else
            {
                txtTwoRupee_P.Text = (Convert.ToInt64(txtTwoRupee.Text) + Convert.ToInt64(diffTwoRupee.Text)) + "";
            }
            if (diffOneRupee.Text == "0")
            {
                txtOneRupee_P.Text = txtOneRupee.Text;
            }
            else
            {
                txtOneRupee_P.Text = (Convert.ToInt64(txtOneRupee.Text) + Convert.ToInt64(diffOneRupee.Text)) + "";
            }


            txtTotalNoteAmt_P.Text = (Convert.ToDecimal(txtThousandRupee_P.Text) * 1000 + Convert.ToDecimal(txtFiveHundredRupee_P.Text) * 500 + Convert.ToDecimal(txtHundredRupee_P.Text) * 100 + Convert.ToDecimal(txtFiftyRupee_P.Text) * 50 + Convert.ToDecimal(txtTwentyRupee_P.Text) * 20 + Convert.ToDecimal(txtTenRupee_P.Text) * 10 + Convert.ToDecimal(txtFiveRupee_P.Text) * 5 + Convert.ToDecimal(txtTwoRupee_P.Text) * 2 + Convert.ToDecimal(txtOneRupee_P.Text) * 1 + Convert.ToDecimal(txt10Coin_P.Text) * 10 + Convert.ToDecimal(txt5Coin_P.Text) * 5 + Convert.ToDecimal(txt2Coin_P.Text) * 2 + Convert.ToDecimal(txt1Coin_P.Text) * 1) + "";


            PhysicalTotalAmount.Text = (Convert.ToDecimal(txtThousandRupee_P.Text) * 1000 + Convert.ToDecimal(txtFiveHundredRupee_P.Text) * 500 + Convert.ToDecimal(txtHundredRupee_P.Text) * 100 + Convert.ToDecimal(txtFiftyRupee_P.Text) * 50 + Convert.ToDecimal(txtTwentyRupee_P.Text) * 20 + Convert.ToDecimal(txtTenRupee_P.Text) * 10 + Convert.ToDecimal(txtFiveRupee_P.Text) * 5 + Convert.ToDecimal(txtTwoRupee_P.Text) * 2 + Convert.ToDecimal(txtOneRupee_P.Text) * 1 + Convert.ToDecimal(txt10Coin_P.Text) * 10 + Convert.ToDecimal(txt5Coin_P.Text) * 5 + Convert.ToDecimal(txt2Coin_P.Text) * 2 + Convert.ToDecimal(txt1Coin_P.Text) * 1) + "";
            lblShortage.Text = (Convert.ToDecimal(DepositTotalAmount.Text) - Convert.ToDecimal(PhysicalTotalAmount.Text)) + "";
        }
        else
        {
            txtThousandRupee.Text = "0";
            txtFiveHundredRupee.Text = "0";
            txtHundredRupee.Text = "0";
            txtFiftyRupee.Text = "0";
            txtTwentyRupee.Text = "0";
            txtTenRupee.Text = "0";
            txtFiveRupee.Text = "0";
            txtTwoRupee.Text = "0";
            txtOneRupee.Text = "0";
            if (selectedTable.Rows.Count == 0 && ViewState["DiscrSelectedPickups"] != "")
            {
                DiscrepancyTable = (DataTable)ViewState["DiscrSelectedPickups"];
                foreach (GridViewRow Rows in gridDiscrSelected.Rows)
                {
                    txtThousandRupee.Text = (Convert.ToInt32(txtThousandRupee.Text == "" ? "0" : txtThousandRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_THOUSAND") as Label).Text)) + "";
                    txtFiveHundredRupee.Text = (Convert.ToInt32(txtFiveHundredRupee.Text == "" ? "0" : txtFiveHundredRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_FIVEHUNDRED") as Label).Text)) + "";
                    txtHundredRupee.Text = (Convert.ToInt32(txtHundredRupee.Text == "" ? "0" : txtHundredRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_HUNDRED") as Label).Text)) + "";
                    txtFiftyRupee.Text = (Convert.ToInt32(txtFiftyRupee.Text == "" ? "0" : txtFiftyRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_FIFTY") as Label).Text)) + "";
                    txtTwentyRupee.Text = (Convert.ToInt32(txtTwentyRupee.Text == "" ? "0" : txtTwentyRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_TWENTY") as Label).Text)) + "";
                    txtTenRupee.Text = (Convert.ToInt32(txtTenRupee.Text == "" ? "0" : txtTenRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_TEN") as Label).Text)) + "";
                    txtFiveRupee.Text = (Convert.ToInt32(txtFiveRupee.Text == "" ? "0" : txtFiveRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_FIVE") as Label).Text)) + "";
                    txtTwoRupee.Text = (Convert.ToInt32(txtTwoRupee.Text == "" ? "0" : txtTwoRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_TWO") as Label).Text)) + "";
                    txtOneRupee.Text = (Convert.ToInt32(txtOneRupee.Text == "" ? "0" : txtOneRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_ONE") as Label).Text)) + "";
                }
            }
            else
            {
                DiscrepancyTable = (DataTable)ViewState["DiscrSelectedPickups"];
                foreach (GridViewRow Rows in gridDiscrSelected.Rows)
                {
                    txtThousandRupee.Text = (Convert.ToInt32(txtThousandRupee.Text == "" ? "0" : txtThousandRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_THOUSAND") as Label).Text)) + "";
                    txtFiveHundredRupee.Text = (Convert.ToInt32(txtFiveHundredRupee.Text == "" ? "0" : txtFiveHundredRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_FIVEHUNDRED") as Label).Text)) + "";
                    txtHundredRupee.Text = (Convert.ToInt32(txtHundredRupee.Text == "" ? "0" : txtHundredRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_HUNDRED") as Label).Text)) + "";
                    txtFiftyRupee.Text = (Convert.ToInt32(txtFiftyRupee.Text == "" ? "0" : txtFiftyRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_FIFTY") as Label).Text)) + "";
                    txtTwentyRupee.Text = (Convert.ToInt32(txtTwentyRupee.Text == "" ? "0" : txtTwentyRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_TWENTY") as Label).Text)) + "";
                    txtTenRupee.Text = (Convert.ToInt32(txtTenRupee.Text == "" ? "0" : txtTenRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_TEN") as Label).Text)) + "";
                    txtFiveRupee.Text = (Convert.ToInt32(txtFiveRupee.Text == "" ? "0" : txtFiveRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_FIVE") as Label).Text)) + "";
                    txtTwoRupee.Text = (Convert.ToInt32(txtTwoRupee.Text == "" ? "0" : txtTwoRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_TWO") as Label).Text)) + "";
                    txtOneRupee.Text = (Convert.ToInt32(txtOneRupee.Text == "" ? "0" : txtOneRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_ONE") as Label).Text)) + "";
                }
                DataTable SPP = (DataTable)ViewState["SelectedPickups"];
                foreach (DataRow Rows in SPP.Rows)
                {
                    txtThousandRupee.Text = (Convert.ToInt32(txtThousandRupee.Text == "" ? "0" : txtThousandRupee.Text) + Convert.ToInt32(Rows["note_1000"].ToString())) + "";
                    txtFiveHundredRupee.Text = (Convert.ToInt32(txtFiveHundredRupee.Text == "" ? "0" : txtFiveHundredRupee.Text) + Convert.ToInt32(Rows["note_500"].ToString())) + "";
                    txtHundredRupee.Text = (Convert.ToInt32(txtHundredRupee.Text == "" ? "0" : txtHundredRupee.Text) + Convert.ToInt32(Rows["note_100"].ToString())) + "";
                    txtFiftyRupee.Text = (Convert.ToInt32(txtFiftyRupee.Text == "" ? "0" : txtFiftyRupee.Text) + Convert.ToInt32(Rows["note_50"].ToString())) + "";
                    txtTwentyRupee.Text = (Convert.ToInt32(txtTwentyRupee.Text == "" ? "0" : txtTwentyRupee.Text) + Convert.ToInt32(Rows["note_20"].ToString())) + "";
                    txtTenRupee.Text = (Convert.ToInt32(txtTenRupee.Text == "" ? "0" : txtTenRupee.Text) + Convert.ToInt32(Rows["note_10"].ToString())) + "";
                    txtFiveRupee.Text = (Convert.ToInt32(txtFiveRupee.Text == "" ? "0" : txtFiveRupee.Text) + Convert.ToInt32(Rows["note_5"].ToString())) + "";
                    txtTwoRupee.Text = (Convert.ToInt32(txtTwoRupee.Text == "" ? "0" : txtTwoRupee.Text) + Convert.ToInt32(Rows["note_2"].ToString())) + "";
                    txtOneRupee.Text = (Convert.ToInt32(txtOneRupee.Text == "" ? "0" : txtOneRupee.Text) + Convert.ToInt32(Rows["note_1"].ToString())) + "";

                }
            }



            lblThousandRupee.Text = Convert.ToInt64(txtThousandRupee.Text) * 1000 + "";
            lblFiveHundredRupee.Text = Convert.ToInt64(txtFiveHundredRupee.Text) * 500 + "";
            lblHundredRupee.Text = Convert.ToInt64(txtHundredRupee.Text) * 100 + "";
            lblFiftyRupee.Text = Convert.ToInt64(txtFiftyRupee.Text) * 50 + "";
            lblTwentyRupee.Text = Convert.ToInt64(txtTwentyRupee.Text) * 20 + "";
            lblTenRupee.Text = Convert.ToInt64(txtTenRupee.Text) * 10 + "";
            lblFiveRupee.Text = Convert.ToInt64(txtFiveRupee.Text) * 5 + "";
            lblTwoRupee.Text = Convert.ToInt64(txtTwoRupee.Text) * 2 + "";
            lblOneRupee.Text = Convert.ToInt64(txtOneRupee.Text) * 1 + "";
            txtTotalNoteAmt.Text = (Convert.ToInt64(lblThousandRupee.Text) + Convert.ToInt64(lblFiveHundredRupee.Text) + Convert.ToInt64(lblHundredRupee.Text) + Convert.ToInt64(lblFiftyRupee.Text) + Convert.ToInt64(lblTwentyRupee.Text) + Convert.ToInt64(lblTenRupee.Text) + Convert.ToInt64(lblFiveRupee.Text) + Convert.ToInt64(lblTwoRupee.Text) + Convert.ToInt64(lblOneRupee.Text)) + "";

            DepositTotalAmount.Text = (Convert.ToDecimal(txtTotalNoteAmt.Text) + Convert.ToDecimal(txtTotalCoinAmt.Text)) + "";
            if (diffThousandRupee.Text == "0")
            {
                txtThousandRupee_P.Text = txtThousandRupee.Text;
            }
            else
            {
                txtThousandRupee_P.Text = (Convert.ToInt64(txtThousandRupee.Text) + Convert.ToInt64(diffThousandRupee.Text)) + "";
            }
            if (diffFiveHundredRupee.Text == "0")
            {
                txtFiveHundredRupee_P.Text = txtFiveHundredRupee.Text;
            }
            else
            {
                txtFiveHundredRupee_P.Text = (Convert.ToInt64(txtFiveHundredRupee.Text) + Convert.ToInt64(diffFiveHundredRupee.Text)) + "";
            }
            if (diffHundredRupee.Text == "0")
            {
                txtHundredRupee_P.Text = txtHundredRupee.Text;
            }
            else
            {
                txtHundredRupee_P.Text = (Convert.ToInt64(txtHundredRupee.Text) + Convert.ToInt64(diffHundredRupee.Text)) + "";
            }
            if (diffFiftyRupee.Text == "0")
            {
                txtFiftyRupee_P.Text = txtFiftyRupee.Text;
            }
            else
            {
                txtFiftyRupee_P.Text = (Convert.ToInt64(txtFiftyRupee.Text) + Convert.ToInt64(diffFiftyRupee.Text)) + "";
            }
            if (diffTwentyRupee.Text == "0")
            {
                txtTwentyRupee_P.Text = txtTwentyRupee.Text;
            }
            else
            {

                txtTwentyRupee_P.Text = (Convert.ToInt64(txtTwentyRupee.Text) + Convert.ToInt64(diffTwentyRupee.Text)) + "";
            }
            if (diffTenRupee.Text == "0")
            {
                txtTenRupee_P.Text = txtTenRupee.Text;
            }
            else
            {
                txtTenRupee_P.Text = (Convert.ToInt64(txtTenRupee.Text) + Convert.ToInt64(diffTenRupee.Text)) + "";
            }
            if (diffFiveRupee.Text == "0")
            {
                txtFiveRupee_P.Text = txtFiveRupee.Text;
            }
            else
            {
                txtFiveRupee_P.Text = (Convert.ToInt64(txtFiveRupee.Text) + Convert.ToInt64(diffFiveRupee.Text)) + "";
            }
            if (diffTwoRupee.Text == "0")
            {
                txtTwoRupee_P.Text = txtTwoRupee.Text;
            }
            else
            {
                txtTwoRupee_P.Text = (Convert.ToInt64(txtTwoRupee.Text) + Convert.ToInt64(diffTwoRupee.Text)) + "";
            }
            if (diffOneRupee.Text == "0")
            {
                txtOneRupee_P.Text = txtOneRupee.Text;
            }
            else
            {
                txtOneRupee_P.Text = (Convert.ToInt64(txtOneRupee.Text) + Convert.ToInt64(diffOneRupee.Text)) + "";
            }


            txtTotalNoteAmt_P.Text = (Convert.ToDecimal(txtThousandRupee_P.Text) * 1000 + Convert.ToDecimal(txtFiveHundredRupee_P.Text) * 500 + Convert.ToDecimal(txtHundredRupee_P.Text) * 100 + Convert.ToDecimal(txtFiftyRupee_P.Text) * 50 + Convert.ToDecimal(txtTwentyRupee_P.Text) * 20 + Convert.ToDecimal(txtTenRupee_P.Text) * 10 + Convert.ToDecimal(txtFiveRupee_P.Text) * 5 + Convert.ToDecimal(txtTwoRupee_P.Text) * 2 + Convert.ToDecimal(txtOneRupee_P.Text) * 1) + "";


            PhysicalTotalAmount.Text = (Convert.ToDecimal(txtThousandRupee_P.Text) * 1000 + Convert.ToDecimal(txtFiveHundredRupee_P.Text) * 500 + Convert.ToDecimal(txtHundredRupee_P.Text) * 100 + Convert.ToDecimal(txtFiftyRupee_P.Text) * 50 + Convert.ToDecimal(txtTwentyRupee_P.Text) * 20 + Convert.ToDecimal(txtTenRupee_P.Text) * 10 + Convert.ToDecimal(txtFiveRupee_P.Text) * 5 + Convert.ToDecimal(txtTwoRupee_P.Text) * 2 + Convert.ToDecimal(txtOneRupee_P.Text) * 1 + Convert.ToDecimal(txt10Coin_P.Text == "" ? "0" : txt10Coin_P.Text) * 10 + Convert.ToDecimal(txt5Coin_P.Text == "" ? "0" : txt5Coin_P.Text) * 5 + Convert.ToDecimal(txt2Coin_P.Text == "" ? "0" : txt2Coin_P.Text) * 2 + Convert.ToDecimal(txt1Coin_P.Text == "" ? "0" : txt1Coin_P.Text) * 1) + "";
            lblShortage.Text = (Convert.ToDecimal(DepositTotalAmount.Text) - Convert.ToDecimal(PhysicalTotalAmount.Text)) + "";
        }


    }
    protected void btnOK_Click(object sender, EventArgs e)
    {
        _pickupcdpids = "";

        txtThousandRupee.Text = "0";
        txtFiveHundredRupee.Text = "0";
        txtHundredRupee.Text = "0";
        txtFiftyRupee.Text = "0";
        txtTwentyRupee.Text = "0";
        txtTenRupee.Text = "0";
        txtFiveRupee.Text = "0";
        txtTwoRupee.Text = "0";
        txtOneRupee.Text = "0";

        txt10Coin.Text = "0";
        txt5Coin.Text = "0";
        txt2Coin.Text = "0";
        txt1Coin.Text = "0";
        txt50paisa.Text = "0";
        txt25paisa.Text = "0";
        txt20paisa.Text = "0";
        txt10paisa.Text = "0";
        txt5paisa.Text = "0";
        txt1Paisa.Text = "0";

        if (DiscrepancyTable.Rows.Count == 0 && ViewState["SelectedPickups"] != "")
        {

            selectedTable = (DataTable)ViewState["SelectedPickups"];

            foreach (GridViewRow Rows in GridSelected.Rows) // pending pickups
            {
                txtThousandRupee.Text = (Convert.ToInt32(txtThousandRupee.Text == "" ? "0" : txtThousandRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_note_1000") as Label).Text)) + "";
                txtFiveHundredRupee.Text = (Convert.ToInt32(txtFiveHundredRupee.Text == "" ? "0" : txtFiveHundredRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_note_500") as Label).Text)) + "";
                txtHundredRupee.Text = (Convert.ToInt32(txtHundredRupee.Text == "" ? "0" : txtHundredRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_note_100") as Label).Text)) + "";
                txtFiftyRupee.Text = (Convert.ToInt32(txtFiftyRupee.Text == "" ? "0" : txtFiftyRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_note_50") as Label).Text)) + "";
                txtTwentyRupee.Text = (Convert.ToInt32(txtTwentyRupee.Text == "" ? "0" : txtTwentyRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_note_20") as Label).Text)) + "";
                txtTenRupee.Text = (Convert.ToInt32(txtTenRupee.Text == "" ? "0" : txtTenRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_note_10") as Label).Text)) + "";
                txtFiveRupee.Text = (Convert.ToInt32(txtFiveRupee.Text == "" ? "0" : txtFiveRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_note_5") as Label).Text)) + "";
                txtTwoRupee.Text = (Convert.ToInt32(txtTwoRupee.Text == "" ? "0" : txtTwoRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_note_2") as Label).Text)) + "";
                txtOneRupee.Text = (Convert.ToInt32(txtOneRupee.Text == "" ? "0" : txtOneRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_note_1") as Label).Text)) + "";

                txt10Coin.Text = (Convert.ToInt32(txt10Coin.Text == "" ? "0" : txt10Coin.Text) + Convert.ToInt32((Rows.FindControl("lbl_coin_10") as Label).Text)) + "";
                txt5Coin.Text = (Convert.ToInt32(txt5Coin.Text == "" ? "0" : txt5Coin.Text) + Convert.ToInt32((Rows.FindControl("lbl_coin_5") as Label).Text)) + "";
                txt2Coin.Text = (Convert.ToInt32(txt2Coin.Text == "" ? "0" : txt2Coin.Text) + Convert.ToInt32((Rows.FindControl("lbl_coin_2") as Label).Text)) + "";
                txt1Coin.Text = (Convert.ToInt32(txt1Coin.Text == "" ? "0" : txt1Coin.Text) + Convert.ToInt32((Rows.FindControl("lbl_coin_1") as Label).Text)) + "";
                txt50paisa.Text = (Convert.ToInt32(txt50paisa.Text == "" ? "0" : txt50paisa.Text) + Convert.ToInt32((Rows.FindControl("lbl_coin_050") as Label).Text)) + "";
                txt25paisa.Text = (Convert.ToInt32(txt25paisa.Text == "" ? "0" : txt25paisa.Text) + Convert.ToInt32((Rows.FindControl("lbl_coin_025") as Label).Text)) + "";
                txt20paisa.Text = (Convert.ToInt32(txt20paisa.Text == "" ? "0" : txt20paisa.Text) + Convert.ToInt32((Rows.FindControl("lbl_coin_020") as Label).Text)) + "";
                txt10paisa.Text = (Convert.ToInt32(txt10paisa.Text == "" ? "0" : txt10paisa.Text) + Convert.ToInt32((Rows.FindControl("lbl_coin_010") as Label).Text)) + "";
                txt5paisa.Text = (Convert.ToInt32(txt5paisa.Text == "" ? "0" : txt5paisa.Text) + Convert.ToInt32((Rows.FindControl("lbl_coin_005") as Label).Text)) + "";
                txt1Paisa.Text = (Convert.ToInt32(txt1Paisa.Text == "" ? "0" : txt1Paisa.Text) + Convert.ToInt32((Rows.FindControl("lbl_coin_001") as Label).Text)) + "";

                _pickupcdpids = _pickupcdpids + (Rows.FindControl("lblcdpid") as Label).Text + ",";
            }
        }
        else
        {
            // DiscrepancyTable = (DataTable)ViewState["DiscrSelectedPickups"];
            foreach (GridViewRow Rows in gridDiscrSelected.Rows)   // discrepancy pickups
            {
                if (Rows.Cells[0].Text == "No Records Found")
                {
                }
                else
                {


                    txtThousandRupee.Text = (Convert.ToInt32(txtThousandRupee.Text == "" ? "0" : txtThousandRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_THOUSAND") as Label).Text)) + "";
                    txtFiveHundredRupee.Text = (Convert.ToInt32(txtFiveHundredRupee.Text == "" ? "0" : txtFiveHundredRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_FIVEHUNDRED") as Label).Text)) + "";
                    txtHundredRupee.Text = (Convert.ToInt32(txtHundredRupee.Text == "" ? "0" : txtHundredRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_HUNDRED") as Label).Text)) + "";
                    txtFiftyRupee.Text = (Convert.ToInt32(txtFiftyRupee.Text == "" ? "0" : txtFiftyRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_FIFTY") as Label).Text)) + "";
                    txtTwentyRupee.Text = (Convert.ToInt32(txtTwentyRupee.Text == "" ? "0" : txtTwentyRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_TWENTY") as Label).Text)) + "";
                    txtTenRupee.Text = (Convert.ToInt32(txtTenRupee.Text == "" ? "0" : txtTenRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_TEN") as Label).Text)) + "";
                    txtFiveRupee.Text = (Convert.ToInt32(txtFiveRupee.Text == "" ? "0" : txtFiveRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_FIVE") as Label).Text)) + "";
                    txtTwoRupee.Text = (Convert.ToInt32(txtTwoRupee.Text == "" ? "0" : txtTwoRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_TWO") as Label).Text)) + "";
                    txtOneRupee.Text = (Convert.ToInt32(txtOneRupee.Text == "" ? "0" : txtOneRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_ONE") as Label).Text)) + "";
                }
            }
            if (ViewState["SelectedPickups"] != "")
            {
                selectedTable = (DataTable)ViewState["SelectedPickups"];
            }

            foreach (GridViewRow Rows in GridSelected.Rows)
            {
                if (Rows.Cells[0].Text != "No Records Found")
                {
                    txtThousandRupee.Text = (Convert.ToInt32(txtThousandRupee.Text == "" ? "0" : txtThousandRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_note_1000") as Label).Text)) + "";
                    txtFiveHundredRupee.Text = (Convert.ToInt32(txtFiveHundredRupee.Text == "" ? "0" : txtFiveHundredRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_note_500") as Label).Text)) + "";
                    txtHundredRupee.Text = (Convert.ToInt32(txtHundredRupee.Text == "" ? "0" : txtHundredRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_note_100") as Label).Text)) + "";
                    txtFiftyRupee.Text = (Convert.ToInt32(txtFiftyRupee.Text == "" ? "0" : txtFiftyRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_note_50") as Label).Text)) + "";
                    txtTwentyRupee.Text = (Convert.ToInt32(txtTwentyRupee.Text == "" ? "0" : txtTwentyRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_note_20") as Label).Text)) + "";
                    txtTenRupee.Text = (Convert.ToInt32(txtTenRupee.Text == "" ? "0" : txtTenRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_note_10") as Label).Text)) + "";
                    txtFiveRupee.Text = (Convert.ToInt32(txtFiveRupee.Text == "" ? "0" : txtFiveRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_note_5") as Label).Text)) + "";
                    txtTwoRupee.Text = (Convert.ToInt32(txtTwoRupee.Text == "" ? "0" : txtTwoRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_note_2") as Label).Text)) + "";
                    txtOneRupee.Text = (Convert.ToInt32(txtOneRupee.Text == "" ? "0" : txtOneRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_note_1") as Label).Text)) + "";

                    txt10Coin.Text = (Convert.ToInt32(txt10Coin.Text == "" ? "0" : txt10Coin.Text) + Convert.ToInt32((Rows.FindControl("lbl_coin_10") as Label).Text)) + "";
                    txt5Coin.Text = (Convert.ToInt32(txt5Coin.Text == "" ? "0" : txt5Coin.Text) + Convert.ToInt32((Rows.FindControl("lbl_coin_5") as Label).Text)) + "";
                    txt2Coin.Text = (Convert.ToInt32(txt2Coin.Text == "" ? "0" : txt2Coin.Text) + Convert.ToInt32((Rows.FindControl("lbl_coin_2") as Label).Text)) + "";
                    txt1Coin.Text = (Convert.ToInt32(txt1Coin.Text == "" ? "0" : txt1Coin.Text) + Convert.ToInt32((Rows.FindControl("lbl_coin_1") as Label).Text)) + "";
                    txt50paisa.Text = (Convert.ToInt32(txt50paisa.Text == "" ? "0" : txt50paisa.Text) + Convert.ToInt32((Rows.FindControl("lbl_coin_050") as Label).Text)) + "";
                    txt25paisa.Text = (Convert.ToInt32(txt25paisa.Text == "" ? "0" : txt25paisa.Text) + Convert.ToInt32((Rows.FindControl("lbl_coin_025") as Label).Text)) + "";
                    txt20paisa.Text = (Convert.ToInt32(txt20paisa.Text == "" ? "0" : txt20paisa.Text) + Convert.ToInt32((Rows.FindControl("lbl_coin_020") as Label).Text)) + "";
                    txt10paisa.Text = (Convert.ToInt32(txt10paisa.Text == "" ? "0" : txt10paisa.Text) + Convert.ToInt32((Rows.FindControl("lbl_coin_010") as Label).Text)) + "";
                    txt5paisa.Text = (Convert.ToInt32(txt5paisa.Text == "" ? "0" : txt5paisa.Text) + Convert.ToInt32((Rows.FindControl("lbl_coin_005") as Label).Text)) + "";
                    txt1Paisa.Text = (Convert.ToInt32(txt1Paisa.Text == "" ? "0" : txt1Paisa.Text) + Convert.ToInt32((Rows.FindControl("lbl_coin_001") as Label).Text)) + "";

                    _pickupcdpids = _pickupcdpids + (Rows.FindControl("lblcdpid") as Label).Text + ",";
                }
            }
        }
        if (ViewState["BurialSelectedPickups"] != "")
        {
            foreach (GridViewRow Rows in GrdBurialSelected.Rows)
            {
                CheckBox chk = (Rows.FindControl("CheckRowBurSelected") as CheckBox);
                if (chk.Checked == true)
                {
                    txtThousandRupee.Text = (Convert.ToInt32(txtThousandRupee.Text == "" ? "0" : txtThousandRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_note_1000") as Label).Text)) + "";
                    txtFiveHundredRupee.Text = (Convert.ToInt32(txtFiveHundredRupee.Text == "" ? "0" : txtFiveHundredRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_note_500") as Label).Text)) + "";
                    txtHundredRupee.Text = (Convert.ToInt32(txtHundredRupee.Text == "" ? "0" : txtHundredRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_note_100") as Label).Text)) + "";
                    txtFiftyRupee.Text = (Convert.ToInt32(txtFiftyRupee.Text == "" ? "0" : txtFiftyRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_note_50") as Label).Text)) + "";
                    txtTwentyRupee.Text = (Convert.ToInt32(txtTwentyRupee.Text == "" ? "0" : txtTwentyRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_note_20") as Label).Text)) + "";
                    txtTenRupee.Text = (Convert.ToInt32(txtTenRupee.Text == "" ? "0" : txtTenRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_note_10") as Label).Text)) + "";
                    txtFiveRupee.Text = (Convert.ToInt32(txtFiveRupee.Text == "" ? "0" : txtFiveRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_note_5") as Label).Text)) + "";
                    txtTwoRupee.Text = (Convert.ToInt32(txtTwoRupee.Text == "" ? "0" : txtTwoRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_note_2") as Label).Text)) + "";
                    txtOneRupee.Text = (Convert.ToInt32(txtOneRupee.Text == "" ? "0" : txtOneRupee.Text) + Convert.ToInt32((Rows.FindControl("lbl_note_1") as Label).Text)) + "";

                    txt10Coin.Text = (Convert.ToInt32(txt10Coin.Text == "" ? "0" : txt10Coin.Text) + Convert.ToInt32((Rows.FindControl("lbl_coin_10") as Label).Text)) + "";
                    txt5Coin.Text = (Convert.ToInt32(txt5Coin.Text == "" ? "0" : txt5Coin.Text) + Convert.ToInt32((Rows.FindControl("lbl_coin_5") as Label).Text)) + "";
                    txt2Coin.Text = (Convert.ToInt32(txt2Coin.Text == "" ? "0" : txt2Coin.Text) + Convert.ToInt32((Rows.FindControl("lbl_coin_2") as Label).Text)) + "";
                    txt1Coin.Text = (Convert.ToInt32(txt1Coin.Text == "" ? "0" : txt1Coin.Text) + Convert.ToInt32((Rows.FindControl("lbl_coin_1") as Label).Text)) + "";
                    txt50paisa.Text = (Convert.ToInt32(txt50paisa.Text == "" ? "0" : txt50paisa.Text) + Convert.ToInt32((Rows.FindControl("lbl_coin_050") as Label).Text)) + "";
                    txt25paisa.Text = (Convert.ToInt32(txt25paisa.Text == "" ? "0" : txt25paisa.Text) + Convert.ToInt32((Rows.FindControl("lbl_coin_025") as Label).Text)) + "";
                    txt20paisa.Text = (Convert.ToInt32(txt20paisa.Text == "" ? "0" : txt20paisa.Text) + Convert.ToInt32((Rows.FindControl("lbl_coin_020") as Label).Text)) + "";
                    txt10paisa.Text = (Convert.ToInt32(txt10paisa.Text == "" ? "0" : txt10paisa.Text) + Convert.ToInt32((Rows.FindControl("lbl_coin_010") as Label).Text)) + "";
                    txt5paisa.Text = (Convert.ToInt32(txt5paisa.Text == "" ? "0" : txt5paisa.Text) + Convert.ToInt32((Rows.FindControl("lbl_coin_005") as Label).Text)) + "";
                    txt1Paisa.Text = (Convert.ToInt32(txt1Paisa.Text == "" ? "0" : txt1Paisa.Text) + Convert.ToInt32((Rows.FindControl("lbl_coin_001") as Label).Text)) + "";

                    _pickupcdpids = _pickupcdpids + (Rows.FindControl("lblcdpid") as Label).Text + ",";
                }
            }
        }
        lblThousandRupee.Text = Convert.ToInt64(txtThousandRupee.Text) * 1000 + "";
        lblFiveHundredRupee.Text = Convert.ToInt64(txtFiveHundredRupee.Text) * 500 + "";
        lblHundredRupee.Text = Convert.ToInt64(txtHundredRupee.Text) * 100 + "";
        lblFiftyRupee.Text = Convert.ToInt64(txtFiftyRupee.Text) * 50 + "";
        lblTwentyRupee.Text = Convert.ToInt64(txtTwentyRupee.Text) * 20 + "";
        lblTenRupee.Text = Convert.ToInt64(txtTenRupee.Text) * 10 + "";
        lblFiveRupee.Text = Convert.ToInt64(txtFiveRupee.Text) * 5 + "";
        lblTwoRupee.Text = Convert.ToInt64(txtTwoRupee.Text) * 2 + "";
        lblOneRupee.Text = Convert.ToInt64(txtOneRupee.Text) * 1 + "";

        txtTotalNoteAmt.Text = (Convert.ToInt64(lblThousandRupee.Text) + Convert.ToInt64(lblFiveHundredRupee.Text) + Convert.ToInt64(lblHundredRupee.Text) + Convert.ToInt64(lblFiftyRupee.Text) + Convert.ToInt64(lblTwentyRupee.Text) + Convert.ToInt64(lblTenRupee.Text) + Convert.ToInt64(lblFiveRupee.Text) + Convert.ToInt64(lblTwoRupee.Text) + Convert.ToInt64(lblOneRupee.Text)) + "";

        lbl10Coin.Text = Convert.ToInt32(txt10Coin.Text) * 10 + "";
        lbl5Coin.Text = Convert.ToInt32(txt5Coin.Text) * 5 + "";
        lbl2Coin.Text = Convert.ToInt32(txt2Coin.Text) * 2 + "";
        lbl1Coin.Text = Convert.ToInt32(txt1Coin.Text) * 1 + "";
        lbl50paisa.Text = Convert.ToInt32(txt50paisa.Text) * 0.50 + "";
        lbl25paisa.Text = Convert.ToInt32(txt25paisa.Text) * 0.25 + "";
        lbl20paisa.Text = Convert.ToInt32(txt20paisa.Text) * 0.20 + "";
        lbl10paisa.Text = Convert.ToInt32(txt10paisa.Text) * 0.10 + "";
        lbl5paisa.Text = Convert.ToInt32(txt5paisa.Text) * 0.05 + "";
        lbl1Paisa.Text = Convert.ToInt32(txt1Paisa.Text) * 0.01 + "";

        txtTotalCoinAmt.Text = (Convert.ToDecimal(lbl10Coin.Text) + Convert.ToDecimal(lbl5Coin.Text) + Convert.ToDecimal(lbl2Coin.Text) + Convert.ToDecimal(lbl1Coin.Text) + Convert.ToDecimal(lbl50paisa.Text) + Convert.ToDecimal(lbl25paisa.Text) + Convert.ToDecimal(lbl20paisa.Text) + Convert.ToDecimal(lbl10paisa.Text) + Convert.ToDecimal(lbl5paisa.Text) + Convert.ToDecimal(lbl1Paisa.Text)) + "";


        DepositTotalAmount.Text = (Convert.ToDecimal(txtTotalNoteAmt.Text) + Convert.ToDecimal(txtTotalCoinAmt.Text)) + "";

        txtThousandRupee_P.Text = txtThousandRupee.Text;
        txtFiveHundredRupee_P.Text = txtFiveHundredRupee.Text;
        txtHundredRupee_P.Text = txtHundredRupee.Text;
        txtFiftyRupee_P.Text = txtFiftyRupee.Text;
        txtTwentyRupee_P.Text = txtTwentyRupee.Text;
        txtTenRupee_P.Text = txtTenRupee.Text;
        txtFiveRupee_P.Text = txtFiveRupee.Text;
        txtTwoRupee_P.Text = txtTwoRupee.Text;
        txtOneRupee_P.Text = txtOneRupee.Text;

        txt10Coin_P.Text = txt10Coin.Text;
        txt5Coin_P.Text = txt5Coin.Text;
        txt2Coin_P.Text = txt2Coin.Text;
        txt1Coin_P.Text = txt1Coin.Text;
        txt50paisa_P.Text = txt50paisa.Text;
        txt25paisa_P.Text = txt25paisa.Text;
        txt20paisa_P.Text = txt20paisa.Text;
        txt10paisa_P.Text = txt10paisa.Text;
        txt5paisa_P.Text = txt5paisa.Text;

        txt1Paisa_P.Text = txt1Paisa.Text;
        PhysicalTotalAmount.Text = (Convert.ToDecimal(txtThousandRupee_P.Text) * 1000 + Convert.ToDecimal(txtFiveHundredRupee_P.Text) * 500 + Convert.ToDecimal(txtHundredRupee_P.Text) * 100 + Convert.ToDecimal(txtFiftyRupee_P.Text) * 50 + Convert.ToDecimal(txtTwentyRupee_P.Text) * 20 + Convert.ToDecimal(txtTenRupee_P.Text) * 10 + Convert.ToDecimal(txtFiveRupee_P.Text) * 5 + Convert.ToDecimal(txtTwoRupee_P.Text) * 2 + Convert.ToDecimal(txtOneRupee_P.Text) * 1 + Convert.ToDecimal(txt10Coin_P.Text) * 10 + Convert.ToDecimal(txt5Coin_P.Text) * 5 + Convert.ToDecimal(txt2Coin_P.Text) * 2 + Convert.ToDecimal(txt1Coin_P.Text) * 1 + (Convert.ToDecimal(txt50paisa_P.Text) * (1 / 2)) + Convert.ToDecimal(txt25paisa_P.Text) * (1 / 4) + (Convert.ToDecimal(txt20paisa_P.Text) * (1 / 5)) + (Convert.ToDecimal(txt10paisa_P.Text) * (1 / 10)) + (Convert.ToDecimal(txt5paisa_P.Text) * (1 / 20)) + (Convert.ToDecimal(txt1Paisa_P.Text) * (1 / 100))) + "";
        txtTotalNoteAmt_P.Text = (Convert.ToDecimal(txtThousandRupee_P.Text) * 1000 + Convert.ToDecimal(txtFiveHundredRupee_P.Text) * 500 + Convert.ToDecimal(txtHundredRupee_P.Text) * 100 + Convert.ToDecimal(txtFiftyRupee_P.Text) * 50 + Convert.ToDecimal(txtTwentyRupee_P.Text) * 20 + Convert.ToDecimal(txtTenRupee_P.Text) * 10 + Convert.ToDecimal(txtFiveRupee_P.Text) * 5 + Convert.ToDecimal(txtTwoRupee_P.Text) * 2 + Convert.ToDecimal(txtOneRupee_P.Text) * 1) + "";


        //   PhysicalTotalAmount.Text = (Convert.ToDecimal(txtThousandRupee_P.Text) * 1000 + Convert.ToDecimal(txtFiveHundredRupee_P.Text) * 500 + Convert.ToDecimal(txtHundredRupee_P.Text) * 100 + Convert.ToDecimal(txtFiftyRupee_P.Text) * 50 + Convert.ToDecimal(txtTwentyRupee_P.Text) * 20 + Convert.ToDecimal(txtTenRupee_P.Text) * 10 + Convert.ToDecimal(txtFiveRupee_P.Text) * 5 + Convert.ToDecimal(txtTwoRupee_P.Text) * 2 + Convert.ToDecimal(txtOneRupee_P.Text) * 1 + Convert.ToDecimal(txt10Coin_P.Text == "" ? "0" : txt10Coin_P.Text) * 10 + Convert.ToDecimal(txt5Coin_P.Text == "" ? "0" : txt5Coin_P.Text) * 5 + Convert.ToDecimal(txt2Coin_P.Text == "" ? "0" : txt2Coin_P.Text) * 2 + Convert.ToDecimal(txt1Coin_P.Text == "" ? "0" : txt1Coin_P.Text) * 1) + "";
        lblShortage.Text = (Convert.ToDecimal(DepositTotalAmount.Text) - Convert.ToDecimal(PhysicalTotalAmount.Text)) + "";

        //}
    }

    protected void btnCancel2_Click(object sender, EventArgs e)
    {
        // ModalPopupPendingPickups.Show();
    }
    protected void btnCancel3_Click(object sender, EventArgs e)
    {
        // ModalPopupPendingPickups.Show();
    }

    protected void CheckRowBurSelected_OnCheckedChanged(object sender, EventArgs e)
    {

    }
    protected void btnDiscrPickups_Click(object sender, EventArgs e)
    {


        //ViewState["DiscrPendingPickups"] = "";
        // ViewState["DiscrSelectedPickups"] = "";
        if (string.IsNullOrEmpty(Session["branchids"] + ""))
        {
            Session["branchids"] = "1,41,3,66,7,8,9,4,5,10,11,77,9,11,15,45,56,76,23";
            branchids = Session["branchids"] + "";
        }
        else
        {
            branchids = Session["branchids"] + "";
        }



        FillDiscrBranch(branchids);
        Branch_Discr.Text = _branchname;
        DiscrFromDate.Text = Convert.ToDateTime(_RunDate).ToString("dd/MM/yyyy");
        DiscrTodate.Text = Convert.ToDateTime(_RunDate).ToString("dd/MM/yyyy");
        objCDP = new CDPService();
        DataSet discr_ds = objCDP.PendingDiscrepancy_Burial(_RunDate, _RunDate, _branchid);

        if (discr_ds.Tables[0].Rows.Count > 0)
        {
            ViewState["DiscrPendingPickups"] = discr_ds.Tables[0];
            gridDiscrPickups.DataSource = discr_ds;
            gridDiscrPickups.DataBind();



            DataTable dTable = CreateDiscrDataTable();
            gridDiscrSelected.DataSource = dTable;
            gridDiscrSelected.DataBind();


            ViewState["DiscrSelectedPickups"] = "";

            int columncount = gridDiscrSelected.Rows[0].Cells.Count;
            gridDiscrSelected.Rows[0].Cells.Clear();
            gridDiscrSelected.Rows[0].Cells.Add(new TableCell());
            gridDiscrSelected.Rows[0].Cells[0].ColumnSpan = columncount;
            gridDiscrSelected.Rows[0].Cells[0].Text = "No Records Found";

            if (gridDiscrSelected.Rows[0].Cells[0].Text == "No Records Found")
            {
                DataTable rightdt = discr_ds.Tables[0].Clone();
                ViewState["DiscrSelectedPickups"] = rightdt;
            }

            DataTable dTable1 = CreateDiscrDataTable();
            GridDiscrEntered.DataSource = dTable1;
            GridDiscrEntered.DataBind();



            int columncount1 = GridDiscrEntered.Rows[0].Cells.Count;
            GridDiscrEntered.Rows[0].Cells.Clear();
            GridDiscrEntered.Rows[0].Cells.Add(new TableCell());
            GridDiscrEntered.Rows[0].Cells[0].ColumnSpan = columncount1;
            GridDiscrEntered.Rows[0].Cells[0].Text = "No Records Found";

        }
        else
        {
            //0
            DataTable dTable = CreateDiscrDataTable();
            gridDiscrPickups.DataSource = dTable;
            gridDiscrPickups.DataBind();


            ViewState["DiscrPendingPickups"] = "";

            int columncount = gridDiscrPickups.Rows[0].Cells.Count;
            gridDiscrPickups.Rows[0].Cells.Clear();
            gridDiscrPickups.Rows[0].Cells.Add(new TableCell());
            gridDiscrPickups.Rows[0].Cells[0].ColumnSpan = columncount;
            gridDiscrPickups.Rows[0].Cells[0].Text = "No Records Found";

            //1
            DataTable dTable1 = CreateDiscrDataTable();
            gridDiscrSelected.DataSource = dTable1;
            gridDiscrSelected.DataBind();


            ViewState["DiscrSelectedPickups"] = "";

            int columncount1 = gridDiscrSelected.Rows[0].Cells.Count;
            gridDiscrSelected.Rows[0].Cells.Clear();
            gridDiscrSelected.Rows[0].Cells.Add(new TableCell());
            gridDiscrSelected.Rows[0].Cells[0].ColumnSpan = columncount1;
            gridDiscrSelected.Rows[0].Cells[0].Text = "No Records Found";

            //2
            DataTable dTable2 = CreateDiscrDataTable();
            GridDiscrEntered.DataSource = dTable2;
            GridDiscrEntered.DataBind();

            int columncount2 = gridDiscrSelected.Rows[0].Cells.Count;
            GridDiscrEntered.Rows[0].Cells.Clear();
            GridDiscrEntered.Rows[0].Cells.Add(new TableCell());
            GridDiscrEntered.Rows[0].Cells[0].ColumnSpan = columncount1;
            GridDiscrEntered.Rows[0].Cells[0].Text = "No Records Found";

            // ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('No pending Discrepency')", true);
        }
        if (_CDPID != "")
        {
            txtThousandRupee.Text = "0";
            txtFiveHundredRupee.Text = "0";
            txtHundredRupee.Text = "0";
            txtFiftyRupee.Text = "0";
            txtTwentyRupee.Text = "0";
            txtTenRupee.Text = "0";
            txtFiveRupee.Text = "0";
            txtTwoRupee.Text = "0";
            txtOneRupee.Text = "0";

            txt10Coin.Text = "0";
            txt5Coin.Text = "0";
            txt2Coin.Text = "0";
            txt1Coin.Text = "0";
            txt50paisa.Text = "0";
            txt25paisa.Text = "0";
            txt20paisa.Text = "0";
            txt10paisa.Text = "0";
            txt5paisa.Text = "0";
            txt1Paisa.Text = "0";

            objCDP = new CDPService();
            DataSet Inserted_discr_DS = objCDP.InsertedDiscrepancy_Burial(_CDPID);
            if (Inserted_discr_DS.Tables[0].Rows.Count > 0)
            {
                //  ViewState.Add("DiscrSelectedPickups",Inserted_discr_DS.Tables[0]);
                ViewState["DiscrInsertedPickups"] = Inserted_discr_DS.Tables[0];
                GridDiscrEntered.DataSource = Inserted_discr_DS;
                GridDiscrEntered.DataBind();
            }

        }
        ModalpopupDiscrPickups.Show();
    }

    private void FillDiscrBranch(string branchids)
    {
        objCDP = new CDPService();
        SqlDataReader drBranch = objCDP.GetBranch(branchids);
        ddldiscrbranch.DataTextField = "branchname";
        ddldiscrbranch.DataValueField = "branchid";
        //drBranch.Read();
        ddldiscrbranch.DataSource = drBranch;
        ddldiscrbranch.DataBind();
        ddldiscrbranch.Items.Insert(0, new ListItem("--Select--", "0"));
        drBranch.Close();
        objCDP = null;
    }
    protected void gridDiscrPickups_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            (e.Row.FindControl("txt_THOUSAND") as TextBox).Attributes.Add("OnKeypress", ONLY_NUMBER);
            (e.Row.FindControl("txt_FIVEHUNDRED") as TextBox).Attributes.Add("OnKeypress", ONLY_NUMBER);
            (e.Row.FindControl("txt_HUNDRED") as TextBox).Attributes.Add("OnKeypress", ONLY_NUMBER);
            (e.Row.FindControl("txt_FIFTY") as TextBox).Attributes.Add("OnKeypress", ONLY_NUMBER);
            (e.Row.FindControl("txt_TWENTY") as TextBox).Attributes.Add("OnKeypress", ONLY_NUMBER);
            (e.Row.FindControl("txt_TEN") as TextBox).Attributes.Add("OnKeypress", ONLY_NUMBER);
            (e.Row.FindControl("txt_FIVE") as TextBox).Attributes.Add("OnKeypress", ONLY_NUMBER);
            (e.Row.FindControl("txt_TWO") as TextBox).Attributes.Add("OnKeypress", ONLY_NUMBER);
            (e.Row.FindControl("txt_ONE") as TextBox).Attributes.Add("OnKeypress", ONLY_NUMBER);


            (e.Row.FindControl("txt_THOUSAND") as TextBox).Text = "0";
            (e.Row.FindControl("txt_FIVEHUNDRED") as TextBox).Text = "0";
            (e.Row.FindControl("txt_HUNDRED") as TextBox).Text = "0";
            (e.Row.FindControl("txt_FIFTY") as TextBox).Text = "0";
            (e.Row.FindControl("txt_TWENTY") as TextBox).Text = "0";
            (e.Row.FindControl("txt_TEN") as TextBox).Text = "0";
            (e.Row.FindControl("txt_FIVE") as TextBox).Text = "0";
            (e.Row.FindControl("txt_TWO") as TextBox).Text = "0";
            (e.Row.FindControl("txt_ONE") as TextBox).Text = "0";

        }
    }
    protected void gridDiscrPickups_RowEditing(object sender, GridViewEditEventArgs e)
    {
        string remaining_amt = (gridDiscrPickups.FindControl("lbl_Remaining_Amt") as Label).Text;

        string _1000 = (gridDiscrPickups.FindControl("txt_THOUSAND") as TextBox).Text;
        string _500 = (gridDiscrPickups.FindControl("txt_FIVEHUNDRED") as TextBox).Text;
        string _100 = (gridDiscrPickups.FindControl("txt_HUNDRED") as TextBox).Text;
        string _50 = (gridDiscrPickups.FindControl("txt_FIFTY") as TextBox).Text;
        string _20 = (gridDiscrPickups.FindControl("txt_TWENTY") as TextBox).Text;
        string _10 = (gridDiscrPickups.FindControl("txt_TEN") as TextBox).Text;
        string _5 = (gridDiscrPickups.FindControl("txt_FIVE") as TextBox).Text;
        string _2 = (gridDiscrPickups.FindControl("txt_TWO") as TextBox).Text;
        string _1 = (gridDiscrPickups.FindControl("txt_ONE") as TextBox).Text;

        double total = 0;
        total = Convert.ToDouble(_1000 == "" ? "0" : _1000) + Convert.ToDouble(_500 == "" ? "0" : _500) + Convert.ToDouble(_100 == "" ? "0" : _100) + Convert.ToDouble(_50 == "" ? "0" : _50) + Convert.ToDouble(_20 == "" ? "0" : _20) + Convert.ToDouble(_10 == "" ? "0" : _10) + Convert.ToDouble(_5 == "" ? "0" : _5) + Convert.ToDouble(_2 == "" ? "0" : _2) + Convert.ToDouble(_1 == "" ? "0" : _1);

        if (total > Convert.ToDouble(remaining_amt))
        {
            ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "Amount cannot be greater than remaining Amount", true);
        }
    }
    protected void txt_THOUSAND_OnTextChanged(object sender, EventArgs e)
    {
        // int i = gridDiscrPickups.in ;
        TextBox tb = (TextBox)sender;
        GridViewRow gvr = (GridViewRow)tb.Parent.Parent;
        int i = gvr.RowIndex;

        string remaining_amt = (gridDiscrPickups.Rows[i].FindControl("lbl_Remaining_Amt") as Label).Text;

        string _1000 = (gridDiscrPickups.Rows[i].FindControl("txt_THOUSAND") as TextBox).Text;
        string _500 = (gridDiscrPickups.Rows[i].FindControl("txt_FIVEHUNDRED") as TextBox).Text;
        string _100 = (gridDiscrPickups.Rows[i].FindControl("txt_HUNDRED") as TextBox).Text;
        string _50 = (gridDiscrPickups.Rows[i].FindControl("txt_FIFTY") as TextBox).Text;
        string _20 = (gridDiscrPickups.Rows[i].FindControl("txt_TWENTY") as TextBox).Text;
        string _10 = (gridDiscrPickups.Rows[i].FindControl("txt_TEN") as TextBox).Text;
        string _5 = (gridDiscrPickups.Rows[i].FindControl("txt_FIVE") as TextBox).Text;
        string _2 = (gridDiscrPickups.Rows[i].FindControl("txt_TWO") as TextBox).Text;
        string _1 = (gridDiscrPickups.Rows[i].FindControl("txt_ONE") as TextBox).Text;

        double total = 0;
        total = Convert.ToDouble(_1000 == "" ? "0" : _1000) * 1000 + Convert.ToDouble(_500 == "" ? "0" : _500) * 500 + Convert.ToDouble(_100 == "" ? "0" : _100) * 100 + Convert.ToDouble(_50 == "" ? "0" : _50) * 50 + Convert.ToDouble(_20 == "" ? "0" : _20) * 20 + Convert.ToDouble(_10 == "" ? "0" : _10) * 10 + Convert.ToDouble(_5 == "" ? "0" : _5) * 5 + Convert.ToDouble(_2 == "" ? "0" : _2) * 2 + Convert.ToDouble(_1 == "" ? "0" : _1) * 1;

        if (total > Convert.ToDouble(remaining_amt))
        {
            //ErrorMessage.Visible = true ;

            // ErrorMessage.Text = "Amount cannot be greater than remaining Amount";
            //  ErrorMessage.ForeColor = System.Drawing.Color.Red;
            //  ScriptManager.RegisterStartupScript (Page, GetType(), "alert", "alert('Amount cannot be greater than remaining Amount');", true);
            //ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('Amount cannot be greater than remaining Amount');", true);
            tb.Text = "0";
        }


        if (gridDiscrSelected.Rows[0].Cells[0].Text == "No Records Found")
        {
            int columncount = gridDiscrSelected.Rows[0].Cells.Count;
            gridDiscrSelected.Rows[0].Cells.Clear();
            gridDiscrSelected.Rows[0].Cells.Add(new TableCell());
            gridDiscrSelected.Rows[0].Cells[0].ColumnSpan = columncount;
            gridDiscrSelected.Rows[0].Cells[0].Text = "No Records Found";

        }
        if (GridDiscrEntered.Rows[0].Cells[0].Text == "No Records Found")
        {
            int columncount = GridDiscrEntered.Rows[0].Cells.Count;
            GridDiscrEntered.Rows[0].Cells.Clear();
            GridDiscrEntered.Rows[0].Cells.Add(new TableCell());
            GridDiscrEntered.Rows[0].Cells[0].ColumnSpan = columncount;
            GridDiscrEntered.Rows[0].Cells[0].Text = "No Records Found";

        }
        ModalpopupDiscrPickups.Show();
    }
    protected void btnUpload_Submit_Click(object sender, EventArgs e)
    {
        if (upldImage.HasFile)
        {
            string ss = Path.GetFileName(upldImage.FileName);
            objCDP = new CDPService();
            DataSet dsAddress = objCDP.GetAddress();
            if (dsAddress.Tables[0].Rows.Count > 0)
            {
                string IP = dsAddress.Tables[0].Rows[0]["Value"].ToString();
                string Phy_Path = dsAddress.Tables[0].Rows[0]["PhysicalPath"].ToString();
                string[] vir_path = Phy_Path.Split('\\');
                string virtualpath = vir_path[3];



                string path = " \\\\10.195.20.15\\D:\\CDPImage\\CDPImage\\Photo\\" + upldImage.FileName;
                upldImage.SaveAs(path);

            }

        }


    }
    protected void BtnUploadImage_Click(object sender, EventArgs e)
    {
        listofimage.Text = "";
        ModalPopupUploadPImage.Show();
    }

    protected void ddlBankAccno_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlBankAccno.SelectedIndex >= 0 && _branchid != 0)
        {
            objCDP = new CDPService();
            DataTable dtbrdetails = objCDP.GetBurialbankbrinksbranchdetail(_branchid, Convert.ToInt32(ddlBankAccno.SelectedItem.Value));

            ddlDepositbankbranch.DataSource = dtbrdetails;
            ddlDepositbankbranch.DataTextField = "location";
            ddlDepositbankbranch.DataValueField = "burialbankbranchid";
            ddlDepositbankbranch.DataBind();
            ddlDepositbankbranch.Items.Insert(0, new ListItem("--Select--", "0"));
            if (dtbrdetails.Rows.Count == 1)
            {
                ddlDepositbankbranch.SelectedIndex = 1;
            }
            else
            {
                ddlDepositbankbranch.SelectedIndex = 0;
            }


        }
        else
        {
            ddlDepositbankbranch.DataSource = null;
            ddlDepositbankbranch.DataTextField = "location";
            ddlDepositbankbranch.DataValueField = "burialbankbranchid";
            ddlDepositbankbranch.DataBind();
            ddlDepositbankbranch.Items.Insert(0, new ListItem("--Select--", "0"));
            ddlDepositbankbranch.SelectedIndex = 0;
        }
    }
    private DataTable CreateMoveDataTable()
    {
        DataTable dTable = new DataTable();
        dTable.Columns.Add("cdpid");
        dTable.Columns.Add("StopClientCodeId");
        dTable.Columns.Add("ClientCode");
        dTable.Columns.Add("stopname");
        dTable.Columns.Add("depslipno");
        dTable.Columns.Add("sealno");
        dTable.Columns.Add("pickupamount");
   

        dTable.Rows.Add(dTable.NewRow());
        return dTable;
    }
    protected void btnMoveCC_Click(object sender, EventArgs e)
    {
        Boolean moveflg = false;
        if (ddltoClientCode.SelectedIndex>0)
        {
            StringBuilder cdpids = new StringBuilder();

            foreach (GridViewRow row in GridMoveCC.Rows)
	        {
                CheckBox chk = (row.FindControl("CheckRowMove") as CheckBox);
                if (chk != null && chk.Checked )
                {
                    moveflg = true;
                    cdpids.Append((row.FindControl("lblCdpid") as Label).Text);
                    cdpids.Append(",");
                }
	        }
            if (moveflg == true)
            {
                objCDP = new CDPService();
                string res= objCDP.MoveClientCode(Convert.ToInt32(ddltoClientCode.SelectedValue), cdpids.ToString());
                moveflg = false;
                if (res == "0")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Client Code Changed Successfully');", true);
                    FilllistStopNames(_Br, _Dt, _billtocust, _cust, _routeid, _stopnm, _Depslip, _scrachno, _pickamount, _sealnum, _flag );
                    //FilllistStopNames(_StopsQuery, _depquery, _flag);
                    PickUpDetailsCDP();
                    ModalpoupMove.Hide();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Contact Admin.');", true);
                    ModalpoupMove.Show();
                }
            }
            else
            {
                //ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Select Data');", true);
                ModalpoupMove.Show();
            }
            
        }
        else
        {
            //ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please select Client Code.');", true);
            ModalpoupMove.Show();
        }
       
    }
    protected void btnMove_Click(object sender, EventArgs e)
    {
        objCDP = null;
        objCDP = new CDPService();
        if (ddlFrmClientCode.Items.Count > 0)
        {
            ddlFrmClientCode.Items.Clear();
            ddlFrmClientCode.Items.Insert(0, new ListItem(_ClientCode + "", _Stopclientcodeid + ""));
        }
        else
        {
            ddlFrmClientCode.Items.Insert(0, new ListItem(_ClientCode + "", _Stopclientcodeid + ""));
        }
      

        DataTable dtcc1 = objCDP.GetStopClientCode(_StopId);
        
            DataRow[] dr;
            dr = dtcc1.Select(" Stopclientcodeid = '"+ddlFrmClientCode.SelectedValue+"'");
            dtcc1.Rows.Remove(dr[0]);
       
        

            ddltoClientCode.DataSource = dtcc1;
        
            ddltoClientCode.DataTextField = "ClientCode";
            ddltoClientCode.DataValueField = "StopClientCodeId";
            ddltoClientCode.DataBind();
            ddltoClientCode.Items.Insert(0,new ListItem("--Select--","0"));
            ddltoClientCode.SelectedIndex = 0;
        
       

        DataTable dtcc = objCDP.GetStopWiseClientCode(_StopId, _Dailyrunstopid, _Stopclientcodeid);
        if (dtcc.Rows.Count > 0)
        {
            GridMoveCC.DataSource = dtcc;
            GridMoveCC.DataBind();

        }
        else
        {
           DataTable dt= CreateMoveDataTable();
           GridMoveCC.DataSource = dt;
           GridMoveCC.DataBind();

           int columncount = GridMoveCC.Rows[0].Cells.Count;
           GridMoveCC.Rows[0].Cells.Clear();
           GridMoveCC.Rows[0].Cells.Add(new TableCell());
           GridMoveCC.Rows[0].Cells[0].ColumnSpan = columncount;
           GridMoveCC.Rows[0].Cells[0].Text = "No Records Found";

        }
        ModalpoupMove.Show();
    }
    protected void btnAddDiscr_Click(object sender, EventArgs e)
    {
        _View_Discrepancy = true;
        _ADDDISCRFLAG = true;
        lblbranchname.Text = _branchname;
        LblBillingCust.Text = _Billtocustomername;
        LblServiseCust.Text = _ServiceCustomer;
        Lblstopid.Text = _Stopname;
        Lblpickupdate.Text = Convert.ToDateTime(_Arrivaldate).ToString("dd/MM/yyyy");
        LblDepNo.Text = txtDepSlipNo_PickupNB.Text;
        LblSealNo.Text = txtSealno_PickupNB.Text;
        LblActualamount.Text = PhysicalTotalAmount.Text;
        LblSlipAmt.Text = DepositTotalAmount.Text;
        lblDiff.ForeColor = System.Drawing.Color.Red;
        lblDiff.Text = (Convert.ToDecimal(DepositTotalAmount.Text) - Convert.ToDecimal(PhysicalTotalAmount.Text)) + "";


        ModalPopupHdnDiscr.Show();
        
        
    }
}