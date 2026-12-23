using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Hosting;
using System.Data;
using System.Data.Sql;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Configuration;
using Infragistics.Web.UI.ListControls;
using Infragistics.Web.UI.GridControls;


public partial class AddingChekInformation : System.Web.UI.Page
{
    ClsCheque cheque = new ClsCheque();
    public static int? branchid = null;
    public static int? billtocustid = null;
    public static int? custid = null;
    public static DateTime pickdate;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            lblusername.Text = Convert.ToString(Session["UserName"]);
            bindbranch();
            bindbilltocustomer();
            //bindcustomer(-1, -1);
            WDatePickerfromdate.Value = DateTime.Now.ToShortDateString();
            //bindrouteno(Convert.ToDateTime(pickdate.ToShortDateString()), Convert.ToInt32(branchid), Convert.ToInt32(custid), Convert.ToInt32(billtocustid));
            WDDrouteno.Items.Insert(0, new Infragistics.Web.UI.ListControls.DropDownItem() { Text = "", Value = "0" });
            WDDcustname.Items.Insert(0, new Infragistics.Web.UI.ListControls.DropDownItem() { Text = "", Value = "0" });
            List<Atm> _Atms = new List<Atm>();
            //wdgatm.Rows.Clear();
            //wdgatm.ClearDataSource();
            //wdgatm.DataSource = _Atms;
            //wdgatm.DataBind();
            WDDtype.SelectedItemIndex = 2;
            Wddroutetype.SelectedItemIndex = 0;
            bindreason();

            //wdgatmsnew.Rows.Clear();
            //wdgatmsnew.DataSource = _Atms;
            //wdgatmsnew.DataBind();

            List<Atm> Atms = new List<Atm>();
            
            dgvatms.DataSource = Atms;
           dgvatms.DataBind();
            //dgvatms.
           Atmsgridaddrefresh();




        }



    }


    public void bindbranch()
    {

        string branchids = (string)Session["branchids"];
        if (string.IsNullOrEmpty(branchids))
        {
            branchids = "0";
        }
        DataTable dtbranch = cheque.GetBranch(branchids);
        dtbranch.DefaultView.Sort = "branchname";
        WDDbranch.DataSource = dtbranch;
        WDDbranch.DataBind();

        //WDDbranch.Items.Add("---Select---");
        WDDbranch.Items.Insert(0, new Infragistics.Web.UI.ListControls.DropDownItem() { Text = "", Value = "0" });

        WDDbranch.SelectedValue =Convert.ToString(Session["branchid"]);
    }
    public void bindbilltocustomer()
    {
        DataTable dtbilltocustomer = cheque.GetBillcustomer();
        dtbilltocustomer.DefaultView.Sort = "billtocustomer";
        WDDbilltocust.DataSource = dtbilltocustomer;
        WDDbilltocust.DataBind();
        WDDbilltocust.Items.Insert(0, new Infragistics.Web.UI.ListControls.DropDownItem() { Text = "", Value = "0" });
        //WDDbilltocust.Items.Insert(0, "---Select---");
    }
    public void bindcustomer(int branchid, int billtocustid)
    {
        DataTable dtcustomer = cheque.Getcustomer(branchid, billtocustid);
        dtcustomer.DefaultView.Sort = "customername";
        WDDcustname.DataSource = dtcustomer;
        WDDcustname.DataBind();
        WDDcustname.Items.Insert(0, new Infragistics.Web.UI.ListControls.DropDownItem() { Text = "", Value = "0" });
        //WDDcustname.Items.Insert(0, "---Select---");
    }
    public void bindrouteno(DateTime pickupdate, int branchid, int custid, int BilltoCustID)
    {
        DataTable dtrouteno = cheque.Getrouteno(pickupdate, branchid, custid, BilltoCustID);
        dtrouteno.DefaultView.Sort = "routeid";
        WDDrouteno.DataSource = dtrouteno;
        WDDrouteno.DataBind();
        WDDrouteno.Items.Insert(0, new Infragistics.Web.UI.ListControls.DropDownItem() { Text = "", Value = "0" });



    }
    DataTable dttemp = new DataTable();
    public void bindatmlist(DateTime date, int branchid, int custid, int billtocustid, string atmnumber, int routeid, int typeid, int routeindata)
    {
        DataTable dtatmlist = cheque.GetAtmlist(date, branchid, custid, billtocustid, atmnumber, routeid, typeid, routeindata);
        //wdgatm.Rows.Clear();
        dttemp = dtatmlist.Copy();
        //wdgatm.ClearDataSource();
        //wdgatm.DataSource = dtatmlist;
        //wdgatm.DataBind();

        //wdgatmsnew.Rows.Clear();
        //wdgatmsnew.DataSource = dtatmlist;
        //wdgatmsnew.DataBind();

        ViewState["atmscount"] = dtatmlist.Rows.Count;
           dgvatms.DataSource=dtatmlist;
           dgvatms.DataBind();

    }
    public void bindreason()
    {
        string spname = "SprC_FetchReasonforDropBox";
        DataTable dtreason = cheque.ExecuteProcedurenoparams(spname);
        dtreason.DefaultView.Sort="rejectedreason";
        Wddreason.DataSource = dtreason;
        Wddreason.DataBind();
        Wddreason.Items.Insert(0, new DropDownItem() { Text = "", Value = "0" });
    }

    public void bindatmlistpending(int dailyrunatmid, DateTime rundate)
    {
        DataTable dtreason = cheque.Getspendindatmsdate(dailyrunatmid, rundate);

    }



    public class Atm
    {
        public string atmnumber { get; set; }
        public string atmid { get; set; }
        public int CheckCount { get; set; }
        public string Dropboxstatus { get; set; }
        public int routeid { get; set; }
        public string atmaddress { get; set; }
        public string branchname { get; set; }
        public string customername { get; set; }
        public string billtocustomer { get; set; }
        public DateTime rundate { get; set; }
    }

    protected void WDDbranch_SelectionChanged(object sender, Infragistics.Web.UI.ListControls.DropDownSelectionChangedEventArgs e)
    {
        if (WDDbranch.SelectedItem != null)
        {
            branchid = Convert.ToInt32(WDDbranch.SelectedItem.Value);
            bindrouteno(Convert.ToDateTime(WDatePickerfromdate.Value), Convert.ToInt32(branchid), Convert.ToInt32(custid), Convert.ToInt32(billtocustid));
            if (WDDbilltocust.SelectedItem != null)
            {

                bindcustomer(Convert.ToInt32(WDDbranch.SelectedItem.Value), Convert.ToInt32(WDDbilltocust.SelectedItem.Value));
                bindrouteno(Convert.ToDateTime(WDatePickerfromdate.Value), Convert.ToInt32(branchid), Convert.ToInt32(custid), Convert.ToInt32(billtocustid));
            }
        }
        else
        {
            branchid = null;
        }
        WDDbranch.Focus();


    }
    protected void WDDbilltocust_SelectionChanged(object sender, Infragistics.Web.UI.ListControls.DropDownSelectionChangedEventArgs e)
    {
        if (!string.IsNullOrEmpty(WDDbilltocust.SelectedValue))
        {
            billtocustid = Convert.ToInt32(WDDbilltocust.SelectedItem.Value);
            if (!string.IsNullOrEmpty(WDDbranch.SelectedValue))
            {
                bindcustomer(Convert.ToInt32(WDDbranch.SelectedItem.Value), Convert.ToInt32(WDDbilltocust.SelectedItem.Value));
                bindrouteno(Convert.ToDateTime(WDatePickerfromdate.Value), Convert.ToInt32(branchid), Convert.ToInt32(custid), Convert.ToInt32(billtocustid));
            }
        }
        else
        {
            billtocustid = null;
        }
        WDDbilltocust.Focus();
    }
    protected void WDDcustname_SelectionChanged(object sender, Infragistics.Web.UI.ListControls.DropDownSelectionChangedEventArgs e)
    {
        if (!string.IsNullOrEmpty(WDDcustname.SelectedValue))
        {

            custid = Convert.ToInt32(WDDcustname.SelectedItem.Value);
            bindrouteno(Convert.ToDateTime(WDatePickerfromdate.Value), Convert.ToInt32(branchid), Convert.ToInt32(custid), Convert.ToInt32(billtocustid));
        }
        else
        {
            custid = null;
        }
        WDDbilltocust.Focus();
    }
    protected void WDatePickerfromdate_ValueChanged(object sender, Infragistics.Web.UI.EditorControls.TextEditorValueChangedEventArgs e)
    {
        if (!string.IsNullOrEmpty(WDatePickerfromdate.Value.ToString()))
        {
            pickdate = Convert.ToDateTime(WDatePickerfromdate.Value);
            bindrouteno(Convert.ToDateTime(pickdate.ToShortDateString()), Convert.ToInt32(branchid), Convert.ToInt32(custid), Convert.ToInt32(billtocustid));

        }
        else
        {

        }

    }

    protected void ibsearch_Click(object sender, ImageClickEventArgs e)
    {

        clearusercontrol();
        headerall.Visible = false;
        headerrow.Visible = false;
        headerrow1.Visible = false;
        chequeUsercontrol.Visible = false;
        lblbilltocustomer.Text = "";
        lblcust.Text = "";
        lblrno.Text = "";
        lblatmno.Text = "";
        if (WDDbranch.SelectedItemIndex > 0)
        {
            Atmsgridaddrefresh();
        }
        else 
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), UniqueID, "alert('Please Select Branch Name');", true);
        }
        
      

    }
    public void Atmsgridaddrefresh()
    {
        DateTime pickdate = Convert.ToDateTime(WDatePickerfromdate.Value);
        int branchid = 0;
        int customerid = 0;
        int billtocustomerid = 0;
        int routno = 0;
        int typeid = 0;
        int routeindata = 0;
        if (WDDbranch.SelectedItemIndex > 0)
        {
            branchid = Convert.ToInt32(WDDbranch.SelectedItem.Value);
        }
        if (WDDcustname.SelectedItemIndex > 0)
        {
            customerid = Convert.ToInt32(WDDcustname.SelectedItem.Value);
        }
        if (WDDbilltocust.SelectedItemIndex > 0)
        {
            billtocustomerid = Convert.ToInt32(WDDbilltocust.SelectedItem.Value);
        }
        if (WDDrouteno.SelectedItemIndex > 0)
        {
            routno = Convert.ToInt32(WDDrouteno.SelectedItem.Value);
        }

        if (WDDtype.SelectedItemIndex > 0)
        {
            typeid = Convert.ToInt32(WDDtype.SelectedItem.Value);
        }

        routeindata = Convert.ToInt32(Wddroutetype.SelectedItem.Value);


        bindatmlist(Convert.ToDateTime(pickdate.ToShortDateString()),
                     branchid,
                     customerid,
                     billtocustomerid,
                     Convert.ToString(txtatmnumber.Text), routno, typeid, routeindata);
    }


    public class ClsCheque
    {
        String SqlConncheque = ConfigurationManager.AppSettings["connstrcheque"];
        String SqlConn = ConfigurationManager.AppSettings["connectionString"];
        SqlConnection Conn;
        SqlCommand Cmd;
        SqlDataReader dr;

        public DataTable GetBranch(string branches)
        {
            string query = "select branchname,branchid from V_Branch where branchid in(" + branches + ")";
            DataTable DtBranch = new DataTable();
            Conn = new SqlConnection(SqlConn);
            Cmd = new SqlCommand(query, Conn);
            Conn.Open();
            dr = Cmd.ExecuteReader(CommandBehavior.CloseConnection);
            DtBranch.Load(dr);
            return DtBranch;

        }
        public DataTable GetBillcustomer()
        {
            string query = "select * from  V_ATM_BillingCust";
            DataTable dtbilltocustomer = new DataTable();
            Conn = new SqlConnection(SqlConn);
            Cmd = new SqlCommand(query, Conn);
            Conn.Open();
            dr = Cmd.ExecuteReader(CommandBehavior.CloseConnection);
            dtbilltocustomer.Load(dr);
            return dtbilltocustomer;
        }
        public DataTable Getcustomer(int branchid, int billtocustid)
        {
            string query = "select * from v_AtmCustomer where branchid=" + branchid + " and billtocustomerid=" + billtocustid + " ";
            DataTable dtcustomer = new DataTable();
            Conn = new SqlConnection(SqlConn);
            Cmd = new SqlCommand(query, Conn);
            Conn.Open();
            dr = Cmd.ExecuteReader(CommandBehavior.CloseConnection);
            dtcustomer.Load(dr);
            return dtcustomer;
        }
        public DataTable Getrouteno(DateTime pickupdate, int branchid, int custid, int billtocustid)
        {
            DateTime? date;
            if (Convert.ToString(pickupdate) == "1/1/0001 12:00:00 AM")
            {
                date = null;
            }
            else
            {
                date = pickupdate;
            }
            SqlParameter[] parametes = {new SqlParameter("@date",date), 
                                         new SqlParameter("@branchid",branchid),
                                         new SqlParameter("@Bankid",custid),
                                         new SqlParameter("@BilltoCustID",billtocustid)};
            dr = ExecuteProcedure("SprC_DailyAtmCHecheque", parametes);
            DataTable dtrouteno = new DataTable();
            dtrouteno.Load(dr);
            return dtrouteno;
        }
        public DataTable 
            GetAtmlist(DateTime date, int branchid, int custid, int billtocustid, string atmnumber, int routeid, int typeid, int routeindata)
        {

            SqlParameter[] parametes = {new SqlParameter("@date",date), 
                                          new SqlParameter("@branchid",branchid),
                                          new SqlParameter("@Bankid",custid),
                                          new SqlParameter("@BilltoCustID",billtocustid),
                                          new SqlParameter("@atmnumber",atmnumber),
                                          new SqlParameter("@routeid",routeid),
                                          new SqlParameter("@RouteType",typeid),
                                          
                                           new SqlParameter("@Routedata",routeindata)
                                       };
            dr = ExecuteProcedure("SprC_DailyAtmList", parametes);
            DataTable dtatmlist = new DataTable();
            dtatmlist.Load(dr);
            return dtatmlist;

        }

        public DataTable Getspendindatmsdate(int dailyrunatmid, DateTime rundate)
        {
            SqlParameter[] parametes = {new SqlParameter("@Rundate",rundate), 
                                          new SqlParameter("@DailyRunAtmId",dailyrunatmid)
                                          
                                          };
            dr = ExecuteProcedurenedatabase("Spr_FetchAtmChequesPendinglist", parametes);
            DataTable dtatmlistpending = new DataTable();
            dtatmlistpending.Load(dr);
            return dtatmlistpending;
        }


        public DataTable Getreasonnopickup(int dailyrunatmid)
        {
            SqlParameter[] parametes = {new SqlParameter("@DailyRunAtmId",dailyrunatmid)
                                          
                                          };
            dr = ExecuteProcedurenedatabase("SprC_FetchReasonremark", parametes);
            DataTable dtnopickupreason = new DataTable();
            dtnopickupreason.Load(dr);
            return dtnopickupreason;
        }

        private SqlDataReader ExecuteProcedure(string procedureName, SqlParameter[] paramvalue)
        {
            Conn = new SqlConnection(SqlConn);
            Conn.Open();
            SqlCommand cmd = new SqlCommand(procedureName, Conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = 2000;
            foreach (SqlParameter obj in paramvalue)
            {
                cmd.Parameters.Add(obj);
            }
            SqlDataReader dr = cmd.ExecuteReader(CommandBehavior.CloseConnection);

            return dr;
        }

        public DataTable ExecuteProcedurenoparams(string procedurename)
        {
            Conn = new SqlConnection(SqlConn);
            Conn.Open();
            SqlCommand cmd = new SqlCommand(procedurename, Conn);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataReader dr = cmd.ExecuteReader(CommandBehavior.CloseConnection);
            DataTable dtreason = new DataTable();
            dtreason.Load(dr);

            return dtreason;
        }
        public string Chequeinsert(ChequeInformation cheque)
        {
            SqlParameter[] parametes = {new SqlParameter("@CheckTansId",cheque.CheckTansId), 
                                    new SqlParameter("@CheckNumber",cheque.CheckNumber), 
                                    new SqlParameter("@DailyRunAtmId",cheque.DailyRunAtmId),
                                    new SqlParameter("@Amount",cheque.Amount),
                                    new SqlParameter("@CheckDate",cheque.CheckDate),                                        
                                    new SqlParameter("@BankName",cheque.BankName),
                                    new SqlParameter("@BankId",cheque.BankId),
                                    new SqlParameter("@CustomerName",cheque.CustomerName),  
                                    new SqlParameter("@CheckType",cheque.CheckType),
                                    new SqlParameter("@AccountNumber",cheque.AccountNumber),
                                    new SqlParameter("@PaymentName",cheque.PaymentName),
                                    new SqlParameter("@Remarks",cheque.Remarks),
                                    new SqlParameter("@AddedBY",cheque.Addedby),
                                    new SqlParameter("@Reason",cheque.reasonid),
                                     new SqlParameter("@Rundate",cheque.rundate)
                                                                                                         
                                   };
            string retval = ExecuteProcedureparmsreturn("SprC_SaveCheckDetails", parametes);
            return retval;
        }
        public string chequedeletedropbox(int DailyRunAtmId)
        {
            SqlParameter[] parametes = {
                                        new SqlParameter("@DailyRunAtmId",DailyRunAtmId)     
                                       };
            string retval = ExecuteProcedureparmsreturn("Spr_DeleteDropBoxAtmEntry", parametes);
            return retval;
        }


        public string Nopickupupdate(int CheckTansID, int DailyRunAtmId, int Reason, string Remarks)
        {
            SqlParameter[] parametes ={new SqlParameter("@CheckTansID",CheckTansID) ,
                                       new SqlParameter("@DailyRunAtmId",DailyRunAtmId) ,
                                       new SqlParameter("@Reason",Reason) ,
                                       new SqlParameter("@Remarks",Remarks) };
            string retval = ExecuteProcedureparmsreturn("SprC_UpdateReasonRemark", parametes);
            return retval;
        }
        public string ExecuteProcedureparmsreturn(string procedureName, SqlParameter[] paramvalue)
        {


            Conn = new SqlConnection(SqlConncheque);
            Conn.Open();
            SqlCommand cmd = new SqlCommand(procedureName, Conn);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = 2000;
            foreach (SqlParameter obj in paramvalue)
            {
                cmd.Parameters.Add(obj);
            }

            var returnParameter = cmd.Parameters.Add("@ReturnVal", SqlDbType.Text);
            returnParameter.Direction = ParameterDirection.ReturnValue;
            cmd.ExecuteScalar();
            Conn.Close();
            var result = returnParameter.Value;
            return result.ToString();


        }
        public SqlDataReader ExecuteProcedurenedatabase(string procedurename, SqlParameter[] paramvalue)
        {
            Conn = new SqlConnection(SqlConncheque);
            Conn.Open();
            SqlCommand cmd = new SqlCommand(procedurename, Conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = 2000;
            foreach (SqlParameter obj in paramvalue)
            {
                cmd.Parameters.Add(obj);
            }
            SqlDataReader dr = cmd.ExecuteReader(CommandBehavior.CloseConnection);

            return dr;
        }


    }

    public class ChequeInformation
    {
        public int CheckTansId { get; set; }
        public int CheckNumber { get; set; }
        public int DailyRunAtmId { get; set; }
        public decimal Amount { get; set; }
        public DateTime CheckDate { get; set; }
        public string BankName { get; set; }
        public int BankId { get; set; }
        public string CustomerName { get; set; }
        public string CheckType { get; set; }
        public string AccountNumber { get; set; }
        public string PaymentName { get; set; }
        public string Remarks { get; set; }
        public int Addedby { get; set; }
        public int reasonid { get; set; }
        public DateTime rundate { get; set; }


    }



    //protected void wdgatm_ItemCommand(object sender, Infragistics.Web.UI.GridControls.HandleCommandEventArgs e)
    //{
    //    int rowIndex;
    //    Int32.TryParse(e.CommandArgument.ToString(), out rowIndex);
    //    headerall.Visible = true;
    //    lbldailyatmid.Text = wdgatm.Rows[rowIndex].Items[5].Value.ToString();
    //    lblrundate.Text = wdgatm.Rows[rowIndex].Items[11].Value.ToString();
    //    lblbilltocustomer.Text = wdgatm.Rows[rowIndex].Items[8].Value.ToString();
    //    lblcust.Text = wdgatm.Rows[rowIndex].Items[9].Value.ToString();
    //    lblrno.Text = wdgatm.Rows[rowIndex].Items[10].Value.ToString();
    //    lblatmno.Text = wdgatm.Rows[rowIndex].Items[4].Value.ToString();

    //    Session["nillpickup"] = "";
    //    DataTable dtreason = cheque.Getspendindatmsdate(Convert.ToInt32(lbldailyatmid.Text), Convert.ToDateTime(wdgatm.Rows[rowIndex].Items[11].Value.ToString()));
    //    if (e.CommandName == "Add")
    //    {


    //        if (dtreason.Rows.Count == 0)
    //        {
    //            clear();
    //            headerrow.Visible = false;
    //            headerrow1.Visible = false;
    //            chequeUsercontrol.Visible = true;
    //            chequeUsercontrol.DailyRunAtmId = wdgatm.Rows[rowIndex].Items[5].Value.ToString();
    //            chequeUsercontrol.Rundate = Convert.ToDateTime(wdgatm.Rows[rowIndex].Items[11].Value.ToString());
    //            chequeUsercontrol.bindwebgrid(Convert.ToInt32(wdgatm.Rows[rowIndex].Items[5].Value));
    //        }
    //        else
    //        {
    //            lbdates.DataSource = dtreason;
    //            lbdates.DataTextField = "Rundate";
    //            lbdates.DataBind();
    //            mp1.Show();
    //        }
    //    }
    //    else if (e.CommandName == "nillpickup")
    //    {
    //        if (dtreason.Rows.Count == 0)
    //        {
    //            Session["nillpickup"] = "nillpickup";
    //            Wddreason.SelectedItemIndex = 0;
    //            txtremarks.Text = "";
    //            headerrow.Visible = true;
    //            headerrow1.Visible = true;
    //            chequeUsercontrol.Visible = false;
    //        }
    //        else
    //        {
    //            lbdates.DataSource = dtreason;
    //            lbdates.DataTextField = "Rundate";
    //            lbdates.DataBind();
    //            mp1.Show();
    //        }
    //    }
    //    else if (e.CommandName == "revert")
    //    {
    //        string dropboxstatus = wdgatm.Rows[rowIndex].Items[7].Value.ToString();
    //        string checkcount = wdgatm.Rows[rowIndex].Items[6].Value.ToString();
    //        if (dropboxstatus == "NP" && checkcount == "0")
    //        {
    //            headerrow.Visible = false;
    //            headerrow1.Visible = false;
    //            chequeUsercontrol.Visible = true;
    //            chequeUsercontrol.DailyRunAtmId = wdgatm.Rows[rowIndex].Items[5].Value.ToString();
    //            chequeUsercontrol.bindwebgrid(Convert.ToInt32(wdgatm.Rows[rowIndex].Items[5].Value));

    //        }
    //        else
    //        {
    //            headerrow.Visible = true;
    //            headerrow1.Visible = true;
    //            chequeUsercontrol.Visible = false;
    //        }


    //    }
    //}

    public void clearusercontrol()
    {
        WebDropDown WDDbankname = (WebDropDown)chequeUsercontrol.FindControl("WDDbankname");
        WDDbankname.SelectedItemIndex = 0;
        WebDropDown Wddchequetype = (WebDropDown)chequeUsercontrol.FindControl("Wddchequetype");
        Wddchequetype.SelectedItemIndex = 0;
        TextBox txtcheckno = (TextBox)chequeUsercontrol.FindControl("txtcheckno");
        txtcheckno.Text = "";
        TextBox txtamt = (TextBox)chequeUsercontrol.FindControl("txtamt");
        txtamt.Text = "";
        TextBox txtcustomername = (TextBox)chequeUsercontrol.FindControl("txtcustomername");
        txtcustomername.Text = "";
        TextBox txtaccountno = (TextBox)chequeUsercontrol.FindControl("txtaccountno");
        txtaccountno.Text = "";
        TextBox txtpayname = (TextBox)chequeUsercontrol.FindControl("txtpayname");
        txtpayname.Text = "";
        TextBox txtremarks = (TextBox)chequeUsercontrol.FindControl("txtremarks");
        txtremarks.Text = "";

        Label lblstatus = (Label)chequeUsercontrol.FindControl("lblstatus");
        lblstatus.Text = "";


        Label lblatmid = (Label)chequeUsercontrol.FindControl("lblatmid");
        lblatmid.Text = "";

        WebDataGrid wdgcheque = (WebDataGrid)chequeUsercontrol.FindControl("wdgcheque");
        wdgcheque.DataSource = "";
        wdgcheque.DataBind();


    }

    public void clear()
    {
        WebDropDown WDDbankname = (WebDropDown)chequeUsercontrol.FindControl("WDDbankname");
        WDDbankname.SelectedItemIndex = 0;
        WebDropDown Wddchequetype = (WebDropDown)chequeUsercontrol.FindControl("Wddchequetype");
        Wddchequetype.SelectedItemIndex = 0;
        TextBox txtcheckno = (TextBox)chequeUsercontrol.FindControl("txtcheckno");
        txtcheckno.Text = "";
        TextBox txtamt = (TextBox)chequeUsercontrol.FindControl("txtamt");
        txtamt.Text = "";
        TextBox txtcustomername = (TextBox)chequeUsercontrol.FindControl("txtcustomername");
        txtcustomername.Text = "";
        TextBox txtaccountno = (TextBox)chequeUsercontrol.FindControl("txtaccountno");
        txtaccountno.Text = "";
        TextBox txtpayname = (TextBox)chequeUsercontrol.FindControl("txtpayname");
        txtpayname.Text = "";
        TextBox txtremarks = (TextBox)chequeUsercontrol.FindControl("txtremarks");
        txtremarks.Text = "";
    }
    protected void btnhome_Click(object sender, EventArgs e)
    {
        Response.Redirect("../BASS/default.aspx");
    }



    protected void wdgatm_InitializeRow(object sender, RowEventArgs e)
    {


        //System.Web.UI.WebControls.ImageButton btnadd = (System.Web.UI.WebControls.ImageButton)wdgatm.Rows[e.Row.Index].Items[0].FindControl("ibadd");
        //System.Web.UI.WebControls.ImageButton btnedit = (System.Web.UI.WebControls.ImageButton)wdgatm.Rows[e.Row.Index].Items[1].FindControl("ibedit");
        //System.Web.UI.WebControls.ImageButton btnnillpickup = (System.Web.UI.WebControls.ImageButton)wdgatm.Rows[e.Row.Index].Items[2].FindControl("btnnillpickup");
        //System.Web.UI.WebControls.ImageButton btnrevert = (System.Web.UI.WebControls.ImageButton)wdgatm.Rows[e.Row.Index].Items[3].FindControl("btnrevert");

        //string dropboxstatus = wdgatm.Rows[e.Row.Index].Items[7].Value.ToString();



        //if (dropboxstatus.Trim() == "NP")
        //{
        //    btnnillpickup.Visible = true;
        //    btnrevert.Visible = true;
        //    btnadd.Visible = false;
        //    btnedit.Visible = false;



        //    //wdgatm.Columns[2].Hidden = false;
        //    //wdgatm.Columns[3].Hidden = false;

        //}
        //else if (dropboxstatus.Trim() == "P")
        //{
        //    btnedit.Visible = true;
        //    btnrevert.Visible = true;


        //    //wdgatm.Columns[1].Hidden = false;
        //    //wdgatm.Columns[3].Hidden = false;

        //    btnadd.Visible = false;
        //    btnnillpickup.Visible = false;

        //}
        //else if (dropboxstatus.Trim() == "N")
        //{
        //    btnadd.Visible = true;
        //    btnnillpickup.Visible = true;

        //    //wdgatm.Columns[0].Hidden = false;
        //    //wdgatm.Columns[2].Hidden = false;
        //    btnedit.Visible = false;
        //    btnrevert.Visible = false;

        //}

        //if (wdgatm.Rows[e.Row.Index].Items[3].Value.ToString() == "0")
        //{


        //    btnedit.Visible = false;
        //    btnnillpickup.Visible = true;
        //    btnrevert.Visible = false;
        //}
        //else
        //{
        //    //btnadd.ImageUrl = "~/Images/icon-pencil.gif";
        //    btnadd.Visible = false;
        //    btnedit.Visible = true;
        //    btnnillpickup.Visible = false;
        //    btnrevert.Visible = true;
        //}


        //foreach (GridRecord row in  wdgatm.Rows)
        //{


        //    GridRecordItem itm = row.Items[0];
        //    string id = row.Items[1].Text;
        //    string id1 = row.Items[2].Text;
        //    string count = row.Items[3].Text;



        //}

        //ImageButton btn = e.Row.Items[0].FindControl("ibadd");

        //TemplateDataField ee= e.Row.cell

    }
    protected void btnnillsave_Click(object sender, EventArgs e)
    {

        if (Wddreason.SelectedItemIndex > 0)
        {
            string retvalue = "";
            ClsCheque clscheque = new ClsCheque();
            ChequeInformation cheque = new ChequeInformation();
            cheque.CheckTansId = 0;
            cheque.CheckNumber = 0;
            cheque.DailyRunAtmId = Convert.ToInt32(lbldailyatmid.Text);
            cheque.Amount = 0;
            cheque.CheckDate = DateTime.Now;
            cheque.BankName = "";
            cheque.BankId = 0;
            cheque.CustomerName = "";
            cheque.CheckType = "4";
            cheque.AccountNumber = "";
            cheque.PaymentName = "";
            cheque.Remarks = txtremarks.Text;
            cheque.Addedby = Convert.ToInt32(Session["UserId"]);
            cheque.reasonid = Convert.ToInt32(Wddreason.SelectedValue);
            cheque.rundate = Convert.ToDateTime(lblrundate.Text); 
            if(!string.IsNullOrEmpty(Convert.ToString(ViewState["nopickupedit"])))
            {


                string rvalue = clscheque.Nopickupupdate(Convert.ToInt32(ViewState["chektranid"]), Convert.ToInt32(lbldailyatmid.Text), Convert.ToInt32(Wddreason.SelectedValue), txtremarks.Text);
                if (rvalue == "1")
                {
                    Atmsgridaddrefresh();                
                    lblmessage.Text = "Record No pickup Updated successfully.";
                    mpalert.Show();
                    Wddreason.SelectedItemIndex = 0;
                    txtremarks.Text = "";
                    ViewState["nopickupedit"] = "";
                }
                else
                {
                    lblmessage.Text = "Contact Admin";
                    mpalert.Show();
                }

            }

            else  if (Session["nillpickup"] == "nillpickup")
            {
                retvalue = clscheque.Chequeinsert(cheque);

                if (retvalue == "1")
                {
                    //string jscript = "<script language=JavaScript>alert('Record inserted successfully.')</script>";
                    //Page.ClientScript.RegisterStartupScript(this.GetType(), "scr", jscript);
                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Record No pickup inserted successfully.')", true);
                    Atmsgridaddrefresh();
                    ////Spr_DeleteDropBoxAtm
                    lblmessage.Text = "Record No pickup inserted successfully.";
                    mpalert.Show();
                    Wddreason.SelectedItemIndex = 0;
                    txtremarks.Text = "";
                }
                else
                {
                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Contact Admin.')", true);
                    lblmessage.Text = "Contact Admin.";
                    mpalert.Show();
                    //string jscript = "<script language=JavaScript>alert('Contact Admin.')</script>";
                    //Page.ClientScript.RegisterStartupScript(this.GetType(), "scr", jscript);
                }

            }
            else
            {
                //SqlConnection objConn = new SqlConnection("");
                //SqlTransaction obj = objConn.BeginTransaction();
                    
                retvalue = clscheque.chequedeletedropbox(cheque.DailyRunAtmId);

                if (retvalue == "1")
                {
                    retvalue = clscheque.Chequeinsert(cheque);

                    if (retvalue == "1")
                    {
                        //string jscript = "<script>alert('Record inserted successfully.')</script>";
                        //Page.ClientScript.RegisterStartupScript(this.GetType(), "scr", jscript);
                        //ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Record reverted successfully.')", true);
                        lblmessage.Text = "Record reverted successfully.";
                        mpalert.Show();
                        Atmsgridaddrefresh();
                        Wddreason.SelectedItemIndex = 0;
                        txtremarks.Text = "";
                        ////Spr_DeleteDropBoxAtm

                        //obj.Commit();
                    }
                    else
                    {

                        lblmessage.Text = "Contact Admin.";
                        mpalert.Show();
                        //ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Contact Admin')", true);
                        //Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Contact Admin')", true);
                        //string jscript = "<script>alert('Contact Admin.')</script>";
                        //Page.ClientScript.RegisterStartupScript(this.GetType(), "scr", jscript);
                        //obj.Rollback();
                    }
                }
                else
                {
                    lblmessage.Text = "Contact Admin.";
                    mpalert.Show();
                    //string jscript = "<script language=JavaScript>alert('ContactAdmin.')</script>";
                    //Page.ClientScript.RegisterStartupScript(this.GetType(), "scr", jscript);
                }
            }
        }
        else
        {
            lblmessage.Text = "please select reason.";
            mpalert.Show();
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('please select reason.')", true);
        }
    }
    protected void Wddroutetype_SelectionChanged(object sender, DropDownSelectionChangedEventArgs e)
    {
        if (Wddroutetype.SelectedItemIndex > 0)
        {
            WDDrouteno.Enabled = false;
            WDDrouteno.SelectedItemIndex = 0;

        }
        else
        {
            WDDrouteno.Enabled = true;
        }


        WDDrouteno.Focus();
    }
    //protected void wdgatmsnew_InitializeRow(object sender, RowEventArgs e)
    //{
    //    System.Web.UI.WebControls.ImageButton btnadd = (System.Web.UI.WebControls.ImageButton)wdgatmsnew.Rows[e.Row.Index].Items[0].FindControl("imgbtnadd");
    //    System.Web.UI.WebControls.ImageButton btnedit = (System.Web.UI.WebControls.ImageButton)wdgatmsnew.Rows[e.Row.Index].Items[0].FindControl("imgbtnedit");
    //    System.Web.UI.WebControls.ImageButton btnnillpickup = (System.Web.UI.WebControls.ImageButton)wdgatmsnew.Rows[e.Row.Index].Items[0].FindControl("imgbtnnopickup");
    //    System.Web.UI.WebControls.ImageButton btnrevert = (System.Web.UI.WebControls.ImageButton)wdgatmsnew.Rows[e.Row.Index].Items[0].FindControl("imgbtnrevert");
    //    string dropboxstatus = wdgatm.Rows[e.Row.Index].Items[7].Value.ToString();

    //    if (dropboxstatus.Trim() == "NP")
    //    {
    //        btnnillpickup.Visible = true;
    //        btnrevert.Visible = true;

    //        btnadd.Visible = false;
    //        btnedit.Visible = false;

    //    }
    //    else if (dropboxstatus.Trim() == "P")
    //    {
    //        btnedit.Visible = true;
    //        btnrevert.Visible = true;

    //        btnadd.Visible = false;
    //        btnnillpickup.Visible = false;

    //    }
    //    else if (dropboxstatus.Trim() == "N")
    //    {
    //        btnadd.Visible = true;
    //        btnnillpickup.Visible = true;

    //        btnedit.Visible = false;
    //        btnrevert.Visible = false;

    //    }


    //}
    //protected void wdgatmsnew_ItemCommand(object sender, HandleCommandEventArgs e)
    //{

    //    int rowIndex;
    //    Int32.TryParse(e.CommandArgument.ToString(), out rowIndex);
    //    headerall.Visible = true;
    //    lbldailyatmid.Text = wdgatmsnew.Rows[rowIndex].Items[2].Value.ToString();
    //    lblrundate.Text = wdgatmsnew.Rows[rowIndex].Items[8].Value.ToString();
    //    lblbilltocustomer.Text = wdgatmsnew.Rows[rowIndex].Items[5].Value.ToString();
    //    lblcust.Text = wdgatmsnew.Rows[rowIndex].Items[6].Value.ToString();
    //    lblrno.Text = wdgatmsnew.Rows[rowIndex].Items[7].Value.ToString();
    //    lblatmno.Text = wdgatmsnew.Rows[rowIndex].Items[1].Value.ToString();

    //    Session["nillpickup"] = "";
    //    DataTable dtreason = cheque.Getspendindatmsdate(Convert.ToInt32(lbldailyatmid.Text), Convert.ToDateTime(wdgatmsnew.Rows[rowIndex].Items[8].Value.ToString()));
    //    if (e.CommandName == "Add")
    //    {


    //        if (dtreason.Rows.Count == 0)
    //        {
    //            clear();
    //            headerrow.Visible = false;
    //            headerrow1.Visible = false;
    //            chequeUsercontrol.Visible = true;
    //            chequeUsercontrol.DailyRunAtmId = wdgatmsnew.Rows[rowIndex].Items[2].Value.ToString();
    //            chequeUsercontrol.Rundate = Convert.ToDateTime(wdgatmsnew.Rows[rowIndex].Items[8].Value.ToString());
    //            chequeUsercontrol.bindwebgrid(Convert.ToInt32(wdgatmsnew.Rows[rowIndex].Items[2].Value));
    //        }
    //        else
    //        {
    //            lbdates.DataSource = dtreason;
    //            lbdates.DataTextField = "Rundate";
    //            lbdates.DataBind();
    //            mp1.Show();
    //        }
    //    }
    //    else if (e.CommandName == "nillpickup")
    //    {
    //        if (dtreason.Rows.Count == 0)
    //        {
    //            Session["nillpickup"] = "nillpickup";
    //            Wddreason.SelectedItemIndex = 0;
    //            txtremarks.Text = "";
    //            headerrow.Visible = true;
    //            headerrow1.Visible = true;
    //            chequeUsercontrol.Visible = false;
    //        }
    //        else
    //        {
    //            lbdates.DataSource = dtreason;
    //            lbdates.DataTextField = "Rundate";
    //            lbdates.DataBind();
    //            mp1.Show();
    //        }
    //    }
    //    else if (e.CommandName == "revert")
    //    {
    //        string dropboxstatus = wdgatmsnew.Rows[rowIndex].Items[4].Value.ToString();
    //        string checkcount = wdgatmsnew.Rows[rowIndex].Items[3].Value.ToString();
    //        if (dropboxstatus == "NP" && checkcount == "0")
    //        {
    //            headerrow.Visible = false;
    //            headerrow1.Visible = false;
    //            chequeUsercontrol.Visible = true;
    //            chequeUsercontrol.DailyRunAtmId = wdgatmsnew.Rows[rowIndex].Items[2].Value.ToString();
    //            chequeUsercontrol.bindwebgrid(Convert.ToInt32(wdgatmsnew.Rows[rowIndex].Items[2].Value));

    //        }
    //        else
    //        {
    //            headerrow.Visible = true;
    //            headerrow1.Visible = true;
    //            chequeUsercontrol.Visible = false;
    //        }


    //    }

    //}


    protected void dgvatms_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandSource is System.Web.UI.WebControls.ImageButton)
        {
                          
            GridViewRow gvRow = (GridViewRow)(((System.Web.UI.WebControls.ImageButton)e.CommandSource).NamingContainer);

            if (!string.IsNullOrEmpty(Convert.ToString(ViewState["prerowindex"])))
            {
                DataTable data = Session["SortedView"] as DataTable;
                int count = Convert.ToInt32(ViewState["atmscount"]);
                  if (count > Convert.ToInt32(ViewState["prerowindex"]))
                    {
                     dgvatms.Rows[Convert.ToInt32(ViewState["prerowindex"])].BackColor = System.Drawing.Color.White;

                    }
            }
            int rowIndex = gvRow.RowIndex;
            ViewState["prerowindex"] = rowIndex;
            headerall.Visible = true;
            lbldailyatmid.Text = dgvatms.Rows[rowIndex].Cells[2].Text;
            lblrundate.Text = dgvatms.Rows[rowIndex].Cells[8].Text;
            lblbilltocustomer.Text = dgvatms.Rows[rowIndex].Cells[5].Text;
            lblcust.Text = dgvatms.Rows[rowIndex].Cells[6].Text;
            lblrno.Text = dgvatms.Rows[rowIndex].Cells[7].Text;
            lblatmno.Text = dgvatms.Rows[rowIndex].Cells[1].Text;
            chequeUsercontrol.branchid = WDDbranch.SelectedValue;
            chequeUsercontrol.custid = WDDcustname.SelectedValue;
            chequeUsercontrol.billtocustid = WDDbilltocust.SelectedValue;
            chequeUsercontrol.routeid = WDDrouteno.SelectedValue;
            chequeUsercontrol.routetype = WDDtype.SelectedValue;
            chequeUsercontrol.routeintype = Wddroutetype.SelectedValue;
            chequeUsercontrol.atmnumber = txtatmnumber.Text.Trim();
             chequeUsercontrol.Rundate = Convert.ToDateTime(dgvatms.Rows[rowIndex].Cells[8].Text);
            Session["nillpickup"] = "";
            ViewState["nopickupedit"] = "";
            DataTable dtreason = cheque.Getspendindatmsdate(Convert.ToInt32(lbldailyatmid.Text), Convert.ToDateTime(dgvatms.Rows[rowIndex].Cells[8].Text));


            dgvatms.Rows[rowIndex].BackColor = System.Drawing.Color.Wheat;
            Wddreason.SelectedItemIndex = 0;
            txtremarks.Text = "";

            if (e.CommandName == "Add")
            {


                if (dtreason.Rows.Count == 0)
                {

                    clear();
                    headerrow.Visible = false;
                    headerrow1.Visible = false;
                    chequeUsercontrol.Visible = true;
                    chequeUsercontrol.DailyRunAtmId = dgvatms.Rows[rowIndex].Cells[2].Text;
                    chequeUsercontrol.Rundate = Convert.ToDateTime(dgvatms.Rows[rowIndex].Cells[8].Text);
                    chequeUsercontrol.bindwebgrid(Convert.ToInt32(dgvatms.Rows[rowIndex].Cells[2].Text));

                }
                else
                {
                    lbdates.DataSource = dtreason;
                    lbdates.DataTextField = "Rundate";
                    lbdates.DataBind();
                    mp1.Show();
                }
            }
            else if (e.CommandName == "nillpickup")
            {
                if (dtreason.Rows.Count == 0)
                {
                    Session["nillpickup"] = "nillpickup";
                    Wddreason.SelectedItemIndex = 0;
                    txtremarks.Text = "";
                    headerrow.Visible = true;
                    headerrow1.Visible = true;
                    chequeUsercontrol.Visible = false;
                }
                else
                {
                    lbdates.DataSource = dtreason;
                    lbdates.DataTextField = "Rundate";
                    lbdates.DataBind();
                    mp1.Show();
                }
            }
            else if (e.CommandName == "revert")
            {
                string dropboxstatus = dgvatms.Rows[rowIndex].Cells[4].Text;
                string checkcount = dgvatms.Rows[rowIndex].Cells[3].Text;
                if (dropboxstatus == "NP" && checkcount == "0")
                {
                    headerrow.Visible = false;
                    headerrow1.Visible = false;
                    chequeUsercontrol.Visible = true;
                    chequeUsercontrol.DailyRunAtmId = dgvatms.Rows[rowIndex].Cells[2].Text;
                    chequeUsercontrol.bindwebgrid(Convert.ToInt32(dgvatms.Rows[rowIndex].Cells[2].Text));

                }
                else
                {
                    headerrow.Visible = true;
                    headerrow1.Visible = true;
                    chequeUsercontrol.Visible = false;
                }


            }
            else if (e.CommandName == "nopickupedit")
            {

                ViewState["nopickupedit"] = "nopickupedit";
                DataTable dtnopicupreason = cheque.Getreasonnopickup(Convert.ToInt32(dgvatms.Rows[rowIndex].Cells[2].Text));
                headerrow.Visible = true;
                headerrow1.Visible = true;
                chequeUsercontrol.Visible = false;
                long chektranid = Convert.ToInt64(dtnopicupreason.Rows[0]["CheckTansID"].ToString());
                long dailyrunid = (long)dtnopicupreason.Rows[0]["DailyRunAtmId"];
                int reasonid = (int)dtnopicupreason.Rows[0]["Reason"];
                string remarks = (string)dtnopicupreason.Rows[0]["Remarks"];
                Wddreason.SelectedValue = Convert.ToString(reasonid);
                txtremarks.Text = remarks;

                ViewState["chektranid"] = chektranid;


            }
        }

    }
    protected void dgvatms_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        DataRowView drview = e.Row.DataItem as DataRowView;
       
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            System.Web.UI.WebControls.ImageButton btnadd = (System.Web.UI.WebControls.ImageButton)e.Row.FindControl("imgbtnadd");
            System.Web.UI.WebControls.ImageButton btnedit = (System.Web.UI.WebControls.ImageButton)e.Row.FindControl("imgbtnedit");
            System.Web.UI.WebControls.ImageButton btnnillpickup = (System.Web.UI.WebControls.ImageButton)e.Row.FindControl("imgbtnnopickup");
            System.Web.UI.WebControls.ImageButton btnrevert = (System.Web.UI.WebControls.ImageButton)e.Row.FindControl("imgbtnrevert");
            System.Web.UI.WebControls.ImageButton btnnillpicupedit = (System.Web.UI.WebControls.ImageButton)e.Row.FindControl("Imabtnnopickupedit");

            
            
            string dropboxstatus = drview[3].ToString();
            if (dropboxstatus.Trim() == "NP")
            {
              
                btnrevert.Visible = true;
                btnnillpicupedit.Visible = true;

                btnadd.Visible = false;
                btnedit.Visible = false;
                btnnillpickup.Visible = false;

            }
            else if (dropboxstatus.Trim() == "P")
            {
                btnedit.Visible = true;
                btnrevert.Visible = true;

                btnadd.Visible = false;
                btnnillpickup.Visible = false;
                btnnillpicupedit.Visible = false;

            }
            else if (dropboxstatus.Trim() == "N")
            {
                btnadd.Visible = true;
                btnnillpickup.Visible = true;

                btnedit.Visible = false;
                btnrevert.Visible = false;
                btnnillpicupedit.Visible = false;

            }
        }
    }
    protected void dgvatms_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        dgvatms.PageIndex = e.NewPageIndex;
        if (Session["SortedView"] != null)
        {
            dgvatms.DataSource = Session["SortedView"];
            dgvatms.DataBind();
        }
        else
        {
            Atmsgridaddrefresh();
        }

       
    }
    protected void dgvatms_Sorting(object sender, GridViewSortEventArgs e)
    {
        Atmsgridaddrefresh();
        DataTable dt = new DataTable();
        dt = dttemp.Copy();

        string SortDir = string.Empty;

            if (dir == SortDirection.Ascending)

            {

                dir = SortDirection.Descending;

                SortDir = "Desc";

            }

            else

            {

                dir = SortDirection.Ascending;

                SortDir = "Asc";

            }

            DataView sortedView = new DataView(dt);

            sortedView.Sort = e.SortExpression + " " + SortDir;
            Session["SortedView"] = sortedView; 
            dgvatms.DataSource = sortedView;
           
            dgvatms.DataBind();



    }



    public SortDirection  dir 
    {
         get

        {

            if (ViewState["dirState"] == null)

            {

                ViewState["dirState"] = SortDirection.Ascending;

            }

            return (SortDirection)ViewState["dirState"];

        } 

        set

        {

            ViewState["dirState"] = value;

        }

    }
}