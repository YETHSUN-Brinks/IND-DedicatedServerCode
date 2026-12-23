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


public partial class Run_TR_traddcase : System.Web.UI.Page
{

   static string Headerflag ;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            ViewState["Griddata"] = "";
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

            BindBranch();

           // BindCustomer();
            ddlcustomer.Items.Insert(0, "---Select---");
            lblusername.Text = (string)(Session["UserName"]);
            HdnuserID.Value = Convert.ToString(Session["UserId"]);
            GetDailyRunInfo(Request.QueryString["drid"]);
            HdnDailyrunid.Value = Request.QueryString["drid"];

            if (Request.QueryString["Headerflag"] != null && Request.QueryString["Headerflag"].ToString()!="")
            {
                 Headerflag = Request.QueryString["Headerflag"].ToString();
            
            }
            dlrgrid.DataSource = null;
            dlrgrid.DataBind();

            //added by mithila on 19/05/2017
            BindBGVSCompany();

        }



    }

    private void BindCustomer()
    {
        DataTable dtcustomer = new DataTable();
        string _sql = "SP_Getcustomername";

        dtcustomer = GetData(string.Format(_sql));

        ddlcustomer.DataSource = dtcustomer;
        ddlcustomer.DataTextField = "customername";
        ddlcustomer.DataValueField = "customerid";
        ddlcustomer.DataBind();
    }

    private void BindBranch()
    {
        DataTable dtbranch = new DataTable();
        string _sql = "select 0 branchid ,'--Select--' branchname union select branchid , branchname from V_branch order by branchname";

        dtbranch = GetData(string.Format(_sql));

        ddlBranch.DataSource = dtbranch;
        ddlBranch.DataTextField = "branchname";
        ddlBranch.DataValueField = "branchid";
        ddlBranch.DataBind();

    }

    public void GetDailyRunInfo(string drid)
    {

        DataTable dt = GetData(string.Format("sp_getruotedetail '{0}'", drid));
        if (dt.Rows.Count > 0)
        {

            Hdnatmofficer1empid.Value = dt.Rows[0]["atmofficer1empid"].ToString();
            HdnBranchid.Value = dt.Rows[0]["branchid"].ToString();
            HdnRundate.Value = dt.Rows[0]["rundate"].ToString();

            lblrundate.Text = dt.Rows[0]["rundate"].ToString();
            lblBranch.Text = dt.Rows[0]["branchname"].ToString();
            lblFirstCustodian.Text = dt.Rows[0]["atmof1name"].ToString();
            lblRunNumber.Text = dt.Rows[0]["runno"].ToString();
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

        GetCaseDetails();

    }



    protected void GetCaseDetails()
    {



        //if (txtfrompickup.Text != "")
        //{

        //    string abc = txtfrompickup.Text.ToString();
        //    string[] split = abc.Split('/');
        //    strfrompickupdate = split[1] + "/" + split[0] + "/" + split[2];


        //}

        //if (txttopickup.Text != "")
        //{
        //    string p = txttopickup.Text.ToString();
        //    string[] split = p.Split('/');
        //    strtopickupdate = split[1] + "/" + split[0] + "/" + split[2];

        //}

        //if (txtfromdelivery.Text != "")
        //{
        //    string d = txtfromdelivery.Text.ToString();
        //    string[] split = d.Split('/');
        //    strfromdeliverydate = split[1] + "/" + split[0] + "/" + split[2];

        //}

        //if (txttodelivery.Text != "")
        //{

        //    string a = txttodelivery.Text.ToString();
        //    string[] split = a.Split('/');
        //    strtodeliverydate = split[1] + "/" + split[0] + "/" + split[2];

        //}

        //if (ddlcustomer.SelectedIndex!=0)
        //{
        //    custid =Convert.ToInt32(ddlcustomer.SelectedValue);

        //}

        //if (txtorderno.Text != "")
        //{
        //    strorderno = txtorderno.Text;

        //}

        //if (txtpouchno.Text != "")
        //{
        //    strpouchno = txtpouchno.Text;
        //}
        //modified by mithila on 19/05/2017
        
            dlrgrid.DataSource = GetData(string.Format("SP_GetCaseDetail {0},'{1}','{2}',{3},'{4}','{5}',{6}", ddlBranch.SelectedItem.Value, txtfromdelivery.Text, txttodelivery.Text, ddlcustomer.SelectedIndex, txtcase.Text, txtkit.Text,ddlcompany.SelectedIndex));
            dlrgrid.DataBind();
       
         if (Convert.ToInt32(ddlcompany.SelectedIndex) == 0)
        {
            //ScriptManager.RegisterClientScriptBlock(this, GetType(), "alert", "alert ('Please Select Company')", true);
            //return;
        }
         if (Convert.ToInt32(ddlcustomer.SelectedIndex) == 0)
        {
            //ScriptManager.RegisterClientScriptBlock(this, GetType(), "alert", "alert ('Please Select Entity')", true);
            //return;
        }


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
        GetCaseDetails();

    }


    protected void dlrgrid_RowCommand(object sender, GridViewCommandEventArgs e)
    {

        BASS.BrinksArya.BusinessLogicLayer.DailyRun obj = new BASS.BrinksArya.BusinessLogicLayer.DailyRun();

        if (e.CommandName == "Add")
        {
            DataTable dt = new DataTable();


            int caseid;
            string Customername;
            string Address;
            DateTime Deliverydate;
            string caseno;
            string kitno;
            string beneficiaryname;
            string branchname;
            int Servicetype;

            int atmofficer1id;
            DateTime arrivaltime;
            string dailyrunid;



            dt.Columns.AddRange(new DataColumn[12] {new DataColumn("caseid", typeof(int)),
            new DataColumn("Customername", typeof(string)),
	        new DataColumn("Address", typeof(string)),
	        new DataColumn("Deliverydate", typeof(DateTime)),
         	new DataColumn("caseno", typeof(string)),
	        new DataColumn("kino", typeof(string)),
            new DataColumn("beneficiaryname", typeof(string)),
            new DataColumn("branchname", typeof(string)),
            new DataColumn("Servicetype", typeof(int)),
          
            new DataColumn("atmofficer1id", typeof(int)),
            new DataColumn("arrivaltime", typeof(DateTime)),
            new DataColumn("dailyrunid", typeof(string)),
            


         });

            int index = Convert.ToInt32(e.CommandArgument);
            try
            {

                GridViewRow row = dlrgrid.Rows[index];

                if (row.RowType == DataControlRowType.DataRow)
                {

                    bool isChecked = dlrgrid.Rows[index].Cells[0].Controls.OfType<CheckBox>().FirstOrDefault().Checked;
                    if (isChecked)
                    {
                        DropDownList ddlservicetype = (row.FindControl("ddlserviceType") as DropDownList);
                        if (ddlservicetype.SelectedIndex == 0)
                        {

                            ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('Please select service type.');", true);
                            return;

                        }


                        HiddenField Hdncaseid = (row.FindControl("Hdncaseid") as HiddenField);
                        caseid = Convert.ToInt32(Hdncaseid.Value);

                        HiddenField HdnCustomer = (row.FindControl("HdnCustomer") as HiddenField);
                        Customername = HdnCustomer.Value;

                        HiddenField HdnAddress = (row.FindControl("HdnAddress") as HiddenField);
                        Address = HdnAddress.Value;

                        HiddenField HdnDeliverydate = (row.FindControl("HdnDeliverydate") as HiddenField);
                        // Pickupdate = Convert.ToDateTime(HdnPickupDate.Value);
                        Deliverydate = DateTime.Now;

                        HiddenField Hdncaseno = (row.FindControl("Hdncaseno") as HiddenField);
                        caseno = Convert.ToString(Hdncaseno.Value);

                        HiddenField Hdnkitno = (row.FindControl("Hdnkitno") as HiddenField);
                        kitno = Hdnkitno.Value;

                        HiddenField Hdnbranchname = (row.FindControl("Hdnbranchname") as HiddenField);
                        branchname = Convert.ToString(Hdnbranchname.Value);

                        HiddenField HdnBenificiaryname = (row.FindControl("HdnBenificiaryname") as HiddenField);
                        beneficiaryname = Convert.ToString(HdnBenificiaryname.Value);

                        DropDownList ddlserviceType = (row.FindControl("ddlserviceType") as DropDownList);
                        Servicetype = Convert.ToInt32(ddlserviceType.SelectedItem.Value);


                        TextBox txtarrvialtime = (row.FindControl("txtarrvialtime") as TextBox);
                        string a = txtarrvialtime.Text;



                        if (a != "")
                        {
                            arrivaltime = Convert.ToDateTime(HdnRundate.Value + " " + a);
                        }
                        else
                        {
                           // arrivaltime = Convert.ToDateTime(HdnRundate.Value);
                            arrivaltime = Convert.ToDateTime("08/03/2017");
                        }



                        // branchid = Convert.ToInt32(HdnBranchid.Value);

                        atmofficer1id = Convert.ToInt32(Hdnatmofficer1empid.Value);

                        dailyrunid = HdnDailyrunid.Value;

                        dt.Rows.Add(caseid, Customername, Address, Deliverydate, caseno, kitno, branchname, beneficiaryname, Servicetype, atmofficer1id, arrivaltime, dailyrunid);

                        if (dt.Rows.Count > 0)
                        {

			    //Added by Aakash 12/06/2016 (Dailyrun finalization Value)                           
                            Headerflag = "1";
                            //----------END------------//
                            //obj.dt = dt;
                            //obj.AddedBy = Convert.ToInt32(HdnuserID.Value);
                            //obj.InsertdailyrunIAC();
                            //Hdnreturnval.Value = Convert.ToString(obj.branchid);

                            string constr1 = ConfigurationManager.AppSettings["connectionString"];
                                SqlConnection con1 = new SqlConnection(constr1);

                                SqlCommand cmd1 = new SqlCommand("SP_InsertDailyRunBGVS", con1);

                                cmd1.CommandType = CommandType.StoredProcedure;
                                cmd1.CommandTimeout = 999999;
                             
                                cmd1.Parameters.AddWithValue("@addedby", Session["userid"]);
                                cmd1.Parameters.AddWithValue("@udt_InsertDailyRunBGVSData", dt);
                            //added by mithila on 10/04/2017
                                cmd1.Parameters.AddWithValue("@Headerflag", Headerflag);
                                cmd1.Parameters.AddWithValue("@dailyrunid", dailyrunid);

                                con1.Open();
                                int retvalue = cmd1.ExecuteNonQuery();


                                con1.Close();





                            if (retvalue > 0)
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('Record Save Successfully');", true);
                                GetCaseDetails();
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('Record Not Save!');", true);

                            }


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

            }







        }


    }

    protected void btnsaved_Click(object sender, EventArgs e)
    {

        BASS.BrinksArya.BusinessLogicLayer.DailyRun obj = new BASS.BrinksArya.BusinessLogicLayer.DailyRun();

        DataTable dt = new DataTable();


        int caseid;
        string Customername;
        string Address;
        DateTime Deliverydate;
        string caseno;
        string kitno;
        string beneficiaryname;
        string branchname;
        int Servicetype;

        int atmofficer1id;
        DateTime ? arrivaltime;
        string dailyrunid;



        dt.Columns.AddRange(new DataColumn[12] {new DataColumn("caseid", typeof(int)),
            new DataColumn("Customername", typeof(string)),
	        new DataColumn("Address", typeof(string)),
	        new DataColumn("Deliverydate", typeof(DateTime)),
         	new DataColumn("caseno", typeof(string)),
	        new DataColumn("kino", typeof(string)),
            new DataColumn("beneficiaryname", typeof(string)),
            new DataColumn("branchname", typeof(string)),
            new DataColumn("Servicetype", typeof(int)),
          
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


                    HiddenField Hdncaseid = (row.FindControl("Hdncaseid") as HiddenField);
                    caseid = Convert.ToInt32(Hdncaseid.Value);

                    HiddenField HdnCustomer = (row.FindControl("HdnCustomer") as HiddenField);
                    Customername = HdnCustomer.Value;

                    HiddenField HdnAddress = (row.FindControl("HdnAddress") as HiddenField);
                    Address = HdnAddress.Value;

                    HiddenField HdnDeliverydate = (row.FindControl("HdnDeliverydate") as HiddenField);
                    // Pickupdate = Convert.ToDateTime(HdnPickupDate.Value);
                    Deliverydate = DateTime.Now;

                    HiddenField Hdncaseno = (row.FindControl("Hdncaseno") as HiddenField);
                    caseno = Convert.ToString(Hdncaseno.Value);

                    HiddenField Hdnkitno = (row.FindControl("Hdnkitno") as HiddenField);
                    kitno = Hdnkitno.Value;

                    HiddenField Hdnbranchname = (row.FindControl("Hdnbranchname") as HiddenField);
                    branchname = Convert.ToString(Hdnbranchname.Value);

                    HiddenField HdnBenificiaryname = (row.FindControl("HdnBenificiaryname") as HiddenField);
                    beneficiaryname = Convert.ToString(HdnBenificiaryname.Value);

                    DropDownList ddlserviceType = (row.FindControl("ddlserviceType") as DropDownList);
                    Servicetype = Convert.ToInt32(ddlserviceType.SelectedItem.Value);


                    TextBox txtarrvialtime = (row.FindControl("txtarrvialtime") as TextBox);
                    string a = txtarrvialtime.Text;



                    if (a != "")
                    {
                        arrivaltime = Convert.ToDateTime(HdnRundate.Value + " " + a);
                    }
                    else
                    {
                        //arrivaltime = Convert.ToDateTime(HdnRundate.Value);
                        arrivaltime = Convert.ToDateTime("08/03/2017");
                      //  arrivaltime = null;

                    }
                    


                    // branchid = Convert.ToInt32(HdnBranchid.Value);

                    atmofficer1id = Convert.ToInt32(Hdnatmofficer1empid.Value);

                    dailyrunid = HdnDailyrunid.Value;

                    dt.Rows.Add(caseid, Customername, Address, Deliverydate, caseno, kitno, branchname, beneficiaryname, Servicetype, atmofficer1id, arrivaltime, dailyrunid);

                }


            }

            if (i == 0)
            {

                ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('Please check at lest one checkbox');", true);

            }


            if (dt.Rows.Count > 0)
            {
                dailyrunid = HdnDailyrunid.Value;
                string constr1 = ConfigurationManager.AppSettings["connectionString"];
                SqlConnection con1 = new SqlConnection(constr1);

                SqlCommand cmd1 = new SqlCommand("SP_InsertDailyRunBGVS", con1);

                cmd1.CommandType = CommandType.StoredProcedure;
                cmd1.CommandTimeout = 999999;

                cmd1.Parameters.AddWithValue("@addedby", Session["userid"]);
                cmd1.Parameters.AddWithValue("@udt_InsertDailyRunBGVSData", dt);
                //Added by mithila on 10/04/2017
                cmd1.Parameters.AddWithValue("@Headerflag", Headerflag);
                cmd1.Parameters.AddWithValue("@dailyrunid", dailyrunid);


                con1.Open();
                int retvalue = cmd1.ExecuteNonQuery();


                con1.Close();






                if (retvalue > 0 )
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('Record Save Successfully');", true);
                    GetCaseDetails();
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

            DataTable dt = GetData(string.Format("Sp_getservicetypecase"));
            ddlserviceType.DataSource = dt;
            ddlserviceType.DataTextField = "Servicename";
            ddlserviceType.DataValueField = "serviceid";
            ddlserviceType.DataBind();
            ddlserviceType.Items.Insert(0, new ListItem("Select", "0"));

            ddlserviceType.SelectedValue = "1";
            //  string branchid = (e.Row.FindControl("lblBranch") as Label).Text;
            //  ddlbranch.Items.FindByValue(branchid).Selected = true;

        }


    }
    //add by mithila on 19/05/2017
    private void BindBGVSCompany()
    {
        //DataTable dtcustomer = new DataTable();
        //string _sql = "SP_Getcustomername";

        //dtcustomer = GetData(string.Format(_sql));

        //ddlcustomer.DataSource = dtcustomer;
        //ddlcustomer.DataTextField = "customername";
        //ddlcustomer.DataValueField = "customerid";
        //ddlcustomer.DataBind();
        try
        {
            SqlConnection con = new SqlConnection(Convert.ToString(ConfigurationManager.AppSettings["BGVSConnectionString"]));

            if (con.State == ConnectionState.Closed) con.Open();

            DataSet dsnew = new DataSet();
            DataTable dtnew = new DataTable();
            SqlCommand cmdnew = new SqlCommand("SP_GetCompanynamecustomerwise", con);
            cmdnew.CommandType = CommandType.StoredProcedure;
            cmdnew.CommandTimeout = 999999;
            //cmdnew.Parameters.AddWithValue("@Custid", Custid);

            var rdrnew = cmdnew.ExecuteReader();

            dtnew.Load(rdrnew);
            dsnew.Tables.Add(dtnew);

            ddlcompany.DataSource = dsnew;
            ddlcompany.DataTextField = "Company_Name";
            ddlcompany.DataValueField = "Companyid";
          
            ddlcompany.DataBind();
            ddlcompany.Items.Insert(0, "---Select---");
          
        }
        catch (Exception ex)
        { }
    }
    protected void ddlcompany_SelectedIndexChanged(object sender, EventArgs e)
    {
        fillEntityDD(ddlcompany.SelectedValue);
    }
    private void fillEntityDD(string Companyid)
    {
        try
        {
            SqlConnection con = new SqlConnection(Convert.ToString(ConfigurationManager.AppSettings["BGVSConnectionString"]));

            if (con.State == ConnectionState.Closed) con.Open();

            DataSet dsnew = new DataSet();
            DataTable dtnew = new DataTable();
            SqlCommand cmdnew = new SqlCommand("SP_GetEntitynamecompanywise", con);
            cmdnew.CommandType = CommandType.StoredProcedure;
            cmdnew.CommandTimeout = 999999;
            cmdnew.Parameters.AddWithValue("@Companyid", Companyid);

            var rdrnew = cmdnew.ExecuteReader();

            dtnew.Load(rdrnew);
            dsnew.Tables.Add(dtnew);

            ddlcustomer.DataSource = dsnew;
            ddlcustomer.DataTextField = "Entity_Name";
            ddlcustomer.DataValueField = "Entityid";
            ddlcustomer.DataBind();
            ddlcustomer.Items.Insert(0, "---Select---");
        }
        catch (Exception ex)
        { }
    }

    

}
