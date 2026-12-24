using ShipmentModel;
using ShipmentModel.ShipDetailModel;
using ShipmentModel.ViewModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace ShipmentDAL.Repository
{
    public class MasterRepository
    {
        public DataSet ds;
        public DataTable dt;
        public SqlDataReader dr;
        public DataAccess _dbConn;
        public MasterRepository(DataAccess _dbConn)
        {
            this._dbConn = _dbConn;
        }

        #region--------Customer Master Login-----------------

        public List<ShipmentModel.CustomerMasterViewModel> getCustomerMasterDetails(CustomerMasterViewModel cmd)
        {
            List<ShipmentModel.CustomerMasterViewModel> listCustomerMaster = new List<ShipmentModel.CustomerMasterViewModel>();
            try
            {
                SqlParameter[] param = {
                   new SqlParameter("@guid", cmd.Guid),
                    new SqlParameter("@Username", cmd.username),
                     new SqlParameter("@Customer_Guid", cmd.Customer_Guid),
                    new SqlParameter("@Userid", cmd.userid),

                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetCustomerMaster_Login", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listCustomerMaster.Add(new ShipmentModel.CustomerMasterViewModel
                    {
                        Guid = (System.Guid)(dr["Guid"]),
                        Customer_Guid = (System.Guid)(dr["customer_Guid"]),
                        username = Convert.ToString(dr["username"]),
                        CustomerName = Convert.ToString(dr["CustomerFullName"]),
                        userid = Convert.ToString(dr["userid"]),
                        password = Convert.ToString(dr["password"]),

                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listCustomerMaster;
        }

        public string InsertCustomerMasterData(CustomerMasterViewModel obj)
        {
            var result = "";
            DateTime addedon = Convert.ToDateTime(DateTime.Now.ToString("HH:mm:ss"), System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
            DateTime modifiedon = Convert.ToDateTime(DateTime.Now.ToString("HH:mm:ss"), System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
            obj.modifiedby = SessionParam.UserID;
            try
            {
                //SqlParameter Out = new SqlParameter("@Guid", SqlDbType.UniqueIdentifier);
                //Out.Direction = ParameterDirection.Output;               
                SqlParameter[] param = {
                    new SqlParameter("@GUID", obj.Guid),
                                            new SqlParameter("@Customer_Guid", obj.Customer_Guid) ,
                                            new SqlParameter("@username",obj.username) ,
                                            new SqlParameter("@userid", obj.userid),
                                            new SqlParameter("@password",obj.password),
                                            new SqlParameter("@addedby",obj.addedby),
                                            new SqlParameter("@addedon",addedon),
                                            new SqlParameter("@Modifiedby",obj.modifiedby),
                                            new SqlParameter("@Modifiedon",modifiedon)

                                           };

                result = _dbConn.GetExecuteScalarForROUDT("usp_InsertTblCustomerMaster", param);
            }
            catch (Exception ex)
            {

            }
            return result;

        }
        #endregion

        #region User
        public List<ShipmentModel.UserMaster> GetUserDetails(UserMaster cmd)
        {
            List<ShipmentModel.UserMaster> listUserMaster = new List<ShipmentModel.UserMaster>();
            try
            {
                SqlParameter[] param = {
                   new SqlParameter("@UserName", cmd.UserName),
                   new SqlParameter("@EmployeeName", cmd.EmployeeName),
                   new SqlParameter("@GroupId", cmd.GroupId),
                   new SqlParameter("@BranchId", cmd.BranchId),
                   new SqlParameter("@EmployeeCode", cmd.EmployeeCode),
                   new SqlParameter("@UserID", cmd.Userid)
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetUserDetail_list", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listUserMaster.Add(new ShipmentModel.UserMaster
                    {
                        Userid = Convert.ToInt16(dr["Userid"]),
                        UserName = Convert.ToString(dr["UserName"]),
                        BranchName = Convert.ToString(dr["BranchName"]),
                        GroupName = Convert.ToString(dr["GroupName"]),
                        Country = Convert.ToString(dr["Country"]),
                        CountryName = Convert.ToString(dr["CountryName"]),
                        BranchId = Convert.ToInt16(dr["BranchId"]),
                        BranchIds = Convert.ToString(dr["BranchIds"]),
                        GroupId = Convert.ToInt16(dr["GroupId"]),
                        Password = Convert.ToString(dr["Password"]),
                        EmployeeName = Convert.ToString(dr["EmployeeName"]),
                        UserStatus = Convert.ToString(dr["UserStatus"]),
                        EmployeeCode = Convert.ToString(dr["EmployeeCode"]),
                        Remarks = Convert.ToString(dr["Remarks"]),
                        CountryGuid = Convert.ToString(dr["CountryGuid"]),

                    });
                }
            }

            catch (Exception ex)
            {

            }

            return listUserMaster;
        }

        public List<ShipmentModel.CustomerUserMaster> GetCustomerUserDetails(CustomerUserMaster cmd)
        {
            List<ShipmentModel.CustomerUserMaster> listUserMaster = new List<ShipmentModel.CustomerUserMaster>();
            try
            {
               
                SqlParameter[] param = {
                    new SqlParameter("@Customer_Guid", cmd.Customer_GUID),
                    new SqlParameter("@UserId", cmd.Userid),
                    new SqlParameter("@UserName", cmd.UserName),
                    new SqlParameter("@EmployeeCode", cmd.EmployeeCode),
                    new SqlParameter("@GUID", cmd.GUID)
                };

                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetCustomerUserDetail_list", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listUserMaster.Add(new ShipmentModel.CustomerUserMaster
                    {
                        UserMasterUserId = dr["UserMasterUserId"] != DBNull.Value ? Convert.ToInt32(dr["UserMasterUserId"]) : 0,                        
                        GUID = (System.Guid)(dr["GUID"]),
                        Customer_GUID = (System.Guid)(dr["Customer_GUID"]),
                        Customer_Group_Name = Convert.ToString(dr["Customer_Group_Name"]),
                        UserName = Convert.ToString(dr["username"]),
                        Userid = Convert.ToString(dr["userid"]),
                        Password = Convert.ToString(dr["Password"]),
                        EmailID = Convert.ToString(dr["emailid"]),
                        ContactNo = Convert.ToString(dr["contactno"]),
                        EmployeeCode = Convert.ToString(dr["empcode"]),
                        //isauthontication = Convert.ToInt32(dr["isauthontication"]),
                        isauthontication = dr["isauthontication"] != DBNull.Value ? Convert.ToInt32(dr["isauthontication"]) : 0,
                        isauthonticationstatus = Convert.ToString(dr["isauthonticationstatus"]),
                        isOTPRequired = dr["isotprequired"] != DBNull.Value ? Convert.ToInt32(dr["isotprequired"]) : 0,
                    });
                }
            }

            catch (Exception ex)
            {

            }

            return listUserMaster;
        }

        public List<ShipmentModel.GroupPermissionMaster> getGroupPermissionDetails(GroupPermissionMaster cmd)
        {
            List<ShipmentModel.GroupPermissionMaster> listGroupPermissionMaster = new List<ShipmentModel.GroupPermissionMaster>();
            try
            {
                SqlParameter[] param = {

                   new SqlParameter("@PageId", cmd.PageID),
                   new SqlParameter("@GroupId", cmd.GroupID)
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetGroupPermssionDetail_list", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listGroupPermissionMaster.Add(new ShipmentModel.GroupPermissionMaster
                    {
                        GroupID = Convert.ToInt16(dr["groupid"]),
                        GroupName = Convert.ToString(dr["groupname"]),
                        PageID = Convert.ToInt16(dr["pageid"]),
                        PageName = Convert.ToString(dr["pagename"])

                    });
                }
            }

            catch (Exception ex)
            {

            }

            return listGroupPermissionMaster;
        }

        public DataSet GetGroupDetailsEdit(GroupMaster cmd)
        {

            try
            {
                SqlParameter[] param = {
                   new SqlParameter("@GroupName", cmd.GroupName),
                   new SqlParameter("@GroupId", cmd.GroupId)
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetGroupDetail_list", param);

            }

            catch (Exception ex)
            {

            }

            return ds;
        }

        public List<ShipmentModel.GroupMaster> GetGroupDetails(GroupMaster cmd)
        {
            List<ShipmentModel.GroupMaster> listGroupMaster = new List<ShipmentModel.GroupMaster>();
            try
            {
                SqlParameter[] param = {
                   new SqlParameter("@GroupName", cmd.GroupName),
                   new SqlParameter("@GroupId", cmd.GroupId)
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetGroupDetail_list", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listGroupMaster.Add(new ShipmentModel.GroupMaster
                    {
                        GroupId = Convert.ToInt16(dr["GroupId"]),
                        GroupName = Convert.ToString(dr["GroupName"]),
                        Remarks = Convert.ToString(dr["Remarks"])

                    });
                }
            }

            catch (Exception ex)
            {

            }

            return listGroupMaster;
        }

        public List<ShipmentModel.PageMaster> GetPageDetails(PageMaster cmd)
        {
            List<ShipmentModel.PageMaster> listPagemaster = new List<ShipmentModel.PageMaster>();
            try
            {
                SqlParameter[] param = {
                   new SqlParameter("@PageName", cmd.PageName),
                   new SqlParameter("@ParentPageId", cmd.ParentPageId),
                   new SqlParameter("@PageId", cmd.PageId)
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetPageDetail_list", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listPagemaster.Add(new ShipmentModel.PageMaster
                    {
                        PageId = Convert.ToInt16(dr["PageId"]),
                        PageName = Convert.ToString(dr["PageName"]),
                        ParentPageName = Convert.ToString(dr["ParentPageName"]),
                        Description = Convert.ToString(dr["Description"]),
                        ParentPageId = dr["ParentPageId"] != DBNull.Value ? Convert.ToInt16(dr["ParentPageId"]) : 0,

                        ActionName = Convert.ToString(dr["ActionName"])


                    });
                }
            }

            catch (Exception ex)
            {

            }

            return listPagemaster;
        }

        public List<ShipmentModel.PermssionModel> GetPermissionDetails(PermssionModel cmd)
        {
            List<ShipmentModel.PermssionModel> listPermissionmaster = new List<ShipmentModel.PermssionModel>();
            try
            {
                SqlParameter[] param = {
                   new SqlParameter("@AccessName", cmd.AccessName),
                   new SqlParameter("@Remarks", cmd.Remarks),
                   new SqlParameter("@PermissionId", cmd.PermissionId)
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetPermssionDetail_list", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listPermissionmaster.Add(new ShipmentModel.PermssionModel
                    {
                        PermissionId = Convert.ToInt16(dr["permissionid"]),
                        AccessName = Convert.ToString(dr["accessname"]),
                        Remarks = Convert.ToString(dr["remarks"]),
                        InterfaceId = Convert.ToInt32(dr["interfaceid"]),

                    });
                }
            }

            catch (Exception ex)
            {

            }

            return listPermissionmaster;
        }

        public DataSet GetPageDetailsEdit(PageMaster cmd)
        {
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] param = {
                   new SqlParameter("@PageId", cmd.PageId)
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetPageDetail_Edit", param);
                //dt = ds.Tables[0];

            }


            catch (Exception ex)
            {

            }

            return ds;
        }

        public Dictionary<string, string> InsertUpdateUser(UserMaster obj)
        {
            var result = new Dictionary<string, string>();
            try
            {
                SqlParameter Out = new SqlParameter("@ReturnID", SqlDbType.Int);
                Out.Direction = ParameterDirection.Output;
                SqlParameter[] param = {
                    new SqlParameter("@Userid", obj.Userid),
                                            new SqlParameter("@UserName", obj.UserName),
                                            new SqlParameter("@EmployeeName",obj.EmployeeName) ,
                                            new SqlParameter("@Password", obj.Password),
                                            new SqlParameter("@BranchId",obj.BranchId),
                                            new SqlParameter("@BranchIds",obj.BranchIds),
                                            new SqlParameter("@GroupId",obj.GroupId),
                                            new SqlParameter("@AddedBy",SessionParam.UserID),
                                            new SqlParameter("@UserStatus",obj.UserStatus),
                                            new SqlParameter("@EmployeeCode",obj.EmployeeCode),
                                             new SqlParameter("@Remarks",obj.Remarks),
                                             new SqlParameter("@CountryID",obj.CountryGuid),
                                            Out

                                           };

                result = _dbConn.GetExecuteScalarForUDTForMaster("usp_InsertUserDetails", param);
            }
            catch (Exception ex)
            {

            }
            return result;
        }

        public string InsertUpdateCustomerUser(CustomerUserMaster obj)
        {
            
            string res = "";
            try
            {
                
                int UserID = Convert.ToInt32(SessionParam.UserID);


                SqlParameter oup = new SqlParameter("@Shipmentid_Guid", obj.GUID);
                oup.Direction = ParameterDirection.Output;

                SqlParameter[] param = {
                    new SqlParameter("@UserMasterUserId", obj.UserMasterUserId),
                    new SqlParameter("@GUID", obj.GUID),
                                            new SqlParameter("@Customer_GUID", obj.Customer_GUID),
                                            new SqlParameter("@UserName",obj.UserName),
                                            new SqlParameter("@Userid", obj.Userid),
                                            new SqlParameter("@Password", obj.Password),
                                            new SqlParameter("@EmailID", obj.EmailID),
                                            new SqlParameter("@ContactNo", obj.ContactNo),
                                            new SqlParameter("@EmployeeCode",obj.EmployeeCode),
                                            new SqlParameter("@isauthontication",obj.isauthontication),
                                            new SqlParameter("@AddedBy",UserID),
                                            new SqlParameter("@isOTPRequired",obj.isOTPRequired),
                                            oup
                                           };
                
                res = _dbConn.GetExecuteScalarForUDT_Return("usp_InsertCustomerUserDetails", param);
                
            }
            catch (Exception ex)
            {
                throw;
            }
            return res;
        }

        public Dictionary<string, string> UpdateUser(UserMaster obj)
        {
            var result = new Dictionary<string, string>();
            try
            {
                SqlParameter Out = new SqlParameter("@ReturnID", SqlDbType.Int);
                Out.Direction = ParameterDirection.Output;
                SqlParameter[] param = {
                    new SqlParameter("@Userid", obj.Userid),
                                            new SqlParameter("@UserName", obj.UserName),
                                            new SqlParameter("@EmployeeName",obj.EmployeeName) ,
                                            new SqlParameter("@Password", obj.Password),
                                            new SqlParameter("@BranchId",obj.BranchId),
                                            new SqlParameter("@BranchIds",obj.BranchIds),
                                            new SqlParameter("@GroupId",obj.GroupId),
                                            new SqlParameter("@AddedBy",SessionParam.UserID),
                                            new SqlParameter("@UserStatus",obj.UserStatus),
                                            new SqlParameter("@EmployeeCode",obj.EmployeeCode),
                                             new SqlParameter("@Remarks",obj.Remarks),
                                            Out

                                           };

                result = _dbConn.GetExecuteScalarForUDTForMaster("usp_InsertUserDetails", param);
            }
            catch (Exception ex)
            {

            }
            return result;
        }

        public Dictionary<string, string> InsertUpdateGroup(GroupMaster obj)
        {
            var result = new Dictionary<string, string>();
            try
            {
                SqlParameter Out = new SqlParameter("@ReturnID", SqlDbType.Int);
                Out.Direction = ParameterDirection.Output;
                SqlParameter[] param = {
                    new SqlParameter("@GroupId", obj.GroupId),
                                            new SqlParameter("@GroupName", obj.GroupName),
                                            new SqlParameter("@Remarks", obj.Remarks),
                                            new SqlParameter("@AddedBy",SessionParam.UserID),
                                            Out
                                           };

                result = _dbConn.GetExecuteScalarForUDTForMaster("usp_InsertGroupDetails", param);
            }
            catch (Exception ex)
            {

            }
            return result;
        }

        public Dictionary<string, string> InsertUpdateGroupPermission(DataTable permissionList, int PageID, int GroupID)
        {
            var result = new Dictionary<string, string>();
            try
            {
                SqlParameter Out = new SqlParameter("@ReturnID", SqlDbType.Int);
                Out.Direction = ParameterDirection.Output;
                SqlParameter[] param = {
                    new SqlParameter("@AddedBy",SessionParam.UserID),
                    new SqlParameter("@udt_TblGroupPagePermissionTable", permissionList),
                    new SqlParameter("@GroupId",GroupID),
                    new SqlParameter("@PageId", PageID),
                    Out
                };

                result = _dbConn.GetExecuteScalarForUDTForMaster("usp_InsertGroupPermissionDetails", param);
            }
            catch (Exception ex)
            {

            }
            return result;
        }

        public Dictionary<string, string> InsertUpdatePage(PageMaster obj, DataTable dt)
        {
            var result = new Dictionary<string, string>();
            try
            {
                SqlParameter Out = new SqlParameter("@ReturnID", SqlDbType.Int);
                Out.Direction = ParameterDirection.Output;
                SqlParameter[] param = {
                    new SqlParameter("@PageId", obj.PageId),
                                            new SqlParameter("@PageName", obj.PageName),
                                            new SqlParameter("@ParentPageId", obj.ParentPageId),
                                             new SqlParameter("@ActionName", obj.ActionName),
                                            new SqlParameter("@Description", obj.Description),
                                            new SqlParameter("@AddedBy",SessionParam.UserID),
                                             new SqlParameter("@udt_TblPermissionTable",dt),
                                             Out

                                           };

                result = _dbConn.GetExecuteScalarForUDTForMaster("usp_InsertPageDetails", param);
            }
            catch (Exception ex)
            {

            }
            return result;
        }

        public Dictionary<string, string> InsertUpdatePermission(PermssionModel obj)
        {
            var result = new Dictionary<string, string>();
            try
            {
                SqlParameter Out = new SqlParameter("@ReturnID", SqlDbType.Int);
                Out.Direction = ParameterDirection.Output;
                SqlParameter[] param = {
                    new SqlParameter("@PermissionId", obj.PermissionId),
                                            new SqlParameter("@AccessName", obj.AccessName),
                                            new SqlParameter("@Remarks", obj.Remarks),
                                             new SqlParameter("@InterfaceId", obj.InterfaceId),
                                             Out

                                           };

                result = _dbConn.GetExecuteScalarForUDTForMaster("usp_InsertPermissionDetails", param);
            }
            catch (Exception ex)
            {

            }
            return result;
        }

        public List<ShipmentModel.GroupMaster> GetGroupList()
        {
            List<ShipmentModel.GroupMaster> listGroup = new List<ShipmentModel.GroupMaster>();
            try
            {

                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetGroupList");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listGroup.Add(new ShipmentModel.GroupMaster
                    {
                        GroupId = Convert.ToInt32(dr["groupid"]),
                        GroupName = Convert.ToString(dr["groupname"])
                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listGroup;
        }

        public GroupPermissionViewModel getGroupPageList(int? pageID, int? groupID)
        {
            GroupPermissionViewModel VModel = new GroupPermissionViewModel();
            List<ShipmentModel.PageMaster> listPage = new List<ShipmentModel.PageMaster>();
            List<ShipmentModel.PageMaster> listPermissionPage = new List<ShipmentModel.PageMaster>();
            List<PagePermissionMaster> listpermission = new List<PagePermissionMaster>();
            var PagePermissionIds = new List<string>();

            try
            {
                SqlParameter[] param = {
                   new SqlParameter("@PageId", pageID),
                   new SqlParameter("@GroupId", groupID)
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetGroupPagePermssionDetail_list", param);
                dt = ds.Tables[3];
                foreach (DataRow dr in dt.Rows)
                {
                    listPage.Add(new PageMaster
                    {
                        PageId = Convert.ToInt16(dr["pageid"]),
                        PageName = Convert.ToString(dr["pagename"])


                    });
                }
                dt = ds.Tables[2];
                foreach (DataRow dr in dt.Rows)
                {
                    listpermission.Add(new PagePermissionMaster
                    {
                        PageId = Convert.ToInt16(dr["pageid"]),
                        PermissionId = Convert.ToInt16(dr["permissionid"]),
                        AccessName = Convert.ToString(dr["accessname"])
                    });
                }

                dt = ds.Tables[1];
                foreach (DataRow dr in dt.Rows)
                {
                    PagePermissionIds.Add(Convert.ToString(dr["PagePermissionIds"]));
                }
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listPermissionPage.Add(new PageMaster
                    {
                        PageId = Convert.ToInt16(dr["pageid"]),
                        PageName = Convert.ToString(dr["pagename"])


                    });
                }
            }

            catch (Exception ex)
            {

            }
            VModel.PagePermissionIds = PagePermissionIds;
            VModel.pageList = listPage;
            VModel.permissionList = listpermission;
            VModel.permissionpageList = listPermissionPage;
            return VModel;
        }

        public List<ShipmentModel.PageMaster> GetPageList()
        {
            List<ShipmentModel.PageMaster> listPage = new List<ShipmentModel.PageMaster>();
            try
            {

                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetPageList");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listPage.Add(new ShipmentModel.PageMaster
                    {
                        PageId = Convert.ToInt16(dr["pageid"]),
                        PageName = Convert.ToString(dr["pagename"])

                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listPage;
        }
        
        public List<BranchList_ViewModel> GetBranchList()
        {
            List<BranchList_ViewModel> listbranch = new List<BranchList_ViewModel>();
            try
            {
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetAllBranch");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listbranch.Add(new BranchList_ViewModel
                    {
                        BranchId = Convert.ToInt16(dr["branchid"]),
                        BranchName = Convert.ToString(dr["branchname"])
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return listbranch;
        }

        public List<BranchList_ViewModel> GetBranchListByCountry(string Country_Guid)
        {
            List<BranchList_ViewModel> listbranch = new List<BranchList_ViewModel>();
            try
            {

                SqlParameter[] param = {
                    new SqlParameter("@Country_Guid", Country_Guid)
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetAllBranchByCountry", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listbranch.Add(new BranchList_ViewModel
                    {
                        BranchId = Convert.ToInt16(dr["branchid"]),
                        BranchName = Convert.ToString(dr["branchname"])
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return listbranch;
        }

        public List<PagePermissionMaster> GetPermissionList()
        {
            List<PagePermissionMaster> listpermission = new List<PagePermissionMaster>();
            try
            {
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetPermission");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listpermission.Add(new PagePermissionMaster
                    {
                        PermissionId = Convert.ToInt16(dr["permissionid"]),
                        AccessName = Convert.ToString(dr["accessname"])
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return listpermission;
        }

        #endregion

        #region-----------Customer------------
        public List<ShipmentModel.CustomerViewModel> GetCustomerDetails(CustomerViewModel cmd)
        {
            List<ShipmentModel.CustomerViewModel> listCustomer = new List<ShipmentModel.CustomerViewModel>();
            try
            {
                SqlParameter[] param = {
                   new SqlParameter("@guid", cmd.Guid),
                    new SqlParameter("@CustomerName", cmd.CustomerName),
                     //new SqlParameter("@Customer_Guid", cmd.Customer_Guid),
                    new SqlParameter("@CityName", cmd.CityName),
                    new SqlParameter("@SiteCode", cmd.SiteCode),


                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetCustomerMaster", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listCustomer.Add(new ShipmentModel.CustomerViewModel
                    {
                        Guid = (System.Guid)(dr["Guid"]),
                        MasterStite_Guid = (System.Guid)(dr["MasterSite_Guid"]),
                        CustomerCodeExternalReference = Convert.ToString(dr["CustomerCodeExternalReference"]),
                        CustomerName = Convert.ToString(dr["CustomerName"]),
                        CityName = Convert.ToString(dr["City"]),
                        CustomerAddress = Convert.ToString(dr["CustomerAddress"]),
                        Email = Convert.ToString(dr["Email"]),
                        PostalCode = Convert.ToString(dr["PostalCode"]),
                        TelephoneNo = Convert.ToString(dr["TelephoneNo"]),
                        FaxNo = Convert.ToString(dr["FaxNo"]),
                        // CustomerName = Convert.ToString(dr["TelephoneNo"]),
                        SiteCountry = Convert.ToString(dr["SiteCountry"]),
                        SiteName = Convert.ToString(dr["SiteName"]),
                        SiteCode = Convert.ToString(dr["SiteCode"]),
                        StateName = Convert.ToString(dr["StateName"]),
                        Country_Guid = dr["Country_Guid"] != DBNull.Value ? (System.Guid)(dr["Country_Guid"]) : Guid.Empty,
                        State_Guid = dr["State_Guid"] != DBNull.Value ? (System.Guid)(dr["State_Guid"]) : Guid.Empty,
                        City_Guid = dr["City_Guid"] != DBNull.Value ? (System.Guid)(dr["City_Guid"]) : Guid.Empty,
                        IscustomerUltimate = dr["IsUltimateCustomer"] != DBNull.Value ? Convert.ToBoolean(dr["IsUltimateCustomer"]) : false,
                        CustomerGroup_Guid = dr["Customer_Group_Guid"] != DBNull.Value ? (System.Guid)(dr["Customer_Group_Guid"]) : Guid.Empty,

                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listCustomer;
        }

        public string InsertCustomerData(CustomerViewModel obj)
        {
            var result = "";
            DateTime Addedon = Convert.ToDateTime(DateTime.Now.ToString("HH:mm:ss"), System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
            //obj.modifiedUser = SessionParam.UserID;
            try
            {
                //SqlParameter Out = new SqlParameter("@Guid", SqlDbType.UniqueIdentifier);
                //Out.Direction = ParameterDirection.Output;               
                SqlParameter[] param = {
                    new SqlParameter("@Guid", obj.Guid),
                                             new SqlParameter("@CustomerName",obj.CustomerName) ,
                                             new SqlParameter("@CityName", obj.CityName),
                                             new SqlParameter("@CustomerAddress", obj.CustomerAddress),
                                             new SqlParameter("@Email", obj.Email),
                                             new SqlParameter("@PostalCode", obj.PostalCode),
                                             new SqlParameter("@TelephoneNo", obj.TelephoneNo),
                                             new SqlParameter("@FaxNo", obj.FaxNo),
                                             new SqlParameter("@SiteName", obj.SiteName),
                                             new SqlParameter("@SiteCode", obj.SiteCode),
                                             new SqlParameter("@Country_Guid", obj.Country_Guid),
                                              new SqlParameter("@State_Guid", obj.State_Guid),
                                              new SqlParameter("@StateName", obj.StateName),
                                              new SqlParameter("@City_Guid", obj.City_Guid),
                                             new SqlParameter("@MasterStite_Guid", obj.MasterStite_Guid),
                                             new SqlParameter("@IsUltimateCustomer", obj.IscustomerUltimate),
                                             new SqlParameter("@SiteCountry", obj.SiteCountry),
                                             new SqlParameter("@Addedon",Addedon),
                                             new SqlParameter("@CustomerGroup_Guid",obj.CustomerGroup_Guid),
                                             new SqlParameter("@CustomerType",obj.CustomerType != "Delivery Party" ? "" : obj.CustomerType),
                                             new SqlParameter("@Added_By",obj.Added_By),
                                           };

                result = _dbConn.GetExecuteScalarForROUDT("usp_InsertTblCustomer", param);
            }
            catch (Exception ex)
            {

            }
            return result;

        }
        public CustomerViewModel GetCurrentCustomerDetails(CustomerViewModel obj)
        {
            List<CustomerViewModel> currentCustomer = new List<CustomerViewModel>();

            DateTime Addedon = Convert.ToDateTime(DateTime.Now.ToString("HH:mm:ss"), System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);

            try
            {

                SqlParameter[] param = {
                    new SqlParameter("@Guid", obj.Guid),
                                             new SqlParameter("@CustomerName",obj.CustomerName) ,
                                             new SqlParameter("@Email", obj.Email),
                                             new SqlParameter("@SiteCode", obj.SiteCode),
                                              new SqlParameter("@City_Guid", obj.City_Guid),

                                           };

                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetCurrentCustomerDetails");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    currentCustomer.Add(new CustomerViewModel
                    {
                        CustomerName = Convert.ToString(dr["CustomerFullName"]),
                        Guid = (System.Guid)(dr["GUID"])

                    });
                }
            }
            catch (Exception ex)
            {

            }
            return currentCustomer.FirstOrDefault();

        }

        public List<SiteViewModel> GetSiteCodeList(string CityName, string SiteName)
        {

            List<SiteViewModel> listSiteCode = new List<SiteViewModel>();

            try
            {
                SqlParameter sitename = new SqlParameter("@SiteName", SiteName);
                SqlParameter cityname = new SqlParameter("@CityName", CityName);

                SqlParameter[] param = { sitename, cityname };

                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetSiteCode", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listSiteCode.Add(new SiteViewModel
                    {
                        GUID = Convert.ToString(dr["GUID"]),
                        SiteName = Convert.ToString(dr["SiteName"]),
                        SiteCode = Convert.ToString(dr["SiteCode"]),
                        City = Convert.ToString(dr["City"]),
                        Address = Convert.ToString(dr["Address"]),
                        MasterCountryName = Convert.ToString(dr["MasterCountryName"]),

                    });
                }
            }
            catch (Exception ex)
            {

            }
            return listSiteCode;

        }

        #endregion

        #region-----------Email Mapping------------
        public List<ShipmentModel.EmailMappingGridList> GetMappingGridList(EmailMappingGridList cmd)
        {
            List<ShipmentModel.EmailMappingGridList> listCustomer = new List<ShipmentModel.EmailMappingGridList>();
            try
            {
                SqlParameter[] param = {
                   new SqlParameter("@EmailType", cmd.EmailType)
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetEmailMapping_Search", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listCustomer.Add(new ShipmentModel.EmailMappingGridList
                    {
                        EmailTypeId = Convert.ToString(dr["EmailTypeId"]),
                        EmailType = Convert.ToString(dr["EmailType"]),
                        EmailIdCount = Convert.ToString(dr["EmailIdCount"])
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return listCustomer;
        }
        public List<EmailMappingEmailType> GetEmailTypeList(int EmailType)
        {
            List<EmailMappingEmailType> listCustomerMaster = new List<EmailMappingEmailType>();
            try
            {
                SqlParameter[] param = {
                   new SqlParameter("@EmailType", EmailType)
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetEmailMapping_EmailTypeList", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listCustomerMaster.Add(new ShipmentModel.EmailMappingEmailType
                    {
                        automailertypeid = Convert.ToString(dr["automailertypeid"]),
                        automailertype = Convert.ToString(dr["automailertype"])
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return listCustomerMaster;
        }
        public List<EmailMappingEmailGroup> GetEmailGroupList()
        {
            List<EmailMappingEmailGroup> listCustomerMaster = new List<EmailMappingEmailGroup>();
            try
            {
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetEmailMapping_EmailGroupList");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listCustomerMaster.Add(new ShipmentModel.EmailMappingEmailGroup
                    {
                        automailergroupid = Convert.ToString(dr["automailergroupid"]),
                        automailergroup = Convert.ToString(dr["automailergroup"])
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return listCustomerMaster;
        }
        public List<EmailMappingEmailSendOption> GetEmailSendOptionList()
        {
            List<EmailMappingEmailSendOption> listCustomerMaster = new List<EmailMappingEmailSendOption>();
            try
            {
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetEmailMapping_EmailSendOptionList");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listCustomerMaster.Add(new ShipmentModel.EmailMappingEmailSendOption
                    {
                        automailerSentOptionId = Convert.ToString(dr["automailerSentOptionId"]),
                        automailerSentOption = Convert.ToString(dr["automailerSentOption"])
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return listCustomerMaster;
        }
        public DataSet GetEmailMappingNewEmailDetails(string EmailTypeId, string EmailGroupId)
        {
            List<EmailMapping> listCustomerMaster = new List<EmailMapping>();
            try
            {
                SqlParameter[] param = {
                   new SqlParameter("@EmailTypeId", EmailTypeId),
                   new SqlParameter("@EmailGroupId", EmailGroupId)
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetEmailMapping_EmailList", param);

                //dt = ds.Tables[0];
                //foreach (DataRow dr in dt.Rows)
                //{
                //    listCustomerMaster.Add(new ShipmentModel.EmailMapping
                //    {
                //        Email = Convert.ToString(dr["email"]),
                //        EmailId = Convert.ToInt32(dr["emailid"]),
                //        Branch  = Convert.ToString(dr["branchname"]),
                //        EmailSendOption = Convert.ToString(dr["EmailSendOption"])
                //    });
                //}
            }
            catch (Exception ex)
            {
            }
            //return listCustomerMaster;
            return ds;
        }
        public string SaveEmailMappingData(int EmailTypeId, int EmailGroupId, DataTable EmailMappingList, int UserId)
        {
            var result = "";
            try
            {
                SqlParameter[] param = {
                   new SqlParameter("@EmailTypeId", EmailTypeId),
                   new SqlParameter("@EmailGroupId", EmailGroupId),
                    new SqlParameter("@EmailMappingList", EmailMappingList),
                    new SqlParameter("@UserId", UserId)
                };

                result = _dbConn.GetExecuteScalarForROUDT("usp_SaveEmailMapping_EmailList", param);
            }
            catch (Exception ex)
            {
            }
            return result;
        }
        public List<EmailMappingAllMailDetailList> GetAllEmailMappingList()
        {
            List<EmailMappingAllMailDetailList> listCustomerMaster = new List<EmailMappingAllMailDetailList>();
            try
            {
                ds = _dbConn.GetStoreProcedureScalarResult("uspGetEmailMapping_AllEmailList");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listCustomerMaster.Add(new ShipmentModel.EmailMappingAllMailDetailList
                    {
                        Email = Convert.ToString(dr["Email"]),
                        EmailId = Convert.ToInt32(dr["EmailId"]),
                        Branch = Convert.ToString(dr["Branch"]),
                        EmailType = Convert.ToString(dr["EmailType"]),
                        EmailGroup = Convert.ToString(dr["EmailGroup"]),
                        EmailSendOption = Convert.ToString(dr["EmailSendOption"])
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return listCustomerMaster;
        }
        #endregion

        #region-----------Authorize Person------------
        public List<ShipmentModel.AuthorizePersonViewModel> GetAuthorizePersonDetails(AuthorizePersonViewModel cmd)
        {
            List<ShipmentModel.AuthorizePersonViewModel> listAuthorizePerson = new List<ShipmentModel.AuthorizePersonViewModel>();
            try
            {
                SqlParameter[] param = {
                   new SqlParameter("@guid", cmd.Guid),
                    new SqlParameter("@CustomerName", cmd.CustomerName),
                     new SqlParameter("@Customer_Guid", cmd.Customer_Guid),
                    new SqlParameter("@CityName", cmd.CityName),
                    new SqlParameter("@CustomerAddress", cmd.CustomerAddress),
                     new SqlParameter("@Contact", cmd.Contact),


                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetAuthorizePerson", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listAuthorizePerson.Add(new ShipmentModel.AuthorizePersonViewModel
                    {
                        Guid = (System.Guid)(dr["Guid"]),
                        Customer_Guid = (System.Guid)(dr["Customer_Guid"]),
                        CustomerName = Convert.ToString(dr["CustomerFullName"]),
                        AuthorizePerson = Convert.ToString(dr["AuthorizePerson"]),
                        CityName = Convert.ToString(dr["CitryName"]),
                        CustomerAddress = Convert.ToString(dr["CustomerAddress"]),
                        Contact = Convert.ToString(dr["Contact"]),

                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listAuthorizePerson;
        }

        public string InsertAuthorizePersonData(AuthorizePersonViewModel obj)
        {
            var result = "";
            DateTime CreatedDate = Convert.ToDateTime(DateTime.Now.ToString("HH:mm:ss"), System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
            obj.modifiedUser = SessionParam.UserID;
            try
            {
                //SqlParameter Out = new SqlParameter("@Guid", SqlDbType.UniqueIdentifier);
                //Out.Direction = ParameterDirection.Output;               
                SqlParameter[] param = {
                    new SqlParameter("@Guid", obj.Guid),
                                            new SqlParameter("@Customer_Guid", obj.Customer_Guid) ,
                                            new SqlParameter("@personname",obj.AuthorizePerson) ,
                                            new SqlParameter("@mobileno", obj.Contact),
                                            new SqlParameter("@CreatedDate",CreatedDate),
                                            new SqlParameter("@CreatedUser",obj.CreatedUser),
                                            new SqlParameter("@modifiedUser",obj.modifiedUser)

                                           };

                result = _dbConn.GetExecuteScalarForROUDT("usp_InsertTblCustomerAuthorizePerson", param);
            }
            catch (Exception ex)
            {

            }
            return result;

        }

        public List<Customer_ViewModel> GetCustomerList(string CustomerName, string CustomerCity)
        {

            List<Customer_ViewModel> listcustomer = new List<Customer_ViewModel>();

            try
            {
                SqlParameter customername = new SqlParameter("@CustomerName", CustomerName);
                SqlParameter customercode = new SqlParameter("@CustomerCity", CustomerCity);
                SqlParameter Customer_Group_Guid1 = new SqlParameter("@Customer_Group_Guid", "00000000-0000-0000-0000-000000000000");

                SqlParameter[] param = { customername, Customer_Group_Guid1, customercode };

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
                        CustomerAddress = Convert.ToString(dr["CustomerAddress"]),
                        sitecode = Convert.ToInt32(dr["sitecode"])

                    });
                }
            }
            catch (Exception ex)
            {

            }
            return listcustomer;

        }

        #endregion

        #region-----------Country------------
        public List<ShipmentModel.COUNTRYViewModel> GetCountryDetails(COUNTRYViewModel cmd)
        {
            List<ShipmentModel.COUNTRYViewModel> listCountry = new List<ShipmentModel.COUNTRYViewModel>();
            try
            {
                SqlParameter[] param = {
                   new SqlParameter("@guid", cmd.Guid),
                    new SqlParameter("@Name", cmd.Name),
                    new SqlParameter("@Code", cmd.Code),
                    new SqlParameter("@ISOCode", cmd.ISOCode),

                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetCountryDetail_list", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listCountry.Add(new ShipmentModel.COUNTRYViewModel
                    {
                        Guid = (System.Guid)(dr["Guid"]),
                        Code = Convert.ToString(dr["Code"]),
                        Name = Convert.ToString(dr["Name"]),
                        ISOCode = Convert.ToString(dr["ISOCode"]),
                        Currency = Convert.ToString(dr["Currency"]),
                        Language = Convert.ToString(dr["Language"]),
                        //Currency_Guid = (System.Guid)(dr["Currency_Guid"]),
                        Currency_Guid = dr["Currency_Guid"] != DBNull.Value ? (System.Guid)(dr["Currency_Guid"]) : Guid.Empty,
                        // Langauge_Guid = (System.Guid)(dr["Language_Guid"]),
                        Langauge_Guid = dr["Langauge_Guid"] != DBNull.Value ? (System.Guid)(dr["Langauge_Guid"]) : Guid.Empty,
                        UOM_Guid = dr["UOM_Guid"] != DBNull.Value ? (System.Guid)(dr["UOM_Guid"]) : Guid.Empty,

                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listCountry;
        }

        public string InsertCountryData(COUNTRYViewModel obj)
        {
            var result = "";
            try
            {
                //SqlParameter Out = new SqlParameter("@Guid", SqlDbType.UniqueIdentifier);
                //Out.Direction = ParameterDirection.Output;               
                SqlParameter[] param = {
                    new SqlParameter("@Guid", obj.Guid),
                    new SqlParameter("@Name", obj.Name) ,
                    new SqlParameter("@Code",obj.Code) ,
                    new SqlParameter("@ISOCode", obj.ISOCode) ,
                    new SqlParameter("@Currency_Guid",obj.Currency_Guid),
                    new SqlParameter("@DefaultUOM_Guid",obj.UOM_Guid),
                    new SqlParameter("@Language_Guid",obj.Langauge_Guid),
                    new SqlParameter("@CreatedUser",obj.CreatedUser)
                };

                result = _dbConn.GetExecuteScalarForROUDT("usp_InsertTblCountry", param);
            }
            catch (Exception ex)
            {

            }
            return result;

        }
        #endregion

        #region-----------State------------
        public List<ShipmentModel.StateViewModel> GetStateDetails(StateViewModel cmd)
        {
            List<ShipmentModel.StateViewModel> listState = new List<ShipmentModel.StateViewModel>();
            try
            {
                SqlParameter[] param = {
                   new SqlParameter("@guid", cmd.Guid),
                    new SqlParameter("@CountryName", cmd.Country),
                    new SqlParameter("@Name", cmd.StateName),
                    new SqlParameter("@Code", cmd.StateCode),
                     new SqlParameter("@Country_Guid", cmd.Country_Guid),

                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetStateDetail_list", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listState.Add(new ShipmentModel.StateViewModel
                    {
                        Guid = (System.Guid)(dr["Guid"]),
                        Country = Convert.ToString(dr["Country"]),
                        StateName = Convert.ToString(dr["StateName"]),
                        StateCode = Convert.ToString(dr["StateCode"]),
                        Country_Guid = (System.Guid)(dr["Country_Guid"])
                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listState;
        }

        public List<ShipmentModel.StateViewModel> GetState(string Country_Guid)
        {
            List<ShipmentModel.StateViewModel> listState = new List<ShipmentModel.StateViewModel>();
            try
            {
                SqlParameter[] param = {
                   new SqlParameter("@Country_Guid", Country_Guid) };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetStateByCountry", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listState.Add(new ShipmentModel.StateViewModel
                    {
                        Guid = (System.Guid)(dr["guid"]),
                        Name = Convert.ToString(dr["name"]),

                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listState;
        }

        public List<ShipmentModel.StateViewModel> GetStateDOM(string Country_Guid)
        {
            List<ShipmentModel.StateViewModel> listState = new List<ShipmentModel.StateViewModel>();
            try
            {
                SqlParameter[] param = {
                   new SqlParameter("@Country_Guid", "c24dd380-ebb1-4c4f-a6d8-3dabdd56e0ee") };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetStateByCountry", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listState.Add(new ShipmentModel.StateViewModel
                    {
                        Guid = (System.Guid)(dr["guid"]),
                        Name = Convert.ToString(dr["name"]),

                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listState;
        }

        public List<ShipmentModel.CityViewModel> GetCity(string State_Guid)
        {
            List<ShipmentModel.CityViewModel> listState = new List<ShipmentModel.CityViewModel>();
            try
            {
                SqlParameter[] param = {
                   new SqlParameter("@State_Guid", State_Guid) };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetCityByState", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listState.Add(new ShipmentModel.CityViewModel
                    {
                        guid = (System.Guid)(dr["guid"]),
                        name = Convert.ToString(dr["name"]),

                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listState;
        }

        public string InsertStateData(StateViewModel obj)
        {
            var result = "";
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@GUID", obj.Guid),
                    new SqlParameter("@Country_Guid", obj.Country_Guid) ,
                    new SqlParameter("@StateName",obj.StateName) ,
                    new SqlParameter("@StateCode", obj.StateCode) ,
                    new SqlParameter("@CreatedUser",obj.CreatedUser)
                };

                result = _dbConn.GetExecuteScalarForROUDT("usp_InsUpdTblState", param);
            }
            catch (Exception ex)
            {

            }
            return result;

        }

        #endregion

        #region-----------City------------
        public List<ShipmentModel.CITYViewModel> GetCityDetails(CITYViewModel cmd)
        {
            List<ShipmentModel.CITYViewModel> listCity = new List<ShipmentModel.CITYViewModel>();
            try
            {
                SqlParameter[] param = {
                   new SqlParameter("@guid", cmd.Guid),
                    new SqlParameter("@Country_Guid", cmd.Country_Guid),
                    new SqlParameter("@State_Guid", cmd.State_Guid),
                    new SqlParameter("@CityName", cmd.City),

                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetCityDetail_list", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listCity.Add(new ShipmentModel.CITYViewModel
                    {
                        Guid = (System.Guid)(dr["guid"]),
                        Country = Convert.ToString(dr["CountryName"]),
                        State = Convert.ToString(dr["StateName"]),
                        City = Convert.ToString(dr["CityName"]),
                        Country_Guid = dr["Country_Guid"] == DBNull.Value ? new Guid() : (Guid)(dr["Country_Guid"]),
                        State_Guid = dr["State_Guid"] == DBNull.Value ? new Guid() : (Guid)(dr["State_Guid"]),
                        AirportCode = Convert.ToString(dr["AirportCode"])
                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listCity;
        }

        public string InsertCityData(CITYViewModel obj)
        {
            var result = "";
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@GUID", obj.Guid),
                    new SqlParameter("@Country_Guid", obj.Country_Guid) ,
                    new SqlParameter("@State_Guid",obj.State_Guid) ,
                    new SqlParameter("@CityName", obj.City) ,
                    new SqlParameter("@CreatedUser",obj.CreatedUser),
                    new SqlParameter("@AirportCode",obj.CreatedUser)
                };
                result = _dbConn.GetExecuteScalarForROUDT("usp_InsUpdTblCity", param);
            }
            catch (Exception ex)
            {
            }
            return result;

        }

        #endregion

        #region------------Flight----------

        public List<ShipmentModel.FlightViewModel> GetFlightDetails(FlightViewModel cmd)
        {
            List<ShipmentModel.FlightViewModel> listFlight = new List<ShipmentModel.FlightViewModel>();
            try
            {
                SqlParameter[] param = {
                   new SqlParameter("@guid", cmd.FlightGuid),
                    new SqlParameter("@FlightNo", cmd.FlightNo),
                    new SqlParameter("@FromAirport", cmd.FromAirport),
                    new SqlParameter("@ToAirport", cmd.ToAirport),
                    new SqlParameter("@FromCity", cmd.FromCity),
                   new SqlParameter("@ToCity", cmd.ToCity),
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetFlightDetail_list", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listFlight.Add(new ShipmentModel.FlightViewModel
                    {
                        FlightGuid = (System.Guid)(dr["Flight_Guid"]),
                        AirlineGuid = (System.Guid)(dr["AirlineGuid"]),
                        fromCountry_guid = (System.Guid)(dr["fromCountry_guid"]),
                        toCountry_guid = (System.Guid)(dr["toCountry_guid"]),
                        fromAirport_guid = (System.Guid)(dr["fromAirport_guid"]),
                        toAirport_guid = (System.Guid)(dr["toAirport_guid"]),
                        FlightNo = Convert.ToString(dr["FlightNo"]),
                        FromAirport = Convert.ToString(dr["FromAirPort"]),
                        ToAirport = Convert.ToString(dr["ToAirPort"]),
                        FromCity = Convert.ToString(dr["FromCity"]),
                        ToCity = Convert.ToString(dr["ToCity"]),
                        DepartureTime = Convert.ToString(dr["Departuretime"]),
                        ArrivalTime = Convert.ToString(dr["Arrivaltime"]),

                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listFlight;
        }

        public List<ShipmentModel.CountryViewModel> GetCountry()
        {
            List<ShipmentModel.CountryViewModel> listCountry = new List<ShipmentModel.CountryViewModel>();
            try
            {
                SqlParameter[] param = { new SqlParameter() };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetCountries");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listCountry.Add(new ShipmentModel.CountryViewModel
                    {
                        guid = (System.Guid)(dr["guid"]),
                        name = Convert.ToString(dr["name"]),

                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listCountry;
        }

        public List<ShipmentModel.AirPortViewModel> GetAirport(string country_guid)
        {
            List<ShipmentModel.AirPortViewModel> listAirport = new List<ShipmentModel.AirPortViewModel>();
            try
            {
                SqlParameter[] param = {
                   new SqlParameter("@guid", country_guid) };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetAirports", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listAirport.Add(new ShipmentModel.AirPortViewModel
                    {
                        guid = (System.Guid)(dr["guid"]),
                        name = Convert.ToString(dr["name"]),

                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listAirport;
        }

        public List<ShipmentModel.AirPortViewModel> GetAirportByCountry(string country_guid)
        {

            List<ShipmentModel.AirPortViewModel> listcommodity = new List<ShipmentModel.AirPortViewModel>();
            try
            {

                SqlParameter[] param = { new SqlParameter("@country_guid", country_guid) };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetAirportByCountry", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodity.Add(new ShipmentModel.AirPortViewModel
                    {
                        guid = (System.Guid)(dr["guid"]),
                        name = Convert.ToString(dr["airportname"])
                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listcommodity;
        }

        public List<ShipmentModel.AirLineViewModel> GetAirLine()
        {
            List<ShipmentModel.AirLineViewModel> listAirline = new List<ShipmentModel.AirLineViewModel>();
            try
            {
                SqlParameter[] param = { new SqlParameter() };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetAirlines");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listAirline.Add(new ShipmentModel.AirLineViewModel
                    {
                        guid = (System.Guid)(dr["guid"]),
                        name = Convert.ToString(dr["name"]),

                    });
                }
            }
            catch (Exception ex)
            {

            }
            return listAirline;
        }

        public List<ShipmentModel.CityViewModel> GetFromCity(string airport_guid)
        {
            List<ShipmentModel.CityViewModel> listCities = new List<ShipmentModel.CityViewModel>();
            try
            {
                SqlParameter[] param = {
                   new SqlParameter("@guid", airport_guid) };
                //SqlParameter[] param = { new SqlParameter() };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetFromCities");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listCities.Add(new ShipmentModel.CityViewModel
                    {
                        guid = (System.Guid)(dr["guid"]),
                        name = Convert.ToString(dr["name"]),

                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listCities;
        }

        public List<ShipmentModel.CityViewModel> GetToCity(string airport_guid)
        {
            List<ShipmentModel.CityViewModel> listCities = new List<ShipmentModel.CityViewModel>();
            try
            {
                SqlParameter[] param = {
                   new SqlParameter("@guid", airport_guid) };
                //SqlParameter[] param = { new SqlParameter() };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetToCities");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listCities.Add(new ShipmentModel.CityViewModel
                    {
                        guid = (System.Guid)(dr["guid"]),
                        name = Convert.ToString(dr["name"]),

                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listCities;
        }

        public string InsertFlightDetail(FlightViewModel obj)
        {
            var result = "";
            DateTime CreatedDate = Convert.ToDateTime(DateTime.Now.ToString("HH:mm:ss"), System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
            try
            {
                //SqlParameter Out = new SqlParameter("@Guid", SqlDbType.UniqueIdentifier);
                //Out.Direction = ParameterDirection.Output;               
                SqlParameter[] param = {
                    new SqlParameter("@Guid", obj.FlightGuid),
                                            new SqlParameter("@airline_guid", obj.AirlineGuid),
                                            new SqlParameter("@flightno",obj.FlightNo) ,
                                            new SqlParameter("@fromairport_guid", obj.fromAirport_guid),
                                            new SqlParameter("@toairport_guid",obj.toAirport_guid),
                                            new SqlParameter("@departuretime",obj.DepartureTime),
                                            new SqlParameter("@arrivaltime",obj.ArrivalTime),
                                            new SqlParameter("@CreatedDate",CreatedDate),
                                            new SqlParameter("@CreatedUser",obj.AddedByUser)

                                           };

                result = _dbConn.GetExecuteScalarForROUDT("usp_InsertTblFlightDetails", param);
            }
            catch (Exception ex)
            {

            }
            return result;

        }

        #endregion

        #region---------Commodity---------
        public List<ShipmentModel.CommodityModel> GetCommodity(CommodityModel cmd)
        {
            List<ShipmentModel.CommodityModel> listcommodity = new List<ShipmentModel.CommodityModel>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@guid", cmd.guid),
                    new SqlParameter("@Code", cmd.Code),
                    new SqlParameter("@Description", cmd.description),
                     new SqlParameter("@CommodityGroup", cmd.CommodityGroup),
                      new SqlParameter("@CommodityType", cmd.CommodityType),


                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetCommodityDetails", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodity.Add(new ShipmentModel.CommodityModel
                    {
                        guid = (System.Guid)(dr["Guid"]),
                        Code = Convert.ToString(dr["Code"]),
                        description = Convert.ToString(dr["Description"]),
                        CommodityGroup_Guid = dr["CommodityGroup_Guid"] != DBNull.Value ? (System.Guid)(dr["CommodityGroup_Guid"]) : Guid.Empty,
                        CommodityGroup = Convert.ToString(dr["CommodityGroup"]),
                        CommodityType_Guid = dr["CommodityType_Guid"] != DBNull.Value ? (System.Guid)(dr["CommodityType_Guid"]) : Guid.Empty,
                        CommodityType = Convert.ToString(dr["CommodityType"]),
                        GlobalCommodity_Guid = dr["GlobalCommodity_Guid"] != DBNull.Value ? (System.Guid)(dr["GlobalCommodity_Guid"]) : Guid.Empty,
                        GlobalCode = Convert.ToString(dr["GlobalCode"]),
                        UOM_Guid = dr["UOM_Guid"] != DBNull.Value ? (System.Guid)(dr["UOM_Guid"]) : Guid.Empty,
                        UOM = Convert.ToString(dr["UOM"]),
                        Currency_Guid = dr["Currency_Guid"] != DBNull.Value ? (System.Guid)(dr["Currency_Guid"]) : Guid.Empty,
                        Currency = Convert.ToString(dr["Currency"]),
                        Refiner_guid = dr["Refiner_guid"] != DBNull.Value ? (System.Guid)(dr["Refiner_guid"]) : Guid.Empty,
                        Refiner = Convert.ToString(dr["Refiner"]),
                        Denomination_Guid = dr["Denomination_Guid"] != DBNull.Value ? (System.Guid)(dr["Denomination_Guid"]) : Guid.Empty,
                        Denomination = Convert.ToString(dr["Denomination"]),
                        FaceValue = Convert.ToDecimal(dr["FaceValue"]),
                        EstimatedValue = Convert.ToDecimal(dr["EstimatedValue"]),
                        Assay = Convert.ToDecimal(dr["Assay"]),
                        Weight = Convert.ToDecimal(dr["Weight"]),
                        Height = Convert.ToDecimal(dr["Height"]),
                        Length = Convert.ToDecimal(dr["Length"]),
                        Width = Convert.ToDecimal(dr["Width"]),


                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listcommodity;
        }

        public string InsertCommodityData(CommodityModel obj)
        {
            var result = "";
            DateTime CreatedDate = Convert.ToDateTime(DateTime.Now.ToString("HH:mm:ss"), System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@Guid", obj.guid),
                                                   //new SqlParameter("@NAME", obj.Name),
                                                    new SqlParameter("@Code", obj.Code) ,
                                                    new SqlParameter("@DESCRIPTION",obj.description) ,
                                                    new SqlParameter("@CommodityGroup_Guid", obj.CommodityGroup_Guid) ,
                                                    new SqlParameter("@CommodityType_Guid", obj.CommodityType_Guid),
                                                    new SqlParameter("@GlobalCommodity_Guid",obj.GlobalCommodity_Guid),
                                                     new SqlParameter("@Currency_Guid", obj.Currency_Guid),
                                                    new SqlParameter("@Denomination_Guid", obj.Denomination_Guid),
                                                    new SqlParameter("@Refiner_Guid", obj.Refiner_guid),
                                                    new SqlParameter("@UOM_Guid", obj.UOM_Guid),
                                                    new SqlParameter("@FaceValue", obj.FaceValue),
                                                    new SqlParameter("@EstimatedValue", obj.EstimatedValue),
                                                    new SqlParameter("@Assay", obj.Assay),
                                                    new SqlParameter("@Height", obj.Height),
                                                    new SqlParameter("@Length", obj.Length),
                                                    new SqlParameter("@Width", obj.Width),
                                                    new SqlParameter("@Weight", obj.Weight),
                                            new SqlParameter("@CreatedDate",CreatedDate),
                                            new SqlParameter("@CreatedUser",obj.CreatedUser)
                                           };

                result = _dbConn.GetExecuteScalarForROUDT("usp_InsertTblCommodity", param);
            }
            catch (Exception ex)
            {

            }
            return result;

        }

        public List<ShipmentModel.ShipDetailModel.CommodityTypeViewModel> GetNewCommodityType(string commoditygroup_Guid)
        {
            // string Guid = "CC80278D-DD37-4372-8BF5-0D0B2CDF90E7";
            List<ShipmentModel.ShipDetailModel.CommodityTypeViewModel> listcommodity = new List<ShipmentModel.ShipDetailModel.CommodityTypeViewModel>();
            try
            {

                SqlParameter[] param = { new SqlParameter("@commoditygroup_Guid", commoditygroup_Guid) };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetCommodityByType", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodity.Add(new ShipmentModel.ShipDetailModel.CommodityTypeViewModel
                    {
                        guid = (System.Guid)(dr["guid"]),
                        name = Convert.ToString(dr["name"])
                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listcommodity;
        }

        //public List<ShipmentModel.ShipDetailModel.CommodityTypeViewModel> GetNewCommodityType()
        //{
        //    List<ShipmentModel.ShipDetailModel.CommodityTypeViewModel> listcommodityType = new List<ShipmentModel.ShipDetailModel.CommodityTypeViewModel>();
        //    try
        //    {
        //        SqlParameter[] param = { new SqlParameter() };
        //        ds = _dbConn.GetStoreProcedureScalarResult("usp_GetCommodityTypeList");
        //        dt = ds.Tables[0];
        //        foreach (DataRow dr in dt.Rows)
        //        {
        //            listcommodityType.Add(new ShipmentModel.ShipDetailModel.CommodityTypeViewModel
        //            {
        //                guid = (System.Guid)(dr["guid"]),
        //                name = Convert.ToString(dr["name"])

        //            });
        //        }
        //    }
        //    catch (Exception ex)
        //    {

        //    }

        //    return listcommodityType;
        //}

        public List<ShipmentModel.GlobalCommodityViewModel> GetGlobalCommodity()
        {
            List<ShipmentModel.GlobalCommodityViewModel> listGlobalcommodity = new List<ShipmentModel.GlobalCommodityViewModel>();
            try
            {
                SqlParameter[] param = { new SqlParameter() };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetGlobalCommodityList");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listGlobalcommodity.Add(new ShipmentModel.GlobalCommodityViewModel
                    {
                        guid = (System.Guid)(dr["guid"]),
                        name = Convert.ToString(dr["name"])

                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listGlobalcommodity;
        }

        public List<ShipmentModel.RefineryViewModel> GetRefinery()
        {
            List<ShipmentModel.RefineryViewModel> listRefinery = new List<ShipmentModel.RefineryViewModel>();
            try
            {
                SqlParameter[] param = { new SqlParameter() };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetRefineryList");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listRefinery.Add(new ShipmentModel.RefineryViewModel
                    {
                        Guid = (System.Guid)(dr["guid"]),
                        Name = Convert.ToString(dr["Description"])

                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listRefinery;
        }

        #endregion

        #region---------CommodityUOM---------
        public List<ShipmentModel.CommodityUOMViewModel> GetCommodityUOM(CommodityUOMViewModel cmd)
        {
            List<ShipmentModel.CommodityUOMViewModel> listcommodityUOM = new List<ShipmentModel.CommodityUOMViewModel>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@guid", cmd.guid),
                    new SqlParameter("@Name", cmd.name),
                    new SqlParameter("@Code", cmd.code),
                    new SqlParameter("@Description", cmd.description),


                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetCommodityUOM", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodityUOM.Add(new ShipmentModel.CommodityUOMViewModel
                    {
                        guid = (System.Guid)(dr["guid"]),
                        code = Convert.ToString(dr["Code"]),
                        name = Convert.ToString(dr["Name"]),
                        description = Convert.ToString(dr["Description"]),

                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listcommodityUOM;
        }

        public string InsertCommodityUOMData(CommodityUOMViewModel obj)
        {
            var result = "";
            DateTime CreatedDate = Convert.ToDateTime(DateTime.Now.ToString("HH:mm:ss"), System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@Guid", obj.guid),
                                            new SqlParameter("@Name", obj.name) ,
                                            new SqlParameter("@Code",obj.code) ,
                                            new SqlParameter("@Description", obj.description),
                                            new SqlParameter("@CreatedDate",CreatedDate),
                                            new SqlParameter("@CreatedUser",obj.CreatedUser)
                                           };

                result = _dbConn.GetExecuteScalarForROUDT("usp_InsertTblCommodityUOM", param);
            }
            catch (Exception ex)
            {

            }
            return result;

        }

        #endregion

        #region----CommodityGroup------------

        public List<ShipmentModel.ShipDetailModel.CommodityGroupBaseUOMView> GetNewCommodityBaseUOM()
        {
            List<ShipmentModel.ShipDetailModel.CommodityGroupBaseUOMView> listcommodityBaseUOM = new List<ShipmentModel.ShipDetailModel.CommodityGroupBaseUOMView>();
            try
            {
                SqlParameter[] param = { new SqlParameter() };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetCommodityBaseUOM");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodityBaseUOM.Add(new ShipmentModel.ShipDetailModel.CommodityGroupBaseUOMView
                    {
                        guid = (System.Guid)(dr["guid"]),
                        name = Convert.ToString(dr["name"]),

                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listcommodityBaseUOM;
        }

        public List<ShipmentModel.ShipDetailModel.CommodityGroupViewModel> GetCommodityGroup(ShipmentModel.ShipDetailModel.CommodityGroupViewModel cmd)
        {
            List<ShipmentModel.ShipDetailModel.CommodityGroupViewModel> listcommodityType = new List<ShipmentModel.ShipDetailModel.CommodityGroupViewModel>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@guid", cmd.guid),
                    new SqlParameter("@Name", cmd.name),
                    new SqlParameter("@Code", cmd.code),
                    new SqlParameter("@Description", cmd.description),
                   // new SqlParameter("@CommodityGroup_Guid", cmd.CommodityGroup_Guid),//Need to Add Group Parameters
                   new SqlParameter("@baseUOM_Guid", cmd.baseUOM_Guid),

                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetCommodityGroupDemo", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodityType.Add(new ShipmentModel.ShipDetailModel.CommodityGroupViewModel
                    {
                        guid = (System.Guid)(dr["guid"]),
                        code = Convert.ToString(dr["Code"]),
                        name = Convert.ToString(dr["Name"]),
                        description = Convert.ToString(dr["Description"]),
                        // CommodityGroup_Guid = (System.Guid)(dr["CommodityGroup_Guid"])
                        baseUOM_Guid = dr["baseUOM_Guid"] != DBNull.Value ? (System.Guid)(dr["baseUOM_Guid"]) : Guid.Empty,
                        //baseUOM_Guid = (System.Guid)(dr["baseUOM_Guid"])


                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listcommodityType;
        }

        public string InsertCommodityGroupData(ShipmentModel.ShipDetailModel.CommodityGroupViewModel obj)
        {
            var result = "";
            DateTime CreatedDate = Convert.ToDateTime(DateTime.Now.ToString("HH:mm:ss"), System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
            try
            {
                //SqlParameter Out = new SqlParameter("@Guid", SqlDbType.UniqueIdentifier);
                //Out.Direction = ParameterDirection.Output;               
                SqlParameter[] param = {
                    new SqlParameter("@Guid", obj.guid),
                                            new SqlParameter("@Name", obj.name) ,
                                            new SqlParameter("@Code",obj.code) ,
                                            new SqlParameter("@Description", obj.description) ,
                                            new SqlParameter("@BaseUOM_Guid",obj.baseUOM_Guid),
                                            new SqlParameter("@CreatedDate",CreatedDate),
                                            new SqlParameter("@CreatedUser",obj.CreatedUser)

                                           };

                result = _dbConn.GetExecuteScalarForROUDT("usp_InsertTblCommodityGroup", param);
            }
            catch (Exception ex)
            {

            }
            return result;

        }
        #endregion

        #region---CommodityType-----
        public List<ShipmentModel.ShipDetailModel.CommodityTypeViewModel> GetCommodityType(CommodityTypeViewModel cmd)
        {
            List<ShipmentModel.ShipDetailModel.CommodityTypeViewModel> listcommodityType = new List<ShipmentModel.ShipDetailModel.CommodityTypeViewModel>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@guid", cmd.guid),
                    new SqlParameter("@Name", cmd.name),
                    new SqlParameter("@Code", cmd.code),
                    new SqlParameter("@CommodityGroup_Guid", cmd.CommodityGroup_Guid),

                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetCommodityType", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodityType.Add(new ShipmentModel.ShipDetailModel.CommodityTypeViewModel
                    {
                        guid = (System.Guid)(dr["guid"]),
                        code = Convert.ToString(dr["Code"]),
                        name = Convert.ToString(dr["Name"]),
                        group = Convert.ToString(dr["Group"]),
                        description = Convert.ToString(dr["Description"]),
                        CommodityGroup_Guid = (System.Guid)(dr["CommodityGroup_Guid"])

                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listcommodityType;
        }

        public string InsertCommodityTypeData(CommodityTypeViewModel obj)
        {
            var result = "";
            DateTime CreatedDate = Convert.ToDateTime(DateTime.Now.ToString("HH:mm:ss"), System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
            try
            {
                //SqlParameter Out = new SqlParameter("@Guid", SqlDbType.UniqueIdentifier);
                //Out.Direction = ParameterDirection.Output;               
                SqlParameter[] param = {
                    new SqlParameter("@Guid", obj.guid),
                                            new SqlParameter("@Name", obj.name) ,
                                            new SqlParameter("@Code",obj.code) ,
                                            new SqlParameter("@Description", obj.description) ,
                                            new SqlParameter("@CommodityGroup_Guid",obj.CommodityGroup_Guid),
                                            new SqlParameter("@CreatedDate",CreatedDate),
                                            new SqlParameter("@CreatedUser",obj.CreatedUser)

                                           };

                result = _dbConn.GetExecuteScalarForROUDT("usp_InsertTblCommodityType", param);
            }
            catch (Exception ex)
            {

            }
            return result;

        }

        public List<CommodityTypeSearch> SearchCommodityTypeDetails(CommodityTypeSearch obj)
        {

            List<CommodityTypeSearch> listcommodityType = new List<CommodityTypeSearch>();


            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@Code", obj.Code),
                    new SqlParameter("@Name", obj.Name),
                    new SqlParameter("@Group", obj.Group),

                };
                ds = _dbConn.GetStoreProcedureResult_Dataset("usp_GetCommodityType", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodityType.Add(new CommodityTypeSearch
                    {

                        Code = Convert.ToString(dr["Code"]),
                        Name = Convert.ToString(dr["Name"]),
                        Group = Convert.ToString(dr["CommodityGroup_Guid"])

                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listcommodityType;
        }
        #endregion

        #region---------Currency---------
        public List<ShipmentModel.CurrencyViewModel> GetCurrency(CurrencyViewModel cmd)
        {
            List<ShipmentModel.CurrencyViewModel> listcommodityUOM = new List<ShipmentModel.CurrencyViewModel>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@guid", cmd.guid),
                    new SqlParameter("@Name", cmd.name),
                    new SqlParameter("@Code", cmd.code),
                    new SqlParameter("@Description", cmd.description),


                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetCurrency", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodityUOM.Add(new ShipmentModel.CurrencyViewModel
                    {
                        guid = (System.Guid)(dr["guid"]),
                        code = Convert.ToString(dr["Code"]),
                        name = Convert.ToString(dr["Name"]),
                        description = Convert.ToString(dr["Description"]),


                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listcommodityUOM;
        }

        public string InsertCurrencyData(CurrencyViewModel obj)
        {
            var result = "";
            DateTime CreatedDate = Convert.ToDateTime(DateTime.Now.ToString("HH:mm:ss"), System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@Guid", obj.guid),
                                            new SqlParameter("@Name", obj.name) ,
                                            new SqlParameter("@Code",obj.code) ,
                                            new SqlParameter("@Description", obj.description),
                                            new SqlParameter("@CreatedDate",CreatedDate),
                                            new SqlParameter("@CreatedUser",obj.CreatedUser)
                                           };

                result = _dbConn.GetExecuteScalarForROUDT("usp_InsertTblCurrency", param);
            }
            catch (Exception ex)
            {

            }
            return result;

        }

        #endregion

        #region------------Denomination--------


        public List<ShipmentModel.DenominationViewModel> GetDenomination(DenominationViewModel cmd)
        {
            List<ShipmentModel.DenominationViewModel> listcommodityType = new List<ShipmentModel.DenominationViewModel>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@guid", cmd.guid),
                    new SqlParameter("@Name", cmd.name),
                    new SqlParameter("@Currency", cmd.Currency),
                    new SqlParameter("@Description", cmd.Description),
                    new SqlParameter("@Currency_Guid", cmd.Currency_Guid),

                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetDenomination", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodityType.Add(new ShipmentModel.DenominationViewModel
                    {
                        guid = (System.Guid)(dr["Guid"]),
                        name = Convert.ToString(dr["Name"]),
                        Description = Convert.ToString(dr["Description"]),
                        Value = Convert.ToString(dr["Value"]),
                        Currency = Convert.ToString(dr["Currency"]),
                        Currency_Guid = (System.Guid)(dr["Currency_Guid"])
                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listcommodityType;
        }

        public List<ShipmentModel.CurrencyViewModel> GetCurrency()
        {
            List<ShipmentModel.CurrencyViewModel> listCurrency = new List<ShipmentModel.CurrencyViewModel>();
            try
            {
                SqlParameter[] param = { new SqlParameter() };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetCurrencyList");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listCurrency.Add(new ShipmentModel.CurrencyViewModel
                    {
                        guid = (System.Guid)(dr["guid"]),
                        name = Convert.ToString(dr["name"]),

                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listCurrency;
        }

        public List<ShipmentModel.LanguageViewModel> GetLanguage()
        {
            List<ShipmentModel.LanguageViewModel> listLanguage = new List<ShipmentModel.LanguageViewModel>();
            try
            {
                SqlParameter[] param = { new SqlParameter() };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetLanguageList");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listLanguage.Add(new ShipmentModel.LanguageViewModel
                    {
                        guid = (System.Guid)(dr["guid"]),
                        name = Convert.ToString(dr["name"]),

                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listLanguage;
        }

        public string InsertDenominationData(DenominationViewModel obj)
        {
            var result = "";
            DateTime CreatedDate = Convert.ToDateTime(DateTime.Now.ToString("HH:mm:ss"), System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
            try
            {
                //SqlParameter Out = new SqlParameter("@Guid", SqlDbType.UniqueIdentifier);
                //Out.Direction = ParameterDirection.Output;               
                SqlParameter[] param = {
                    new SqlParameter("@Guid", obj.guid),
                                            new SqlParameter("@Name", obj.name) ,
                                            new SqlParameter("@Description",obj.Description) ,
                                            new SqlParameter("@Value", obj.Value) ,
                                            new SqlParameter("@Currency", obj.Currency),
                                            new SqlParameter("@Currency_Guid",obj.Currency_Guid),
                                            new SqlParameter("@CreatedDate",CreatedDate),
                                            new SqlParameter("@CreatedUser",obj.CreatedUser)

                                           };

                result = _dbConn.GetExecuteScalarForROUDT("usp_InsertTblDenomination", param);
            }
            catch (Exception ex)
            {

            }
            return result;

        }

        #endregion

        #region----------NoteIssuingBank-------------

        public List<ShipmentModel.NoteIssuingBankViewModel> GetNoteIssuingBank(NoteIssuingBankViewModel cmd)
        {
            List<ShipmentModel.NoteIssuingBankViewModel> listcommodityType = new List<ShipmentModel.NoteIssuingBankViewModel>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@guid", cmd.Guid),
                    new SqlParameter("@Name", cmd.Name),
                    new SqlParameter("@Code", cmd.Code),
                    new SqlParameter("@Currency", cmd.Currency),
                    new SqlParameter("@Description", cmd.Description),
                    new SqlParameter("@Currency_Guid", cmd.Currency_Guid),

                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetNoteIssuingBank", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodityType.Add(new ShipmentModel.NoteIssuingBankViewModel
                    {
                        Guid = (System.Guid)(dr["Guid"]),
                        Code = Convert.ToString(dr["Code"]),
                        Name = Convert.ToString(dr["Name"]),
                        Description = Convert.ToString(dr["Description"]),
                        Currency = Convert.ToString(dr["Currency"]),
                        Currency_Guid = (System.Guid)(dr["Currency_Guid"])
                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listcommodityType;
        }

        //public List<ShipmentModel.CurrencyViewModel> GetCurrency()
        //{
        //    List<ShipmentModel.CurrencyViewModel> listDenomination = new List<ShipmentModel.CurrencyViewModel>();
        //    try
        //    {
        //        SqlParameter[] param = { new SqlParameter() };
        //        ds = _dbConn.GetStoreProcedureScalarResult("usp_GetCurrencyList");
        //        dt = ds.Tables[0];
        //        foreach (DataRow dr in dt.Rows)
        //        {
        //            listDenomination.Add(new ShipmentModel.CurrencyViewModel
        //            {
        //                guid = (System.Guid)(dr["guid"]),
        //                name = Convert.ToString(dr["name"]),

        //            });
        //        }
        //    }
        //    catch (Exception ex)
        //    {

        //    }

        //    return listDenomination;
        //}

        public string InsertNoteIssuingBankData(NoteIssuingBankViewModel obj)
        {
            var result = "";
            DateTime CreatedDate = Convert.ToDateTime(DateTime.Now.ToString("HH:mm:ss"), System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
            try
            {
                //SqlParameter Out = new SqlParameter("@Guid", SqlDbType.UniqueIdentifier);
                //Out.Direction = ParameterDirection.Output;               
                SqlParameter[] param = {
                    new SqlParameter("@Guid", obj.Guid),
                                            new SqlParameter("@Name", obj.Name) ,
                                            new SqlParameter("@Code",obj.Code) ,
                                            new SqlParameter("@Description", obj.Description) ,
                                            new SqlParameter("@Currency",obj.Currency),
                                            new SqlParameter("@Currency_Guid",obj.Currency_Guid),
                                            new SqlParameter("@CreatedDate",CreatedDate),
                                            new SqlParameter("@CreatedUser",obj.CreatedUser)

                                           };

                result = _dbConn.GetExecuteScalarForROUDT("usp_InsertTblNoteIssuingBank", param);
            }
            catch (Exception ex)
            {

            }
            return result;

        }

        #endregion

        #region----------NoteSeries-------------

        public List<ShipmentModel.NoteSeriesViewModel> GetNoteSeries(NoteSeriesViewModel cmd)
        {
            List<ShipmentModel.NoteSeriesViewModel> listcommodityType = new List<ShipmentModel.NoteSeriesViewModel>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@guid", cmd.Guid),
                    new SqlParameter("@Name", cmd.Name),
                    new SqlParameter("@Code", cmd.Code),
                     new SqlParameter("@Description", cmd.Description),
                    new SqlParameter("@Currency", cmd.Currency),
                    new SqlParameter("@Denomination", cmd.Denomination),
                   new SqlParameter("@Denomination_Guid", cmd.Denomination_Guid),
                    new SqlParameter("@Currency_Guid", cmd.Currency_Guid),

                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetNoteSeries", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodityType.Add(new ShipmentModel.NoteSeriesViewModel
                    {
                        Guid = (System.Guid)(dr["Guid"]),
                        Code = Convert.ToString(dr["Code"]),
                        Name = Convert.ToString(dr["Name"]),
                        Description = Convert.ToString(dr["Description"]),
                        Currency = Convert.ToString(dr["Currency"]),
                        Currency_Guid = (System.Guid)(dr["Currency_Guid"]),
                        Denomination = Convert.ToString(dr["Denomination"]),
                        Denomination_Guid = (System.Guid)(dr["Denomination_Guid"]),
                        SeriesYear = Convert.ToString(dr["SeriesYear"]),
                        ExpiredDate = Convert.ToString(dr["ExpiredDate"])
                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listcommodityType;
        }

        public List<ShipmentModel.DenominationViewModel> GetDenomination()
        {
            List<ShipmentModel.DenominationViewModel> listDenomination = new List<ShipmentModel.DenominationViewModel>();
            try
            {
                SqlParameter[] param = { new SqlParameter() };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetDenominationList");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listDenomination.Add(new ShipmentModel.DenominationViewModel
                    {
                        guid = (System.Guid)(dr["guid"]),
                        name = Convert.ToString(dr["name"]),

                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listDenomination;
        }

        public string InsertNoteSeriesData(NoteSeriesViewModel obj)
        {
            var result = "";
            DateTime CreatedDate = Convert.ToDateTime(DateTime.Now.ToString("HH:mm:ss"), System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
            try
            {
                //SqlParameter Out = new SqlParameter("@Guid", SqlDbType.UniqueIdentifier);
                //Out.Direction = ParameterDirection.Output;               
                SqlParameter[] param = {
                    new SqlParameter("@Guid", obj.Guid),
                                            new SqlParameter("@Name", obj.Name) ,
                                            new SqlParameter("@Code",obj.Code) ,
                                            new SqlParameter("@Description", obj.Description) ,
                                            new SqlParameter("@Currency",obj.Currency),
                                            new SqlParameter("@Denomination",obj.Denomination),
                                            new SqlParameter("@Currency_Guid",obj.Currency_Guid),
                                            new SqlParameter("@Denomination_Guid",obj.Denomination_Guid),
                                            new SqlParameter("@SeriesYear",obj.SeriesYear),
                                            new SqlParameter("@ExpiredDate",obj.ExpiredDate),
                                            new SqlParameter("@CreatedDate",CreatedDate),
                                            new SqlParameter("@CreatedUser",obj.CreatedUser)

                                           };

                result = _dbConn.GetExecuteScalarForROUDT("usp_InsertTblNoteSeries", param);
            }
            catch (Exception ex)
            {

            }
            return result;

        }

        #endregion

        #region---------Package Type---------
        public List<ShipmentModel.PackageTypeViewModel> GetPackageType(PackageTypeViewModel cmd)
        {
            List<ShipmentModel.PackageTypeViewModel> listcommodityUOM = new List<ShipmentModel.PackageTypeViewModel>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@guid", cmd.Guid),
                    new SqlParameter("@Name", cmd.Name),
                    new SqlParameter("@Code", cmd.Code),
                    new SqlParameter("@Unitvalue", cmd.Unitvalue),
                     new SqlParameter("@Description", cmd.Description),


                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetPackageType", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodityUOM.Add(new ShipmentModel.PackageTypeViewModel
                    {
                        Guid = (System.Guid)(dr["guid"]),
                        Code = Convert.ToString(dr["Code"]),
                        Name = Convert.ToString(dr["Name"]),
                        Unitvalue = Convert.ToString(dr["UnitValue"]),
                        Description = Convert.ToString(dr["Description"]),

                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listcommodityUOM;
        }

        public string InsertPackageTypeData(PackageTypeViewModel obj)
        {
            var result = "";
            DateTime CreatedDate = Convert.ToDateTime(DateTime.Now.ToString("HH:mm:ss"), System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@Guid", obj.Guid),
                                            new SqlParameter("@Name", obj.Name) ,
                                            new SqlParameter("@Code",obj.Code) ,
                                             new SqlParameter("@Unitvalue",obj.Unitvalue),
                                            new SqlParameter("@Description", obj.Description),
                                            new SqlParameter("@CreatedDate",CreatedDate),
                                            new SqlParameter("@CreatedUser",obj.CreatedUser)
                                           };

                result = _dbConn.GetExecuteScalarForROUDT("usp_InsertTblPackageType", param);
            }
            catch (Exception ex)
            {

            }
            return result;

        }

        #endregion

        #region---------Refinery---------


        public List<ShipmentModel.RefineryViewModel> GetRefinery(RefineryViewModel cmd)
        {
            List<ShipmentModel.RefineryViewModel> listRefinery = new List<ShipmentModel.RefineryViewModel>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@guid", cmd.Guid),
                    new SqlParameter("@Name", cmd.Name),
                    new SqlParameter("@Code", cmd.Code),
                     new SqlParameter("@Description", cmd.Description),
                     new SqlParameter("@Country_Guid", cmd.Country_Guid),


                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetRefinery", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listRefinery.Add(new ShipmentModel.RefineryViewModel
                    {
                        Guid = (System.Guid)(dr["guid"]),
                        Code = Convert.ToString(dr["Code"]),
                        Name = Convert.ToString(dr["Name"]),
                        Description = Convert.ToString(dr["Description"]),
                        Country = Convert.ToString(dr["Country"]),
                        Country_Guid = (System.Guid)(dr["Country_Guid"]),

                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listRefinery;
        }

        public List<ShipmentModel.CountryViewModel> GetConutryList()
        {
            List<ShipmentModel.CountryViewModel> listCountry = new List<ShipmentModel.CountryViewModel>();
            try
            {
                SqlParameter[] param = { new SqlParameter() };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetCountryList");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listCountry.Add(new ShipmentModel.CountryViewModel
                    {
                        guid = (System.Guid)(dr["guid"]),
                        name = Convert.ToString(dr["name"]),

                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listCountry;
        }

        public string InsertRefineryData(RefineryViewModel obj)
        {
            var result = "";
            DateTime CreatedDate = Convert.ToDateTime(DateTime.Now.ToString("HH:mm:ss"), System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@Guid", obj.Guid),
                                            new SqlParameter("@Code",obj.Code),
                                            new SqlParameter("@Description", obj.Description),
                                            new SqlParameter("@Country", obj.Country),
                                            new SqlParameter("@Country_Guid", obj.Country_Guid),
                                            new SqlParameter("@CreatedDate",CreatedDate),
                                            new SqlParameter("@CreatedUser",obj.CreatedUser)
                                           };

                result = _dbConn.GetExecuteScalarForROUDT("usp_InsertTblRefinery", param);
            }
            catch (Exception ex)
            {

            }
            return result;

        }

        #endregion

        #region------------BrinksSite------------

        public List<ShipmentModel.BrinksSiteViewModel> GetBrinksSite(BrinksSiteViewModel cmd)
        {
            List<ShipmentModel.BrinksSiteViewModel> listBrinksSite = new List<ShipmentModel.BrinksSiteViewModel>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@guid", cmd.guid),
                    new SqlParameter("@Country_Guid", cmd.Country_Guid),
                    new SqlParameter("@Site", cmd.Site),
                    new SqlParameter("@Sitecode", cmd.Sitecode),


                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetMasterBrinksSite", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listBrinksSite.Add(new ShipmentModel.BrinksSiteViewModel
                    {
                        guid = (System.Guid)(dr["Guid"]),
                        Sitecode = Convert.ToString(dr["SiteCode"]),
                        Site = Convert.ToString(dr["SiteName"]),
                        TimeZone = Convert.ToString(dr["TimeZone"]),
                        Country = Convert.ToString(dr["CountryName"]),

                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listBrinksSite;
        }

        public string InsertSiteData(BrinksSiteViewModel brinksSiteViewModel)
        {
            var result = "";
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@GUID", brinksSiteViewModel.guid),
                    new SqlParameter("@SiteName",brinksSiteViewModel.Site),
                    new SqlParameter("@SiteCode", brinksSiteViewModel.Sitecode),
                    new SqlParameter("@CIty", brinksSiteViewModel.City),
                    new SqlParameter("@Address", brinksSiteViewModel.Address),
                    new SqlParameter("@MasterCountryName",brinksSiteViewModel.Country)
                    };

                result = _dbConn.GetExecuteScalarForROUDT("usp_InsUpdTblMasterSite", param);
            }
            catch (Exception ex)
            {

            }
            return result;
        }

        public List<CityViewModel> GetCitiesByCountry(string strCountryGuid)
        {
            List<CityViewModel> cityList = new List<CityViewModel>();
            try
            {
                //Guid countryGuid = Guid.Parse(strCountryGuid);
                SqlParameter[] param = {
                    new SqlParameter("@CountryGuid", strCountryGuid)
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetCitylistByCountry", param);
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    cityList = ds.Tables[0].AsEnumerable().Select(c => new CityViewModel
                    {
                        guid = c.Field<Guid>("Guid"),
                        name = c.Field<string>("Name")
                    }).ToList();
                }
            }
            catch (Exception ex)
            {
            }
            return cityList;
        }

        public List<BrinksSiteViewModel> GetBrinksSiteMaster(BrinksSiteViewModel cmd)
        {
            List<BrinksSiteViewModel> listBrinksSite = new List<BrinksSiteViewModel>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@guid", cmd.guid),
                    new SqlParameter("@Country_Guid", cmd.Country_Guid),
                    new SqlParameter("@Site", cmd.Site),
                    new SqlParameter("@Sitecode", cmd.Sitecode)
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetBrinksSiteMaster", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listBrinksSite.Add(new BrinksSiteViewModel
                    {
                        guid = (System.Guid)(dr["Guid"]),
                        Site = Convert.ToString(dr["SiteName"]),
                        Sitecode = Convert.ToString(dr["SiteCode"]),
                        Country_Guid = (Guid)(dr["CountryGuid"]),
                        Country = Convert.ToString(dr["MasterCountryName"]),
                        City = Convert.ToString(dr["City"]),
                        Address = Convert.ToString(dr["Address"]),
                        CityGuid = Convert.ToString(dr["CityGuid"])
                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listBrinksSite;
        }
        #endregion

        #region------------Vault------------

        public List<ShipmentModel.VaultViewModel> GetVault(VaultViewModel cmd)
        {
            List<ShipmentModel.VaultViewModel> listBrinksSite = new List<ShipmentModel.VaultViewModel>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@guid", cmd.guid),
                    new SqlParameter("@VaultName", cmd.VaultName),
                    new SqlParameter("@VaultCode", cmd.VaultCode),
                    new SqlParameter("@VaultType", cmd.VaultType),


                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetBrinksVault", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listBrinksSite.Add(new ShipmentModel.VaultViewModel
                    {
                        guid = (System.Guid)(dr["Guid"]),
                        VaultName = Convert.ToString(dr["VaultName"]),
                        VaultCode = Convert.ToString(dr["VaultCode"]),
                        VaultType = Convert.ToString(dr["VaultType"]),


                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listBrinksSite;
        }
        #endregion

        #region------------Area------------

        public List<ShipmentModel.AreaViewModel> GetArea(AreaViewModel cmd)
        {
            List<ShipmentModel.AreaViewModel> listArea = new List<ShipmentModel.AreaViewModel>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@guid", cmd.Guid),
                    new SqlParameter("@AreaCode", cmd.AreaCode),
                    new SqlParameter("@Vault", cmd.Vault),
                    new SqlParameter("@Description", cmd.Description),
                    new SqlParameter("@Vault_Guid", cmd.Vault_Guid),

                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetArea", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listArea.Add(new ShipmentModel.AreaViewModel
                    {
                        Guid = (System.Guid)(dr["Guid"]),
                        AreaCode = Convert.ToString(dr["AreaCode"]),
                        Description = Convert.ToString(dr["Description"]),
                        Remark = Convert.ToString(dr["Remark"]),
                        Length = Convert.ToDecimal(dr["Length"]),
                        Width = Convert.ToDecimal(dr["Width"]),
                        Height = Convert.ToDecimal(dr["Height"]),
                        Maximum = Convert.ToDecimal(dr["Maximum"]),
                        Vault = Convert.ToString(dr["Vault"]),
                        Vault_Guid = dr["Vault_Guid"] != DBNull.Value ? (System.Guid)(dr["Vault_Guid"]) : Guid.Empty,
                        // Vault_Guid = (System.Guid)(dr["Vault_Guid"]),
                        Site = Convert.ToString(dr["Site"]),
                        Site_Guid = dr["Site_Guid"] != DBNull.Value ? (System.Guid)(dr["Site_Guid"]) : Guid.Empty,
                        // Site_Guid = (System.Guid)(dr["Site_Guid"]),

                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listArea;
        }

        //public List<ShipmentModel.VaultViewModel> GetVault()
        //{
        //    List<ShipmentModel.VaultViewModel> listVault = new List<ShipmentModel.VaultViewModel>();
        //    try
        //    {
        //        SqlParameter[] param = { new SqlParameter() };
        //        ds = _dbConn.GetStoreProcedureScalarResult("usp_GetVaultList");
        //        dt = ds.Tables[0];
        //        foreach (DataRow dr in dt.Rows)
        //        {
        //            listVault.Add(new ShipmentModel.VaultViewModel
        //            {
        //                guid = (System.Guid)(dr["Guid"]),
        //                name = Convert.ToString(dr["Name"]),

        //            });
        //        }
        //    }
        //    catch (Exception ex)
        //    {

        //    }

        //    return listVault;
        //}

        public List<ShipmentModel.VaultViewModel> GetVault(string site_guid)
        {
            List<ShipmentModel.VaultViewModel> listVault = new List<ShipmentModel.VaultViewModel>();
            try
            {
                SqlParameter[] param = {
                   new SqlParameter("@guid", site_guid) };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetVault", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listVault.Add(new ShipmentModel.VaultViewModel
                    {
                        guid = (System.Guid)(dr["Guid"]),
                        name = Convert.ToString(dr["Name"]),

                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listVault;
        }

        public List<ShipmentModel.BrinksSiteViewModel> GetSite()
        {
            List<ShipmentModel.BrinksSiteViewModel> listSite = new List<ShipmentModel.BrinksSiteViewModel>();
            try
            {
                SqlParameter[] param = { new SqlParameter() };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetSiteList");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listSite.Add(new ShipmentModel.BrinksSiteViewModel
                    {
                        guid = (System.Guid)(dr["Guid"]),
                        name = Convert.ToString(dr["Name"]),

                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listSite;
        }

        public string InsertAreaData(AreaViewModel obj)
        {
            var result = "";
            DateTime CreatedDate = Convert.ToDateTime(DateTime.Now.ToString("HH:mm:ss"), System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
            try
            {
                //SqlParameter Out = new SqlParameter("@Guid", SqlDbType.UniqueIdentifier);
                //Out.Direction = ParameterDirection.Output;               
                SqlParameter[] param = {
                    new SqlParameter("@Guid", obj.Guid),
                                            new SqlParameter("@AreaCode", obj.AreaCode) ,
                                            new SqlParameter("@Description",obj.Description) ,
                                            new SqlParameter("@Vault", obj.Vault) ,
                                            new SqlParameter("@Vault_Guid",obj.Vault_Guid),
                                             new SqlParameter("@Site", obj.Site) ,
                                            new SqlParameter("@Site_Guid",obj.Site_Guid),
                                            new SqlParameter("@Remark", obj.Remark) ,
                                            new SqlParameter("@Length", obj.Length) ,
                                            new SqlParameter("@Width", obj.Width) ,
                                            new SqlParameter("@Height", obj.Height) ,
                                            new SqlParameter("@Maximum", obj.Maximum) ,
                                            new SqlParameter("@CreatedDate",CreatedDate),
                                            new SqlParameter("@CreatedUser",obj.CreatedUser)

                                           };

                result = _dbConn.GetExecuteScalarForROUDT("usp_InsertTblArea", param);
            }
            catch (Exception ex)
            {

            }
            return result;

        }

        #endregion

        #region------------Position--------

        public List<ShipmentModel.PositionViewModel> GetPosition(PositionViewModel cmd)
        {
            List<ShipmentModel.PositionViewModel> listcommodityType = new List<ShipmentModel.PositionViewModel>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@guid", cmd.Guid),
                    new SqlParameter("@PositionCode", cmd.PositionCode),
                    new SqlParameter("@Area", cmd.Area),
                    new SqlParameter("@Description", cmd.Description),
                    new SqlParameter("@Area_Guid", cmd.Area_Guid),

                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetPosition", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodityType.Add(new ShipmentModel.PositionViewModel
                    {
                        Guid = (System.Guid)(dr["Guid"]),
                        PositionCode = Convert.ToString(dr["PositionCode"]),
                        Description = Convert.ToString(dr["Description"]),
                        Area = Convert.ToString(dr["Area"]),
                        Area_Guid = (System.Guid)(dr["Area_Guid"]),
                        Remark = Convert.ToString(dr["Remark"]),
                        Length = Convert.ToDecimal(dr["Length"]),
                        Width = Convert.ToDecimal(dr["Width"]),
                        Height = Convert.ToDecimal(dr["Height"]),
                        Maximum = Convert.ToDecimal(dr["Maximum"]),
                        Vault = Convert.ToString(dr["Vault"]),
                        Vault_Guid = (System.Guid)(dr["Vault_Guid"]),
                        Site = Convert.ToString(dr["Site"]),
                        //Site_Guid = (System.Guid)(dr["Site_Guid"]),
                        Site_Guid = dr["Site_Guid"] != DBNull.Value ? (System.Guid)(dr["Site_Guid"]) : Guid.Empty,
                        //Site = Convert.ToString(dr["Site"]),
                        // Site_Guid = (System.Guid)(dr["Site_Guid"]),
                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listcommodityType;
        }

        public List<ShipmentModel.VaultViewModel> GetArea()
        {
            List<ShipmentModel.VaultViewModel> listArea = new List<ShipmentModel.VaultViewModel>();
            try
            {
                SqlParameter[] param = { new SqlParameter() };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetAreaList");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listArea.Add(new ShipmentModel.VaultViewModel
                    {
                        guid = (System.Guid)(dr["Guid"]),
                        name = Convert.ToString(dr["Name"]),

                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listArea;
        }

        public string InsertPositionData(PositionViewModel obj)
        {
            var result = "";
            DateTime CreatedDate = Convert.ToDateTime(DateTime.Now.ToString("HH:mm:ss"), System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
            try
            {
                //SqlParameter Out = new SqlParameter("@Guid", SqlDbType.UniqueIdentifier);
                //Out.Direction = ParameterDirection.Output;               
                SqlParameter[] param = {
                    new SqlParameter("@Guid", obj.Guid),
                                            new SqlParameter("@PositionCode", obj.PositionCode),
                                            new SqlParameter("@Description",obj.Description),
                                            new SqlParameter("@Area", obj.Area) ,
                                            new SqlParameter("@Area_Guid",obj.Area_Guid),
                                             new SqlParameter("@Vault", obj.Vault) ,
                                            new SqlParameter("@Vault_Guid",obj.Vault_Guid),
                                            new SqlParameter("@Site", obj.Site) ,
                                            new SqlParameter("@Site_Guid",obj.Site_Guid),
                                            new SqlParameter("@Remark", obj.Remark) ,
                                            new SqlParameter("@Length", obj.Length) ,
                                            new SqlParameter("@Width", obj.Width) ,
                                            new SqlParameter("@Height", obj.Height) ,
                                            new SqlParameter("@Maximum", obj.Maximum) ,
                                            new SqlParameter("@CreatedDate",CreatedDate),
                                            new SqlParameter("@CreatedUser",obj.CreatedUser)

                                           };

                result = _dbConn.GetExecuteScalarForROUDT("usp_InsertTblPosition", param);
            }
            catch (Exception ex)
            {

            }
            return result;

        }

        #endregion

        #region------------Stack------------

        public List<ShipmentModel.StackViewModel> GetStack(StackViewModel cmd)
        {
            List<ShipmentModel.StackViewModel> listStack = new List<ShipmentModel.StackViewModel>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@guid", cmd.Guid),
                    new SqlParameter("@StackCode", cmd.StackCode),
                    new SqlParameter("@Position", cmd.Position),
                    new SqlParameter("@Description", cmd.Description),
                    new SqlParameter("@Position_Guid", cmd.Position_Guid),

                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetStack", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listStack.Add(new ShipmentModel.StackViewModel
                    {
                        Guid = (System.Guid)(dr["Guid"]),
                        StackCode = Convert.ToString(dr["StackCode"]),
                        Description = Convert.ToString(dr["Description"]),
                        Position = Convert.ToString(dr["Position"]),
                        Position_Guid = (System.Guid)(dr["Position_Guid"]),
                        Remark = Convert.ToString(dr["Remark"]),
                        Length = Convert.ToDecimal(dr["Length"]),
                        Width = Convert.ToDecimal(dr["Width"]),
                        Height = Convert.ToDecimal(dr["Height"]),
                        Maximum = Convert.ToDecimal(dr["Maximum"]),
                        Site = Convert.ToString(dr["Site"]),
                        Site_Guid = (System.Guid)(dr["Site_Guid"]),
                        Area = Convert.ToString(dr["Area"]),
                        Area_Guid = (System.Guid)(dr["AreaGuid"]),

                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listStack;
        }

        public List<ShipmentModel.PositionViewModel> GetPosition()
        {
            List<ShipmentModel.PositionViewModel> listPosition = new List<ShipmentModel.PositionViewModel>();
            try
            {
                SqlParameter[] param = { new SqlParameter() };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetPositionList");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listPosition.Add(new ShipmentModel.PositionViewModel
                    {
                        Guid = (System.Guid)(dr["Guid"]),
                        Name = Convert.ToString(dr["Name"]),

                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listPosition;
        }

        public string InsertStackData(StackViewModel obj)
        {
            var result = "";
            DateTime CreatedDate = Convert.ToDateTime(DateTime.Now.ToString("HH:mm:ss"), System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
            try
            {
                //SqlParameter Out = new SqlParameter("@Guid", SqlDbType.UniqueIdentifier);
                //Out.Direction = ParameterDirection.Output;               
                SqlParameter[] param = {
                    new SqlParameter("@Guid", obj.Guid),
                                          new SqlParameter("@StackCode", obj.StackCode) ,
                                            new SqlParameter("@Description",obj.Description) ,
                                            new SqlParameter("@Position", obj.Position) ,
                                            new SqlParameter("@Position_Guid",obj.Position_Guid),
                                            new SqlParameter("@Area", obj.Area) ,
                                            new SqlParameter("@Area_Guid",obj.Area_Guid),
                                            new SqlParameter("@Vault", obj.Vault) ,
                                            new SqlParameter("@Vault_Guid",obj.Vault_Guid),
                                            new SqlParameter("@Site", obj.Site) ,
                                             new SqlParameter("@Remark", obj.Remark) ,
                                            new SqlParameter("@Length", obj.Length) ,
                                            new SqlParameter("@Width", obj.Width) ,
                                            new SqlParameter("@Height", obj.Height) ,
                                            new SqlParameter("@Maximum", obj.Maximum) ,
                                            new SqlParameter("@CreatedDate",CreatedDate),
                                            new SqlParameter("@CreatedUser",obj.CreatedUser)

                                           };

                result = _dbConn.GetExecuteScalarForROUDT("usp_InsertTblStack", param);
            }
            catch (Exception ex)
            {

            }
            return result;

        }

        #endregion

        #region ------------CUSTOMER GROUP MASTER------------
        public string InsertCustomerGroupMaster(CustomerGroupModel customerGroupModelObj)
        {
            var result = string.Empty;
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@Guid", customerGroupModelObj.GUID),
                                          new SqlParameter("@Customer_Group_Code", customerGroupModelObj.Customer_Group_Code) ,
                                            new SqlParameter("@Customer_Group_Name",customerGroupModelObj.Customer_Group_Name) ,
                                            new SqlParameter("@Added_By", customerGroupModelObj.Added_By)
                                           };

                result = _dbConn.GetExecuteScalarForROUDT("Usp_InsUpdCustomerGroupMaster", param);
            }
            catch (Exception ex)
            {

            }
            return result;
        }

        public List<CustomerGroupModel> GetCustomerGroupMasterList(CustomerGroupModel customerGroupModelObj)
        {
            List<CustomerGroupModel> listCustomerMaster = new List<CustomerGroupModel>();
            try
            {
                SqlParameter[] param = {
                   new SqlParameter("@GUID", customerGroupModelObj.GUID),
                    new SqlParameter("@Customer_Group_Code", customerGroupModelObj.Customer_Group_Code),
                     new SqlParameter("@Customer_Group_Name", customerGroupModelObj.Customer_Group_Name)
                };
                ds = _dbConn.GetStoreProcedureScalarResult("Usp_GetCustomerGroupMaster", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listCustomerMaster.Add(new ShipmentModel.CustomerGroupModel
                    {
                        GUID = (System.Guid)(dr["GUID"]),
                        Customer_Group_Code = Convert.ToString(dr["Customer_Group_Code"]),
                        Customer_Group_Name = Convert.ToString(dr["Customer_Group_Name"])
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return listCustomerMaster;
        }

        public List<CustomerGroupModel> GetCustomerGroupList()
        {
            List<CustomerGroupModel> listcustomer = new List<CustomerGroupModel>();
            try
            {
                SqlParameter[] param = {
                   new SqlParameter("@GUID", null),
                    new SqlParameter("@Customer_Group_Code", null),
                     new SqlParameter("@Customer_Group_Name", null)
                };
                ds = _dbConn.GetStoreProcedureScalarResult("Usp_GetCustomerGroupMaster", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcustomer.Add(new ShipmentModel.CustomerGroupModel
                    {
                        GUID = (System.Guid)(dr["GUID"]),
                        Customer_Group_Code = Convert.ToString(dr["Customer_Group_Code"]),
                        Customer_Group_Name = Convert.ToString(dr["Customer_Group_Name"])
                    });
                }
            }
            catch (Exception ex)
            {

            }
            return listcustomer;

        }
        public List<CustomerGroupModel> GetCustomerGroupListNew()
        {
            List<CustomerGroupModel> listcustomer = new List<CustomerGroupModel>();
            try
            {
                SqlParameter[] param = {
                   new SqlParameter("@GUID", null),
                    new SqlParameter("@Customer_Group_Code", null),
                     new SqlParameter("@Customer_Group_Name", null)
                };
                ds = _dbConn.GetStoreProcedureScalarResult("Usp_GetCustomerGroupMaster", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcustomer.Add(new ShipmentModel.CustomerGroupModel
                    {
                        GUID = (System.Guid)(dr["GUID"]),
                        Customer_Group_Code = Convert.ToString(dr["Customer_Group_Code"]),
                        Customer_Group_Name = Convert.ToString(dr["Customer_Group_Name"])
                    });
                }
            }
            catch (Exception ex)
            {

            }
            return listcustomer;

        }
        public List<FTWZMasterModel> GetFTWZMasterList()
        {
            List<FTWZMasterModel> listcustomer = new List<FTWZMasterModel>();
            try
            {

                ds = _dbConn.GetStoreProcedureScalarResult("Usp_GetFTWZMaster");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcustomer.Add(new FTWZMasterModel
                    {
                        GUID = (System.Guid)(dr["GUID"]),
                        name = Convert.ToString(dr["name"])
                    });
                }
            }
            catch (Exception ex)
            {

            }
            return listcustomer;

        }


        #endregion

        public EmailViewModel uspGetEmailIdsFor_WeightDiff(EmailViewModel model)
        {
            EmailViewModel emails = new EmailViewModel();
            try
            {
                SqlParameter[] param = {
                   new SqlParameter("@branchid", model.BranchId),
                   new SqlParameter("@automailertypeid", model.AutoMailerTypeId)
                };

                ds = _dbConn.GetStoreProcedureScalarResult("uspGetEmailIdsFor_WeightDiff", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    emails.ToEmail = Convert.ToString(dr["toemail"]);
                    emails.CCEmail = Convert.ToString(dr["ccemail"]);
                    emails.BCCEmail = Convert.ToString(dr["bccemail"]);
                }
                return emails;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public List<ShipmentModel.VaultTransfer.TblBranch> GetBranchByCountry(string branchId, string Country_Guid)
        {
            List<ShipmentModel.VaultTransfer.TblBranch> listcommodity = new List<ShipmentModel.VaultTransfer.TblBranch>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@Branchids", branchId),
                    new SqlParameter("@Country_Guid", Country_Guid)
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetBranchByCountry", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodity.Add(new ShipmentModel.VaultTransfer.TblBranch
                    {
                        branchid = Convert.ToInt32(dr["branchid"]),
                        branchname = Convert.ToString(dr["branchname"])
                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listcommodity;
        }

        public List<MonthMasterViewModel> GetMonthMasterList(int year)
        {
            List<MonthMasterViewModel> listcustomer = new List<MonthMasterViewModel>();
            try
            {
                
                SqlParameter[] param = {
                    new SqlParameter("@year", year)
                };
                //ds = _dbConn.GetStoreProcedureScalarResult("Usp_GetMonthMaster");
                ds = _dbConn.GetStoreProcedureScalarResult("usp_getMonthForComplianceReport", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcustomer.Add(new MonthMasterViewModel
                    {
                        MonthNo = Convert.ToInt16(dr["MonthNo"]),
                        MonthName = Convert.ToString(dr["MonthName"]),
                        //Code = Convert.ToString(dr["Code"])
                    });
                }
            }
            catch (Exception ex)
            {

            }
            return listcustomer;
        }

        public List<YearMasterViewModel> GetYearMasterList()
        {
            List<YearMasterViewModel> listcustomer = new List<YearMasterViewModel>();
            try
            {
                //ds = _dbConn.GetStoreProcedureScalarResult("Usp_GetYearMaster");
                ds = _dbConn.GetStoreProcedureScalarResult("usp_getYearForComplianceReport");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcustomer.Add(new YearMasterViewModel
                    {
                        Id = Convert.ToInt16(dr["Id"]),
                        year = Convert.ToString(dr["year"])
                    });
                }
            }
            catch (Exception ex)
            {

            }
            return listcustomer;
        }

        public List<ColomnListViewModel> GetColomnList()
        {
            List<ColomnListViewModel> listcolomn = new List<ColomnListViewModel>();
            try
            {
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetAllColomn");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcolomn.Add(new ColomnListViewModel
                    {
                        Id = Convert.ToInt16(dr["Id"]),
                        ColomnName = Convert.ToString(dr["ColomnName"])
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return listcolomn;
        }

        public List<ShipmentModel.UserViewModel> GetUserList()
        {
            List<ShipmentModel.UserViewModel> listCountry = new List<ShipmentModel.UserViewModel>();
            try
            {
                SqlParameter[] param = { new SqlParameter() };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetUserList");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listCountry.Add(new ShipmentModel.UserViewModel
                    {
                        userid = Convert.ToInt16(dr["userid"]),
                        username = Convert.ToString(dr["username"])
                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listCountry;
        }

        public Dictionary<string, string> InsertUpdateColomnAccess(UserMaster obj)
        {
            var result = new Dictionary<string, string>();
            try
            {
                SqlParameter Out = new SqlParameter("@ReturnID", SqlDbType.Int);
                Out.Direction = ParameterDirection.Output;
                SqlParameter[] param = {
                                            new SqlParameter("@Userid", obj.Userid),                                            
                                            new SqlParameter("@ColomnIds",obj.BranchIds),
                                            new SqlParameter("@AddedBy",SessionParam.UserID),
                                            Out
                                           };

                result = _dbConn.GetExecuteScalarForUDTForMaster("usp_InsertColomnAccessDetails", param);
            }
            catch (Exception ex)
            {

            }
            return result;
        }

        public List<ShipmentModel.ColomnPermissionMaster> getColomnPermissionDetails()
        {
            List<ShipmentModel.ColomnPermissionMaster> listGroupPermissionMaster = new List<ShipmentModel.ColomnPermissionMaster>();
            try
            {
                int userid = 0;
                SqlParameter[] param = {
                   new SqlParameter("@UserID", userid)
                };

                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetColomnPermssionDetail_list", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listGroupPermissionMaster.Add(new ShipmentModel.ColomnPermissionMaster
                    {
                        userid = Convert.ToInt16(dr["userid"]),
                        username = Convert.ToString(dr["username"]),
                        ColomnAccess = Convert.ToString(dr["ColomnAccess"]),
                        ColomnName = Convert.ToString(dr["ColomnName"])

                    });
                }
            }

            catch (Exception ex)
            {

            }

            return listGroupPermissionMaster;
        }

        public List<ShipmentModel.ColomnPermissionMaster> GetColomnDetails(ColomnPermissionMaster cmd)
        {
            List<ShipmentModel.ColomnPermissionMaster> listUserMaster = new List<ShipmentModel.ColomnPermissionMaster>();
            try
            {
                SqlParameter[] param = {               
                   new SqlParameter("@UserID", cmd.userid)
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetColomnPermssionDetail_list", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listUserMaster.Add(new ShipmentModel.ColomnPermissionMaster
                    {
                        userid = Convert.ToInt16(dr["userid"]),                      
                        ColomnAccess = Convert.ToString(dr["ColomnAccess"]),
                       
                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listUserMaster;
        }

    }
}
