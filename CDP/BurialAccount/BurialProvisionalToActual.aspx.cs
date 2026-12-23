using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
public partial class BurialAccount_BurialProvisionalToActual : System.Web.UI.Page
{
    public string Headerid
    {
        get
        {
            if (!string.IsNullOrEmpty(ViewState["headerid"] + ""))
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
    CDPService objCDP;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["hid"] != null)
            {
                Headerid = Request.QueryString["hid"].ToString();
                GridBind_HeaderId(Headerid);
            }
        }
    }

    private void GridBind_HeaderId(string Headerid)
    {
        objCDP = new CDPService();
      DataSet dsdata =   objCDP.GetProvisonalData(Convert.ToInt64(Headerid));

      if (dsdata.Tables[0].Rows.Count ==0)
      {
          DataTable dTable = CreateDataTable();

          GridProvisionalData.DataSource = dTable;
          GridProvisionalData.DataBind();

          int columncount = GridProvisionalData.Rows[0].Cells.Count;
          GridProvisionalData.Rows[0].Cells.Clear();
          GridProvisionalData.Rows[0].Cells.Add(new TableCell());
          GridProvisionalData.Rows[0].Cells[0].ColumnSpan = columncount;
          GridProvisionalData.Rows[0].Cells[0].Text = "No Records Found";
      }
      else
      {
          GridProvisionalData.DataSource = dsdata;
          GridProvisionalData.DataBind();
      }
    }
    private DataTable CreateDataTable()
    {
        DataTable dTable = new DataTable();

        dTable.Columns.Add("stopname");
        dTable.Columns.Add("burialdate");
        dTable.Columns.Add("can_convert");
        dTable.Columns.Add("burialamount");
        dTable.Columns.Add("brinks_deposit");
        dTable.Columns.Add("DEPOSIT_AMT");
        dTable.Columns.Add("deposit_date");
        dTable.Columns.Add("Shortages");
        dTable.Columns.Add("Overages");
        dTable.Rows.Add(dTable.NewRow());
        return dTable;
    }
    protected void btnComplete_Click(object sender, EventArgs e)
    {

    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {

    }
    protected void GridProvisionalData_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Convert")
        {
            objCDP = new CDPService();
            Int32 res = objCDP.ConvertprovisionaltoActual(Convert.ToInt64(Headerid), Convert.ToInt32(Session["userid"] + ""));

            if (res == 0)
            {
                ScriptManager.RegisterClientScriptBlock(this, GetType(), "alert", "alert('Updated Successfully!!')", true);
                GridBind_HeaderId(Headerid);
            }
            else
            {
                ScriptManager.RegisterClientScriptBlock(this, GetType(), "alert", "alert('Error Occured!!')", true);
            }
        }
    }
    protected void GridProvisionalData_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if ((e.Row.FindControl("lblConvert") as Label).Text == "1")
            {
                (e.Row.FindControl("imageConvert") as ImageButton).Visible = true;
                (e.Row.FindControl("lblBurialAmount") as Label).ForeColor = System.Drawing.Color.Black;
                (e.Row.FindControl("lblbrinksdeposit") as Label).ForeColor = System.Drawing.Color.Black;
            }
            else
            {
                (e.Row.FindControl("lblBurialAmount") as Label).ForeColor = System.Drawing.Color.Red;
                (e.Row.FindControl("lblbrinksdeposit") as Label).ForeColor = System.Drawing.Color.Red ;
                (e.Row.FindControl("imageConvert") as ImageButton).Visible = false;
            }
        }
    }
}