using System;
using System.Collections.Generic;
using CDPStopEntry.Models;
using CDPStopEntry.CDP_BAL;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;

namespace CDPStopEntry.CDP_DAL
{
    public class mbcFinalizeDAL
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
                errorLogging.logError("MBCFinalize getBranchData Success");
            }
            catch (Exception ex)
            {
                errorLogging.logError("MBCFinalize getBranchData Error : " + ex.Message);
            }
            return ds;
        }
        public DataSet getRunRouteDataDAL(string spName, string branchids, string date)
        {
            DataSet ds = new DataSet();
            SqlParameter[] sp_para = new SqlParameter[2];
            sp_para[0] = new SqlParameter("@branchid", branchids);
            sp_para[1] = new SqlParameter("@date", date);
            try
            {
                ds = sqlHelper.executeDataSetSPDB(spName, sp_para);
                errorLogging.logError("MBCFinalize getRunRouteDataDAL Success");
            }
            catch (Exception ex)
            {
                errorLogging.logError("MBCFinalize getRunRouteDataDAL Error : " + ex.Message);
            }
            return ds;
        }
        public DataSet getMBCFinalizeListDAL(searchMBCStopModel data, string spName)
        {
            DataSet ds = new DataSet();
            //SqlParameter[] sp_para = new SqlParameter[5];
            //sp_para[0] = new SqlParameter("@branchid", data.branchid);
            //sp_para[1] = new SqlParameter("@billtocustomerid", data.billtocustomerid);
            //sp_para[2] = new SqlParameter("@servicecustomerid", data.servicecustomerid);
            //sp_para[3] = new SqlParameter("@dataEntryStatus", data.dataEntryStatus);
            //sp_para[4] = new SqlParameter("@rundate", data.rundate);
            SqlParameter[] sp_para = {
                                                new SqlParameter("@branchid", data.branchid) ,
                                                new SqlParameter("@billtocustomerid", data.billtocustomerid),
                                                new SqlParameter("@servicecustomerid", data.servicecustomerid),
                                                new SqlParameter("@dataEntryStatus", data.dataEntryStatus),
                                                new SqlParameter("@rundate", data.rundate)
                                           };
            try
            {
                ds = sqlHelper.executeDataSetSPDB(spName, sp_para);
                errorLogging.logError("MBCFinalize getMBCFinalizeListDAL Success");
            }
            catch (Exception ex)
            {
                errorLogging.logError("MBCFinalize getMBCFinalizeListDAL Error : " + ex.Message);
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

        public classMBCFinalizeData SubmitMBCFinalizeDataDAL(classMBCFinalizeData value)
        {
            DataTable dtMBCStops = ToDataTable(value.MBCStopsList);
            DataTable dtMBCStops1 = SetColumnsOrder(dtMBCStops, new string[] { "stopid", "employeeid", "dailyrunmbcheaderid", "dailyrunmbcid", "dataentrystatus" });
            SqlConnection sqlcon = getConnection();
            if (sqlcon.State == ConnectionState.Closed)
            {
                sqlcon.Open();
            }
            SqlCommand cmd = new SqlCommand("MBC_FinanzeMBCStops", sqlcon);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@rundate", value.rundate);
            cmd.Parameters.AddWithValue("@branchid", value.branchid);
            cmd.Parameters.AddWithValue("@addedby", value.addedby);
            cmd.Parameters.AddWithValue("@dailyrunmbcheaderid", value.dailyrunmbcheaderid);
            SqlParameter emparam = cmd.Parameters.AddWithValue("@MBC_UDT_FinalizeMBCStops", dtMBCStops1);
            emparam.SqlDbType = SqlDbType.Structured;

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
                errorLogging.logError("CDPEntry SubmitMBCFinalizeDataDAL Success");
            }
            catch (Exception ex)
            {
                Console.WriteLine("SubmitMBCFinalizeDataDAL Exception caught: {0}", ex.Message);
                value.retStatus = "Failure";
                value.retMessage = Convert.ToString(ex.Message);
            }
            if (sqlcon.State == ConnectionState.Open)
            {
                sqlcon.Close();
            }
            return value;
        }

        private static DataTable ToDataTable<T>(List<T> items)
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
        private static DataTable SetColumnsOrder(DataTable table, params String[] columnNames)
        {
            int columnIndex = 0;
            foreach (var columnName in columnNames)
            {
                table.Columns[columnName].SetOrdinal(columnIndex);
                columnIndex++;
            }
            return table;
        }


        public DataSet getMBCDataEntryListDAL(searchMBCEntryModel data, string spName)
        {
            DataSet ds = new DataSet();
            SqlParameter[] sp_para = {
                                                new SqlParameter("@branchid", data.branchid) ,
                                                new SqlParameter("@billtocustomerid", data.billtocustomerid),
                                                new SqlParameter("@servicecustomerid", data.servicecustomerid),
                                                new SqlParameter("@stopname", data.stopName),
                                                new SqlParameter("@employeeid", data.mbcEmployee),
                                                new SqlParameter("@rundate", data.rundate)
                                           };
            try
            {
                ds = sqlHelper.executeDataSetSPDB(spName, sp_para);
                errorLogging.logError("MBCFinalize getMBCDataEntryListDAL Success");
            }
            catch (Exception ex)
            {
                errorLogging.logError("MBCFinalize getMBCDataEntryListDAL Error : " + ex.Message);
            }
            return ds;
        }

        public clsSubmitMBCDataEntry submitMBCDataEntryDAL(clsSubmitMBCDataEntry value)
        {
            SqlConnection sqlcon = getConnection();
            if (sqlcon.State == ConnectionState.Closed)
            {
                sqlcon.Open();
            }
            SqlCommand cmd = new SqlCommand("MBC_InsertUpdateMBCStopEntry", sqlcon);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@dailyrunmbcheaderid", value.dailyrunmbcheaderid);
            cmd.Parameters.AddWithValue("@dailyrunmbcid", value.dailyrunmbcid);
            cmd.Parameters.AddWithValue("@arrivaldate", value.arrivaldate);
            cmd.Parameters.AddWithValue("@arrivaltime", value.arrivaltime);
            cmd.Parameters.AddWithValue("@departuredate", value.departuredate);
            cmd.Parameters.AddWithValue("@departuretime", value.departuretime);
            cmd.Parameters.AddWithValue("@bundelcount_physical", value.bundelcount_physical);
            cmd.Parameters.AddWithValue("@bundelcount_machine", value.bundelcount_machine);
            cmd.Parameters.AddWithValue("@remarks", value.remarks);
            cmd.Parameters.AddWithValue("@addedby", value.addedby);
            SqlParameter retStatus = new SqlParameter("@retStatus", SqlDbType.VarChar, 240);
            retStatus.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(retStatus);
            SqlParameter retMessage = new SqlParameter("@retMessage", SqlDbType.VarChar, 600);
            retMessage.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(retMessage);
            try
            {
                cmd.ExecuteNonQuery();
                value.retStatus = Convert.ToString(cmd.Parameters["@retStatus"].Value).ToUpper();
                value.retMessage = Convert.ToString(cmd.Parameters["@retMessage"].Value).ToUpper();
                errorLogging.logError("DataEntry submitMBCDataEntryDAL Success");
            }
            catch (Exception ex)
            {
                Console.WriteLine("submitMBCDataEntryDAL Exception caught: {0}", ex.Message);
                value.retStatus = "FAILURE";
                value.retMessage = Convert.ToString(ex.Message);
            }
            if (sqlcon.State == ConnectionState.Open)
            {
                sqlcon.Close();
            }
            return value;
        }

        public clsCancelSubmitMBCDataEntry submitCancelMBCDataEntryDAL(clsCancelSubmitMBCDataEntry value)
        {
            SqlConnection sqlcon = getConnection();
            if (sqlcon.State == ConnectionState.Closed)
            {
                sqlcon.Open();
            }
            SqlCommand cmd = new SqlCommand("MBC_CancelMBCStops", sqlcon);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@dailyrunmbcheaderid", value.dailyrunmbcheaderid);
            cmd.Parameters.AddWithValue("@dailyrunmbcid", value.dailyrunmbcid);
            cmd.Parameters.AddWithValue("@reasonid", value.reasonid);
            cmd.Parameters.AddWithValue("@remarks", value.remarks);
            cmd.Parameters.AddWithValue("@addedby", value.addedby);
            SqlParameter retStatus = new SqlParameter("@retStatus", SqlDbType.VarChar, 240);
            retStatus.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(retStatus);
            SqlParameter retMessage = new SqlParameter("@retMessage", SqlDbType.VarChar, 600);
            retMessage.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(retMessage);
            try
            {
                cmd.ExecuteNonQuery();
                value.retStatus = Convert.ToString(cmd.Parameters["@retStatus"].Value).ToUpper();
                value.retMessage = Convert.ToString(cmd.Parameters["@retMessage"].Value).ToUpper();
                errorLogging.logError("DataEntry submitCancelMBCDataEntryDAL Success");
            }
            catch (Exception ex)
            {
                Console.WriteLine("submitCancelMBCDataEntryDAL Exception caught: {0}", ex.Message);
                value.retStatus = "Failure";
                value.retMessage = Convert.ToString(ex.Message);
            }
            if (sqlcon.State == ConnectionState.Open)
            {
                sqlcon.Close();
            }
            return value;
        }

        public DataSet getImagePathDetailsDal(string spName, string dailyrunmbcid, string isBrinksIndiaURL)
        {
            DataSet ds = new DataSet();
            SqlParameter[] sp_para = new SqlParameter[2];
            sp_para[0] = new SqlParameter("@dailyrunmbcid", dailyrunmbcid);
            sp_para[1] = new SqlParameter("@isBrinksIndiaURL", isBrinksIndiaURL);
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
    }
}