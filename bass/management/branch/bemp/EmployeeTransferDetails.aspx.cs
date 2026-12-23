using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class management_branch_bemp_EmployeeTransferDetails : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        int Editflg = Convert.ToInt32(Request.QueryString["flg"]);
        if(!IsPostBack)
        {
           if(Editflg ==5)
           {
               int Employeeid = Convert.ToInt32(Request.QueryString["id"]);
               lbltitle.Text = "You Can Transfer Employee to Another Branch";
               getemployeedetails(Employeeid);

           }

            
        }
    }

    public DataTable getemployeedetails(int Employeeid)
    {
     
        DataTable dt = new DataTable();
        try
        {
            string Queryemp = string.Format("Sp_GetEmployeeDetailsbyEmpid {0}", Employeeid);
            DataTable dtempdetails = GetData(Queryemp);

            if (dtempdetails.Rows.Count > 0)
            {
                lblname.Text = dtempdetails.Rows[0]["EmployeeName"].ToString();
                lblempcode.Text = dtempdetails.Rows[0]["employeecode"].ToString();
                lblcurrentbranch.Text = dtempdetails.Rows[0]["branchname"].ToString();
                int branchid = Convert.ToInt32(dtempdetails.Rows[0]["branchid"]);
                ViewState["branchid"] = branchid;
                BindBranch(branchid);

            }
        }
        catch(Exception ex)
        {

        }
        return dt;
    }
    public static DataTable GetData(string query)
    {
        //string constr = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;

        string constr = System.Configuration.ConfigurationManager.AppSettings["connectionString"];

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

    public DataTable BindBranch(int Branchid)
    {
        DataTable dt = new DataTable();
        try
        {
            String GetbranchidQuery = string.Format("Select * from V_Branch where branchid NOT IN ({0}) Order by branchname", Branchid);
            dt = GetData(GetbranchidQuery);
            if(dt.Rows.Count>0)
            {
                ddltransferto.DataSource = dt;                
                ddltransferto.DataBind();
                ddltransferto.Items.Insert(0,new ListItem("Select",""));
            }
        }
        catch(Exception ex)
        {

        }
        return dt;
    }

    protected void lbsubmit_ServerClick(object sender, EventArgs e)
    {
        try
        {
            if (ViewState["branchid"] != null || ViewState["branchid"] != "0")
            {

                int Employeeid = Convert.ToInt32(Request.QueryString["id"]);
                int Userid = Convert.ToInt32(Session["UserId"]);
                int currentbranchid = Convert.ToInt32(ViewState["branchid"]);
                string constr = System.Configuration.ConfigurationManager.AppSettings["connectionString"];
                SqlConnection con = new SqlConnection(constr);
                con.Open();
                SqlCommand cmd = new SqlCommand("Sp_transferemployeetootherbranch", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Employeeid", Employeeid);
                cmd.Parameters.AddWithValue("@Currentbranchid", currentbranchid);
                cmd.Parameters.AddWithValue("@transferbranchid", Convert.ToInt32(ddltransferto.SelectedItem.Value));
                cmd.Parameters.AddWithValue("@Userid", Userid);
                cmd.Parameters.AddWithValue("@Remarks", Txtremarks.Text);
                int count =cmd.ExecuteNonQuery();
                con.Close();
                if(count >0)
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Employee Transfer Sucessfully')", true);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('User details saved sucessfully');window.location ='branchemployees.aspx';", true);
                    
                }
                else
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Something went wrong')", true);
                }
               

            }

        }
        catch(Exception ex)
        {

        }

    }


}