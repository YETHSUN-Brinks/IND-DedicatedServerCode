using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Data;

/// <summary>
/// Summary description for SqlHelper
/// </summary>
public class SqlHelper
{
    public string strConnectionString = "";
	public string strConnectionStringcdm = "";
    public SqlHelper()
    {
        strConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;
        //strConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["connectionStringUAT"].ConnectionString;
		strConnectionStringcdm = System.Configuration.ConfigurationManager.ConnectionStrings["connectionStringcdm"].ConnectionString;
    }

    public int ExecuteNonQuery(string query)
    {
        SqlConnection cnn = new SqlConnection(strConnectionString);
        SqlCommand cmd = new SqlCommand(query, cnn);
        if (query.StartsWith("INSERT") | query.StartsWith("insert") | query.StartsWith("UPDATE") | query.StartsWith("update") | query.StartsWith("DELETE") | query.StartsWith("delete"))
        {
            cmd.CommandType = CommandType.Text;
        }
        else
        {
            cmd.CommandType = CommandType.StoredProcedure;
        }
        int retval = 0;
        try
        {
            cnn.Open();
            retval = cmd.ExecuteNonQuery();
        }
        catch (Exception exp)
        {
            throw exp;
        }
        finally
        {
            if (cnn.State == ConnectionState.Open)
            {
                cnn.Close();
            }
        }
        return retval;
    }

    public int ExecuteNonQuery(string query, params SqlParameter[] parameters)
    {
        SqlConnection cnn = new SqlConnection(strConnectionString);
        SqlCommand cmd = new SqlCommand(query, cnn);
        if (query.StartsWith("INSERT") | query.StartsWith("insert") | query.StartsWith("UPDATE") | query.StartsWith("update") | query.StartsWith("DELETE") | query.StartsWith("delete"))
        {
            cmd.CommandType = CommandType.Text;
        }
        else
        {
            cmd.CommandType = CommandType.StoredProcedure;
        }
        for (int i = 0; i <= parameters.Length - 1; i++)
        {
            cmd.Parameters.Add(parameters[i]);
        }
        cnn.Open();
        int retval = cmd.ExecuteNonQuery();
        cnn.Close();
        return retval;
    }

    public object ExecuteScalar(string query)
    {
        SqlConnection cnn = new SqlConnection(strConnectionString);
        SqlCommand cmd = new SqlCommand(query, cnn);
        if (query.StartsWith("SELECT") | query.StartsWith("select"))
        {
            cmd.CommandType = CommandType.Text;
        }
        else
        {
            cmd.CommandType = CommandType.StoredProcedure;
        }
        cnn.Open();
        object retval = cmd.ExecuteScalar();
        cnn.Close();
        return retval;
    }


    public void ExecuteNonQuery1(string query, params SqlParameter[] parameters)
    {
        SqlConnection cnn = new SqlConnection(strConnectionString);
        SqlCommand cmd = new SqlCommand(query, cnn);
        if (query.StartsWith("INSERT") | query.StartsWith("insert") | query.StartsWith("UPDATE") | query.StartsWith("update") | query.StartsWith("DELETE") | query.StartsWith("delete"))
        {
            cmd.CommandType = CommandType.Text;
        }
        else
        {
            cmd.CommandType = CommandType.StoredProcedure;
        }
        for (int i = 0; i <= parameters.Length - 1; i++)
        {
            cmd.Parameters.Add(parameters[i]);
        }
        cnn.Open();
        cmd.ExecuteNonQuery();
        cnn.Close();
    }


    public object ExecuteScalar(string query, params SqlParameter[] parameters)
    {
        SqlConnection cnn = new SqlConnection(strConnectionString);
        SqlCommand cmd = new SqlCommand(query, cnn);
        if (query.StartsWith("SELECT") | query.StartsWith("select"))
        {
            cmd.CommandType = CommandType.Text;
        }
        else
        {
            cmd.CommandType = CommandType.StoredProcedure;
        }
        for (int i = 0; i <= parameters.Length - 1; i++)
        {
            cmd.Parameters.Add(parameters[i]);
        }
        cnn.Open();
        object retval = cmd.ExecuteScalar();
        cnn.Close();
        return retval;
    }

    public SqlDataReader ExecuteReader(string query)
    {
        SqlConnection cnn = new SqlConnection(strConnectionString);
        SqlCommand cmd = new SqlCommand(query, cnn);
        if (query.StartsWith("SELECT") | query.StartsWith("select") | query.StartsWith("Select"))
        {
            cmd.CommandType = CommandType.Text;
        }
        else
        {
            cmd.CommandType = CommandType.StoredProcedure;

        }
        cnn.Open();
        return cmd.ExecuteReader(CommandBehavior.CloseConnection);
    }

    public SqlDataReader ExecuteReader(string query, params SqlParameter[] parameters)
    {
        SqlConnection cnn = new SqlConnection(strConnectionString);
        SqlCommand cmd = new SqlCommand(query, cnn);
        if (query.StartsWith("SELECT") | query.StartsWith("select"))
        {
            cmd.CommandType = CommandType.Text;
        }
        else
        {
            cmd.CommandType = CommandType.StoredProcedure;
        }
        for (int i = 0; i <= parameters.Length - 1; i++)
        {
            cmd.Parameters.Add(parameters[i]);
        }
        cnn.Open();
        return cmd.ExecuteReader(CommandBehavior.CloseConnection);
    }

    public DataSet ExecuteDataSetwithoutparam(string query)
    {
        SqlConnection cnn = new SqlConnection(strConnectionString);
        SqlCommand cmd = new SqlCommand(query, cnn);
        if (query.StartsWith("SELECT") | query.StartsWith("select") | query.StartsWith("Select"))
        {
            cmd.CommandType = CommandType.Text;
        }
        else
        {
            cmd.CommandType = CommandType.StoredProcedure;
        }

        if (cnn.State == ConnectionState.Closed)
            cnn.Open();
        SqlDataAdapter da = new SqlDataAdapter();
        da.SelectCommand = cmd;
        DataSet ds = new DataSet();
        da.Fill(ds);
        cnn.Close();
        return ds;
    }

    public DataSet ExecuteDataSet(string query, params SqlParameter[] parameters)
    {
        SqlConnection cnn = new SqlConnection(strConnectionString);
        SqlCommand cmd = new SqlCommand(query, cnn);
        if (query.StartsWith("SELECT") | query.StartsWith("select"))
        {
            cmd.CommandType = CommandType.Text;
        }
        else
        {
            cmd.CommandType = CommandType.StoredProcedure;
        }
        for (int i = 0; i <= parameters.Length - 1; i++)
        {
            cmd.Parameters.Add(parameters[i]);
        }
        SqlDataAdapter da = new SqlDataAdapter();
        //cmd.CommandTimeout = 0;
        da.SelectCommand = cmd;
        DataSet ds = new DataSet();
        da.Fill(ds);
        return ds;
    }

    public void runStodProcedure(string procname, string con, SqlParameter[] p)
    {
        SqlConnection cn;
        try
        {

            cn = new SqlConnection();
            cn.ConnectionString = con;
            cn.Open();
            SqlCommand cmd;
            cmd = new SqlCommand(procname, cn);
            cmd.CommandType = CommandType.StoredProcedure;

            foreach (SqlParameter p1 in p)
            {
                if (p1 != null)
                {
                    cmd.Parameters.Add(p1);
                }

            }
            cmd.ExecuteNonQuery();
            cn.Close();
        }
        catch (Exception ex)
        {
            throw new ArgumentException(ex.Message);
        }
        finally
        {



        }
    }

    public DataTable ExecuteDatatable(string query, params SqlParameter[] parameters)
    {
        SqlConnection cnn = new SqlConnection(strConnectionString);
        SqlCommand cmd = new SqlCommand(query, cnn);
        if (query.StartsWith("SELECT") | query.StartsWith("select"))
        {
            cmd.CommandType = CommandType.Text;
        }
        else
        {
            cmd.CommandType = CommandType.StoredProcedure;
        }
        for (int i = 0; i <= parameters.Length - 1; i++)
        {
            cmd.Parameters.Add(parameters[i]);
        }
        SqlDataAdapter da = new SqlDataAdapter();
        //cmd.CommandTimeout = 0;
        da.SelectCommand = cmd;
        DataTable dt = new DataTable();
        da.Fill(dt);
        return dt;

    }

    public DataTable ExecuteDatatablewithoutparam(string query)
    {
        SqlConnection cnn = new SqlConnection(strConnectionString);
        SqlCommand cmd = new SqlCommand(query, cnn);
        if (query.StartsWith("SELECT") | query.StartsWith("select") | query.StartsWith("Select"))
        {
            cmd.CommandType = CommandType.Text;
        }
        else
        {
            cmd.CommandType = CommandType.StoredProcedure;
        }

        if (cnn.State == ConnectionState.Closed)
            cnn.Open();
        SqlDataAdapter da = new SqlDataAdapter();
        da.SelectCommand = cmd;
        DataTable dt = new DataTable();
        da.Fill(dt);
        cnn.Close();
        return dt;
       
    }
	
	 public DataSet ExecuteDataSetwithoutparamCDM(string query)
    {
        SqlConnection cnn = new SqlConnection(strConnectionStringcdm);
        SqlCommand cmd = new SqlCommand(query, cnn);
        if (query.StartsWith("SELECT") | query.StartsWith("select") | query.StartsWith("Select"))
        {
            cmd.CommandType = CommandType.Text;
        }
        else
        {
            cmd.CommandType = CommandType.StoredProcedure;
        }

        if (cnn.State == ConnectionState.Closed)
            cnn.Open();
        SqlDataAdapter da = new SqlDataAdapter();
        da.SelectCommand = cmd;
        DataSet ds = new DataSet();
        da.Fill(ds);
        cnn.Close();
        return ds;
    }
}