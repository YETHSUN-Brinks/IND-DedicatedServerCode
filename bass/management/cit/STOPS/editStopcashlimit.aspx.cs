using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;

public partial class management_cit_STOPS_EeditStopcashlimit : System.Web.UI.Page
{
    int stopcashid = 0;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            stopcashid = Convert.ToInt32(Request.QueryString["stopcashlimitid"]);

            hfstopcashlimitid.Value = stopcashid.ToString();

            if (stopcashid > 0)
            {
                SetData();
                btnSubmit.Text = "Update";
            }
        }
    }

    private void SetData()
    {
        try
        {
            SqlConnection con = new SqlConnection(Convert.ToString(ConfigurationManager.AppSettings["connectionString"]));

            if (con.State == ConnectionState.Closed) con.Open();

            DataTable dtnew = new DataTable();
            DataSet dsnew = new DataSet();
            SqlCommand cmdnew = new SqlCommand("Sp_fillStopcashlimit", con);
            cmdnew.CommandType = CommandType.StoredProcedure;
            cmdnew.CommandTimeout = 999999;
            cmdnew.Parameters.Add("@stopcashlimitid", stopcashid);
            var rdrnew = cmdnew.ExecuteReader();

            dtnew.Load(rdrnew);
            dsnew.Tables.Add(dtnew);

            txtstop.Text = dsnew.Tables[0].Rows[0]["stopname"].ToString();
            txtcashlimit.Text = dsnew.Tables[0].Rows[0]["CashLimit"].ToString();
            txtfromdate.Text = dsnew.Tables[0].Rows[0]["Fromdate"].ToString();
            txtremarks.Text = dsnew.Tables[0].Rows[0]["Remarks"].ToString();
        }
        catch (Exception ex)
        { }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (hfstopcashlimitid.Value == "0")
        {
            bool result = validatedetail(txtstop.Text, txtcashlimit.Text, txtfromdate.Text);

            if (result == true)
            {
                AddStopcashDetail(Convert.ToInt32(hfstopcashlimitid.Value), txtstop.Text, txtcashlimit.Text, txtfromdate.Text, txtremarks.Text);
            }
        }
        else if (hfstopcashlimitid.Value != "")
        {
            AddStopcashDetail(Convert.ToInt32(hfstopcashlimitid.Value), txtstop.Text, txtcashlimit.Text, txtfromdate.Text, txtremarks.Text);
        }
    }

    private void AddStopcashDetail(int stopcashid, string stopname, string cashlimit, string fromdate, string remarks)
    {
        string constr1 = ConfigurationManager.AppSettings["connectionString"];
        SqlConnection con1 = new SqlConnection(constr1);

        int userid = Convert.ToInt32(Session["userid"]);

        SqlCommand cmd1 = new SqlCommand("SP_InsertUpdateStopCashlimit", con1);

        cmd1.CommandType = CommandType.StoredProcedure;
        cmd1.CommandTimeout = 999999;
        cmd1.Parameters.AddWithValue("@stopcashlimitid", stopcashid);
        cmd1.Parameters.AddWithValue("@stopname", stopname);
        cmd1.Parameters.AddWithValue("@fromdate", fromdate);
        cmd1.Parameters.AddWithValue("@cashlimit", cashlimit);
        cmd1.Parameters.AddWithValue("@remarks", remarks);
        cmd1.Parameters.AddWithValue("@addedby", userid);

        con1.Open();
        int retvalue = cmd1.ExecuteNonQuery();

        if (retvalue > 0)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Save Successfully.');", true);
        }
        con1.Close();
        Clearfield();

        Response.Redirect("AddStopCashlimit.aspx");
    }

    private void Clearfield()
    {
        hfstopcashlimitid.Value = "";
        txtstop.Text = "";
        txtcashlimit.Text = "";
        txtfromdate.Text = "";
        txtremarks.Text = "";
        btnSubmit.Text = "Submit";
    }

    private bool validatedetail(string Stopname, string Cashlimit, string fromdate)
    {
        bool result = false;
        string status = "";
        string message = "";
        SqlConnection con = new SqlConnection(Convert.ToString(ConfigurationManager.AppSettings["connectionString"]));

        if (con.State == ConnectionState.Closed) con.Open();

        DataTable dtnew = new DataTable();
        DataSet dsnew = new DataSet();
        SqlCommand cmdnew = new SqlCommand("Sp_Validatestopcashlimitform", con);
        cmdnew.CommandType = CommandType.StoredProcedure;
        cmdnew.CommandTimeout = 999999;
        cmdnew.Parameters.Add("@Stopname", Stopname);
        cmdnew.Parameters.Add("@Cashlimit", Cashlimit);
        cmdnew.Parameters.Add("@fromdate", fromdate);
        var rdrnew = cmdnew.ExecuteReader();

        dtnew.Load(rdrnew);
        dsnew.Tables.Add(dtnew);

        try
        {
            status = dsnew.Tables[0].Rows[0]["status"].ToString();
        }
        catch { }

        message = dsnew.Tables[0].Rows[0]["message"].ToString();

        if (status == "1")
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('" + message + "');", true);
        }
        else if (status == "2")
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('" + message + "');", true);
        }
        else if (status == "3")
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('" + message + "');", true);
        }
        else if (status == "4")
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('" + message + "');", true);
        }
        else if (status == "0" || status == "")
        {
            result = true;
        }

        return result;
    }

    protected void btncancle_Click(object sender, EventArgs e)
    {
        Response.Redirect("AddStopCashlimit.aspx");
    }
}