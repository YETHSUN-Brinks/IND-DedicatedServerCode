<%@ WebHandler Language="C#" Class="UploadFileHandler" %>

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.IO;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.SessionState;
public class UploadFileHandler : IHttpHandler,IRequiresSessionState
{

      public class UploadFileHandler : IHttpHandler,IRequiresSessionState
    {

           SqlConnection con;
             public void ProcessRequest(HttpContext context)
        {
            try
            {
                if (context != null)
                {
                    if (context.Items.Count > 0)
                    {

                        con = new SqlConnection(ConfigurationManager.AppSettings["connectionString"]);
                        con.Open();
                        string str = "insert into err values('No Error Found','0')";
                        SqlCommand cmd = new SqlCommand(str, con);
                        int i = cmd.ExecuteNonQuery();
                        cmd.Dispose();
                        string filename = context.Request.QueryString["InputFile"].ToString();
                        using (FileStream fileStream = File.Create("D:/CDPImage/CDPImage/Photo/" + filename))
                        {
                            //context.Server.MapPath("~/Images2/"+filename);
                            byte[] bufferData = new byte[4096];
                            int bytesToBeRead;
                            while ((bytesToBeRead = context.Request.InputStream.Read(bufferData, 0, bufferData.Length)) != 0)
                            {
                                fileStream.Write(bufferData, 0, bytesToBeRead);
                            }
                            fileStream.Close();
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                string str = "insert into err values('" + ex.ToString() + "','123')";
                SqlCommand cmd = new SqlCommand(str, con);
                int i = cmd.ExecuteNonQuery();
                cmd.Dispose();
            }

        }
        public bool IsReusable
        {
            get
            {
                return false;
            }
        }
    }
}