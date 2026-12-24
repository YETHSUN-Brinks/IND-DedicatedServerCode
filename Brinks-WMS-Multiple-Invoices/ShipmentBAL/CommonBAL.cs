using ShipmentDAL;
using ShipmentDAL.Repository;
using ShipmentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentBAL
{

    public class CommonBAL
    {
        public DataAccess _dbConn;
        public CommonRepository _Data;
        public CommonBAL()
        {
            _dbConn = new DataAccess();
            _Data = new CommonRepository(_dbConn);
        }

        public List<Customer_ViewModel> GetCustomerList(string Guid)
        {
            var result = _Data.GetCustomerList(Guid);
            return result;
        }
        public List<Permission> GetPermission(string groupid, string pageName)
        {
            var result = _Data.GetPermissionDetails(groupid, pageName);
            return result;
        }
        public List<Permission> GetPagePermissions(string groupid)
        {
            var result = _Data.GetPagePermissionsDetails(groupid);
            return result;
        }
        public String GetConsigneeReportName(string consignee_customer_id, string reportType)
        {
            var result = _Data.GetConsigneeReportName(consignee_customer_id, reportType);
            return result;
        }
        public EODStatusInConsigneeReportModel GetEODStatusInConsigneeReport(string branchid, string fromdate, string todate)
        {
            var result = _Data.GetEODStatusInConsigneeReport(branchid, fromdate, todate);
            return result;
        }
        public EODModelStatus GetEODStatusReport(string branchid, string fromdate, string todate)
        {
            var result = _Data.GetEODStatusReport(branchid, fromdate, todate);
            return result;
        }
    }
}
