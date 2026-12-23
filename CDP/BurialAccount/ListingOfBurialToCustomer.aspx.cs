using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using BASS.BrinksArya.BusinessLogicLayer;
using System.Configuration;

public partial class BurialAccount_ListingOfBurialToCustomer : System.Web.UI.Page
{
    BASS.BrinksArya.BusinessLogicLayer.Branch objbr = new Branch();
    BASS.BrinksArya.BusinessLogicLayer.Common objCommon = new Common();
    BiilToCust objbilltocust = new BiilToCust();
    CDPService objCDP;
    DataView dv;
    DataTable dt;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack )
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
            lblcr.Text = "(c) Copyright Brinks India Pvt. Ltd.";
            athelp.HRef = "#";
            athelp.HRef = "#";
            atso.HRef = "~/Logout.aspx";

            fromBurialdate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            toburialdate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            ViewState["SortOn"] = "Desc";
            ViewState["SortBy"] = "burialdate";
            objbr.WhereClause = Session["BRANCH_IDS"] + "";
            objbr.OrderBy = " Order by branchname";
           // ddlbranch.DataSource = objbr.Getbranch(true);
           // ddlbranch.DataBind();

            objbilltocust.OrderBy = "order by billtocustomer";
            ddlBillToCustomer.DataSource = objbilltocust.GetCitCustomer(true);
            ddlBillToCustomer.DataBind();
            objbilltocust.Dispose();
            objbr.Dispose();

            Gridbind();
        }
    }
    private void Gridbind()
    {
     
        dv = new DataView();
        if (ViewState["Griddata"].ToString() != "")
        {
            dt = (DataTable)ViewState["Griddata"];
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
            objCDP = new CDPService();

           // DataSet dss = objCDP.GetListOfBurialToCustomer(objCommon.GetUSFormatDate(fromBurialdate.Text), objCommon.GetUSFormatDate(toburialdate.Text), Convert.ToInt32(ddlbranch.SelectedValue) == 0 ? "" : ddlbranch.SelectedValue); 

            dv = objCDP.GetListOfBurialToCustomer(objCommon.GetUSFormatDate(fromBurialdate.Text), objCommon.GetUSFormatDate(toburialdate.Text), ddlBillToCustomer.SelectedValue == "0" ? "" : ddlBillToCustomer.SelectedValue, Convert.ToBoolean(Convert.ToInt32(ddl_prov_actual.SelectedValue))).Tables[0].DefaultView;
            dv.Sort = ViewState["SortBy"] + "  " + ViewState["SortOn"];
            
        }

        if (dv.Table.Rows.Count == 0)
        {


            DataTable dTable = new DataTable();

         //   dTable.Columns.Add("branchname");
           // dTable.Columns.Add("branchid");
            dTable.Columns.Add("headerid");
            dTable.Columns.Add("BillToCustomer");
            dTable.Columns.Add("burialdate");
            dTable.Columns.Add("burialamount");
            dTable.Columns.Add("pickupamount_depslip");
            dTable.Columns.Add("pickupamount_phy");
            dTable.Columns.Add("Shortages");
            dTable.Columns.Add("Overages");
            dTable.Rows.Add(dTable.NewRow());
            GridListBurialtoCustomer.DataSource = dTable;
            GridListBurialtoCustomer.DataBind();

            int columncount = GridListBurialtoCustomer.Rows[0].Cells.Count;
            GridListBurialtoCustomer.Rows[0].Cells.Clear();
            GridListBurialtoCustomer.Rows[0].Cells.Add(new TableCell());
            GridListBurialtoCustomer.Rows[0].Cells[0].ColumnSpan = columncount;
            GridListBurialtoCustomer.Rows[0].Cells[0].Text = "No Records Found";
        }
        else
        {
            dt = new DataTable();
            dt = dv.ToTable();
            ViewState["Griddata"] = dt;

            GridListBurialtoCustomer.DataSource = ViewState["Griddata"];
            GridListBurialtoCustomer.DataBind();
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
        ViewState["Griddata"] = "";
      
       Gridbind();
    }
    protected void GridListBurialtoCustomer_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (ddl_prov_actual.SelectedValue == "0")
            {
                
                (e.Row.FindControl("cmddel") as ImageButton).Visible = true;
                (e.Row.FindControl("imgProv_burial") as ImageButton).Visible = false;
                (e.Row.FindControl("imageConvert") as ImageButton).Visible = false;
                
            }
            else
            {
                (e.Row.FindControl("cmddel") as ImageButton).Visible = false;
                (e.Row.FindControl("imgProv_burial") as ImageButton).Visible = true;
                (e.Row.FindControl("imageConvert") as ImageButton).Visible = true;
            }
        }
    }
    protected void GridListBurialtoCustomer_Sorting(object sender, GridViewSortEventArgs e)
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
                Gridbind();
            }
            catch (Exception)
            {

                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Error Occured!!')", true);
            }
        }
    }
   
}