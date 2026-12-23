using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

public partial class BurialAccount_pending : System.Web.UI.Page
{
    BASS.BrinksArya.BusinessLogicLayer.BurialAccount objBurial = new BASS.BrinksArya.BusinessLogicLayer.BurialAccount ();
    BASS.BrinksArya.BusinessLogicLayer.Common objCommon = new BASS.BrinksArya.BusinessLogicLayer.Common();
    DataView dv;
    DataTable dt;

    protected void Page_Load(object sender, EventArgs e)
    {
        Page.Title = Convert.ToString(Request.QueryString["title"]);
       

        lblHeader.Text = Convert.ToString(Request.QueryString["title"]);

        lblrundate.Text = objCommon.getBritishFormatDate(Convert.ToDateTime( Request.QueryString["transdate"]));

  

        lblbranch.Text = Convert.ToString(Request.QueryString["BranchName"]);

        if (lblbranch.Text == "")
        {
            labelbranch.Visible = false;
            lblbranch.Visible = false;
        }
        else
        {

            labelbranch.Visible = true;
            lblbranch.Visible = true;
        }


        bindgrid();

    }

    private void bindgrid()
    {
        objBurial.branchid = Request.QueryString["Branch_ID"];

        objBurial.TransactionDate = Request.QueryString["transdate"];

        objBurial.Flag = Request.QueryString["flag"];


            gridpending.DataSource = objBurial.GetBurialPendingPickupDepositStop();
            gridpending.DataBind();
    }

    protected void gridpending_Sorting(object sender, GridViewSortEventArgs e)
    {
        Page.Validate("g1");

        if (Page.IsValid == true)
        {

            try
            {

                string strSort = e.SortExpression;
                ViewState["SortBy"] = strSort;

                GridBind_1();
            }
            catch (Exception)
            {

                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Error Occured!!')", true);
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



    private void GridBind_1()
    {

       
        if ( Convert.ToString( ViewState["Griddata"] )!= "")
        {
            dt = (DataTable)ViewState["Griddata"];
            dv = new DataView(dt);
        }
        else
        {
            dv = objBurial.GetBurialPendingPickupDepositStop().Tables[0].DefaultView;
        }




        if ( Convert.ToString( ViewState["SortOn"]) == "Asc")
        {
            ViewState["SortOn"] = "Desc";

            dv.Sort = ViewState["SortBy"] + "  " + getSortDirectionString(SortDirection.Descending);
        }
        else
        {
            ViewState["SortOn"] = "Asc";
            dv.Sort = ViewState["SortBy"] + "  " + getSortDirectionString(SortDirection.Ascending);
        }
        if (dv.Table.Rows.Count == 0)
        {
            dv.Table.Rows.Add(dv.Table.NewRow());
            //ds.Tables[0].Rows.Add(ds.Tables[0].NewRow());
            gridpending.DataSource = dv;
            gridpending.DataBind();
            ViewState["Griddata"] = "";
            int columncount = gridpending.Rows[0].Cells.Count;
            gridpending.Rows[0].Cells.Clear();
            gridpending.Rows[0].Cells.Add(new TableCell());
            gridpending.Rows[0].Cells[0].ColumnSpan = columncount;
            gridpending.Rows[0].Cells[0].Text = "No Records Found";

        }
        else
        {
            dt = new DataTable();
            dt = dv.ToTable();
            ViewState["Griddata"] = dt;
            gridpending.DataSource = ViewState["Griddata"];
            gridpending.DataBind();
        }

    }
    protected void gridpending_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            gridpending.PageIndex = e.NewPageIndex;
            bindgrid();
        }
        catch (Exception)
        {

            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Error Occured!!')", true);
        }
    }
    protected void gridpending_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes.Add("onmouseover", "this.originalstyle=this.style.backgroundColor;this.style.backgroundColor='#ffff00'");


            e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor=this.originalstyle;");

            
        }
        if (e.Row.RowType == DataControlRowType.Header)
        {
            for (int cell = 0; cell < e.Row.Cells.Count; cell++)
            {
                if (e.Row.Cells[cell].Controls.Count > 0)
                {
                    LinkButton Link = (LinkButton)e.Row.Cells[cell].Controls[0];
                    Link.Attributes.Add("style", "text-decoration:none;");
                }
            }
        }


       
       
    }
}