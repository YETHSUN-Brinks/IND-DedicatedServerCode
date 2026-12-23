using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net;
using System.IO;

public partial class STOPS_StopImageWindow : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        lbldailystopid.Text = Request.QueryString["imgpath"] + "";
        string filepath = Request.QueryString["imgpath"] + "";
        Uri muUri = new Uri(filepath, UriKind.Absolute);
        string[] file = filepath.Split('/');

        Response.ContentType = "image/jpg";
        HttpResponse response = HttpContext.Current.Response;
        response.Clear();
        response.ClearContent();
        response.ClearHeaders();
        response.Buffer = true;

        Response.AddHeader("Content-Disposition", "attachment;filename=\"" + file[5] + "\"");

        using (WebClient webcllient = new WebClient())
        {

           // byte[] data =  webcllient.DownloadData(filepath);
            byte[] data = webcllient.DownloadData(muUri);
            response.BinaryWrite(data);
            response.End();

            //webcllient.DownloadFile(filepath, file[5]);
        }
      //  Response.TransmitFile(filepath);

        Response.End();
    }
}