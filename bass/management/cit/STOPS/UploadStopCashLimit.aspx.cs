using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.OleDb;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;

public partial class management_cit_STOPS_UploadStopCashLimit : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void btnUpload_Click(object sender, EventArgs e)
    {
        Session["File"] = null;
        bool IsColoumValid = true;
        bool isEmpty = true;
        grvExcelData.Visible = false;

        try
        {
            if ((txtFilePath.HasFile))
            {
                OleDbConnection conn = new OleDbConnection();
                OleDbCommand cmd = new OleDbCommand();
                OleDbDataAdapter da = new OleDbDataAdapter();
                DataSet ds = new DataSet();
                string query = null;
                string connString = "";

                string path = "\\\\10.195.20.166\\ExcelUploadStopCashLimit\\";

                string actualfilename = txtFilePath.FileName.Split('.')[0] + '_' + DateTime.Now.ToString("ddMMyyyyHHmmss");
                string strFileName = "StopCashLimitUpload_" + DateTime.Now.ToString("ddMMyyyy_HHmmss");
                string strFileType = System.IO.Path.GetExtension(txtFilePath.FileName).ToString().ToLower();
                Session["File"] = strFileName + strFileType + "~" + txtFilePath.FileName;

                //string filepath = "~/ExcelUploadStopCashLimit/" + strFileName + strFileType;

                string filepath = path + strFileName + strFileType;

                if (strFileType == ".xls" || strFileType == ".xlsx")
                {

                    Lblmsg.Visible = false;

                    txtFilePath.SaveAs(path + strFileName + strFileType);

                    // txtFilePath.SaveAs(Server.MapPath(path + strFileName + strFileType));

                    if (strFileType.Trim() == ".xlsx" || strFileType.Trim() == ".xls")
                    {
                        //connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + (Server.MapPath("~/ExcelUploadStopCashLimit/" + strFileName + strFileType)) + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=2\"";

                        connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + (path + strFileName + strFileType) + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=2\"";
                    }

                    query = "SELECT  * FROM [Sheet1$]";
                    DataTable exDT = new DataTable();
                    OleDbDataAdapter exDA = new OleDbDataAdapter(query, connString);
                    exDA.Fill(exDT);

                    //Create the connection object
                    conn = new OleDbConnection(connString);

                    //Open connection
                    if (conn.State == ConnectionState.Closed) conn.Open();

                    //Create the command object
                    cmd = new OleDbCommand(query, conn);
                    da = new OleDbDataAdapter(cmd);
                    ds = new DataSet();
                    da.Fill(ds);
                    conn.Close();

                    DataTable dt = ds.Tables[0];

                    // to check column sequence
                    for (int i = 0; i <= dt.Columns.Count - 1; i++)
                    {

                        if (i == 0 && dt.Columns[i].ColumnName.ToString().ToUpper() != "STOPNAME")
                        {
                            IsColoumValid = false;
                            Lblmsg.Text = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Stopname'.";
                            Lblmsg.Visible = true;
                            Lblmsg.ForeColor = System.Drawing.Color.Red;
                            return;
                        }
                        else if (i == 1 && dt.Columns[i].ColumnName.ToString().ToUpper() != "CASHLIMIT")
                        {
                            IsColoumValid = false;
                            Lblmsg.Text = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Cashlimit'.";
                            Lblmsg.Visible = true;
                            Lblmsg.ForeColor = System.Drawing.Color.Red;
                            return;

                        }
                        else if (i == 2 && dt.Columns[i].ColumnName.ToString().ToUpper() != "EFFECTIVEFROM")
                        {
                            IsColoumValid = false;
                            Lblmsg.Text = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'EffectiveFrom'.";
                            Lblmsg.Visible = true;
                            Lblmsg.ForeColor = System.Drawing.Color.Red;
                            return;

                        }
                        else if (i == 3 && dt.Columns[i].ColumnName.ToString().ToUpper() != "REMARKS")
                        {
                            IsColoumValid = false;
                            Lblmsg.Text = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Remarks'.";
                            Lblmsg.Visible = true;
                            Lblmsg.ForeColor = System.Drawing.Color.Red;
                            return;
                        }
                    }

                    if (dt.Columns.Count < 4)
                    {
                        //Check for atleast 7 columns in excel
                        IsColoumValid = false;
                        Lblmsg.Visible = true;
                        Lblmsg.Text = "Uploaded Excel File is not in proper format.";
                        Lblmsg.ForeColor = System.Drawing.Color.Red;
                        grvExcelData.Height = 10;
                        return;
                    }

                    else if (IsColoumValid == true)
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            isEmpty = true;
                            for (int j = 0; j < dt.Columns.Count; j++)
                            {
                                //Checks for the Empty row.
                                if (string.IsNullOrEmpty(dt.Rows[i][j].ToString()) == false)
                                {
                                    isEmpty = false;
                                }
                            }
                            if (isEmpty == true)
                            {
                                //removes the empty row.
                                dt.Rows.RemoveAt(i);
                                i--;
                            }
                        }

                        DataSet dsvalidate = new DataSet();
                        string constr = ConfigurationManager.AppSettings["connectionString"];
                        using (SqlConnection con = new SqlConnection(constr))
                        {
                            int userid = Convert.ToInt32(Session["userid"]);
                            SqlDataAdapter sda = new SqlDataAdapter("ValidateUploadFile", con);

                            sda.SelectCommand.CommandType = CommandType.StoredProcedure;
                            sda.SelectCommand.Parameters.AddWithValue("@datatable", dt);
                            sda.SelectCommand.Parameters.AddWithValue("@Filename", actualfilename);
                            sda.SelectCommand.Parameters.AddWithValue("@userid", userid);
                            sda.SelectCommand.Parameters.AddWithValue("@filepath", filepath);
                            sda.Fill(dsvalidate);

                            var NoProblematicDataRows = dsvalidate.Tables[0].Select("Problem='No Problem'");
                            var NoProblematicDataTable = new System.Data.DataTable();

                            if (NoProblematicDataRows.Length != 0)
                                NoProblematicDataTable = NoProblematicDataRows.CopyToDataTable();

                            Session.Add("FinalData", NoProblematicDataTable);

                            var ProblematicDataRows = dsvalidate.Tables[0].Select("Problem<>'No Problem'");
                            var ProblematicDataTable = new System.Data.DataTable();

                            if (ProblematicDataRows.Length != 0)
                                ProblematicDataTable = ProblematicDataRows.CopyToDataTable();


                            grvExcelData.Visible = true;
                            grvExcelData.DataSource = dsvalidate;
                            grvExcelData.DataBind();

                            LblTotalRecord.Visible = true;
                            LblTotalRecord.Text = "Total Records : " + dsvalidate.Tables[0].Rows.Count;
                            LblTotalRecord.ForeColor = System.Drawing.Color.Green;

                            LblNonProblematicRecord.Visible = true;
                            LblNonProblematicRecord.Text = "Successful Records : " + NoProblematicDataTable.Rows.Count;
                            LblNonProblematicRecord.ForeColor = System.Drawing.Color.Green;

                            // show problematic Record on gridview...
                            if (ProblematicDataTable.Rows.Count > 0)
                            {
                                LblproblematicRecord.Visible = true;
                                LblproblematicRecord.Text = "Fail Records : " + ProblematicDataTable.Rows.Count;
                                LblproblematicRecord.ForeColor = System.Drawing.Color.Red;
                            }
                            else
                            {
                                LblproblematicRecord.Visible = false;
                            }

                            //Save the noproblematicdata in db...
                            if (NoProblematicDataTable.Rows.Count > 0)
                            {
                                //BtnSubmit.Enabled = true;

                                NoProblematicDataTable.Columns.Remove("Problem");
                                NoProblematicDataTable.Columns.Remove("Batchid");

                                string constr1 = ConfigurationManager.AppSettings["connectionString"];
                                SqlConnection con1 = new SqlConnection(constr1);

                                SqlCommand cmd1 = new SqlCommand("SP_InsertStopCashlimit", con1);

                                cmd1.CommandType = CommandType.StoredProcedure;
                                cmd1.CommandTimeout = 999999;
                                cmd1.Parameters.AddWithValue("@datatable", NoProblematicDataTable);
                                cmd1.Parameters.AddWithValue("@addedby", userid);

                                con1.Open();
                                int retvalue = cmd1.ExecuteNonQuery();

                                if (retvalue > 0)
                                {
                                    if (ProblematicDataTable.Rows.Count > 0)
                                    {
                                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Non Problematic records save successfully.');", true);
                                    }
                                    else
                                    {
                                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('All records save successfully.');", true);

                                        Session["FinalData"] = null;
                                        BtnSubmit.Enabled = false;
                                        grvExcelData.DataSource = null;
                                        grvExcelData.DataBind();
                                        grvExcelData.Visible = false;
                                        Lblmsg.Text = "";
                                        LblNonProblematicRecord.Text = "";
                                        LblproblematicRecord.Text = "";
                                        LblTotalRecord.Text = "";

                                        Response.Redirect("AddStopCashlimit.aspx");
                                    }
                                }

                                con1.Close();

                                //Session["FinalData"] = null;
                                //BtnSubmit.Enabled = false;
                                //grvExcelData.DataSource = null;
                                //grvExcelData.DataBind();
                                //grvExcelData.Visible = false;
                                //Lblmsg.Text = "";
                                //LblNonProblematicRecord.Text = "";
                                //LblproblematicRecord.Text = "";
                                //LblTotalRecord.Text = "";

                                // Response.Redirect("AddStopCashlimit.aspx"); 
                            }
                        }
                    }
                }
                else
                {
                    Lblmsg.Text = "Only excel files allowed";
                    Lblmsg.ForeColor = System.Drawing.Color.Red;
                    Lblmsg.Visible = true;
                    return;
                }
            }
            else
            {
                Lblmsg.Text = "Please select the file.";
                Lblmsg.ForeColor = System.Drawing.Color.Red;
                Lblmsg.Visible = true;
                return;
            }


        }
        catch (Exception Ex)
        {
            Lblmsg.Text = Ex.Message + "\n Please contact your administrator."; ;
            Lblmsg.ForeColor = System.Drawing.Color.Red;
            Lblmsg.Visible = true;
            grvExcelData.Height = 10;
        }
        btnUpload.Enabled = true;
    }

    protected void lbdownloadformat_Click(object sender, EventArgs e)
    {

    }

    protected void BtnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            if (Session["FinalData"] != null)
            {
                int userid = Convert.ToInt32(Session["userid"]);
                DataTable FinalData = Session["FinalData"] as DataTable;

                FinalData.Columns.Remove("Problem");
                FinalData.Columns.Remove("Batchid");

                string constr1 = ConfigurationManager.AppSettings["connectionString"];
                SqlConnection con1 = new SqlConnection(constr1);

                SqlCommand cmd1 = new SqlCommand("SP_InsertStopCashlimit", con1);

                cmd1.CommandType = CommandType.StoredProcedure;
                cmd1.CommandTimeout = 999999;
                cmd1.Parameters.AddWithValue("@datatable", FinalData);
                cmd1.Parameters.AddWithValue("@addedby", userid);

                con1.Open();
                int retvalue = cmd1.ExecuteNonQuery();

                if (retvalue > 0)
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Save Successfully.');", true);
                }

                con1.Close();

                Session["FinalData"] = null;
                BtnSubmit.Enabled = false;
                grvExcelData.DataSource = null;
                grvExcelData.DataBind();
                grvExcelData.Visible = false;
                Lblmsg.Text = "";
                LblNonProblematicRecord.Text = "";
                LblproblematicRecord.Text = "";
                LblTotalRecord.Text = "";

                Response.Redirect("AddStopCashlimit.aspx");

            }
        }
        catch (Exception Ex)
        {
            Lblmsg.Text = Ex.Message + "\n Please contact your administrator."; ;
            Lblmsg.ForeColor = System.Drawing.Color.Red;
            Lblmsg.Visible = true;
            grvExcelData.Height = 10;
        }
    }
}