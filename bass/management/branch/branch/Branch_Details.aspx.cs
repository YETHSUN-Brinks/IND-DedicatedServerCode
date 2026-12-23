using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;

public partial class management_branch_branch_Branch_Details : System.Web.UI.Page
{
    string constr = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        this.Master.Page.Title = "Branch Servicing Details";
        if (!IsPostBack)
        {
            BindZone();
            ddlbranch.Items.Insert(0, new ListItem("--Select--", "0"));
            ddlState.Items.Insert(0, new ListItem("--Select--", "0"));
            BindNotMappedData();

            //DataTable dt = new DataTable();
            //if (dt.Rows.Count == 0)
            //{
            //    dt.Columns.Add("ZoneName", typeof(string));
            //    GVBranchDetails.DataSource = dt;
            //    GVBranchDetails.DataBind();
            //}
        }
    }

    public void BindNotMappedData()
    {
        SqlConnection con = new SqlConnection(constr);
        {
            SqlCommand cmd = new SqlCommand("SP_BindMappedBranchDetails", con);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            cmd.Parameters.Add("@ZoneID", SqlDbType.VarChar).Value = ddlZone.SelectedValue;
            cmd.Parameters.Add("@StateID", SqlDbType.VarChar).Value = ddlState.SelectedValue;
            cmd.Parameters.Add("@BranchID", SqlDbType.VarChar).Value = ddlbranch.SelectedValue;


            con.Close();
            DataSet ds = new DataSet();
            da.Fill(ds);
            GVBranchDetails.DataSource = ds;
            GVBranchDetails.DataBind();
            ViewState["dt"] = ds.Tables[0];
        }
    }

    public void BindZone()
    {
        SqlConnection con = new SqlConnection(constr);
        
            using (SqlCommand cmd = new SqlCommand("select zoneid,zonename from V_zone  where zoneid in ('1','3','4','8','15','17','18') order by zonename"))
            {
                cmd.CommandType = CommandType.Text;
                cmd.Connection = con;
                con.Open();
                ddlZone.DataSource = cmd.ExecuteReader();
                ddlZone.DataTextField = "zonename";
                ddlZone.DataValueField = "zoneid";
                ddlZone.DataBind();
                con.Close();
            }
            ddlZone.Items.Insert(0, new ListItem("--Select--", "0"));
    }

    protected void ddlZone_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindState();
        BindBranch();
    }

    public void BindState()
    {
        SqlConnection con = new SqlConnection(constr);
        {
            using (SqlCommand cmd = new SqlCommand("select statename,stateid from V_state where zoneid=" + ddlZone.SelectedValue + " order by statename"))
            {
                cmd.CommandType = CommandType.Text;
                cmd.Connection = con;
                con.Open();
                ddlState.DataSource = cmd.ExecuteReader();
                ddlState.DataTextField = "statename";
                ddlState.DataValueField = "stateid";
                ddlState.DataBind();
                con.Close();
            }
            ddlState.Items.Insert(0, new ListItem("--Select--", "0"));
        }
    }


    public void BindBranch()
    {
        SqlConnection con = new SqlConnection(constr);
        using (SqlCommand cmd = new SqlCommand("select branchname,branchid from V_Branch where zoneid=" + ddlZone.SelectedValue + " order by branchname"))
        {
            cmd.CommandType = CommandType.Text;
            cmd.Connection = con;
            con.Open();
            ddlbranch.DataSource = cmd.ExecuteReader();
            ddlbranch.DataTextField = "branchname";
            ddlbranch.DataValueField = "branchid";
            ddlbranch.DataBind();
            con.Close();
        }
        ddlbranch.Items.Insert(0, new ListItem("--Select--", "0"));
    }
    protected void ibsearch_Click(object sender, ImageClickEventArgs e)
    {
        if (ddlStatus.SelectedValue=="1")
        {
            BindNotMappedData();
        }
        else
        {
            BindGridView();
        }
    }


    private void BindGridView()
    {
        SqlConnection con = new SqlConnection(constr);
        {
            SqlCommand cmd = new SqlCommand("SP_BindStateandBranch", con);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            cmd.Parameters.Add("@ZoneID", SqlDbType.VarChar).Value = ddlZone.SelectedValue;
            cmd.Parameters.Add("@StateID", SqlDbType.VarChar).Value = ddlState.SelectedValue;
            cmd.Parameters.Add("@BranchID", SqlDbType.VarChar).Value = ddlbranch.SelectedValue;
            
            con.Close();
            DataSet ds = new DataSet();
            da.Fill(ds);
            GVBranchDetails.DataSource = ds;
            GVBranchDetails.DataBind();

            foreach (GridViewRow row in GVBranchDetails.Rows)
            {
                HiddenField hfType = (row.FindControl("hfType")) as HiddenField;
                HiddenField chkServicingBranchID = (row.FindControl("hfServicingBranchID") as HiddenField);
                DropDownList bind_ServicingBranch = (row.FindControl("ddlServicingBranch") as DropDownList);
                RadioButton bind_radio_Self = (row.FindControl("radio_Self") as RadioButton);
                RadioButton bind_radio_Other = (row.FindControl("radio_Other") as RadioButton);

                if (hfType.Value == "Other Branch")
                {
                    bind_radio_Other.Checked = true;
                }
                else
                {
                    bind_radio_Self.Checked = true;
                }

                bind_ServicingBranch.SelectedValue = chkServicingBranchID.Value;
            }


            ViewState["dt"] = ds.Tables[0];
        }
    }
      
    protected void ChkBoxAll_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox ChkBoxHeader = (CheckBox)GVBranchDetails.HeaderRow.FindControl("ChkBoxAll");

        if (ChkBoxHeader.Checked == true || GVBranchDetails.Rows.Count != 0)
        {
            foreach (GridViewRow row in GVBranchDetails.Rows)
            {
                CheckBox ChkBoxRows = (CheckBox)row.FindControl("ChkBoxSingle");
                if (ChkBoxHeader.Checked == true)
                {
                    ChkBoxRows.Checked = true;
                    btnaSave.Enabled = true;
                    btnaBack.Enabled = true;
                }

                else
                {
                    ChkBoxRows.Checked = false;
                }
            }

            CheckBox ck1 = (CheckBox)sender;
            GridViewRow gvrow = (GridViewRow)ck1.NamingContainer;

            foreach (GridViewRow rowitem in GVBranchDetails.Rows)
            {
                RadioButton radio_Self = (RadioButton)rowitem.Cells[3].FindControl("radio_Self");
                RadioButton radio_Other = (RadioButton)rowitem.Cells[3].FindControl("radio_Other");
                DropDownList ddlServicingBranch = (DropDownList)rowitem.Cells[3].FindControl("ddlServicingBranch");
                Button btnSave = (Button)rowitem.Cells[3].FindControl("btnSave");

                if (ck1.Checked == true)
                {
                    ddlServicingBranch.Enabled = false;
                    radio_Self.Enabled = true;
                    radio_Other.Enabled = true;
                    btnSave.Enabled = true;
                    btnaSave.Enabled = true;
                    btnaBack.Enabled = true;
                    radio_Self.Checked = false;
                    radio_Other.Checked = false;
                    ddlServicingBranch.SelectedItem.Text = "--Select--";
                }
                else
                {
                    ddlServicingBranch.Enabled = false;
                    radio_Self.Enabled = false;
                    radio_Other.Enabled = false;
                    btnSave.Enabled = false;
                    btnaSave.Enabled = false;
                    btnaBack.Enabled = false;
                    radio_Self.Checked = false;
                    radio_Other.Checked = false;
                    ddlServicingBranch.SelectedItem.Text = "--Select--";
                }
            }
        }

        else
        {

           // ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Select Zone and State');", true);
            ChkBoxHeader.Checked = false;
        }
    }

    protected void ChkBoxSingle_CheckedChanged(object sender, EventArgs e)
    {
        for (int i = 0; i < GVBranchDetails.Rows.Count; i++)
        {
            CheckBox chkSelect = ((CheckBox)GVBranchDetails.Rows[i].FindControl("ChkBoxSingle"));

            RadioButton radio_Self = (RadioButton)GVBranchDetails.Rows[i].FindControl("radio_Self");
            RadioButton radio_Other = (RadioButton)GVBranchDetails.Rows[i].FindControl("radio_Other");
            DropDownList ddlServicingBranch = (DropDownList)GVBranchDetails.Rows[i].FindControl("ddlServicingBranch");
            Button btnSave = (Button)GVBranchDetails.Rows[i].FindControl("btnSave");

            if (chkSelect.Checked == true)
            {

                ddlServicingBranch.Enabled = false;
                radio_Self.Enabled = true;
                radio_Other.Enabled = true;
                btnSave.Enabled = true;
                btnaSave.Enabled = true;
                btnaBack.Enabled = true;

            }
            else
            {
                ddlServicingBranch.Enabled = false;
                radio_Self.Enabled = false;
                radio_Other.Enabled = false;
            }
        }

    }
    protected void OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
          SqlConnection con = new SqlConnection(constr);

            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                DataTable dt = new DataTable();

                DropDownList ddlServicingBranch = (e.Row.FindControl("ddlServicingBranch") as DropDownList);

                string query = "select branchname,branchid from V_Branch order by branchname";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.Fill(dt);
                ddlServicingBranch.Enabled = false;
                ddlServicingBranch.DataSource = dt;
                ddlServicingBranch.DataTextField = "branchname";
                ddlServicingBranch.DataValueField = "branchid";
                ddlServicingBranch.DataBind();
                ddlServicingBranch.Items.Insert(0, new ListItem("--Select--"));

                con.Close();
            }
    }

    protected void radio_Self_CheckedChanged(object sender, EventArgs e)
    {
        RadioButton rd1 = (RadioButton)sender;
        GridViewRow gvrow = (GridViewRow)rd1.NamingContainer;
         foreach (GridViewRow rowitem in GVBranchDetails.Rows)
            {
                CheckBox chkSelect = (CheckBox)rowitem.Cells[3].FindControl("ChkBoxSingle");
                RadioButton radio_Self = (RadioButton)rowitem.Cells[3].FindControl("radio_Self");

                if (chkSelect.Checked == true && radio_Self.Checked == true)
                {
                    Label lblbranchname = (Label)rowitem.Cells[3].FindControl("lblbranchname");
                    DropDownList ddlServicingBranch = (DropDownList)rowitem.Cells[3].FindControl("ddlServicingBranch");
                    ddlServicingBranch.SelectedItem.Text = lblbranchname.Text;
                    ddlServicingBranch.Enabled = false;
                }
            }

    }

    protected void radio_Other_CheckedChanged(object sender, EventArgs e)
    {
        RadioButton rd2 = (RadioButton)sender;
        GridViewRow gvrow = (GridViewRow)rd2.NamingContainer;
        foreach (GridViewRow rowitem in GVBranchDetails.Rows)
        {
            CheckBox chkSelect = (CheckBox)rowitem.Cells[3].FindControl("ChkBoxSingle");
            RadioButton radio_Other = (RadioButton)rowitem.Cells[3].FindControl("radio_Other");

            if (chkSelect.Checked == true && radio_Other.Checked == true)
            {
                DropDownList ddlServicingBranch = (DropDownList)rowitem.Cells[3].FindControl("ddlServicingBranch");
                ddlServicingBranch.Enabled = true;
            }
        }
    }


    protected void OnPageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GVBranchDetails.PageIndex = e.NewPageIndex;
        BindNotMappedData();//.DataBind();
    }

    protected void GVBranchDetails_Sorting(object sender, GridViewSortEventArgs e)
    {
        DataTable ds = new DataTable();
        DataTable dataTable = ViewState["dt"] as DataTable;

        if (dataTable != null)
        {
            DataView dataView = new DataView(dataTable);
            dataView.Sort = e.SortExpression + " " + ConvertSortDirection(e.SortDirection);
            GVBranchDetails.DataSource = dataView;
            GVBranchDetails.DataBind();
        }
    }

    private string ConvertSortDirection(SortDirection sortDirection)
    {
        string newSortDirection = String.Empty;
        switch (sortDirection)
        {
            case SortDirection.Ascending:
                newSortDirection = "ASC";
                break;
            case SortDirection.Descending:
                newSortDirection = "DESC";
                break;
        }

        return newSortDirection;
    }

    protected void btnSSave_click(object sender, EventArgs e)
    {
        string Type=null;
        int ServicingID=0; 
        Button btn = (Button)sender;
        GridViewRow gvr = (GridViewRow)btn.NamingContainer;

        Label lblbranchid = ((Label)gvr.Cells[0].FindControl("lblBranchID"));
        RadioButton chkRadioSelf = (RadioButton)gvr.Cells[0].FindControl("radio_Self");
        RadioButton chkRadioOther = (RadioButton)gvr.Cells[0].FindControl("radio_Other");
        string ddlServicingBranch = ((DropDownList)gvr.Cells[0].FindControl("ddlServicingBranch")).SelectedValue;

        if (chkRadioSelf.Checked == true)
        {
             Type = chkRadioSelf.Text;
             ServicingID = Convert.ToInt32(lblbranchid.Text);
        }
        else
        {
            if (ddlServicingBranch!="--Select--")
            {
                Type = chkRadioOther.Text;
                ServicingID = Convert.ToInt32(ddlServicingBranch);    
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please select New Branch');", true);
            }
            
        }

        int BranchID=Convert.ToInt32(lblbranchid.Text);
        var RadioType = Type;
        int SerBranchID=ServicingID;
        SqlConnection con = new SqlConnection(constr);
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("SP_InsertBranchServicingDetails", con);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            cmd.Parameters.Add("@BranchID", SqlDbType.Int).Value = BranchID;
            cmd.Parameters.Add("@Type", SqlDbType.VarChar).Value = RadioType;
            cmd.Parameters.Add("@ServicingBranchID", SqlDbType.Int).Value = SerBranchID;
            cmd.Parameters.Add("@addedby", SqlDbType.VarChar).Value = Session["userid"];
            cmd.ExecuteNonQuery();
            con.Close();
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('The Record has been Saved');", true);
            BindGridView();
            return;
        }
    }
         
    protected void btnaSave_Click(object sender, EventArgs e)
    {
         DataTable dt = new DataTable();
        
                dt.Columns.Add("BranchID", typeof(int));
                dt.Columns.Add("Type", typeof(string));
                dt.Columns.Add("ServicingBranchID", typeof(int));

                foreach (GridViewRow row in GVBranchDetails.Rows)
                {
                    CheckBox chkSelect = (CheckBox)row.FindControl("ChkBoxSingle");
                    RadioButton chkSelf = ((RadioButton)row.FindControl("radio_Self"));
                    RadioButton chkOther = ((RadioButton)row.FindControl("radio_Other"));

                    string BranchID = ((Label)row.FindControl("lblBranchID")).Text;
                    string TypeSelf = ((RadioButton)row.FindControl("radio_Self")).Text;
                    string TypeOther = ((RadioButton)row.FindControl("radio_Other")).Text;
                    string ServicingBranchID = ((DropDownList)row.FindControl("ddlServicingBranch")).SelectedValue;

                    if (chkSelect.Checked==true)
                    {
                        if (chkOther.Checked == true || chkSelf.Checked == true)
                        {
                            DataRow newrow = dt.NewRow();
                            newrow["BranchID"] = BranchID;

                            if (TypeSelf == "Self " && chkSelf.Checked == true)
                            {
                                newrow["Type"] = TypeSelf;
                                newrow["ServicingBranchID"] = BranchID;
                            }
                            else if (TypeOther == "Other Branch" && chkOther.Checked == true)
                            {
                                if (ServicingBranchID != "0" && chkOther.Checked == true)
                                {
                                    newrow["Type"] = TypeOther;
                                    newrow["ServicingBranchID"] = ServicingBranchID;
                                }

                            }
                            dt.Rows.Add(newrow);
                        }

                        }                       
                    
                    //else
                    //{
                    //    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please select New Branch');", true);
                    //}
                }

        if (dt.Rows.Count > 0)
        {
            SqlConnection con = new SqlConnection(constr);
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SP_InsertAllBranchDetails", con);
                cmd.CommandType = CommandType.StoredProcedure;
                //SqlDataAdapter da = new SqlDataAdapter(cmd);
                cmd.Parameters.AddWithValue("@dtDetails", dt);
                cmd.Parameters.AddWithValue("@UserID", Session["userid"]);
                cmd.ExecuteNonQuery();
                con.Close();
                BindGridView();
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('The Record has been Saved');", true);
      }
    }
    protected void btnaBack_Click(object sender, EventArgs e)
    {
        Response.Redirect("Branch_Details.aspx");
    }
}
    

    