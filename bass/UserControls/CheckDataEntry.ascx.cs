using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using Infragistics.Web.UI.GridControls;
using Infragistics.Web.UI.ListControls;
using Infragistics.Web.UI.DisplayControls;
using System.Text;


public partial class UserControls_CheckDataEntry : System.Web.UI.UserControl
{
    private string _dailyRunAtmId = string.Empty;
  

    public string DailyRunAtmId
    {
        get { return this.lblatmid.Text; }
        set { lblatmid.Text = value; }
    }
    public DateTime Rundate
    {
        get { return Convert.ToDateTime(this.lblrundate.Text); }
        set { lblrundate.Text = value.ToString(); }
    }

    public string branchid
    {
        get{ return hfbranchid.Value;}
        set
        {
            if (!string.IsNullOrEmpty(value))
            {
                hfbranchid.Value = value;
            }
            else
            {
                hfbranchid.Value = "0";
            }

        }

    }
    public string custid
    {
        get { return hfcustid.Value; }
        set
        {
            if (!string.IsNullOrEmpty(value))
            {
                hfcustid.Value = value;
            }
            else
            {
                hfcustid.Value = "0";
            }
            
        }

    }
    public string billtocustid
    {
        get { return hfbilltocustid.Value; }
        set
        {
            if (!string.IsNullOrEmpty(value))
            {
                hfbilltocustid.Value = value;
            }
            else
            {
                hfbilltocustid.Value = "0";
            }

        }

    }
    public string routeid
    {
        get { return hfrouteno.Value; }
        set
        {
            if (!string.IsNullOrEmpty(value))
            {
                hfrouteno.Value = value;
            }
            else
            {
                hfrouteno.Value = "0";
            }

        }

    }
    public string routetype
    {
        get { return hftype.Value; }
        set
        {
            if (!string.IsNullOrEmpty(value))
            {
                hftype.Value = value;
            }
            else
            {
                hftype.Value = "0";
            }

        }

    }
    public string routeintype
    {
        get { return hfroutetype.Value; }
        set
        {
            if (!string.IsNullOrEmpty(value))
            {
                hfroutetype.Value = value;
            }
            else
            {
                hfroutetype.Value = "0";
            }

        }

    }
    public string atmnumber
    {
        get { return hfatmno.Value; }
        set { hfatmno.Value = value; }

    }
  



    protected void Page_Load(object sender, EventArgs e)
    {
        
        if (!Page.IsPostBack)
        {
            
            bindbankname();
            bindchequetype();
            lblchektranid.Value = "0";
            WDatePickcheckdate.Value = DateTime.Now.ToShortDateString();
            wdgcheque.DataSource = this.Chequedata;
            wdgcheque.DataBind();
            if (!string.IsNullOrEmpty(lblatmid.Text))
            {
            bindwebgrid(Convert.ToInt32(lblatmid.Text));
            }

             
        }

    }



    public List<ChequeInformation> Chequedata
    {
        get
        {
            List<ChequeInformation> _Chequedata = new List<ChequeInformation>();
            return _Chequedata;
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


    protected void btnsave_Click(object sender, EventArgs e)
    {
   
         string chetypeid=  Wddchequetype.SelectedValue;

         if (chetypeid == "3")
         {
             Insertdummy();
         }
         else
         {
             Insertall();
         }

   
      
        

    }

    public void Insertall()
    {
        if (!string.IsNullOrEmpty(lblatmid.Text))
        {
            if (WDDbankname.SelectedItemIndex > 0)
            {
                if (!string.IsNullOrEmpty(WDDbankname.SelectedValue))
                {
                    if (Wddchequetype.SelectedItemIndex > 0)
                    {
                        if (!string.IsNullOrEmpty(Wddchequetype.SelectedValue))
                        {
                            lblstatus.Text = "";
                            //divloader.Visible = true;
                            ChequeInformation cheque = new ChequeInformation();
                            cheque.CheckTansId = Convert.ToInt16(lblchektranid.Value);
                            cheque.CheckNumber = Convert.ToInt32(txtcheckno.Text);
                            cheque.DailyRunAtmId = Convert.ToInt32(lblatmid.Text);
                            cheque.Amount = Convert.ToDecimal(txtamt.Text);
                            cheque.CheckDate = Convert.ToDateTime(WDatePickcheckdate.Value);
                            cheque.BankName = WDDbankname.SelectedItem.ToString();
                            cheque.BankId = Convert.ToInt16(WDDbankname.SelectedValue);
                            cheque.CustomerName = txtcustomername.Text;
                            cheque.CheckType = Wddchequetype.SelectedValue;
                            cheque.AccountNumber = txtaccountno.Text;
                            cheque.PaymentName = txtpayname.Text;
                            cheque.Remarks = txtremarks.Text;
                            cheque.Addedby = Convert.ToInt32(Session["UserId"]);
                            cheque.reasonid = 0;
                           
                            DateTime DTRunDate;
                            if (lblrundate.Text == "")
                            {
                                DTRunDate = DateTime.Now;
                            }
                            else
                            {
                                DTRunDate = Convert.ToDateTime(lblrundate.Text);
                            }
                            cheque.rundate = DTRunDate;
                            string retvalue = Chequeinsert(cheque);

                            if (retvalue == "1")
                            {

                                bindwebgrid(cheque.DailyRunAtmId);
                                ClearText();
                                lblstatus.Text = "Record inserted successfully";
                                if (Session["IsRoutesheet"] != "1")
                                {
                                    bindatmlist(Convert.ToDateTime(lblrundate.Text), Convert.ToInt32(hfbranchid.Value), Convert.ToInt32(hfcustid.Value), Convert.ToInt32(hfbilltocustid.Value),
                                                Convert.ToString(hfatmno.Value), Convert.ToInt32(hfrouteno.Value), Convert.ToInt32(hftype.Value), Convert.ToInt32(hfroutetype.Value));
                                }
                                //ScriptManager.RegisterStartupScript(this, this.GetType(), UniqueID, "alert('Record inserted successful');", true);
                                //divloader.Visible = false;
                                //WebDatePicker wdd = Page.Parent.FindControl("WDDbranch") as WebDropDown;
                                //WebDropDown wddbranch = Page.Parent.FindControl("WDDbranch") as WebDropDown;
                                //WebDropDown wddbranch = Page.Parent.FindControl("WDDbilltocust") as WebDropDown;
                                //WebDropDown wddbranch = Page.Parent.FindControl("WDDcustname") as WebDropDown;
                                //WebDropDown wddbranch = Page.Parent.FindControl("Wddroutetype") as WebDropDown;
                                //WebDropDown wddbranch = Page.Parent.FindControl("WDDrouteno") as WebDropDown;
                                //WebDropDown wddbranch = Page.Parent.FindControl("WDDtype") as WebDropDown;
                                //TextBox txt = Page.Parent.FindControl("txtatmnumber") as TextBox;




                                WDDbankname.Focus();



                            }
                            else
                                if (retvalue == "2")
                                {
                                    bindwebgrid(cheque.DailyRunAtmId);
                                    ClearText();
                                    lblstatus.Text = "Record Update successfully";
                                    WDDbankname.Focus();
                                    //ScriptManager.RegisterStartupScript(this, this.GetType(), UniqueID, "alert('Record Update successful');", true);
                                    //divloader.Visible = false;
                                }
                                else if (retvalue == "4")
                                {
                                    lblstatus.Text = "Cheque Number Already Exist";
                                }
                                else if (retvalue == "0")
                                {
                                    lblstatus.Text = "Operation Failed.Please contact Admin";
                                    //ScriptManager.RegisterStartupScript(this, this.GetType(), UniqueID, "alert('Operation Failed.Please contact Admin');", true);
                                    //divloader.Visible = false;
                                }
                        }
                        else
                        {
                            lblstatus.Text = "Please Select ChequeType";
                        }
                    }

                    else
                    {
                        lblstatus.Text = "Please Select ChequeType";
                        //ScriptManager.RegisterStartupScript(this, this.GetType(), UniqueID, "alert('Please Select ChequeType');", true);
                    }

                }
                else
                {
                    lblstatus.Text = "Please Select Bank Name";
                    //ScriptManager.RegisterStartupScript(this, this.GetType(), UniqueID, "alert('Please Select Bank Name');", true);
                }
            }
            else
            {
                lblstatus.Text = "Please Select Bank Name";
            }
        }
        else
        {
            lblstatus.Text = "Please Select Atm";
            //ScriptManager.RegisterStartupScript(this, this.GetType(), UniqueID, "alert('Please Select Atm');", true);
        }
    }
    public void Insertdummy()
    {
        if (!string.IsNullOrEmpty(lblatmid.Text))
        {
            if (Wddchequetype.SelectedItemIndex > 0)
            {
                if (!string.IsNullOrEmpty(Wddchequetype.SelectedValue))
                {
                    lblstatus.Text = "";
                    //divloader.Visible = true;
                    ChequeInformation cheque = new ChequeInformation();
                    cheque.CheckTansId = Convert.ToInt16(lblchektranid.Value);
                    cheque.CheckNumber = string.IsNullOrEmpty(txtcheckno.Text) ? 0 : Convert.ToInt32(txtcheckno.Text);
                    cheque.DailyRunAtmId = Convert.ToInt32(lblatmid.Text);
                    cheque.Amount = string.IsNullOrEmpty(txtamt.Text) ? 0 : Convert.ToDecimal(txtamt.Text);
                    cheque.CheckDate = Convert.ToDateTime(WDatePickcheckdate.Value);
                    cheque.BankName = WDDbankname.SelectedItem.ToString();
                    cheque.BankId = Convert.ToInt16(WDDbankname.SelectedValue);
                    cheque.CustomerName = txtcustomername.Text;
                    cheque.CheckType = Wddchequetype.SelectedValue;
                    cheque.AccountNumber = txtaccountno.Text;
                    cheque.PaymentName = txtpayname.Text;
                    cheque.Remarks = txtremarks.Text;
                    cheque.Addedby = Convert.ToInt32(Session["UserId"]);
                    cheque.reasonid = 0;
                    DateTime DTRunDate;
                    if (lblrundate.Text == "")
                    {
                        DTRunDate = DateTime.Now;
                    }
                    else
                    {
                        DTRunDate = Convert.ToDateTime(lblrundate.Text);
                    }
                    cheque.rundate = DTRunDate;
                    string retvalue = Chequeinsert(cheque);

                    if (retvalue == "1")
                    {

                        bindwebgrid(cheque.DailyRunAtmId);
                        ClearText();
                        lblstatus.Text = "Record inserted successfully";
                        if (Session["IsRoutesheet"] != "1")
                        {
                            bindatmlist(Convert.ToDateTime(lblrundate.Text), Convert.ToInt32(hfbranchid.Value), Convert.ToInt32(hfcustid.Value), Convert.ToInt32(hfbilltocustid.Value),
                                        Convert.ToString(hfatmno.Value), Convert.ToInt32(hfrouteno.Value), Convert.ToInt32(hftype.Value), Convert.ToInt32(hfroutetype.Value));
                        }
                        //ScriptManager.RegisterStartupScript(this, this.GetType(), UniqueID, "alert('Record inserted successful');", true);
                        //divloader.Visible = false;
                        //WebDatePicker wdd = Page.Parent.FindControl("WDDbranch") as WebDropDown;
                        //WebDropDown wddbranch = Page.Parent.FindControl("WDDbranch") as WebDropDown;
                        //WebDropDown wddbranch = Page.Parent.FindControl("WDDbilltocust") as WebDropDown;
                        //WebDropDown wddbranch = Page.Parent.FindControl("WDDcustname") as WebDropDown;
                        //WebDropDown wddbranch = Page.Parent.FindControl("Wddroutetype") as WebDropDown;
                        //WebDropDown wddbranch = Page.Parent.FindControl("WDDrouteno") as WebDropDown;
                        //WebDropDown wddbranch = Page.Parent.FindControl("WDDtype") as WebDropDown;
                        //TextBox txt = Page.Parent.FindControl("txtatmnumber") as TextBox;

                    }
                    else
                        if (retvalue == "2")
                        {
                            bindwebgrid(cheque.DailyRunAtmId);
                            ClearText();
                            lblstatus.Text = "Record Update successfully";
                            WDDbankname.Focus();
                            //ScriptManager.RegisterStartupScript(this, this.GetType(), UniqueID, "alert('Record Update successful');", true);
                            //divloader.Visible = false;
                        }
                        else if (retvalue == "4")
                        {
                            lblstatus.Text = "Cheque Number Already Exist";
                        }
                        else if (retvalue == "0")
                        {
                            lblstatus.Text = "Operation Failed.Please contact Admin";
                            //ScriptManager.RegisterStartupScript(this, this.GetType(), UniqueID, "alert('Operation Failed.Please contact Admin');", true);
                            //divloader.Visible = false;
                        }
                }
                else
                {
                    lblstatus.Text = "Please Select ChequeType";
                }
            }
            else
            {
                lblstatus.Text = "Please Select ChequeType";
            }
        }

        else
        {
            lblstatus.Text = "Please Select Atm";
            //ScriptManager.RegisterStartupScript(this, this.GetType(), UniqueID, "alert('Please Select Atm');", true);
        }
    }


    public void ClearText()
    {

        txtcheckno.Text = "";
        txtamt.Text = "";
        txtcustomername.Text = "";
        txtremarks.Text = "";
        txtpayname.Text = "";
        txtaccountno.Text = "";
        lblchektranid.Value = "0";
        WDDbankname.SelectedItemIndex = 0;
        Wddchequetype.SelectedItemIndex = 0;
        WDatePickcheckdate.Value = DateTime.Now.ToShortDateString();
        lblstatus.Text = "";
    }

    private string Chequeinsert(ChequeInformation cheque)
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
                                    new SqlParameter("@Rundate",cheque.rundate),
                                                                                                         
                                   };
        string retval = ExecuteProcedure("SprC_SaveCheckDetails", parametes);
        return retval;
    }

    String SqlConn = ConfigurationManager.AppSettings["connectionString"];
    String SqlConncheque = ConfigurationManager.AppSettings["connstrcheque"];
    SqlConnection Conn;
    SqlCommand Cmd;
    SqlDataReader dr;



    public void bindbankname()
    {
        string procedureName = "Srp_FetchBankName";
        DataTable dtbankname=ExecuteProceduredata(procedureName);
        dtbankname.DefaultView.Sort = "BankName";
        WDDbankname.DataSource = dtbankname;
        WDDbankname.DataBind();
        WDDbankname.Items.Insert(0, new Infragistics.Web.UI.ListControls.DropDownItem() { Text = " ", Value = "0" });

    }
    public void bindchequetype()
    {
        string procedureName = "Srp_FetchChequetype";
        DataTable dtcheque = ExecuteProceduredata(procedureName);
        dtcheque.DefaultView.Sort = "ChecktypeDesc";
        Wddchequetype.DataSource = dtcheque;
        Wddchequetype.DataBind();
        Wddchequetype.Items.Insert(0, new Infragistics.Web.UI.ListControls.DropDownItem() { Text = " ", Value = "0" });
    }

    public void bindwebgrid(int DailyRunAtmId)
    {
        DataTable dtallcheques = Getwebgrid(DailyRunAtmId);
        if (dtallcheques.Rows.Count > 0)
        {
            wdgcheque.Rows.Clear();
            wdgcheque.DataSource = dtallcheques;
            wdgcheque.DataBind();
        }
        else
        {
            ClearText();
            wdgcheque.Rows.Clear();
            wdgcheque.DataSource = "";
            wdgcheque.DataBind();
        }
    }

    public DataTable Getwebgrid(int DailyRunAtmId)
    {
        SqlParameter[] parametes = { new SqlParameter("@DailyRunAtmId", DailyRunAtmId) };
        dr = Executeprocedurefetching("SprC_FetchCbrCheckInfo", parametes);
        DataTable dtcheque = new DataTable();
        dtcheque.Load(dr);
        return dtcheque;
    }

    public string DeleteAtm(int CheckTansid)
    {
       SqlParameter[] parameter= {new SqlParameter("@CheckTansid",CheckTansid)} ;
       string retvalue = ExecuteProcedure("Spr_DeleteDropBoxAtm", parameter);

            return retvalue;
    }





    private DataTable ExecuteProceduredata(string procedureName)
    {
        Conn = new SqlConnection(SqlConn);
        Conn.Open();
        SqlCommand cmd = new SqlCommand(procedureName, Conn);
        cmd.CommandType = CommandType.StoredProcedure;
        SqlDataReader dr = cmd.ExecuteReader(CommandBehavior.CloseConnection);
        DataTable dt = new DataTable();
        dt.Load(dr);
        return dt;
    }
    private string ExecuteProcedure(string procedureName, SqlParameter[] paramvalue)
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

    private SqlDataReader Executeprocedurefetching(string procedureName, SqlParameter[] paramvalue)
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
        SqlDataReader dr = cmd.ExecuteReader(CommandBehavior.CloseConnection);
        return dr;
    }
    protected void wdgcheque_ItemCommand(object sender, Infragistics.Web.UI.GridControls.HandleCommandEventArgs e)
    {

        int rowIndex;

        Int32.TryParse(e.CommandArgument.ToString(), out rowIndex);
        //Button btn = (Button) wdgcheque.Rows[rowIndex].FindControl("ibedit");
        //btn.Attributes.Add("OnClientClick ", "conformation()");
        //btnsave.Attributes.Add("OnClientClick ", "conformation()");
        if (e.CommandName == "Edit")
        {
            lblstatus.Text = "";
            lblchektranid.Value = wdgcheque.Rows[rowIndex].Items[10].Value.ToString();
            txtcheckno.Text = wdgcheque.Rows[rowIndex].Items[7].Value.ToString();
            //cheque.DailyRunAtmId = 1;
            txtamt.Text = wdgcheque.Rows[rowIndex].Items[3].Value.ToString();
            WDatePickcheckdate.Value = wdgcheque.Rows[rowIndex].Items[4].Value.ToString();
            //WDDbankname.Items.FindItemByValue(wdgcheque.Rows[rowIndex].Items[1].Value.ToString()).Selected = true;    
            WDDbankname.SelectedValue = wdgcheque.Rows[rowIndex].Items[11].Value.ToString();
            txtcustomername.Text = wdgcheque.Rows[rowIndex].Items[5].Value.ToString();
            //Wddchequetype.Items.FindItemByValue(wdgcheque.Rows[rowIndex].Items[6].Value.ToString()).Selected = true;
            Wddchequetype.SelectedValue = wdgcheque.Rows[rowIndex].Items[12].Value.ToString().Trim();
            txtaccountno.Text = wdgcheque.Rows[rowIndex].Items[6].Value.ToString();
            txtpayname.Text = wdgcheque.Rows[rowIndex].Items[2].Value.ToString();
            txtremarks.Text = wdgcheque.Rows[rowIndex].Items[9].Value.ToString();

            //cheque.Addedby = 1;
        

        }
        else if (e.CommandName == "delete")
        {

            string retvalue = DeleteAtm(Convert.ToInt32(wdgcheque.Rows[rowIndex].Items[10].Value.ToString()));

            if (retvalue == "1")
            {
                bindwebgrid(Convert.ToInt32(lblatmid.Text));
                if (Session["IsRoutesheet"] != "1")
                {

                    lblstatus.Text = "Record Deleted successfully";
                    bindatmlist(Convert.ToDateTime(lblrundate.Text), Convert.ToInt32(hfbranchid.Value), Convert.ToInt32(hfcustid.Value), Convert.ToInt32(hfbilltocustid.Value),
                                             Convert.ToString(hfatmno.Value), Convert.ToInt32(hfrouteno.Value), Convert.ToInt32(hftype.Value), Convert.ToInt32(hfroutetype.Value));
                }
            }
            else
            {
                lblstatus.Text = "please Contact Admin.";
            }
        }
        

    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        ClearText();
    }
    protected void wdgcheque_PageIndexChanged(object sender, Infragistics.Web.UI.GridControls.PagingEventArgs e)
    {
         //wdgcheque.Page= e.OldPageIndex

        bindwebgrid(Convert.ToInt32(lblatmid.Text));
    }
    protected void WDDbankname_SelectionChanged(object sender, Infragistics.Web.UI.ListControls.DropDownSelectionChangedEventArgs e)
    {
        if (WDDbankname.SelectedItemIndex > 0)
        {
            lblstatus.Text = "";
        }
        WDDbankname.Focus();
    }
    protected void Wddchequetype_SelectionChanged(object sender, Infragistics.Web.UI.ListControls.DropDownSelectionChangedEventArgs e)
    {
        if (Wddchequetype.SelectedItemIndex > 0)
        {
            lblstatus.Text = "";
        }
        Wddchequetype.Focus();
    }

    protected void wdgcheque_DataFiltered(object sender, FilteredEventArgs e)
    {
        if (!string.IsNullOrEmpty(lblatmid.Text))
        {

            bindwebgrid(Convert.ToInt32(lblatmid.Text));
        }
        //bindwebgrid(Convert.ToInt32(lblatmid.Text));
        //bool firstTime = true;
        //StringBuilder filterMessage = new StringBuilder();

        //string filterValue = ((Infragistics.Web.UI.GridControls.RuleTextNode)(e.ColumnFilters[0].Condition)).Value;
        //TextFilterRules filterRule = ((Infragistics.Web.UI.GridControls.RuleTextNode)(e.ColumnFilters[0].Condition)).Rule;


      

        //foreach (ColumnFilter column in e.ColumnFilters)
        //{
        //    if (String.IsNullOrEmpty(column.ColumnKey))
        //        continue;

        //    if (!firstTime)
        //    {
        //        filterMessage.Append(" | ");
        //    }

        //           string filter = column.ColumnKey;
        //      string condition= column.Condition.GetFilterRuleString(column.ColumnKey);
        //      filterMessage.Append(filter);
        //    firstTime = false;
        //}
      


    }
    protected void wdgcheque_Init(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(lblatmid.Text))
        {

            bindwebgrid(Convert.ToInt32(lblatmid.Text));
        }
    }


    public void bindatmlist(DateTime date, int branchid, int custid, int billtocustid, string atmnumber, int routeid, int typeid, int routeindata)
    {

             GridView dgvatms=this.Parent.FindControl("dgvatms") as GridView;
       
             DataTable dtatmlist = GetAtmlist(date, branchid, custid, billtocustid, atmnumber, routeid, typeid, routeindata);      
             dgvatms.DataSource=dtatmlist;
             dgvatms.DataBind();

    }

      public DataTable GetAtmlist(DateTime date, int branchid, int custid, int billtocustid, string atmnumber, int routeid, int typeid, int routeindata)
        {
          string procedureName="SprC_DailyAtmList";
           SqlParameter[] parametes = {new SqlParameter("@date",date), 
                                          new SqlParameter("@branchid",branchid),
                                          new SqlParameter("@Bankid",custid),
                                          new SqlParameter("@BilltoCustID",billtocustid),
                                          new SqlParameter("@atmnumber",atmnumber),
                                          new SqlParameter("@routeid",routeid),
                                          new SqlParameter("@RouteType",typeid),
                                          
                                           new SqlParameter("@Routedata",routeindata)
                                       };

            Conn = new SqlConnection(SqlConn);
            Conn.Open();
            SqlCommand cmd = new SqlCommand(procedureName, Conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = 2000;
            foreach (SqlParameter obj in parametes)
            {
                cmd.Parameters.Add(obj);
            }
            SqlDataReader dr = cmd.ExecuteReader(CommandBehavior.CloseConnection);
            DataTable dtatmlist = new DataTable();
            dtatmlist.Load(dr);
            return dtatmlist;

        }


      protected void Wddchequetype_SelectionChanged1(object sender, DropDownSelectionChangedEventArgs e)
      {

        string ChecktypeId=  Wddchequetype.SelectedValue;

        if (ChecktypeId == "3")
        {
             lblstatus.Text = "";
            Rfdpayname.Enabled = false;
            Rfdpayname.EnableClientScript = false;

            Rfvamt.Enabled = false;
            Rfvamt.EnableClientScript = false;

            REVa2.Enabled = false;
            REVa2.EnableClientScript = false;

            Rfvaccountno.Enabled = false;
            Rfvaccountno.EnableClientScript = false;

            //REV3.Enabled = false;
            //REV3.EnableClientScript = false;

            Rfvchequeno.Enabled = false;
            Rfvchequeno.EnableClientScript = false;

            RExprVa1.Enabled = false;
            RExprVa1.EnableClientScript = false;
        }
        else
        {
             lblstatus.Text = "";
            Rfdpayname.Enabled = true;
            Rfdpayname.EnableClientScript = true;

            Rfvamt.Enabled = true;
            Rfvamt.EnableClientScript = true;

            REVa2.Enabled = true;
            REVa2.EnableClientScript = true;

            Rfvaccountno.Enabled = true;
            Rfvaccountno.EnableClientScript = true;

            //REV3.Enabled = true;
            //REV3.EnableClientScript = true;

            Rfvchequeno.Enabled = true;
            Rfvchequeno.EnableClientScript = true;

            RExprVa1.Enabled = true;
            RExprVa1.EnableClientScript = true;
        }
         Wddchequetype.Focus();


      }
}