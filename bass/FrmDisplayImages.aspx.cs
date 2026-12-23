using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Data.Sql;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Configuration.Provider;
using System.Web.SessionState;
using System.IO;

public partial class CBRRS_FrmDisplayImages : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

       // Image myImg = new Image();
       
        //  Panel1.Controls.Add(myImg); 
            
        DataTable dt1 = new DataTable();

        int dailyrunstopid = Convert.ToInt32( Request.QueryString["atmid"]);
        string routetype = Request.QueryString["stoptype"];
        //int dailyrunstopid = 13458427;
        //string routetype ="ATM";
        dt1 = GetData("select Photo,case when len(remarks)=0 then 'Misc' else remarks end remarks  from T_PhotoStopATM where dailyrunstopid="+ dailyrunstopid +" and routetype='" + routetype + "'"  );
            int totalcount;
           // int countnumber;
            //countnumber = 0;
            totalcount =  dt1.Rows.Count;

            ListviewPhoto.DataSource = dt1;
            ListviewPhoto.DataBind();

         
            //for (int countnumber = 0; totalcount > countnumber; countnumber++)
            //{
            //    Image myImg = new Image();
            //    byte[] bytes = (byte[])dt1.Rows[countnumber]["Photo"];
            //    string base64String = Convert.ToBase64String(bytes, 0, bytes.Length);
            //    Image1.ImageUrl = "data:image/png;base64," + base64String;
            //    myImg.ImageUrl = "data:image/png;base64," + base64String;
            //    Controls.Add(myImg);
            //    myImg.Visible = true;
                
               
            //}
        
    }

    private DataTable GetData(string query)
    {
        DataTable dt = new DataTable();
        string constr = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;
        // SqlConnection SqlConn = new SqlConnection(ConfigurationManager.ConnectionStrings["StrSqlConn"].ConnectionString.ToString());
        using (SqlConnection con = new SqlConnection(constr))
        {
            using (SqlCommand cmd = new SqlCommand(query))
            {
                using (SqlDataAdapter sda = new SqlDataAdapter())
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Connection = con;
                    sda.SelectCommand = cmd;
                    sda.Fill(dt);
                }
            }
            return dt;
        }
    }
    //protected void lst_ItemDataBound(object sender, System.Web.UI.WebControls.ListViewItemEventArgs e)
    //{
    //   Image img=    e.Item.FindControl("Image1") as Image;
    //   if (img != null)
    //   {
    //          DataRow dr = e.Item.DataItem as DataRow;
           
    //            byte[] bytes = (byte[])dr["Photo"];
    //            string base64String = Convert.ToBase64String(bytes, 0, bytes.Length);
    //            img.ImageUrl = "data:image/png;base64," + base64String;
    //            img.ImageUrl = "data:image/png;base64," + base64String;
                           
                
    //   }

    //}
    protected void ListviewPhoto_ItemDataBound(object sender, System.Web.UI.WebControls.ListViewItemEventArgs e)
    {
        Image img = e.Item.FindControl("Image1") as Image;
        //Label lblremarks = e.Item.FindControl("lblremarks") as Label;

        if (img != null)
        {
            DataRow dr1 = e.Item.DataItem as DataRow;
            DataRowView dr = (System.Data.DataRowView)DataBinder.GetDataItem(e.Item);
            
            byte[] bytes = (byte[])dr["Photo"];
            string base64String = Convert.ToBase64String(bytes, 0, bytes.Length);
            img.ImageUrl = "data:image/png;base64," + base64String;


            //lblremarks.Text = dr["remarks"].ToString();
            //img.ImageUrl = "data:image/png;base64," + base64String;


        }
    }
}
