using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

public partial class CashLimitModification_LimitApproval : System.Web.UI.Page
{
    SqlHelper objhelper = new SqlHelper();
    int userid = 0;
    private const string ASCENDING = " ASC";
    private const string DESCENDING = " DESC";
    DataTable dt;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            Checksession();
            Bindbranch();
            BindChequeGrid();
        }

    }

    private void Checksession()
    {
        int userid = Convert.ToInt32(Session["userid"]);

        if (userid == 0)
        {
            Response.Redirect("../Login.aspx");
        }
    }
    private void BindChequeGrid()
    {

        //string safeno;

        //if (txtsafe.Text == "")
        //{
        //    safeno = "";
        //}
        //else
        //{
        //    safeno = txtsafe.Text;

        //}

        string strcon;

        strcon = objhelper.strConnectionString;


        SqlParameter[] p;
        p = new SqlParameter[4];


        if (ddlBranchName.SelectedIndex > 0)
        {
            p[0] = new SqlParameter("@branchid", ddlBranchName.SelectedValue);

        }
        else
        {
            p[0] = new SqlParameter("@branchid", ddlBranchName.SelectedValue);
        }
        p[0].DbType = DbType.Int32;


        //if (ddlBilltocustomer.SelectedIndex > -1)
        if (ddlBilltocustomer.SelectedIndex > 0)
        {

            p[1] = new SqlParameter("@billtocustomerid", ddlBilltocustomer.SelectedValue);
        }
        else
        {
            p[1] = new SqlParameter("@billtocustomerid", ddlBranchName.SelectedIndex = 0);
        }
        p[1].DbType = DbType.Int32;

        if (ddlCustomerName.SelectedIndex > 0)
        {

            p[2] = new SqlParameter("@customerid", ddlCustomerName.SelectedValue);
        }
        else
        {
            p[2] = new SqlParameter("@customerid", ddlCustomerName.SelectedIndex = 0);
        }
        p[2].DbType = DbType.Int32;


        if (txtstop.Text != "")
        {
            p[3] = new SqlParameter("@stopname", txtstop.Text);
        }
        else
        {
            p[3] = new SqlParameter("@stopname", "");
        }

        p[3].DbType = DbType.String;



        //DataSet ds = new DataSet();
        //ds = objhelper.ExecuteDataSet("SP_SearchCashLimit", p);
        //ViewState["Paging"] = ds.Tables[0];
        //GrdCashLimit.DataSource = ds.Tables[0];
        //GrdCashLimit.DataBind();
        dt = new DataTable();
        dt = objhelper.ExecuteDatatable("SP_SearchCashLimit", p);
            ViewState["Paging"] = dt;
        GrdCashLimit.DataSource = dt;
        GrdCashLimit.DataBind();




    }

    private void Bindbranch()
    {
        try
        {

            SqlParameter[] p = new SqlParameter[1];
            p[0] = new SqlParameter("@branchid", Session["branchids"]);
            DataSet ds = objhelper.ExecuteDataSet("sp_getbranchnameasperLogin", p);
            //DataSet ds = objhelper.ExecuteDataSet("sp_getbranchname");
            if (ds.Tables[0].Rows.Count > 0)
            {
                ddlBranchName.DataSource = ds;
                ddlBranchName.DataTextField = "branchname";
                ddlBranchName.DataValueField = "branchid";
                ddlBranchName.DataBind();
            }
            ddlBranchName.Items.Insert(0, new ListItem("--Select--", "0"));
            
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }


    protected void ddlBranchName_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            SqlParameter[] p = new SqlParameter[1];
            p[0] = new SqlParameter("@branchid", ddlBranchName.SelectedValue);

            DataSet ds = objhelper.ExecuteDataSet("SP_BindBranchId", p);
            if (ds.Tables[0].Rows.Count > 0)
            {
                ddlBilltocustomer.DataSource = ds;
                ddlBilltocustomer.DataTextField = "billtocustomer";
                ddlBilltocustomer.DataValueField = "billtocustomerid";
                ddlBilltocustomer.DataBind();
            }
            

        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    protected void ddlBilltocustomer_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            SqlParameter[] p = new SqlParameter[2];
            p[0] = new SqlParameter("@branchid", ddlBranchName.SelectedValue);
            p[1] = new SqlParameter("@billtocustomerid", ddlBilltocustomer.SelectedValue);

            DataSet ds = objhelper.ExecuteDataSet("SP_BindCustomer", p);
            if (ds.Tables[0].Rows.Count > 0)
            {
                ddlCustomerName.DataSource = ds;
                ddlCustomerName.DataTextField = "customername";
                ddlCustomerName.DataValueField = "customerid";
                ddlCustomerName.DataBind();
            }
           

        }
        catch (Exception ex)
        {
            throw ex;
        }

    }

    protected void btnsearch_Click(object sender, EventArgs e)
    {
        BindChequeGrid();
    }
    protected void btnsave_Click(object sender, EventArgs e)
    {
        userid = Convert.ToInt32(Session["userid"]);
        string id = string.Empty;

        try
        {

            foreach (GridViewRow row in GrdCashLimit.Rows)
            {
                CheckBox chkchild = (row.Cells[0].FindControl("chkchild") as CheckBox);

                if (chkchild != null && chkchild.Checked == true)
                {
                    Label lblId = (Label)row.FindControl("lbllimitid");

                    //int id = Convert.ToInt32(lblId);
                    //builderId.Append(lblId).Append(',');
                    if (id == "")
                    {
                        id = lblId.Text;
                    }
                    else
                    {
                        id = (id + ("," + lblId.Text));
                    }

                }

            }
            string result = id;

            if (!string.IsNullOrEmpty(result))
            {
                SqlParameter[] p = new SqlParameter[2];
                p[0] = new SqlParameter("@ID", result);
                p[1] = new SqlParameter("@USerID", userid);

                var resultapproved = objhelper.ExecuteNonQuery("Sp_UpdateApprovedCashLimit", p);
                if (resultapproved > 0)
                {
                    lblapproved.Visible = true;
                    lblapproved.Text = "Record Approved Successfully";
                    BindChequeGrid();
                    // ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('Record Approved Successfully');", true);
                    //ClientScript.RegisterClientScriptBlock(GetType(), "Javascript", "<script>alert('Invoice Insert Successfully')</script>");


                }
            }
           
        }
        catch (Exception ex)
        {

            throw ex;
        }

    }
    protected void GrdCashLimit_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GrdCashLimit.PageIndex = e.NewPageIndex;
        GrdCashLimit.DataSource = ViewState["Paging"];
        GrdCashLimit.DataBind();

    }

    public void GetNewCashLimitDetails()
    {
        DataTable dt = new DataTable();

        dt = objhelper.ExecuteDatatablewithoutparam("SP_GetNewCashLimitDetails");

        GrdCashLimit.DataSource = dt;
        GrdCashLimit.DataBind();
        ViewState["dirState"] = dt;
        ViewState["sortdr"] = "Asc";

    }

    public SortDirection CurrentSortDirection
    {
        get
        {
            if (ViewState["sortDirection"] == null)
            {
                ViewState["sortDirection"] = SortDirection.Ascending;
            }

            return (SortDirection)ViewState["sortDirection"];
        }
        set
        {
            ViewState["sortDirection"] = value;

        }
    }
    protected void GrdCashLimit_Sorting(object sender, GridViewSortEventArgs e)
    {
        //DataTable dtrslt = (DataTable)ViewState["dirState"];
        //if (dtrslt.Rows.Count > 0)
        //{
        //    if (Convert.ToString(ViewState["sortdr"]) == "Asc")
        //    {
        //        dtrslt.DefaultView.Sort = e.SortExpression + " Desc";
        //        ViewState["sortdr"] = "Desc";
        //    }
        //    else
        //    {
        //        dtrslt.DefaultView.Sort = e.SortExpression + " Asc";
        //        ViewState["sortdr"] = "Asc";
        //    }
        //    GrdCashLimit.DataSource = dtrslt;
        //    GrdCashLimit.DataBind();


        //}  

        string ColumnTosort = e.SortExpression;

        if (CurrentSortDirection == SortDirection.Ascending)
        {
            CurrentSortDirection = SortDirection.Descending;
            SortGridView(ColumnTosort, DESCENDING);
        }
        else
        {
            CurrentSortDirection = SortDirection.Ascending;
            SortGridView(ColumnTosort, ASCENDING);
        }
    }
    private void SortGridView(string sortExpression, string direction)
    {
        //  You can cache the DataTable for improving performance
        dt = (DataTable)ViewState["Paging"];
        DataTable dtsort = dt;
        DataView dv = new DataView(dtsort);
        dv.Sort = sortExpression + direction;

        GrdCashLimit.DataSource = dv;
        GrdCashLimit.DataBind();
    }

    protected void ddlBilltocustomer_DataBound(object sender, EventArgs e)
    {
        ddlBilltocustomer.Items.Insert(0, new ListItem("--Select--", "0"));
    }
    protected void ddlCustomerName_DataBound(object sender, EventArgs e)
    {
        ddlCustomerName.Items.Insert(0, new ListItem("--Select--", "0"));
    }
    protected void btncancel_Click(object sender, EventArgs e)
    {
        lblapproved.Text = "";
        lblapproved.Visible = false;
        //ddlBranchName.SelectedIndex = 0;
        //ddlBilltocustomer.SelectedIndex = 0;
        //ddlCustomerName.SelectedIndex = 0;
        txtstop.Text = "";
    }
}