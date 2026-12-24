using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Collections.Generic;
using ShipmentModel;
namespace ShipmentDAL
{
    public class DataAccess
    {

        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString);
        SqlTransaction trans;

        private void OpenMyConnection()
        {
            if (conn.State == ConnectionState.Closed)
            {
                try
                {
                    conn.Open();
                }
                catch (Exception ex)
                {
                    //ClientScriptManager objscript ;
                    //objscript.RegisterClientScriptBlock(this.GetType(), "openconnection", "alert('" + ex.Message + "');", true);
                }
            }
        }

        private void CloseMyConnection()
        {
            if (conn.State == ConnectionState.Open)
            {
                try
                {
                    conn.Close();
                }
                catch (Exception ex)
                {
                    //objscript.RegisterClientScriptBlock(this.GetType(), "openconnection", "alert('" + ex.Message + "');", true);
                }
            }
        }

        protected void DoBeginTrans()
        {
            OpenMyConnection();
            trans = conn.BeginTransaction();
        }

        protected void DoCommitTrans()
        {
            trans.Commit();
            CloseMyConnection();
        }

        protected void DoRollbackTrans()
        {
            trans.Rollback();
        }

        public int GetExecuteScalar(string SPName, SqlParameter[] param = null)
        {

            try
            {
                int result = 0;
                if (string.IsNullOrEmpty(SPName) == false)
                {
                    SqlCommand com = new SqlCommand(SPName, conn);
                    com.CommandType = CommandType.StoredProcedure;
                    com.CommandTimeout = 0;
                    if (param != null)
                    {
                        com.Parameters.AddRange(param);
                    }

                    conn.Open();
                    int count =com.ExecuteNonQuery();
                    //object a = com.ExecuteScalar();
                    //if (a != null)
                    //   result = (int)a;
                    result = 0;
                    conn.Close();

                    return result;
                }
                else
                {
                    return -1;
                }
            }
            catch (Exception ex)
            {
                //objscript.RegisterClientScriptBlock(this.GetType(), "openconnection", "alert('" + ex.Message + "');", true);
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }

                return -1;
            }
        }

        public int GetExecuteScalarForUDT(string SPName, SqlParameter[] param = null)
        {
            try
            {
                int result = 0;
                if (string.IsNullOrEmpty(SPName) == false)
                {
                    SqlCommand com = new SqlCommand(SPName, conn);
                    com.CommandType = CommandType.StoredProcedure;
                    com.CommandTimeout = 0;
                    if (param != null)
                    {
                        com.Parameters.AddRange(param);
                    }                  

                    conn.Open();
                    SqlParameter returnParameter = com.Parameters.Add("RetVal", SqlDbType.Int);
                    returnParameter.Direction = ParameterDirection.ReturnValue;
                    com.ExecuteNonQuery();

                    result = (int)returnParameter.Value;
                    conn.Close();

                    return result;
                }
                else
                {
                    return -1;
                }
            }
            catch (Exception)
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                //return -1;
                throw;
            }
        }
        public Dictionary<string, string> GetExecuteScalarForDOM(string SPName, SqlParameter[] param = null)
        {
            var result = new Dictionary<string, string>();
            try
            {
                if (!string.IsNullOrEmpty(SPName))
                {
                    SqlCommand com = new SqlCommand(SPName, conn);
                    com.CommandType = CommandType.StoredProcedure;
                    com.CommandTimeout = 0;
                    if (param != null)
                    {
                        com.Parameters.AddRange(param);
                    }

                    conn.Open();
                    com.ExecuteNonQuery();
                    string RetStatus = com.Parameters["@retStatus"].Value.ToString();
                    string Retmessage = com.Parameters["@retMessage"].Value.ToString();
                    string Shipment_Guid = com.Parameters["@Shipment_Guid"].Value.ToString();
                    string hawbid = com.Parameters["@hawbid"].Value.ToString();
                    result.Add("ReturnStatus", RetStatus);
                    result.Add("Retmessage", Retmessage);
                    result.Add("RetShipmentGuid", Shipment_Guid);
                    result.Add("Rethawbid", hawbid);
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                result.Add("ReturnStatus", "Exception");
                result.Add("Retmessage", ex.Message);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
            return result;
        }
        public DataSet GetStoreProcedureResult_DatasetDoM(string SPName1, SqlParameter[] param1 = null)
        {
            try
            {
                if (string.IsNullOrEmpty(SPName1) == false)
                {
                    SqlCommand com1 = new SqlCommand(SPName1, conn);
                    com1.CommandType = CommandType.StoredProcedure;
                    com1.CommandTimeout = 0;
                    if (param1 != null)
                    {
                        foreach (var parameterD in param1)
                        {
                            com1.Parameters.Add(parameterD); // Create a new instance of SqlParameter for each parameter
                        }
                    }

                    SqlDataAdapter da1 = new SqlDataAdapter(com1);
                    DataSet ds1 = new DataSet();

                    da1.Fill(ds1);

                    return ds1;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.SendErrorToText(ex);
                //objscript.RegisterClientScriptBlock(this.GetType(), "openconnection", "alert('" + ex.Message + "');", true);
                return null;
            }
        }


        public string GetExecuteScalarForROUDT(string SPName, SqlParameter[] param = null)
        {
            try
            {
                string result = "";
                if (string.IsNullOrEmpty(SPName) == false)
                {
                    SqlCommand com = new SqlCommand(SPName, conn);
                    com.CommandType = CommandType.StoredProcedure;
                    com.CommandTimeout = 0;
                    if (param != null)
                    {
                        com.Parameters.AddRange(param);
                    }


                    conn.Open();
                    //result= com.ExecuteNonQuery();
                    SqlParameter returnParameter = com.Parameters.Add("RetVal", SqlDbType.Int);
                    returnParameter.Direction = ParameterDirection.ReturnValue;
                    com.ExecuteNonQuery();

                    result = returnParameter.Value.ToString();
                    //object a = com.ExecuteScalar();
                    //if (a != null)
                    //    result = (int)a;

                    conn.Close();

                    return result;
                }
                else
                {
                    return "-1";
                }
            }
            catch (Exception)
            {
                //objscript.RegisterClientScriptBlock(this.GetType(), "openconnection", "alert('" + ex.Message + "');", true);
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                //var ErrorMsg = ex.Message + param[5].Value.ToString() + param[6].Value.ToString();
                //return ErrorMsg;
                throw;
            }
        }
        public DataSet GetStoreProcedureScalarResult(string SPName, SqlParameter[] param = null)
        {
            try
            {
                if (string.IsNullOrEmpty(SPName) == false)
                {
                    SqlCommand com = new SqlCommand(SPName, conn);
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
            catch (Exception ex)
            {
                //objscript.RegisterClientScriptBlock(this.GetType(), "openconnection", "alert('" + ex.Message + "');", true);
                throw;
            }
        }

        public DataSet GetStoreProcedureScalarResult_shipmentExport(string SPName, SqlParameter[] param = null)
        {
            try
            {
                if (string.IsNullOrEmpty(SPName) == false)
                {
                    SqlCommand com = new SqlCommand(SPName, conn);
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
            catch (Exception ex)
            {
                throw;
                //objscript.RegisterClientScriptBlock(this.GetType(), "openconnection", "alert('" + ex.Message + "');", true);
                //return null;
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

                    SqlCommand com = new SqlCommand(Query, conn);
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
                //objscript.RegisterClientScriptBlock(this.GetType(), "openconnection", "alert('" + ex.Message + "');", true);
                return null;
            }
        }

        public DataTable GetStoreProcedureResult(string SPName, SqlParameter[] param = null)
        {
            try
            {
                if (string.IsNullOrEmpty(SPName) == false)
                {
                    SqlCommand com = new SqlCommand(SPName, conn);
                    com.CommandType = CommandType.StoredProcedure;
                    com.CommandTimeout = 0;
                    if (param != null)
                    {
                        com.Parameters.AddRange(param);
                    }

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
                //objscript.RegisterClientScriptBlock(this.GetType(), "openconnection", "alert('" + ex.Message + "');", true);
                return null;
            }
        }

        public DataSet GetStoreProcedureResult_Dataset(string SPName, SqlParameter[] param = null)
        {
            try
            {
                if (string.IsNullOrEmpty(SPName) == false)
                {
                    SqlCommand com = new SqlCommand(SPName, conn);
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
            catch (Exception ex)
            {
                ExceptionLogging.SendErrorToText(ex);
                //objscript.RegisterClientScriptBlock(this.GetType(), "openconnection", "alert('" + ex.Message + "');", true);
                return null;
            }
        }
        protected SqlDataReader GetStoreProcedureResult_DataReader1(string SPName, SqlParameter[] param = null)
        {
            try
            {
                if (string.IsNullOrEmpty(SPName) == false)
                {
                    SqlCommand com = new SqlCommand(SPName, conn);
                    com.CommandType = CommandType.StoredProcedure;
                    com.CommandTimeout = 0;
                    if (param != null)
                    {
                        com.Parameters.AddRange(param);
                    }

                    OpenMyConnection();
                    SqlDataReader dr = com.ExecuteReader();
                    CloseMyConnection();

                    return dr;
                }
                else
                {
                    CloseMyConnection();
                    return null;
                }
            }
            catch (Exception ex)
            {
                CloseMyConnection();
                //objscript.RegisterClientScriptBlock(this.GetType(), "openconnection", "alert('" + ex.Message + "');", true);
                return null;
            }
        }
        public int GetStoreProcedureResult_DataReader(string SPName, SqlParameter[] param = null)
        {
            try
            {
                var myString=0;
                if (string.IsNullOrEmpty(SPName) == false)
                {
                    SqlCommand com = new SqlCommand(SPName, conn);
                    com.CommandType = CommandType.StoredProcedure;
                    com.CommandTimeout = 0;
                    if (param != null)
                    {
                        com.Parameters.AddRange(param);
                    }

                    OpenMyConnection();
                    SqlDataReader dr= com.ExecuteReader();
                    while (dr.Read())
                    {
                       myString = Convert.ToInt32(dr["groupid"]); //The 0 stands for "the 0'th column", so the first column of the result.
                                                        
                    }
                    CloseMyConnection();

                    return myString;
                }
                else
                {
                    return 0;
                }
            }
            catch (Exception ex)
            {
                //objscript.RegisterClientScriptBlock(this.GetType(), "openconnection", "alert('" + ex.Message + "');", true);
                return 0;
            }
        }

        public int ExecStoreProcedure(string spName, SqlParameter[] param = null)
        {
            int rowAffected = 0;
            try
            {
                SqlCommand com = new SqlCommand(spName, conn);
                com.CommandType = CommandType.StoredProcedure;
                com.CommandTimeout = 0;
                if (param != null)
                {
                    com.Parameters.AddRange(param);
                }

                if (trans != null)
                {
                    com.Transaction = trans;
                }
                else
                {
                    OpenMyConnection();
                }
                //BeginTrans();
                rowAffected = com.ExecuteNonQuery();
                //CommitTrans();
                if (trans == null)
                {
                    CloseMyConnection();
                }

                return rowAffected;

            }
            catch (Exception ex)
            {
                //objscript.RegisterClientScriptBlock(this.GetType(), "openconnection", "alert('" + ex.Message + "');", true);
                //RollbackTrans();
                return 0;
            }

        }

        //Ashish code 19-03-2018
        public string GetExecuteScalarForUDT_Return(string SPName, SqlParameter[] param = null)
        {

            try
            {
                string result = "";
                string result1 = "";
                if (string.IsNullOrEmpty(SPName) == false)
                {
                    SqlCommand com = new SqlCommand(SPName, conn);
                    com.CommandType = CommandType.StoredProcedure;
                    com.CommandTimeout = 0;
                    if (param != null)
                    {
                        com.Parameters.AddRange(param);
                    }
                    conn.Open();
                    // result= com.ExecuteNonQuery();
                    SqlParameter returnParameter = com.Parameters.Add("RetVal", SqlDbType.VarChar);
                    returnParameter.Direction = ParameterDirection.ReturnValue;
                    com.ExecuteNonQuery();
                    string SHIPID = com.Parameters["@Shipmentid_Guid"].Value.ToString();
                    result1 = Convert.ToString(returnParameter.Value);
                    if (result1 != "0")
                    {
                        result = result1;
                    }
                    else
                    {
                        result = Convert.ToString(SHIPID);
                        
                    }
                    //object a = com.ExecuteScalar();
                    //if (a != null)
                    //    result = (int)a;

                    conn.Close();

                    return result;
                }
                else
                {
                    //return "Failed";
                    return "-1";
                }
            }
            catch (Exception ex)
            {
                //objscript.RegisterClientScriptBlock(this.GetType(), "openconnection", "alert('" + ex.Message + "');", true);
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                throw;
            //    return "-1";
            }
        }
        //ended ashish code
        //Priyanks 28-03-2018
        public string GetExecuteScalarForUDT_ReturnHAW(string SPName, SqlParameter[] param = null)
        {

            try
            {
                string result = "";
                if (string.IsNullOrEmpty(SPName) == false)
                {
                    SqlCommand com = new SqlCommand(SPName, conn);
                    com.CommandType = CommandType.StoredProcedure;
                    com.CommandTimeout = 0;
                    if (param != null)
                    {
                        com.Parameters.AddRange(param);
                    }


                    conn.Open();
                    // result= com.ExecuteNonQuery();
                    SqlParameter returnParameter = com.Parameters.Add("RetVal", SqlDbType.VarChar);
                    returnParameter.Direction = ParameterDirection.ReturnValue;
                    com.ExecuteNonQuery();
                    string HAWID = com.Parameters["@hawbid_Guid"].Value.ToString();
                   // result = Convert.ToString(returnParameter.Value);
                   result = Convert.ToString(HAWID);
                    //object a = com.ExecuteScalar();
                    //if (a != null)
                    //    result = (int)a;

                    conn.Close();

                    return result;
                }
                else
                {
                    return "Failed";
                    //return -1;
                }
            }
            catch (Exception ex)
            {
                //objscript.RegisterClientScriptBlock(this.GetType(), "openconnection", "alert('" + ex.Message + "');", true);
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                throw;
               // return "Failed";
            }
        }



        public Dictionary<string, string>GetExecuteScalarForEOD(string SPName, SqlParameter[] param = null)
        {
            var result = new Dictionary<string, string>();
            try
            {
                if (string.IsNullOrEmpty(SPName) == false)
                {
                    SqlCommand com = new SqlCommand(SPName, conn);
                    com.CommandType = CommandType.StoredProcedure;
                    com.CommandTimeout = 0;
                    if (param != null)
                    {
                        com.Parameters.AddRange(param);
                    }



                    conn.Open();
                    // SqlParameter returnParameter = com.Parameters.Add("@retStatus", SqlDbType.VarChar);
                    // returnParameter.Direction = ParameterDirection.ReturnValue;
                    //SqlParameter returnParameter1 = com.Parameters.Add("@retMessage", SqlDbType.VarChar);
                    //returnParameter.Direction = ParameterDirection.ReturnValue;
                    com.ExecuteNonQuery();
                    string RetStatus = com.Parameters["@retStatus"].Value.ToString();
                    string Retmessage = com.Parameters["@retMessage"].Value.ToString();
                    result.Add("ReturnStatus", Convert.ToString(RetStatus));
                    result.Add("Retmessage", Convert.ToString(Retmessage));
                    conn.Close();
                    return result;
                }
                else
                {
                    return result;
                }
            }
            catch (Exception)
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                throw;
            }
        }

        public string GetExecuteScalarForUDT_ReturnRO_Id(string SPName, SqlParameter[] param = null)
        {

            try
            {
                string result = "";
                string Finalresult = "";
                if (string.IsNullOrEmpty(SPName) == false)
                {
                    SqlCommand com = new SqlCommand(SPName, conn);
                    com.CommandType = CommandType.StoredProcedure;
                    com.CommandTimeout = 0;
                    if (param != null)
                    {
                        com.Parameters.AddRange(param);
                    }


                    conn.Open();
                    // result= com.ExecuteNonQuery();
                    SqlParameter returnParameter = com.Parameters.Add("RetVal", SqlDbType.VarChar);
                    returnParameter.Direction = ParameterDirection.ReturnValue;
                    com.ExecuteNonQuery();
                    string ROID = com.Parameters["@releaseorder_Guid"].Value.ToString();
                    Finalresult = Convert.ToString(returnParameter.Value);
                    result = Convert.ToString(ROID);
                    //object a = com.ExecuteScalar();
                    //if (a != null)
                    //    result = (int)a;

                    conn.Close();
                    if (Finalresult!="0")
                    {
                        return result=Finalresult;
                    }
                    return result;
                }
                else
                {
                    return result;
                    //return -1;
                }
            }
            catch (Exception ex)
            {
                //objscript.RegisterClientScriptBlock(this.GetType(), "openconnection", "alert('" + ex.Message + "');", true);
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }

                throw;

            }
        }
        public Dictionary<string, string> GetExecuteScalarForUDT_ReturnValueAndRO_Id(string SPName, SqlParameter[] param = null)
        {
            var result = new Dictionary<string, string>();
            try
            {             
                if (string.IsNullOrEmpty(SPName) == false)
                {
                    SqlCommand com = new SqlCommand(SPName, conn);
                    com.CommandType = CommandType.StoredProcedure;
                    com.CommandTimeout = 0;
                    if (param != null)
                    {
                        com.Parameters.AddRange(param);
                    }
                    
                    conn.Open();
                    SqlParameter returnParameter = com.Parameters.Add("RetVal", SqlDbType.VarChar);
                    returnParameter.Direction = ParameterDirection.ReturnValue;
                    com.ExecuteNonQuery();
                    string ROID = com.Parameters["@releaseorder_Guid"].Value.ToString();
                    result.Add("ReturnValue",Convert.ToString(returnParameter.Value));
                    result.Add("ROID", Convert.ToString(ROID));
                    conn.Close();
                    return result;
                }
                else
                {
                    return result;
                }
            }
            catch (Exception)
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                throw;
            }
        }

        public Dictionary<string, string> GetExecuteScalarForUDTForMaster(string SPName, SqlParameter[] param = null)
        {
            var result = new Dictionary<string, string>();
            try
            {
                if (string.IsNullOrEmpty(SPName) == false)
                {
                    SqlCommand com = new SqlCommand(SPName, conn);
                    com.CommandType = CommandType.StoredProcedure;
                    com.CommandTimeout = 0;
                    if (param != null)
                    {
                        com.Parameters.AddRange(param);
                    }

                    conn.Open();
                    SqlParameter returnParameter = com.Parameters.Add("RetVal", SqlDbType.VarChar);
                    returnParameter.Direction = ParameterDirection.ReturnValue;
                    com.ExecuteNonQuery();
                    string ReturnID = com.Parameters["@ReturnID"].Value.ToString();
                    result.Add("ReturnValue", Convert.ToString(returnParameter.Value));
                    result.Add("ReturnID", Convert.ToString(ReturnID));
                    conn.Close();

                    return result;
                }
                else
                {
                    return result;
                }
            }
            catch (Exception ex)
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                return result;
            }
        }

        public string GetExecuteScalarForDeliveryId_Return(string SPName, SqlParameter[] param = null)
        {

            try
            {
                string result = "";
                if (string.IsNullOrEmpty(SPName) == false)
                {
                    SqlCommand com = new SqlCommand(SPName, conn);
                    com.CommandType = CommandType.StoredProcedure;
                    com.CommandTimeout = 0;
                    if (param != null)
                    {
                        com.Parameters.AddRange(param);
                    }


                    conn.Open();
                    // result= com.ExecuteNonQuery();
                    SqlParameter returnParameter = com.Parameters.Add("RetVal", SqlDbType.VarChar);
                    returnParameter.Direction = ParameterDirection.ReturnValue;
                    com.ExecuteNonQuery();
                    string SHIPID = com.Parameters["@deliveryorder_guid"].Value.ToString();                    
                    if (SHIPID == null || SHIPID == "")
                    {
                        result = Convert.ToString(returnParameter.Value);
                    }
                    else {
                        result = Convert.ToString(SHIPID);
                    }
                    
                    //object a = com.ExecuteScalar();
                    //if (a != null)
                    //    result = (int)a;

                    conn.Close();

                    return result;
                }
                else
                {
                    return "Failed";
                    //return -1;
                }
            }
            catch (Exception)
            {
                //objscript.RegisterClientScriptBlock(this.GetType(), "openconnection", "alert('" + ex.Message + "');", true);
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                throw;
                //return "Failed";
            }
        }
        public string GetExecuteScalarForUDT_DO_PackingReturn(string SPName, SqlParameter[] param = null)
        {

            try
            {
                string result = "";
                if (string.IsNullOrEmpty(SPName) == false)
                {
                    SqlCommand com = new SqlCommand(SPName, conn);
                    com.CommandType = CommandType.StoredProcedure;
                    com.CommandTimeout = 0;
                    if (param != null)
                    {
                        com.Parameters.AddRange(param);
                    }


                    conn.Open();
                    //result= com.ExecuteNonQuery();
                    SqlParameter returnParameter = com.Parameters.Add("RetVal", SqlDbType.Int);
                    returnParameter.Direction = ParameterDirection.ReturnValue;
                    com.ExecuteNonQuery();

                    result = Convert.ToString(returnParameter.Value);
                    //object a = com.ExecuteScalar();
                    //if (a != null)
                    //    result = (int)a;

                    conn.Close();

                    return result;
                }
                else
                {
                    return "Sucess";
                }
            }
            catch (Exception ex)
            {
                //objscript.RegisterClientScriptBlock(this.GetType(), "openconnection", "alert('" + ex.Message + "');", true);
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }

                throw;
            }
        }
        public Dictionary<string, string> GetExecuteScalarForUDT_ReturnValueAndTransfer_Id(string SPName, SqlParameter[] param = null)
        {
            var result = new Dictionary<string, string>();
            try
            {

                if (string.IsNullOrEmpty(SPName) == false)
                {
                    SqlCommand com = new SqlCommand(SPName, conn);
                    com.CommandType = CommandType.StoredProcedure;
                    com.CommandTimeout = 0;
                    if (param != null)
                    {
                        com.Parameters.AddRange(param);
                    }


                    conn.Open();
                    // result= com.ExecuteNonQuery();
                    SqlParameter returnParameter = com.Parameters.Add("RetVal", SqlDbType.VarChar);
                    returnParameter.Direction = ParameterDirection.ReturnValue;
                    com.ExecuteNonQuery();
                    string VaultID = com.Parameters["@VT_Shipment_Guid"].Value.ToString();
                    string Hawbid = com.Parameters["@VT_HAWB_Guid"].Value.ToString();
                    result.Add("ReturnValue", Convert.ToString(returnParameter.Value));
                    result.Add("VaultTransferID", Convert.ToString(VaultID));
                    result.Add("Hawbid", Convert.ToString(Hawbid));
                    //object a = com.ExecuteScalar();
                    //if (a != null)
                    //    result = (int)a;

                    conn.Close();

                    return result;
                }
                else
                {
                    return result;
                    //return -1;
                }
            }
            catch (Exception ex)
            {
                //objscript.RegisterClientScriptBlock(this.GetType(), "openconnection", "alert('" + ex.Message + "');", true);
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }

                return result;
            }
        }
        public Dictionary<string, string> GetExecuteScalarForUDT_VaultReturnValueAndTransfer_Id(string SPName, SqlParameter[] param = null)
        {
            var result = new Dictionary<string, string>();
            try
            {

                if (string.IsNullOrEmpty(SPName) == false)
                {
                    SqlCommand com = new SqlCommand(SPName, conn);
                    com.CommandType = CommandType.StoredProcedure;
                    com.CommandTimeout = 0;
                    if (param != null)
                    {
                        com.Parameters.AddRange(param);
                    }


                    conn.Open();
                    // result= com.ExecuteNonQuery();
                    SqlParameter returnParameter = com.Parameters.Add("RetVal", SqlDbType.VarChar);
                    returnParameter.Direction = ParameterDirection.ReturnValue;
                    com.ExecuteNonQuery();
                    string VaultID = com.Parameters["@vaulttransfer_Guid"].Value.ToString();
                    string Hawbid = com.Parameters["@vaulttransfer_hawb_Guid"].Value.ToString();
                    result.Add("ReturnValue", Convert.ToString(returnParameter.Value));
                    result.Add("VaultTransferID", Convert.ToString(VaultID));
                    result.Add("Hawbid", Convert.ToString(Hawbid));
                    //object a = com.ExecuteScalar();
                    //if (a != null)
                    //    result = (int)a;

                    conn.Close();

                    return result;
                }
                else
                {
                    return result;
                    //return -1;
                }
            }
            catch (Exception ex)
            {
                //objscript.RegisterClientScriptBlock(this.GetType(), "openconnection", "alert('" + ex.Message + "');", true);
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }

                return result;
            }
        }
        public Dictionary<string, string> GetExecuteScalarForUDT_ReturnOwnershipChange_Id(string SPName, SqlParameter[] param = null)
        {
            var result = new Dictionary<string, string>();
            try
            {

                if (string.IsNullOrEmpty(SPName) == false)
                {
                    SqlCommand com = new SqlCommand(SPName, conn);
                    com.CommandType = CommandType.StoredProcedure;
                    com.CommandTimeout = 0;
                    if (param != null)
                    {
                        com.Parameters.AddRange(param);
                    }


                    conn.Open();
                    // result= com.ExecuteNonQuery();
                    SqlParameter returnParameter = com.Parameters.Add("RetVal", SqlDbType.VarChar);
                    returnParameter.Direction = ParameterDirection.ReturnValue;
                    com.ExecuteNonQuery();
                    string OC_Guid = com.Parameters["@OC_Shipment_Guid"].Value.ToString();
                    string OC_HAWB_Guid = com.Parameters["@OC_HAWB_Guid"].Value.ToString();
                    result.Add("ReturnValue", Convert.ToString(returnParameter.Value));
                    result.Add("OC_Guid", Convert.ToString(OC_Guid));
                    result.Add("OC_HAWB_Guid", Convert.ToString(OC_HAWB_Guid));
                    //object a = com.ExecuteScalar();
                    //if (a != null)
                    //    result = (int)a;

                    conn.Close();

                    return result;
                }
                else
                {
                    return result;
                    //return -1;
                }
            }
            catch (Exception ex)
            {
                //objscript.RegisterClientScriptBlock(this.GetType(), "openconnection", "alert('" + ex.Message + "');", true);
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }

                return result;
            }
        }
        public string GetExecuteScalarForTracking(string SPName, SqlParameter[] param = null)
        {

            try
            {
                string result = "";
                if (string.IsNullOrEmpty(SPName) == false)
                {
                    SqlCommand com = new SqlCommand(SPName, conn);
                    com.CommandType = CommandType.StoredProcedure;
                    com.CommandTimeout = 0;
                    if (param != null)
                    {
                        com.Parameters.AddRange(param);
                    }


                    conn.Open();
                    // result= com.ExecuteNonQuery();
                    SqlParameter returnParameter = com.Parameters.Add("RetVal", SqlDbType.VarChar);
                    returnParameter.Direction = ParameterDirection.ReturnValue;
                    com.ExecuteNonQuery();
                    //string HAWID = com.Parameters["@hawbid_Guid"].Value.ToString();
                    result = Convert.ToString(returnParameter.Value);
                    // result = Convert.ToString(HAWID);
                    //object a = com.ExecuteScalar();
                    //if (a != null)
                    //    result = (int)a;

                    conn.Close();

                    return result;
                }
                else
                {
                    return "Failed";
                    //return -1;
                }
            }
            catch (Exception ex)
            {
                //objscript.RegisterClientScriptBlock(this.GetType(), "openconnection", "alert('" + ex.Message + "');", true);
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }

                return "Failed";
            }
        }
        public DataSet GetStoreProcedureScalarResult_DOM(string SPName)
        {
            try
            {
                if (string.IsNullOrEmpty(SPName) == false)
                {
                    SqlCommand com = new SqlCommand(SPName, conn);
                    com.CommandType = CommandType.StoredProcedure;
                    com.CommandTimeout = 0;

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
            catch (Exception ex)
            {
                //objscript.RegisterClientScriptBlock(this.GetType(), "openconnection", "alert('" + ex.Message + "');", true);
                throw;
            }
        }
        public String GetConsigneeReportName(string SPName, SqlParameter[] param = null)
        {

            try
            {
                string result = "";
                if (string.IsNullOrEmpty(SPName) == false)
                {
                    SqlCommand com = new SqlCommand(SPName, conn);
                    com.CommandType = CommandType.StoredProcedure;
                    com.CommandTimeout = 0;
                    if (param != null)
                    {
                        com.Parameters.AddRange(param);
                    }
                    conn.Open();

                    com.ExecuteNonQuery();
                    SqlDataAdapter da = new SqlDataAdapter(com);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    DataTable dt = ds.Tables[0];
                    foreach (DataRow dr in dt.Rows)
                    {
                        result = Convert.ToString(dr["ReportName"]);
                    }
                    conn.Close();
                    return result;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }

                return "Failed";
            }
        }
        public EODStatusInConsigneeReportModel GetEODStatusInConsigneeReport(string SPName, SqlParameter[] param = null)
        {
            EODStatusInConsigneeReportModel EODStatusModel = new EODStatusInConsigneeReportModel();
            try
            {
                if (string.IsNullOrEmpty(SPName) == false)
                {
                    SqlCommand com = new SqlCommand(SPName, conn);
                    com.CommandType = CommandType.StoredProcedure;
                    com.CommandTimeout = 0;
                    if (param != null)
                    {
                        com.Parameters.AddRange(param);
                    }
                    conn.Open();
                    SqlParameter returnParameter2 = com.Parameters.Add("@retStatus", SqlDbType.VarChar, 25);
                    returnParameter2.Direction = ParameterDirection.Output;
                    SqlParameter returnParameter3 = com.Parameters.Add("@retMessage", SqlDbType.VarChar, 1000);
                    returnParameter3.Direction = ParameterDirection.Output;
                    SqlParameter returnParameter = com.Parameters.Add("RetVal", SqlDbType.VarChar);
                    returnParameter.Direction = ParameterDirection.ReturnValue;

                    com.ExecuteNonQuery();
                    string retStatus = com.Parameters["@retStatus"].Value.ToString();
                    string retMessage = com.Parameters["@retMessage"].Value.ToString();
                    SqlDataAdapter da = new SqlDataAdapter(com);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    DataTable dt = ds.Tables[0];
                    List<BranchListModel> BranchList = new List<BranchListModel>();
                    foreach (DataRow dr in dt.Rows)
                    {
                        BranchListModel branch = new BranchListModel();
                        branch.BranchName = Convert.ToString(dr["branchname"]);
                        branch.InventoryDate = Convert.ToString(dr["InventoryDate"]);
                        BranchList.Add(branch);
                    }
                    EODStatusModel.response = retStatus;
                    EODStatusModel.responseMessage = retMessage;
                    EODStatusModel.BranchList = BranchList;
                    conn.Close();
                    return EODStatusModel;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }

                return EODStatusModel;
            }
        }


        /*AnithaByval - ReleaseTransfer */
        public Dictionary<string, string> GetExecuteScalarForUDT_retStatus_retMsg_ShipmentId(string SPName, SqlParameter[] param = null)
        {
            var result = new Dictionary<string, string>();
            try
            {

                if (string.IsNullOrEmpty(SPName) == false)
                {
                    SqlCommand com = new SqlCommand(SPName, conn);
                    com.CommandType = CommandType.StoredProcedure;
                    com.CommandTimeout = 0;
                    if (param != null)
                    {
                        com.Parameters.AddRange(param);
                    }


                    conn.Open();
                    // result= com.ExecuteNonQuery();
                    SqlParameter returnParameter = com.Parameters.Add("RetVal", SqlDbType.VarChar);
                    returnParameter.Direction = ParameterDirection.ReturnValue;
                    com.ExecuteNonQuery();
                    string ShipmentId = com.Parameters["@Shipmentid_Guid"].Value.ToString();
                    string retStatus = com.Parameters["@retStatus"].Value.ToString();
                    string retMessage = com.Parameters["@retMessage"].Value.ToString();
                    //result.Add("ReturnValue", Convert.ToString(returnParameter.Value));
                    result.Add("Shipmentid_Guid", Convert.ToString(ShipmentId));
                    result.Add("retStatus", Convert.ToString(retStatus));
                    result.Add("retMessage", Convert.ToString(retMessage));
                    //object a = com.ExecuteScalar();
                    //if (a != null)
                    //    result = (int)a;

                    conn.Close();

                    return result;
                }
                else
                {
                    return result;
                    //return -1;
                }
            }
            catch (Exception ex)
            {
                //objscript.RegisterClientScriptBlock(this.GetType(), "openconnection", "alert('" + ex.Message + "');", true);
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }

                return result;
            }
        }
        /*AnithaByval - ReleaseTransfer */

        public EODModelStatus GetEODStatusReport(string SPName, SqlParameter[] param = null)
        {
            EODModelStatus EODModelStatus = new EODModelStatus();
            try
            {
                if (string.IsNullOrEmpty(SPName) == false)
                {
                    SqlCommand com = new SqlCommand(SPName, conn);
                    com.CommandType = CommandType.StoredProcedure;
                    com.CommandTimeout = 0;
                    if (param != null)
                    {
                        com.Parameters.AddRange(param);
                    }
                    conn.Open();
                    //SqlParameter returnParameter2 = com.Parameters.Add("@retStatus", SqlDbType.VarChar, 25);
                    //returnParameter2.Direction = ParameterDirection.Output;
                    //SqlParameter returnParameter3 = com.Parameters.Add("@retMessage", SqlDbType.VarChar, 1000);
                    //returnParameter3.Direction = ParameterDirection.Output;
                    SqlParameter returnParameter = com.Parameters.Add("RetVal", SqlDbType.VarChar);
                    returnParameter.Direction = ParameterDirection.ReturnValue;

                    com.ExecuteNonQuery();
                    //string retStatus = com.Parameters["@retStatus"].Value.ToString();
                    //string retMessage = com.Parameters["@retMessage"].Value.ToString();
                    SqlDataAdapter da = new SqlDataAdapter(com);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    DataTable dt = ds.Tables[0];
                    List<BranchEODModel> BranchEODList = new List<BranchEODModel>();
                    foreach (DataRow dr in dt.Rows)
                    {
                        BranchEODModel branchEOD = new BranchEODModel();
                        branchEOD.BranchName = Convert.ToString(dr["BranchName"]);
                        branchEOD.EODDate = Convert.ToString(dr["EODDate"]);
                        BranchEODList.Add(branchEOD);
                    }
                    //EODModelStatus.response = retStatus;
                    //EODModelStatus.responseMessage = retMessage;
                    EODModelStatus.BranchEODList = BranchEODList;
                    conn.Close();
                    return EODModelStatus;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }

                return EODModelStatus;
            }
        }
        public Dictionary<string, string> GetExecuteScalarForInsertETFDeatailApproved(string SPName, SqlParameter[] param = null)
        {
            var result = new Dictionary<string, string>();
            try
            {
                if (!string.IsNullOrEmpty(SPName))
                {
                    SqlCommand com = new SqlCommand(SPName, conn);
                    com.CommandType = CommandType.StoredProcedure;
                    com.CommandTimeout = 0;
                    if (param != null)
                    {
                        com.Parameters.AddRange(param);
                    }

                    conn.Open();
                    com.ExecuteNonQuery();
                    string retStatus = com.Parameters["@retStatus"].Value.ToString();
                    string retMessage = com.Parameters["@retMessage"].Value.ToString();
                    result.Add("retStatus", Convert.ToString(retStatus));
                    result.Add("retMessage", Convert.ToString(retMessage));
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                result.Add("ReturnStatus", "Exception");
                result.Add("Retmessage", ex.Message);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
            return result;
        }
        public Dictionary<string, string> GetExecuteScalarForInsertETFDeatail(string SPName, SqlParameter[] param = null)
        {
            var result = new Dictionary<string, string>();
            try
            {
                if (!string.IsNullOrEmpty(SPName))
                {
                    SqlCommand com = new SqlCommand(SPName, conn);
                    com.CommandType = CommandType.StoredProcedure;
                    com.CommandTimeout = 0;
                    if (param != null)
                    {
                        com.Parameters.AddRange(param);
                    }

                    conn.Open();
                    com.ExecuteNonQuery();
                    string retStatus = com.Parameters["@retStatus"].Value.ToString();
                    string retMessage = com.Parameters["@retMessage"].Value.ToString();
                    result.Add("retStatus", Convert.ToString(retStatus));
                    result.Add("retMessage", Convert.ToString(retMessage));
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                result.Add("ReturnStatus", "Exception");
                result.Add("Retmessage", ex.Message);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
            return result;
        }
        public Dictionary<string, string> GetExecuteScalarForDealInETF_retStatus_retMsg_DealInId(string SPName, SqlParameter[] param = null)
        {
            var result = new Dictionary<string, string>();
            try
            {

                if (string.IsNullOrEmpty(SPName) == false)
                {
                    SqlCommand com = new SqlCommand(SPName, conn);
                    com.CommandType = CommandType.StoredProcedure;
                    com.CommandTimeout = 0;
                    if (param != null)
                    {
                        com.Parameters.AddRange(param);
                    }


                    conn.Open();
                    // result= com.ExecuteNonQuery();
                    SqlParameter returnParameter = com.Parameters.Add("RetVal", SqlDbType.VarChar);
                    returnParameter.Direction = ParameterDirection.ReturnValue;
                    com.ExecuteNonQuery();
                    string DealInId = com.Parameters["@dealinid"].Value.ToString();
                    string retStatus = com.Parameters["@retStatus"].Value.ToString();
                    string retMessage = com.Parameters["@retMessage"].Value.ToString();
                    //result.Add("ReturnValue", Convert.ToString(returnParameter.Value));
                    result.Add("DealInId", Convert.ToString(DealInId));
                    result.Add("retStatus", Convert.ToString(retStatus));
                    result.Add("retMessage", Convert.ToString(retMessage));
                    //object a = com.ExecuteScalar();
                    //if (a != null)
                    //    result = (int)a;

                    conn.Close();

                    return result;
                }
                else
                {
                    return result;
                    //return -1;
                }
            }
            catch (Exception ex)
            {
                //objscript.RegisterClientScriptBlock(this.GetType(), "openconnection", "alert('" + ex.Message + "');", true);
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }

                return result;
            }
        }
        public Dictionary<string, string> GetExecuteScalarForInsertETFDocument(string SPName, SqlParameter[] param = null)
        {
            var result = new Dictionary<string, string>();
            try
            {
                if (!string.IsNullOrEmpty(SPName))
                {
                    SqlCommand com = new SqlCommand(SPName, conn);
                    com.CommandType = CommandType.StoredProcedure;
                    com.CommandTimeout = 0;
                    if (param != null)
                    {
                        com.Parameters.AddRange(param);
                    }

                    conn.Open();
                    com.ExecuteNonQuery();
                    string documentid = com.Parameters["@documentid"].Value.ToString();
                    result.Add("documentid", Convert.ToString(documentid));
                    string retStatus = com.Parameters["@retStatus"].Value.ToString();
                    string retMessage = com.Parameters["@retMessage"].Value.ToString();
                    result.Add("retStatus", Convert.ToString(retStatus));
                    result.Add("retMessage", Convert.ToString(retMessage));
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                result.Add("ReturnStatus", "Exception");
                result.Add("Retmessage", ex.Message);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
            return result;
        }
        public Dictionary<string, string> GetExecuteScalarForDealInETFForBarInsert(string SPName, SqlParameter[] param = null)
        {
            var result = new Dictionary<string, string>();
            try
            {

                if (string.IsNullOrEmpty(SPName) == false)
                {
                    SqlCommand com = new SqlCommand(SPName, conn);
                    com.CommandType = CommandType.StoredProcedure;
                    com.CommandTimeout = 0;
                    if (param != null)
                    {
                        com.Parameters.AddRange(param);
                    }


                    conn.Open();
                    // result= com.ExecuteNonQuery();

                    com.ExecuteNonQuery();
                    string retStatus = com.Parameters["@retStatus"].Value.ToString();
                    string retMessage = com.Parameters["@retMessage"].Value.ToString();
                    result.Add("retStatus", Convert.ToString(retStatus));
                    result.Add("retMessage", Convert.ToString(retMessage));
                    //object a = com.ExecuteScalar();
                    //if (a != null)
                    //    result = (int)a;

                    conn.Close();

                    return result;
                }
                else
                {
                    return result;
                    //return -1;
                }
            }
            catch (Exception ex)
            {
                //objscript.RegisterClientScriptBlock(this.GetType(), "openconnection", "alert('" + ex.Message + "');", true);
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }

                return result;
            }
        }
        public Dictionary<string, object> GetExecuteScalarForOpenrackDetail_PalletAdd(string SPName, SqlParameter[] param = null)
        {
            var result = new Dictionary<string, object>();
            try
            {
                if (!string.IsNullOrEmpty(SPName))
                {
                    using (SqlCommand com = new SqlCommand(SPName, conn))
                    {
                        com.CommandType = CommandType.StoredProcedure;
                        com.CommandTimeout = 0;
                        if (param != null)
                        {
                            com.Parameters.AddRange(param);
                        }

                        DataSet ds = new DataSet();
                        using (SqlDataAdapter da = new SqlDataAdapter(com))
                        {
                            conn.Open();
                            da.Fill(ds);
                        }

                        // Add DataSet to the result dictionary
                        result["DataSet"] = ds;
                        string NewBoxNumber = com.Parameters["@newBoxNumber"].Value.ToString();
                        // Get the output parameter value
                        result.Add("NewBoxNumber", Convert.ToString(NewBoxNumber));
                    }
                }
                else
                {
                    result["Error"] = "SPName is null or empty";
                }
            }
            catch (Exception ex)
            {
                result["Error"] = ex.Message;
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
            return result;
        }
        public Dictionary<string, object> GetExecuteScalarForOpenrackDetail_RackAdd(string SPName, SqlParameter[] param = null)
        {
            var result = new Dictionary<string, object>();
            try
            {
                if (!string.IsNullOrEmpty(SPName))
                {
                    using (SqlCommand com = new SqlCommand(SPName, conn))
                    {
                        com.CommandType = CommandType.StoredProcedure;
                        com.CommandTimeout = 0;
                        if (param != null)
                        {
                            com.Parameters.AddRange(param);
                        }

                        DataSet ds = new DataSet();
                        using (SqlDataAdapter da = new SqlDataAdapter(com))
                        {
                            conn.Open();
                            da.Fill(ds);
                        }

                        // Add DataSet to the result dictionary
                        result["DataSet"] = ds;
                        string newBoxNumber = com.Parameters["@newBoxNumber"].Value.ToString();
                        // Get the output parameter value
                        result.Add("newBoxNumber", Convert.ToString(newBoxNumber));
                        string retStatus = com.Parameters["@retStatus"].Value.ToString();
                        result.Add("retStatus", Convert.ToString(retStatus));
                        string retMessage = com.Parameters["@retMessage"].Value.ToString();
                        result.Add("retMessage", Convert.ToString(retMessage));

                    }
                }
                else
                {
                    result["Error"] = "SPName is null or empty";
                }
            }
            catch (Exception ex)
            {
                result["Error"] = ex.Message;
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
            return result;
        }
        public Dictionary<string, string> GetExecuteScalarForRackAvaialability(string SPName, SqlParameter[] param = null)
        {
            var result = new Dictionary<string, string>();
            try
            {
                if (!string.IsNullOrEmpty(SPName))
                {
                    SqlCommand com = new SqlCommand(SPName, conn);
                    com.CommandType = CommandType.StoredProcedure;
                    com.CommandTimeout = 0;
                    if (param != null)
                    {
                        com.Parameters.AddRange(param);
                    }

                    conn.Open();
                    com.ExecuteNonQuery();
                    string isRackVisible = com.Parameters["@isRackVisible"].Value.ToString();
                    string isPalletVisible = com.Parameters["@isPalletVisible"].Value.ToString();
                    result.Add("isRackVisible", Convert.ToString(isRackVisible));
                    result.Add("isPalletVisible", Convert.ToString(isPalletVisible));
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                result.Add("ReturnStatus", "Exception");
                result.Add("Retmessage", ex.Message);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
            return result;
        }
        public Tuple<DataSet, Dictionary<string, string>> GetExecuteScalarForExcelUpload(string SPName, SqlParameter[] param = null)
        {
            var result = new Dictionary<string, string>();
            DataSet ds = new DataSet();

            try
            {
                if (!string.IsNullOrEmpty(SPName))
                {
                    using (SqlCommand com = new SqlCommand(SPName, conn))
                    {
                        com.CommandType = CommandType.StoredProcedure;
                        com.CommandTimeout = 0;
                        if (param != null)
                        {
                            com.Parameters.AddRange(param);
                        }

                        using (SqlDataAdapter da = new SqlDataAdapter(com))
                        {
                            da.Fill(ds);
                        }

                        // Retrieve the return status and message
                        string RetStatus = com.Parameters["@retStatus"].Value.ToString();
                        string Retmessage = com.Parameters["@retMessage"].Value.ToString();
                        string isProlematic = com.Parameters["@isProlematic"].Value.ToString();
                        string problematicDispMessage = com.Parameters["@problematicDispMessage"].Value.ToString();
                        result.Add("ReturnStatus", RetStatus);
                        result.Add("Retmessage", Retmessage);
                        result.Add("IsProlematic", isProlematic);
                        result.Add("ProblematicDispMessage", problematicDispMessage);
                    }

                    return new Tuple<DataSet, Dictionary<string, string>>(ds, result);
                }
                else
                {
                    return new Tuple<DataSet, Dictionary<string, string>>(new DataSet(), result);
                }
            }
            catch (Exception)
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                throw;
            }
        }
        public Dictionary<string, string> GetExecuteScalarForETF(string SPName, SqlParameter[] param = null)
        {
            var result = new Dictionary<string, string>();
            try
            {
                if (!string.IsNullOrEmpty(SPName))
                {
                    SqlCommand com = new SqlCommand(SPName, conn);
                    com.CommandType = CommandType.StoredProcedure;
                    com.CommandTimeout = 0;
                    if (param != null)
                    {
                        com.Parameters.AddRange(param);
                    }

                    conn.Open();
                    com.ExecuteNonQuery();
                    string RetStatus = com.Parameters["@retStatus"].Value.ToString();
                    string Retmessage = com.Parameters["@retMessage"].Value.ToString();
                    string dealoutid = com.Parameters["@dealoutid"].Value.ToString();

                    result.Add("retStatus", RetStatus);
                    result.Add("retMessage", Retmessage);
                    result.Add("RetShipmentGuid", dealoutid);

                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                result.Add("ReturnStatus", "Exception");
                result.Add("Retmessage", ex.Message);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
            return result;
        }
        public Dictionary<string, string> GetExecuteScalarForUDTETF(string SPName, SqlParameter[] param = null)
        {
            try
            {
                var result = new Dictionary<string, string>();
                if (string.IsNullOrEmpty(SPName) == false)
                {
                    SqlCommand com = new SqlCommand(SPName, conn);
                    com.CommandType = CommandType.StoredProcedure;
                    com.CommandTimeout = 0;
                    if (param != null)
                    {
                        com.Parameters.AddRange(param);
                    }

                    conn.Open();

                    com.ExecuteNonQuery();
                    string RetStatus = com.Parameters["@retStatus"].Value.ToString();
                    string Retmessage = com.Parameters["@retMessage"].Value.ToString();

                    result.Add("retStatus", RetStatus);
                    result.Add("retMessage", Retmessage);


                    conn.Close();

                    return result;
                }
                else
                {
                    return result;

                }
            }
            catch (Exception)
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                //return -1;
                throw;
            }
        }
        public Tuple<DataSet, Dictionary<string, string>> GetExecuteScalarForExcelUploadDO(string SPName, SqlParameter[] param = null)
        {
            try
            {
                var result = new Dictionary<string, string>();
                DataSet ds = new DataSet();

                if (string.IsNullOrEmpty(SPName) == false)
                {
                    SqlCommand com = new SqlCommand(SPName, conn);
                    com.CommandType = CommandType.StoredProcedure;
                    com.CommandTimeout = 0;

                    if (param != null)
                    {
                        com.Parameters.AddRange(param);
                    }

                    // Create SqlDataAdapter and fill the DataSet
                    SqlDataAdapter da = new SqlDataAdapter(com);
                    conn.Open();
                    da.Fill(ds);

                    // Get output parameters
                    if (com.Parameters.Contains("@retStatus"))
                        result.Add("ReturnStatus", com.Parameters["@retStatus"].Value.ToString());

                    if (com.Parameters.Contains("@retMessage"))
                        result.Add("Retmessage", com.Parameters["@retMessage"].Value.ToString());

                    conn.Close();
                    return new Tuple<DataSet, Dictionary<string, string>>(ds, result);
                }
                else
                {
                    return new Tuple<DataSet, Dictionary<string, string>>(ds, result);
                }
            }
            catch (Exception ex)
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                Console.WriteLine($"Error in GetExecuteScalarForExcelUpload: {ex.Message}");
                throw;
            }
        }
        public DataSet GetExecuteScalarForEtfDIEdit(string SPName, SqlParameter[] param = null)
        {
            var ds = new DataSet();
            try
            {
                if (string.IsNullOrEmpty(SPName) == false)
                {
                    SqlCommand com = new SqlCommand(SPName, conn);
                    com.CommandType = CommandType.StoredProcedure;
                    com.CommandTimeout = 0;
                    if (param != null)
                    {
                        com.Parameters.AddRange(param);
                    }

                    conn.Open();

                    // Create SqlDataAdapter to fill the DataSet
                    SqlDataAdapter adapter = new SqlDataAdapter(com);
                    adapter.Fill(ds);

                    // Get the output parameter value
                    string maxGroupNo = com.Parameters["@maxGroupNo"].Value.ToString();

                    // Create a new DataTable to store the output parameter
                    DataTable dtParams = new DataTable("OutputParameters");
                    dtParams.Columns.Add("ParameterName", typeof(string));
                    dtParams.Columns.Add("ParameterValue", typeof(string));

                    // Add the output parameter to this table
                    DataRow row = dtParams.NewRow();
                    row["ParameterName"] = "maxGroupNo";
                    row["ParameterValue"] = maxGroupNo;
                    dtParams.Rows.Add(row);

                    // Add this table to the DataSet
                    ds.Tables.Add(dtParams);

                    conn.Close();
                    return ds;
                }
                else
                {
                    return ds;
                }
            }
            catch (Exception ex)
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                throw;
            }
        }
        public String GeReportName(string SPName, SqlParameter[] param = null)
        {

            try
            {
                string result = "";
                if (string.IsNullOrEmpty(SPName) == false)
                {
                    SqlCommand com = new SqlCommand(SPName, conn);
                    com.CommandType = CommandType.StoredProcedure;
                    com.CommandTimeout = 0;
                    if (param != null)
                    {
                        com.Parameters.AddRange(param);
                    }
                    conn.Open();

                    com.ExecuteNonQuery();
                    SqlDataAdapter da = new SqlDataAdapter(com);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    DataTable dt = ds.Tables[0];
                    foreach (DataRow dr in dt.Rows)
                    {
                        result = Convert.ToString(dr["reportName"]);
                    }
                    conn.Close();
                    return result;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }

                return "Failed";
            }
        }
        public Dictionary<string, string> GetExecuteScalarForClubShip(string SPName, SqlParameter[] param = null)
        {
            var result = new Dictionary<string, string>();
            try
            {
                if (string.IsNullOrEmpty(SPName) == false)
                {
                    SqlCommand com = new SqlCommand(SPName, conn);
                    com.CommandType = CommandType.StoredProcedure;
                    com.CommandTimeout = 0;
                    if (param != null)
                    {
                        com.Parameters.AddRange(param);
                    }

                    conn.Open();
                    com.ExecuteNonQuery();
                    string clubmovementheaderid = com.Parameters["@clubmovementheaderid"].Value.ToString();
                    string RetStatus = com.Parameters["@retStatus"].Value.ToString();
                    string Retmessage = com.Parameters["@retMessage"].Value.ToString();
                    result.Add("ReturnStatus", Convert.ToString(RetStatus));
                    result.Add("Retmessage", Convert.ToString(Retmessage));
                    result.Add("clubmovementheaderid", Convert.ToString(clubmovementheaderid));
                    conn.Close();
                    return result;
                }
                else
                {
                    return result;
                }
            }
            catch (Exception)
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                throw;
            }
        }
        public DataTable GetRichemontBillingCustomers()
        {
            return GetDataTable("usp_GetBillingCustome_Richemont");
        }
        public DataTable GetDataTable(string spName, SqlParameter[] param = null)
        {
            DataTable dt = new DataTable();

            try
            {
                SqlCommand com = new SqlCommand(spName, conn);
                com.CommandType = CommandType.StoredProcedure;
                com.CommandTimeout = 0;

                if (param != null)
                    com.Parameters.AddRange(param);

                conn.Open();

                using (SqlDataAdapter da = new SqlDataAdapter(com))
                {
                    da.Fill(dt);
                }

                conn.Close();
            }
            catch
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
                throw;
            }

            return dt;
        }
        public DataTable GetDataTableForExcelValidation(string SPName, SqlParameter[] param = null)
        {
            DataTable dt = new DataTable();

            try
            {
                if (!string.IsNullOrEmpty(SPName))
                {
                    SqlCommand com = new SqlCommand(SPName, conn);
                    com.CommandType = CommandType.StoredProcedure;
                    com.CommandTimeout = 0;

                    if (param != null)
                    {
                        com.Parameters.AddRange(param);
                    }

                    conn.Open();

                    using (SqlDataAdapter da = new SqlDataAdapter(com))
                    {
                        da.Fill(dt);
                    }

                    conn.Close();
                }
            }
            catch (Exception)
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                throw;
            }

            return dt;
        }
        public void ExecuteNonQuery(string spName, SqlParameter[] parameters)
        {
            using (SqlCommand cmd = new SqlCommand(spName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddRange(parameters);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }
        }
        public (Dictionary<string, string> Result, DataSet Data) GetDatasetDictResult(string SPName, SqlParameter[] param = null)
        {
            var result = new Dictionary<string, string>();
            var ds = new DataSet();

            try
            {
                if (!string.IsNullOrEmpty(SPName))
                {
                    using (SqlCommand com = new SqlCommand(SPName, conn))
                    {
                        com.CommandType = CommandType.StoredProcedure;
                        com.CommandTimeout = 0;

                        if (param != null)
                        {
                            com.Parameters.AddRange(param);
                        }

                        using (SqlDataAdapter da = new SqlDataAdapter(com))
                        {
                            conn.Open();
                            da.Fill(ds);

                            string retStatus = com.Parameters["@retStatus"].Value.ToString();
                            string retMessage = com.Parameters["@retMessage"].Value.ToString();
                            result.Add("retStatus", Convert.ToString(retStatus));
                            result.Add("retMessage", Convert.ToString(retMessage));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                result.Add("ReturnStatus", "Exception");
                result.Add("Retmessage", ex.Message);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
            return (result, ds);
        }
        public Dictionary<string, object> GetScalarSilverPalletAddResponse(string SPName, SqlParameter[] param = null)
        {
            var result = new Dictionary<string, object>();

            try
            {
                SqlCommand com = new SqlCommand(SPName, conn);
                com.CommandType = CommandType.StoredProcedure;
                com.CommandTimeout = 0;

                if (param != null)
                {
                    com.Parameters.AddRange(param);
                }

                SqlDataAdapter da = new SqlDataAdapter(com);
                DataTable dt = new DataTable();

                da.Fill(dt);

                string retStatus = com.Parameters["@retStatus"].Value.ToString();
                string retMessage = com.Parameters["@retMessage"].Value.ToString();

                result.Add("retStatus", retStatus);
                result.Add("retMessage", retMessage);

                if (dt.Rows.Count > 0)
                {
                    var data = new Dictionary<string, object>();

                    data["palletid"] = dt.Rows[0]["palletid"];
                    data["palletno"] = dt.Rows[0]["palletno"];
                    data["BoxCapacity"] = dt.Rows[0]["BoxCapacity"];
                    data["ETFShipmentID"] = dt.Rows[0]["ETFShipmentID"];

                    result.Add("data", data);
                }
            }
            catch (Exception ex)
            {
                result["retStatus"] = "Failed";
                result["retMessage"] = ex.Message;
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }

            return result;
        }
    }
}
