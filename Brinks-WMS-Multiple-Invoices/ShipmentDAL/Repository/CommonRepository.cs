using ShipmentModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentDAL.Repository
{
    public class CommonRepository
    {
        public DataSet ds;
        public DataTable dt;
        public SqlDataReader dr;
        public DataAccess _dbConn;

        public CommonRepository(DataAccess _dbConn)
        {
            this._dbConn = _dbConn;
        }

        public List<Customer_ViewModel> GetCustomerList(string Guid)
        {
            Guid = "A79C90EF-92BB-4C5E-AF82-EF17ECA3E46F";
            List<Customer_ViewModel> listcustomer = new List<Customer_ViewModel>();

            try
            {
                SqlParameter[] param = { new SqlParameter("@masterSite_Guid", Guid) };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetCustomer", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcustomer.Add(new Customer_ViewModel
                    {
                        GUID = Convert.ToString(dr["GUID"]),
                        CustomerFullName = Convert.ToString(dr["CustomerFullName"]),
                        MasterCountryName = Convert.ToString(dr["MasterCountryName"]),
                        CustomerEmail = Convert.ToString(dr["CustomerEmail"]),
                        FaxNo = Convert.ToString(dr["FaxNo"]),
                        TelephoneNo = Convert.ToString(dr["TelephoneNo"]),
                        PostelCode = Convert.ToString(dr["PostelCode"]),
                        CustomerCodeExternalReference = Convert.ToString(dr["CustomerCodeExternalReference"]),
                        CitryName = Convert.ToString(dr["CitryName"]),
                        sitecode = Convert.ToInt32(dr["sitecode"])

                    });
                }
            }
            catch (Exception ex)
            {

            }
            return listcustomer;

        }

        public List<Permission> GetPermissionDetails(string groupid, string pageName)
        {          
            List<Permission> listpermission = new List<Permission>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@groupid", groupid),
                    new SqlParameter("@pagename", pageName),
                };               
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetUserPageAccessRight", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listpermission.Add(new Permission
                    {
                        PageName=Convert.ToString(dr["pagename"]),
                        AccessName = Convert.ToString(dr["accessname"]),
                        IsVisible = Convert.ToInt16(dr["isVisible"])                        
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return listpermission.Where(c => c.IsVisible == 1).ToList();

        }

        public List<Permission> GetPagePermissionsDetails(string groupid)
        {
            List<Permission> listPagepermission = new List<Permission>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@groupid", groupid),
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetUserPages", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listPagepermission.Add(new Permission
                    {
                        PageName = Convert.ToString(dr["actionname"])
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return listPagepermission;

        }
        public String GetConsigneeReportName(string consignee_customer_id, string reportType)
        {
            string ReportName = "";
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@consignee_customer_id", consignee_customer_id),
                    new SqlParameter("@reportType", reportType),
                };

                ReportName = _dbConn.GetConsigneeReportName("uspGetConsigneeReportName", param);
            }
            catch (Exception ex)
            {
            }
            return ReportName;

        }
        public EODStatusInConsigneeReportModel GetEODStatusInConsigneeReport(string branchid, string fromdate, string todate)
        {
            EODStatusInConsigneeReportModel EODStatusModel = new EODStatusInConsigneeReportModel();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@branchids", branchid),
                    new SqlParameter("@fromdate", fromdate),
                    new SqlParameter("@todate", todate),
                };

                EODStatusModel = _dbConn.GetEODStatusInConsigneeReport("uspCheckEODStatusInConsigneeReport", param);
            }
            catch (Exception ex)
            {
            }
            return EODStatusModel;

        }

        public EODModelStatus GetEODStatusReport(string branchid, string fromdate, string todate)
        {
            EODModelStatus EODModel = new EODModelStatus();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@branchid", branchid),
                    new SqlParameter("@fromdate", fromdate),
                    new SqlParameter("@todate", todate),
                };

                EODModel = _dbConn.GetEODStatusReport("uspGetEODReport", param);
            }
            catch (Exception ex)
            {
            }
            return EODModel;

        }
    }
}
