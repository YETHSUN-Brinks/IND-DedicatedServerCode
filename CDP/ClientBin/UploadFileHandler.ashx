<%@ WebHandler Language="C#" Class="UploadFileHandler" %>

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.IO;


public class UploadFileHandler : IHttpHandler
{

    public void ProcessRequest(HttpContext context)
    {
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

    public bool IsReusable
    {
        get
        {
            return false;
        }
    }
}