using CDPStopEntry.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using Newtonsoft.Json.Linq;
using System.Globalization;
using DocumentFormat.OpenXml.Office.Word;
using DocumentFormat.OpenXml.Wordprocessing;
using DocumentFormat.OpenXml.Spreadsheet;
using System.IO;
using System.Web.UI.WebControls;
using CDPStopEntry.CDP_BAL;

namespace CDPStopEntry.CDP_DAL
{
    public class BurialDal
    {

        public List<FundingData> GetFundings(int billCust, DateTime fundingDate , string checkboxValue)
        {
            List<FundingData> fundingList = new List<FundingData>();

            string constr = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;




            try
            {
                using (SqlConnection con = new SqlConnection(constr))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand("uspGetBurialFundingData_Burial", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@billingcustomerid", billCust);
                        cmd.Parameters.AddWithValue("@fundingdate1", fundingDate);
                        cmd.Parameters.AddWithValue("@isLooseCash", checkboxValue);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                fundingList.Add(new FundingData()
                                {

                                    PickupDate = reader.GetDateTime(reader.GetOrdinal("pickupdate")),
                                    //billtocustomerid = reader.GetInt32(reader.GetOrdinal("billtocustomerid")),
                                    billtocustomer = reader.GetString(reader.GetOrdinal("billtocustomer")),
                                    clientarrangement = reader.GetInt32(reader.GetOrdinal("clientarrangement")),
                                    PickupAmount = reader.GetDecimal(reader.GetOrdinal("pickupamount")),
                                    fundingdate = reader.GetDateTime(reader.GetOrdinal("fundingdate"))
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                Console.WriteLine("Error: " + ex.Message);
            }

            return fundingList;
        }


        public List<MisData> GetMis(int billCust, DateTime fundingDate , string checkboxValue , List<FundingData> udtFundingData_Burial)
        {
            List<MisData> Mislist = new List<MisData>();

            string constr = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;

            try
            {
                using (SqlConnection con = new SqlConnection(constr))
                {
                    con.Open();

                    DataTable udtFundingDataTable = new DataTable();
                    udtFundingDataTable.Columns.Add("pickupdate", typeof(string));
                    udtFundingDataTable.Columns.Add("clientarrengement", typeof(int));
                    udtFundingDataTable.Columns.Add("fundingamount", typeof(decimal));

                    foreach (var fundingData in udtFundingData_Burial)
                    {
                        udtFundingDataTable.Rows.Add(fundingData.FormattedPickupDate, fundingData.clientarrangement, fundingData.PickupAmount);
                    }

                    using (SqlCommand cmd = new SqlCommand("uspGetBurialFundingRawData_Burial", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@billingsutomerid", billCust);
                        cmd.Parameters.AddWithValue("@fundingdate1", fundingDate);
                        SqlParameter tvpParameter = cmd.Parameters.AddWithValue("@udtFundingData_Burial", udtFundingDataTable);
                        tvpParameter.SqlDbType = SqlDbType.Structured;
                        tvpParameter.TypeName = "dbo.udtFundingData_Burial";
                        cmd.Parameters.AddWithValue("@looseCash", checkboxValue);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Mislist.Add(new MisData()
                                {
                                    branchname = reader.GetString(reader.GetOrdinal("branchname")),
                                    routeno = reader.GetInt32(reader.GetOrdinal("routeno")),
                                    pickupDate = reader.GetDateTime(reader.GetOrdinal("pickupDate")),
                                    billtocustomer = reader.GetString(reader.GetOrdinal("billtocustomer")),
                                    customername = reader.GetString(reader.GetOrdinal("customername")),
                                    stopname = reader.GetString(reader.GetOrdinal("stopname")),
                                    stopdesc = reader.GetString(reader.GetOrdinal("stopdesc")),
                                    clientarrangement = reader.GetInt32(reader.GetOrdinal("clientarrangement")),
                                    pickupamount = reader.GetDecimal(reader.GetOrdinal("pickupamount")),
                                    depslipno = reader.GetString(reader.GetOrdinal("depslipno")),
                                    servicetype = reader.GetString(reader.GetOrdinal("servicetype")),
                                    fundingdate = reader.GetDateTime(reader.GetOrdinal("fundingdate")),
                                    LooseCash = reader.GetString(reader.GetOrdinal("LooseCash")),

                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                Console.WriteLine("Error: " + ex.Message);
            }

            return Mislist;
        }


        public List<FundingData> billCustddl()
        {
            List<FundingData> CustomerList = new List<FundingData>();

            string constr = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;

            try
            {
                using (SqlConnection con = new SqlConnection(constr))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand("uspGetBurialBillingCustomer_Burialtest", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                CustomerList.Add(new FundingData()
                                {
                                    billtocustomerid = reader.GetInt32(reader.GetOrdinal("billtocustomerid")),
                                    billtocustomer = reader.GetString(reader.GetOrdinal("billtocustomer")),

                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("error: " + ex.Message);

            }

            return CustomerList;
        }


        public string Generate_Burial(int billCust, DateTime fundingDate,  List<FundingData> udtFundingData_Burial, string checkboxValue )
        {
            string constr = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;
            string formattedFundingDate = fundingDate.ToString("dd/MM/yyyy");
            try
            {
                using (SqlConnection con = new SqlConnection(constr))
                {

                    try
                    {
                        con.Open();

                        string Remarksuser = "";
                        string Username = SessionParam.UserID;
                        int Isapproved = 0;

                        if (Username == null || Username.Length == 0 || Username == "")
                        {
                            return ("Usename Not Found Please Re Login");
                        }


                        DataTable udtFundingDataTable = new DataTable();
                        udtFundingDataTable.Columns.Add("pickupdate", typeof(string));
                        udtFundingDataTable.Columns.Add("clientarrengement", typeof(int));
                        udtFundingDataTable.Columns.Add("fundingamount", typeof(decimal));

                        foreach (var fundingData in udtFundingData_Burial)
                        {
                            udtFundingDataTable.Rows.Add(fundingData.FormattedPickupDate, fundingData.clientarrangement, fundingData.PickupAmount);
                        }

                        using (SqlCommand cmd = new SqlCommand("uspInsertBurialFundingData_Burial", con))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
							cmd.CommandTimeout = 180;
                            cmd.Parameters.AddWithValue("@billingcustomerid", billCust);
                            cmd.Parameters.AddWithValue("@fundingdate", formattedFundingDate);
                            cmd.Parameters.AddWithValue("@generatedby", Username);
                            cmd.Parameters.AddWithValue("@remarks", Remarksuser);
                            cmd.Parameters.AddWithValue("@looseCash", checkboxValue);
                            SqlParameter tvpParameter = cmd.Parameters.AddWithValue("@udtFundingData_Burial", udtFundingDataTable);
                            tvpParameter.SqlDbType = SqlDbType.Structured;
                            tvpParameter.TypeName = "dbo.udtFundingData_Burial";
                            cmd.Parameters.AddWithValue("@isapproved", Isapproved);

                            SqlParameter retStatus = new SqlParameter("@retStatus", SqlDbType.Int);
                            retStatus.Direction = ParameterDirection.Output;
                            cmd.Parameters.Add(retStatus);

                            SqlParameter retMessage = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000);
                            retMessage.Direction = ParameterDirection.Output;
                            cmd.Parameters.Add(retMessage);

                            cmd.ExecuteNonQuery();

                            int retVal = Convert.ToInt32(retStatus.Value);
                            string retmessage = Convert.ToString(retMessage.Value);
                            return retmessage;
                        }
                    }

                    finally
                    {
                        if (con.State == ConnectionState.Open)
                        {
                            con.Close();
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                return ("An unexpected error occurred.");
            }
        }


        public string Generate_Approve_Burial(int billCust, DateTime fundingDate, List<FundingData> udtFundingData_Burial , string checkboxValue)
        {
            string constr = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;
            string formattedFundingDate = fundingDate.ToString("dd/MM/yyyy");
            try
            {
                using (SqlConnection con = new SqlConnection(constr))
                {

                    try
                    {
                        con.Open();

                        string Remarksuser = "";
                        string Username = SessionParam.UserID;
                        int Isapproved = 1;

                        if (Username == null || Username.Length == 0 || Username == "")
                        {
                            return ("Usename Not Found Please Re Login");
                        }

                        DataTable udtFundingDataTable = new DataTable();
                        udtFundingDataTable.Columns.Add("pickupdate", typeof(string));
                        udtFundingDataTable.Columns.Add("clientarrengement", typeof(int));
                        udtFundingDataTable.Columns.Add("fundingamount", typeof(decimal));

                        foreach (var fundingData in udtFundingData_Burial)
                        {
                            udtFundingDataTable.Rows.Add(fundingData.FormattedPickupDate, fundingData.clientarrangement, fundingData.PickupAmount);
                        }

                        using (SqlCommand cmd = new SqlCommand("uspInsertBurialFundingData_Burial", con))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@billingcustomerid", billCust);
                            cmd.Parameters.AddWithValue("@fundingdate", formattedFundingDate);
                            cmd.Parameters.AddWithValue("@generatedby", Username);
                            cmd.Parameters.AddWithValue("@remarks", Remarksuser);
                            cmd.Parameters.AddWithValue("@isLooseCash", checkboxValue);
                            SqlParameter tvpParameter = cmd.Parameters.AddWithValue("@udtFundingData_Burial", udtFundingDataTable);
                            tvpParameter.SqlDbType = SqlDbType.Structured;
                            tvpParameter.TypeName = "dbo.udtFundingData_Burial";
                            cmd.Parameters.AddWithValue("@isapproved", Isapproved);

                            SqlParameter retStatus = new SqlParameter("@retStatus", SqlDbType.Int);
                            retStatus.Direction = ParameterDirection.Output;
                            cmd.Parameters.Add(retStatus);

                            SqlParameter retMessage = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000);
                            retMessage.Direction = ParameterDirection.Output;
                            cmd.Parameters.Add(retMessage);

                            cmd.ExecuteNonQuery();

                            int retVal = Convert.ToInt32(retStatus.Value);
                            string retmessage = Convert.ToString(retMessage.Value);
                            return retmessage;
                        }
                    }

                    finally
                    {
                        if (con.State == ConnectionState.Open)
                        {
                            con.Close();
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                return ("An unexpected error occurred.");
            }
        }


        public List<MainFunding> MainFunding(int billtocustomerid, DateTime fundingfromdate, DateTime fundingtodate, string status)
        {
            List<MainFunding> MainFundingList = new List<MainFunding>();

            string constr = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;

            try
            {
                using (SqlConnection con = new SqlConnection(constr))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand("uspGetFundingDataMainListing_Burial", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        string fundingFromDateStr = fundingfromdate.ToString("dd-MM-yyyy");
                        string fundingToDateStr = fundingtodate.ToString("dd-MM-yyyy");

                        cmd.Parameters.AddWithValue("@billtocustomerid", billtocustomerid);
                        cmd.Parameters.AddWithValue("@fundingfromdate", fundingFromDateStr);
                        cmd.Parameters.AddWithValue("@fundingtodate", fundingToDateStr);
                        cmd.Parameters.AddWithValue("@status", status);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                MainFundingList.Add(new MainFunding
                                {

                                    FundingHeaderId = Convert.ToInt32(reader["fundingheaderid"]),
                                    BillToCustomerId = Convert.ToInt32(reader["billtocustomerid"]),
                                    BillToCustomer = reader["billtocustomer"].ToString(),
                                    FundingDate = Convert.ToDateTime(reader["fundingdate"]),
                                    FundingAmount = Convert.ToDecimal(reader["fundingamount"]),
                                    GeneratedBy = reader["generatedby"].ToString(),
                                    GeneratedOn = Convert.ToDateTime(reader["generatedon"]),
                                    ApprovedBy = reader["approvedby"].ToString(),
                                    ApprovedOn = Convert.ToDateTime(reader["approvedon"]),
                                    Status = reader["status"].ToString()
                                });
                            }

                            return MainFundingList;
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                Console.WriteLine("Error: " + ex.Message);
            }
            return MainFundingList;
        }


        public List<MainFunding> ExpandList(int fundingheaderid)
        {

            List<MainFunding> ExpandedList = new List<MainFunding>();
            string constr = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;

            try
            {
                using (SqlConnection con = new SqlConnection(constr))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand("uspGetFundingDataChildListing_Burial", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@fundingheaderid", fundingheaderid);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                ExpandedList.Add(new MainFunding
                                {
                                    pickupDate = Convert.ToDateTime(reader["pickupdate"]),
                                    clientarrangement = Convert.ToInt32(reader["clientarrengement"]),
                                    FundingAmount = Convert.ToDecimal(reader["fundingamount"]),
                                });
                            }

                            return ExpandedList;
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                Console.WriteLine("Error: " + ex.Message);
            }
            return ExpandedList;
        }


        public List<MainFunding> ExportMainFunding(List<int> fundingHeaderIds)
        {
            List<MainFunding> exportList = new List<MainFunding>();

            string constr = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;

            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("fundingheaderid", typeof(int));

            foreach (int fundingHeaderId in fundingHeaderIds)                                                                                   
            {
                dataTable.Rows.Add(fundingHeaderId);
            }

            try
            {
                using (SqlConnection con = new SqlConnection(constr))
                {
                    con.Open();


                    using (SqlCommand cmd = new SqlCommand("uspGetFundingRawDataExportToExcelMailListing_Burial", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        SqlParameter parameter = cmd.Parameters.AddWithValue("@udtExportToExcelFundingHeaderIds_Burial", dataTable);
                        parameter.SqlDbType = SqlDbType.Structured;

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                MainFunding funding = new MainFunding()
                                {
                                    SrNo = Convert.ToInt32(reader["drno"]),
                                    BranchName = reader["Branch Name"].ToString(),
                                    StopName = reader["Stop ID"].ToString(),
                                    BillToCustomer = reader["Billing Customer Name"].ToString(),
                                    customerName = reader["Service Customer Name"].ToString(),
                                    stopdesc = reader["Stop Name"].ToString(),
                                    pickupDate = Convert.ToDateTime(reader["Pickup Date"]),
                                    depslipno = reader["Deposit Slip No."].ToString(),
                                    pickupamount = Convert.ToDecimal(reader["Pickup Amount"]),
                                    billtocustomer = reader["Funding Arrangement"].ToString(),
                                    CreditReceivedAmount = Convert.ToDecimal(reader["Credit Received Amount"]),
                                    CreditreceivedDate = reader["Credit received Date"].ToString(),
                                    CreditReceivedBankName = reader["Credit Received Bank Name"].ToString(),
                                    CreditReceivedBankDepositSlipNo = reader["Credit Received Bank Deposit Slip No."].ToString(),
                                    Discrepancy = reader["Discrepancy"].ToString(),
                                    DiffRemarks = reader["Diff Remarks"].ToString(),
                                    FundingDate = Convert.ToDateTime(reader["Funding Date"]),
                                    FundingAmount = Convert.ToDecimal(reader["Funding Amount"]),
                                    UTRNo = reader["UTR No"].ToString(),
                                    FundingBankName = reader["Funding Bank Name"].ToString(),
                                    FinalRemark = reader["Final Remark"].ToString(),
                                    BillingSunCode = reader["BillingSunCode"].ToString(),
                                    LocationSunCode = reader["LocationSunCode"].ToString(),
                                    clientarrangement = Convert.ToInt32(reader["clientarrangement"])
                                };
                                exportList.Add(funding);


                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            return exportList;
        }


        public string ApproveFund(int fundingheaderid)
        {
            string constr = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;

            try
            {
                using (SqlConnection con = new SqlConnection(constr))
                {

                    try
                    {
                        con.Open();

                        string Username = SessionParam.UserID;

                        if (Username == null || Username.Length == 0 || Username == "")
                        {
                            return ("Usename Not Found Please Re Login");
                        }

                        using (SqlCommand cmd = new SqlCommand("uspApproveFundingAmount_Burial", con))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@fundingheaderid", fundingheaderid);
                            cmd.Parameters.AddWithValue("@approvedby", Username);

                            SqlParameter retStatus = new SqlParameter("@retStatus", SqlDbType.Int);
                            retStatus.Direction = ParameterDirection.Output;
                            cmd.Parameters.Add(retStatus);

                            SqlParameter retMessage = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000);
                            retMessage.Direction = ParameterDirection.Output;
                            cmd.Parameters.Add(retMessage);

                            cmd.ExecuteNonQuery();

                            int retVal = Convert.ToInt32(retStatus.Value);
                            string retmessage = Convert.ToString(retMessage.Value);
                            return retmessage;

                        }
                    }

                    finally
                    {
                        if (con.State == ConnectionState.Open)
                        {
                            con.Close();
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                return ("An unexpected error occurred.");
            }
        }


        public List<branch> getBranchListBAL(string branchids)
        {
            List<branch> brList = new List<branch>();
            cdpStopDAL objDAL = new cdpStopDAL();
            try
            {
                string spName = "CIT_GetBranch_MVC";
                string param = "branchids";
                DataSet ds = objDAL.getBranchDataDAL(spName, param, branchids);
                if (ds.Tables.Count != 0)
                {
                    DataTable dt = ds.Tables[0];
                    brList = (from DataRow row in dt.Rows
                              select new branch()
                              {
                                  branchid = Convert.ToInt32(string.IsNullOrEmpty(row["branchid"].ToString()) ? "-1" : row["branchid"].ToString()),
                                  branchname = string.IsNullOrEmpty(row["branchname"].ToString()) ? "-1" : row["branchname"].ToString()
                              }).ToList();
                }
                //errorLogging.logError("CDPStopPage getBranchListBAL Success");
                return brList;
            }
            catch (Exception ex)
            {
                errorLogging.logError(ex.Message);
                return brList;
            }
        }

        public List<branch> getBranchListTransfer()
        {
            List<branch> brList = new List<branch>();
            cdpStopDAL objDAL = new cdpStopDAL();
            try
            {
                string spName = "CIT_GetBranch_MVC_Transfer";
                DataSet ds = objDAL.getBranchDataTransfer(spName);
                if (ds.Tables.Count != 0)
                {
                    DataTable dt = ds.Tables[0];
                    brList = (from DataRow row in dt.Rows
                              select new branch()
                              {
                                  branchid = Convert.ToInt32(string.IsNullOrEmpty(row["branchid"].ToString()) ? "-1" : row["branchid"].ToString()),
                                  branchname = string.IsNullOrEmpty(row["branchname"].ToString()) ? "-1" : row["branchname"].ToString()
                              }).ToList();
                }
                //errorLogging.logError("CDPStopPage getBranchListBAL Success");
                return brList;
            }
            catch (Exception ex)
            {
                errorLogging.logError(ex.Message);
                return brList;
            }
        }




    }
}