using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using CDPStopEntry.CDP_BAL;

namespace CDPStopEntry.CDP_DAL
{
    public class sqlHelper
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
        private static void OpenCon()
        {
            SqlConnection con = getConnection();
            if (con.State == ConnectionState.Closed)
            {
                try
                {
                    con.Open();
                }
                catch (Exception ex)
                {
                    errorLogging.logError("CDPStopEntry OpenCon Error : " + ex.Message);
                }
            }
        }

        private static void CloseCon()
        {
            SqlConnection con = getConnection();
            if (con.State == ConnectionState.Open)
            {
                try
                {
                    con.Close();
                }
                catch (Exception ex)
                {
                    errorLogging.logError("CDPStopEntry CloseCon Error : " + ex.Message);
                }
            }
        }
        public static DataTable GetDataTable(string sql)
        {
            SqlDataAdapter dap = new SqlDataAdapter(sql, Connectionstring);
            DataTable dt = new DataTable();
            dap.Fill(dt);
            return dt;
        }
        public static DataSet GetSPScalarResult(string SPName, SqlParameter[] param = null)
        {
            try
            {
                if (string.IsNullOrEmpty(SPName) == false)
                {
                    SqlConnection con = getConnection();
                    SqlCommand com = new SqlCommand(SPName, con);
                    com.CommandType = CommandType.StoredProcedure;
                    com.CommandTimeout = 0;
                    if (param != null)
                    {
                        com.Parameters.AddRange(param);
                    }

                    SqlDataAdapter da = new SqlDataAdapter(com);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    return ds;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public static DataSet executeDataSetSPDB(string procName, SqlParameter[] Parameters)
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand();
            SqlDataAdapter sdap = new SqlDataAdapter();
            SqlConnection con = getConnection();
            cmd = new SqlCommand(procName, con);
            cmd.CommandType = CommandType.StoredProcedure;
            if (Parameters != null)
            {
                foreach (SqlParameter para in Parameters)
                {
                    cmd.Parameters.AddWithValue(para.ParameterName, para.Value);
                }
            }
            SqlConnection sqlCon = getConnection();
            try
            {
                if (sqlCon.State == ConnectionState.Closed)
                {
                    sqlCon.Open();
                }
                sdap.SelectCommand = cmd;
                sdap.Fill(ds);
            }
            catch (Exception)
            {
                throw;
            }
            finally {
                sqlCon.Close();
            }

            //OpenCon();
            //sdap.SelectCommand = cmd;
            //sdap.Fill(ds);
            //CloseCon();
            return ds;
        }

        public static DataSet executeDataTransfer(string procName)
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand();
            SqlDataAdapter sdap = new SqlDataAdapter();
            SqlConnection con = getConnection();
            cmd = new SqlCommand(procName, con);
            cmd.CommandType = CommandType.StoredProcedure;
           
            SqlConnection sqlCon = getConnection();
            try
            {
                if (sqlCon.State == ConnectionState.Closed)
                {
                    sqlCon.Open();
                }
                sdap.SelectCommand = cmd;
                sdap.Fill(ds);
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                sqlCon.Close();
            }

            //OpenCon();
            //sdap.SelectCommand = cmd;
            //sdap.Fill(ds);
            //CloseCon();
            return ds;
        }

        public int executeNonQuery(string procName,SqlParameter[] Parameters)
        {
            SqlConnection con = getConnection();
            SqlCommand cmd = new SqlCommand(procName, con);
            cmd.CommandType = CommandType.StoredProcedure;

            int iReturnValue;
            OpenCon();

            using (SqlTransaction oTrans = con.BeginTransaction())
            {
                try
                {
                    if (Parameters != null)
                        cmd.Parameters.AddRange(Parameters);
                    cmd.Transaction = oTrans;
                    iReturnValue = cmd.ExecuteNonQuery();
                    oTrans.Commit();
                }
                catch(Exception ex)
                {
                    oTrans.Rollback();
                    errorLogging.logError("CDPStopEntry executeNonQuery Error : " + ex.Message);
                    throw;
                }
                finally {
                    if (con.State != ConnectionState.Open)
                        cmd.Parameters.Clear();
                    CloseCon();
                    con.Dispose();
                    cmd.Dispose();
                }
            }
            return iReturnValue;
        }
        protected SqlDataReader GetStoreProcedureResult_DataReader(string SPName, SqlParameter[] param = null)
        {
            try
            {
                if (string.IsNullOrEmpty(SPName) == false)
                {
                    SqlConnection con = getConnection();
                    SqlCommand com = new SqlCommand(SPName, con);
                    com.CommandType = CommandType.StoredProcedure;
                    com.CommandTimeout = 0;
                    if (param != null)
                    {
                        com.Parameters.AddRange(param);
                    }
                    SqlConnection sqlCon = getConnection();
                    SqlDataReader dr;
                    try
                    {
                        if (sqlCon.State == ConnectionState.Closed)
                        {
                            sqlCon.Open();
                        }
                        dr = com.ExecuteReader();
                    }
                    finally
                    {
                        sqlCon.Close();
                    }
                    //OpenCon();
                    //SqlDataReader dr;
                    //dr = com.ExecuteReader();
                    //CloseCon();

                    return dr;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStopEntry GetStoreProcedureResult_DataReader Error : " + ex.Message);
                return null;
            }
        }
        protected object GetViewResult(string viewName, string OrderBy = "")
        {
            try
            {
                if (string.IsNullOrEmpty(viewName) == false)
                {
                    string Query = "";
                    if (OrderBy != "")
                        Query = "Select * from " + viewName + " Order By " + OrderBy;
                    else
                        Query = "Select * from " + viewName;
                    SqlConnection con = getConnection();
                    SqlCommand com = new SqlCommand(Query, con);
                    SqlDataAdapter da = new SqlDataAdapter(com);
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    return dt;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("GetViewResult Exception caught: {0}", ex);
                return null;
            }
        }
    }
}