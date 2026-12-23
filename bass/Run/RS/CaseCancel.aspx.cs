using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

public partial class Run_RS_CaseCancel : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindStatus();
            int CaseId = Convert.ToInt32(Request.QueryString["CaseId"]);
            String Query = string.Format("V_CancelBGVSCase {0}", CaseId);
            DataTable Dt = GetData(Query);
            if (Dt.Rows.Count > 0)
            {
                lblbranch.Text = Dt.Rows[0]["branchname"].ToString();
                lbldate.Text = Dt.Rows[0]["addedon"].ToString();
                lblrunno.Text = Dt.Rows[0]["runno"].ToString();
                lblatmid.Text = Dt.Rows[0]["Caseid"].ToString();
            }
            

        }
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

    public void BindStatus()
    {
        String Query = "Select statusid,statusname from ebass.dbo.T_Status where statusid in(18)";
        DataTable dt = GetData(Query);
        ddloprresult.DataSource = dt;
        ddloprresult.DataTextField = "statusname";
        ddloprresult.DataValueField = "statusid";
        ddloprresult.DataBind();

        ddloprresult.Items.Insert(0, new ListItem("--Selects--", "0"));
    }

    public void lbSave_Click(object sender, EventArgs e)
    {
        try
        {
            if (ddloprresult.SelectedValue!="0")
            {
                string Statusid = ddloprresult.SelectedValue;
                int Caseid = Convert.ToInt32(Request.QueryString["CaseId"]);

                string Query = string.Format("Sp_CancelCaseBGVS {0},{1}", Caseid, Statusid);
                  string constr = System.Configuration.ConfigurationManager.AppSettings["connectionString"];
                  SqlConnection con = new SqlConnection(constr);
                  con.Open();
                  SqlCommand cmd = new SqlCommand(Query, con);
                  cmd.Parameters.AddWithValue("@Caseid", Caseid);
                  cmd.Parameters.AddWithValue("@statuis", Statusid);

                int count =  cmd.ExecuteNonQuery();
		if (count > 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('Record Save Successfully');", true);

                }
                    
            }
        }

        catch (Exception ex)
        {
            ex.ToString();
        }
    }
}