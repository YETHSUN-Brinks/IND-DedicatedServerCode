using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using CDPStopEntry.CDP_DAL;
using CDPStopEntry.Models;
using System.Data;
using System.Configuration;

namespace CDPStopEntry.CDP_BAL
{
    public class loginBAL
    {
        //public List<UserModel> login(string username, string pass)
        //{
        //    logi bal = new loginBAL();
        //var _result=_data.login(username);
        //return _result;
        //}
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

        public List<UserModel> Login(string loginID)
        {
            List<UserModel> listuser = new List<UserModel>();
            try
            {
                SqlParameter[] param = {
                                                new SqlParameter("@userid", loginID) ,
                                                new SqlParameter("@projectid", 1)
                                           };
                DataSet ds = GetStoreProcedureScalarResult("SP_CheckGADUser", param);
                DataTable dt = ds.Tables[0];

                foreach (DataRow dr in dt.Rows)
                {
                    listuser.Add(new UserModel
                    {
                        userid = dr["userid"].ToString(),
                        agencyid = dr["agencyid"].ToString(),
                        agencyname = dr["agencyname"].ToString(),
                        branchid = dr["branchid"].ToString(),
                        groupid = dr["groupid"].ToString(),
                        usertypeid = dr["usertypeid"].ToString(),
                        username = dr["username"].ToString(),
                        branchids = dr["branchids"].ToString(),
                        empid = dr["empid"].ToString()

                    });
                }
            }
            catch (Exception)
            {


            }
            return listuser;

        }
        public DataSet GetStoreProcedureScalarResult(string SPName, SqlParameter[] param = null)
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
    }
}