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
    public class burialReconDAL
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
        public DataSet getBurialBranchDataDAL(string spName, string param, string branchids)
        {
            DataSet ds = new DataSet();
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@" + param + "", branchids);
            try
            {
                ds = sqlHelper.executeDataSetSPDB(spName, sp_para);
                errorLogging.logError("burial Recon getBranchData Error");
            }
            catch (Exception ex)
            {
                errorLogging.logError("burial Recon getBranchData Error : " + ex.Message);
            }
            return ds;
        }
        public DataSet searchDepositDataListDAL(searchDepositData data)
        {
            DataSet ds = new DataSet();
            SqlParameter[] param = {
                                                new SqlParameter("@branchid", data.branchid) ,
                                                new SqlParameter("@depositdate", data.depositdate)
                                           };            
            try
            {
                ds = sqlHelper.GetSPScalarResult("CIT_GetRouteStop_MVC", param);
                errorLogging.logError("CDP Entry searchDepositDataListDAL Success");
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDP Entry searchDepositDataListDAL Error : " + ex.Message);
            }
            return ds;
        }
    }
}