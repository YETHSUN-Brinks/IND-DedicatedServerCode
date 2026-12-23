using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Text;
using BASS.BrinksArya;


public partial class Run_TR_traddorder : System.Web.UI.Page
{
    string referencepage;
    protected void Page_Load(object sender, EventArgs e)
    {



        lblprjname.Text = "<font size=5 color=#ffffff face=Impact>&nbsp;Brinks </font>" +
                  "<font size=5 color=#ffffff face=impact><i>e</i></font>&nbsp;" +
                  "<font size=5 color=#ffffff face=Impact>CDP</font>&nbsp;" +
                  "<font size=3 color=#ffffff face=Impact>v</font>&nbsp;" +
                  "<font size=5 color=#ffffff face=Impact>" + ConfigurationManager.AppSettings["version"] + "</font>&nbsp;" +
                  "<font size=5 color=#ffffff face=Impact>" + ConfigurationManager.AppSettings["servername1"] + " Server</font>";
        lblusername.Text = " " + Convert.ToString(Session["UserName"]);
        imglogo.ImageUrl = "~/Images/logo.gif";
        // lblcr.Text = "(c) Copyright Brinks India Pvt. Ltd.";
        athelp.HRef = "#";
        athelp.HRef = "#";
        atso.HRef = "~/Logout.aspx";


        if (!IsPostBack)
        {
            
            ViewState["previousURL"] = HttpContext.Current.Request.UrlReferrer.AbsoluteUri.ToString();

            //referencepage = HttpContext.Current.Request.UrlReferrer.AbsoluteUri;
            //txtfrompickup.Text = DateTime.Now.ToShortDateString();

            lblusername.Text = (string)(Session["UserName"]);
            HdnuserID.Value = Convert.ToString(Session["UserId"]);

           
            getcustomerforIAC();
            getBranch();

            if (Request.QueryString["flg"].ToString() == "1" || Request.QueryString["flg"].ToString() == "2")
            {
                GetDailyRunInfo(Request.QueryString["drid"]);
                HdnDailyrunid.Value = Request.QueryString["drid"];

                this.ddlbranch.Items.FindByValue(this.HdnBranchid.Value).Selected = true;
                this.ddlbranch.Enabled = false;
                getRoute();
                this.ddlroute.Items.FindByValue(this.HdnDailyrunid.Value).Selected = true;
                this.ddlroute.Enabled = false;
            }
            else if (Request.QueryString["flg"].ToString() == "3")
            {
                DataTable dt = new DataTable();
                dt = GetData(string.Format("select convert(varchar(10),getdate(),103) currentDate"));

                this.lblrundate.Text = dt.Rows[0]["currentDate"].ToString();
                getRoute();
            }


            BindBlankGrid();





        }

    }

    public void BindBlankGrid()
    {
        DataTable dtFunding = new DataTable();

        dtFunding.Columns.AddRange(new DataColumn[13] {new DataColumn("Orderid", typeof(int)),
            new DataColumn("Customername", typeof(string)),
            new DataColumn("Address", typeof(string)),
            new DataColumn("Pickupdate", typeof(DateTime)),
             new DataColumn("Quantity", typeof(int)),
            new DataColumn("Weight", typeof(string)),
            new DataColumn("Value", typeof(double)),
            new DataColumn("Pouchno", typeof(int)),
            new DataColumn("Servicetype", typeof(int)),
            new DataColumn("branchid", typeof(int)),
            new DataColumn("atmofficer1id", typeof(int)),
            new DataColumn("arrivaltime", typeof(DateTime)),
            new DataColumn("dailyrunid", typeof(string)),


         });


        dlrgrid.DataSource = dtFunding;
        dlrgrid.DataBind();
    }


    public void getcustomerforIAC()
    {
        DataTable dt = new DataTable();
        dt = GetData(string.Format("sp_getcustomerforIAC"));
        ddlcustomer.DataSource = dt;
        ddlcustomer.DataTextField = "customername";
        ddlcustomer.DataValueField = "customerid";
        ddlcustomer.DataBind();
        ddlcustomer.Items.Insert(0, new ListItem("--Select--", "0"));

    }

    public void getBranch()
    {
        DataTable dt = new DataTable();
        dt = GetData(string.Format("select branchid,branchname from v_branch where branchid in (" + Session["branchids"].ToString() + ") order by branchname" ));
        ddlbranch.DataSource = dt;
        ddlbranch.DataTextField = "branchname";
        ddlbranch.DataValueField = "branchid";
        ddlbranch.DataBind();
        ddlbranch.Items.Insert(0, new ListItem("--Select--", "0"));

    }

    public void getRoute()
    {
        DataTable dt = new DataTable();
        if (Request.QueryString["flg"].ToString() == "1" )
        { 
            dt = GetData(string.Format("BGS_GetRoute '{0}','{1}','{2}'", lblrundate.Text.ToString(), this.ddlbranch.SelectedItem.Value, "0"));
        }
        else
        {
            dt = GetData(string.Format("BGS_GetRoute '{0}','{1}','{2}'", lblrundate.Text.ToString(), this.ddlbranch.SelectedItem.Value, "1"));
        }
        ddlroute.DataSource = dt;
        ddlroute.DataTextField = "routeno";
        ddlroute.DataValueField = "dailyrunid";
        ddlroute.DataBind();
        ddlroute.Items.Insert(0, new ListItem("--Select--", "0"));

    }

    public void getRouteDetail()
    {
        DataTable dt = new DataTable();
        dt = GetData(string.Format("BGS_GetRouteDetail '{0}'", this.ddlroute.SelectedItem.Value));
        this.lblvehicleno.Text = dt.Rows[0]["vehicleno"].ToString();
        this.lblvehicletype.Text = dt.Rows[0]["vehicletype"].ToString();
        this.lblFirstCustodian.Text = dt.Rows[0]["atmo1"].ToString();
        this.HdnDailyrunid.Value = dt.Rows[0]["dailyrunid"].ToString();
        this.HdnBranchid.Value = dt.Rows[0]["branchid"].ToString();
        this.Hdnatmofficer1empid.Value = dt.Rows[0]["atmofficer1empid"].ToString();
        this.Hdnatmofficer2empid.Value = dt.Rows[0]["atmofficer2empid"].ToString();
        this.HdnisCompleted.Value = dt.Rows[0]["iscompleted"].ToString();
    }

    public void GetDailyRunInfo(string drid)
    {

        DataTable dt = GetData(string.Format("sp_getruotedetail '{0}'", drid));
        if (dt.Rows.Count > 0)
        {

            Hdnatmofficer1empid.Value = dt.Rows[0]["atmofficer1empid"].ToString();
            Hdnatmofficer2empid.Value = dt.Rows[0]["atmofficer2empid"].ToString();
            HdnisCompleted.Value = dt.Rows[0]["iscompleted"].ToString();
            HdnBranchid.Value = dt.Rows[0]["branchid"].ToString();
            HdnRundate.Value = dt.Rows[0]["rundate"].ToString();

            lblrundate.Text = dt.Rows[0]["rundate"].ToString();
            //lblBranch.Text = dt.Rows[0]["branchname"].ToString();
            lblFirstCustodian.Text = dt.Rows[0]["atmof1name"].ToString();
            
            lblvehicleno.Text = dt.Rows[0]["vehicleno"].ToString();
            lblvehicletype.Text = dt.Rows[0]["vehicleoption"].ToString();


        }


    }

    protected void ddlcustomer_SelectedIndexChanged(object sender, EventArgs e)
    {
        //int branchid = Convert.ToInt32(ddlbranch.SelectedValue);
        //int billtocustid = Convert.ToInt32(ddlbilltocustomer.SelectedValue);
        //int servicecustomerid = Convert.ToInt32(ddlcustomer.SelectedValue);
        //Bindfeederbranch(branchid, billtocustid, servicecustomerid);
    }

    protected void ibsearch_Click(object sender, ImageClickEventArgs e)
    {

        if (this.ddlbranch.SelectedItem.Text.ToString() == "--Select--")
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('Please select branch & route.');", true);
            return;
        }

        if (this.ddlroute.SelectedItem.Text.ToString() == "--Select--")
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('Please select route.');", true);
            return; 
        }
        GetOrderDetails();

    }



    protected void GetOrderDetails()
    {

        string strfrompickupdate = "";
        string strtopickupdate = "";
        string strfromdeliverydate = "";
        string strtodeliverydate = "";
        int custid = 0;
        string customername = "";
        string strorderno = "";
        string strpouchno = "";
        string jobtype = "ALL";
        string branchid = this.HdnBranchid.Value;

        jobtype = this.ddljobtype.SelectedItem.Value;

        if (txtfrompickup.Text != "")
        {

            strfrompickupdate = txtfrompickup.Text.ToString();

        }

        if (txttopickup.Text != "")
        {
            strtopickupdate = txttopickup.Text.ToString();
        }

       

        if (ddlcustomer.SelectedValue != "0")
        {

            custid = Convert.ToInt32(ddlcustomer.SelectedItem.Value);

        }
       

        if (txtorderno.Text != "")
        {
            strorderno = txtorderno.Text;

        }

        if (txtpouchno.Text != "")
        {
            strpouchno = txtpouchno.Text;
        }

        dlrgrid.DataSource = GetData(string.Format("Sp_Getordertrackingdata '{0}','{1}','{2}','{3}','{4}','{5}','{6}'", branchid, strfrompickupdate, strtopickupdate, jobtype, strorderno, strpouchno, custid));

        dlrgrid.DataBind();


    }

    private static DataTable GetData(string query)
    {
        //string constr = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;

        string constr = ConfigurationManager.AppSettings["connectionString"];

        using (SqlConnection con = new SqlConnection(constr))
        {

            using (SqlCommand cmd = new SqlCommand())
            {

                cmd.CommandText = query;

                using (SqlDataAdapter sda = new SqlDataAdapter())
                {

                    cmd.Connection = con;

                    sda.SelectCommand = cmd;

                    using (DataSet ds = new DataSet())
                    {

                        DataTable dt = new DataTable();
                        sda.Fill(dt);
                        return dt;

                    }

                }

            }

        }

    }


    protected void chkboxSelectAll_CheckedChanged(object sender, EventArgs e)
    {

        CheckBox ChkBoxHeader = (CheckBox)dlrgrid.HeaderRow.FindControl("chkboxSelectAll");
        foreach (GridViewRow row in dlrgrid.Rows)
        {
            CheckBox ChkBoxRows = (CheckBox)row.FindControl("chkEmp");


            if (ChkBoxHeader.Checked == true)
            {
                ChkBoxRows.Checked = true;

            }
            else
            {
                ChkBoxRows.Checked = false;

            }
        }
    }



    protected void chkEmp_CheckedChanged(object sender, EventArgs e)
    {


    }


    protected void dlrgrid_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        dlrgrid.PageIndex = e.NewPageIndex;
        GetOrderDetails();

    }

    protected void dlrgrid_RowCommand(object sender, GridViewCommandEventArgs e)
    {

        BASS.BrinksArya.BusinessLogicLayer.DailyRun obj = new BASS.BrinksArya.BusinessLogicLayer.DailyRun();
        SqlConnection BSCon = new SqlConnection();

        if (e.CommandName == "Add")
        {
            if (this.ddlbranch.SelectedItem.Text.ToString() == "--Select--")
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('Please select branch & route.');", true);
                return;
            }

            if (this.ddlroute.SelectedItem.Text.ToString() == "--Select--")
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('Please select route.');", true);
                return;
            }

            DataTable dt = new DataTable();


            int Orderid;
            int Pickupid;
            int Deliveryid;
            int isCompleted;
            string pickup_delivery;
            int atmofficer1id;
            int atmofficer2id;
            string dailyrunid;
            int addedby;
            string jobtype;


            int index = Convert.ToInt32(e.CommandArgument);
            try
            {

                GridViewRow row = dlrgrid.Rows[index];

                if (row.RowType == DataControlRowType.DataRow)
                {

                    bool isChecked = dlrgrid.Rows[index].Cells[0].Controls.OfType<CheckBox>().FirstOrDefault().Checked;
                    if (isChecked)
                    {
                        
                        HiddenField HdnOrderid = (row.FindControl("HdnOrderid") as HiddenField);
                        Orderid = Convert.ToInt32(HdnOrderid.Value);

                        HiddenField HdnPickupid = (row.FindControl("HdnPickupid") as HiddenField);
                        Pickupid = Convert.ToInt32(HdnPickupid.Value);

                        HiddenField HdnDeliveryid = (row.FindControl("HdnDeliveryid") as HiddenField);
                        Deliveryid = Convert.ToInt32(HdnDeliveryid.Value);

                        TextBox txtETA = (row.FindControl("txtETA") as TextBox);
                        
                        HiddenField hdnjobtype = (row.FindControl("hdnjobtype") as HiddenField);
                        jobtype = hdnjobtype.Value;

                        atmofficer1id = Convert.ToInt32(Hdnatmofficer1empid.Value);
                        atmofficer2id = Convert.ToInt32(Hdnatmofficer2empid.Value);
                        isCompleted = Convert.ToInt32(HdnisCompleted.Value);
                        dailyrunid = HdnDailyrunid.Value;
                        addedby = Convert.ToInt32(HdnuserID.Value);




                        //if (dt.Rows.Count > 0)
                        //{
                            BSCon = new SqlConnection(ConfigurationManager.AppSettings["connectionString"].ToString());
                            BSCon.Open();
                            string st;
                            SqlCommand cmd = new SqlCommand("BGS_InsertJobInRoute", BSCon);
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@dailyrunid", dailyrunid);
                            cmd.Parameters.AddWithValue("@jobid", Orderid);
                            cmd.Parameters.AddWithValue("@arrivaltime", txtETA.Text);
                            cmd.Parameters.AddWithValue("@atmofficer1empid", atmofficer1id);
                            cmd.Parameters.AddWithValue("@atmofficer2empid", atmofficer2id);
                            cmd.Parameters.AddWithValue("@iscompleted", isCompleted);
                        cmd.Parameters.AddWithValue("@jobtype", jobtype);
                        cmd.Parameters.AddWithValue("@addedby", addedby);

                        cmd.Parameters.Add("@retVal",SqlDbType.VarChar, 25);
                        cmd.Parameters["@retVal"].Direction = ParameterDirection.Output;
                        cmd.Parameters.Add("@retMessage", SqlDbType.VarChar, 500);
                        cmd.Parameters["@retMessage"].Direction = ParameterDirection.Output;

                        cmd.ExecuteNonQuery();

                            

                            if (cmd.Parameters["@retVal"].Value.ToString() == "SUCCESS")
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('"+ cmd.Parameters["@retMessage"].Value.ToString() + "');", true);
                                GetOrderDetails();
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('" + cmd.Parameters["@retMessage"].Value.ToString() + "');", true);
                            }

                    }

                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('Please check the checkbox');", true);

                    }



                }

            }

            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                BSCon.Close();
                BSCon.Dispose();
            }

        }

    }


    

    protected void btnsaved_Click(object sender, EventArgs e)
    {

        BASS.BrinksArya.BusinessLogicLayer.DailyRun obj = new BASS.BrinksArya.BusinessLogicLayer.DailyRun();

        DataTable dt = new DataTable();


        int Orderid;
        string Customername;
        string Address;
        DateTime Pickupdate;
        int Quantity;
        string Weight;
        decimal Value;
        int Pouchno;
        int Servicetype;
        int branchid;
        int atmofficer1id;
        DateTime arrivaltime;
        string dailyrunid;



        dt.Columns.AddRange(new DataColumn[13] {new DataColumn("Orderid", typeof(int)),
            new DataColumn("Customername", typeof(string)),
	        new DataColumn("Address", typeof(string)),
	        new DataColumn("Pickupdate", typeof(DateTime)),
         	new DataColumn("Quantity", typeof(int)),
	        new DataColumn("Weight", typeof(string)),
            new DataColumn("Value", typeof(double)),
            new DataColumn("Pouchno", typeof(int)),
            new DataColumn("Servicetype", typeof(int)),
            new DataColumn("branchid", typeof(int)),
            new DataColumn("atmofficer1id", typeof(int)),
            new DataColumn("arrivaltime", typeof(DateTime)),
            new DataColumn("dailyrunid", typeof(string)),
            


         });

        try
        {

            int i = 0;
            foreach (GridViewRow row in dlrgrid.Rows)
            
            
            {
                CheckBox chkRow = (row.FindControl("chkEmp") as CheckBox);


                if (chkRow.Checked)
                {


                    i = i + 1;
                    DropDownList ddlservicetype = (row.FindControl("ddlserviceType") as DropDownList);
                    if (ddlservicetype.SelectedIndex == 0)
                    {

                        ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('Please select service type.');", true);
                        return;

                    }


                    HiddenField Hdnvcbid = (row.FindControl("HdnOrderid") as HiddenField);
                    Orderid = Convert.ToInt32(Hdnvcbid.Value);

                    HiddenField HdnCustomer = (row.FindControl("HdnCustomer") as HiddenField);
                    Customername = HdnCustomer.Value;

                    HiddenField HdnAddress = (row.FindControl("HdnAddress") as HiddenField);
                    Address = HdnAddress.Value;

                    HiddenField HdnPickupDate = (row.FindControl("HdnPickupDate") as HiddenField);
                    // Pickupdate = Convert.ToDateTime(HdnPickupDate.Value);
                    Pickupdate = DateTime.Now;

                    HiddenField Hdnquantity = (row.FindControl("Hdnquantity") as HiddenField);
                    Quantity = Convert.ToInt32(Hdnquantity.Value);

                    HiddenField HdnWeight = (row.FindControl("HdnWeight") as HiddenField);
                    Weight = HdnWeight.Value;

                    HiddenField Hdnvalue = (row.FindControl("Hdnvalue") as HiddenField);
                    Value = Convert.ToDecimal(Hdnvalue.Value);

                    HiddenField Hdnpouchno = (row.FindControl("Hdnpouchno") as HiddenField);
                    Pouchno = Convert.ToInt32(Hdnpouchno.Value);

                    DropDownList ddlservicetypeid = (row.FindControl("ddlserviceType") as DropDownList);
                    Servicetype = Convert.ToInt32(ddlservicetypeid.SelectedValue);


                    TextBox txtarrvialtime = (row.FindControl("txtarrvialtime") as TextBox);
                    string a = txtarrvialtime.Text;



                    if (a != "")
                    {
                        arrivaltime = Convert.ToDateTime(HdnRundate.Value + " " + a);
                    }
                    else
                    {
                        arrivaltime = Convert.ToDateTime(HdnRundate.Value);
                    }



                    branchid = Convert.ToInt32(HdnBranchid.Value);

                    atmofficer1id = Convert.ToInt32(Hdnatmofficer1empid.Value);

                    dailyrunid = HdnDailyrunid.Value;

                    dt.Rows.Add(Orderid, Customername, Address, Pickupdate, Quantity, Weight, Value, Pouchno, Servicetype, branchid, atmofficer1id, arrivaltime, dailyrunid);

                }


            }

            if (i == 0)
            {

                ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('Please check at lest one checkbox');", true);

            }


              if (dt.Rows.Count > 0)
              {


                        obj.dt = dt;
                        obj.AddedBy = Convert.ToInt32(HdnuserID.Value);
                        obj.InsertdailyrunIAC();

                        Hdnreturnval.Value = Convert.ToString(obj.branchid);

                        if (Hdnreturnval.Value == "1")
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('Record Save Successfully');", true);
                            GetOrderDetails();
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('Record Not Save!');", true);

                        }


                    }


        }

        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {

        }


    }


    protected void dlrgrid_RowDataBound(object sender, GridViewRowEventArgs e)
    {


        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //Find the DropDownList in the Row
            DropDownList ddlserviceType = (e.Row.FindControl("ddlserviceType") as DropDownList);

            // Label lblcity = (e.Row.FindControl("lblcity") as Label);

            DataTable dt = GetData(string.Format("Sp_getservicetypeorder"));
            ddlserviceType.DataSource = dt;
            ddlserviceType.DataTextField = "servicetype";
            ddlserviceType.DataValueField = "servicetypeid";
            ddlserviceType.DataBind();
            ddlserviceType.Items.Insert(0, new ListItem("Select", "0"));


            //  string branchid = (e.Row.FindControl("lblBranch") as Label).Text;
            //  ddlbranch.Items.FindByValue(branchid).Selected = true;

        }


    }



    protected void ddlbranch_SelectedIndexChanged(object sender, EventArgs e)
    {
        getRoute();
    }

    protected void ddlroute_SelectedIndexChanged(object sender, EventArgs e)
    {
        getRouteDetail();
    }

    protected void Btncancel_Click(object sender, EventArgs e)
    {
        
        Response.Redirect(ViewState["previousURL"].ToString());
    }
}
