using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using ClosedXML.Excel;

public partial class BillcustomerwiseStopDetails : System.Web.UI.Page
{
    BASS.BrinksArya.BusinessLogicLayer.Branch objbr = new BASS.BrinksArya.BusinessLogicLayer.Branch();
    BASS.BrinksArya.BusinessLogicLayer.BiilToCust O = new BASS.BrinksArya.BusinessLogicLayer.BiilToCust();
    BASS.BrinksArya.BusinessLogicLayer.BranchCustomer objbank = new BASS.BrinksArya.BusinessLogicLayer.BranchCustomer();
    BASS.BrinksArya.BusinessLogicLayer.Common objcommon = new BASS.BrinksArya.BusinessLogicLayer.Common();

    static string billcustomerId = "";
    static string dailyrunstopid = "";
    static int Branchid = 0;
    

    protected void Page_Load(object sender, EventArgs e)
    {

        BtnNewExportExcel.Enabled = false;
        BindBilltocustomer();     
        if (!IsPostBack)
        {
            Label2.Visible = false;
            ViewState["Griddata"] = "";
            lblprjname.Text = "<font size=5 color=#ffffff face=Impact>&nbsp;Brinks </font>" +
                              "<font size=5 color=#ffffff face=impact><i>e</i></font>&nbsp;" +
                              "<font size=5 color=#ffffff face=Impact>CDP</font>&nbsp;" +
                              "<font size=3 color=#ffffff face=Impact>v</font>&nbsp;" +
                              "<font size=5 color=#ffffff face=Impact>" + ConfigurationManager.AppSettings["version"] + "</font>&nbsp;" +
                              "<font size=5 color=#ffffff face=Impact>" + ConfigurationManager.AppSettings["servername1"] + " Server</font>";
            lblusername.Text = " " + Convert.ToString(Session["UserName"]);
            imglogo.ImageUrl = "~/Images/logo.gif";
            lblcr.Text = "(c) Copyright Brinks India Pvt. Ltd.";
            athelp.HRef = "#";
            athelp.HRef = "#";
            atso.HRef = "~/Logout.aspx";



            txtDate.Text = objcommon.getBritishFormatDate(DateTime.Now);
            TxtfrmDate.Text = objcommon.getBritishFormatDate(DateTime.Now);
            TxtTodate.Text = objcommon.getBritishFormatDate(DateTime.Now);

            // rdbpendingamdcompleted.Attributes.Add("style", "display:none");


            BindBranch();
           
            BindBilltocustomer();
            BindCustomer(0);

            // miss pickup
           
            BindBilltocustomerMisspickup();
            BindCustomerMisspickup();
            GrdMisspickup.DataSource = null;
            BtnNewExportExcel.Enabled = false;
            misspickBranchName.Attributes.Add("style", "display:none");
            BindMissPickupBranch();
            // all pending grids

            completedtr.Attributes.Add("style", "display:none");

            btnexporttoexcel.Attributes.Add("style", "display:none");

            Completedgridtr.Attributes.Add("style", "display:none"); //hide completed grid on load
            BindPendingmaingrid();
            misspickup.Attributes.Add("style", "display:none");
            misspickupcontent.Attributes.Add("style", "display:none");
            // all pending grids

            //txtDate.Attributes.Add("readonly", "readonly");
        }

    }

    private void BindPendingmaingrid()// BindPending Main Grid
    {
        int ddlbranchid = Convert.ToInt32(ddlBranchName.SelectedItem.Value);

        int ddlBillcustomerid = Convert.ToInt32(ddlBilltocustomer.SelectedItem.Value);
        int ddlcustomerid = Convert.ToInt32(ddlCustomerName.SelectedItem.Value);

        string stopname = txtstopname.Text;
        string Date = txtDate.Text;


        DataTable ds = new DataTable();
        ds = GetData(string.Format("SP_GETBillcustomerwisependingstopdetails {0},{1},{2},'{3}','{4}'", ddlbranchid, ddlBillcustomerid, ddlcustomerid, stopname, Date));


        DataView dtView = new DataView();

        if (ds.Rows.Count > 0)
        {
            dtView = ds.DefaultView;

            if (Convert.ToString(ViewState["Groupshow"]) != "")
            {
                dtView.Sort = ViewState["Groupshow"].ToString() + " " + ViewState["ShortGroupshow"].ToString();
            }
            else
            {
                dtView.Sort = "billtocustomer asc";

            }
            gvCustomers.DataSource = dtView;
            gvCustomers.DataBind();
            ds.Dispose();
        }
        else
        {
            gvCustomers.DataSource = ds;
            gvCustomers.DataBind();
            ViewState["ds"] = ds;
            ds.Dispose();
        }




        //gvCustomers.DataSource = GetData(string.Format("SP_GETBillcustomerwisependingstopdetails {0},{1},{2},'{3}','{4}'", ddlbranchid, ddlBillcustomerid, ddlcustomerid, stopname,Date));

        // gvCustomers.DataBind();
    }

    private void BindNotAddedInRoutegrid()// BindPending Main Grid
    {
        int ddlbranchid = Convert.ToInt32(ddlBranchName.SelectedItem.Value);

        int ddlBillcustomerid = Convert.ToInt32(ddlBilltocustomer.SelectedItem.Value);
        int ddlcustomerid = Convert.ToInt32(ddlCustomerName.SelectedItem.Value);

        string stopname = txtstopname.Text;
        string Date = txtDate.Text;


        DataTable ds = new DataTable();
        ds = GetData(string.Format("SP_GETStopsNotaddedInRoute {0},{1},{2},'{3}','{4}'", ddlbranchid, ddlBillcustomerid, ddlcustomerid, stopname, Date));


        DataView dtView = new DataView();

        if (ds.Rows.Count > 0)
        {
            dtView = ds.DefaultView;

            if (Convert.ToString(ViewState["Groupshow3"]) != "")
            {
                dtView.Sort = ViewState["Groupshow3"].ToString() + " " + ViewState["ShortGroupshow3"].ToString();
            }
            else
            {
                dtView.Sort = "billtocustomer asc";

            }
            gvNotAddedInRoute.DataSource = dtView;
            gvNotAddedInRoute.DataBind();
            ds.Dispose();
        }
        else
        {
            gvNotAddedInRoute.DataSource = ds;
            gvNotAddedInRoute.DataBind();
            ViewState["ds"] = ds;
            ds.Dispose();
        }




        //gvCustomers.DataSource = GetData(string.Format("SP_GETBillcustomerwisependingstopdetails {0},{1},{2},'{3}','{4}'", ddlbranchid, ddlBillcustomerid, ddlcustomerid, stopname,Date));

        // gvCustomers.DataBind();
    }

    private void BindCustomer(int branchid)
    {
        objbank.WhereClause = " where branchid =" + branchid;
        objbank.OrderBy = " Order by customername";
        ddlCustomerName.DataSource = objbank.GetBranchCustomer(true); //'Gets Branch Customer collection
        ddlCustomerName.DataBind();
        objbank.Dispose();
    }
    private void BindCustomerMisspickup()
    {
        
        //objbank.OrderBy = " Order by customername";
        //ddlcustName.DataSource = objbank.GetBranchCustomerMisspickup(true); //'Gets Branch Customer collection
        //ddlcustName.DataBind();
        //objbank.Dispose();
    }

    private void BindCustomer(int branchid, int Billcustomerid)
    {
        objbank.WhereClause = " where branchid =" + branchid + " AND billtocustomerid=" + Billcustomerid;
        objbank.OrderBy = " Order by customername";
        ddlCustomerName.DataSource = objbank.GetBranchCustomer(true); //'Gets Branch Customer collection
        ddlCustomerName.DataBind();
        objbank.Dispose();
    }

    private void BindBilltocustomer()
    {

        O.OrderBy = "order by billtocustomer";
        ddlBilltocustomer.DataSource = O.GetCitCustomer(true);
        ddlBilltocustomer.DataBind();
    }
    private void BindBilltocustomerMisspickup()
    {

        O.OrderBy = "order by billtocustomer";
        ddlbillCust.DataSource = O.GetCitCustomer(false);
        ddlbillCust.DataBind();
    }

    private void BindBranch()
    {
        objbr.WhereClause = Session["BRANCH_IDS"] + "";
        objbr.OrderBy = " Order by branchname";
        ddlBranchName.DataSource = objbr.Getbranch(true);
        ddlBranchName.DataBind();
        objbr.Dispose();
    }
    private void BindMissPickupBranch()
    {
        objbr.WhereClause = Session["BRANCH_IDS"] + "";
        objbr.OrderBy = " Order by branchname";
        ddlmisspickupbranch.DataSource = objbr.Getbranch(true);
        ddlmisspickupbranch.DataBind();
        objbr.Dispose();
    }    
    private static DataTable GetData(string query)
    {
        string constr = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;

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

    private static DataSet GetExcelData(string query)
    {
        string constr = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;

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
                        sda.Fill(ds);

                        return ds;
                    }

                }

            }

        }

    }

    protected void Show_Hide_OrdersGrid(object sender, EventArgs e)
    {

        ImageButton imgShowHide = (sender as ImageButton);

        GridViewRow row = (imgShowHide.NamingContainer as GridViewRow);

        if (imgShowHide.CommandArgument == "Show")
        {

            row.FindControl("pnlOrders").Visible = true;

            imgShowHide.CommandArgument = "Hide";

            imgShowHide.ImageUrl = "Images/minus1.png";

            billcustomerId = gvCustomers.DataKeys[row.RowIndex].Value.ToString();

            GridView gvOrders = row.FindControl("gvOrders") as GridView;

            BindPendingSecondChildGrid(billcustomerId, gvOrders);

        }

        else
        {

            row.FindControl("pnlOrders").Visible = false;

            imgShowHide.CommandArgument = "Show";

            imgShowHide.ImageUrl = "Images/plus1.png";



        }

    }

    private void BindPendingSecondChildGrid(string billcustomerid, GridView gvOrders) //Bind Second pending child grid
    {

        gvOrders.ToolTip = billcustomerid;

        int ddlbranchid = Convert.ToInt32(ddlBranchName.SelectedItem.Value);

        int ddlcustomerid = Convert.ToInt32(ddlCustomerName.SelectedItem.Value);

        string stopname = txtstopname.Text;

        string Date = txtDate.Text;

        gvOrders.DataSource = GetData(string.Format("SP_GETBillcustomerwisependingstopdetails_withBranch {0}, {1} ,{2},'{3}','{4}' ", billcustomerid, ddlbranchid, ddlcustomerid, stopname, Date));

        gvOrders.DataBind();

    }

    protected void OnOrdersGrid_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {

        GridView gvOrders = (sender as GridView);

        gvOrders.PageIndex = e.NewPageIndex;

        BindPendingSecondChildGrid(gvOrders.ToolTip, gvOrders);

    }

    protected void Show_Hide_ProductsGrid(object sender, EventArgs e)
    {

        ImageButton imgShowHide = (sender as ImageButton);

        GridViewRow row = (imgShowHide.NamingContainer as GridViewRow);

        if (imgShowHide.CommandArgument == "Show")
        {

            row.FindControl("pnlProducts").Visible = true;

            imgShowHide.CommandArgument = "Hide";

            imgShowHide.ImageUrl = "Images/minus1.png";

            Branchid = Convert.ToInt32((row.NamingContainer as GridView).DataKeys[row.RowIndex].Value);

            GridView gvProducts = row.FindControl("gvProducts") as GridView;

            BindPendingthirdchildgrid(Branchid, gvProducts);

        }

        else
        {

            row.FindControl("pnlProducts").Visible = false;

            imgShowHide.CommandArgument = "Show";

            imgShowHide.ImageUrl = "Images/plus1.png";

        }

    }
    
    private void BindPendingthirdchildgrid(int Branchid, GridView gvProducts)////Bind third pending child grid
    {

        gvProducts.ToolTip = Branchid.ToString();

        int ddlcustomerid = Convert.ToInt32(ddlCustomerName.SelectedItem.Value);

        string stopname = txtstopname.Text;

        string Date = txtDate.Text;

        gvProducts.DataSource = GetData(string.Format("SP_GETBillcustomerwisependingstopdetails_snorkel  {0},{1},{2},'{3}','{4}'", billcustomerId, Branchid, ddlcustomerid, stopname, Date));

        gvProducts.DataBind();

    }

    protected void OnProductsGrid_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {

        GridView gvProducts = (sender as GridView);

        gvProducts.PageIndex = e.NewPageIndex;

        BindPendingthirdchildgrid(int.Parse(gvProducts.ToolTip), gvProducts);

    }

    protected void RadioButtonList1_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (RadioButtonList1.SelectedValue == "1")
        {

            BindPendingmaingrid();
        
            completedtr.Attributes.Add("style", "display:none");
            Completedgridtr.Attributes.Add("style", "display:none");
            Pendinggridtr.Attributes.Add("style", "display:show");
            Notaddedinroutetr.Attributes.Add("style", "display:none");
            btnexporttoexcel.Attributes.Add("style", "display:none");
            misspickup.Attributes.Add("style", "display:none");
            misspickupcontent.Attributes.Add("style", "display:none");
            CommanDesign.Attributes.Add("style", "display:show");
            misspickBranchName.Attributes.Add("style", "display:none");
            GrdMisspickup.DataSource = null;
            GrdMisspickup.Visible = false;
            lblTitleParentGriddayendprocess.Visible = true;
            Label3.Visible = false;
            RdNillNullAll.SelectedValue = "1";
        }
        else if (RadioButtonList1.SelectedValue == "2")
        {
           
            completedtr.Attributes.Add("style", "display:show");
            Completedgridtr.Attributes.Add("style", "display:show");
            Pendinggridtr.Attributes.Add("style", "display:none");
            Notaddedinroutetr.Attributes.Add("style", "display:none");
            btnexporttoexcel.Attributes.Add("style", "display:none");
            misspickup.Attributes.Add("style", "display:none");
            misspickupcontent.Attributes.Add("style", "display:none");
            CommanDesign.Attributes.Add("style", "display:show");
            GrdMisspickup.DataSource = null;
            GrdMisspickup.Visible = false;
            Label1.Visible = true;
            Label3.Visible = false;
            RdNillNullAll.SelectedValue = "1";
            misspickBranchName.Attributes.Add("style", "display:none");
           // BindCompletedgmaingrid();

        }
        else if(RadioButtonList1.SelectedValue == "3")
        {
           
            completedtr.Attributes.Add("style", "display:none");
            Completedgridtr.Attributes.Add("style", "display:none");
            Pendinggridtr.Attributes.Add("style", "display:none");
            Notaddedinroutetr.Attributes.Add("style", "display:show");
            btnexporttoexcel.Attributes.Add("style", "display:show");
            misspickup.Attributes.Add("style", "display:none");
            misspickupcontent.Attributes.Add("style", "display:none");
            CommanDesign.Attributes.Add("style", "display:show");
            BindNotAddedInRoutegrid();
            GrdMisspickup.DataSource = null;
            GrdMisspickup.Visible = false;
            Label2.Visible = true;
            Label3.Visible = false;
            RdNillNullAll.SelectedValue = "1";
            misspickBranchName.Attributes.Add("style", "display:none");
        }
        else
        {
            BindMissPickupBranch();
            BindBilltocustomerMisspickup();
            BindCustomerMisspickup();
            lblTitleParentGriddayendprocess.Visible = false;
            Label1.Visible = false;
            misspickup.Attributes.Add("style", "display:show");
            misspickupcontent.Attributes.Add("style", "display:show");
            CommanDesign.Attributes.Add("style", "display:none");
            Pendinggridtr.Attributes.Add("style", "display:none");
            Notaddedinroutetr.Attributes.Add("style", "display:none");
            misspickBranchName.Attributes.Add("style", "display:show");
           
        }




    }
    
    protected void ddlBranchName_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindCustomer(Convert.ToInt32(ddlBranchName.SelectedItem.Value));
    }
    
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        if (RadioButtonList1.SelectedValue == "1")
        {

            BindPendingmaingrid();
        }
        else if (RadioButtonList1.SelectedValue == "2")
        {
            BindCompletedgmaingrid();
        }
        else
        {
            BindNotAddedInRoutegrid();
        }


    }
    
    protected void ddlBilltocustomer_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindCustomer(Convert.ToInt32(ddlBranchName.SelectedItem.Value), Convert.ToInt32(ddlBilltocustomer.SelectedItem.Value));
    }
    
    //protected void Timer1_Tick(object sender, EventArgs e)
    //{
    //    //BindPendingmaingrid();
    //}




    //completed grid binding

    private void BindCompletedgmaingrid()// Bind completed Main Grid
    {
        int ddlbranchid = Convert.ToInt32(ddlBranchName.SelectedItem.Value);

        int ddlBillcustomerid = Convert.ToInt32(ddlBilltocustomer.SelectedItem.Value);
        int ddlcustomerid = Convert.ToInt32(ddlCustomerName.SelectedItem.Value);

        string stopname = txtstopname.Text;
        string Date = txtDate.Text;


        string depositslipno = txtdepositslipno.Text;
        string clientcode = txtclientcode.Text;
        string Scratchno = txtscratchno.Text;

        int categoryid = Convert.ToInt32(drpcategory.SelectedItem.Value);

        int shortageid = Convert.ToInt32(drpshortage.SelectedItem.Value);


        DataTable ds = new DataTable();
        ds = GetData(string.Format("SP_GETBillcustomerwiseCompletedstopdetails_snorkel {0},{1},{2},'{3}','{4}','{5}','{6}','{7}',{8},{9}", ddlBillcustomerid, ddlbranchid, ddlcustomerid, stopname.Trim(), Date, depositslipno.Trim(), clientcode.Trim(), Scratchno.Trim(), categoryid, shortageid));


        DataView dtView = new DataView();

        if (ds.Rows.Count > 0)
        {
            dtView = ds.DefaultView;

            if (Convert.ToString(ViewState["Groupshow1"]) != "")
            {
                dtView.Sort = ViewState["Groupshow1"].ToString() + " " + ViewState["ShortGroupshow1"].ToString();
            }
            else
            {
                dtView.Sort = "stopname asc";

            }
            gvCustomers2.DataSource = dtView;
            gvCustomers2.DataBind();
            ds.Dispose();
        }
        else
        {
            gvCustomers2.DataSource = ds;
            gvCustomers2.DataBind();
            ViewState["ds"] = ds;
            ds.Dispose();
        }




        //gvCustomers2.DataSource = GetData(string.Format("SP_GETBillcustomerwiseCompletedstopdetails_snorkel {0},{1},{2},'{3}','{4}','{5}','{6}','{7}'",ddlBillcustomerid, ddlbranchid,  ddlcustomerid, stopname.Trim(), Date,depositslipno.Trim(),clientcode.Trim(),Scratchno.Trim()));

        //gvCustomers2.DataBind();
    }

    protected void Show_Hide_OrdersGrid2(object sender, EventArgs e)
    {

        ImageButton imgShowHide = (sender as ImageButton);

        GridViewRow row = (imgShowHide.NamingContainer as GridViewRow);

        if (imgShowHide.CommandArgument == "Show")
        {

            row.FindControl("pnlOrders2").Visible = true;

            imgShowHide.CommandArgument = "Hide";

            imgShowHide.ImageUrl = "Images/minus1.png";

            dailyrunstopid = gvCustomers2.DataKeys[row.RowIndex].Value.ToString();

            GridView gvOrders2 = row.FindControl("gvOrders2") as GridView;

            BindCompletedSecondChildGrid2(dailyrunstopid, gvOrders2);

        }

        else
        {

            row.FindControl("pnlOrders2").Visible = false;

            imgShowHide.CommandArgument = "Show";

            imgShowHide.ImageUrl = "Images/plus1.png";



        }

    }

    private void BindCompletedSecondChildGrid2(string dailyrunstopid, GridView gvOrders2) //Bind Second pending child grid
    {

        gvOrders2.ToolTip = dailyrunstopid;

        int ddlbranchid = Convert.ToInt32(ddlBranchName.SelectedItem.Value);

        int ddlcustomerid = Convert.ToInt32(ddlCustomerName.SelectedItem.Value);

        string stopname = txtstopname.Text;

        string Date = txtDate.Text;

        string depositslipno = txtdepositslipno.Text;
        string clientcode = txtclientcode.Text;
        string Scratchno = txtscratchno.Text;



        gvOrders2.DataSource = GetData(string.Format("SP_GetDepositSlipNoOfCompletedStops {0}, {1} ,{2},'{3}','{4}','{5}','{6}','{7}' ", dailyrunstopid, ddlbranchid, ddlcustomerid, stopname.Trim(), Date, depositslipno.Trim(), clientcode.Trim(), Scratchno.Trim()));

        gvOrders2.DataBind();

    }

    //protected void Show_Hide_ProductsGrid2(object sender, EventArgs e)
    //{

    //    ImageButton imgShowHide = (sender as ImageButton);

    //    GridViewRow row = (imgShowHide.NamingContainer as GridViewRow);

    //    if (imgShowHide.CommandArgument == "Show")
    //    {

    //        row.FindControl("pnlProducts2").Visible = true;

    //        imgShowHide.CommandArgument = "Hide";

    //        imgShowHide.ImageUrl = "Images/minus1.png";

    //        cdpid = Convert.ToString((row.NamingContainer as GridView).DataKeys[row.RowIndex].Value);

    //        GridView gvProducts2 = row.FindControl("gvProducts2") as GridView;

    //        BindCompletedthirdchildgrid(cdpid, gvProducts2);

    //    }

    //    else
    //    {

    //        row.FindControl("pnlProducts2").Visible = false;

    //        imgShowHide.CommandArgument = "Show";

    //        imgShowHide.ImageUrl = "Images/plus1.png";

    //    }

    //}


    //private void BindCompletedthirdchildgrid(string cdpid, GridView gvProducts2)////Bind third Completed child grid
    //{

    //    gvProducts2.ToolTip = cdpid.ToString();

    //    int ddlcustomerid = Convert.ToInt32(ddlCustomerName.SelectedItem.Value);

    //    string stopname = txtstopname.Text;

    //    string Date = txtDate.Text;

    //    string depositslipno = txtdepositslipno.Text;
    //    string clientcode = txtclientcode.Text;
    //    string Scratchno = txtscratchno.Text;


    //    gvProducts2.DataSource = GetData(string.Format("SP_GetSealNoOfCompletedStops  '{0}',{1},'{2}','{3}','{4}','{5}','{6}'", cdpid, ddlcustomerid, stopname, Date, depositslipno, clientcode, Scratchno));

    //    gvProducts2.DataBind();

    //}

    protected void OnOrdersGrid2_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {

        GridView gvOrders2 = (sender as GridView);

        gvOrders2.PageIndex = e.NewPageIndex;

        BindCompletedSecondChildGrid2(gvOrders2.ToolTip, gvOrders2);

    }

    //protected void OnProductsGrid2_PageIndexChanging(object sender, GridViewPageEventArgs e)
    //{

    //    GridView gvProducts2 = (sender as GridView);

    //    gvProducts2.PageIndex = e.NewPageIndex;

    //    BindCompletedthirdchildgrid(gvProducts2.ToolTip, gvProducts2);

    //}

    protected void gvCustomers2_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridView gvCustomers2 = (sender as GridView);

        gvCustomers2.PageIndex = e.NewPageIndex;

        BindCompletedgmaingrid();
    }

    protected void gvCustomers2_Sorting(object sender, GridViewSortEventArgs e)
    {
        Page.Validate("g1");

        if (Page.IsValid == true)
        {

            try
            {

                gvCustomers2.EditIndex = -1;
                ViewState["Groupshow1"] = e.SortExpression.ToString();
                ViewState["ShortGroupshow1"] = (Convert.ToString(ViewState["ShortGroupshow1"]) == "ASC" ? "DESC" : "ASC");
                BindCompletedgmaingrid();
            }
            catch (Exception)
            {

                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Error Occured!!')", true);
            }
        }
    }
    
    protected void gvCustomers_Sorting(object sender, GridViewSortEventArgs e)
    {
        Page.Validate("g1");

        if (Page.IsValid == true)
        {

            try
            {

                gvCustomers.EditIndex = -1;
                ViewState["Groupshow"] = e.SortExpression.ToString();
                ViewState["ShortGroupshow"] = (Convert.ToString(ViewState["ShortGroupshow"]) == "ASC" ? "DESC" : "ASC");
                BindPendingmaingrid();
            }
            catch (Exception)
            {

                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Error Occured!!')", true);
            }
        }
    }

    //... 7-12-2016 ...//
    protected void gvNotAddedInRoute_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridView gvNotAddedInRoute = (sender as GridView);

        gvNotAddedInRoute.PageIndex = e.NewPageIndex;

        BindNotAddedInRoutegrid();
    }
    
    protected void gvNotAddedInRoute_Sorting(object sender, GridViewSortEventArgs e)
    {
        Page.Validate("g1");

        if (Page.IsValid == true)
        {
            try
            {

                gvNotAddedInRoute.EditIndex = -1;
                ViewState["Groupshow3"] = e.SortExpression.ToString();
                ViewState["ShortGroupshow3"] = (Convert.ToString(ViewState["ShortGroupshow3"]) == "ASC" ? "DESC" : "ASC");
                BindNotAddedInRoutegrid();
            }
            catch (Exception)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Error Occured!!')", true);
            }
        }
    }
    //... 7-12-2016 ...//

    protected void gvOrders2_RowCommand(object sender, GridViewCommandEventArgs e)//open new pop up for photo,Denomination And modified Detail
    {

        if (e.CommandName == "view")
        {


            GridView gvOrders2 = (sender as GridView);

            int index = Convert.ToInt32(e.CommandArgument);

            // Retrieve the row
            GridViewRow row = gvOrders2.Rows[index];

            // Here you can access the Row Cells 

            string cdpid = Convert.ToString(row.Cells[6].Text);
            string depositslipno = Convert.ToString(row.Cells[1].Text);
            string Billcustomerid = Convert.ToString(row.Cells[7].Text);
            string Clientcode = Convert.ToString(row.Cells[4].Text);



            string dailyrunstopid = gvOrders2.ToolTip;


            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "newWindow", "window.open('DepositslipDetailView.aspx?dailyrunstopid=" + dailyrunstopid + "&DepositslipNo=" + depositslipno + "&cdpid=" + cdpid + "&Billcustomerid=" + Billcustomerid + "&Clientcode=" + Clientcode + "','_blank','status=1,toolbar=0,menubar=0,location=1,scrollbars=1,resizable=1,top=100,left=5,width=1400,height=600');", true);

        }


    }

    //...... Update on 12/12/16 update by churimj ............//
    protected void btnexporttoexcel_Click(object sender, EventArgs e)
    {
        int ddlbranchid = Convert.ToInt32(ddlBranchName.SelectedItem.Value);
        int ddlBillcustomerid = Convert.ToInt32(ddlBilltocustomer.SelectedItem.Value);
        int ddlcustomerid = Convert.ToInt32(ddlCustomerName.SelectedItem.Value);

        string stopname = txtstopname.Text;
        string Date = txtDate.Text;

        DataSet ds = new DataSet();
        ds = GetExcelData(string.Format("SP_GETStopsNotaddedInRoute {0},{1},{2},'{3}','{4}'", ddlbranchid, ddlBillcustomerid, ddlcustomerid, stopname, Date));

        using (XLWorkbook wb = new XLWorkbook())
        {
            wb.Worksheets.Add(ds.Tables[0]);

            Response.Clear();

            Response.Buffer = true;

            Response.Charset = "";

            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

            Response.AddHeader("content-disposition", "attachment;filename=StopnotaddedinRoute.xlsx");

            using (MemoryStream MyMemoryStream = new MemoryStream())
            {
                wb.SaveAs(MyMemoryStream);

                MyMemoryStream.WriteTo(Response.OutputStream);

                Response.Flush();

                Response.End();
            }
        }
    }

    protected void BtnNewSearch_Click(object sender, EventArgs e)
    {
        List<String> Customer_list = new List<string>();
        List<String> CountryName_list = new List<string>();

        foreach (System.Web.UI.WebControls.ListItem item in ddlcustName.Items)
        {
            if (item.Selected)
            {
                Customer_list.Add(item.Value);
                CountryName_list.Add(item.Text);
            }

            string CustomerId = String.Join(",", Customer_list.ToArray());
            Session["CustomerId"] = CustomerId;
        }

       
        if (RdNillNullAll.SelectedValue == "1")
        {
            BindNillValue();
           
        }
        else if (RdNillNullAll.SelectedValue == "2")
        {
            
            BindNullValue();
           
        }
        else
        {
           
            BindAllValue();
           
        }
       
    }
    protected void RdNillNullAll_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (RdNillNullAll.SelectedValue == "1")
        {
           
            BindBilltocustomerMisspickup();
            BindCustomerMisspickup();
            BindNillValue();
            GrdMisspickup.DataSource = null;
            GrdMisspickup.Visible = false;
        }
        else if (RdNillNullAll.SelectedValue == "2")
        {
            BindBilltocustomerMisspickup();
            BindCustomerMisspickup();
            GrdMisspickup.DataSource = null;
            GrdMisspickup.Visible = false;
        }
        else
        {
            BindBilltocustomerMisspickup();
            BindCustomerMisspickup();
            GrdMisspickup.DataSource = null;
            GrdMisspickup.Visible = false;
        }
    }
    public void BindNillValue()
    {
        int Servicetype = 29;
        if (Session["BillID"] == null || Session["CustomerId"] == null)
        {
            DataTable ds1 = new DataTable();
            string FrmDate1 = objcommon.GetUSFormatDate(TxtfrmDate.Text);
            string Todate1 = objcommon.GetUSFormatDate(TxtTodate.Text);

            if (TextBox1.Text == "")
            {               
                ds1 = GetData(string.Format(" Sp_SearchMissPickUp {0},{1},'{2}','{3}','{4}'", Servicetype,ddlmisspickupbranch.SelectedValue, TextBox1.Text,FrmDate1, Todate1));
            }
            if (TextBox1.Text != "")
            {
                ds1 = GetData(string.Format(" Sp_SearchMissPickUp {0},{1},'{2}','{3}','{4}'", Servicetype,ddlmisspickupbranch.SelectedValue, TextBox1.Text, FrmDate1, Todate1));
            }
            Session["BillID"] = null;
            Session["CustomerId"] = null;
            Label2.Visible = false;
            DataView dtView1 = new DataView();
            if (ds1.Rows.Count > 0)
            {
                Label3.Visible = true;
                BtnNewExportExcel.Enabled = true;
                GrdMisspickup.Visible = true;
                dtView1 = ds1.DefaultView;
                GrdMisspickup.DataSource = dtView1;
                GrdMisspickup.DataBind();
                ds1.Dispose();
            }
        }
        else
        {
            DataTable ds = new DataTable();
            string BilltoCust = Session["BillID"].ToString();
            string CustName = Session["CustomerId"].ToString();
            string FrmDate = objcommon.GetUSFormatDate(TxtfrmDate.Text);
            string toDate = objcommon.GetUSFormatDate(TxtTodate.Text);
            if (TextBox1.Text == "")
            {
                ds = GetData(string.Format(" Sp_MissPickup {0},{1},'{2}','{3}','{4}','{5}','{6}'", Servicetype,ddlmisspickupbranch.SelectedValue,TextBox1.Text, BilltoCust, CustName, FrmDate, toDate));
            }
            if (TextBox1.Text != "")
            {
                ds = GetData(string.Format(" Sp_MissPickup {0},{1},'{2}','{3}','{4}','{5}','{6}'", Servicetype,ddlmisspickupbranch.SelectedValue, TextBox1.Text, BilltoCust, CustName, FrmDate, toDate));
            }
            Session["BillID"] = null;
            Session["CustomerId"] = null;
            Label2.Visible = false;
            DataView dtView = new DataView();
            if (ds.Rows.Count > 0)
            {
                Label3.Visible = true;
                BtnNewExportExcel.Enabled = true;
                GrdMisspickup.Visible = true;
                dtView = ds.DefaultView;
                GrdMisspickup.DataSource = dtView;
                GrdMisspickup.DataBind();
                ds.Dispose();                
            }
        }


    }
    public void BindNullValue()
    {
        int Servicetype = 162;
        if (Session["BillID"] == null || Session["CustomerId"] == null)
        {
            DataTable ds1 = new DataTable();
            string FrmDate1 = objcommon.GetUSFormatDate(TxtfrmDate.Text);
            string Todate1 = objcommon.GetUSFormatDate(TxtTodate.Text);

            if (TextBox1.Text == "")
            {
                ds1 = GetData(string.Format(" Sp_SearchMissPickUp {0},{1},'{2}','{3}','{4}'", Servicetype, ddlmisspickupbranch.SelectedValue, TextBox1.Text, FrmDate1, Todate1));
            }
            if (TextBox1.Text != "")
            {
                ds1 = GetData(string.Format(" Sp_SearchMissPickUp {0},{1},'{2}','{3}','{4}'", Servicetype, ddlmisspickupbranch.SelectedValue, TextBox1.Text, FrmDate1, Todate1));
            }
            Session["BillID"] = null;
            Session["CustomerId"] = null;
            Label2.Visible = false;
            DataView dtView1 = new DataView();
            if (ds1.Rows.Count > 0)
            {
                Label3.Visible = true;
                BtnNewExportExcel.Enabled = true;
                GrdMisspickup.Visible = true;
                dtView1 = ds1.DefaultView;
                GrdMisspickup.DataSource = dtView1;
                GrdMisspickup.DataBind();
                ds1.Dispose();
            }
        }
        else
        {
            DataTable ds = new DataTable();
            string BilltoCust = Session["BillID"].ToString();
            string CustName = Session["CustomerId"].ToString();
            string FrmDate = objcommon.GetUSFormatDate(TxtfrmDate.Text);
            string toDate = objcommon.GetUSFormatDate(TxtTodate.Text);
            if (TextBox1.Text == "")
            {
                ds = GetData(string.Format(" Sp_MissPickup {0},{1},'{2}','{3}','{4}','{5}','{6}'", Servicetype, ddlmisspickupbranch.SelectedValue, TextBox1.Text, BilltoCust, CustName, FrmDate, toDate));
            }
            if (TextBox1.Text != "")
            {
                ds = GetData(string.Format(" Sp_MissPickup {0},{1},'{2}','{3}','{4}','{5}','{6}'", Servicetype, ddlmisspickupbranch.SelectedValue, TextBox1.Text, BilltoCust, CustName, FrmDate, toDate));
            }
            Label2.Visible = false;
            Session["BillID"] = null;
            Session["CustomerId"] = null;
            DataView dtView = new DataView();
            if (ds.Rows.Count > 0)
            {
                Label3.Visible = true;
                BtnNewExportExcel.Enabled = true;
                GrdMisspickup.Visible = true;
                dtView = ds.DefaultView;
                GrdMisspickup.DataSource = dtView;
                GrdMisspickup.DataBind();
                ds.Dispose();                
            }
        }
    }

    public void BindAllValue()
    {
        DataTable ds1 = new DataTable();
        int Servicetype = 0;
        if (Session["BillID"] == null || Session["CustomerId"] == null)
        {
            string FrmDate1 = objcommon.GetUSFormatDate(TxtfrmDate.Text);
            string Todate1 = objcommon.GetUSFormatDate(TxtTodate.Text);
            if (TextBox1.Text == "")
            {
                ds1 = GetData(string.Format(" Sp_SearchMissPickUp {0},{1},'{2}','{3}','{4}'", Servicetype, ddlmisspickupbranch.SelectedValue, TextBox1.Text, FrmDate1, Todate1));
            }
            if (TextBox1.Text != "")
            {
                ds1 = GetData(string.Format(" Sp_SearchMissPickUp {0},{1},'{2}','{3}','{4}'", Servicetype, ddlmisspickupbranch.SelectedValue, TextBox1.Text, FrmDate1, Todate1));
            }
            Session["BillID"] = null;
            Session["CustomerId"] = null;
            Label2.Visible = false;
            DataView dtView1 = new DataView();
            if (ds1.Rows.Count > 0)
            {
                Label3.Visible = true;
                BtnNewExportExcel.Enabled = true;
                GrdMisspickup.Visible = true;
                dtView1 = ds1.DefaultView;
                GrdMisspickup.DataSource = dtView1;
                GrdMisspickup.DataBind();
                ds1.Dispose();
            }
        }
        else
        {
            DataTable ds = new DataTable();
            string BilltoCust = Session["BillID"].ToString();
            string CustName = Session["CustomerId"].ToString();
            string FrmDate = objcommon.GetUSFormatDate(TxtfrmDate.Text);
            string toDate = objcommon.GetUSFormatDate(TxtTodate.Text);
            if (TextBox1.Text == "")
            {
                ds = GetData(string.Format(" Sp_MissPickup {0},{1},'{2}','{3}','{4}','{5}','{6}'", Servicetype, ddlmisspickupbranch.SelectedValue, TextBox1.Text, BilltoCust, CustName, FrmDate, toDate));
            }
            if (TextBox1.Text != "")
            {
                ds = GetData(string.Format(" Sp_MissPickup {0},{1},'{2}','{3}','{4}','{5}','{6}'", Servicetype, ddlmisspickupbranch.SelectedValue, TextBox1.Text, BilltoCust, CustName, FrmDate, toDate));
            }
            Label2.Visible = false;
            Session["BillID"] = null;
            Session["CustomerId"] = null;
            DataView dtView = new DataView();
            if (ds.Rows.Count > 0)
            {
                Label3.Visible = true;
                BtnNewExportExcel.Enabled = true;
                GrdMisspickup.Visible = true;
                dtView = ds.DefaultView;
                GrdMisspickup.DataSource = dtView;
                GrdMisspickup.DataBind();
                ds.Dispose();
                
            }
        }
    }
    protected void BtnNewExportExcel_Click(object sender, EventArgs e)
    {
        if (GrdMisspickup.Rows.Count > 0)
        {
            
            int Servicetype;
            if (RdNillNullAll.SelectedValue == "1")
            {
                Servicetype = 29;
            }
            else if (RdNillNullAll.SelectedValue == "2")
            {
                Servicetype = 162;
            }
            else
            {
                Servicetype = 0;
            }
            if (Session["BillID"] == null || Session["CustomerId"] == null)
            {              
                string FrmDate1 = objcommon.GetUSFormatDate(TxtfrmDate.Text);
                string Todate1 = objcommon.GetUSFormatDate(TxtTodate.Text);
                DataSet ds1 = new DataSet();
                //ds1 = GetExcelData(string.Format(" Sp_SearchMissPickUp {0},'{1}','{2}'", Servicetype, FrmDate1, Todate1));
                ds1 = GetExcelData(string.Format(" Sp_SearchMissPickUp {0},{1},'{2}','{3}','{4}'", Servicetype, ddlmisspickupbranch.SelectedValue, TextBox1.Text, FrmDate1, Todate1));
                using (XLWorkbook wb = new XLWorkbook())
                {
                    wb.Worksheets.Add(ds1.Tables[0]);

                    Response.Clear();

                    Response.Buffer = true;

                    Response.Charset = "";

                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

                    Response.AddHeader("content-disposition", "attachment;filename=MissPickupDetails.xlsx");

                    using (MemoryStream MyMemoryStream = new MemoryStream())
                    {
                        wb.SaveAs(MyMemoryStream);

                        MyMemoryStream.WriteTo(Response.OutputStream);

                        Response.Flush();

                        Response.End();
                    }
                }
            }
            else
            {
                int BilltoCust = Convert.ToInt32(ddlbillCust.SelectedItem.Value);
                int CustName = Convert.ToInt32(ddlcustName.SelectedItem.Value);
                string FrmDate = objcommon.GetUSFormatDate(TxtfrmDate.Text);
                string toDate = objcommon.GetUSFormatDate(TxtTodate.Text);
                DataSet ds = new DataSet();

                //ds = GetExcelData(string.Format(" Sp_MissPickup {0},{1},{2},'{3}','{4}'", Servicetype, BilltoCust, CustName, FrmDate, toDate));
                ds = GetExcelData(string.Format(" Sp_MissPickup {0},{1},'{2}','{3}','{4}','{5}','{6}'", Servicetype, ddlmisspickupbranch.SelectedValue, TextBox1.Text, BilltoCust, CustName, FrmDate, toDate));
                using (XLWorkbook wb = new XLWorkbook())
                {
                    wb.Worksheets.Add(ds.Tables[0]);

                    Response.Clear();

                    Response.Buffer = true;

                    Response.Charset = "";

                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

                    Response.AddHeader("content-disposition", "attachment;filename=MissPickupDetails.xlsx");

                    using (MemoryStream MyMemoryStream = new MemoryStream())
                    {
                        wb.SaveAs(MyMemoryStream);

                        MyMemoryStream.WriteTo(Response.OutputStream);

                        Response.Flush();

                        Response.End();
                    }
                }
            }
        }
    }
    protected void ddlbillCust_SelectedIndexChanged(object sender, EventArgs e)
    {
        
        BindMultipleCustomer();
        String BillCustId = Session["BillID"].ToString();
        if (BillCustId == "")
        {
            objbank.WhereClause = " where billtocustomerid in ('0')";
            ddlcustName.DataSource = objbank.GetBranchCustomerMisspickup(false);
            ddlcustName.DataBind();
            objbank.Dispose();
        }
        else
        {
            objbank.WhereClause = " where billtocustomerid in (" + BillCustId + ")";
            ddlcustName.DataSource = objbank.GetBranchCustomerMisspickup(false);
            ddlcustName.DataBind();
            objbank.Dispose();
        }
    }
    public void BindMultipleCustomer()
    {
        List<String> CountryID_list = new List<string>();
        List<String> CountryName_list = new List<string>();

        foreach (System.Web.UI.WebControls.ListItem item in ddlbillCust.Items)
        {
            if (item.Selected)
            {
                CountryID_list.Add(item.Value);
                CountryName_list.Add(item.Text);
            }

           String BillToCustId =  String.Join(",", CountryID_list.ToArray());
           Session["BillID"] = BillToCustId;
          
        }
        
    }
    protected void GrdMisspickup_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridView GrdMisspickup = (sender as GridView);

        GrdMisspickup.PageIndex = e.NewPageIndex;
        if (RdNillNullAll.SelectedValue == "1")
        {
            BindNillValue();
        }
        if (RdNillNullAll.SelectedValue == "2")
        {
            BindNullValue();
        }
        else
        {
            BindAllValue();
        }
    }
}