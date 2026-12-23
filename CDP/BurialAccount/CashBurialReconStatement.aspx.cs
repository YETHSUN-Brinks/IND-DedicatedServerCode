using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BASS.BrinksArya.BusinessLogicLayer;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class BurialAccount_CashBurialReconStatement : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Common objcommon = new Common();
        int RetValue;
        bool ViewFlag = false ;
        try
        {
            if (!IsPostBack)
            {
                Master.Page.Title = "Burial Recon Statement";
                //MPBASSMain BassMst = new MPBASSMain();
                RetValue = GetPermission("CashBurialReconStatement.aspx");

                if (RetValue <= 0)
                {
                    ViewFlag = true;
                }
                else
                {
                    if ((RetValue * 1) % 1 == 0)
                    {
                        bindbranch();
                        bindbillcust("-1");
                        bindCust("-1", "-1");

                        txtdate.Text = objcommon.getBritishFormatDate(DateTime.Now);
                    }
                    else
                    {
                        ViewFlag = true;
                    }
                    //btnsubmit.Attributes.Add("onclick", "return CheckTodate();");
                }
            }
        }
        catch (Exception)
        {

            throw;
        }
        finally
        {
            if (ViewFlag == true) { Server.Transfer("../Blankpage.aspx"); }  //'if user don't have rights to view this page it redirects to  BlankPage'
        }
    }

    private int GetPermission(string pagename)
    {
        
     
        SqlParameter[] sqlParams = new SqlParameter[4] ;
        int  RetValue;

        sqlParams[0]= new SqlParameter(("@PageName"), pagename);
        sqlParams[1] = new SqlParameter(("@groupid"), Session["GroupId"]);
        sqlParams[2]= new SqlParameter(("@accessid"), Convert.ToInt64(0));
        sqlParams[2].Direction = ParameterDirection.Output;
        sqlParams[3] = new SqlParameter("@RetValue", SqlDbType.Int);//,null, ParameterDirection.ReturnValue, false, null, null, null, DataRowVersion.Default, null);
        sqlParams[3].Direction = ParameterDirection.ReturnValue;
        BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings["connectionString"], CommandType.StoredProcedure, "SP_Authorize", sqlParams);
        RetValue = Convert.ToInt32(sqlParams[2].Value);

        sqlParams = null;
        return RetValue;
 
    }

    private void bindbranch()
    {
         
             Branch Objbranch = new Branch()  ;
             Objbranch.WhereClause = Session["BRANCH_IDS"] + "";
            chkbranch.DataSource = Objbranch.Getbranch(false);
            chkbranch.DataBind();
            Objbranch.Dispose();
        
    }
    protected void chkbranch_SelectedIndexChanged(object sender, EventArgs e)
    {
        Common ObjCommon = new Common();
       var branch =  ObjCommon.GetControlValue(chkbranch);
       if (branch != "")
       {
             bindbillcust(branch);
       }
       else
       {
           bindbillcust("-1");
       }
       ObjCommon.Dispose();
    }

    private void bindbillcust(string branchid)
    {
       

            BiilToCust Objstate = new BiilToCust();
            Objstate.OrderBy = "order by billtocustomer";
            Objstate.WhereClause = " where branchid in(" + branchid + ")";
            ddlbilltoCustomer.DataSource = Objstate.GetCdpBillCustomer2(true);
            ddlbilltoCustomer.DataBind();
           Objstate.Dispose();

    }
    protected void ddlbilltoCustomer_SelectedIndexChanged(object sender, EventArgs e)
    {
           Common ObjCommon = new Common();
            var branch = ObjCommon.GetControlValue(chkbranch);
            var billcust = ObjCommon.GetControlValue(ddlbilltoCustomer);
            
            if(billcust != "") 
            {
                 bindCust(billcust, branch);
            }
            else
            {
                 bindCust("-1", "-1");
            }
            ObjCommon.Dispose();
    }

    private void bindCust(string billtocustomerid, string branchid)
    {
     
              brbilltocust obj = new brbilltocust();
            obj.OrderBy = " order by customername";
            obj.WhereClause = " where billtocustomerid in(" + billtocustomerid + ") and  branchid in(" + branchid + ")";
            chkCustomer.DataSource = obj.GetBillToCustomerDetailinfo(false);
            chkCustomer.DataBind();
            obj.Dispose();

        
    }
    protected void btnsubmit_Click(object sender, EventArgs e)
    {
           Common ObjCommon = new Common();
            var branchid = ObjCommon.GetControlValue(chkbranch);
            var billtocustomerid = ObjCommon.GetControlValue(ddlbilltoCustomer);
            var customerid = ObjCommon.GetControlValue(chkCustomer);
            var customername = ObjCommon.GetControlTextValue(chkCustomer);
            var branchname = ObjCommon.GetControlTextValue(chkbranch);
            var billtocustomer = ObjCommon.GetControlTextValue(ddlbilltoCustomer);
            DateTime date = DateTime.ParseExact(txtdate.Text, "dd/MM/yyyy", null);
            Server.Transfer("ViewReconStatement.aspx?date=" + date + "&billcustid=" + billtocustomerid + "&brinchids=" + branchid + "&custmerids=" + customerid);
        
    }
}