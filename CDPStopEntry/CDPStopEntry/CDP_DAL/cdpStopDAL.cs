using System;
using System.Collections.Generic;
using CDPStopEntry.Models;
using CDPStopEntry.CDP_BAL;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using DocumentFormat.OpenXml.EMMA;
using System.Web.Mvc;
using System.Net.Mail;
using System.Net;
using DocumentFormat.OpenXml.Wordprocessing;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Linq;
using System.Web.Routing;

namespace CDPStopEntry.CDP_DAL
{
    public class cdpStopDAL
    {
        public static string Connectionstring
        {
            get
            {
                return ConfigurationManager.ConnectionStrings["connectionString"].ToString();
            }
        }
        public static SqlConnection getConnection()
        {
            return new SqlConnection(Connectionstring);
        }
        public DataSet getBranchDataDAL(string spName, string param, string branchids)
        {
            DataSet ds = new DataSet();
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@" + param + "", branchids);
            try
            {
                ds = sqlHelper.executeDataSetSPDB(spName, sp_para);
                //errorLogging.logError("CDP Entry getBranchData Success");
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDP Entry getBranchData Error : " + ex.Message);
            }
            return ds;
        }

        public DataSet getBranchDataTransfer(string spName)
        {
            DataSet ds = new DataSet();
            SqlParameter[] sp_para = new SqlParameter[1];
            try
            {
                ds = sqlHelper.executeDataTransfer(spName);
                //errorLogging.logError("CDP Entry getBranchData Success");
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDP Entry getBranchData Error : " + ex.Message);
            }
            return ds;
        }

        public DataSet getCustomerListATM(string spName, string branchId, string billToCustId)
        {
            DataSet ds = new DataSet();
            SqlParameter[] sp_para = new SqlParameter[2];
            sp_para[0] = new SqlParameter("@branchid", branchId);
            sp_para[1] = new SqlParameter("@billtocustomerid", billToCustId);
            try
            {
                ds = sqlHelper.executeDataSetSPDB(spName, sp_para);
                //errorLogging.logError("CDP Entry getBranchData Success");
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDP Entry getBranchData Error : " + ex.Message);
            }
            return ds;
        }
        public DataSet getFeederBranchListATM(string spName, string branchId, string billToCustId, string customerId)
        {
            DataSet ds = new DataSet();
            SqlParameter[] sp_para = new SqlParameter[3];
            sp_para[0] = new SqlParameter("@branchid", branchId);
            sp_para[1] = new SqlParameter("@customerid", customerId);
            sp_para[2] = new SqlParameter("@billtocustomerid", billToCustId);
            try
            {
                ds = sqlHelper.executeDataSetSPDB(spName, sp_para);
                //errorLogging.logError("CDP Entry getBranchData Success");
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDP Entry getBranchData Error : " + ex.Message);
            }
            return ds;
        }
        public DataSet getServiceListATM(string spName)
        {
            DataSet ds = new DataSet();
            try
            {
                ds = sqlHelper.GetSPScalarResult(spName);
                errorLogging.logError("CDP Entry getServiceListATM Success");
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDP Entry getServiceListATM Error : " + ex.Message);
            }
            return ds;
        }

        public DataSet getServiceListCheque(string spName)
        {
            DataSet ds = new DataSet();
            try
            {
                ds = sqlHelper.GetSPScalarResult(spName);
                errorLogging.logError("CDP Entry getServiceListCheque Success");
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDP Entry getServiceListCheque Error : " + ex.Message);
            }
            return ds;
        }
        public DataSet getBranchCustomerList(string spName)
        {
            DataSet ds = new DataSet();
            try
            {
                ds = sqlHelper.GetSPScalarResult(spName);
                errorLogging.logError("CDP Entry getBranchCustomerList Success");
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDP Entry getBranchCustomerList Error : " + ex.Message);
            }
            return ds;
        }
        public DataSet getRunRouteDataDAL(string spName, string date, string branchids)
        {
            DataSet ds = new DataSet();
            SqlParameter[] sp_para = new SqlParameter[2];
            sp_para[0] = new SqlParameter("@branchid", branchids);
            sp_para[1] = new SqlParameter("@date", date);
            try
            {
                ds = sqlHelper.executeDataSetSPDB(spName, sp_para);
                errorLogging.logError("CDP Entry getRunRouteDataDAL Success");
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDP Entry getRunRouteDataDAL Error : " + ex.Message);
            }
            return ds;
        }
        public DataSet getServiceCustomerListDAL(searchCdpStop data, string spName)
        {
            DataSet ds = new DataSet();
            SqlParameter[] sp_para = new SqlParameter[9];
            sp_para[0] = new SqlParameter("@branchid", data.branchid);
            sp_para[1] = new SqlParameter("@billtocustomerid", data.billtocustomerid);
            sp_para[2] = new SqlParameter("@customerid", data.customerid);
            sp_para[3] = new SqlParameter("@pickupdate", data.pickupdate);
            sp_para[4] = new SqlParameter("@dailyrunid", (object)data.dailyrunid ?? DBNull.Value);
            sp_para[5] = new SqlParameter("@stopName", data.stopName);
            sp_para[6] = new SqlParameter("@depslipno", data.depslipno);
            sp_para[7] = new SqlParameter("@scratchcardno", data.scratchcardno);
            sp_para[8] = new SqlParameter("@flag", data.flag);

            try
            {
                ds = sqlHelper.executeDataSetSPDB(spName, sp_para);
                errorLogging.logError("CDP Entry getServiceCustomerListDAL Success");
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDP Entry getServiceCustomerListDAL Error : " + ex.Message);
            }
            return ds;
        }
        public classPickupData SubmitPickupDataDAL(classPickupData value)
        {
            DataTable dtDenomination = ToDataTable(value.DenominationList);
            DataTable dtDenomination1 = SetColumnsOrder(dtDenomination, new string[] { "denomination", "Note_Coin", "DepSlip", "Phy" });
            SqlConnection sqlcon = getConnection();
            if (sqlcon.State == ConnectionState.Closed)
            {
                sqlcon.Open();
            }
            SqlCommand cmd = new SqlCommand("CIT_InsertCDPStopEntry_MVC", sqlcon);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@dailyrunid", value.dailyrunid);
            cmd.Parameters.AddWithValue("@dailyrunstopid", value.dailyrunstopid);
            cmd.Parameters.AddWithValue("@km", value.km);
            cmd.Parameters.AddWithValue("@vehicletypeid", Convert.ToInt32(value.vehicletypeid));
            cmd.Parameters.AddWithValue("@departure_date", value.departure_date);
            cmd.Parameters.AddWithValue("@departure_time", value.departure_time);
            cmd.Parameters.AddWithValue("@arrival_date", value.arrival_date);
            cmd.Parameters.AddWithValue("@arrival_time", value.arrival_time);
            cmd.Parameters.AddWithValue("@commodityid", 1);
            cmd.Parameters.AddWithValue("@quantity", 0);
            cmd.Parameters.AddWithValue("@stopid", value.stopid);
            cmd.Parameters.AddWithValue("@rundate", (object)value.rundate ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@depslipno", (object)value.depslipno ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@scratchcardno", value.scratchcardno);
            cmd.Parameters.AddWithValue("@branchid", value.branchid);
            //cmd.Parameters.AddWithValue("@sealno", value.sealno);
            cmd.Parameters.AddWithValue("@sealno", (object)value.sealno ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@addedby", SessionParam.UserID);
            cmd.Parameters.AddWithValue("@cdpid", value.cdpid);
            cmd.Parameters.AddWithValue("@remarks", (object)value.remarks ?? "");
            cmd.Parameters.AddWithValue("@flag", value.flag);
            //cmd.Parameters.AddWithValue("@challanano", value.challanano);
            cmd.Parameters.AddWithValue("@challanano", (object)value.challanano ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@servicetypeid", (object)value.servicetypeid ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@uniquecode", (object)value.uniquecode ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ByDenoAmt", (object)value.ByDenoAmt ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@amount", (object)value.pickupAmount ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@stopclientcodeid", (object)value.stopclientcodeid ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@isFirstTime", (object)value.isFirstTime ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@shiftno", (object)value.shiftno ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@posno", (object)value.posno ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@casherno", (object)value.casherno ?? DBNull.Value);

            SqlParameter emparam = cmd.Parameters.AddWithValue("@CIT_UDT_DENOMINATION_MVC", dtDenomination1);
            emparam.SqlDbType = SqlDbType.Structured;

            SqlParameter retVal = new SqlParameter("@retVal", SqlDbType.VarChar, 240);
            retVal.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(retVal);
            SqlParameter retMessage = new SqlParameter("@retMessage", SqlDbType.VarChar, 4000);
            retMessage.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(retMessage);
            SqlParameter ret_cdpid = new SqlParameter("@ret_cdpid", SqlDbType.VarChar, 50);
            ret_cdpid.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(ret_cdpid);
            SqlParameter ret_cdpsealid = new SqlParameter("@ret_cdpsealid", SqlDbType.Int, 50);
            ret_cdpsealid.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(ret_cdpsealid);
            try
            {
                cmd.ExecuteNonQuery();
                value.retVal = Convert.ToString(cmd.Parameters["@retVal"].Value).ToUpper();
                value.retMessage = Convert.ToString(cmd.Parameters["@retMessage"].Value).ToUpper();
                value.ret_cdpid = Convert.ToString(cmd.Parameters["@ret_cdpid"].Value);
                value.ret_cdpsealid = Convert.ToString(cmd.Parameters["@ret_cdpsealid"].Value);
                errorLogging.logError("CDPEntry SubmitPickupDataDAL Success");
            }
            catch (Exception ex)
            {
                Console.WriteLine("SubmitPickupDataDAL Exception caught: {0}", ex.Message);
                value.retVal = "FAILURE";
                value.retMessage = Convert.ToString(ex.Message);
            }
            if (sqlcon.State == ConnectionState.Open)
            {
                sqlcon.Close();
            }
            return value;
        }
        public PickUpDataCheque SubmitChequePickupDataDAL(PickUpDataCheque value)
        {
            SqlConnection sqlcon = getConnection();
            if (sqlcon.State == ConnectionState.Closed)
            {
                sqlcon.Open();
            }
            SqlCommand cmd = new SqlCommand("CIT_InsertCDPStopEntryCheque_MVC", sqlcon);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@dailyrunid", value.DailyRunId);
            cmd.Parameters.AddWithValue("@dailyrunstopid", value.DailyRunStopId);
            cmd.Parameters.AddWithValue("@km", value.KM);
            cmd.Parameters.AddWithValue("@vehicletypeid", value.vehicletypeid);
            cmd.Parameters.AddWithValue("@departure_date", value.PickupDate);
            cmd.Parameters.AddWithValue("@departure_time", value.PickupTime);
            cmd.Parameters.AddWithValue("@arrival_date", value.ArrivlDate);
            cmd.Parameters.AddWithValue("@arrival_time", value.ArrivlTime);
            cmd.Parameters.AddWithValue("@stopid", value.StopId);
            cmd.Parameters.AddWithValue("@rundate", value.RunDate);
            cmd.Parameters.AddWithValue("@branchid", value.BranchId);
            cmd.Parameters.AddWithValue("@addedby", SessionParam.UserID);
            cmd.Parameters.AddWithValue("@servicetypeid", value.ServiceTypeId);
            cmd.Parameters.AddWithValue("@pickupamt", value.PickupAmt);
            cmd.Parameters.AddWithValue("@requestno", value.RequestNo);
            cmd.Parameters.AddWithValue("@quantity", value.Quantity);
            cmd.Parameters.AddWithValue("@chequecustname", value.ChequeCustName);
            cmd.Parameters.AddWithValue("@stopclientcodeid", value.stopclientcodeid);
            cmd.Parameters.AddWithValue("@sealno", value.Sealno);
            cmd.Parameters.AddWithValue("@chequeaddress", value.ChequeAddress);
            cmd.Parameters.AddWithValue("@isFirstTime", value.IsFirstTime);

            SqlParameter retStatus = new SqlParameter("@retVal", SqlDbType.VarChar, 240);
            retStatus.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(retStatus);
            SqlParameter RetMessage = new SqlParameter("@retMessage", SqlDbType.VarChar, 4000);
            RetMessage.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(RetMessage);
            try
            {
                cmd.ExecuteNonQuery();
                value.RetMessage = Convert.ToString(cmd.Parameters["@retMessage"].Value);
                value.RetValue = Convert.ToString(cmd.Parameters["@retVal"].Value);
                errorLogging.logError("CDPEntry SubmitChequePickupDataDAL Success");
            }
            catch (Exception ex)
            {
                Console.WriteLine("SubmitChequePickupDataDAL Exception caught: {0}", ex.Message);
                value.RetValue = "FAILURE";
                value.RetMessage = Convert.ToString(ex.Message);
            }
            if (sqlcon.State == ConnectionState.Open)
            {
                sqlcon.Close();
            }
            return value;
        }
        public PickUpDataATM SubmitATMPickupDataDAL(PickUpDataATM value)
        {
            SqlConnection sqlcon = getConnection();
            if (sqlcon.State == ConnectionState.Closed)
            {
                sqlcon.Open();
            }
            if (value.Flag == null)
            {
                value.Flag = "ADD";
            }
            SqlCommand cmd = new SqlCommand("CIT_Insert_EDIT_AtmWithdrawal_MVC", sqlcon);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@cdpid", value.CdpId);
            cmd.Parameters.AddWithValue("@StopId", value.StopId);
            cmd.Parameters.AddWithValue("@dailyrunstopid", value.DailyRunStopId);
            cmd.Parameters.AddWithValue("@tparrtime", value.TparrTime);
            cmd.Parameters.AddWithValue("@arrdate", value.ArrDate);
            cmd.Parameters.AddWithValue("@pickupdate", value.PickupDate);
            cmd.Parameters.AddWithValue("@pickuptime", value.PickupTime);
            cmd.Parameters.AddWithValue("@km", value.KM);
            cmd.Parameters.AddWithValue("@addedby", SessionParam.UserID);
            cmd.Parameters.AddWithValue("@servicetypeid", value.ServiceTypeId);
            cmd.Parameters.AddWithValue("@liabilityamt", value.LiabilityAmt);
            cmd.Parameters.AddWithValue("@Totalamount", value.TotalAmount);
            cmd.Parameters.AddWithValue("@billtocutomerid", value.BillToCutomerId);
            cmd.Parameters.AddWithValue("@customerid", value.CustomerId);
            cmd.Parameters.AddWithValue("@feederbranchid", value.FeederBranchId);
            cmd.Parameters.AddWithValue("@sealnumber", value.SealNumber);
            cmd.Parameters.AddWithValue("@remarks", value.Remarks);
            cmd.Parameters.AddWithValue("@W2000", value.W2000);
            cmd.Parameters.AddWithValue("@W1000", value.W1000);
            cmd.Parameters.AddWithValue("@W500", value.W500);
            cmd.Parameters.AddWithValue("@W200", value.W200);
            cmd.Parameters.AddWithValue("@W100", value.W100);
            cmd.Parameters.AddWithValue("@W50", value.W50);
            cmd.Parameters.AddWithValue("@W2000_actual", value.W2000_Actual);
            cmd.Parameters.AddWithValue("@W1000_actual", value.W1000_Actual);
            cmd.Parameters.AddWithValue("@W500_actual", value.W500_Actual);
            cmd.Parameters.AddWithValue("@W200_actual", value.W200_Actual);
            cmd.Parameters.AddWithValue("@W100_actual", value.W100_Actual);
            cmd.Parameters.AddWithValue("@W50_actual", value.W50_Actual);
            cmd.Parameters.AddWithValue("@branchid", value.BranchId);
            cmd.Parameters.AddWithValue("@flag", value.Flag);

            SqlParameter cdpid_ret = new SqlParameter("@cdpid_ret", SqlDbType.VarChar, 50);
            cdpid_ret.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(cdpid_ret);
            SqlParameter retStatus = new SqlParameter("@retStatus", SqlDbType.VarChar, 240);
            retStatus.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(retStatus);
            SqlParameter retMessage = new SqlParameter("@retMessage", SqlDbType.VarChar, 4000);
            retMessage.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(retMessage);
            try
            {
                cmd.ExecuteNonQuery();
                value.RetMessage = Convert.ToString(cmd.Parameters["@retMessage"].Value);
                value.RetStatus = Convert.ToString(cmd.Parameters["@retStatus"].Value);
                value.CdpId_ret = Convert.ToString(cmd.Parameters["@cdpid_ret"].Value);
                errorLogging.logError("CDPEntry SubmitATMPickupDataDAL Success");
            }
            catch (Exception ex)
            {
                Console.WriteLine("SubmitATMPickupDataDAL Exception caught: {0}", ex.Message);
                value.RetStatus = "FAILURE";
                value.RetMessage = Convert.ToString(ex.Message);
            }
            if (sqlcon.State == ConnectionState.Open)
            {
                sqlcon.Close();
            }
            return value;
        }

        public PickUpDataCheque updateChequePickupDataDAL(PickUpDataCheque value)
        {
            SqlConnection sqlcon = getConnection();
            if (sqlcon.State == ConnectionState.Closed)
            {
                sqlcon.Open();
            }
            SqlCommand cmd = new SqlCommand("CIT_UpdateCDPStopEntryCheque_MVC", sqlcon);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@cdpid", value.Cdpid);
            cmd.Parameters.AddWithValue("@dailyrunid", value.DailyRunId);
            cmd.Parameters.AddWithValue("@dailyrunstopid", value.DailyRunStopId);
            cmd.Parameters.AddWithValue("@km", value.KM);
            cmd.Parameters.AddWithValue("@vehicletypeid", value.vehicletypeid);
            cmd.Parameters.AddWithValue("@departure_date", value.PickupDate);
            cmd.Parameters.AddWithValue("@departure_time", value.PickupTime);
            cmd.Parameters.AddWithValue("@arrival_date", value.ArrivlDate);
            cmd.Parameters.AddWithValue("@arrival_time", value.ArrivlTime);
            cmd.Parameters.AddWithValue("@stopid", value.StopId);
            cmd.Parameters.AddWithValue("@rundate", value.RunDate);
            cmd.Parameters.AddWithValue("@branchid", value.BranchId);
            cmd.Parameters.AddWithValue("@addedby", SessionParam.UserID);
            cmd.Parameters.AddWithValue("@servicetypeid", (object)value.ServiceTypeId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@pickupamt", (object)value.PickupAmt ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@requestno", (object)value.RequestNo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@quantity", (object)value.Quantity ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@chequecustname", (object)value.ChequeCustName ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@chequeaddress", (object)value.ChequeAddress ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@stopclientcodeid", (object)value.stopclientcodeid ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@sealno", value.Sealno);
            //cmd.Parameters.AddWithValue("@isFirstTime", value.IsFirstTime);

            SqlParameter retStatus = new SqlParameter("@retVal", SqlDbType.VarChar, 240);
            retStatus.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(retStatus);
            SqlParameter RetMessage = new SqlParameter("@retMessage", SqlDbType.VarChar, 4000);
            RetMessage.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(RetMessage);
            try
            {
                cmd.ExecuteNonQuery();
                value.RetMessage = Convert.ToString(cmd.Parameters["@retMessage"].Value);
                value.RetValue = Convert.ToString(cmd.Parameters["@retVal"].Value);
                errorLogging.logError("CDPEntry updateChequePickupDataDAL Success");
            }
            catch (Exception ex)
            {
                Console.WriteLine("updateChequePickupDataDAL Exception caught: {0}", ex.Message);
                value.RetValue = "FAILURE";
                value.RetMessage = Convert.ToString(ex.Message);
            }
            if (sqlcon.State == ConnectionState.Open)
            {
                sqlcon.Close();
            }
            return value;
        }

        public classPickupData updateSubmitPickupDataDAL(classPickupData value)
        {
            DataTable dtDenomination = ToDataTable(value.DenominationList);
            DataTable dtDenomination1 = SetColumnsOrder(dtDenomination, new string[] { "denomination", "Note_Coin", "DepSlip", "Phy" });
            SqlConnection sqlcon = getConnection();
            if (sqlcon.State == ConnectionState.Closed)
            {
                sqlcon.Open();
            }
            SqlCommand cmd = new SqlCommand("CIT_UpdateCDPStopEntry_MVC", sqlcon);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@dailyrunid", value.dailyrunid);
            cmd.Parameters.AddWithValue("@dailyrunstopid", value.dailyrunstopid);
            cmd.Parameters.AddWithValue("@stopid", value.stopid);
            cmd.Parameters.AddWithValue("@rundate", value.rundate);
            cmd.Parameters.AddWithValue("@depslipno", (object)value.depslipno ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@scratchcardno", value.scratchcardno);
            cmd.Parameters.AddWithValue("@branchid", value.branchid);
            cmd.Parameters.AddWithValue("@sealno", (object)value.sealno ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@addedby", SessionParam.UserID);
            cmd.Parameters.AddWithValue("@cdpid", value.cdpid);
            cmd.Parameters.AddWithValue("@cdpsealid", (object)value.cdpsealid ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@remarks", (object)value.remarks ?? "");
            cmd.Parameters.AddWithValue("@flag", value.flag);
            cmd.Parameters.AddWithValue("@challanano", (object)value.challanano ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@servicetypeid", (object)value.servicetypeid ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@uniquecode", (object)value.uniquecode ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ByDenoAmt", (object)value.ByDenoAmt ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@amount", (object)value.pickupAmount ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@stopclientcodeid", (object)value.stopclientcodeid ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@shiftno", (object)value.shiftno ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@posno", (object)value.posno ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@casherno", (object)value.casherno ?? DBNull.Value);
            //cmd.Parameters.AddWithValue("@isFirstTime", value.isFirstTime);

            SqlParameter emparam = cmd.Parameters.AddWithValue("@CIT_UDT_DENOMINATION_MVC", dtDenomination1);
            emparam.SqlDbType = SqlDbType.Structured;

            SqlParameter retVal = new SqlParameter("@retVal", SqlDbType.VarChar, 240);
            retVal.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(retVal);
            SqlParameter retMessage = new SqlParameter("@retMessage", SqlDbType.VarChar, 4000);
            retMessage.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(retMessage);
            try
            {
                cmd.ExecuteNonQuery();
                value.retVal = Convert.ToString(cmd.Parameters["@retVal"].Value).ToUpper();
                value.retMessage = Convert.ToString(cmd.Parameters["@retMessage"].Value).ToUpper();
                errorLogging.logError("CDPEntry updateSubmitPickupDataDAL Success");
            }
            catch (Exception ex)
            {
                Console.WriteLine("updateSubmitPickupDataDAL Exception caught: {0}", ex.Message);
                // value.retErrorData = ex.Message.ToString();
                value.retVal = "FAILURE";
                value.retMessage = Convert.ToString(ex.Message);
            }
            if (sqlcon.State == ConnectionState.Open)
            {
                sqlcon.Close();
            }
            return value;
        }


        public classNilPickupData SubmitNilPickupDataDAL(classNilPickupData value)
        {
            SqlConnection sqlcon = getConnection();
            if (sqlcon.State == ConnectionState.Closed)
            {
                sqlcon.Open();
            }
            SqlCommand cmd = new SqlCommand("CIT_InsertCDPStopEntry_NilPickup_MVC", sqlcon);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@dailyrunid", value.dailyrunid);
            cmd.Parameters.AddWithValue("@dailyrunstopid", value.dailyrunstopid);
            cmd.Parameters.AddWithValue("@km", value.km);
            cmd.Parameters.AddWithValue("@vehicletypeid", Convert.ToInt32(value.vehicletypeid));
            cmd.Parameters.AddWithValue("@departure_date", value.departure_date);
            cmd.Parameters.AddWithValue("@departure_time", value.departure_time);
            cmd.Parameters.AddWithValue("@arrival_date", value.arrival_date);
            cmd.Parameters.AddWithValue("@arrival_time", value.arrival_time);
            cmd.Parameters.AddWithValue("@commodityid", 1);
            cmd.Parameters.AddWithValue("@quantity", 0);
            cmd.Parameters.AddWithValue("@stopid", value.stopid);
            cmd.Parameters.AddWithValue("@rundate", value.rundate);
            cmd.Parameters.AddWithValue("@depslipno", (object)value.depslipno ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@scratchcardno", (object)value.scratchcardno ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@branchid", value.branchid);
            cmd.Parameters.AddWithValue("@sealno", (object)value.sealno ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@addedby", SessionParam.UserID);
            cmd.Parameters.AddWithValue("@cdpid", value.cdpid);
            cmd.Parameters.AddWithValue("@remarks", (object)value.remarks ?? "");
            cmd.Parameters.AddWithValue("@flag", (object)value.flag ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@challanano", (object)value.challanano ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@servicetypeid", value.servicetypeid);
            cmd.Parameters.AddWithValue("@uniquecode", (object)value.uniquecode ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@stopclientcodeid", (object)value.stopclientcodeid ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@isFirstTime", (object)value.isFirstTime ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@shiftno", (object)value.shiftno ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@posno", (object)value.posno ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@casherno", (object)value.casherno ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Reason", (object)value.Reason ?? DBNull.Value);


            SqlParameter retVal = new SqlParameter("@retVal", SqlDbType.VarChar, 240);
            retVal.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(retVal);
            SqlParameter retMessage = new SqlParameter("@retMessage", SqlDbType.VarChar, 4000);
            retMessage.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(retMessage);
            SqlParameter ret_cdpid = new SqlParameter("@ret_cdpid", SqlDbType.VarChar, 50);
            ret_cdpid.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(ret_cdpid);
            SqlParameter ret_cdpsealid = new SqlParameter("@ret_cdpsealid", SqlDbType.Int, 50);
            ret_cdpsealid.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(ret_cdpsealid);
            try
            {
                cmd.ExecuteNonQuery();
                value.retVal = Convert.ToString(cmd.Parameters["@retVal"].Value).ToUpper();
                value.retMessage = Convert.ToString(cmd.Parameters["@retMessage"].Value).ToUpper();
                value.ret_cdpid = Convert.ToString(cmd.Parameters["@ret_cdpid"].Value);
                value.ret_cdpsealid = Convert.ToString(cmd.Parameters["@ret_cdpsealid"].Value);
                errorLogging.logError("CDPEntry SubmitNilPickupDataDAL Success");
            }
            catch (Exception ex)
            {
                Console.WriteLine("SubmitNilPickupDataDAL Exception caught: {0}", ex.Message);
                value.retVal = "FAILURE";
                value.retMessage = Convert.ToString(ex.Message);
            }
            if (sqlcon.State == ConnectionState.Open)
            {
                sqlcon.Close();
            }
            return value;
        }



        public classNoPickupData SubmitNoPickupDataDAL(classNoPickupData value)
        {
            SqlConnection sqlcon = getConnection();
            if (sqlcon.State == ConnectionState.Closed)
            {
                sqlcon.Open();
            }
            SqlCommand cmd = new SqlCommand("CIT_InsertCDPStopEntry_NoPickup_MVC", sqlcon);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@dailyrunid", value.dailyrunid);
            cmd.Parameters.AddWithValue("@dailyrunstopid", value.dailyrunstopid);
            cmd.Parameters.AddWithValue("@km", value.km);
            cmd.Parameters.AddWithValue("@vehicletypeid", Convert.ToInt32(value.vehicletypeid));
            cmd.Parameters.AddWithValue("@departure_date", value.departure_date);
            cmd.Parameters.AddWithValue("@departure_time", value.departure_time);
            cmd.Parameters.AddWithValue("@arrival_date", value.arrival_date);
            cmd.Parameters.AddWithValue("@arrival_time", value.arrival_time);
            cmd.Parameters.AddWithValue("@commodityid", 1);
            cmd.Parameters.AddWithValue("@quantity", 0);
            cmd.Parameters.AddWithValue("@stopid", value.stopid);
            cmd.Parameters.AddWithValue("@rundate", value.rundate);
            cmd.Parameters.AddWithValue("@branchid", value.branchid);
            cmd.Parameters.AddWithValue("@servicetypeid", (object)value.servicetypeid ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@addedby", SessionParam.UserID);
            cmd.Parameters.AddWithValue("@cdpid", (object)value.cdpid ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@remarks", (object)value.remarks ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@flag", (object)value.flag ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@stopclientcodeid", (object)value.stopclientcodeid ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@isFirstTime", (object)value.isFirstTime ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Reason", (object)value.Reason ?? DBNull.Value);


            SqlParameter retVal = new SqlParameter("@retVal", SqlDbType.VarChar, 240);
            retVal.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(retVal);
            SqlParameter retMessage = new SqlParameter("@retMessage", SqlDbType.VarChar, 4000);
            retMessage.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(retMessage);
            SqlParameter ret_cdpid = new SqlParameter("@ret_cdpid", SqlDbType.VarChar, 50);
            ret_cdpid.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(ret_cdpid);
            SqlParameter ret_cdpsealid = new SqlParameter("@ret_cdpsealid", SqlDbType.Int, 50);
            ret_cdpsealid.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(ret_cdpsealid);
            try
            {
                cmd.ExecuteNonQuery();
                value.retVal = Convert.ToString(cmd.Parameters["@retVal"].Value).ToUpper();
                value.retMessage = Convert.ToString(cmd.Parameters["@retMessage"].Value).ToUpper();
                value.ret_cdpid = Convert.ToString(cmd.Parameters["@ret_cdpid"].Value);
                value.ret_cdpsealid = Convert.ToString(cmd.Parameters["@ret_cdpsealid"].Value);
                errorLogging.logError("CDPEntry SubmitNoPickupDataDAL Success");
            }
            catch (Exception ex)
            {
                Console.WriteLine("SubmitNilPickupDataDAL Exception caught: {0}", ex.Message);
                //value.retErrorData = ex.Message.ToString();
                value.retVal = "FAILURE";
                value.retMessage = Convert.ToString(ex.Message);
            }
            if (sqlcon.State == ConnectionState.Open)
            {
                sqlcon.Close();
            }
            return value;
        }


        public classCancelPickupData SubmitCancelPickupDataDAL(classCancelPickupData value)
        {
            SqlConnection sqlcon = getConnection();
            if (sqlcon.State == ConnectionState.Closed)
            {
                sqlcon.Open();
            }
            SqlCommand cmd = new SqlCommand("CIT_UpdateStopCancel_MVC", sqlcon);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@dailyrunstopid", (object)value.dailyrunstopid ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@reasonid", (object)value.Reason ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@remarks", (object)value.remarks ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@addedby", SessionParam.UserID);

            SqlParameter retStatus = new SqlParameter("@retStatus", SqlDbType.VarChar, 240);
            retStatus.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(retStatus);
            SqlParameter retMessage = new SqlParameter("@retMessage", SqlDbType.VarChar, 4000);
            retMessage.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(retMessage);
            try
            {
                cmd.ExecuteNonQuery();
                value.retStatus = Convert.ToString(cmd.Parameters["@retStatus"].Value).ToUpper();
                value.retMessage = Convert.ToString(cmd.Parameters["@retMessage"].Value).ToUpper();
                errorLogging.logError("CDP Entry SubmitCancelPickupDataDAL Success");
            }
            catch (Exception ex)
            {
                Console.WriteLine("SubmitCancelPickupDataDAL Exception caught: {0}", ex.Message);
                //value.retErrorData = ex.Message.ToString();
                value.retStatus = "FAILURE";
                value.retMessage = Convert.ToString(ex.Message);
            }
            if (sqlcon.State == ConnectionState.Open)
            {
                sqlcon.Close();
            }
            return value;
        }


        public DataSet DepositeSlipUnderStopListDAL(classDepositeSlipDetails data, string spName)
        {
            DataSet ds = new DataSet();
            SqlParameter[] sp_para = new SqlParameter[2];
            sp_para[0] = new SqlParameter("@dailyrunstopid", data.dailyrunstopid);
            sp_para[1] = new SqlParameter("@UserID", data.UserID);
            try
            {
                ds = sqlHelper.executeDataSetSPDB(spName, sp_para);
                errorLogging.logError("CDP Entry DepositeSlipUnderStopListDAL Success");
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDP Entry getServiceCustomerListDAL Error : " + ex.Message);
            }
            return ds;
        }

        // kumaran 06-07-2023
        public DataSet DepositeSlipUnderStopListDALATM(classDepositeSlipDetails data, string spName)
        {
            DataSet ds = new DataSet();
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@dailyrunstopid", data.dailyrunstopid);
            try
            {
                ds = sqlHelper.executeDataSetSPDB(spName, sp_para);
                errorLogging.logError("CDP Entry DepositeSlipUnderStopListDALATM Success");
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDP Entry DepositeSlipUnderStopListDALATM Error : " + ex.Message);
            }
            return ds;
        }
        public DataSet DepositeSlipUnderStopListDALCheque(classDepositeSlipDetails data, string spName)
        {
            DataSet ds = new DataSet();
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@dailyrunstopid", data.dailyrunstopid);
            try
            {
                ds = sqlHelper.executeDataSetSPDB(spName, sp_para);
                errorLogging.logError("CDP Entry DepositeSlipUnderStopListDALCheque Success");
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDP Entry DepositeSlipUnderStopListDALCheque Error : " + ex.Message);
            }
            return ds;
        }

        public DataSet CompletedStopListDAL(classDepositeSlipDetails data, string spName)
        {
            DataSet ds = new DataSet();
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@dailyrunid", data.dailyrunid);
            try
            {
                ds = sqlHelper.executeDataSetSPDB(spName, sp_para);
                errorLogging.logError("CDP Entry CompletedStopListDAL Success");
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDP Entry CompletedStopListDAL Error : " + ex.Message);
            }
            return ds;
        }

        public DataSet getStopClientCodeDataDAL(string spName, string param, string parameterID)
        {
            DataSet ds = new DataSet();
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@" + param + "", parameterID);
            try
            {
                ds = sqlHelper.executeDataSetSPDB(spName, sp_para);
                errorLogging.logError("CDP Entry getStopClientCodeDataDAL Success");
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDP Entry getStopClientCodeDataDAL Error : " + ex.Message);
            }
            return ds;
        }

        public DataSet GetAtmWithdrawalDataForEditDAL(string spName, string param, string parameterID)
        {
            DataSet ds = new DataSet();
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@" + param + "", parameterID);
            try
            {
                ds = sqlHelper.executeDataSetSPDB(spName, sp_para);
                errorLogging.logError("CDP Entry GetAtmWithdrawalDataForEditDAL Success");
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDP Entry GetAtmWithdrawalDataForEditDAL Error : " + ex.Message);
            }
            return ds;
        }

        public DataSet getDataWithoutParameterDAL(string spName)
        {
            DataSet ds = new DataSet();
            SqlParameter[] sqlparams = new SqlParameter[0];
            try
            {
                ds = sqlHelper.executeDataSetSPDB(spName, sqlparams);
                errorLogging.logError("CDP Entry getDataWithoutParameterDAL Success");
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDP Entry getDataWithoutParameterDAL Error : " + ex.Message);
            }
            return ds;
        }
        public static DataTable SetColumnsOrder(DataTable table, params String[] columnNames)
        {
            int columnIndex = 0;
            foreach (var columnName in columnNames)
            {
                table.Columns[columnName].SetOrdinal(columnIndex);
                columnIndex++;
            }
            return table;
        }
        public DataSet getDataWithParameterDAL(string spName, SqlParameter[] parameters)
        {
            using (SqlConnection con = new SqlConnection(Connectionstring))
            {
                using (SqlCommand cmd = new SqlCommand(spName, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = 180;
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    return ds;
                }
            }
        }

        public static DataTable ToDataTable<T>(List<T> items)
        {
            DataTable dataTable = new DataTable(typeof(T).Name);
            PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (PropertyInfo prop in Props)
            {
                dataTable.Columns.Add(prop.Name);
            }

            foreach (T item in items)
            {
                var values = new object[Props.Length];
                for (int i = 0; i < Props.Length; i++)
                {
                    values[i] = Props[i].GetValue(item, null);
                }
                dataTable.Rows.Add(values);
            }
            return dataTable;
        }

        public DataSet getDepositeSlipsDetailsDal(string spName, string dailyrunStopId, string isBrinksIndiaURL)
        {
            DataSet ds = new DataSet();
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@dailyrunStopId", dailyrunStopId);
            //sp_para[1] = new SqlParameter("@isBrinksIndiaURL", isBrinksIndiaURL);
            try
            {
                ds = sqlHelper.executeDataSetSPDB(spName, sp_para);
                errorLogging.logError("CDP Entry getDepositeSlipsDetailsDal Success");
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDP Entry getDepositeSlipsDetailsDal Error : " + ex.Message);
            }
            return ds;
        }

        public DataSet getSignatureDetailsDal(string spName, string dailyrunStopId, string StopClientCodeID, string cdpid)
        {
            DataSet ds = new DataSet();
            SqlParameter[] sp_para = new SqlParameter[3];
            sp_para[0] = new SqlParameter("@dailyrunStopId", dailyrunStopId);
            sp_para[1] = new SqlParameter("@cdpid", cdpid);
            sp_para[2] = new SqlParameter("@stopclientcodeid", StopClientCodeID);
            //sp_para[1] = new SqlParameter("@isBrinksIndiaURL", isBrinksIndiaURL);
            try
            {
                ds = sqlHelper.executeDataSetSPDB(spName, sp_para);
                errorLogging.logError("CDP Entry getDepositeSlipsDetailsDal Success");
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDP Entry getDepositeSlipsDetailsDal Error : " + ex.Message);
            }
            return ds;
        }

        //public List<ImageModel> getSignatureDetailsDal(string spName, string dailyrunStopId, string StopClientCodeID, string cdpid)
        //{
        //    List<ImageModel> image = new List<ImageModel>();
        //    DataSet ds = new DataSet();
        //    SqlConnection con = getConnection();

        //    //SqlParameter[] sp_para = new SqlParameter[1];
        //    //sp_para[0] = new SqlParameter("@dailyrunStopId", dailyrunStopId);
        //    //sp_para[1] = new SqlParameter("@cdpid", cdpid);
        //    con.Open();
        //    SqlCommand cmd = new SqlCommand(spName, con);
        //   // SqlDataReader dr;
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    SqlParameter param;
        //    param = cmd.Parameters.Add("@dailyrunStopId", SqlDbType.BigInt);
        //    param.Value = dailyrunStopId;
        //    param = cmd.Parameters.Add("@cdpid", SqlDbType.VarChar, 50);
        //    param.Value = cdpid;
        //    param = cmd.Parameters.Add("@StopClientCodeID", SqlDbType.Int);
        //    param.Value = StopClientCodeID;
        //    try
        //    {
        //        SqlDataReader dr = cmd.ExecuteReader();
        //        while (dr.Read())
        //        {
        //            image.Add(new ImageModel
        //            {
        //                cdpid = dr["cdpid"].ToString(),
        //                dailyrunStopId = dr["dailyrunStopId"].ToString(),
        //                type = dr["type"].ToString(),
        //                sign = Convert.ToBase64String((byte[])dr["sign"]),
        //                path = dr["path"].ToString(),
        //            });
        //        }
        //        if (con.State == ConnectionState.Open)
        //        {
        //            con.Close();
        //        }

        //        errorLogging.logError("CDP Entry getSignatureDetailsDal Success");
        //    }
        //    catch (Exception ex)
        //    {
        //        errorLogging.logError("CDP Entry getSignatureDetailsDal Error : " + ex.Message);
        //    }
        //    return image;
        //}

        //----25-3-2022 CDP LIST

        public DataSet getCDPListDAL(searchCdplist data, string spName)
        {
            DataSet ds = new DataSet();
            SqlParameter[] sp_para = new SqlParameter[14];
            sp_para[0] = new SqlParameter("@branchids", data.branchid);
            sp_para[1] = new SqlParameter("@billtocustomerid", data.billtocustomerid);
            sp_para[2] = new SqlParameter("@customerid", data.customerid);
            sp_para[3] = new SqlParameter("@stopid", data.stopid);
            sp_para[4] = new SqlParameter("@custstopid", data.custstopid);
            sp_para[5] = new SqlParameter("@stopName", data.stopName);
            sp_para[6] = new SqlParameter("@fromdate", data.fromdate);
            sp_para[7] = new SqlParameter("@todate", data.todate);
            sp_para[8] = new SqlParameter("@depslipno", data.depslipno);
            sp_para[9] = new SqlParameter("@dealercode", (object)data.dealercode ?? "");
            sp_para[10] = new SqlParameter("@sealno", data.sealno);
            sp_para[11] = new SqlParameter("@status", data.status);
            sp_para[12] = new SqlParameter("@discrepancyEntry", data.discrepancyEntry);
            sp_para[13] = new SqlParameter("@stoptype", data.stoptype);
            try
            {
                ds = sqlHelper.executeDataSetSPDB(spName, sp_para);
                errorLogging.logError("CDP List getCDPListDAL Success");
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDP Entry getServiceCustomerListDAL Error : " + ex.Message);
            }
            return ds;
        }


        public DataSet getServiceCustomerListDAL_new(searchCdpStop_new data, string spName)
        {
            string flag = "Edit";
            DataSet ds = new DataSet();
            SqlParameter[] sp_para = new SqlParameter[10];
            sp_para[0] = new SqlParameter("@branchid", data.branchid);
            sp_para[1] = new SqlParameter("@billtocustomerid", data.billtocustomerid);
            sp_para[2] = new SqlParameter("@customerid", data.customerid);
            sp_para[3] = new SqlParameter("@pickupdate", data.pickupdate);
            sp_para[4] = new SqlParameter("@dailyrunid", data.dailyrunid == "0" ? DBNull.Value : (object)data.dailyrunid);
            sp_para[5] = new SqlParameter("@stopName", data.stopName);
            sp_para[6] = new SqlParameter("@depslipno", data.depslipno);
            sp_para[7] = new SqlParameter("@scratchcardno", data.scratchcardno);
            sp_para[8] = new SqlParameter("@flag", string.IsNullOrEmpty(data.cdpid) ? data.flag : flag);
            sp_para[9] = new SqlParameter("@cdpid", data.cdpid);
            try
            {
                errorLogging.logError("CDP Entry getServiceCustomerListDAL_new Date " + data.pickupdate);
                ds = sqlHelper.executeDataSetSPDB(spName, sp_para);
                errorLogging.logError("CDP Entry getServiceCustomerListDAL_new Success");
            }
            catch (Exception ex)
            {

                errorLogging.logError("CDP Entry getServiceCustomerListDAL_new Error : " + ex.Message + " " + ex.InnerException);
                throw;
            }
            return ds;
        }

        public AdhocChargesModel SaveAdhocChargesDAL(AdhocChargesModel model)
        {
            SqlConnection sqlcon = getConnection();
            if (sqlcon.State == ConnectionState.Closed)
            {
                sqlcon.Open();
            }
            SqlCommand cmd = new SqlCommand("uspInsertUpdateBurialCharges_ADHOCBILLING", sqlcon);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@dailyrunstopid", model.DailyRunStopId);
            cmd.Parameters.AddWithValue("@cdpid", model.CdpId);
            cmd.Parameters.AddWithValue("@stopid", model.StopId);
            cmd.Parameters.AddWithValue("@transitCharge", model.TransitCharge);

            cmd.Parameters.AddWithValue("@IssuableBurial500P", model.IssuableBurial500P);
            cmd.Parameters.AddWithValue("@IssuableBurial200P", model.IssuableBurial200P);
            cmd.Parameters.AddWithValue("@IssuableBurial100P", model.IssuableBurial100P);

            cmd.Parameters.AddWithValue("@BurialRate500", model.BurialRate500);
            cmd.Parameters.AddWithValue("@BurialRate200", model.BurialRate200);
            cmd.Parameters.AddWithValue("@BurialRate100", model.BurialRate100);
            cmd.Parameters.AddWithValue("@BurialTotal500", model.BurialTotal500);
            cmd.Parameters.AddWithValue("@BurialTotal200", model.BurialTotal200);
            cmd.Parameters.AddWithValue("@BurialTotal100", model.BurialTotal100);
            cmd.Parameters.AddWithValue("@BurialRatePer100", model.BurialRatePer100);

            cmd.Parameters.AddWithValue("@ConversionNIper500P", model.ConversionNIper500P);
            cmd.Parameters.AddWithValue("@ConversionNIper200P", model.ConversionNIper200P);
            cmd.Parameters.AddWithValue("@ConversionNIper100P", model.ConversionNIper100P);
            cmd.Parameters.AddWithValue("@ConversionNIper50P", model.ConversionNIper50P);
            cmd.Parameters.AddWithValue("@ConversionNIper20P", model.ConversionNIper20P);
            cmd.Parameters.AddWithValue("@ConversionNIper10P", model.ConversionNIper10P);
            cmd.Parameters.AddWithValue("@ConversionNIper5P", model.ConversionNIper5P);
            cmd.Parameters.AddWithValue("@ConversionNIper2P", model.ConversionNIper2P);
            cmd.Parameters.AddWithValue("@PercentageRateNI", model.PercentageRateNI);

            cmd.Parameters.AddWithValue("@ConversionNITotal500P", model.ConversionNITotal500P);
            cmd.Parameters.AddWithValue("@ConversionNITotal200P", model.ConversionNITotal200P);
            cmd.Parameters.AddWithValue("@ConversionNITotal100P", model.ConversionNITotal100P);
            cmd.Parameters.AddWithValue("@ConversionNITotal50P", model.ConversionNITotal50P);
            cmd.Parameters.AddWithValue("@ConversionNITotal20P", model.ConversionNITotal20P);
            cmd.Parameters.AddWithValue("@ConversionNITotal10P", model.ConversionNITotal10P);
            cmd.Parameters.AddWithValue("@ConversionNITotal5P", model.ConversionNITotal5P);
            cmd.Parameters.AddWithValue("@ConversionNITotal2P", model.ConversionNITotal2P);

            cmd.Parameters.AddWithValue("@ConversionIssuablePer100P", model.ConversionIssuablePer100P);
            cmd.Parameters.AddWithValue("@ConversionIssuablePer50P", model.ConversionIssuablePer50P);
            cmd.Parameters.AddWithValue("@ConversionIssuablePer20P", model.ConversionIssuablePer20P);
            cmd.Parameters.AddWithValue("@ConversionIssuablePer10P", model.ConversionIssuablePer10P);
            cmd.Parameters.AddWithValue("@ConversionIssuablePer5P", model.ConversionIssuablePer5P);
            cmd.Parameters.AddWithValue("@ConversionIssuablePer2P", model.ConversionIssuablePer2P);
            cmd.Parameters.AddWithValue("@ConversionIssuablePer20C", model.ConversionIssuablePer20C);
            cmd.Parameters.AddWithValue("@ConversionIssuablePer10C", model.ConversionIssuablePer10C);
            cmd.Parameters.AddWithValue("@ConversionIssuablePer5C", model.ConversionIssuablePer5C);
            cmd.Parameters.AddWithValue("@ConversionIssuablePer2C", model.ConversionIssuablePer2C);
            cmd.Parameters.AddWithValue("@ConversionIssuablePer1C", model.ConversionIssuablePer1C);
            cmd.Parameters.AddWithValue("@ConversionIssuableRate", model.ConversionIssuableRate);

            cmd.Parameters.AddWithValue("@ConversionIssuableTotal100P", model.ConversionIssuableTotal100P);
            cmd.Parameters.AddWithValue("@ConversionIssuableTotal50P", model.ConversionIssuableTotal50P);
            cmd.Parameters.AddWithValue("@ConversionIssuableTotal20P", model.ConversionIssuableTotal20P);
            cmd.Parameters.AddWithValue("@ConversionIssuableTotal10P", model.ConversionIssuableTotal10P);
            cmd.Parameters.AddWithValue("@ConversionIssuableTotal5P", model.ConversionIssuableTotal5P);
            cmd.Parameters.AddWithValue("@ConversionIssuableTotal2P", model.ConversionIssuableTotal2P);
            cmd.Parameters.AddWithValue("@ConversionIssuableTotal20C", model.ConversionIssuableTotal20C);
            cmd.Parameters.AddWithValue("@ConversionIssuableTotal10C", model.ConversionIssuableTotal10C);
            cmd.Parameters.AddWithValue("@ConversionIssuableTotal5C", model.ConversionIssuableTotal5C);
            cmd.Parameters.AddWithValue("@ConversionIssuableTotal2C", model.ConversionIssuableTotal2C);
            cmd.Parameters.AddWithValue("@ConversionIssuableTotal1C", model.ConversionIssuableTotal1C);

            cmd.Parameters.AddWithValue("@Denomination2000", model.Denomination2000);
            cmd.Parameters.AddWithValue("@Denomination500", model.Denomination500);
            cmd.Parameters.AddWithValue("@Denomination200", model.Denomination200);
            cmd.Parameters.AddWithValue("@Denomination100", model.Denomination100);
            cmd.Parameters.AddWithValue("@Denomination50", model.Denomination50);
            cmd.Parameters.AddWithValue("@Denomination20", model.Denomination20);
            cmd.Parameters.AddWithValue("@Denomination10", model.Denomination10);
            cmd.Parameters.AddWithValue("@Denomination5", model.Denomination5);
            cmd.Parameters.AddWithValue("@Denomination2", model.Denomination2);
            cmd.Parameters.AddWithValue("@Denomination1", model.Denomination1);
            cmd.Parameters.AddWithValue("@PickupAmount", model.PickupAmount);
            cmd.Parameters.AddWithValue("@ConversionNIAMT500", model.ConversionNIAMT500);
            cmd.Parameters.AddWithValue("@ConversionNIAMT200", model.ConversionNIAMT200);
            cmd.Parameters.AddWithValue("@ConversionNIAMT100", model.ConversionNIAMT100);
            cmd.Parameters.AddWithValue("@ConversionNIAMT50", model.ConversionNIAMT50);
            cmd.Parameters.AddWithValue("@ConversionNIAMT20", model.ConversionNIAMT20);
            cmd.Parameters.AddWithValue("@ConversionNIAMT10", model.ConversionNIAMT10);
            cmd.Parameters.AddWithValue("@ConversionNIAMT5", model.ConversionNIAMT5);
            cmd.Parameters.AddWithValue("@ConversionNIAMT2", model.ConversionNIAMT2);

            cmd.Parameters.AddWithValue("@ConversionIssuableAMT100", model.ConversionIssuableAMT100);
            cmd.Parameters.AddWithValue("@ConversionIssuableAMT50", model.ConversionIssuableAMT50);
            cmd.Parameters.AddWithValue("@ConversionIssuableAMT20", model.ConversionIssuableAMT20);
            cmd.Parameters.AddWithValue("@ConversionIssuableAMT10", model.ConversionIssuableAMT10);
            cmd.Parameters.AddWithValue("@ConversionIssuableAMT5", model.ConversionIssuableAMT5);
            cmd.Parameters.AddWithValue("@ConversionIssuableAMT2", model.ConversionIssuableAMT2);
            cmd.Parameters.AddWithValue("@ConversionNI100", model.ConversionNI100);

            cmd.Parameters.AddWithValue("@ConversionChargeIss100", model.ConversionChargeIss100);
            cmd.Parameters.AddWithValue("@ConversionChargeIss50", model.ConversionChargeIss50);
            cmd.Parameters.AddWithValue("@ConversionChargeIss20", model.ConversionChargeIss20);
            cmd.Parameters.AddWithValue("@ConversionChargeIss10", model.ConversionChargeIss10);
            cmd.Parameters.AddWithValue("@ConversionChargeIss5", model.ConversionChargeIss5);
            cmd.Parameters.AddWithValue("@ConversionChargeIss2", model.ConversionChargeIss2);
            cmd.Parameters.AddWithValue("@ConversionChargeIss20Coin", model.ConversionChargeIss20Coin);
            cmd.Parameters.AddWithValue("@ConversionChargeIss10Coin", model.ConversionChargeIss10Coin);
            cmd.Parameters.AddWithValue("@ConversionChargeIss5Coin", model.ConversionChargeIss5Coin);
            cmd.Parameters.AddWithValue("@ConversionChargeIss2Coin", model.ConversionChargeIss2Coin);
            cmd.Parameters.AddWithValue("@ConversionChargeIss1Coin", model.ConversionChargeIss1Coin);

            cmd.Parameters.AddWithValue("@CustomerSolId", model.CustomerSolId ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@BurialTotal", model.BurialTotal);
            cmd.Parameters.AddWithValue("@ConversionNITotal", model.ConversionNITotal);
            cmd.Parameters.AddWithValue("@ConversionIssuableTotal", model.ConversionIssuableTotal);
            cmd.Parameters.AddWithValue("@TotalCharge", model.TotalCharge);
            cmd.Parameters.AddWithValue("@mode", model.mode);
            cmd.Parameters.AddWithValue("@AdhocID", model.AdhocId);
            cmd.Parameters.AddWithValue("@dailyrunid", model.DailyRunId);
            cmd.Parameters.AddWithValue("@Amount", model.Amount);
            cmd.Parameters.AddWithValue("@FromLocation", model.fromlocation);
            cmd.Parameters.AddWithValue("@ToLocation", model.tolocation);
            cmd.Parameters.AddWithValue("@addedby", SessionParam.UserID);

            SqlParameter retStatus = new SqlParameter("@retStatus", SqlDbType.VarChar, 240);
            retStatus.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(retStatus);
            SqlParameter RetMessage = new SqlParameter("@retMessage", SqlDbType.VarChar, 4000);
            RetMessage.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(RetMessage);
            bool isMailSent = false;
            string mailError = "";
            string mailRecipients = "";
            try
            {
                cmd.ExecuteNonQuery();
                model.RetMessage = Convert.ToString(cmd.Parameters["@retMessage"].Value);
                model.RetValue = Convert.ToString(cmd.Parameters["@retStatus"].Value);
                try
                {
                    if (model.RetValue == "Success")
                    {

                        string subject = "Adhoc CPC Charge Saved Successfully";

                        string body =
                        "Dear Sir/Madam,<br/><br/>" +
                        "Stop ID: " + model.StopName + " created successfully by user.<br/><br/>" +

                        "<table border='1' cellpadding='5' cellspacing='0'>" +
                        "<tr><th>Stop Name</th><th>Date</th><th>Branch</th><th>Bank</th><th>Amount</th></tr>" +
                        "<tr>" +
                        "<td>" + model.StopName + "</td>" +
                        "<td>" + model.TransitDate + "</td>" +
                        "<td>" + model.Branch + "</td>" +
                        "<td>" + model.Bank + "</td>" +
                        "<td>" + model.TotalCharge + "</td>" +
                        "</tr></table><br/><br/>" +

                        "Regards,<br/>" +
                        "Brinks India Pvt. Ltd.<br/><br/>" +
                        "This is an automatically generated email – please do not reply to it.";


                        try
                        {
                            List<string> emailList = GetAdhocMailRecipients();

                            if (emailList.Count > 0)
                            {
                                SendMail(subject, body, emailList);
                                isMailSent = true;
                                mailRecipients = string.Join(", ", emailList);
                            }
                        }
                        catch (Exception ex)
                        {
                            mailError = ex.Message;
                        }

                    }
                }
                catch (Exception ex)
                {
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("AdhocChargesModel Exception caught: {0}", ex.Message);
                model.RetValue = "FAILURE";
                model.RetMessage = Convert.ToString(ex.Message);
            }
            if (sqlcon.State == ConnectionState.Open)
            {
                sqlcon.Close();
            }
            if (model.RetValue == "Success")
            {
                if (isMailSent)
                {
                    model.RetMessage = "Record Approved successfully and mail sent to: " + mailRecipients;
                }
                else if (string.IsNullOrEmpty(mailRecipients))
                {
                    model.RetMessage = "Record Approved successfully, but mail could not be sent because Email ID is not mapped.";
                }
                else
                {
                    model.RetMessage = "Record Approved successfully, but mail could not be sent due to some technical issue.";
                }
            }
            return model;
        }
        public AdhocChargesModel GetDailyRunsStopDetailsDAL(string AdhocId)
        {
            AdhocChargesModel model = null;

            SqlConnection sqlcon = getConnection();
            using (SqlCommand cmd = new SqlCommand("uspGetDailyRunsStopDetails_ADHOCBILLING", sqlcon))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AdhocId", AdhocId);

                if (sqlcon.State == ConnectionState.Closed)
                {
                    sqlcon.Open();
                }
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        model = new AdhocChargesModel
                        {
                            DailyRunStopId = Convert.ToInt32(reader["DailyRunsTopId"]),
                            CdpId = Convert.ToString(reader["CdpId"]),
                            StopId = Convert.ToString(reader["StopId"]),
                            TransitCharge = Convert.ToInt32(reader["TransitCharge"]),
                            IssuableBurial500P = Convert.ToInt32(reader["IssuableBurial500P"]),
                            IssuableBurial200P = Convert.ToInt32(reader["IssuableBurial200P"]),
                            IssuableBurial100P = Convert.ToInt32(reader["IssuableBurial100P"]),
                            BurialRate500 = Convert.ToDecimal(reader["BurialRate500"]),
                            BurialRate200 = Convert.ToDecimal(reader["BurialRate200"]),
                            BurialRate100 = Convert.ToDecimal(reader["BurialRate100"]),
                            BurialTotal500 = Convert.ToDecimal(reader["BurialTotal500"]),
                            BurialTotal200 = Convert.ToDecimal(reader["BurialTotal200"]),
                            BurialTotal100 = Convert.ToDecimal(reader["BurialTotal100"]),
                            BurialRatePer100 = Convert.ToDecimal(reader["BurialRatePer100"]),
                            ConversionNIper500P = Convert.ToDecimal(reader["ConversionNIper500P"]),
                            ConversionNIper200P = Convert.ToDecimal(reader["ConversionNIper200P"]),
                            ConversionNIper100P = Convert.ToDecimal(reader["ConversionNIper100P"]),
                            ConversionNIper50P = Convert.ToDecimal(reader["ConversionNIper50P"]),
                            ConversionNIper20P = Convert.ToDecimal(reader["ConversionNIper20P"]),
                            ConversionNIper10P = Convert.ToDecimal(reader["ConversionNIper10P"]),
                            ConversionNIper5P = Convert.ToDecimal(reader["ConversionNIper5P"]),
                            ConversionNIper2P = Convert.ToDecimal(reader["ConversionNIper2P"]),
                            PercentageRateNI = Convert.ToDecimal(reader["PercentageRateNI"]),
                            ConversionNITotal500P = Convert.ToDecimal(reader["ConversionNITotal500P"]),
                            ConversionNITotal200P = Convert.ToDecimal(reader["ConversionNITotal200P"]),
                            ConversionNITotal100P = Convert.ToDecimal(reader["ConversionNITotal100P"]),
                            ConversionNITotal50P = Convert.ToDecimal(reader["ConversionNITotal50P"]),
                            ConversionNITotal20P = Convert.ToDecimal(reader["ConversionNITotal20P"]),
                            ConversionNITotal10P = Convert.ToDecimal(reader["ConversionNITotal10P"]),
                            ConversionNITotal5P = Convert.ToDecimal(reader["ConversionNITotal5P"]),
                            ConversionNITotal2P = Convert.ToDecimal(reader["ConversionNITotal2P"]),
                            ConversionIssuablePer100P = Convert.ToDecimal(reader["ConversionIssuablePer100P"]),
                            ConversionIssuablePer50P = Convert.ToDecimal(reader["ConversionIssuablePer50P"]),
                            ConversionIssuablePer20P = Convert.ToDecimal(reader["ConversionIssuablePer20P"]),
                            ConversionIssuablePer10P = Convert.ToDecimal(reader["ConversionIssuablePer10P"]),
                            ConversionIssuablePer5P = Convert.ToDecimal(reader["ConversionIssuablePer5P"]),
                            ConversionIssuablePer2P = Convert.ToDecimal(reader["ConversionIssuablePer2P"]),
                            ConversionIssuablePer20C = Convert.ToDecimal(reader["ConversionIssuablePer20C"]),
                            ConversionIssuablePer10C = Convert.ToDecimal(reader["ConversionIssuablePer10C"]),
                            ConversionIssuablePer5C = Convert.ToDecimal(reader["ConversionIssuablePer5C"]),
                            ConversionIssuablePer2C = Convert.ToDecimal(reader["ConversionIssuablePer2C"]),
                            ConversionIssuablePer1C = Convert.ToDecimal(reader["ConversionIssuablePer1C"]),
                            ConversionIssuableTotal100P = Convert.ToDecimal(reader["ConversionIssuableTotal100P"]),
                            ConversionIssuableTotal50P = Convert.ToDecimal(reader["ConversionIssuableTotal50P"]),
                            ConversionIssuableTotal20P = Convert.ToDecimal(reader["ConversionIssuableTotal20P"]),
                            ConversionIssuableTotal10P = Convert.ToDecimal(reader["ConversionIssuableTotal10P"]),
                            ConversionIssuableTotal5P = Convert.ToDecimal(reader["ConversionIssuableTotal5P"]),
                            ConversionIssuableTotal2P = Convert.ToDecimal(reader["ConversionIssuableTotal2P"]),
                            ConversionIssuableTotal20C = Convert.ToDecimal(reader["ConversionIssuableTotal20C"]),
                            ConversionIssuableTotal10C = Convert.ToDecimal(reader["ConversionIssuableTotal10C"]),
                            ConversionIssuableTotal5C = Convert.ToDecimal(reader["ConversionIssuableTotal5C"]),
                            ConversionIssuableTotal2C = Convert.ToDecimal(reader["ConversionIssuableTotal2C"]),
                            ConversionIssuableTotal1C = Convert.ToDecimal(reader["ConversionIssuableTotal1C"]),
                            ConversionIssuableRate = Convert.ToDecimal(reader["ConversionIssuableRate"]),
                            Denomination2000 = Convert.ToInt32(reader["Denomination2000"]),
                            Denomination500 = Convert.ToInt32(reader["Denomination500"]),
                            Denomination200 = Convert.ToInt32(reader["Denomination200"]),
                            Denomination100 = Convert.ToInt32(reader["Denomination100"]),
                            Denomination50 = Convert.ToInt32(reader["Denomination50"]),
                            Denomination20 = Convert.ToInt32(reader["Denomination20"]),
                            Denomination10 = Convert.ToInt32(reader["Denomination10"]),
                            Denomination5 = Convert.ToInt32(reader["Denomination5"]),
                            Denomination2 = Convert.ToInt32(reader["Denomination2"]),
                            Denomination1 = Convert.ToInt32(reader["Denomination1"]),
                            PickupAmount = Convert.ToInt32(reader["PickupAmount"]),
                            ConversionNIAMT500 = Convert.ToInt32(reader["ConversionNIAMT500"]),
                            ConversionNIAMT200 = Convert.ToInt32(reader["ConversionNIAMT200"]),
                            ConversionNIAMT100 = Convert.ToInt32(reader["ConversionNIAMT100"]),
                            ConversionNIAMT50 = Convert.ToInt32(reader["ConversionNIAMT50"]),
                            ConversionNIAMT20 = Convert.ToInt32(reader["ConversionNIAMT20"]),
                            ConversionNIAMT10 = Convert.ToInt32(reader["ConversionNIAMT10"]),
                            ConversionNIAMT5 = Convert.ToInt32(reader["ConversionNIAMT5"]),
                            ConversionNIAMT2 = Convert.ToInt32(reader["ConversionNIAMT2"]),
                            ConversionIssuableAMT100 = Convert.ToInt32(reader["ConversionIssuableAMT100"]),
                            ConversionIssuableAMT50 = Convert.ToInt32(reader["ConversionIssuableAMT50"]),
                            ConversionIssuableAMT20 = Convert.ToInt32(reader["ConversionIssuableAMT20"]),
                            ConversionIssuableAMT10 = Convert.ToInt32(reader["ConversionIssuableAMT10"]),
                            ConversionIssuableAMT5 = Convert.ToInt32(reader["ConversionIssuableAMT5"]),
                            ConversionIssuableAMT2 = Convert.ToInt32(reader["ConversionIssuableAMT2"]),
                            ConversionNI100 = Convert.ToInt32(reader["ConversionNI100"]),
                            CustomerSolId = reader["CustomerSolId"].ToString(),
                            BurialTotal = Convert.ToDecimal(reader["BurialTotal"]),
                            ConversionNITotal = Convert.ToDecimal(reader["ConversionNITotal"]),
                            ConversionIssuableTotal = Convert.ToDecimal(reader["ConversionIssuableTotal"]),
                            TotalCharge = Convert.ToDecimal(reader["TotalCharge"]),
                            ConversionChargeIss100 = Convert.ToDecimal(reader["ConversionChargeIss100"]),
                            ConversionChargeIss50 = Convert.ToDecimal(reader["ConversionChargeIss50"]),
                            ConversionChargeIss20 = Convert.ToDecimal(reader["ConversionChargeIss20"]),
                            ConversionChargeIss10 = Convert.ToDecimal(reader["ConversionChargeIss10"]),
                            ConversionChargeIss5 = Convert.ToDecimal(reader["ConversionChargeIss5"]),
                            ConversionChargeIss2 = Convert.ToDecimal(reader["ConversionChargeIss2"]),
                            ConversionChargeIss20Coin = Convert.ToDecimal(reader["ConversionChargeIss20Coin"]),
                            ConversionChargeIss10Coin = Convert.ToDecimal(reader["ConversionChargeIss10Coin"]),
                            ConversionChargeIss5Coin = Convert.ToDecimal(reader["ConversionChargeIss5Coin"]),
                            ConversionChargeIss2Coin = Convert.ToDecimal(reader["ConversionChargeIss2Coin"]),
                            ConversionChargeIss1Coin = Convert.ToDecimal(reader["ConversionChargeIss1Coin"])
                        };
                    }
                }
            }
            if (sqlcon.State == ConnectionState.Open)
            {
                sqlcon.Close();
            }
            return model;
        }
        public int InsertFileUpload(string filename, string originalFileName, string filePath, long adhocId)
        {
            int newId = 0;
            SqlConnection sqlcon = getConnection();
            {
                using (SqlCommand cmd = new SqlCommand("usp_InsertFileUploadAdhoc", sqlcon))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Filename", filename);
                    cmd.Parameters.AddWithValue("@OriginalFileName", originalFileName);
                    cmd.Parameters.AddWithValue("@FilePath", filePath);
                    cmd.Parameters.AddWithValue("@AdhocId", adhocId);

                    sqlcon.Open();
                    newId = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            return newId;
        }
        public AdhocChargesModel ApprovedAdhocChargesDAL(AdhocChargesModel model)
        {
            SqlConnection sqlcon = getConnection();
            if (sqlcon.State == ConnectionState.Closed)
            {
                sqlcon.Open();
            }
            SqlCommand cmd = new SqlCommand("uspUpdateBMApproved_ADHOCBILLING", sqlcon);
            cmd.CommandType = CommandType.StoredProcedure;
            {
                cmd.Parameters.AddWithValue("@dailyrunstopid", model.DailyRunStopId);
                cmd.Parameters.AddWithValue("@cdpid", model.CdpId);
                cmd.Parameters.AddWithValue("@stopid", model.StopId);
                cmd.Parameters.AddWithValue("@AdhocId", model.AdhocId);
                cmd.Parameters.AddWithValue("@ApprovedBy", model.ApprovedBy);
                cmd.Parameters.AddWithValue("@addedby", SessionParam.UserID);
                SqlParameter retStatus = new SqlParameter("@retStatus", SqlDbType.VarChar, 240);
                retStatus.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(retStatus);
                SqlParameter RetMessage = new SqlParameter("@retMessage", SqlDbType.VarChar, 4000);
                RetMessage.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(RetMessage);
                bool isMailSent = false;
                string mailError = "";
                string mailRecipients = "";
                try
                {
                    cmd.ExecuteNonQuery();
                    model.RetMessage = Convert.ToString(cmd.Parameters["@retMessage"].Value);
                    model.RetValue = Convert.ToString(cmd.Parameters["@retStatus"].Value);
                    try
                    {
                        string stopName = "";

                        using (SqlCommand stopCmd = new SqlCommand(
                               "SELECT StopName FROM t_stop WHERE StopId = @StopId", sqlcon))
                        {
                            stopCmd.Parameters.AddWithValue("@StopId", model.StopId);

                            object result = stopCmd.ExecuteScalar();
                            if (result != null && result != DBNull.Value)
                                stopName = result.ToString();
                        }
                        if (model.RetValue == "Success")
                        {

                            string subject = "Adhoc CPC Charge Saved Successfully";

                            string body =
                             "Dear Sir/Madam,<br/><br/>" +
                             "Stop ID: " + stopName + " Adhoc CPC Charge Approved By Approval.<br/><br/>" +

                             "<table border='1' cellpadding='5' cellspacing='0'>" +
                             "<tr><th>Stop Name</th><th>Date</th><th>Branch</th><th>Bank</th></tr>" +
                             "<tr>" +
                             "<td>" + stopName + "</td>" +
                             "<td>" + model.TransitDate + "</td>" +
                             "<td>" + model.Branch + "</td>" +
                             "<td>" + model.Bank + "</td>" +

                             "</tr></table><br/><br/>" +

                             "Regards,<br/>" +
                             "Brinks India Pvt. Ltd.<br/><br/>" +
                             "This is an automatically generated email – please do not reply to it.";




                            try
                            {
                                List<string> emailList = GetAdhocMailRecipientsForApproval();

                                if (emailList.Count > 0)
                                {
                                    SendMail(subject, body, emailList);
                                    isMailSent = true;
                                    mailRecipients = string.Join(", ", emailList);
                                }
                            }
                            catch (Exception ex)
                            {
                                mailError = ex.Message;
                            }

                        }
                    }
                    catch (Exception ex)
                    {
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("AdhocChargesModel Exception caught: {0}", ex.Message);
                    model.RetValue = "FAILURE";
                    model.RetMessage = Convert.ToString(ex.Message);
                }
                if (sqlcon.State == ConnectionState.Open)
                {
                    sqlcon.Close();
                }
                if (model.RetValue == "Success" && model.ApprovedBy == "BMApproved")
                {
                    if (isMailSent)
                    {
                        model.RetMessage = "Record Approved successfully and mail sent to: " + mailRecipients;
                    }
                    else if (string.IsNullOrEmpty(mailRecipients))
                    {
                        model.RetMessage = "Record Approved successfully, but mail could not be sent because Email ID is not mapped.";
                    }
                    else
                    {
                        model.RetMessage = "Record Approved successfully, but mail could not be sent due to some technical issue.";
                    }
                }

                return model;
            }

        }

        public RejectionModel SubmitRejectionDAL(RejectionModel model)
        {
            SqlConnection sqlcon = getConnection();
            if (sqlcon.State == ConnectionState.Closed)
            {
                sqlcon.Open();
            }
            SqlCommand cmd = new SqlCommand("uspRejectAdhocCharge_ADHOCBILLING", sqlcon);
            cmd.CommandType = CommandType.StoredProcedure;
            {
                cmd.Parameters.AddWithValue("@dailyrunstopid", model.DailyRunStopId);
                cmd.Parameters.AddWithValue("@cdpid", model.CdpId);
                cmd.Parameters.AddWithValue("@stopid", model.StopId);
                cmd.Parameters.AddWithValue("@AdhocId", model.AdhocId);
                cmd.Parameters.AddWithValue("@addedby", SessionParam.UserID);
                cmd.Parameters.AddWithValue("@rejectedreason", model.Comment);
                cmd.Parameters.AddWithValue("@rejectedreasonid", model.ReasonId);
                SqlParameter retStatus = new SqlParameter("@retStatus", SqlDbType.VarChar, 240);
                retStatus.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(retStatus);
                SqlParameter RetMessage = new SqlParameter("@retMessage", SqlDbType.VarChar, 4000);
                RetMessage.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(RetMessage);
                //for email send
                bool isMailSent = false;
                string mailError = "";
                string mailRecipients = "";
                string stopName = "";
                try
                {

                    cmd.ExecuteNonQuery();
                    model.RetMessage = Convert.ToString(cmd.Parameters["@retMessage"].Value);
                    model.RetValue = Convert.ToString(cmd.Parameters["@retStatus"].Value);
                    try
                    {


                        using (SqlCommand stopCmd = new SqlCommand(
                               "SELECT StopName FROM t_stop WHERE StopId = @StopId", sqlcon))
                        {
                            stopCmd.Parameters.AddWithValue("@StopId", model.StopId);

                            object result = stopCmd.ExecuteScalar();
                            if (result != null && result != DBNull.Value)
                                stopName = result.ToString();
                        }
                        if (model.RetValue == "Success")
                        {

                            string subject = "Remittance Charge Rejected By Approval";

                            string body =
                            "Dear Sir/Madam,<br/><br/>" +
                            "Stop ID: " + stopName + " Remittance Charge Rejected By Approval.<br/><br/>" +

                            "<table border='1' cellpadding='5' cellspacing='0'>" +
                            "<tr><th>Stop Name</th><th>Date</th><th>Branch</th><th>Bank</th><th>Amount</th></tr>" +
                            "<tr>" +
                            "<td>" + stopName + "</td>" +
                            "<td>" + model.TransitDate + "</td>" +
                            "<td>" + model.Branch + "</td>" +
                            "<td>" + model.Bank + "</td>" +
                            "<td>" + model.Amount + "</td>" +
                            "</tr></table><br/><br/>" +

                            "Regards,<br/>" +
                            "Brinks India Pvt. Ltd.<br/><br/>" +
                            "This is an automatically generated email – please do not reply to it.";


                            try
                            {
                                List<string> emailList = GetAdhocMailRecipientsForReject(model.AdhocId);

                                if (emailList.Count > 0)
                                {
                                    SendMail(subject, body, emailList);
                                    isMailSent = true;
                                    mailRecipients = string.Join(", ", emailList);
                                }
                            }
                            catch (Exception ex)
                            {
                                mailError = ex.Message;
                            }

                        }
                    }
                    catch (Exception ex)
                    {
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("RejectionModel Exception caught: {0}", ex.Message);
                    model.RetValue = "FAILURE";
                    model.RetMessage = Convert.ToString(ex.Message);
                }
                if (sqlcon.State == ConnectionState.Open)
                {
                    sqlcon.Close();
                }
                if (model.RetValue == "Success")
                {
                    if (isMailSent)
                    {
                        model.RetMessage = "Record Approved successfully and mail sent to: " + mailRecipients;
                    }
                    else if (string.IsNullOrEmpty(mailRecipients))
                    {
                        model.RetMessage = "Record Approved successfully, but mail could not be sent because Email ID is not mapped.";
                    }
                    else
                    {
                        model.RetMessage = "Record Approved successfully, but mail could not be sent due to some technical issue.";
                    }
                }
                return model;
            }

        }


        //Remidance
        public AdhocBillingRemidance SaveRemInterFixedChargesDAL(AdhocBillingRemidance model)
        {
            SqlConnection sqlcon = getConnection();
            if (sqlcon.State == ConnectionState.Closed)
            {
                sqlcon.Open();
            }
            SqlCommand cmd = new SqlCommand("uspInsertUpdateRemidance_ADHOCBILLING", sqlcon);
            cmd.CommandType = CommandType.StoredProcedure;
            {
                cmd.Parameters.AddWithValue("@dailyrunstopid", model.DailyRunStopId);
                cmd.Parameters.AddWithValue("@cdpid", model.CdpId);
                cmd.Parameters.AddWithValue("@stopid", model.StopId);
                cmd.Parameters.AddWithValue("@CityType", model.CityType ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@ChargeType", model.ChargeType ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@FixedCharge", model.FixedCharge);
                cmd.Parameters.AddWithValue("@UptoKM", model.UptoKM);
                cmd.Parameters.AddWithValue("@UPtoHours", model.UptoHours);
                cmd.Parameters.AddWithValue("@TollCharge", model.TollCharge);
                cmd.Parameters.AddWithValue("@KMStart", model.KMStart);
                cmd.Parameters.AddWithValue("@KMEnd", model.KMEnd);
                cmd.Parameters.AddWithValue("@TotalKM", model.TotalKM);
                cmd.Parameters.AddWithValue("@ExtraKM", model.ExtraKM);
                cmd.Parameters.AddWithValue("@RatePerKM", model.RatePerKM);
                cmd.Parameters.AddWithValue("@KMCharge", model.KMCharge);
                cmd.Parameters.AddWithValue("@StartTime", (object)model.StartTime ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@EndTime", (object)model.EndTime ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@TravelTime", (object)model.TravelTime ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@OTHours", model.OTHours);
                cmd.Parameters.AddWithValue("@PerHoursOTCharge", (object)model.PerHoursOTCharge ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@TotalOTCharge", model.TotalOTCharge);
                cmd.Parameters.AddWithValue("@NightCharge", model.NightCharge);
                cmd.Parameters.AddWithValue("@TotalFixedCharge", model.FixedCharge);
                cmd.Parameters.AddWithValue("@TotalTollCharge", model.TollCharge);
                cmd.Parameters.AddWithValue("@TotalKMCharge", model.KMCharge);
                cmd.Parameters.AddWithValue("@RemTotalOTCharge", model.TotalOTCharge);
                cmd.Parameters.AddWithValue("@TotalextrakmCharge", model.extrakmcharge);
                //cmd.Parameters.AddWithValue("@TotalRemCharge", model.FixedCharge + model.TollCharge + model.KMCharge + model.TotalOTCharge + model.NightCharge + model.extrakmcharge + model.othourscharge);
                cmd.Parameters.AddWithValue("@RemType", model.RemType);
                cmd.Parameters.AddWithValue("@perkmrate", model.perkmrate);
                cmd.Parameters.AddWithValue("@extrakmrate", model.extrakmrate);
                cmd.Parameters.AddWithValue("@extrakmcharge", model.extrakmcharge);
                cmd.Parameters.AddWithValue("@othourscharge", model.othourscharge);
                cmd.Parameters.AddWithValue("@StartDate", (object)model.StartDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@EndDate", (object)model.EndDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Requestedbank", model.Reqbranchstate);
                cmd.Parameters.AddWithValue("@Requestbybankbranch", model.Reqbybankbranch);
                cmd.Parameters.AddWithValue("@EmailID", model.EmailId);
                cmd.Parameters.AddWithValue("@MobileNo", model.Mobileno);
                cmd.Parameters.AddWithValue("@BillingAddress", model.Billingaddress);
                cmd.Parameters.AddWithValue("@BillingBranchName", model.BillingBranchName);
                cmd.Parameters.AddWithValue("@BillingBranchSOLID", model.Billingbranchsolid);
                cmd.Parameters.AddWithValue("@Permitpaid", model.Permitpaid);
                cmd.Parameters.AddWithValue("@mode", model.Mode);
                cmd.Parameters.AddWithValue("@AdhocID", model.AdhocId);
                cmd.Parameters.AddWithValue("@Amount", model.Amount);
                cmd.Parameters.AddWithValue("@adhoc_requestno", model.adhoc_requestno);
                cmd.Parameters.AddWithValue("@dailyrunid", model.DailyRunId);
                cmd.Parameters.AddWithValue("@addedby", SessionParam.UserID);
                decimal totalRemCharge = model.FixedCharge + model.TollCharge + model.KMCharge + model.NightCharge + model.extrakmcharge;

                if (model.RemType == "IntraFixed" || model.RemType == "InterFixed")
                {
                    totalRemCharge += model.TotalOTCharge;
                }
                else if (model.RemType == "IntraPerKM" || model.RemType == "InterPerKm")
                {
                    totalRemCharge += model.othourscharge;
                }

                cmd.Parameters.AddWithValue("@TotalRemCharge", totalRemCharge);

                SqlParameter retStatus = new SqlParameter("@retStatus", SqlDbType.VarChar, 240);
                retStatus.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(retStatus);
                SqlParameter RetMessage = new SqlParameter("@retMessage", SqlDbType.VarChar, 4000);
                RetMessage.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(RetMessage);
                //for email send
                bool isMailSent = false;
                string mailError = "";
                string mailRecipients = "";
                try
                {
                    cmd.ExecuteNonQuery();
                    model.RetMessage = Convert.ToString(cmd.Parameters["@retMessage"].Value);
                    model.RetValue = Convert.ToString(cmd.Parameters["@retStatus"].Value);
                    try
                    {
                        string stopName = "";

                        using (SqlCommand stopCmd = new SqlCommand(
                               "SELECT StopName FROM t_stop WHERE StopId = @StopId", sqlcon))
                        {
                            stopCmd.Parameters.AddWithValue("@StopId", model.StopId);

                            object result = stopCmd.ExecuteScalar();
                            if (result != null && result != DBNull.Value)
                                stopName = result.ToString();
                        }
                        if (model.RetValue == "Success")
                        {

                            string subject = "Remittance Charge Saved Successfully";

                            string body =
                            "Dear Sir/Madam,<br/><br/>" +
                            "Stop ID: " + stopName + " created successfully by user.<br/><br/>" +

                            "<table border='1' cellpadding='5' cellspacing='0'>" +
                            "<tr><th>Stop Name</th><th>Date</th><th>Route</th><th>Bank</th><th>Amount</th></tr>" +
                            "<tr>" +
                            "<td>" + stopName + "</td>" +
                            "<td>" + model.TransitDate + "</td>" +
                            "<td>" + model.Branch + "</td>" +
                            "<td>" + model.Bank + "</td>" +
                            "<td>" + model.Amount + "</td>" +
                            "</tr></table><br/><br/>" +

                            "Regards,<br/>" +
                            "Brinks India Pvt. Ltd.<br/><br/>" +
                            "This is an automatically generated email – please do not reply to it.";


                            try
                            {
                                List<string> emailList = GetAdhocMailRecipients();

                                if (emailList.Count > 0)
                                {
                                    SendMail(subject, body, emailList);
                                    isMailSent = true;
                                    mailRecipients = string.Join(", ", emailList);
                                }
                            }
                            catch (Exception ex)
                            {
                                mailError = ex.Message;
                            }

                        }
                    }
                    catch (Exception ex)
                    {
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("AdhocChargesModel Exception caught: {0}", ex.Message);
                    model.RetValue = "FAILURE";
                    model.RetMessage = Convert.ToString(ex.Message);
                }
                if (sqlcon.State == ConnectionState.Open)
                {
                    sqlcon.Close();
                }

                if (model.RetValue == "Success")
                {
                    if (isMailSent)
                    {
                        model.RetMessage = "Record Approved successfully and mail sent to: " + mailRecipients;
                    }
                    else if (string.IsNullOrEmpty(mailRecipients))
                    {
                        model.RetMessage = "Record Approved successfully, but mail could not be sent because Email ID is not mapped.";
                    }
                    else
                    {
                        model.RetMessage = "Record Approved successfully, but mail could not be sent due to some technical issue.";
                    }
                }
                return model;
            }

        }

        public AdhocBillingRemidance GetDailyRunsStopRemittanceDAL(string AdhocId)
        {
            AdhocBillingRemidance model = null;

            SqlConnection sqlcon = getConnection();
            {
                using (SqlCommand cmd = new SqlCommand("uspGetRemidanceCharge_ADHOCBILLING", sqlcon))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@AdhocId", AdhocId);

                    sqlcon.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            model = new AdhocBillingRemidance
                            {
                                DailyRunStopId = Convert.ToInt32(reader["dailyrunstopid"]),
                                CdpId = Convert.ToString(reader["cdpid"]),
                                StopId = Convert.ToString(reader["stopid"]),
                                CityType = Convert.ToString(reader["CityType"]),
                                ChargeType = Convert.ToString(reader["ChargeType"]),
                                FixedCharge = reader["FixedCharge"] != DBNull.Value ? Convert.ToDecimal(reader["FixedCharge"]) : 0,
                                UptoKM = reader["UptoKM"] != DBNull.Value ? Convert.ToDecimal(reader["UptoKM"]) : 0,
                                UptoHours = reader["UPtoHours"] != DBNull.Value && DateTime.TryParse(reader["UPtoHours"].ToString(), out DateTime dt) ? dt : (DateTime?)null,
                                TollCharge = reader["TollCharge"] != DBNull.Value ? Convert.ToDecimal(reader["TollCharge"]) : 0,
                                KMStart = reader["KMStart"] != DBNull.Value ? Convert.ToDecimal(reader["KMStart"]) : 0,
                                KMEnd = reader["KMEnd"] != DBNull.Value ? Convert.ToDecimal(reader["KMEnd"]) : 0,
                                TotalKM = reader["TotalKM"] != DBNull.Value ? Convert.ToDecimal(reader["TotalKM"]) : 0,
                                ExtraKM = reader["ExtraKM"] != DBNull.Value ? Convert.ToDecimal(reader["ExtraKM"]) : 0,
                                RatePerKM = reader["RatePerKM"] != DBNull.Value ? Convert.ToDecimal(reader["RatePerKM"]) : 0,
                                KMCharge = reader["KMCharge"] != DBNull.Value ? Convert.ToDecimal(reader["KMCharge"]) : 0,
                                StartTime = reader["StartTime"] != DBNull.Value ? Convert.ToDateTime(reader["StartTime"]) : (DateTime?)null,
                                EndTime = reader["EndTime"] != DBNull.Value ? Convert.ToDateTime(reader["EndTime"]) : (DateTime?)null,
                                TravelTime = Convert.ToString(reader["TravelTime"]),
                                OTHours = reader["OTHours"] != DBNull.Value ? Convert.ToDecimal(reader["OTHours"]) : 0,
                                PerHoursOTCharge = reader["PerHoursOTCharge"] != DBNull.Value ? Convert.ToDateTime(reader["PerHoursOTCharge"]) : (DateTime?)null,
                                TotalOTCharge = reader["TotalOTCharge"] != DBNull.Value ? Convert.ToDecimal(reader["TotalOTCharge"]) : 0,
                                NightCharge = reader["NightCharge"] != DBNull.Value ? Convert.ToDecimal(reader["NightCharge"]) : 0,
                                TotalFixedCharge = reader["TotalFixedCharge"] != DBNull.Value ? Convert.ToDecimal(reader["TotalFixedCharge"]) : 0,
                                TotalTollCharge = reader["TotalTollCharge"] != DBNull.Value ? Convert.ToDecimal(reader["TotalTollCharge"]) : 0,
                                TotalKMCharge = reader["TotalKMCharge"] != DBNull.Value ? Convert.ToDecimal(reader["TotalKMCharge"]) : 0,
                                RemTotalOTCharge = reader["RemTotalOTCharge"] != DBNull.Value ? Convert.ToDecimal(reader["RemTotalOTCharge"]) : 0,
                                TotalRemCharge = reader["TotalRemCharge"] != DBNull.Value ? Convert.ToDecimal(reader["TotalRemCharge"]) : 0,
                                RemType = Convert.ToString(reader["RemType"]),
                                perkmrate = reader["perkmrate"] != DBNull.Value ? Convert.ToDecimal(reader["perkmrate"]) : 0,
                                extrakmrate = reader["extrakmrate"] != DBNull.Value ? Convert.ToDecimal(reader["extrakmrate"]) : 0,
                                extrakmcharge = reader["extrakmcharge"] != DBNull.Value ? Convert.ToDecimal(reader["extrakmcharge"]) : 0,
                                othourscharge = reader["othourscharge"] != DBNull.Value ? Convert.ToDecimal(reader["othourscharge"]) : 0,
                                StartDate = Convert.ToString(reader["StartDate"]),
                                EndDate = Convert.ToString(reader["EndDate"]),
                                Reqbranchstate = Convert.ToString(reader["Requestedbank"]),
                                Reqbybankbranch = Convert.ToString(reader["Requestbybankbranch"]),
                                EmailId = Convert.ToString(reader["EmailID"]),
                                Mobileno = Convert.ToString(reader["MobileNo"]),
                                Billingaddress = Convert.ToString(reader["BillingAddress"]),
                                BillingBranchName = Convert.ToString(reader["BillingBranchName"]),
                                Billingbranchsolid = Convert.ToString(reader["BillingBranchSOLID"]),
                                Permitpaid = reader["Permitpaid"] != DBNull.Value ? Convert.ToDecimal(reader["Permitpaid"]) : 0,
                                ChargeNoCharge = Convert.ToString(reader["ChargeNoCharge"]),
                                Reason = Convert.ToString(reader["Reason"]),
                                Remarks = Convert.ToString(reader["Remarks"]),
                            };
                        }
                    }
                }
            }

            return model;
        }

        public List<UploadedFile> GetUploadedFilesdal(long dailyrunstopid)
        {
            List<UploadedFile> files = new List<UploadedFile>();

            using (SqlConnection sqlcon = getConnection())
            using (SqlCommand cmd = new SqlCommand("usp_GetUploadedFilesByRunStopId_AdhocBilling", sqlcon))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@dailyrunstopid", dailyrunstopid);

                sqlcon.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        files.Add(new UploadedFile
                        {
                            FileId = Convert.ToInt32(reader["FileId"]),
                            Filename = reader["Filename"].ToString(),
                            OriginalFileName = reader["OriginalFileName"].ToString(),
                            FilePath = reader["FilePath"].ToString(),
                            Dailyrunstopid = Convert.ToInt64(reader["dailyrunstopid"])
                        });
                    }
                }
            }

            return files;
        }

        public AdhocBillingRemidance ApprovedRemidanceChargesDAL(AdhocBillingRemidance model)
        {
            SqlConnection sqlcon = getConnection();
            if (sqlcon.State == ConnectionState.Closed)
            {
                sqlcon.Open();
            }
            SqlCommand cmd = new SqlCommand("uspUpdateBMApproved_ADHOCBILLING", sqlcon);
            cmd.CommandType = CommandType.StoredProcedure;
            {
                cmd.Parameters.AddWithValue("@dailyrunstopid", model.DailyRunStopId);
                cmd.Parameters.AddWithValue("@cdpid", model.CdpId);
                cmd.Parameters.AddWithValue("@stopid", model.StopId);
                cmd.Parameters.AddWithValue("@AdhocId", model.AdhocId);
                cmd.Parameters.AddWithValue("@ApprovedBy", model.ApprovedBy);
                cmd.Parameters.AddWithValue("@addedby", SessionParam.UserID);
                SqlParameter retStatus = new SqlParameter("@retStatus", SqlDbType.VarChar, 240);
                retStatus.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(retStatus);
                SqlParameter RetMessage = new SqlParameter("@retMessage", SqlDbType.VarChar, 4000);
                RetMessage.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(RetMessage);
                bool isMailSent = false;
                string mailError = "";
                string mailRecipients = "";
                string stopName = "";
                try
                {
                    cmd.ExecuteNonQuery();
                    model.RetMessage = Convert.ToString(cmd.Parameters["@retMessage"].Value);
                    model.RetValue = Convert.ToString(cmd.Parameters["@retStatus"].Value);
                    try
                    {


                        using (SqlCommand stopCmd = new SqlCommand(
                               "SELECT StopName FROM t_stop WHERE StopId = @StopId", sqlcon))
                        {
                            stopCmd.Parameters.AddWithValue("@StopId", model.StopId);

                            object result = stopCmd.ExecuteScalar();
                            if (result != null && result != DBNull.Value)
                                stopName = result.ToString();
                        }
                        if (model.RetValue == "Success" && model.ApprovedBy == "BMApproved")
                        {

                            string subject = "Remittance Charge Approved by BM.";

                            string body =
                            "Dear Sir/Madam,<br/><br/>" +
                            "Remittance Charge Approved   successfully by BM Against Stop ID:" + stopName + ".<br/><br/>" +

                            "<table border='1' cellpadding='5' cellspacing='0'>" +
                            "<tr><th>Stop Name</th><th>Date</th><th>Branch</th><th>Bank</th><th>Amount</th></tr>" +
                            "<tr>" +
                            "<td>" + stopName + "</td>" +
                            "<td>" + model.TransitDate + "</td>" +
                            "<td>" + model.Branch + "</td>" +
                            "<td>" + model.Bank + "</td>" +
                            "<td>" + model.Amount + "</td>" +
                            "</tr></table><br/><br/>" +

                            "Regards,<br/>" +
                            "Brinks India Pvt. Ltd.<br/><br/>" +
                            "This is an automatically generated email – please do not reply to it.";


                            try
                            {
                                List<string> emailList = GetAdhocMailRecipientsForApproval();

                                if (emailList.Count > 0)
                                {
                                    SendMail(subject, body, emailList);
                                    isMailSent = true;
                                    mailRecipients = string.Join(", ", emailList);
                                }
                            }
                            catch (Exception ex)
                            {
                                mailError = ex.Message;
                            }

                        }
                    }
                    catch (Exception ex)
                    {
                    }
                }

                catch (Exception ex)
                {
                    Console.WriteLine("AdhocChargesModel Exception caught: {0}", ex.Message);
                    model.RetValue = "FAILURE";
                    model.RetMessage = Convert.ToString(ex.Message);
                }
                if (sqlcon.State == ConnectionState.Open)
                {
                    sqlcon.Close();
                }
                if (model.RetValue == "Success" && model.ApprovedBy == "BMApproved")
                {
                    if (isMailSent)
                    {
                        model.RetMessage = "Record Approved successfully and mail sent to: " + mailRecipients;
                    }
                    else if (string.IsNullOrEmpty(mailRecipients))
                    {
                        model.RetMessage = "Record Approved successfully, but mail could not be sent because Email ID is not mapped.";
                    }
                    else
                    {
                        model.RetMessage = "Record Approved successfully, but mail could not be sent due to some technical issue.";
                    }
                }
                return model;
            }

        }

        public static void SendMail(string subject, string body, List<string> recipients)
        {
            var from = "BrinksIndia@brinks.com";

            SmtpClient smtp = new SmtpClient
            {
                UseDefaultCredentials = false,
                Host = ConfigurationManager.AppSettings["SmtpServer"],
                EnableSsl = true,
                Port = 587,
                Credentials = new NetworkCredential("BrinksIndia@brinks.com", "Brinks@2025"),
                Timeout = 1000000
            };

            MailMessage mail = new MailMessage();
            mail.From = new MailAddress(from);

            foreach (string email in recipients.Distinct())
                mail.To.Add(email);

            mail.Subject = subject;
            mail.Body = body;
            mail.IsBodyHtml = true;
            smtp.Send(mail);
        }


        private static List<string> GetAdhocMailRecipientsForApproval()
        {
            List<string> emails = new List<string>();

            using (SqlConnection con = getConnection())
            using (SqlCommand cmd = new SqlCommand("Get_EmailIDForAdhocBilling_HO", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                    while (dr.Read())
                        emails.Add(dr["EmailID_EMP"].ToString());
            }

            return emails;
        }
        private static List<string> GetAdhocMailRecipients()
        {
            List<string> emails = new List<string>();

            using (SqlConnection con = getConnection())
            using (SqlCommand cmd = new SqlCommand("Get_EmailIDForAdhocBilling", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@groupid", 112);
                cmd.Parameters.AddWithValue("@branchid", SessionParam.User_BranchIDs);

                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                    while (dr.Read())
                        emails.Add(dr["EmailID_EMP"].ToString());
            }

            return emails;
        }

        private static List<string> GetAdhocMailRecipientsForReject(int AdhocId)
        {
            List<string> emails = new List<string>();

            using (SqlConnection con = getConnection())
            using (SqlCommand cmd = new SqlCommand("Get_EmailIDForRejectStop_AdhocBilling", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AdhocId", AdhocId);

                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                    while (dr.Read())
                        emails.Add(dr["EmailID_EMP"].ToString());
            }

            return emails;
        }

        public NoChargePickup SaveNoChargeDAL(NoChargePickup model)
        {
            SqlConnection sqlcon = getConnection();
            if (sqlcon.State == ConnectionState.Closed)
            {
                sqlcon.Open();
            }
            SqlCommand cmd = new SqlCommand("uspInsertUpdateNoCharge_Rem_ADHOCBILLING", sqlcon);
            cmd.CommandType = CommandType.StoredProcedure;
            {
                cmd.Parameters.AddWithValue("@dailyrunstopid", model.dailyrunstopid); 
                cmd.Parameters.AddWithValue("@dailyrunid", model.DailyRunId);
                cmd.Parameters.AddWithValue("@cdpid", model.cdpid);
                cmd.Parameters.AddWithValue("@stopid", model.stopid);
                cmd.Parameters.AddWithValue("@mode", model.Mode);
                cmd.Parameters.AddWithValue("@ChargeNoCharge", model.ChargeNoCharge);
                cmd.Parameters.AddWithValue("@AdhocId", model.AdhocId);
                cmd.Parameters.AddWithValue("@Reason", model.Reason);
                cmd.Parameters.AddWithValue("@Remarks", model.Remarks);
                cmd.Parameters.AddWithValue("@adhoc_requestno", model.ApprovedBy);
                cmd.Parameters.AddWithValue("@addedby", SessionParam.UserID);
                SqlParameter retStatus = new SqlParameter("@retStatus", SqlDbType.VarChar, 240);
                retStatus.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(retStatus);
                SqlParameter RetMessage = new SqlParameter("@retMessage", SqlDbType.VarChar, 4000);
                RetMessage.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(RetMessage);
              
                try
                {
                    cmd.ExecuteNonQuery();
                    model.RetMessage = Convert.ToString(cmd.Parameters["@retMessage"].Value);
                    model.RetValue = Convert.ToString(cmd.Parameters["@retStatus"].Value);
                    
                }

                catch (Exception ex)
                {
                    Console.WriteLine("AdhocChargesModel Exception caught: {0}", ex.Message);
                    model.RetValue = "FAILURE";
                    model.RetMessage = Convert.ToString(ex.Message);
                }
                if (sqlcon.State == ConnectionState.Open)
                {
                    sqlcon.Close();
                }
                
                return model;
            }

        }

        public AdhocBillingRemidance ApprovedNOChargesDAL(AdhocBillingRemidance model)
        {
            SqlConnection sqlcon = getConnection();
            if (sqlcon.State == ConnectionState.Closed)
            {
                sqlcon.Open();
            }
            //SqlCommand cmd = new SqlCommand("uspNOChargeApproved_ADHOCBILLING", sqlcon);
            SqlCommand cmd = new SqlCommand("uspUpdateBMApproved_ADHOCBILLING", sqlcon);
            cmd.CommandType = CommandType.StoredProcedure;
            {
                cmd.Parameters.AddWithValue("@dailyrunstopid", model.DailyRunStopId);
                cmd.Parameters.AddWithValue("@cdpid", model.CdpId);
                cmd.Parameters.AddWithValue("@stopid", model.StopId);
                cmd.Parameters.AddWithValue("@AdhocId", model.AdhocId);
                cmd.Parameters.AddWithValue("@ApprovedBy", model.ApprovedBy);
                cmd.Parameters.AddWithValue("@addedby", SessionParam.UserID);
                SqlParameter retStatus = new SqlParameter("@retStatus", SqlDbType.VarChar, 240);
                retStatus.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(retStatus);
                SqlParameter RetMessage = new SqlParameter("@retMessage", SqlDbType.VarChar, 4000);
                RetMessage.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(RetMessage);
                bool isMailSent = false;
                string mailError = "";
                string mailRecipients = "";
                string stopName = "";
                try
                {
                    cmd.ExecuteNonQuery();
                    model.RetMessage = Convert.ToString(cmd.Parameters["@retMessage"].Value);
                    model.RetValue = Convert.ToString(cmd.Parameters["@retStatus"].Value);
                    try
                    {


                        using (SqlCommand stopCmd = new SqlCommand(
                               "SELECT StopName FROM t_stop WHERE StopId = @StopId", sqlcon))
                        {
                            stopCmd.Parameters.AddWithValue("@StopId", model.StopId);

                            object result = stopCmd.ExecuteScalar();
                            if (result != null && result != DBNull.Value)
                                stopName = result.ToString();
                        }
                        if (model.RetValue == "Success" && model.ApprovedBy == "BMApproved")
                        {

                            string subject = "Remittance Charge Approved by BM.";

                            string body =
                            "Dear Sir/Madam,<br/><br/>" +
                            "Remittance Charge Approved   successfully by BM Against Stop ID:" + stopName + ".<br/><br/>" +

                            "<table border='1' cellpadding='5' cellspacing='0'>" +
                            "<tr><th>Stop Name</th><th>Date</th><th>Branch</th><th>Bank</th><th>Amount</th></tr>" +
                            "<tr>" +
                            "<td>" + stopName + "</td>" +
                            "<td>" + model.TransitDate + "</td>" +
                            "<td>" + model.Branch + "</td>" +
                            "<td>" + model.Bank + "</td>" +
                            "<td>" + model.Amount + "</td>" +
                            "</tr></table><br/><br/>" +

                            "Regards,<br/>" +
                            "Brinks India Pvt. Ltd.<br/><br/>" +
                            "This is an automatically generated email – please do not reply to it.";


                            try
                            {
                                List<string> emailList = GetAdhocMailRecipientsForApproval();

                                if (emailList.Count > 0)
                                {
                                    //SendMail(subject, body, emailList);
                                    isMailSent = true;
                                    mailRecipients = string.Join(", ", emailList);
                                }
                            }
                            catch (Exception ex)
                            {
                                mailError = ex.Message;
                            }

                        }
                    }
                    catch (Exception ex)
                    {
                    }
                }

                catch (Exception ex)
                {
                    Console.WriteLine("AdhocChargesModel Exception caught: {0}", ex.Message);
                    model.RetValue = "FAILURE";
                    model.RetMessage = Convert.ToString(ex.Message);
                }
                if (sqlcon.State == ConnectionState.Open)
                {
                    sqlcon.Close();
                }
                if (model.RetValue == "Success" && model.ApprovedBy == "BMApproved")
                {
                    if (isMailSent)
                    {
                        model.RetMessage = "Record Approved successfully and mail sent to: " + mailRecipients;
                    }
                    else if (string.IsNullOrEmpty(mailRecipients))
                    {
                        model.RetMessage = "Record Approved successfully, but mail could not be sent because Email ID is not mapped.";
                    }
                    else
                    {
                        model.RetMessage = "Record Approved successfully, but mail could not be sent due to some technical issue.";
                    }
                }
                return model;
            }

        }

    }

}