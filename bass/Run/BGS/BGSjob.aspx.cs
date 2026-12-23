using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Configuration;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Web.Services;
using System.Web.Script.Services;
using Newtonsoft.Json;
using System.Reflection;

public partial class Run_BGS_BGSjob : System.Web.UI.Page
{
    public static SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString);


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
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            var constr = ConfigurationManager.AppSettings["connectionString"];

            if (!string.IsNullOrEmpty(Session["UserName"] as string))
            {
                MPBASSMain BassMst = new MPBASSMain();
                string GroupId = Convert.ToString(HttpContext.Current.Session["GroupId"]);
                lblusername.Text = (string)Session["UserName"];
            }
            else
            {
                Server.Transfer("~/logout.aspx");
            }
        }

    }
    private static OTPAction getPageAction()
    {
        OTPAction otp = new OTPAction();
        otp.IsAddAllowed = Convert.ToInt32(HttpContext.Current.Session["IsAddAllowed"].ToString());
        otp.IsEditAllowed = Convert.ToInt32(HttpContext.Current.Session["IsEditAllowed"].ToString());
        otp.IsViewAllowed = Convert.ToInt32(HttpContext.Current.Session["IsViewAllowed"].ToString());
        otp.IsDeleteAllowed = Convert.ToInt32(HttpContext.Current.Session["IsDeleteAllowed"].ToString());
        otp.IsApproveAllowed = Convert.ToInt32(HttpContext.Current.Session["IsApproveAllowed"].ToString());
        return otp;
    }
    [WebMethod, ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = false)]
    public static string getLoadBGSData()
    {
        int returnVal = 0;
        int resendBy = Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString());
        if (resendBy != 0)
        {
            BranchStateCityClassCustomerLocation bill = new BranchStateCityClassCustomerLocation();
            bill.branchL = GetAllBranchData();
            bill.StateL = GetAllStateData();
            bill.customerL = jobCustomerBind();
            bill.billingCustomerL = jobBillingCustomerBind();
            bill.qtyL = deliveryQtyListBInd();
            bill.commodityL = jobCommodityBind();
            bill.WeightUnitL = jobWeightBind();
            bill.statusL = jobStatusData();
            bill.isBGSTransferJobTabVisible = getBGS_Configuration();
            bill.clsJobCount = GetSaveAsDraftJobCount();
            return JsonConvert.SerializeObject(bill);
        }
        else
        {
            returnVal = -1;
            return JsonConvert.SerializeObject(returnVal);
        }
    }

    private static string getBGS_Configuration()
    {
        string isBGSTransferJobTabVisible = string.Empty;
        int userid = Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString());
        //SqlParameter[] sqlparams = new SqlParameter[1];
        //string proc = "BGS_ConfigurationParameter";
        //DataSet dsRoute = ExecuteProcedure(proc, sqlparams);
        //sqlparams[0] = new SqlParameter("@userid", userid);

        DataSet dsRoute = new DataSet();
        SqlParameter[] sqlparams = new SqlParameter[1];
        sqlparams[0] = new SqlParameter("@userid", userid);
        string proc = "BGS_ConfigurationParameter";
        dsRoute = ExecuteProcedure(proc, sqlparams);
        if (dsRoute.Tables.Count != 0)
        {
            DataTable dtStatus = dsRoute.Tables[0];
            isBGSTransferJobTabVisible = dtStatus.Rows[0]["isBGSTransferJobTabVisible"].ToString();
        }
        return isBGSTransferJobTabVisible;

    }


    [WebMethod, ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = false)]
    public static string getBranchState()
    {
        int returnVal = 0;
        int resendBy = Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString());
        if (resendBy != 0)
        {
            BranchStateCityClassCustomerLocation bill = new BranchStateCityClassCustomerLocation();
            bill.branchL = GetAllBranchData();
            bill.StateL = GetAllStateData();
            bill.customerL = jobCustomerBind();
            bill.billingCustomerL = jobBillingCustomerBind();
            bill.qtyL = deliveryQtyListBInd();
            bill.commodityL = jobCommodityBind();
            bill.WeightUnitL = jobWeightBind();
            bill.statusL = jobStatusData();
            bill.isBGSTransferJobTabVisible = getBGS_Configuration();
            bill.clsJobCount = GetSaveAsDraftJobCount();
            return JsonConvert.SerializeObject(bill);
        }
        else
        {
            returnVal = -1;
            return JsonConvert.SerializeObject(returnVal);
        }
    }

    [WebMethod, ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = false)]
    public static string GetbgsJobLocation(string PickupCustomer, string PickupState, string PickupCity)
    {
        int returnVal = 0;
        int resendBy = Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString());
        if (resendBy != 0)
        {
            List<LocationList> ListLocation = jobLocationBind(PickupCustomer, PickupState, PickupCity);
            return JsonConvert.SerializeObject(ListLocation);
        }
        else
        {
            returnVal = -1;
            return JsonConvert.SerializeObject(returnVal);
        }
    }

    [WebMethod, ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = false)]
    public static string GetbgsRouteData(string pickupDate, string branchid)
    {
        int returnVal = 0;
        int resendBy = Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString());
        if (resendBy != 0)
        {
            List<RouteList> ListRoute = new List<RouteList>();
            ListRoute = jobBGSRouteData(pickupDate, branchid);
            return JsonConvert.SerializeObject(ListRoute);
        }
        else
        {
            returnVal = -1;
            return JsonConvert.SerializeObject(returnVal);
        }
    }
    private static List<RouteList> jobBGSRouteData(string pickupDate, string branchid)
    {
        List<RouteList> ListLocation = new List<RouteList>();
        try
        {
            DataSet dsRoute = new DataSet();
            SqlParameter[] sqlparams = new SqlParameter[2];
            sqlparams[0] = new SqlParameter("@jobdate", pickupDate);
            sqlparams[1] = new SqlParameter("@branchid", branchid);
            string proc = "BGS_GetRoute";
            dsRoute = ExecuteProcedure(proc, sqlparams);
            if (dsRoute.Tables.Count != 0)
            {
                DataTable dtStatus = dsRoute.Tables[0];
                ListLocation = (from DataRow row in dtStatus.Rows
                                select new RouteList()
                                {
                                    routeno = String.IsNullOrEmpty(row["routeno"].ToString()) ? "" : row["routeno"].ToString(),
                                    dailyrunid = String.IsNullOrEmpty(row["dailyrunid"].ToString()) ? "" : row["dailyrunid"].ToString()
                                }).ToList();
            }
        }
        catch (Exception ex)
        {
        }
        return ListLocation;
    }


    [WebMethod, ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = false)]
    public static string GetbgsRouteDeliveryData(string DeliveryDate, string branchid, string deliverytype)
    {
        int returnVal = 0;
        int resendBy = Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString());
        if (resendBy != 0)
        {
            List<RouteList> ListRoute = new List<RouteList>();
            ListRoute = jobBGSRouteDelivery(DeliveryDate, branchid, deliverytype);
            // ListRoute = jobBGSRouteDelivery(DeliveryDate, branchid);
            return JsonConvert.SerializeObject(ListRoute);
        }
        else
        {
            returnVal = -1;
            return JsonConvert.SerializeObject(returnVal);
        }
    }
    private static List<RouteList> jobBGSRouteDelivery(string DeliveryDate, string branchid, string deliverytype)
    {
        List<RouteList> ListLocation = new List<RouteList>();
        try
        {
            DataSet dsRoute = new DataSet();
            SqlParameter[] sqlparams = new SqlParameter[3];
            sqlparams[0] = new SqlParameter("@jobdate", DeliveryDate);
            sqlparams[1] = new SqlParameter("@branchid", branchid);
            sqlparams[2] = new SqlParameter("@deliverytype", deliverytype);
            string proc = "BGS_GetRoute";
            dsRoute = ExecuteProcedure(proc, sqlparams);
            if (dsRoute.Tables.Count != 0)
            {
                DataTable dtStatus = dsRoute.Tables[0];
                ListLocation = (from DataRow row in dtStatus.Rows
                                select new RouteList()
                                {
                                    routeno = String.IsNullOrEmpty(row["routeno"].ToString()) ? "" : row["routeno"].ToString(),
                                    dailyrunid = String.IsNullOrEmpty(row["dailyrunid"].ToString()) ? "" : row["dailyrunid"].ToString()
                                }).ToList();
            }
        }
        catch (Exception ex)
        {
        }
        return ListLocation;
    }

    [WebMethod, ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = false)]
    public static string GetbgsSubCommodity(string parentcommodityid)
    {
        int returnVal = 0;
        int resendBy = Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString());
        if (resendBy != 0)
        {
            List<subCommodityList> ListRoute = jobBGSSubCommodity(parentcommodityid);
            return JsonConvert.SerializeObject(ListRoute);
        }
        else
        {
            returnVal = -1;
            return JsonConvert.SerializeObject(returnVal);
        }
    }
    private static List<subCommodityList> jobBGSSubCommodity(string parentcommodityid)
    {

        List<subCommodityList> listSubCommodity = new List<subCommodityList>();
        try
        {
            DataSet dsSubCo = new DataSet();
            SqlParameter[] sqlparams = new SqlParameter[1];
            sqlparams[0] = new SqlParameter("@parentcommodityid", parentcommodityid);
            string proc = "BGS_GetSubCommodity";
            dsSubCo = ExecuteProcedure(proc, sqlparams);
            if (dsSubCo.Tables.Count != 0)
            {
                DataTable dtSub = dsSubCo.Tables[0];
                listSubCommodity = (from DataRow row in dtSub.Rows
                                    select new subCommodityList()
                                    {
                                        commodityid = Convert.ToInt32(String.IsNullOrEmpty(row["commodityid"].ToString()) ? "" : row["commodityid"].ToString()),
                                        commodityname = String.IsNullOrEmpty(row["commodityname"].ToString()) ? "" : row["commodityname"].ToString()
                                    }).ToList();
            }
        }
        catch (Exception ex)
        {
        }
        return listSubCommodity;
    }

    [WebMethod]
    [ScriptMethod]
    public static string submitBGSJOBData(MyValueSubmit job)
    {
        int returnVal = 0;
        int resendBy = Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString());
        if (resendBy != 0)
        {
            job.addedby = Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString());
            job = saveBGSJOBData(job);
            return JsonConvert.SerializeObject(job);
        }
        else
        {
            returnVal = -1;
            return JsonConvert.SerializeObject(returnVal);
        }
    }

    public static MyValueSubmit saveBGSJOBData(MyValueSubmit job)
    {
        //SubmitPickupClass pickup = new SubmitPickupClass();
        SqlConnection sqlcon = getConnection();
        if (sqlcon.State == ConnectionState.Closed)
        {
            sqlcon.Open();
        }

        SqlCommand cmd = new SqlCommand("BGS_INSERT_JOB", sqlcon);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@branchID", job.branchid);
        cmd.Parameters.AddWithValue("@customerid", job.customerid);
        cmd.Parameters.AddWithValue("@customername", job.customername);
        cmd.Parameters.AddWithValue("@billtocustomerid", job.billtocustomerid);
        cmd.Parameters.AddWithValue("@billtocustomername", job.billtocustomername);
        cmd.Parameters.AddWithValue("@locationid", (object)job.locationid ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@commodityid", (object)job.commodityid ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@subcommodityid", (object)job.subcommodityid ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@jobtype", job.jobtype);
        cmd.Parameters.AddWithValue("@jobdate", job.jobdate);
        cmd.Parameters.AddWithValue("@address", job.address);
        cmd.Parameters.AddWithValue("@cityid", job.cityid);
        cmd.Parameters.AddWithValue("@stateID", job.stateid);
        cmd.Parameters.AddWithValue("@pincode", job.pincode);
        cmd.Parameters.AddWithValue("@qty", (object)job.qty ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@QtyTypeID", (object)job.QtyTypeID ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@grossweight", (object)job.grossweight ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@grossweight_unitid", (object)Convert.ToInt32(job.grossweight_unitid) ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@grossweight_unitType", (object)job.grossweight_unitType ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@netweight", (object)job.netweight ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@netweight_unitid", (object)job.netweight_unitid ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@netweight_unitType", (object)job.netweight_unitType ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@declaredvalue", (object)job.declaredvalue ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@customer_ref_no", (object)job.customer_ref_no ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@dailyrunid", (object)job.dailyrunid ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@deliverytype", (object)job.deliverytype ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@addedby", job.addedby);
        cmd.Parameters.AddWithValue("@tobranchid", job.tobranchid);
        cmd.Parameters.AddWithValue("@mawbno", job.mawbno);

        SqlParameter retVal = new SqlParameter("@retVal", SqlDbType.VarChar, 30);
        retVal.Direction = ParameterDirection.Output;
        cmd.Parameters.Add(retVal);

        SqlParameter returnMessage = new SqlParameter("@returnMessage", SqlDbType.VarChar, 1000);
        returnMessage.Direction = ParameterDirection.Output;
        cmd.Parameters.Add(returnMessage);

        try
        {
            int i = cmd.ExecuteNonQuery();
            job.retval = Convert.ToString(cmd.Parameters["@retVal"].Value);
            job.returnMessage = Convert.ToString(cmd.Parameters["@returnMessage"].Value);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Exception caught: {0}", ex);
        }
        if (sqlcon.State == ConnectionState.Open)
        {
            sqlcon.Close();
        }
        return job;
    }
    private static List<CustomerList> jobCustomerBind()
    {
        List<CustomerList> ListCustomer = new List<CustomerList>();
        DataSet dsRoute = new DataSet();
        SqlParameter[] sqlparams = new SqlParameter[0];
        string proc = "BGS_GetCustomer";
        dsRoute = ExecuteProcedure(proc, sqlparams);
        if (dsRoute.Tables.Count != 0)
        {
            DataTable dtStatus = dsRoute.Tables[0];
            ListCustomer = (from DataRow row in dtStatus.Rows
                            select new CustomerList()
                            {
                                customerid = Convert.ToInt32(String.IsNullOrEmpty(row["customerid"].ToString()) ? "" : row["customerid"].ToString()),
                                customername = String.IsNullOrEmpty(row["customername"].ToString()) ? "" : row["customername"].ToString()
                            }).ToList();
        }
        return ListCustomer;
    }

    private static List<LocationList> jobLocationBind(string PickupCustomer, string PickupState, string PickupCity)
    {
        List<LocationList> ListLocation = new List<LocationList>();
        try
        {

            DataSet dsRoute = new DataSet();
            SqlParameter[] sqlparams = new SqlParameter[3];
            sqlparams[0] = new SqlParameter("@customerid", PickupCustomer);
            sqlparams[1] = new SqlParameter("@stateid", PickupState);
            sqlparams[2] = new SqlParameter("@cityid", PickupCity);
            string proc = "BGS_GetLocation";
            dsRoute = ExecuteProcedure(proc, sqlparams);
            if (dsRoute.Tables.Count != 0)
            {
                DataTable dtStatus = dsRoute.Tables[0];
                ListLocation = (from DataRow row in dtStatus.Rows
                                select new LocationList()
                                {
                                    locationId = Convert.ToInt32(String.IsNullOrEmpty(row["subcustomerid"].ToString()) ? "" : row["subcustomerid"].ToString()),
                                    locationName = String.IsNullOrEmpty(row["subcustomername"].ToString()) ? "" : row["subcustomername"].ToString()
                                }).ToList();
            }
        }
        catch (Exception ex)
        {
        }
        return ListLocation;
    }
    private static List<BillingCustomerList> jobBillingCustomerBind()
    {
        int userid = Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString());
        List<BillingCustomerList> ListCustomer = new List<BillingCustomerList>();
        DataSet dsRoute = new DataSet();
        SqlParameter[] sqlparams = new SqlParameter[1];
        sqlparams[0] = new SqlParameter("@userid", userid);
        string proc = "BGS_GetBillingCustomer";
        dsRoute = ExecuteProcedure(proc, sqlparams);
        if (dsRoute.Tables.Count != 0)
        {
            DataTable dtStatus = dsRoute.Tables[0];
            ListCustomer = (from DataRow row in dtStatus.Rows
                            select new BillingCustomerList()
                            {
                                billtocustomerid = Convert.ToInt32(String.IsNullOrEmpty(row["billtocustomerid"].ToString()) ? "" : row["billtocustomerid"].ToString()),
                                billtocustomer = String.IsNullOrEmpty(row["billtocustomer"].ToString()) ? "" : row["billtocustomer"].ToString()
                            }).ToList();
        }
        return ListCustomer;
    }
    private static List<CommodityList> jobCommodityBind()
    {
        List<CommodityList> ListCommodity = new List<CommodityList>();
        DataSet dsRoute = new DataSet();
        SqlParameter[] sqlparams = new SqlParameter[0];
        string proc = "BGS_GetCommodity";
        dsRoute = ExecuteProcedure(proc, sqlparams);
        if (dsRoute.Tables.Count != 0)
        {
            DataTable dtStatus = dsRoute.Tables[0];
            ListCommodity = (from DataRow row in dtStatus.Rows
                             select new CommodityList()
                             {
                                 commodityid = Convert.ToInt32(String.IsNullOrEmpty(row["commodityid"].ToString()) ? "" : row["commodityid"].ToString()),
                                 commodityname = String.IsNullOrEmpty(row["commodityname"].ToString()) ? "" : row["commodityname"].ToString()
                             }).ToList();
        }
        return ListCommodity;
    }
    private static List<weightUnitList> jobWeightBind()
    {
        List<weightUnitList> ListCommodity = new List<weightUnitList>();
        DataSet dsRoute = new DataSet();
        SqlParameter[] sqlparams = new SqlParameter[0];
        string proc = "BGS_GetWeightUnit";
        dsRoute = ExecuteProcedure(proc, sqlparams);
        if (dsRoute.Tables.Count != 0)
        {
            DataTable dtStatus = dsRoute.Tables[0];
            ListCommodity = (from DataRow row in dtStatus.Rows
                             select new weightUnitList()
                             {
                                 unitid = Convert.ToInt32(String.IsNullOrEmpty(row["unitid"].ToString()) ? "" : row["unitid"].ToString()),
                                 unitname = String.IsNullOrEmpty(row["unitname"].ToString()) ? "" : row["unitname"].ToString(),
                                 unitSymbole = String.IsNullOrEmpty(row["unitSymbole"].ToString()) ? "" : row["unitSymbole"].ToString()
                             }).ToList();
        }
        return ListCommodity;
    }
    private static List<qtyTypeList> deliveryQtyListBInd()
    {
        List<qtyTypeList> ListQty = new List<qtyTypeList>();
        DataSet dsRoute = new DataSet();
        SqlParameter[] sqlparams = new SqlParameter[0];
        string proc = "BGS_QtyType";
        dsRoute = ExecuteProcedure(proc, sqlparams);
        if (dsRoute.Tables.Count != 0)
        {
            DataTable dtStatus = dsRoute.Tables[0];
            ListQty = (from DataRow row in dtStatus.Rows
                       select new qtyTypeList()
                       {
                           typeid = Convert.ToInt32(String.IsNullOrEmpty(row["typeid"].ToString()) ? "" : row["typeid"].ToString()),
                           type = String.IsNullOrEmpty(row["type"].ToString()) ? "" : row["type"].ToString()
                       }).ToList();
        }
        return ListQty;
    }
    private static List<statusList> jobStatusData()
    {
        List<statusList> ListStatus = new List<statusList>();
        DataSet dsRoute = new DataSet();
        SqlParameter[] sqlparams = new SqlParameter[0];
        string proc = "BGS_Status";
        dsRoute = ExecuteProcedure(proc, sqlparams);
        if (dsRoute.Tables.Count != 0)
        {
            DataTable dtStatus = dsRoute.Tables[0];
            ListStatus = (from DataRow row in dtStatus.Rows
                          select new statusList()
                          {
                              statusid = Convert.ToInt32(String.IsNullOrEmpty(row["statusid"].ToString()) ? "" : row["statusid"].ToString()),
                              statusname = String.IsNullOrEmpty(row["statusname"].ToString()) ? "" : row["statusname"].ToString()
                          }).ToList();
        }
        return ListStatus;
    }


    private static BGSCountClass GetSaveAsDraftJobCount()
    {
        BGSCountClass countBGS = new BGSCountClass();
        DataSet dsRoute = new DataSet();
        string wmsPendingCount = string.Empty;
        SqlParameter[] sqlparams = new SqlParameter[0];
        string proc = "BGS_GetSaveAsDraftJobCount";
        dsRoute = ExecuteProcedure(proc, sqlparams);
        if (dsRoute.Tables.Count != 0)
        {
            DataTable dtStatus = dsRoute.Tables[0];
            countBGS.SaveAsDraftCount = dtStatus.Rows[0]["SaveAsDraftCount"].ToString();
            countBGS.NotAddedInRouteCount = dtStatus.Rows[0]["NotAddedInRouteCount"].ToString();
        }
        return countBGS;
    }



    private static List<BranchList> GetAllBranchData()
    {
        List<BranchList> ListBranch = new List<BranchList>();
        DataTable dtStatus = GetAllBranch();
        ListBranch = (from DataRow row in dtStatus.Rows
                      select new BranchList()
                      {
                          branchid = Convert.ToInt32(String.IsNullOrEmpty(row["branchid"].ToString()) ? "" : row["branchid"].ToString()),
                          branchname = String.IsNullOrEmpty(row["branchname"].ToString()) ? "" : row["branchname"].ToString()
                      }).ToList();
        return ListBranch;
    }
    private static List<StateList> GetAllStateData()
    {
        List<StateList> ListState = new List<StateList>();
        DataTable dtStatus = GetAllState();
        ListState = (from DataRow row in dtStatus.Rows
                     select new StateList()
                     {
                         stateid = Convert.ToInt32(String.IsNullOrEmpty(row["stateid"].ToString()) ? "" : row["stateid"].ToString()),
                         statename = String.IsNullOrEmpty(row["statename"].ToString()) ? "" : row["statename"].ToString()
                     }).ToList();
        return ListState;
    }

    [WebMethod, ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = false)]
    public static string GetBGSCityData(string stateID)
    {
        int returnVal = 0;
        int resendBy = Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString());
        if (resendBy != 0)
        {
            List<CityList> ListCity = new List<CityList>();
            DataTable dtStatus = GetAllCity();
            string query = "stateid = '" + stateID + "'";
            int cityLength = dtStatus.Select(query, "cityname").Length;
            if (cityLength > 0)
            {
                DataTable _newCity = dtStatus.Select(query, "cityname").CopyToDataTable();
                ListCity = (from DataRow row in _newCity.Rows
                            select new CityList()
                            {
                                cityid = Convert.ToInt32(String.IsNullOrEmpty(row["cityid"].ToString()) ? "" : row["cityid"].ToString()),
                                cityname = String.IsNullOrEmpty(row["cityname"].ToString()) ? "" : row["cityname"].ToString()
                            }).ToList();
            }
            return JsonConvert.SerializeObject(ListCity);
        }
        else
        {
            returnVal = -1;
            return JsonConvert.SerializeObject(returnVal);
        }
    }

    private static List<CityList> GetAllCityData(string stateID)
    {
        DataTable dtStatus = GetAllCity();
        List<CityList> ListCity = new List<CityList>();
        string query = "stateid = '" + stateID + "'";
        //DataTable _newCity = dtStatus.Select(query, "cityname").CopyToDataTable();
        DataView dataView = dtStatus.DefaultView;
        if (!string.IsNullOrEmpty(stateID))
        {
            dataView.RowFilter = "stateid = '" + stateID + "'";
        }
        DataTable Dtable = new DataTable();
        Dtable = (DataTable)dataView.Table;
        ListCity = (from DataRow row in Dtable.Rows
                    select new CityList()
                    {
                        cityid = Convert.ToInt32(String.IsNullOrEmpty(row["cityid"].ToString()) ? "" : row["cityid"].ToString()),
                        cityname = String.IsNullOrEmpty(row["cityname"].ToString()) ? "" : row["cityname"].ToString()
                    }).ToList();
        return ListCity;
    }


    [WebMethod, ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = false)]
    public static string searchBGSJobData(string branchid, string billtocustomerid, string jobid, string jobtype, string jobfromdate, string jobtodate, string status, string commodityid, string entryfrom, string isWMSMigratedJOB, string Type, string PageNum, string PageSize)
    {
        int returnVal = 0;
        int resendBy = Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString());
        if (resendBy != 0)
        {
            BgsJobHeaderClass jobHead = new BgsJobHeaderClass();
            string branch_ids = Convert.ToString(HttpContext.Current.Session["branchids"]);
            if (branchid == "")
            {
                branchid = branch_ids;
            }
            string billtocustomerids = NullIfWhiteSpace(billtocustomerid);
            jobHead = BindJobHeaderList(branchid, billtocustomerids, jobid, jobtype, jobfromdate, jobtodate, status, commodityid, entryfrom, isWMSMigratedJOB, Type, PageNum, PageSize);
            jobHead.clsJobCount = GetSaveAsDraftJobCount();
            return JsonConvert.SerializeObject(jobHead);
        }
        else
        {
            returnVal = -1;
            return JsonConvert.SerializeObject(returnVal);
        }
    }

    private static string NullIfWhiteSpace(string value)
    {
        if (String.IsNullOrWhiteSpace(value)) { return null; }
        return value;
    }

    private static BgsJobHeaderClass BindJobHeaderList(string branchid, string billtocustomerid, string jobid, string jobtype, string jobfromdate, string jobtodate, string status, string commodityid, string entryfrom, string isWMSMigratedJOB, string Type, string PageNum, string PageSize)
    {

        BgsJobHeaderClass jobClass = new BgsJobHeaderClass();
        List<BgsJobListing> ListHeader = new List<BgsJobListing>();
        DataSet dsRoute = new DataSet();
        SqlParameter[] sqlparams = new SqlParameter[13];
        sqlparams[0] = new SqlParameter("@branchid", branchid);
        sqlparams[1] = new SqlParameter("@jobid", jobid);
        sqlparams[2] = new SqlParameter("@jobtype", jobtype);
        sqlparams[3] = new SqlParameter("@jobfromdate", jobfromdate);
        sqlparams[4] = new SqlParameter("@jobtodate", jobtodate);
        sqlparams[5] = new SqlParameter("@status", status);
        sqlparams[6] = new SqlParameter("@commodityid", commodityid);
        sqlparams[7] = new SqlParameter("@entryfrom", entryfrom);
        //sqlparams[8] = new SqlParameter("@billtocustomerid", billtocustomerid ?? Convert.DBNull);
        sqlparams[8] = new SqlParameter("@billtocustomerid", billtocustomerid);
        //--- (object)billtocustomerid ?? DBNull.Value
        sqlparams[9] = new SqlParameter("@isWMSMigratedJOB", isWMSMigratedJOB);
        sqlparams[10] = new SqlParameter("@Type", Type);
        sqlparams[11] = new SqlParameter("@pageSize", PageSize);
        sqlparams[12] = new SqlParameter("@pageNumber", PageNum);
        string proc = "BGS_GetJobDataListing";
        dsRoute = ExecuteProcedure(proc, sqlparams);
        if (dsRoute.Tables.Count != 0)
        {
            DataTable dtStatus = dsRoute.Tables[0];
            ListHeader = (from DataRow row in dtStatus.Rows
                          select new BgsJobListing()
                          {
                              jobid = String.IsNullOrEmpty(row["jobid"].ToString()) ? "" : row["jobid"].ToString(),
                              branchname = String.IsNullOrEmpty(row["branchname"].ToString()) ? "" : row["branchname"].ToString(),
                              customername = String.IsNullOrEmpty(row["customername"].ToString()) ? "" : row["customername"].ToString(),
                              jobtype = String.IsNullOrEmpty(row["jobtype"].ToString()) ? "" : row["jobtype"].ToString(),
                              jobdate = String.IsNullOrEmpty(row["jobdate"].ToString()) ? "" : row["jobdate"].ToString(),
                              status = String.IsNullOrEmpty(row["status"].ToString()) ? "" : row["status"].ToString(),
                              commodityname = String.IsNullOrEmpty(row["commodityname"].ToString()) ? "" : row["commodityname"].ToString(),
                              SubCommodity = String.IsNullOrEmpty(row["SubCommodity"].ToString()) ? "" : row["SubCommodity"].ToString(),
                              statename = String.IsNullOrEmpty(row["statename"].ToString()) ? "" : row["statename"].ToString(),
                              cityname = String.IsNullOrEmpty(row["cityname"].ToString()) ? "" : row["cityname"].ToString(),
                              address = String.IsNullOrEmpty(row["address"].ToString()) ? "" : row["address"].ToString(),
                              pincode = String.IsNullOrEmpty(row["pincode"].ToString()) ? "" : row["pincode"].ToString(),
                              Location = String.IsNullOrEmpty(row["Location"].ToString()) ? "" : row["Location"].ToString(),
                              qty = String.IsNullOrEmpty(row["qty"].ToString()) ? "" : row["qty"].ToString(),
                              // QtyTypeID = String.IsNullOrEmpty(row["QtyTypeID"].ToString()) ? "" : row["QtyTypeID"].ToString(),
                              grossweight = String.IsNullOrEmpty(row["grossweight"].ToString()) ? "" : row["grossweight"].ToString(),
                              netweight = String.IsNullOrEmpty(row["netweight"].ToString()) ? "" : row["netweight"].ToString(),
                              customer_ref_no = String.IsNullOrEmpty(row["customer_ref_no"].ToString()) ? "" : row["customer_ref_no"].ToString(),
                              routeno = String.IsNullOrEmpty(row["routeno"].ToString()) ? "" : row["routeno"].ToString(),
                              runDate = String.IsNullOrEmpty(row["rundate"].ToString()) ? "" : row["rundate"].ToString(),
                              isDeleteEditIconVisible = String.IsNullOrEmpty(row["isDeleteEditIconVisible"].ToString()) ? "" : row["isDeleteEditIconVisible"].ToString(),
                              isViewChallanIconVisible = String.IsNullOrEmpty(row["isViewChallanIconVisible"].ToString()) ? "0" : row["isViewChallanIconVisible"].ToString(),
                              dailyruniacid = String.IsNullOrEmpty(row["dailyruniacid"].ToString()) ? "" : row["dailyruniacid"].ToString(),
                              entryFrom = String.IsNullOrEmpty(row["entryFrom"].ToString()) ? "" : row["entryFrom"].ToString(),
                              billtocustomer = String.IsNullOrEmpty(row["billtocustomer"].ToString()) ? "" : row["billtocustomer"].ToString(),
                              tobranchid = String.IsNullOrEmpty(row["tobranchid"].ToString()) ? "" : row["tobranchid"].ToString(),
                              mawbno = String.IsNullOrEmpty(row["mawbno"].ToString()) ? "" : row["mawbno"].ToString()
                          }).ToList();
            if (dsRoute.Tables[0].Rows.Count > 0)
            {
                jobClass.countAll = Convert.ToInt32(dsRoute.Tables[0].Rows[0]["RecordCount"].ToString());
            }
        }
        jobClass.jobListData = ListHeader;
        return jobClass;
    }


    [WebMethod, ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = false)]
    public static string BGS_GetImagePath(string dailyruniacid, string jobid)
    {
        int returnVal = 0;
        int resendBy = Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString());
        if (resendBy != 0)
        {
            //clsChallanImage chList = new clsChallanImage();
            List<ImagePathData> challan = new List<ImagePathData>();
            challan = BGS_GetImagePathData(dailyruniacid, jobid);

            return JsonConvert.SerializeObject(challan);
        }
        else
        {
            returnVal = -1;
            return JsonConvert.SerializeObject(returnVal);
        }
    }

    private static List<ImagePathData> BGS_GetImagePathData(string dailyruniacid, string jobid)
    {
        //ImagePathData jobClass = new ImagePathData();
        List<ImagePathData> ListImageChallan = new List<ImagePathData>();
        DataSet dsRoute = new DataSet();
        SqlParameter[] sqlparams = new SqlParameter[2];
        sqlparams[0] = new SqlParameter("@dailyruniacid", dailyruniacid);
        sqlparams[1] = new SqlParameter("@jobid", jobid);
        string proc = "BGS_GetImagePath_ViewInPortal_MVC";
        dsRoute = ExecuteProcedure(proc, sqlparams);
        if (dsRoute.Tables.Count != 0)
        {
            DataTable dtStatus = dsRoute.Tables[0];
            ListImageChallan = (from DataRow row in dtStatus.Rows
                                select new ImagePathData()
                                {
                                    photoid = String.IsNullOrEmpty(row["photoid"].ToString()) ? "" : row["photoid"].ToString(),
                                    dailyruniacid = String.IsNullOrEmpty(row["dailyruniacid"].ToString()) ? "" : row["dailyruniacid"].ToString(),
                                    jobid = String.IsNullOrEmpty(row["jobid"].ToString()) ? "" : row["jobid"].ToString(),
                                    capturedon = String.IsNullOrEmpty(row["capturedon"].ToString()) ? "" : row["capturedon"].ToString(),
                                    photoURL = String.IsNullOrEmpty(row["photoURL"].ToString()) ? "" : row["photoURL"].ToString(),
                                    phototype = String.IsNullOrEmpty(row["phototype"].ToString()) ? "" : row["phototype"].ToString()
                                }).ToList();
        }
        return ListImageChallan;
    }

    [WebMethod, ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = false)]
    public static string bindBGSSubCustomerData(string customerid)
    {
        int returnVal = 0;
        int resendBy = Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString());
        if (resendBy != 0)
        {
            subCustomerDataClass subCustomer = new subCustomerDataClass();
            subCustomer.StateL = GetAllStateData();
            subCustomer.customerL = jobCustomerBind();
            subCustomer.subCustomerL = jobSubcustomer(customerid);
            return JsonConvert.SerializeObject(subCustomer);
        }
        else
        {
            returnVal = -1;
            return JsonConvert.SerializeObject(returnVal);
        }
    }
    private static List<subCustomerList> jobSubcustomer(string customerid)
    {
        List<subCustomerList> ListCustomer = new List<subCustomerList>();
        DataSet dsRoute = new DataSet();
        SqlParameter[] sqlparams = new SqlParameter[1];
        sqlparams[0] = new SqlParameter("@customerid", customerid);
        string proc = "BGS_GetSubCustomer";
        dsRoute = ExecuteProcedure(proc, sqlparams);
        if (dsRoute.Tables.Count != 0)
        {
            DataTable dtStatus = dsRoute.Tables[0];
            ListCustomer = (from DataRow row in dtStatus.Rows
                            select new subCustomerList()
                            {
                                customerid = String.IsNullOrEmpty(row["customerid"].ToString()) ? "" : row["customerid"].ToString(),
                                customerName = String.IsNullOrEmpty(row["customername"].ToString()) ? "" : row["customername"].ToString(),
                                subcustomerid = String.IsNullOrEmpty(row["subcustomerid"].ToString()) ? "" : row["subcustomerid"].ToString(),
                                subcustomername = String.IsNullOrEmpty(row["subcustomername"].ToString()) ? "" : row["subcustomername"].ToString(),
                                address = String.IsNullOrEmpty(row["address"].ToString()) ? "" : row["address"].ToString(),
                                cityid = String.IsNullOrEmpty(row["cityid"].ToString()) ? "" : row["cityid"].ToString(),
                                cityname = String.IsNullOrEmpty(row["cityname"].ToString()) ? "" : row["cityname"].ToString(),
                                stateid = String.IsNullOrEmpty(row["stateid"].ToString()) ? "" : row["stateid"].ToString(),
                                statename = String.IsNullOrEmpty(row["statename"].ToString()) ? "" : row["statename"].ToString(),
                                pincode = String.IsNullOrEmpty(row["pincode"].ToString()) ? "" : row["pincode"].ToString(),
                                contactno = String.IsNullOrEmpty(row["contactno"].ToString()) ? "" : row["contactno"].ToString(),
                                contactperson = String.IsNullOrEmpty(row["contactperson"].ToString()) ? "" : row["contactperson"].ToString()
                                //isdeleted = String.IsNullOrEmpty(row["isdeleted"].ToString()) ? "" : row["isdeleted"].ToString()
                            }).ToList();
        }
        return ListCustomer;
    }
    [WebMethod, ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = false)]
    public static string submitCustomer(string customername, string Address)
    {
        int returnVal = 0;
        customerDataClass customer = new customerDataClass();
        int addedby = Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString());
        if (addedby != 0)
        {
            try
            {
                var verifiedby = HttpContext.Current.Session["UserId"].ToString();
                SqlConnection sqlcon = getConnection();
                if (sqlcon.State == ConnectionState.Closed)
                {
                    sqlcon.Open();
                }
                SqlCommand cmd = new SqlCommand("BGS_INSERT_CUSTOMER", sqlcon);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@customername", customername);
                cmd.Parameters.AddWithValue("@Address", Address);
                cmd.Parameters.AddWithValue("@addedby", addedby);

                SqlParameter retVal = new SqlParameter("@retval", SqlDbType.VarChar, 10);
                retVal.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(retVal);
                SqlParameter retMessages = new SqlParameter("@retMessage", SqlDbType.VarChar, 200);
                retMessages.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(retMessages);
                SqlParameter customerids = new SqlParameter("@customerid", SqlDbType.VarChar, 10);
                customerids.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(customerids);
                try
                {
                    int i = cmd.ExecuteNonQuery();
                    customer.customerid = Convert.ToInt32(cmd.Parameters["@customerid"].Value);
                    customer.retval = cmd.Parameters["@retVal"].Value.ToString();
                    customer.retMessage = cmd.Parameters["@retMessage"].Value.ToString();
                    customer.customerL = jobCustomerBind();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Exception caught: {0}", ex);
                }
                if (sqlcon.State == ConnectionState.Open)
                {
                    sqlcon.Close();
                }
            }
            catch (Exception ex)
            {
            }
            return JsonConvert.SerializeObject(customer);
        }
        else
        {
            returnVal = -1;
            return JsonConvert.SerializeObject(customer);
        }
    }



    public static DataTable GetAllBranch()
    {
        string viewName = "V_Branch where branchid in (" + HttpContext.Current.Session["branchids"].ToString() + ") ";

        DataTable dt = new DataTable();
        dt = ((DataTable)GetViewResult(viewName)).Select("", "branchname ASC").CopyToDataTable();

        return dt;
    }
    public static DataTable GetAllState()
    {
        string viewName = " V_state";

        DataTable dt = new DataTable();
        dt = ((DataTable)GetViewResult(viewName)).Select("", "statename ASC").CopyToDataTable();

        return dt;
    }
    public static DataTable GetAllCity()
    {
        string viewName = " V_City";

        DataTable dt = new DataTable();
        dt = ((DataTable)GetViewResult(viewName)).Select("", "cityname ASC").CopyToDataTable();

        return dt;
    }

    //Update BGS JOB Data
    [WebMethod]
    [ScriptMethod]
    public static string submitBGSJOBDataUpdate(MyValueSubmit job)
    {
        int returnVal = 0;
        int resendBy = Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString());
        if (resendBy != 0)
        {
            job.addedby = Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString());
            job = UpdateBGSJOBData(job);
            return JsonConvert.SerializeObject(job);
        }
        else
        {
            returnVal = -1;
            return JsonConvert.SerializeObject(returnVal);
        }
    }

    public static MyValueSubmit UpdateBGSJOBData(MyValueSubmit job)
    {
        SqlConnection sqlcon = getConnection();
        if (sqlcon.State == ConnectionState.Closed)
        {
            sqlcon.Open();
        }

        SqlCommand cmd = new SqlCommand("BGS_UPDATE_JOB", sqlcon);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@jobid", job.jobid);
        cmd.Parameters.AddWithValue("@branchID", job.branchid);
        cmd.Parameters.AddWithValue("@customerid", job.customerid);
        cmd.Parameters.AddWithValue("@customername", job.customername);
        cmd.Parameters.AddWithValue("@billtocustomerid", job.billtocustomerid);
        cmd.Parameters.AddWithValue("@billtocustomername", job.billtocustomername);
        cmd.Parameters.AddWithValue("@locationid", (object)job.locationid ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@commodityid", (object)job.commodityid ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@subcommodityid", (object)job.subcommodityid ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@jobtype", job.jobtype);
        cmd.Parameters.AddWithValue("@jobdate", job.jobdate);
        cmd.Parameters.AddWithValue("@address", job.address);
        cmd.Parameters.AddWithValue("@cityid", job.cityid);
        cmd.Parameters.AddWithValue("@stateID", job.stateid);
        cmd.Parameters.AddWithValue("@pincode", job.pincode);
        cmd.Parameters.AddWithValue("@qty", (object)job.qty ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@QtyTypeID", (object)job.QtyTypeID ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@grossweight", (object)job.grossweight ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@grossweight_unitid", (object)Convert.ToInt32(job.grossweight_unitid) ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@grossweight_unitType", (object)job.grossweight_unitType ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@netweight", (object)job.netweight ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@netweight_unitid", (object)job.netweight_unitid ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@netweight_unitType", (object)job.netweight_unitType ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@declaredvalue", (object)job.declaredvalue ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@customer_ref_no", (object)job.customer_ref_no ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@dailyrunid", (object)job.dailyrunid ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@deliverytype", (object)job.deliverytype ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@modifiedby", job.addedby);
        cmd.Parameters.AddWithValue("@tobranchid", job.tobranchid);
        cmd.Parameters.AddWithValue("@mawbno", job.mawbno);

        SqlParameter retVal = new SqlParameter("@retVal", SqlDbType.VarChar, 30);
        retVal.Direction = ParameterDirection.Output;
        cmd.Parameters.Add(retVal);

        SqlParameter returnMessage = new SqlParameter("@returnMessage", SqlDbType.VarChar, 1000);
        returnMessage.Direction = ParameterDirection.Output;
        cmd.Parameters.Add(returnMessage);

        try
        {
            int i = cmd.ExecuteNonQuery();
            job.retval = Convert.ToString(cmd.Parameters["@retVal"].Value);
            job.returnMessage = Convert.ToString(cmd.Parameters["@returnMessage"].Value);

        }
        catch (Exception ex)
        {
            Console.WriteLine("Exception caught: {0}", ex);
        }

        if (sqlcon.State == ConnectionState.Open)
        {
            sqlcon.Close();
        }
        return job;
    }
    //Delete BGS Job Data
    [WebMethod, ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = false)]
    public static string deleteBGSJobData(string jobid)
    {
        string returnVal = string.Empty;
        int deletedby = Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString());
        if (deletedby != 0)
        {
            SqlConnection sqlcon = getConnection();
            if (sqlcon.State == ConnectionState.Closed)
            {
                sqlcon.Open();
            }

            SqlCommand cmd = new SqlCommand("BGS_DeleteJOB", sqlcon);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@jobid", jobid);
            cmd.Parameters.AddWithValue("@deletedby", deletedby);

            SqlParameter retVal = new SqlParameter("@retVal", SqlDbType.VarChar, 30);
            retVal.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(retVal);

            try
            {
                int i = cmd.ExecuteNonQuery();
                returnVal = Convert.ToString(cmd.Parameters["@retVal"].Value);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception caught: {0}", ex);
            }

            if (sqlcon.State == ConnectionState.Open)
            {
                sqlcon.Close();
            }
            return JsonConvert.SerializeObject(returnVal);
        }
        else
        {
            returnVal = "-1";
            return JsonConvert.SerializeObject(returnVal);
        }
    }

    [WebMethod, ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = false)]
    public static string GetBGSJobDataForUpdate(string jobid, string runDate)
    {
        int returnVal = 0;
        int resendBy = Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString());
        if (resendBy != 0)
        {
            JobDataForUpdate jobData = new JobDataForUpdate();
            try
            {
                DataSet dsRoute = new DataSet();
                SqlParameter[] sqlparams = new SqlParameter[1];
                sqlparams[0] = new SqlParameter("@jobid", jobid);
                string proc = "BGS_GetJobDataForUpdate";
                dsRoute = ExecuteProcedure(proc, sqlparams);
                if (dsRoute.Tables.Count != 0)
                {
                    DataTable dtStatus = dsRoute.Tables[0];
                    if (dtStatus.Rows.Count > 0)
                    {
                        foreach (DataRow row in dtStatus.Rows)
                        {
                            jobData.jobid = row["jobid"].ToString();
                            jobData.branchid = row["branchid"].ToString();
                            jobData.status = row["status"].ToString();
                            jobData.customerid = row["customerid"].ToString();
                            jobData.billtocustomerid = row["billtocustomerid"].ToString();
                            jobData.commodityid = row["commodityid"].ToString();
                            jobData.subcommodityid = row["subcommodityid"].ToString();
                            jobData.jobdate = row["jobdate"].ToString();
                            jobData.jobtype = row["jobtype"].ToString();
                            jobData.locationid = row["locationid"].ToString();
                            jobData.address = row["address"].ToString();
                            jobData.cityid = row["cityid"].ToString();
                            jobData.stateid = row["stateid"].ToString();
                            jobData.pincode = row["pincode"].ToString();
                            jobData.qty = row["qty"].ToString();
                            jobData.QtyTypeID = row["QtyTypeID"].ToString();
                            jobData.grossweight = row["grossweight"].ToString();
                            jobData.grossweight_unitid = row["grossweight_unitid"].ToString();
                            jobData.netweight = row["netweight"].ToString();
                            jobData.netweight_unitid = row["netweight_unitid"].ToString();
                            jobData.customer_ref_no = row["customer_ref_no"].ToString();
                            jobData.dailyrunid = row["dailyrunid"].ToString();
                            jobData.deliverytype = row["deliverytype"].ToString();
                            jobData.tobranchid = row["tobranchid"].ToString();
                            jobData.mawbno = row["mawbno"].ToString();
                        }
                        jobData.locationL = jobLocationBind(jobData.customerid, jobData.stateid, jobData.cityid);
                        jobData.subCommodityL = jobBGSSubCommodity(jobData.commodityid);
                        jobData.cityL = GetAllCityData(jobData.stateid);
                        jobData.qtyList = deliveryQtyListBInd();
                        jobData.rtList = jobBGSRouteData(runDate, jobData.branchid);
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return JsonConvert.SerializeObject(jobData);
        }
        else
        {
            returnVal = -1;
            return JsonConvert.SerializeObject(returnVal);
        }
    }


    [WebMethod, ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = false)]
    public static string GetBGSAddressPickup(string locationID)
    {
        clsLocationAddress loc = new clsLocationAddress();
        int resendBy = Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString());
        if (resendBy != 0)
        {
            DataSet dsRoute = new DataSet();
            SqlParameter[] sqlparams = new SqlParameter[1];
            sqlparams[0] = new SqlParameter("@subcustomerid", locationID);
            string proc = "BGS_GetLocationAddress";
            dsRoute = ExecuteProcedure(proc, sqlparams);
            if (dsRoute.Tables.Count != 0)
            {
                DataTable dt = dsRoute.Tables[0];
                if (dt.Rows.Count > 0)
                {
                    //foreach (DataRow row in dtStatus.Rows)
                    //{
                    loc.address = dt.Rows[0]["address"].ToString();
                    loc.pincode = dt.Rows[0]["pincode"].ToString();
                    //}
                }
            }
            return JsonConvert.SerializeObject(loc);
        }
        else
        {
            loc.returnVal = -1;
            return JsonConvert.SerializeObject(loc);
        }
    }

    [WebMethod]
    [ScriptMethod]
    public static string submitSubCustomer(subCustomerSaveClass job)
    {
        int returnVal = 0;
        int resendBy = Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString());
        if (resendBy != 0)
        {
            job.addedby = resendBy.ToString();
            job = submitSubCustomerData(job);
            return JsonConvert.SerializeObject(job);
        }
        else
        {
            returnVal = -1;
            return JsonConvert.SerializeObject(returnVal);
        }
    }
    public static subCustomerSaveClass submitSubCustomerData(subCustomerSaveClass value)
    {
        SqlConnection sqlcon = getConnection();
        if (sqlcon.State == ConnectionState.Closed)
        {
            sqlcon.Open();
        }

        SqlCommand cmd = new SqlCommand("BGS_Insert_Update_Delete_SubCustomer", sqlcon);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@subcustomerid", value.subcustomerid);
        cmd.Parameters.AddWithValue("@customerid", value.customerid);
        cmd.Parameters.AddWithValue("@subcustomername", value.subcustomername);
        cmd.Parameters.AddWithValue("@stateid", (object)value.stateid ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@cityid", (object)value.cityid ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@pincode", (object)value.pincode ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@contactperson", value.contactperson);
        cmd.Parameters.AddWithValue("@contactno", value.contactno);
        cmd.Parameters.AddWithValue("@address", value.address);
        cmd.Parameters.AddWithValue("@action", value.action);
        cmd.Parameters.AddWithValue("@addedby", value.addedby);
        SqlParameter retStatus = new SqlParameter("@retStatus", SqlDbType.VarChar, 30);
        retStatus.Direction = ParameterDirection.Output;
        cmd.Parameters.Add(retStatus);

        SqlParameter retMessage = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000);
        retMessage.Direction = ParameterDirection.Output;
        cmd.Parameters.Add(retMessage);

        try
        {
            int i = cmd.ExecuteNonQuery();
            value.retStatus = Convert.ToString(cmd.Parameters["@retStatus"].Value);
            value.retMessage = Convert.ToString(cmd.Parameters["@retMessage"].Value);

        }
        catch (Exception ex)
        {
            Console.WriteLine("Exception caught: {0}", ex);
        }

        if (sqlcon.State == ConnectionState.Open)
        {
            sqlcon.Close();
        }
        return value;
    }
    public static DataTable ToDataTable<T>(List<T> items)
    {
        DataTable dataTable = new DataTable(typeof(T).Name);
        PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
        foreach (PropertyInfo prop in Props)
        {
            dataTable.Columns.Add(prop.Name);
        }

        foreach (T item in items)
        {
            var values = new object[Props.Length];
            for (int i = 0; i < Props.Length; i++)
            {
                values[i] = Props[i].GetValue(item, null);
            }
            dataTable.Rows.Add(values);
        }
        return dataTable;
    }
    public static DataTable SetColumnsOrder(DataTable table, params String[] columnNames)
    {
        //params String[] columnNames
        int columnIndex = 0;
        foreach (var columnName in columnNames)
        {
            table.Columns[columnName].SetOrdinal(columnIndex);
            columnIndex++;
        }
        return table;
    }

    public static DataSet ExecuteProcedure(string procName, SqlParameter[] Parameters)
    {
        DataSet ds = new DataSet();
        SqlCommand cmd = new SqlCommand();
        SqlDataAdapter da = new SqlDataAdapter();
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
        cmd.Connection.Open();
        da.SelectCommand = cmd;
        try
        {
            da.Fill(ds);
        }
        catch (Exception ex)
        {

        }
        if (con.State == ConnectionState.Open)
        {
            con.Close();
        }
        return ds;
    }
    protected static object GetViewResult(string viewName, string OrderBy = "")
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
            return null;
        }
    }
    public class BranchStateCityClassCustomerLocation
    {
        public List<BranchList> branchL { get; set; }
        public List<StateList> StateL { get; set; }
        public List<CityList> cityL { get; set; }
        public List<CustomerList> customerL { get; set; }
        public List<BillingCustomerList> billingCustomerL { get; set; }
        public List<LocationList> locationL { get; set; }
        public List<CommodityList> commodityL { get; set; }
        public List<weightUnitList> WeightUnitL { get; set; }
        public List<statusList> statusL { get; set; }
        public List<qtyTypeList> qtyL { get; set; }
        public string wmsPendingCount { get; set; }
        public string isBGSTransferJobTabVisible { get; set; }
        public BGSCountClass clsJobCount { get; set; }
    }

    public class BGSCountClass
    {
        public string SaveAsDraftCount { get; set; }
        public string NotAddedInRouteCount { get; set; }
    }
    public class BillingCustomerList
    {
        public int billtocustomerid { get; set; }
        public string billtocustomer { get; set; }
    }
    public class BranchList
    {
        public int branchid { get; set; }
        public string branchname { get; set; }
    }
    public class StateList
    {
        public int stateid { get; set; }
        public string statename { get; set; }
    }
    public class qtyTypeList
    {
        public int typeid { get; set; }
        public string type { get; set; }
    }
    public class CityList
    {
        public int cityid { get; set; }
        public string cityname { get; set; }
    }
    public class CustomerList
    {
        public int customerid { get; set; }
        public string customername { get; set; }
    }
    public class LocationList
    {
        public int locationId { get; set; }
        public string locationName { get; set; }
    }
    public class RouteList
    {
        public string routeno { get; set; }
        public string dailyrunid { get; set; }
    }
    public class CommodityList
    {
        public int commodityid { get; set; }
        public string commodityname { get; set; }
    }
    public class statusList
    {
        public int statusid { get; set; }
        public string statusname { get; set; }
    }

    public class subCommodityList
    {
        public int commodityid { get; set; }
        public string commodityname { get; set; }
    }

    public class weightUnitList
    {
        public int unitid { get; set; }
        public string unitname { get; set; }
        public string unitSymbole { get; set; }
    }

    public class SubmitPickupClass
    {
        public string returnVal { get; set; }
        public string returnMessage { get; set; }
    }
    public class OTPAction
    {
        public int IsAddAllowed { get; set; }
        public int IsEditAllowed { get; set; }
        public int IsViewAllowed { get; set; }
        public int IsDeleteAllowed { get; set; }
        public int IsApproveAllowed { get; set; }
    }
    public class MyValueSubmit
    {
        public string jobid { get; set; }
        public int branchid { get; set; }
        public int tobranchid { get; set; }
        public int customerid { get; set; }
        public string customername { get; set; }
        public int billtocustomerid { get; set; }
        public string billtocustomername { get; set; }
        public int stateid { get; set; }
        public int cityid { get; set; }
        public int locationid { get; set; }
        public int commodityid { get; set; }
        public int subcommodityid { get; set; }
        public string jobtype { get; set; }
        public string jobdate { get; set; }
        public string address { get; set; }
        public string pincode { get; set; }
        public int qty { get; set; }
        public int QtyTypeID { get; set; }
        public string grossweight { get; set; }
        public string grossweight_unitid { get; set; }
        public string grossweight_unitType { get; set; }
        public string netweight { get; set; }
        public int netweight_unitid { get; set; }
        public string netweight_unitType { get; set; }
        public string declaredvalue { get; set; }
        public string customer_ref_no { get; set; }
        public string dailyrunid { get; set; }
        public string deliverytype { get; set; }
        public string mawbno { get; set; }
        public int addedby { get; set; }
        public string retval { get; set; }
        public string returnMessage { get; set; }
    }
    public class JobDataForUpdate
    {
        public string jobid { get; set; }
        public string branchid { get; set; }
        public string status { get; set; }
        public string customerid { get; set; }
        public string customername { get; set; }
        public string billtocustomerid { get; set; }
        public string billtocustomername { get; set; }
        public string commodityid { get; set; }
        public string subcommodityid { get; set; }
        public string jobtype { get; set; }
        public string locationid { get; set; }
        public string jobdate { get; set; }
        public string address { get; set; }
        public string cityid { get; set; }
        public string stateid { get; set; }
        public string pincode { get; set; }
        public string qty { get; set; }
        public string QtyTypeID { get; set; }
        public string grossweight { get; set; }
        public string grossweight_unitid { get; set; }
        public string grossweight_unitType { get; set; }
        public string netweight { get; set; }
        public string netweight_unitid { get; set; }
        public string netweight_unitType { get; set; }
        public string declaredvalue { get; set; }
        public string customer_ref_no { get; set; }
        public string dailyrunid { get; set; }
        public string deliverytype { get; set; }
        public string tobranchid { get; set; }
        public string mawbno { get; set; }
        public int addedby { get; set; }
        public string retval { get; set; }
        public string returnMessage { get; set; }
        public List<CityList> cityL { get; set; }
        public List<LocationList> locationL { get; set; }
        public List<subCommodityList> subCommodityL { get; set; }
        public List<qtyTypeList> qtyList { get; set; }
        public List<RouteList> rtList { get; set; }
    }
    public class BgsJobHeaderClass
    {
        public int countAll { get; set; }
        public int PageNum { get; set; }
        public int PageSize { get; set; }
        public BGSCountClass clsJobCount { get; set; }
        public List<BgsJobListing> jobListData { get; set; }
    }
    public class BgsJobListing
    {
        public string jobid { get; set; }
        public string branchname { get; set; }
        public string status { get; set; }
        public string customername { get; set; }
        public string billtocustomer { get; set; }
        public string commodityname { get; set; }
        public string SubCommodity { get; set; }
        public string jobtype { get; set; }
        public string Location { get; set; }
        public string jobdate { get; set; }
        public string address { get; set; }
        public string cityname { get; set; }
        public string statename { get; set; }
        public string pincode { get; set; }
        public string qty { get; set; }
        public string QtyTypeID { get; set; }
        public string grossweight { get; set; }
        public string netweight { get; set; }
        public string customer_ref_no { get; set; }
        public string routeno { get; set; }
        public string runDate { get; set; }
        public string isDeleteEditIconVisible { get; set; }
        public string isViewChallanIconVisible { get; set; }
        public string dailyruniacid { get; set; }
        public string entryFrom { get; set; }
        public string tobranchid { get; set; }
        public string mawbno { get; set; }
    }
    public class subCustomerDataClass
    {
        public List<CustomerList> customerL { get; set; }
        public List<StateList> StateL { get; set; }
        public List<LocationList> locationL { get; set; }
        public List<subCustomerList> subCustomerL { get; set; }
        public List<RouteList> rtList { get; set; }
    }
    public class subCustomerList
    {
        public string customerid { get; set; }
        public string customerName { get; set; }
        public string subcustomerid { get; set; }
        public string subcustomername { get; set; }
        public string address { get; set; }
        public string cityid { get; set; }
        public string cityname { get; set; }
        public string stateid { get; set; }
        public string statename { get; set; }
        public string pincode { get; set; }
        public string contactno { get; set; }
        public string contactperson { get; set; }
        public string isdeleted { get; set; }
    }
    public class clsChallanImage
    {
        public List<ImagePathData> challanList { get; set; }
    }
    public class ImagePathData
    {
        public string photoid { get; set; }
        public string dailyruniacid { get; set; }
        public string jobid { get; set; }
        public string capturedon { get; set; }
        public string photoURL { get; set; }
        public string phototype { get; set; }
    }
    //public class subCustomerSaveClass
    //{
    //    public List<CustomerList> customerL { get; set; }
    //    public List<StateList> StateL { get; set; }
    //    public List<LocationList> locationL { get; set; }
    //    public List<subCustomerListData> subCustomerL { get; set; }
    //}

    //public class subCustomerSaveClass
    //{
    //    public List<subCustomerListData> SubCustomerList { get; set; }
    //    public string customerid { get; set; }
    //    public string addedby { get; set; }
    //    public string retVal { get; set; }
    //    public string retMessage { get; set; }
    //}
    //public class subCustomerListData
    //{
    //    public string subcustomerid { get; set; }
    //    public string customerid { get; set; }
    //    public string subcustomername { get; set; }
    //    public string address { get; set; }
    //    public string cityid { get; set; }
    //    public string stateid { get; set; }
    //    public string pincode { get; set; }
    //    public string contactno { get; set; }
    //    public string contactperson { get; set; }
    //}
    public class clsLocationAddress
    {
        public string address { get; set; }
        public string pincode { get; set; }
        public int returnVal { get; set; }
    }
    public class subCustomerSaveClass
    {
        public string subcustomerid { get; set; }
        public string customerid { get; set; }
        public string subcustomername { get; set; }
        public string stateid { get; set; }
        public string cityid { get; set; }
        public string pincode { get; set; }
        public string contactperson { get; set; }
        public string contactno { get; set; }
        public string address { get; set; }
        public string action { get; set; }
        //----
        public string addedby { get; set; }
        public string retStatus { get; set; }
        public string retMessage { get; set; }
    }
    public class subCustomerClass
    {
        public List<subCustomerList> SubCustomerList { get; set; }
        public string customerid { get; set; }
        public string addedby { get; set; }
        public string retVal { get; set; }
        public string retMessage { get; set; }
    }
    public class customerDataClass
    {
        public List<CustomerList> customerL { get; set; }
        public int customerid { get; set; }
        public string retval { get; set; }
        public string retMessage { get; set; }
    }
}