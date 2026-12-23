using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;


public partial class management_cit_STOPS_AddStopCashlimit : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {

            int value = GetPermission("AddStopCashlimit.aspx", Convert.ToInt32(Session["Groupid"]));

            if (value > 0)
            {
                GetData();
            }
            else
            {
                Response.Redirect("Login.aspx");
            }
        }
    }

    private void GetData()
    {
        BindStopCashlimitGrid(txtStop.Text);
    }

    private void BindStopCashlimitGrid(string stopname)
    {
        try
        {
            SqlConnection con = new SqlConnection(Convert.ToString(ConfigurationManager.AppSettings["connectionString"]));

            if (con.State == ConnectionState.Closed) con.Open();

            DataTable dtnew = new DataTable();
            DataSet dsnew = new DataSet();
            SqlCommand cmdnew = new SqlCommand("Sp_GetStopcashlimit", con);
            cmdnew.CommandType = CommandType.StoredProcedure;
            cmdnew.CommandTimeout = 999999;
            cmdnew.Parameters.Add("@stopname", stopname);
            var rdrnew = cmdnew.ExecuteReader();

            dtnew.Load(rdrnew);
            dsnew.Tables.Add(dtnew);

            gvstopcashlimit.DataSource = dsnew;
            gvstopcashlimit.DataBind();

            ViewState["DataTable"] = dsnew;
        }
        catch (Exception ex)
        { }
    }

    protected void ibsearch_Click(object sender, ImageClickEventArgs e)
    {
        BindStopCashlimitGrid(txtStop.Text);
    }

    protected void gvstopcashlimit_RowCommand(object sender, GridViewCommandEventArgs e)
    {

        int stopcashlimitid = 0;
        if (e.CommandName == "Edit")
        {
            int RowIndex = Convert.ToInt32(e.CommandArgument);

            HiddenField hfstopcashlimitID = (HiddenField)gvstopcashlimit.Rows[RowIndex].FindControl("hfStopCashlimitID");
            stopcashlimitid = Convert.ToInt32(hfstopcashlimitID.Value);

            Response.Redirect("editstopcashlimit.aspx" + "?stopcashlimitid=" + stopcashlimitid);

        }
        else if (e.CommandName == "Delete")
        {
            int RowIndex = Convert.ToInt32(e.CommandArgument);

            HiddenField hfstopcashlimitID = (HiddenField)gvstopcashlimit.Rows[RowIndex].FindControl("hfStopCashlimitID");
            stopcashlimitid = Convert.ToInt32(hfstopcashlimitID.Value);

            Deleterecord(stopcashlimitid);

            BindStopCashlimitGrid(txtStop.Text);
        }
    }

    private void Deleterecord(int stopcashlimitid)
    {
        string constr1 = ConfigurationManager.AppSettings["connectionString"];
        SqlConnection con1 = new SqlConnection(constr1);

        SqlCommand cmd1 = new SqlCommand("SP_DeleteStopCashlimit", con1);

        cmd1.CommandType = CommandType.StoredProcedure;
        cmd1.CommandTimeout = 999999;
        cmd1.Parameters.AddWithValue("@stopcashlimitid", stopcashlimitid);

        con1.Open();
        int retvalue = cmd1.ExecuteNonQuery();

        if (retvalue > 0)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Delete Successfully.');", true);
        }
        con1.Close();
    }

    protected void gvstopcashlimit_RowDataBound(object sender, GridViewRowEventArgs e)
    {

    }

    protected void gvstopcashlimit_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvstopcashlimit.PageIndex = e.NewPageIndex;
        BindStopCashlimitGrid(txtStop.Text);
    }

    protected void gvstopcashlimit_RowEditing(object sender, GridViewEditEventArgs e)
    {
    }

    protected void gvstopcashlimit_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
    }

    protected void btnback_Click(object sender, EventArgs e)
    {
        Response.Redirect("UploadStopCashLimit.aspx");
    }

    protected void gvstopcashlimit_Sorting(object sender, GridViewSortEventArgs e)
    {
        DataTable dataTable = ViewState["DataTable"] as DataTable;
        if (dataTable != null)
        {
            DataView dataView = new DataView(dataTable);
            dataView.Sort = e.SortExpression + " " + ConvertSortDirection(e.SortDirection);
            gvstopcashlimit.DataSource = dataView;
            gvstopcashlimit.DataBind();
        }
    }

    private string ConvertSortDirection(SortDirection sortDirection)
    {
        Image sortImage = new Image();
        string newSortDirection = String.Empty;
        switch (sortDirection)
        {
            case SortDirection.Ascending:
                newSortDirection = "ASC";
                sortImage.ImageUrl = "../../../images/up.gif";
                break;
            case SortDirection.Descending:
                newSortDirection = "DESC";
                sortImage.ImageUrl = "../../../images/down.gif";
                break;
        }

        return newSortDirection;
    }

    public bool CheckPagePermission(string pageName, int accessid)
    {
        int isAllowed = 0;

        int retValue = GetPermission(pageName, Convert.ToInt32(HttpContext.Current.Session["groupid"]));

        if (retValue > 0 && accessid > 0)
        {
            isAllowed = (retValue & accessid) / accessid;
        }

        if (isAllowed <= 0)
            return false;
        else
            return true;
    }

    private int GetPermission(string pageName, int groupid)
    {
        string constr = ConfigurationManager.AppSettings["connectionString"];
        string spName = "SP_Authorize";

        SqlParameter[] param = new SqlParameter[3];
        param[0] = new SqlParameter("@PageName", pageName);
        param[1] = new SqlParameter("@groupid", groupid);
        param[2] = new SqlParameter("@accessid", DbType.Int32);
        param[2].Direction = ParameterDirection.Output;
       
        BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(constr, CommandType.StoredProcedure, spName, param);

        int value = Convert.ToInt32(param[2].Value);
        return value;
    }


}