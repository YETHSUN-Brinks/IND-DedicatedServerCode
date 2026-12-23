using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Configuration;
using System.Data.SqlClient;
using System.Globalization;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;

public partial class CashLimitModification_LimitModification : System.Web.UI.Page
{
    SqlHelper objhelper = new SqlHelper();
    //OleDbConnection Econ;
    //SqlConnection con;
    DataTable dt = new DataTable();

    string constr, Query, Query2, sqlconn;
    int userid = 0;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            Checksession();
            Bindbranch();
            divbulk.Visible = false;
            divbulckcancel.Visible = false;
            //BindChequeGrid();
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
    static String ISO_Date()
    {
        return DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss");
    }
    protected void btnUploadExcel_Click(object sender, EventArgs e)
    {
        //System.Threading.Thread.Sleep(8000);

        bool IsColoumValid = true;
        bool isEmpty = true;

        if ((FileUploadExcel.HasFile))
        {
            OleDbConnection conn = new OleDbConnection();
            OleDbCommand cmd = new OleDbCommand();
            OleDbDataAdapter da = new OleDbDataAdapter();
            DataSet ds = new DataSet();
            string query = null;
            string connString = "";

            //string filepath = Path.GetFullPath(FileUploadExcel.PostedFile.FileName);
            string excelfilename = Path.GetFileName(FileUploadExcel.PostedFile.FileName);
            //lblfilename.Visible = true;
            //lblfilename.Text = excelfilename;
            if (!string.IsNullOrEmpty(excelfilename))
            {
                if (excelfilename == "Book1.xlsx" || excelfilename == "Book1.xls")
                {
                    lblmsgb.Text = "";
                    string extension = Path.GetExtension(FileUploadExcel.PostedFile.FileName).ToString().ToLower();
                    if (!string.IsNullOrEmpty(extension))
                    {

                        if (extension == ".xls" || extension == ".xlsx")
                        {
                            lblmsgb.Text = "";

                            //String folder = Path.GetDirectoryName(filePath);
                            String fileName = Path.GetFileNameWithoutExtension(FileUploadExcel.PostedFile.FileName);
                            //String extension = Path.GetExtension(fileName);

                            //String newName = folder + "\\" + fileName + "_" + ISO_Date() + extension;
                            //info.MoveTo(newName);

                            //string excelPath = filepath;
                           // string excelPath = string.Concat(Server.MapPath("~/UploadExcelFormat/" + excelfilename));
                            string excelPath = string.Concat(Server.MapPath("~/UploadExcelFormat/" + fileName+ "_" + ISO_Date()+ extension ));
                            //FileUploadExcel.PostedFile.SaveAs(excelPath);
                            if (!string.IsNullOrEmpty(excelPath))
                            {
                                //if (File.Exists(excelPath))
                                //{
                                //    File.Delete(excelPath);
                                //}
                                FileUploadExcel.SaveAs(excelPath);                               
                                var workbook = new XLWorkbook(excelPath);
                                var ws1 = workbook.Worksheet(1);
                                string sheetname = ws1.Name.ToString();
                                if (!string.IsNullOrEmpty(sheetname))
                                {
                                    if (sheetname == "Sheet1")
                                    {
                                        if (extension.Trim() == ".xlsx" || extension.Trim() == ".xls")
                                        {
                                            //connString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + excelPath + ";Extended Properties=\"Excel 8.0;HDR=YES;IMEX=1;\"";
                                            connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + excelPath + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=2\"";
                                            // connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + excelPath + ";Extended Properties=Excel 12.0;";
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

                                        //  ds = new DataSet();
                                        dt = ds.Tables[0];

                                        // to check column sequence
                                        for (int i = 0; i <= dt.Columns.Count - 1; i++)
                                        {

                                            if (i == 0 && dt.Columns[i].ColumnName.ToString() != "StopName")
                                            {
                                                IsColoumValid = false;
                                                lblmsgb.Text = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Stop ID'.";
                                                lblmsgb.Visible = true;
                                                lblmsgb.ForeColor = System.Drawing.Color.Red;
                                                return;
                                            }
                                            else if (i == 1 && dt.Columns[i].ColumnName.ToString().Trim() != "New Cash Limit")
                                            {
                                                IsColoumValid = false;
                                                lblmsgb.Text = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'New Cash Limit'.";
                                                lblmsgb.Visible = true;
                                                lblmsgb.ForeColor = System.Drawing.Color.Red;
                                                return;

                                            }
                                            else if (i == 2 && dt.Columns[i].ColumnName.ToString().Trim() != "Effective Date From")
                                            {
                                                IsColoumValid = false;
                                                lblmsgb.Text = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Effective Date From'.";
                                                lblmsgb.Visible = true;
                                                lblmsgb.ForeColor = System.Drawing.Color.Red;
                                                return;

                                            }


                                        }


                                        if (dt.Columns.Count != 3)
                                        {
                                            //Check for atleast 14 columns in excel
                                            IsColoumValid = false;
                                            lblmsgb.Visible = true;
                                            lblmsgb.Text = "Uploaded Excel File is not in proper format.";
                                            lblmsgb.ForeColor = System.Drawing.Color.Red;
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
                                            foreach (DataRow row in dt.Rows)
                                            {

                                                if (row["Effective Date From"] != DBNull.Value)
                                                {
                                                    //DateTime dtlogout = DateTime.Parse(row["Effective Date From"].ToString());
                                                    string date = row["Effective Date From"].ToString();
                                                    string finaldate = date;
                                                    string format = "dd-MM-yyyy";
                                                    DateTime dt1 = DateTime.Now;
                                                    dt1.ToShortDateString();
                                                    var isValidFormat = DateTime.TryParseExact(finaldate, format, null, DateTimeStyles.None, out dt1);

                                                    if (isValidFormat == false)
                                                    {
                                                        lblmsgb.Text = "Date format should be dd-mm-yyyy Please check Upload File.";
                                                        lblmsgb.Visible = true;
                                                        return;
                                                    }

                                                }

                                            }

                                            int totaluploadcount = dt.Rows.Count;

                                            DataSet dsvalidate = new DataSet();
                                            string constr = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;
                                            //string constr = ConfigurationManager.ConnectionStrings["connectionStringUAT"].ConnectionString;
                                            using (SqlConnection con = new SqlConnection(constr))
                                            {
                                                userid = Convert.ToInt32(Session["userid"]);

                                                SqlDataAdapter sda = new SqlDataAdapter("Sp_UpdateCashLimit", con);

                                                sda.SelectCommand.CommandType = CommandType.StoredProcedure;
                                                sda.SelectCommand.Parameters.AddWithValue("@datatable", dt);
                                                sda.SelectCommand.Parameters.AddWithValue("@userid", userid);
                                                sda.Fill(dsvalidate);

                                                // show problematic Record on gridview...
                                                if (dsvalidate.Tables.Count > 1)
                                                {
                                                    if (dsvalidate.Tables[1].Rows.Count > 0)
                                                    {
                                                        grvExcelData.Visible = false;
                                                        grvExcelDatab.Visible = true;
                                                        grvExcelDatab.DataSource = dsvalidate.Tables[1];
                                                        grvExcelDatab.DataBind();
                                                        lblmsgb.Visible = true;
                                                        //lblUploadCountb.Visible = true;
                                                        //lblUploadCountb.Text = "Total Data Upload Count: " + totaluploadcount;
                                                        //int problmaticcount = dsvalidate.Tables[0].Rows.Count;//dsvalidate.Tables.Count;
                                                        lbltotalcountb.Visible = true;
                                                        lbltotalcountb.Text = "Total Problmatic Count: " + grvExcelDatab.Rows.Count.ToString(); 
                                                        lblmsgb.Text = dsvalidate.Tables[0].Rows[0]["Message"].ToString();
                                                    }
                                                    else
                                                    {
                                                        lblmsgb.Visible = true;
                                                        lblmsgb.Text = dsvalidate.Tables[0].Rows[0]["Message"].ToString();
                                                    }

                                                }
                                                else
                                                {
                                                    lblmsgb.Text = dsvalidate.Tables[0].Rows[0]["Message"].ToString();
                                                    lbltotalcountb.Visible = false;
                                                    lblUploadCountb.Visible = false;
                                                }

                                            }
                                        }
                                    }
                                    else
                                    {
                                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Sheetname Is Not Valid.Please Download Upload format from System.');", true);
                                    }
                                }
                            }
                        }
                        else
                        {
                            lblmsgb.Text = "Only excel files allowed";
                            lblmsgb.ForeColor = System.Drawing.Color.Red;
                            lblmsgb.Visible = true;
                            return;
                        }
                    }
                }
                else
                {
                    lblmsgb.Text = "excel file name is incorrect";
                }
            }

        }
        else
        {
            lblmsgb.Text = "Please Select File.";
        }
    }
    protected void RdoStopwise_CheckedChanged(object sender, EventArgs e)
    {
        if (RdoStopwise.Checked == true)
        {
            divstopwise.Visible = true;
            divcancel.Visible = true;
            divsave.Visible = true;
            divbulk.Visible = false;
            divgrdstop.Visible = true;
            divgrdbulck.Visible = false;
            Lblmsg.Visible = true;
            Lbltotalcount.Visible = true;
            lblUploadCount.Visible = true;
            lblmsgb.Visible = false;
            lbltotalcountb.Visible = false;
            lblUploadCountb.Visible = false;
            divbulckcancel.Visible = false;
        }

    }
    protected void RdoBulk_CheckedChanged(object sender, EventArgs e)
    {
        divbulk.Visible = true;
        divgrdstop.Visible = false;
        divgrdbulck.Visible = true;
        divstopwise.Visible = false;
        divcancel.Visible = true;
        divsave.Visible = false;
        Lblmsg.Visible = false;
        Lbltotalcount.Visible = false;
        lblUploadCount.Visible = false;
        lblmsgb.Visible = true;
        lbltotalcountb.Visible = true;
        lblUploadCountb.Visible = true;
        divbulckcancel.Visible = true;
        divcancel.Visible = false;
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
    protected void ddlCustomerName_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            // SqlParameter[] p = new SqlParameter[3];
            // p[0] = new SqlParameter("@branchid", ddlBranchName.SelectedValue);
            // p[1] = new SqlParameter("@billtocustomerid", ddlBilltocustomer.SelectedValue);
            // p[2] = new SqlParameter("@customerid", ddlCustomerName.SelectedValue);

            // DataSet ds = objhelper.ExecuteDataSet("SP_BindRoute", p);
            // if (ds.Tables[0].Rows.Count > 0)
            // {
                // ddlRoute.DataSource = ds;
                // ddlRoute.DataTextField = "routeno";
                // ddlRoute.DataValueField = "routeid";
                // ddlRoute.DataBind();
            // }
			//updated on 23 Aug 2024 by priyanka
			 SqlParameter[] p = new SqlParameter[4];
            p[0] = new SqlParameter("@branchid", ddlBranchName.SelectedValue);
            p[1] = new SqlParameter("@billtocustomerid", ddlBilltocustomer.SelectedValue);
            p[2] = new SqlParameter("@customerid", ddlCustomerName.SelectedValue);
            p[3] = new SqlParameter("@routeid", ddlRoute.SelectedValue);

            DataSet ds = objhelper.ExecuteDataSet("SP_BindStop", p);
            if (ds.Tables[0].Rows.Count > 0)
            {
                ddlStop.DataSource = ds;
                ddlStop.DataTextField = "stopname";
                ddlStop.DataValueField = "stopid";
                ddlStop.DataBind();
            }


        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    protected void ddlRoute_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            SqlParameter[] p = new SqlParameter[4];
            p[0] = new SqlParameter("@branchid", ddlBranchName.SelectedValue);
            p[1] = new SqlParameter("@billtocustomerid", ddlBilltocustomer.SelectedValue);
            p[2] = new SqlParameter("@customerid", ddlCustomerName.SelectedValue);
            p[3] = new SqlParameter("@routeid", ddlRoute.SelectedValue);

            DataSet ds = objhelper.ExecuteDataSet("SP_BindStop", p);
            if (ds.Tables[0].Rows.Count > 0)
            {
                ddlStop.DataSource = ds;
                ddlStop.DataTextField = "stopname";
                ddlStop.DataValueField = "stopid";
                ddlStop.DataBind();
            }


        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    protected void ddlStop_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            SqlParameter[] p = new SqlParameter[5];
            p[0] = new SqlParameter("@branchid", ddlBranchName.SelectedValue);
            p[1] = new SqlParameter("@billtocustomerid", ddlBilltocustomer.SelectedValue);
            p[2] = new SqlParameter("@Customerid", ddlCustomerName.SelectedValue);
            p[3] = new SqlParameter("@routeid", ddlRoute.SelectedValue);
            p[4] = new SqlParameter("@stopid", ddlStop.SelectedValue);


            DataTable dt = objhelper.ExecuteDatatable("SP_BindlimitonStop", p);
            if (dt != null && dt.Rows.Count > 0)
            {
                txtcurrentlimit.Text = dt.Rows[0]["CashLimit"].ToString();
            }

        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    protected void btnsave_Click(object sender, EventArgs e)
    {

        if (ddlStop.SelectedIndex != 0 && txtnewlimit.Text != "" && txteffectivedate.Text != "")
        {

            DataTable dTable = new DataTable();
            dTable.Columns.Add("StopName");
            dTable.Columns.Add("CashLimit");
            dTable.Columns.Add("FromDate");

            DataRow dr = dTable.NewRow();
            dTable.Rows.Add(dr);
            //if (ddlStop.SelectedItem.Text != "" && txtnewlimit.Text != "" && txteffectivedate.Text != "")
            //{
            dr[0] = ddlStop.SelectedItem.Text;
            dr[1] = txtnewlimit.Text;
            dr[2] = txteffectivedate.Text;
            //}
            //else
            //{
            //    ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('Data Should not be Empty !!');", true);
            //    Lblmsg.Visible = false;

            //}
            DataTable dtvalue = new DataTable();

            dtvalue = dr.Table;

            if (dtvalue != null && dtvalue.Rows.Count > 0)
            {
                //int totaluploadcount = dtvalue.Rows.Count;

                DataSet dsvalidate = new DataSet();
                string constr = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;
                //string constr = ConfigurationManager.ConnectionStrings["connectionStringUAT"].ConnectionString;
                using (SqlConnection con = new SqlConnection(constr))
                {
                    userid = Convert.ToInt32(Session["userid"]);

                    SqlDataAdapter sda = new SqlDataAdapter("Sp_UpdateCashLimit", con);

                    sda.SelectCommand.CommandType = CommandType.StoredProcedure;
                    sda.SelectCommand.Parameters.AddWithValue("@datatable", dtvalue);
                    sda.SelectCommand.Parameters.AddWithValue("@userid", userid);
                    sda.Fill(dsvalidate);

                    // show problematic Record on gridview...
                    if (dsvalidate.Tables.Count > 1)
                    {
                        if (dsvalidate.Tables[1].Rows.Count > 0)
                        {
                            grvExcelDatab.Visible = false;
                            grvExcelData.Visible = true;
                            grvExcelData.DataSource = dsvalidate.Tables[1];
                            grvExcelData.DataBind();
                            Lblmsg.Visible = true;
                            //lblUploadCount.Visible = true;
                            //lblUploadCount.Text = "Total Data Upload Count" + totaluploadcount;
                            //int problmaticcount = dsvalidate.Tables.Count;
                            Lbltotalcount.Visible = true;
                            Lbltotalcount.Text = "Total Problmatic Count " + grvExcelData.Rows.Count.ToString();
                            Lblmsg.Text = dsvalidate.Tables[0].Rows[0]["Message"].ToString();
                        }
                        else
                        {
                            Lblmsg.Visible = true;
                            Lblmsg.Text = dsvalidate.Tables[0].Rows[0]["Message"].ToString();
                        }

                    }
                    else
                    {
                        Lblmsg.Text = dsvalidate.Tables[0].Rows[0]["Message"].ToString();
                        Lbltotalcount.Visible = false;
                        lblUploadCount.Visible = false;
                    }
                }
            }
        }
        else
        {
            //Lblmsg.Visible = true;
            //Lblmsg.Text = "can not be blank";
        }
    }
    protected void btncancel_Click(object sender, EventArgs e)
    {
        grvExcelData.DataSource = null;
        grvExcelData.DataBind();
        ddlBranchName.SelectedIndex = -1;
        ddlBilltocustomer.SelectedIndex = -1;
        ddlCustomerName.SelectedIndex = -1;
        ddlRoute.SelectedIndex = -1;
        ddlStop.SelectedIndex = -1;
        txtcurrentlimit.Text = "";
        txtnewlimit.Text = "";
        txteffectivedate.Text = "";
        Lblmsg.Visible = false;
        Lblmsg.Text = "";
        lblUploadCount.Visible = false;
        lblUploadCount.Text = "";
        Lbltotalcount.Visible = false;
        Lbltotalcount.Text = "";

    }
    protected void btncancelbulck_Click(object sender, EventArgs e)
    {
        grvExcelDatab.DataSource = null;
        grvExcelDatab.DataBind();
        lblmsgb.Visible = false;
        lblmsgb.Text = "";
        lbltotalcountb.Visible = false;
        lbltotalcountb.Text = "";
        lblUploadCountb.Visible = false;
        lblUploadCountb.Text = "";
    }
    protected void ddlBilltocustomer_DataBound(object sender, EventArgs e)
    {
        ddlBilltocustomer.Items.Insert(0, new ListItem("--Select--", "0"));
    }
    protected void ddlCustomerName_DataBound(object sender, EventArgs e)
    {
        ddlCustomerName.Items.Insert(0, new ListItem("--Select--", "0"));
    }
    protected void ddlRoute_DataBound(object sender, EventArgs e)
    {
        ddlRoute.Items.Insert(0, new ListItem("--Select--", "0"));
    }
    protected void ddlStop_DataBound(object sender, EventArgs e)
    {
        ddlStop.Items.Insert(0, new ListItem("--Select--", "0"));
    }
    protected void lnkDownload_Click(object sender, EventArgs e)
    {
        //string excelPath = Server.MapPath("~/UploadExcelFile/") + Path.GetFileName(FileUploadExcel.PostedFile.FileName);
        Response.ContentType = "Application/xlsx";
        Response.AppendHeader("Content-Disposition", "attachment; filename=Book1.xlsx");
        Response.TransmitFile(Server.MapPath("~/UploadExcelFormat/Book1.xlsx"));
        Response.End();

    }
}