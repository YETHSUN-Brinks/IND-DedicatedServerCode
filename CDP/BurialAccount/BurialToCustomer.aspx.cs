using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BASS.BrinksArya.BusinessLogicLayer;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI.HtmlControls;
using System.Net;

public partial class BurialAccount_BurialToCustomer : System.Web.UI.Page
{
    BASS.BrinksArya.BusinessLogicLayer.Branch objbr = new Branch();
    BiilToCust objbilltocust = new BiilToCust();
    BASS.BrinksArya.BusinessLogicLayer.Common objCommon = new Common();
    BASS.BrinksArya.BusinessLogicLayer.BurialAccount objBurial = new BurialAccount();
    CDPService objCDP = new CDPService();
    DataView dv,dv1;
    DataTable dt;
    string branchids = "",custids="";
  
    public string Headerid
    {
        get
        {
            if (!string.IsNullOrEmpty(ViewState["headerid"]+""))
            {
                return ViewState["headerid"] + "";
            }
            else
            {
                return "";
            }
        }

        set { ViewState["headerid"] = value; }
    }
   string dailyrunstopidss = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (frompickupdate.Text == "")
        {
            frompickupdate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            lblPending.Text = "Pending stops before:" + Convert.ToDateTime(DateTime.ParseExact(frompickupdate.Text, "dd/MM/yyyy", null)).ToString("dd/MM/yyyy");

        }
        else
        {
           
            lblPending.Text = "Pending stops before:" + Convert.ToDateTime(DateTime.ParseExact(frompickupdate.Text, "dd/MM/yyyy", null)).ToString("dd/MM/yyyy");

        }
        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "CheckGridBurialToCust();CheckGridSelectedBurialToCust();Difference();Isnumber();", true);
        if (!IsPostBack)
        {
          txtpickupdeposlip.Attributes.Add("readonly", "readonly");
          txtpickupphyamt.Attributes.Add("readonly", "readonly");
          txtdiff.Attributes.Add("readonly", "readonly");
          txtActualDepositAmount.Attributes.Add("readonly", "readonly");
            ViewState["GridLeft"] = "";
            ViewState["GridRight"] = "";
            ViewState["GridPending"] = "";
            ViewState["GridShortages"] = "";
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


            topickupdate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            ViewState["SortOn"] = "Desc";
            ViewState["SortBy"] = "Branch,Pick_Up_Date";
            objbr.WhereClause = Session["BRANCH_IDS"] + "";
            objbr.OrderBy = " Order by branchname";
            //ddlbranch.DataSource = objbr.Getbranch(true);
            //ddlbranch.DataBind();

            
            ddlbranch.DataSource = objbr.Getbranch(true);
            ddlbranch.DataBind();
            // ddlbranch.Items.Add(new ListItem("--Select--", "0"));
            ddlbranch.Style.DropDownBoxBoxWidth = 250;
            
            objbr.Dispose();

            //objbr.WhereClause = Session["BRANCH_IDS"] + "";
            objbilltocust.OrderBy = "order by billtocustomer";
            ddlBillToCustomer.DataSource = objbilltocust.GetCitCustomer(true);
            ddlBillToCustomer.DataBind();
            objbilltocust.Dispose();
            GetRejectedReason();
            if (Request.QueryString["hid"] != null)
            {
               
                Headerid = Request.QueryString["hid"].ToString();

                btnSave.Visible = false;
                btnUpdate.Visible = true;
                GridBind_HeaderId(Headerid);

                TableDownloadImage();
               
            }
            else
            {
                GridBind();
                GridSelectedBind();
            }
          //  GridPendingBurialTocustomer_Blank();
            FillPendingGrid.Interval = 500;
        }
        
    }

    private void TableDownloadImage()
    {
        string imgpath = "";
        HtmlTable tbProductImage = new HtmlTable();
       
        objCDP  = new CDPService();
        DataSet ds = objCDP.GetBurialFileData(Headerid);

        if (ds.Tables[0].Rows.Count > 0)
        {
            GridFile.DataSource = ds;
            GridFile.DataBind();
        }
     
    }
    private void GridShortages()
    {
        if (ViewState["GridShortages"] != "")
        {
            dt = (DataTable)ViewState["GridShortages"];
            dv = new DataView(dt);

            if (ViewState["SortOn"].ToString() == "Asc")
            {
                //ViewState["SortOn"] = "Desc";

                dv.Sort = "burialdate" + "  " + getSortDirectionString(SortDirection.Ascending);
            }
            else
            {
                // ViewState["SortOn"] = "Asc";
                dv.Sort = "burialdate" + "  " + getSortDirectionString(SortDirection.Descending);
            }
            if (dv.Table.Rows.Count == 0)
            {
                DataTable dTable = new DataTable();

                dTable.Columns.Add("burialdate");
                dTable.Columns.Add("shortages");
                dTable.Columns.Add("overages");

                dTable.Rows.Add(dTable.NewRow());

                GridShortages_Overages.DataSource = dTable;
                GridShortages_Overages.DataBind();

                int columncount = GridShortages_Overages.Rows[0].Cells.Count;
                GridShortages_Overages.Rows[0].Cells.Clear();
                GridShortages_Overages.Rows[0].Cells.Add(new TableCell());
                GridShortages_Overages.Rows[0].Cells[0].ColumnSpan = columncount;
                GridShortages_Overages.Rows[0].Cells[0].Text = "No Records Found";
            }
            else
            {
                DataTable dt1 = new DataTable();
                dt1 = dv.ToTable();
                ViewState["GridShortages"] = dt1;
                GridShortages_Overages.DataSource = ViewState["GridShortages"];
                GridShortages_Overages.DataBind(); 
            }
           
        }
        else
        {


            objCDP = new CDPService();
            DataView dv = objCDP.GetShortages_Overages(objCommon.GetUSFormatDate(frompickupdate.Text)).Tables[0].DefaultView;
            if (dv.Table.Rows.Count > 0)
            {
                DataTable dt = new DataTable();
                dt = dv.ToTable();

                ViewState["GridShortages"] = dt;
                GridShortages_Overages.DataSource = ViewState["GridShortages"];
                GridShortages_Overages.DataBind();
            }
            else
            {

                DataTable dTable = new DataTable();

                dTable.Columns.Add("burialdate");
                dTable.Columns.Add("shortages");
                dTable.Columns.Add("overages");

                dTable.Rows.Add(dTable.NewRow());

                GridShortages_Overages.DataSource = dTable;
                GridShortages_Overages.DataBind();

                int columncount = GridShortages_Overages.Rows[0].Cells.Count;
                GridShortages_Overages.Rows[0].Cells.Clear();
                GridShortages_Overages.Rows[0].Cells.Add(new TableCell());
                GridShortages_Overages.Rows[0].Cells[0].ColumnSpan = columncount;
                GridShortages_Overages.Rows[0].Cells[0].Text = "No Records Found";
            }
        }
    }
    private void GridPendingBurialTocustomer_Blank()
    {
            dv = new DataView();
            if (ViewState["GridPending"].ToString() != "")
            {
                dt = (DataTable)ViewState["GridPending"];
                dv = new DataView(dt);
                if (ViewState["SortOn"].ToString() == "Asc")
                {
                    //ViewState["SortOn"] = "Desc";

                    dv.Sort = ViewState["SortBy"] + "  " + getSortDirectionString(SortDirection.Ascending);
                }
                else
                {
                    // ViewState["SortOn"] = "Asc";
                    dv.Sort = ViewState["SortBy"] + "  " + getSortDirectionString(SortDirection.Descending);
                }
            }
            else
            {
               
                foreach (ListItem item in ddlbranch.Items)
                {
                    if (item.Selected)
                    {
                        branchids = branchids + item.Value + ",";
                    }

                }
                objCDP = new CDPService();
                dv = objCDP.GetPendingBurialToCustomer(Convert.ToInt32(ddlBillToCustomer.SelectedValue), branchids, objCommon.GetUSFormatDate(frompickupdate.Text)).Tables[0].DefaultView;
                //      dv = objBurial.GetBurialToCustomer().Tables[0].DefaultView;
                //dv2.Sort = ViewState["SortBy"] + "  " + ViewState["SortOn"];
                dv.Sort = "branch,Pick_Up_Date" + " " + "Asc";

            }

                if (dv.Table.Rows.Count == 0)
                {
                    DataTable dTable = CreateDataTable();
                    GridPendingBurialTocustomer.DataSource = dTable;
                    GridPendingBurialTocustomer.DataBind();

                    int columncount = GridPendingBurialTocustomer.Rows[0].Cells.Count;
                    GridPendingBurialTocustomer.Rows[0].Cells.Clear();
                    GridPendingBurialTocustomer.Rows[0].Cells.Add(new TableCell());
                    GridPendingBurialTocustomer.Rows[0].Cells[0].ColumnSpan = columncount;
                    GridPendingBurialTocustomer.Rows[0].Cells[0].Text = "No Records Found";
                }
                else
                {
                    DataTable dt1 = new DataTable();
                    dt1 = dv.ToTable();
                    ViewState["GridPending"] = dt1;
                    GridPendingBurialTocustomer.DataSource = ViewState["GridPending"];
                    GridPendingBurialTocustomer.DataBind();
                }
            
    }

    private DataTable CreateDataTable()
    {
        DataTable dTable = new DataTable();

        dTable.Columns.Add("headerid");
        dTable.Columns.Add("deposit_Slip_Amount");
        dTable.Columns.Add("STOP_ID_Pick_Up");
        dTable.Columns.Add("branchid");
        dTable.Columns.Add("branch");
        dTable.Columns.Add("Pick_Up_Date");
        dTable.Columns.Add("pickupstopdesc");
        dTable.Columns.Add("pickup_Slip_Amount");
        dTable.Columns.Add("pickupamount_depslip");
        dTable.Columns.Add("dailyrunstopid");
        dTable.Columns.Add("Discrepancy");
        dTable.Columns.Add("slip_amount");
        dTable.Columns.Add("dep_date");
        dTable.Rows.Add(dTable.NewRow());
        return dTable;
    }
    private void GridSelectedBind()
    {

        DataTable dTable = CreateDataTable();
        GridSelected.DataSource = dTable;
        GridSelected.DataBind();

       // dv.Table.Rows.Add(dv.Table.NewRow());
       
       // GridSelected.DataSource = dv;

      //  GridSelected.DataBind();
       // ViewState["GridRight"] = "";
        int columncount = GridSelected.Rows[0].Cells.Count;
        GridSelected.Rows[0].Cells.Clear();
        GridSelected.Rows[0].Cells.Add(new TableCell());
        GridSelected.Rows[0].Cells[0].ColumnSpan = columncount;
        GridSelected.Rows[0].Cells[0].Text = "No Records Found";

    }

    private void GridBind_HeaderId(string headerid)
    {
        objCDP = new CDPService();
        DataSet dsheaderid = objCDP.GetSelectedBurialToCustomer(Convert.ToInt64(headerid));
        if (dsheaderid.Tables[0].Rows.Count == 0)
        {
            
        }
        else
        {
            //string brids = "";
            foreach (DataRow rows in dsheaderid.Tables[0].Rows)
            {
                foreach (ListItem item in ddlbranch.Items)
                {
                    if (item.Selected == false)
                    {
                        if (item.Value == rows["branchid"].ToString())
                        {
                            item.Selected = true;
                            break;
                        }
                    }
                }
            }
            //ddlbranch.SelectedValue = dsheaderid.Tables[0].Rows[0]["branchid"].ToString();
            ddlBillToCustomer.SelectedValue = dsheaderid.Tables[0].Rows[0]["billtocustomerid"].ToString();
            txtpickupdeposlip.Text = dsheaderid.Tables[0].Rows[0]["TotalDepslipamount"].ToString();
            txtpickupphyamt.Text = dsheaderid.Tables[0].Rows[0]["TotalPhysicalAmount"].ToString();
            txtBurialamount.Text = dsheaderid.Tables[0].Rows[0]["burialamount"].ToString();
            txtburialDate.Text = Convert.ToDateTime(dsheaderid.Tables[0].Rows[0]["burialdate"]).ToString("dd/MM/yyyy");
            txtdiff.Text = dsheaderid.Tables[0].Rows[0]["diff"].ToString();
            txtRemarks.Text = dsheaderid.Tables[0].Rows[0]["remarks"].ToString();
            ddlReason.SelectedValue = dsheaderid.Tables[0].Rows[0]["reasonid"].ToString();
            txtActualDepositAmount.Text = dsheaderid.Tables[0].Rows[0]["deposit_slip_amount"].ToString();
            dv = new DataView();
            dv = dsheaderid.Tables[0].DefaultView;
            dv.Sort = ViewState["SortBy"] + "  " + ViewState["SortOn"];

            dt = new DataTable();
            dt = dv.ToTable();
            ViewState["GridRight"] = dt;

            DataTable leftdt = dt.Clone();
            ViewState["GridLeft"] = leftdt ;
          
            GridSelected.DataSource = ViewState["GridRight"];
            GridSelected.DataBind();

         
            if (GridBurialtoCustomer.Rows.Count == 0)
            {
                DataTable dTable = CreateDataTable();
            GridBurialtoCustomer.DataSource = dTable;
            GridBurialtoCustomer.DataBind();

            ViewState["GridLeft"] = "";
            int columncount = GridBurialtoCustomer.Rows[0].Cells.Count;
            GridBurialtoCustomer.Rows[0].Cells.Clear();
            GridBurialtoCustomer.Rows[0].Cells.Add(new TableCell());
            GridBurialtoCustomer.Rows[0].Cells[0].ColumnSpan = columncount;
            GridBurialtoCustomer.Rows[0].Cells[0].Text = "No Records Found";
            }
           
        }

    }

    private void GridBind()
    {
      
        dv = new DataView();
        if (ViewState["GridLeft"].ToString() != "")
        {
            dt = (DataTable)ViewState["GridLeft"];
            dv = new DataView(dt);
            if (ViewState["SortOn"].ToString() == "Asc")
            {
                //ViewState["SortOn"] = "Desc";

                dv.Sort = ViewState["SortBy"] + "  " + getSortDirectionString(SortDirection.Ascending);
            }
            else
            {
               // ViewState["SortOn"] = "Asc";
                dv.Sort = ViewState["SortBy"] + "  " + getSortDirectionString(SortDirection.Descending);
            }
        }
        else
        {
            
            foreach (ListItem  item in ddlbranch.Items)
            {
                if (item.Selected)
                {
                    branchids = branchids + item.Value + ",";
                }
             
            }
            foreach (ListItem cust in ddlCustomer.Items)
            {
                if (cust.Selected)
                {
                    custids = custids + cust.Value + ",";
                }
            }
            objCDP = new CDPService();
            dv = objCDP.GetBurialToCustomer(Convert.ToInt32(ddlBillToCustomer.SelectedValue), branchids, objCommon.GetUSFormatDate(frompickupdate.Text), objCommon.GetUSFormatDate(topickupdate.Text),custids).Tables[0].DefaultView;
            dv.Sort = ViewState["SortBy"] + "  " + ViewState["SortOn"];

        }


        if (dv.Table.Rows.Count == 0)
        {
            DataTable dTable = CreateDataTable();
            GridBurialtoCustomer.DataSource = dTable;
            GridBurialtoCustomer.DataBind();

            dv.Table.Rows.Add(dv.Table.NewRow());
           
            GridBurialtoCustomer.DataSource = dv;

            GridBurialtoCustomer.DataBind();
            ViewState["GridLeft"] = "";
            int columncount = GridBurialtoCustomer.Rows[0].Cells.Count;
            GridBurialtoCustomer.Rows[0].Cells.Clear();
            GridBurialtoCustomer.Rows[0].Cells.Add(new TableCell());
            GridBurialtoCustomer.Rows[0].Cells[0].ColumnSpan = columncount;
            GridBurialtoCustomer.Rows[0].Cells[0].Text = "No Records Found";

        }
        else
        {
            dt = new DataTable();
            dt = dv.ToTable();
            
            ViewState["GridLeft"] = dt;

            if (GridSelected.Rows.Count > 0)
            {
                foreach (GridViewRow rows in GridSelected.Rows)
                {
                    string dailystopid = (rows.FindControl("lbldailyrunstopid") as Label).Text;
                    for (int i = dt.Rows.Count - 1; i >= 0; i--)
                    {
                        DataRow dr = dt.Rows[i];
                        if (dr["dailyrunstopid"] + "" == dailystopid)
                        {
                            dr.Delete();
                        }
                    }
                
                }
            }
            if (dt.Rows.Count == 0)
            {
                DataTable dTable = CreateDataTable();
                GridBurialtoCustomer.DataSource = dTable;
                GridBurialtoCustomer.DataBind();
               
                int columncount = GridBurialtoCustomer.Rows[0].Cells.Count;
                GridBurialtoCustomer.Rows[0].Cells.Clear();
                GridBurialtoCustomer.Rows[0].Cells.Add(new TableCell());
                GridBurialtoCustomer.Rows[0].Cells[0].ColumnSpan = columncount;
                GridBurialtoCustomer.Rows[0].Cells[0].Text = "No Records Found";
            }
            else
            {
                GridBurialtoCustomer.DataSource =  ViewState["GridLeft"];
                GridBurialtoCustomer.DataBind();
            }
          
            //ViewState["GridLeft"] = dt;

            if (GridSelected.Rows[0].Cells[0].Text == "No Records Found")
            {
                GridSelectedBind();
                DataTable rightdt = dt.Clone();
                ViewState["GridRight"] = rightdt;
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
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        ViewState["GridLeft"] = "";
        ViewState["SortOn"] = "Desc";
        ViewState["SortBy"] = "Branch,Pick_Up_Date";
        ViewState["GridPending"] = "";
        ViewState["GridShortages"] = "";
        Clearvalue();
        GridBind();
       
        GridPendingBurialTocustomer_Blank();
        GridShortages();
        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "CheckGridBurialToCust();CheckGridSelectedBurialToCust();", true);  
    }
    protected void GridBurialtoCustomer_Sorting(object sender, GridViewSortEventArgs e)
    {
        Page.Validate("g1");

        if (Page.IsValid == true)
        {

            try
            {

                string strSort = e.SortExpression;
                ViewState["SortBy"] = strSort;

                if (ViewState["SortOn"].ToString() == "Asc")
                {
                    ViewState["SortOn"] = "Desc";

                   
                }
                else
                {
                    ViewState["SortOn"] = "Asc";
                   
                }
                GridBind();
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "CheckGridBurialToCust();CheckGridSelectedBurialToCust();", true);  
            }
            catch (Exception)
            {

                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Error Occured!!');CheckGridBurialToCust();CheckGridSelectedBurialToCust();", true);
            }
        }
    }
    protected void GridBurialtoCustomer_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
    {

    }
   

    protected void GridBurialtoCustomer_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            
        }
    }
    private void GetRejectedReason()
    {

         SqlDataReader RejectedDR = objBurial.GetRejectedReason();
        if (RejectedDR.HasRows)
        {
            DataTable dtreason = new DataTable();
            dtreason.Load(RejectedDR);

            ddlReason.DataTextField = "rejectedreason";
            ddlReason.DataValueField = "rejectedreasonid";
            ddlReason.DataSource = dtreason;
            ddlReason.DataBind();
            ddlReason.Items.Insert(0, new ListItem("--Select--", "0"));
            RejectedDR.Close();
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
     
        DateTime? maxdate =null;
        foreach (GridViewRow gvrow in GridSelected.Rows)   
        {  
                dailyrunstopidss +=  (gvrow.FindControl("lbldailyrunstopid") as Label).Text  + ",";

                if (string.IsNullOrEmpty(maxdate+""))
                {
                  
                    maxdate = Convert.ToDateTime(DateTime.ParseExact((gvrow.FindControl("lblpickupdate") as Label).Text, "dd/MM/yyyy", null));
                }
                else
                {

                    if (maxdate < Convert.ToDateTime(DateTime.ParseExact((gvrow.FindControl("lblpickupdate") as Label).Text, "dd/MM/yyyy", null)))
                    {
                        maxdate = Convert.ToDateTime(DateTime.ParseExact((gvrow.FindControl("lblpickupdate") as Label).Text, "dd/MM/yyyy", null));
                    }
                }
              
             

        }
        if (Convert.ToDateTime(DateTime.ParseExact(txtburialDate.Text, "dd/MM/yyyy", null)) < maxdate)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Burial Date Should not be less than seletced Max PicupDate !!');CheckGridBurialToCust();CheckGridSelectedBurialToCust();", true);
        }
        else
        {
           string brids = "";
            foreach (ListItem item in ddlbranch.Items)
            {
                if (item.Selected)
                {
                    brids = brids + item.Value + ",";
                }

            }
            Int64 filesize = BurialFileUpload.PostedFile.ContentLength;
           
            string ext = Path.GetExtension(BurialFileUpload.PostedFile.FileName);
            bool isValidFile = false;
            if (filesize <= 10485760)
            {
                if (filesize == 0)
                {
                    isValidFile = true;
                }
                else
                {
                    string[] validFileTypes = { "bmp", "gif", "png", "jpg", "jpeg", "docx", "doc", "xls", "xlsx", "pdf", "email", "msg" };

                    for (int i = 0; i < validFileTypes.Length; i++)
                    {

                        if (ext == "." + validFileTypes[i])
                        {

                            isValidFile = true;

                            break;

                        }

                    }
                }
                if (!isValidFile)
                {

                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Invalid File.');CheckGridBurialToCust();CheckGridSelectedBurialToCust();", true);

                }

                else
                {

                    string OriginalFileName, FileName, FilePath, fullpath;
                    if (filesize == 0)
                    {
                        OriginalFileName = "";
                        FileName = "";
                        FilePath = "";

                        fullpath = FilePath + FileName;
                    }

                    else
                    {

                        OriginalFileName = BurialFileUpload.FileName;

                        FilePath = "\\\\10.195.20.166\\BurialFile\\";

                        // fullpath = FilePath + OriginalFileName;


                    }
                    BurialToCustomer_Header_Detail objdetail = new BurialToCustomer_Header_Detail()
                    {
                        branchids = brids,
                        billtocustomerid = Convert.ToInt32(ddlBillToCustomer.SelectedValue + ""),
                        addedby = Convert.ToInt32(Session["userid"] + ""),
                        pickupamount_phy = Convert.ToInt32(txtpickupphyamt.Text),
                        pickupamt_depslip = Convert.ToInt32(txtpickupdeposlip.Text),
                        reasonid = Convert.ToInt32(ddlReason.SelectedValue),
                        remarks = txtRemarks.Text,
                        burialamount = Convert.ToInt32(txtBurialamount.Text),
                        burialdate = Convert.ToDateTime(DateTime.ParseExact(txtburialDate.Text, "dd/MM/yyyy", null)),
                        diff = Convert.ToInt32(txtdiff.Text),
                        dailyrinstopids = dailyrunstopidss,
                        TotalDepositedAmount = Convert.ToInt32(txtActualDepositAmount.Text)
                    };
                    //message11.Text = dailyrunstopids;
                    objCDP = new CDPService();
                    DataTable dtdetail = (DataTable)ViewState["GridRight"];
                    dtdetail.Columns.Remove("branch");
                    dtdetail.Columns.Remove("STOP_ID_Pick_Up");
                    dtdetail.Columns.Remove("pickupstopdesc");
                    dtdetail.Columns.Remove("headerid");
                    dtdetail.Columns.Remove("deposit_Slip_Amount");
                    Int64 res = objCDP.InsertBurialToCustomer(objdetail, dtdetail);
                    objCDP = null;
                    if (res != -2 && res != -3 && res != -1)
                    {
                        int result = -1;
                        if (filesize == 0)
                        {
                            result = 0;
                        }
                        else
                        {
                            FileName = res + "_" + DateTime.Now.ToString("ddMMyyyy_HHmmss") + Path.GetExtension(BurialFileUpload.FileName);
                            fullpath = FilePath + FileName;

                            T_BurialFileUploaded objfile = new T_BurialFileUploaded()
                            {
                                OriginalFileName = OriginalFileName,
                                BurialFileName = FileName,
                                headerid = res,
                                localip = "10.195.20.166",
                                staticip = "103.13.98.87",
                                PhysicalPath = "H:/Brinks/BurialFile/",
                                virtualpath = "/BurialFIle/",
                                uploadedby = Convert.ToInt32(Session["userid"] + "")
                            };
                            objCDP = new CDPService();
                            result = objCDP.InsertBurialFile(objfile);
                            if (result == 0)
                            {
                                BurialFileUpload.SaveAs(fullpath);
                            }
                            else
                            {

                            }

                        }
                        if (result == 0)
                        {
                            ScriptManager.RegisterClientScriptBlock(this, GetType(), "alert", "alert('Record Inserted Successfully');CheckGridBurialToCust();CheckGridSelectedBurialToCust();", true);
                        }
                        else
                        {
                            ScriptManager.RegisterClientScriptBlock(this, GetType(), "alert", "alert('Record Inserted Successfully But Image not Uploaded.');CheckGridBurialToCust();CheckGridSelectedBurialToCust();", true);
                        }

                        DataTable dtright = (DataTable)ViewState["GridRight"];
                        dtright.Reset();
                       
                        if (dtright.Rows.Count == 0)
                        {
                            DataTable dt1 = (DataTable)ViewState["GridLeft"];
                            GridSelectedBind();
                            DataTable rightdt = dt1.Clone();
                            ViewState["GridRight"] = rightdt;
                        }

                        Clearvalue();
                    }
                    else if (res == -2)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Record Already Exist!!');CheckGridBurialToCust();CheckGridSelectedBurialToCust();", true);
                    }
                    else if (res == -3)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Contact Admin!!');CheckGridBurialToCust();CheckGridSelectedBurialToCust();", true);
                    }
                    else if (res == -1)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('ERROR OCCURED PLEASE CONTACT ADMIN!!');CheckGridBurialToCust();CheckGridSelectedBurialToCust();", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Error Occured!!');CheckGridBurialToCust();CheckGridSelectedBurialToCust();", true);
                    }
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('File Size Should be less than 10 MB!');CheckGridBurialToCust();CheckGridSelectedBurialToCust();", true);
            }
        }
    }

    private void Clearvalue()
    {
    
         if (Headerid != "")
         {
             
         }
         else
         {
             txtpickupphyamt.Text = "";
             txtpickupdeposlip.Text = "";
             ddlReason.SelectedValue = "0";
             txtRemarks.Text = "";
         }
         
         txtBurialamount.Text ="";
         txtburialDate.Text ="";
         txtdiff.Text ="";
    }


    protected void cmdRight_Click(object sender, EventArgs e)
    {
        if (ViewState["GridLeft"] != "" && ViewState["GridRight"] != "")
        {

            DataTable dtleft = (DataTable)ViewState["GridLeft"];
            DataTable dtright = (DataTable)ViewState["GridRight"];
            int tmp = 0;
            DataRow dr;
            foreach (GridViewRow leftrows in GridBurialtoCustomer.Rows)
            {
                CheckBox chk = (leftrows.FindControl("CheckRow") as CheckBox);

                if (chk != null && chk.Checked)
                {
                    dr = dtright.NewRow();
                    dr[0] = (leftrows.FindControl("lblbranchid") as Label).Text;
                    dr[1] = (leftrows.FindControl("lblbranchname") as Label).Text;
                    dr[2] =  Convert.ToDateTime(DateTime.ParseExact((leftrows.FindControl("lblpickupdate") as Label).Text, "dd/MM/yyyy", null));
                    dr[3] = (leftrows.FindControl("lbldailyrunstopid") as Label).Text;
                    dr[4] = (leftrows.FindControl("lblstopname") as Label).Text;
                    dr[5] = (leftrows.FindControl("lblStopDesc") as Label).Text;
                    dr[6] = leftrows.Cells[5].Text;
                    dr[7] = leftrows.Cells[6].Text;
                    dr[8] = (leftrows.FindControl("lbl_slip_amount") as Label).Text;
                    dr[9] = Convert.ToDateTime(DateTime.ParseExact((leftrows.FindControl("lbl_dep_date") as Label).Text, "dd/MM/yyyy", null));
                    dr[11] = (leftrows.FindControl("lblActualDepositedAmount") as Label).Text;
                    dtright.Rows.InsertAt(dr, tmp);
                    //dtright.Rows.Add(
                    //    (leftrows.FindControl("lblbranchid") as Label).Text,
                    //    (leftrows.FindControl("lblbranchname") as Label).Text,
                    //    Convert.ToDateTime(DateTime.ParseExact((leftrows.FindControl("lblpickupdate") as Label).Text, "dd/MM/yyyy", null)),
                    //    (leftrows.FindControl("lbldailyrunstopid") as Label).Text,
                    //    (leftrows.FindControl("lblstopname") as Label).Text,
                    //    (leftrows.FindControl("lblStopDesc") as Label).Text,
                    //    leftrows.Cells[5].Text,
                    //    leftrows.Cells[6].Text,
                    //    (leftrows.FindControl("lbl_slip_amount") as Label).Text,
                    //   Convert.ToDateTime(DateTime.ParseExact((leftrows.FindControl("lbl_dep_date") as Label).Text, "dd/MM/yyyy", null))
                    //    );
                    dtleft.Rows.RemoveAt(leftrows.DataItemIndex - tmp);
                    tmp++;
                }
            }
            if (dtright.Rows.Count == 0)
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
                GridSelected.DataSource = dtright;
                GridSelected.DataBind();
            }

            if (dtleft.Rows.Count == 0)
            {
                DataTable dTable = CreateDataTable();
                GridBurialtoCustomer.DataSource = dTable;
                GridBurialtoCustomer.DataBind();
                int columncount = GridBurialtoCustomer.Rows[0].Cells.Count;
                GridBurialtoCustomer.Rows[0].Cells.Clear();
                GridBurialtoCustomer.Rows[0].Cells.Add(new TableCell());
                GridBurialtoCustomer.Rows[0].Cells[0].ColumnSpan = columncount;
                GridBurialtoCustomer.Rows[0].Cells[0].Text = "No Records Found";
            }
            else
            {
                GridBurialtoCustomer.DataSource = dtleft;
                GridBurialtoCustomer.DataBind();
            }



            ViewState.Add("GridLeft", dtleft);
            ViewState.Add("GridRight", dtright);
            double Total_depo = 0;
            double Total_phy = 0;
            double Total_deposited = 0;
            if (GridSelected.Rows.Count > 0 &&   (GridSelected.Rows[0].Cells[0].Text != "No Records Found"))
            {
                foreach (GridViewRow rows in GridSelected.Rows)
                {
                    Total_depo = Total_depo + Convert.ToDouble(rows.Cells[5].Text);
                    Total_phy = Total_phy + Convert.ToDouble(rows.Cells[6].Text);
                    Total_deposited = Total_deposited + Convert.ToDouble((rows.FindControl("lblActualDepositedAmount") as Label).Text);
                }
               
            }
            txtpickupdeposlip.Text = Total_depo + "";
            txtpickupphyamt.Text = Total_phy + "";
            txtActualDepositAmount.Text = Total_deposited + "";
           
        }
        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "CheckGridBurialToCust();CheckGridSelectedBurialToCust();", true);  
    }
    protected void cmdleft_Click(object sender, EventArgs e)
    {
        if (ViewState["GridLeft"] != "" ||  ViewState["GridRight"] != "")
        {
            DataTable dtright = (DataTable)ViewState["GridRight"];
            DataTable dtleft;
            if (ViewState["GridLeft"].ToString() != "")
            {
                dtleft = (DataTable)ViewState["GridLeft"];
            }
            else
            {
                dtleft = dtright.Clone();    
            }
         
            
            int tmp = 0;
            foreach (GridViewRow Righttrows in GridSelected.Rows)
            {
                CheckBox chk = (Righttrows.FindControl("CheckRowSelected") as CheckBox);

                if (chk != null && chk.Checked)
                {
                    dtleft.Rows.Add((Righttrows.FindControl("lblbranchid") as Label).Text,
                        (Righttrows.FindControl("lblbranchname") as Label).Text,
                        Convert.ToDateTime(DateTime.ParseExact((Righttrows.FindControl("lblpickupdate") as Label).Text, "dd/MM/yyyy", null)),
                        (Righttrows.FindControl("lbldailyrunstopid") as Label).Text,
                        (Righttrows.FindControl("lblstopname") as Label).Text,
                        (Righttrows.FindControl("lblStopDesc") as Label).Text,
                        Righttrows.Cells[5].Text,
                        Righttrows.Cells[6].Text,
                        (Righttrows.FindControl("lbl_slip_amount") as Label).Text,
                       Convert.ToDateTime(DateTime.ParseExact((Righttrows.FindControl("lbl_dep_date") as Label).Text, "dd/MM/yyyy", null)),
                       "",
                       (Righttrows.FindControl("lblActualDepositedAmount") as Label).Text

                        );
                    dtright.Rows.RemoveAt(Righttrows.DataItemIndex - tmp);
                    tmp++;
                }
            }
            if (dtright.Rows.Count == 0)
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
                GridSelected.DataSource = dtright;
                GridSelected.DataBind();
            }
            if (dtleft.Rows.Count == 0)
            {
                DataTable dTable = CreateDataTable();
                GridBurialtoCustomer.DataSource = dTable;
                GridBurialtoCustomer.DataBind();
                int columncount = GridBurialtoCustomer.Rows[0].Cells.Count;
                GridBurialtoCustomer.Rows[0].Cells.Clear();
                GridBurialtoCustomer.Rows[0].Cells.Add(new TableCell());
                GridBurialtoCustomer.Rows[0].Cells[0].ColumnSpan = columncount;
                GridBurialtoCustomer.Rows[0].Cells[0].Text = "No Records Found";
            }
            else
            {
                GridBurialtoCustomer.DataSource = dtleft;
                GridBurialtoCustomer.DataBind();

            }

            ViewState.Add("GridLeft", dtleft);
            ViewState.Add("GridRight", dtright);
            double Total_depo = 0;
            double Total_phy = 0;
            double Total_deposited = 0;
            if (GridSelected.Rows.Count > 0 && (GridSelected.Rows[0].Cells[0].Text != "No Records Found"))
            {
                
                foreach (GridViewRow rows in GridSelected.Rows)
                {

                    Total_depo = Total_depo + Convert.ToDouble(rows.Cells[5].Text);
                    Total_phy = Total_phy + Convert.ToDouble(rows.Cells[6].Text);
                    Total_deposited = Total_deposited + Convert.ToDouble((rows.FindControl("lblActualDepositedAmount") as Label).Text);
                }

            }
            txtpickupdeposlip.Text = Total_depo + "";
            txtpickupphyamt.Text = Total_phy + "";
            txtActualDepositAmount.Text = Total_deposited + "";
            txtBurialamount.Text = "";
            txtdiff.Text = "";
            txtburialDate.Text = "";
        }
        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "CheckGridBurialToCust();CheckGridSelectedBurialToCust();", true);  
    }
    protected void btnUpdate_Click(object sender, EventArgs e)
    {

        DateTime? maxdate = null;
        foreach (GridViewRow gvrow in GridSelected.Rows)
        {
            dailyrunstopidss += (gvrow.FindControl("lbldailyrunstopid") as Label).Text + ",";

            if (string.IsNullOrEmpty(maxdate + ""))
            {

                maxdate = Convert.ToDateTime(DateTime.ParseExact((gvrow.FindControl("lblpickupdate") as Label).Text, "dd/MM/yyyy", null));
            }
            else
            {

                if (maxdate < Convert.ToDateTime(DateTime.ParseExact((gvrow.FindControl("lblpickupdate") as Label).Text, "dd/MM/yyyy", null)))
                {
                    maxdate = Convert.ToDateTime(DateTime.ParseExact((gvrow.FindControl("lblpickupdate") as Label).Text, "dd/MM/yyyy", null));
                }
            }



        }
        if (Convert.ToDateTime(DateTime.ParseExact(txtburialDate.Text, "dd/MM/yyyy", null)) < maxdate)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Burial Date Should not be less than seletced Max PicupDate !!');CheckGridBurialToCust();CheckGridSelectedBurialToCust();", true);
        }
        else
        {
            string brids = "";
            foreach (ListItem item in ddlbranch.Items)
            {
                if (item.Selected)
                {
                    brids = brids + item.Value + ",";
                }

            }
              Int64 filesize = BurialFileUpload.PostedFile.ContentLength;
            string ext = Path.GetExtension(BurialFileUpload.PostedFile.FileName);
            bool isValidFile = false;
            if (filesize <= 10485760)
            {
                if (filesize == 0)
                {
                    isValidFile = true;
                }
                else
                {
                    string[] validFileTypes = { "bmp", "gif", "png", "jpg", "jpeg","docx", "doc", "xls", "xlsx", "pdf", "email", "msg" };

                    for (int i = 0; i < validFileTypes.Length; i++)
                    {

                        if (ext == "." + validFileTypes[i])
                        {

                            isValidFile = true;

                            break;

                        }

                    }
                }
                if (!isValidFile)
                {

                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Invalid File.');CheckGridBurialToCust();CheckGridSelectedBurialToCust();", true);

                }

                else
                {

                    string OriginalFileName, FileName, FilePath, fullpath;
                    if (filesize == 0)
                    {
                        OriginalFileName = "";
                        FileName = "";
                        FilePath = "";

                        fullpath = FilePath + FileName;
                    }

                    else
                    {

                        OriginalFileName = BurialFileUpload.FileName;

                        FilePath = "\\\\10.195.20.166\\BurialFile\\";

                        // fullpath = FilePath + OriginalFileName;


                    }

                    BurialToCustomer_Header_Detail objdetail = new BurialToCustomer_Header_Detail();
                   
                        objdetail.headerid = Convert.ToInt64(Headerid);
                        objdetail.branchids = brids;
                        objdetail.billtocustomerid = Convert.ToInt32(ddlBillToCustomer.SelectedValue + "");
                        objdetail.addedby = Convert.ToInt32(Session["userid"] + "");
                        objdetail.pickupamount_phy = Convert.ToInt32(txtpickupphyamt.Text);
                        objdetail.pickupamt_depslip = Convert.ToInt32(txtpickupdeposlip.Text);
                        objdetail.reasonid = Convert.ToInt32(ddlReason.SelectedValue);
                        objdetail.remarks = txtRemarks.Text;
                        objdetail.burialamount = Convert.ToInt32(txtBurialamount.Text);
                        objdetail.burialdate = Convert.ToDateTime(DateTime.ParseExact(txtburialDate.Text, "dd/MM/yyyy", null));
                        objdetail.diff = Convert.ToInt32(txtdiff.Text);
                       objdetail.dailyrinstopids = dailyrunstopidss;
                       objdetail.TotalDepositedAmount = Convert.ToInt32(txtActualDepositAmount.Text);
                    
                    //message11.Text = dailyrunstopids;
                    objCDP = new CDPService();
                    DataTable dtdetail = (DataTable)ViewState["GridRight"];
                    dtdetail.Columns.Remove("branch");
                    dtdetail.Columns.Remove("STOP_ID_Pick_Up");
                    dtdetail.Columns.Remove("pickupstopdesc");
                    dtdetail.Columns.Remove("headerid");
                    dtdetail.Columns.Remove("billtocustomerid");
                    dtdetail.Columns.Remove("TotalDepslipamount");
                    dtdetail.Columns.Remove("TotalPhysicalAmount");
                    dtdetail.Columns.Remove("burialamount");
                    dtdetail.Columns.Remove("burialdate");
                    dtdetail.Columns.Remove("diff");
                    dtdetail.Columns.Remove("reasonid");
                    dtdetail.Columns.Remove("remarks");
                    dtdetail.Columns.Remove("deposit_Slip_Amount");
                    int res = objCDP.UpdateBurialToCustomer(objdetail, dtdetail);

                    if (res == 0)
                    {
                        int result = -1;
                        if (filesize == 0)
                        {
                            result = 0;
                        }
                        else
                        {
                            FileName = Convert.ToInt64(Headerid) + "_" + DateTime.Now.ToString("ddMMyyyy_HHmmss") + Path.GetExtension(BurialFileUpload.FileName);
                            fullpath = FilePath + FileName;

                            T_BurialFileUploaded objfile = new T_BurialFileUploaded()
                            {
                                OriginalFileName = OriginalFileName,
                                BurialFileName = FileName,
                                headerid = Convert.ToInt64(Headerid),
                                localip = "10.195.20.166",
                                staticip = "103.13.98.87",
                                PhysicalPath = "H:/Brinks/BurialFile/",
                                virtualpath = "/BurialFIle/",
                                uploadedby = Convert.ToInt32(Session["userid"] + "")
                            };
                            objCDP = new CDPService();
                            result = objCDP.InsertBurialFile(objfile);
                            if (result == 0)
                            {
                                BurialFileUpload.SaveAs(fullpath);
                            }
                            else
                            {

                            }

                        }
                        if (result == 0)
                        {
                            ScriptManager.RegisterClientScriptBlock(this, GetType(), "alert", "alert('Record Updated Successfully');CheckGridBurialToCust();CheckGridSelectedBurialToCust();", true);
                        }
                        else
                        {
                            ScriptManager.RegisterClientScriptBlock(this, GetType(), "alert", "alert('Record Updated Successfully But Image not Uploaded.');CheckGridBurialToCust();CheckGridSelectedBurialToCust();", true);
                        }
                       
                        //ViewState["GridLeft"] = "";
                        //ViewState["GridRight"] = "";
                        //GridBind();
                        //GridSelectedBind();
                        //Clearvalue();

                        DataTable dtright = (DataTable)ViewState["GridRight"];
                        ViewState["GridLeft"] = dtright.Clone();
                        dtright.Reset();

                        if (dtright.Rows.Count == 0)
                        {
                            DataTable dt1 = (DataTable)ViewState["GridLeft"];
                            GridSelectedBind();
                            DataTable rightdt = dt1.Clone();
                            ViewState["GridRight"] = rightdt;
                        }

                        Clearvalue();
                    }
                    else if (res == -3)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Contact Admin!!');CheckGridBurialToCust();CheckGridSelectedBurialToCust();", true);
                    }
                    else if (res == -1)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('ERROR OCCURED PLEASE CONTACT ADMIN!!');CheckGridBurialToCust();CheckGridSelectedBurialToCust();", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Error Occured!!');CheckGridBurialToCust();CheckGridSelectedBurialToCust();", true);
                    }
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('File Size Should be less than 10 MB!');CheckGridBurialToCust();CheckGridSelectedBurialToCust();", true);
            }
        }
    }
    protected void GridSelected_Sorting(object sender, GridViewSortEventArgs e)
    {
        Page.Validate("g1");

        if (Page.IsValid == true)
        {

            try
            {

                string strSort = e.SortExpression;
                ViewState["SortBy"] = strSort;

                if (ViewState["SortOn"].ToString() == "Asc")
                {
                    ViewState["SortOn"] = "Desc";


                }
                else
                {
                    ViewState["SortOn"] = "Asc";

                }
                GridBind1();
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "CheckGridBurialToCust();CheckGridSelectedBurialToCust();", true);  
            }
            catch (Exception)
            {

                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Error Occured!!');CheckGridBurialToCust();CheckGridSelectedBurialToCust();", true);
            }
        }
    }
   
    private void GridBind1()
    {
        DataView dv2 = new DataView();
        if (!string.IsNullOrEmpty(ViewState["GridRight"]+""))
	    {
            DataTable dtright = (DataTable)ViewState["GridRight"];
            dv2 = new DataView(dtright);
            if (ViewState["SortOn"].ToString() == "Asc")
            {
                //ViewState["SortOn"] = "Desc";

                dv2.Sort = ViewState["SortBy"] + "  " + getSortDirectionString(SortDirection.Ascending);
            }
            else
            {
                // ViewState["SortOn"] = "Asc";
                dv2.Sort = ViewState["SortBy"] + "  " + getSortDirectionString(SortDirection.Descending);
            }

            if (dv2.Table.Rows.Count > 0)
            {
               DataTable  dt3 = new DataTable();
                 dt3 = dv2.ToTable();
                ViewState["GridRight"] = dt3;

                GridSelected.DataSource = ViewState["GridRight"];
                GridSelected.DataBind();
            }

	    }
      
    }
    protected void GridPendingBurialTocustomer_Sorting(object sender, GridViewSortEventArgs e)
    {
        Page.Validate("g1");

        if (Page.IsValid == true)
        {

            try
            {

                string strSort = e.SortExpression;
                ViewState["SortBy"] = strSort;

                if (ViewState["SortOn"].ToString() == "Asc")
                {
                    ViewState["SortOn"] = "Desc";


                }
                else
                {
                    ViewState["SortOn"] = "Asc";

                }
                GridPendingBurialTocustomer_Blank();
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "CheckGridBurialToCust();CheckGridSelectedBurialToCust();", true);  
            }
            catch (Exception)
            {

                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Error Occured!!');CheckGridBurialToCust();CheckGridSelectedBurialToCust();", true);
            }
        }
    }
    protected void btn_Click(object sender, EventArgs e)
    {
        //lbldailystopid.Text = Request.QueryString["imgpath"] + "";
        string filepath = Request.QueryString["imgpath"] + "";
        string[] file = filepath.Split('/');

        Response.ContentType = "image/jpg";
        HttpResponse response = HttpContext.Current.Response;
        response.Clear();
        response.ClearContent();
        response.ClearHeaders();
        response.Buffer = true;

        Response.AddHeader("Content-Disposition", "attachment;filename=\"" + file[5] + "\"");

        using (WebClient webcllient = new WebClient())
        {
            byte[] data = webcllient.DownloadData(filepath);
            response.BinaryWrite(data);
            response.End();

            //webcllient.DownloadFile(filepath, file[5]);
        }
        //  Response.TransmitFile(filepath);

        Response.End();
 
    }
    protected void GridFile_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Download")
        {
            int index =  Int32.Parse((string)e.CommandArgument);
           
          //  string filepath = (GridFile.FindControl("lblFilePath") as Label).Text;        //(string)GridFile.DataKeys[index].Values["lblFilePath"];
            string filepath = (GridFile.Rows[index].FindControl("lblFilePath") as Label).Text;

            Uri url1 = Request.Url;// HtmlPage.Document.DocumentUri.ToString();
            string url = url1.Scheme;
            string imgpath = "";
            if (url.Contains("https://"))
            {
                imgpath = "https://";
            }
            else
            {
                imgpath = "http://";
            }
            imgpath = imgpath + filepath;
           // string filepath = Request.QueryString["imgpath"] + "";
            string[] file = imgpath.Split('/');


            Response.ContentType = "image/jpg";
            HttpResponse response = HttpContext.Current.Response;
            response.Clear();
            response.ClearContent();
            response.ClearHeaders();
            response.Buffer = true;

            Response.AddHeader("Content-Disposition", "attachment;filename=\"" + file[4] + "\"");

            using (WebClient webcllient = new WebClient())
            {
                byte[] data = webcllient.DownloadData(imgpath);
                response.BinaryWrite(data);
                response.End();

                //webcllient.DownloadFile(filepath, file[5]);
            }
            //  Response.TransmitFile(filepath);

            Response.End();
 
        }
        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "CheckGridBurialToCust();CheckGridSelectedBurialToCust();", true);  
    }
    protected void FillPendingGrid_Tick(object sender, EventArgs e)
    {
        GridPendingBurialTocustomer_Blank();
        GridShortages();
        FillPendingGrid.Enabled = false;
    }
    
    protected void GridSelected_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if ((e.Row.FindControl("lblheaderid") as Label ).Text != "")
            {
                e.Row.BackColor = System.Drawing.Color.Yellow;
            }
          
        }
    }
   
protected void  ddlBillToCustomer_SelectedIndexChanged(object sender, EventArgs e)
{
   
        objCDP = new CDPService();
        DataSet ds = objCDP.GetCustomer(Convert.ToInt32(ddlBillToCustomer.SelectedValue));
         
                  
                    ddlCustomer.DataSource = ds;
		            ddlCustomer.DataTextField ="customername";
                    ddlCustomer.DataValueField = "customerid";
                    ddlCustomer.DataBind();
                   // ddlCustomer.Items.Insert(0, new ListItem("--Select--", "0"));
           
}
}