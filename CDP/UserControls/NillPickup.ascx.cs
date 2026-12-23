using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

public partial class UserControls_NillPickup : System.Web.UI.UserControl
{
    public bool _editasp;
        public string Status;
    public bool btnbulkdep = false;
    public string depslipnoall;
    public bool btnillstatus;
    CDPService objCDP;
    DateTime ADatet, DDatet;
    StopEntry data;
    string txtamt, tparri, datepickdep, tpdep, billtocustomer, cmbservicetype, txtkm, txtchallanno, tbstopName, txtdepslipno, txtscratchno, txtsealno;
    string datepickarri;
    #region Properties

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

       public int? _StopId
    {
        get
        {
            if (ViewState["Stopid"] != null )
            {
                return Convert.ToInt32(ViewState["Stopid"]);
            }
            else
            {
                return null;
            }
        }
        set { ViewState["Stopid"]= value  ;} 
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
    public int _Vehicleid
    {
        get { return Convert.ToInt32(ViewState["Vehicleid"]); }
        set { ViewState["Vehicleid"] = value; }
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
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void btnSave_nillPickup_Click(object sender, EventArgs e)
    {
      
        datepickarri = DateTime.ParseExact((Parent.FindControl("UserHeaderdetails").FindControl("txtArrivalTime") as TextBox).Text, "dd/MM/yyyy", null).ToString("MM/dd/yyyy");
        tparri = (Parent.FindControl("UserHeaderdetails").FindControl("txtArrivalhoursecond") as TextBox).Text;
        datepickdep = DateTime.ParseExact((Parent.FindControl("UserHeaderdetails").FindControl("txtDepartureTime") as TextBox).Text, "dd/MM/yyyy", null).ToString("MM/dd/yyyy");
        tpdep = (Parent.FindControl("UserHeaderdetails").FindControl("txtDeparturehoursecond") as TextBox).Text;
        billtocustomer = (Parent.FindControl("ddlBillingCustomer") as DropDownList).SelectedValue;
        cmbservicetype = (Parent.FindControl("UserHeaderdetails").FindControl("ddlServiceType_Header") as DropDownList).SelectedValue;
        txtkm = (Parent.FindControl("UserHeaderdetails").FindControl("txtKm") as TextBox).Text;
        txtamt = (Parent.FindControl("UserHeaderdetails").FindControl("txtLibilityAmount") as TextBox).Text;
        txtamt = txtamt == string.Empty || txtamt == null ? "0.00" : txtamt;
        txtchallanno = txtChallanNo_NillPickup.Text;
        tbstopName = (Parent.FindControl("lblStopName2") as Label).Text;
        txtdepslipno = txtDepSipNo_NillPickup.Text;
        txtscratchno = txtScratchNo_NillPickup.Text;
        txtsealno = txtSealNo_NillPickup.Text;
        cmbservicetype = (Parent.FindControl("UserHeaderdetails").FindControl("ddlServiceType_Header") as DropDownList).SelectedValue;

          _branchid = Convert.ToInt32((Parent.FindControl("ddlBranch") as DropDownList).SelectedValue);
          if (_branchid == 0)
          {
              ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Select Branch.');", true);
          }
          else
          {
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
                                              if (txtdepslipno.Length > 0)
                                              {
                                                  if (txtdepslipno.Length >= _Mindepsliplength)
                                                  {
                                                      if (txtscratchno.Length > 0)
                                                      {
                                                          if (ddl_Reason_NillPickup.SelectedIndex > 0)
                                                          {
                                                              if (txtRemarks_NillPickup.Text.Length > 0)
                                                              {
                                                                  if (Convert.ToInt32(cmbservicetype) >= 0)
                                                                  {
                                                                      btnillstatus = true;
                                                                      if (Convert.ToInt32(_IsClose) == 1)
                                                                      {
                                                                          btnnillpickup();
                                                                      }
                                                                      else
                                                                      {
                                                                          depslipnoall = txtDepSipNo_NillPickup.Text;
                                                                          Getprevkmreading(_Dailyrunid, _Dailyrunstopid, ADatet, DDatet, Convert.ToInt32(txtkm));

                                                                      }
                                                                  }
                                                                  else
                                                                  {
                                                                      ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please elect Service Type.');", true);
                                                                  }
                                                              }
                                                              else
                                                              {
                                                                  ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Enter Remarks.');", true);
                                                              }
                                                          }
                                                          else
                                                          {
                                                              ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Select Reason.');", true);
                                                          }
                                                      }
                                                      else
                                                      {
                                                          ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Fill ScartchCardNo.');", true);
                                                          //  txtScratchCardNo_Pickup.Focus();
                                                          //txtscratchno.Focus();

                                                      }
                                                  }
                                                  else
                                                  {
                                                      ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert(' DepslipNo Should Be Minimum " + _Mindepsliplength +" Digits. ');", true);
                                                      // txtDepSlipNo_PickupNB.Focus();
                                                      //txtdepslipno.Focus();
                                                  }
                                              }
                                              else
                                              {
                                                  ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Fill DepslipNo.');", true);
                                                  // txtDepSlipNo_PickupNB.Focus();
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
                    Getstopsatus(Convert.ToInt32(_branchid), txtDepSipNo_NillPickup.Text, _RunDate);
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
                // GetRouteSheetTimeCheck(dailyrunid, Convert.ToInt32(txtkm.Text), DDatet, ADatet, rowdatastopsnames.Dailyrunstopid, vehicleid);
            }
            else
            {


                if (ds.Tables[0].Rows.Count > 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Depslipno already Exisist ');", true);
                }
                else
                {
                    GetRouteSheetTimeCheck(_Dailyrunid, Convert.ToInt32(txtkm), DDatet, ADatet, _Dailyrunstopid, _Vehicleid);

                }
            }
        }
        else
        {
            GetRouteSheetTimeCheck(_Dailyrunid, Convert.ToInt32(txtkm), DDatet, ADatet, _Dailyrunstopid, _Vehicleid);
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
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Departure Date and Time and Km can not be greater then Routesheet Header');", true);
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Departure Date and Time and Km can not be greater or less then previous or earlier data entry date and time and Km');", true);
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
                // btnbulkevivery();

            }
            else
            {
                if (btnillstatus)
                {
                    Status = _AddEdit + "";
                    btnnillpickup();
                    btnillstatus = false;
                }
                //else if (btnCheque)
                //{
                //    btnchequeinserupadate();

                //}
                else
                {
                btncall();

                 }
            }
            GetRouteSheetAllInfo(_Dailyrunid);
        }
        else if (j == -3)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Time Already Exists');", true);

        }
        else if (j == -1)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Record Already Exists');", true);


        }
        else
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Contact Adminstrator');", true);

        }
    }


    private void btncall()
    {
        //  _Selectionchanged = (bool)ViewState["_selectionchanged"];
        Status = _AddEdit + "";
        //   var opeservice = servicetypelist.Where(o => o.servicetypeid == rowdatastopsnames.DRServicetypeid).ToList();
        //    bool servicetype = (bool)opeservice[0].@operator;


        // NotesCalculation();
        // CoinsCalculation();
        //txtpclear();
        // Editdataasp();
        //btnAddnewSeal.Enabled = true;
        // cmbservicetype.IsEnabled = true;
        data = new StopEntry();

        if (_Selectionchanged)
        {



            if (Status == "Add" && txtDepSipNo_NillPickup.ReadOnly != true)
            {

                data.StopId = Convert.ToInt32(_StopId);
                data.dailyrunstopid = Convert.ToInt32(_Dailyrunstopid);
                data.flag = "ADD";
                //CDPInsertParameter(data);
                CDPinsertchecking();




            }
        }
    }
private void CDPinsertchecking()
{
 //	throw new NotImplementedException();
} void GetRouteSheetAllInfo(string _Dailyrunid)
{
 	//throw new NotImplementedException();
} void btnnillpickup()
    {
          if (tbstopName.Length > 0)
            {
                if (txtDepSipNo_NillPickup.Text.Length > 0)
                {
                    if (txtDepSipNo_NillPickup.Text.Length >= _Mindepsliplength)
                    {
                        if (txtScratchNo_NillPickup.Text.Length > 0)
                        {
                            NillpickupStopEntry data = new NillpickupStopEntry();
                            nopickupparameters(data);
                            data.servicetypeid = Convert.ToInt32(cmbservicetype);
                            //26-11-2015******************************
                            data.reasonid = Convert.ToInt32(ddl_Reason_NillPickup.SelectedValue);
                            //26-11-2015******************************
                            if (Status == "Add" || _PickupType != 2)  // _PickupType != 2 using beacuse when user changed pickup entry after P or NOP .
                            {
                                InsertNillpickupDetails(data);

                            //    FilllistStopNames(StopsQuery, depquery, flag);

                            }

                            if ((Status == "Edit" && _PickupType == 2) || _editasp)
                            {
                                if (_editasp)
                                {
                                    //data.cdpid = row.CDPID;
                                }
                                else
                                {
                                    data.cdpid = _CdpId;
                                }
                                UpdateNillPickupDetails(data);
                            }

                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Enter Scratch Card Number. ');", true);
                           
                            txtScratchNo_NillPickup.Focus();

                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('DepslipNo Should be Minimum" + _Mindepsliplength +" Digits. ');", true);
                   
                        txtDepSipNo_NillPickup.Focus();
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Enter DepSlipNo. ');", true); 
                    txtDepSipNo_NillPickup.Focus();

                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Select StopName');", true); 
              
            }

    }

private void UpdateNillPickupDetails(NillpickupStopEntry data)
{
    objCDP = new CDPService();
   string  updateNillstatus = objCDP.UpdateNilPickUp(data);

    if (updateNillstatus == "1")
    {
        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('RECORD UPDATE SUCCESSFULLY ');", true);
        FilllistStopNames(_Br, _Dt, _billtocust, _cust, _routeid, _stopnm, _Depslip, _scrachno, _pickamount, _sealnum, _flag);
        //FilllistStopNames(_StopsQuery, _depquery, _flag);
    }
    else if (updateNillstatus == "-2")
    {
        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('DEPOSIT SLIP NO ALREAYD EXISTS ');", true);
    }
    else if (updateNillstatus == "-1")
    {
        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('DEPOSIT SLIP NO ALREAYD EXISTS');", true);

    }
}

private void FilllistStopNames(int _Br, string _Dt, string _billtocust, string _cust, string _routeid, string _stopnm, string _Depslip, string _scrachno, string _pickamount, string _sealnum, string _flag)
{
    DataSet dsstopname = objCDP.GetStopsnames_NEW(_Br, _Dt, _billtocust, _cust, _routeid, _stopnm, _Depslip, _scrachno, _pickamount, _sealnum,"", _flag );
    //DataSet dsstopname = objCDP.GetStopsnames(_StopsQuery, _depquery, _flag);
    _DGStopName = dsstopname.Tables[0];
    (Parent.FindControl("GridStopName") as GridView).DataSource = _DGStopName;

    (Parent.FindControl("GridStopName") as GridView).DataBind();
}

private void InsertNillpickupDetails(NillpickupStopEntry data)
{
    objCDP = new CDPService();
    string result = objCDP.InsertNillPickupStopEntry(data);
    if (result == "1")
    {
           ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('RECORD SAVE SUCCESSFULLY ');", true);
           btnSave_nillPickup.Enabled = false;
           //rdbpickup.IsEnabled = false;
           //rdbnopickup.IsEnabled = false;
           //rdbcancelpickup.IsEnabled = false;
           //progressbar.IsBusy = false;
           //FilllistStopNames(StopsQuery, depquery, flag);
           //btnnill.IsEnabled = false;
           FilllistStopNames(_Br, _Dt, _billtocust, _cust, _routeid, _stopnm, _Depslip, _scrachno, _pickamount, _sealnum, _flag);
               //FilllistStopNames(_StopsQuery, _depquery, _flag);
               // PickUpDetailsCDP(row.Dailyrunstopid);
           
    }
    else if (result == "-2")
    {
        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('DEPOSIT SLIP NO ALREAYD EXISTS ');", true); 
    }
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
        //data.StopId = row.Stopid;
        //data.dailyrunstopid = row.Dailyrunstopid;
    }
    else
    {
        data.StopId = _StopId;
        data.dailyrunstopid = _Dailyrunstopid;
    }

    //data.pickupdate = datepick.SelectedDate.Value;
    data.pickupdate = _RunDate;
    data.depslipno = txtDepSipNo_NillPickup.Text;
    data.scratchcardno = txtScratchNo_NillPickup.Text;
    data.branchid = _branchid;
    data.sealno = txtSealNo_NillPickup.Text;
    data.addedby = Convert.ToInt32(Session["userid"]);
    data.remarks = txtRemarks_NillPickup.Text;
    data.challannumber = txtChallanNo_NillPickup.Text;
    data.uniquecode = txtUniqueCode_NillPickUp.Text;
    data.stopclientcodeid = _StopClientCodeId;
    data.subcustcodeId = _SubcustcodeId;
}
}