using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShipmentDAL.Interface;
using System.Data;
using ShipmentModel;
using System.Data.SqlClient;
using ShipmentModel.ShipDetailModel;
using ShipmentModel.VaultTransfer;
using ShipmentModel.Delivery;
using System.Globalization;

namespace ShipmentDAL.Repository
{
    public class DataRepository : ShipmentInterface
    {
        public DataSet ds;
        public DataTable dt;
        public SqlDataReader dr;
        public DataAccess _dbConn;

        public DataRepository(DataAccess _dbConn)
        {
            this._dbConn = _dbConn;
        }
        public List<UserModel> Login(string UserName, string Password, string ddlCountry)
        {
            List<UserModel> listuser = new List<UserModel>();
            try
            {
                //SqlParameter[] param = { new SqlParameter() };
                //ds = _dbConn.GetStoreProcedureScalarResult("usp_GetBrinksSite", param);
                //dt = ds.Tables[0];
                SqlParameter[] param = {
                                                new SqlParameter("@username", UserName) ,
                                                new SqlParameter("@password", Password),
                                                new SqlParameter("@ddlCountry", ddlCountry)
                                           };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_Login2", param);
                dt = ds.Tables[0];

                foreach (DataRow dr in dt.Rows)
                {
                    listuser.Add(new UserModel
                    {
                        UserID = Convert.ToInt32(dr["userid"]),
                        UserGroupID = Convert.ToInt32(dr["groupid"]),
                        BranchID = Convert.ToInt32(dr["branchid"]),
                        EmployeeName = Convert.ToString(dr["employeename"]),
                        UserName = Convert.ToString(dr["username"]),
                        Country = Convert.ToString(dr["country"]),
                        BranchIDs = Convert.ToString(dr["branchids"]),
                        GADUser = Convert.ToBoolean(dr["IsGADUser"]),
                        country_guid = Convert.ToString(dr["country_guid"])

                    });
                }
            }
            catch (Exception ex)
            {


            }
            return listuser;

        }
        public List<ShipmentModel.CommodityGroupViewModel> GetCommodityGroup()
        {

            List<ShipmentModel.CommodityGroupViewModel> list = new List<ShipmentModel.CommodityGroupViewModel>();

            ds = _dbConn.GetStoreProcedureScalarResult("usp_GetCommodityGroup");
            if (ds != null)
            {
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    var details = new ShipmentModel.CommodityGroupViewModel
                    {
                        guid = (System.Guid)(dr["guid"]),
                        name = dr["name"] != DBNull.Value ? Convert.ToString(dr["name"]) : string.Empty

                    };
                    list.Add(details);

                }
            }
            return list;
        }

        public List<string> getPermission(int groupID, string pageName)
        {
            throw new NotImplementedException();
        }

        public List<ShipmentModel.ServiceType> getServiceType()
        {
            List<ServiceType> lstService = new List<ServiceType>();
            lstService.Add(new ServiceType()
            {
                ServiceTypeID = 101,
                ServiceTypeName = "Door to door-Brinks"
            });
            lstService.Add(new ServiceType()
            {
                ServiceTypeID = 102,
                ServiceTypeName = "Airport Delivery"
            });

            return lstService;
        }
        public List<ShipmentModel.Commodity> getCommodity()
        {
            List<Commodity> lstCommodity = new List<Commodity>();

            try
            {
                SqlParameter[] param = null;
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetCommodity", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    lstCommodity.Add(new Commodity
                    {
                        CommodityID = (System.Guid)(dr["GUID"]),
                        CommodityName = Convert.ToString(dr["description"])
                    });
                }
            }
            catch (Exception ex)
            {

            }
            return lstCommodity;
        }

        public List<ShipmentModel.Customer> getCustomer()
        {
            List<Customer> lstService = new List<Customer>();
            lstService.Add(new Customer()
            {
                CustomerID = 101,
                CustomerName = "HSBC"
            });
            lstService.Add(new Customer()
            {
                CustomerID = 102,
                CustomerName = "SBI"
            });
            return lstService;
        }

        public List<ShipmentModel.ServiceType> TransportType()
        {
            List<ServiceType> lstService = new List<ServiceType>();
            lstService.Add(new ServiceType()
            {
                ServiceTypeID = 101,
                ServiceTypeName = "Air"
            });
            lstService.Add(new ServiceType()
            {
                ServiceTypeID = 102,
                ServiceTypeName = "Sea"
            });
            lstService.Add(new ServiceType()
            {
                ServiceTypeID = 102,
                ServiceTypeName = "Road"
            });

            return lstService;
        }

        public List<ShipmentModel.commodityType> getCommodityType()
        {
            List<commodityType> lstService = new List<commodityType>();
            lstService.Add(new commodityType()
            {
                commodityTypeID = 101,
                commodityTypeName = "Gold Bar"
            });
            lstService.Add(new commodityType()
            {
                commodityTypeID = 102,
                commodityTypeName = "Silver Bar"
            });


            return lstService;
        }

        public List<ShipmentModel.Carrier> getCarriear()
        {
            List<Carrier> lstService = new List<Carrier>();
            lstService.Add(new Carrier()
            {
                carrierID = 101,
                carrierName = "HSBC"
            });
            lstService.Add(new Carrier()
            {
                carrierID = 102,
                carrierName = "SBI"
            });


            return lstService;
        }

        public List<Menu> dynamicMenu(int UserID)
        {
            //PopulateMenuDataTable(UserID);
            List<User> user = null;
            List<Menu> menus = new List<Menu>();
            //  var Id = stateId == 0 ? 0 : stateId;
            try
            {
                SqlParameter[] param = { new SqlParameter("@userid", UserID) };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_getMenuByGroup", param);
                dt = ds.Tables[0];
                user = dt.AsEnumerable().Select(x => new User()
                {

                    UserName = x.Field<string>("username"),
                    groupName = x.Field<string>("groupname"),
                    menuid = x.Field<int>("menuid"),
                    menuname = x.Field<string>("menuname"),
                    ActionName = x.Field<string>("actionname"),
                    ControllerName = x.Field<string>("controllername"),
                    levelid = x.Field<int>("levelid"),
                    parentid = x.Field<int>("parentid"),
                    CssIcon = x.Field<string>("iconclassname")
                }).ToList();
                foreach (var i in user)
                {

                    if (i.parentid == 0)
                    {
                        var m = new Menu()
                        {
                            Name = i.menuname,
                            ActionName = i.ActionName,
                            ControllerName = i.ControllerName,
                            CssIcon = i.CssIcon,
                            Order = i.levelid
                        };
                        foreach (var s in user)
                        {
                            if (s.parentid == i.menuid)
                            {

                                var sub = new SubMenu()
                                {
                                    Name = s.menuname,
                                    ActionName = s.ActionName,
                                    ControllerName = s.ControllerName,
                                    CssIcon = s.CssIcon,
                                    Order = s.levelid,
                                    SubsubMenus = new List<SubsubMenu>()
                                };
                                foreach (var s1 in user)
                                {
                                    if (s1.parentid == s.menuid)
                                    {
                                        var subsubMenu = new SubsubMenu()
                                        {
                                            Name = s1.menuname,
                                            ActionName = s1.ActionName,
                                            ControllerName = s1.ControllerName,
                                            CssIcon = s1.CssIcon,
                                            Order = s1.levelid,
                                            SubL2Menus = new List<SubL2Menu>()
                                        };
                                        foreach (var s2 in user)
                                        {
                                            if (s2.parentid == s1.menuid)
                                            {
                                                var subsubMenu1 = new SubL2Menu()
                                                {
                                                    Name = s2.menuname,
                                                    ActionName = s2.ActionName,
                                                    ControllerName = s2.ControllerName,
                                                    CssIcon = s2.CssIcon,
                                                    Order = s2.levelid
                                                };
                                                subsubMenu.SubL2Menus.Add(subsubMenu1);
                                            }
                                        }
                                        sub.SubsubMenus.Add(subsubMenu);
                                    }
                                }
                                m.SubMenus.Add(sub);
                            }
                        }
                        menus.Add(m);
                    }
                }
            }
            catch (Exception ex)
            {

            }

            return menus;
        }


        public string PopulateMenuDataTable(int UserID)
        {
            string DOM = "";

            //Do some task here
            SqlParameter[] param = { new SqlParameter("@userid", UserID) };
            ds = _dbConn.GetStoreProcedureScalarResult("usp_getMenuByGroup", param);
            dt = ds.Tables[0];
            DOM = GetDOMTreeView(dt);
            return DOM;
        }

        public string GetDOMTreeView(DataTable dt)
        {
            string DOMTreeView = "";

            //Do some task here

            DOMTreeView += CreateTreeViewMenu(dt, "0");

            DOMTreeView += "</ul>";
            return DOMTreeView;
        }

        //public string CreateTreeViewOuterParent(DataTable dt)
        //{
        //    string DOMDataList = "";

        //    DataRow[] drs = dt.Select("menuid = 0");

        //    foreach (DataRow row in drs)
        //    {
        //        //row[2], 2 is column number start with 0, which is the MenuName
        //        DOMDataList = "<ul><li class='header'>" + row[2].ToString() + "</li>";
        //    }
        //    //Do some task here

        //    return DOMDataList;
        //}
        //added by priyanka
        public List<DeliveryOutModel> GetDeliveryOutData(string statusearch, string mawbno, string Shipper, string Consignee, string Branch, string DeliveredFromDate, string DeliveredTodate)
        {
            List<DeliveryOutModel> _result = new List<DeliveryOutModel>();
            try
            {
                Shipper = Shipper == null ? "" : Shipper;
                Consignee = Consignee == null ? "" : Consignee;

                if (DeliveredFromDate == "" || DeliveredTodate == "null")
                {
                    DeliveredFromDate = DeliveredTodate;
                }

                if (DeliveredTodate == "" || DeliveredTodate == "null")
                {
                    DeliveredTodate = DeliveredFromDate;
                }

                SqlParameter[] param = {
                     new SqlParameter("@statusid", statusearch==""?null:statusearch),
                     new SqlParameter("@mawbbo", mawbno==""?null:mawbno),
                    new SqlParameter("@branchids", Branch),
                     new SqlParameter("@Shipperid",Shipper==""?"00000000-0000-0000-0000-000000000000":Shipper ),
                      new SqlParameter("@Consigneeid",Consignee==""?"00000000-0000-0000-0000-000000000000":Consignee ),
                       new SqlParameter("@deliveryfromdate", DeliveredFromDate==""?null:DeliveredFromDate),
                      new SqlParameter("@deliverytodate", DeliveredTodate==""?null:DeliveredTodate),
                      new SqlParameter("@SPExecuteFrom", "Search"),
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetDeliveryOutData_New", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    _result.Add(new ShipmentModel.Delivery.DeliveryOutModel
                    {
                        deliveryorder_Guid = (System.Guid)(dr["deliveryorder_Guid"]),
                        deliveryout_Guid = dr["deliveryout_Guid"] != DBNull.Value ? (System.Guid)(dr["deliveryout_Guid"]) : Guid.Empty,
                        mawbno = Convert.ToString(dr["mawbno"]),
                        CustomerName = Convert.ToString(dr["CustomerName"]),
                        DeliveryParty = Convert.ToString(dr["DeliveryParty"]),
                        deliverydate = Convert.ToDateTime(dr["deliverydate"]),
                        noofpices = Convert.ToInt32(dr["noofpices"]),
                        deliveryweight = Convert.ToDouble(dr["deliveryweight"]),
                        deliverytype = Convert.ToString(dr["deliverytype"]),
                        vehicleno = Convert.ToString(dr["vehicleno"]),
                        statusname = Convert.ToString(dr["statusname"]),
                        hawbno = Convert.ToString(dr["hawbno"]),
                        branchname = Convert.ToString(dr["branchname"]),
                        statusId = dr["statusid"] != DBNull.Value ? Convert.ToInt32(dr["statusid"]) : new int(),
                        DORefNo = Convert.ToString(dr["doreferenceno"]),
                        branchid = Convert.ToString(dr["branchid"]),
                        Invoice = Convert.ToString(dr["invoiceno"]),
                        OutstationDelivery = Convert.ToString(dr["OutStationDelivery"]),
                        DeliveryOutstationCity = Convert.ToString(dr["DeliveryOutStationCity"]),
                        Shipper = Convert.ToString(dr["Shipper"]),
                        PDAEntry = Convert.ToString(dr["PDAEntry"]),
                        //InvoiceNo = Convert.ToString(dr["invoiceno"]),
                        Commodity = Convert.ToString(dr["Commodity"]),
                        DOEmailReceivedOn = Convert.ToString(dr["DOEmailReceivedOn"]),
                        DOCreatedOn = Convert.ToString(dr["DOCreatedOn"]),
                        DOApprovedOn = Convert.ToString(dr["DOApprovedOn"]),
                        DeliveredOn = Convert.ToString(dr["DeliveredOn"]),
                        routeno = Convert.ToString(dr["routeno"]),
                        Custodian1 = Convert.ToString(dr["Custodian1"]),
                        TimeDelayInDelivery = Convert.ToString(dr["TimeDelayInDelivery"]),
                        DeliveryRemarks = Convert.ToString(dr["DeliveryRemarks"])
                    });
                }

            }
            catch (Exception ex)
            {
            }
            return _result;
        }

        public string CreateTreeViewMenu(DataTable dt, string ParentNumber)
        {
            string DOMDataList = "";

            //Do some task here
            string menuNumber = "";
            string menuName = "";
            string controllerName = "";
            string ActionName = "";
            string icon = "";

            DataRow[] drs = dt.Select("parentid = " + ParentNumber);

            foreach (DataRow row in drs)
            {
                menuNumber = row[2].ToString();
                menuName = row[3].ToString();
                controllerName = row[6].ToString();
                ActionName = row[7].ToString();
                icon = row[8].ToString();

                DOMDataList += "<li class='dropdown'>";
                DOMDataList += "<a href='" + controllerName + "/" + ActionName + "'><span class='" + icon + "'></span>"
                                + menuName + "</a>";

                DataRow[] drschild = dt.Select("parentid = " + menuNumber);
                if (drschild.Count() != 0)
                {
                    DOMDataList += "<ul class='dropdown-menu' role='menu'>";
                    DOMDataList += CreateTreeViewMenu(dt, menuNumber).Replace("<li class='dropdown'>", "<li>");
                    DOMDataList += "</ul></li>";
                }
                else
                {
                    DOMDataList += "</li>";
                }
            }
            return DOMDataList;
        }

        public List<ViewShipRemarks> GetShip_Remarks(Guid Shipmentid)
        {
            List<ViewShipRemarks> listRemark = new List<ViewShipRemarks>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@Shipment_Guid", Shipmentid)
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetShip_Remarks", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listRemark.Add(new ViewShipRemarks
                    {
                        mawbno = dr["mawbno"] != DBNull.Value ? Convert.ToString(dr["mawbno"]) : string.Empty,
                        Shipment_Guid = (System.Guid)(dr["Shipment_Guid"]),
                        username = dr["username"] != DBNull.Value ? Convert.ToString(dr["username"]) : string.Empty,
                        remark = dr["remark"] != DBNull.Value ? Convert.ToString(dr["remark"]) : string.Empty,
                        statusname = dr["statusname"] != DBNull.Value ? Convert.ToString(dr["statusname"]) : string.Empty,
                        StatusDate = dr["StatusDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["StatusDate"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        added_on = dr["added_on"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["added_on"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat)
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return listRemark;
        }
        public List<Customer_ViewModel> GetCustomerList(string Guid)
        {
            Guid = "A79C90EF-92BB-4C5E-AF82-EF17ECA3E46F";
            List<Customer_ViewModel> listcustomer = new List<Customer_ViewModel>();

            try
            {
                SqlParameter customername = new SqlParameter("@CustomerName", null);
                SqlParameter customercode = new SqlParameter("@CustomerCity", null);
                SqlParameter[] param = { customername, customercode };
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


        public List<Customer_ViewModel> GetCustomerList(string CustomerName, Guid Customer_Group_Guid, string CustomerCity)
        {

            List<Customer_ViewModel> listcustomer = new List<Customer_ViewModel>();

            try
            {
                SqlParameter customername = new SqlParameter("@CustomerName", CustomerName);
                SqlParameter customercode = new SqlParameter("@CustomerCity", CustomerCity);
                SqlParameter Customer_Group_Guid1 = new SqlParameter("@Customer_Group_Guid", Customer_Group_Guid);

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

        public DataSet GetCustomerList(string CustomerName, Guid CountryGuid, Guid Customer_Group_Guid)
        {

            List<Customer_ViewModel> listcustomer = new List<Customer_ViewModel>();

            try
            {
                SqlParameter customername = new SqlParameter("@CustomerName", CustomerName);
                SqlParameter country_guid = new SqlParameter("@Country_Guid", CountryGuid);
                SqlParameter Customer_Group_Guid1 = new SqlParameter("@Customer_Group_Guid", Customer_Group_Guid);

                SqlParameter[] param = { customername, country_guid, Customer_Group_Guid1 };

                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetCustomerList", param);
                dt = ds.Tables[0];
            }
            catch (Exception ex)
            {

            }
            return ds;

        }

        public DataSet GetCustomerListDOM(string CustomerName, Guid CountryGuid, Guid Customer_Group_Guid)
        {

            List<Customer_ViewModel> listcustomer = new List<Customer_ViewModel>();

            try
            {
                SqlParameter customername = new SqlParameter("@CustomerName", CustomerName);
                SqlParameter country_guid = new SqlParameter("@Country_Guid", "C24DD380-EBB1-4C4F-A6D8-3DABDD56E0EE");
                SqlParameter Customer_Group_Guid1 = new SqlParameter("@Customer_Group_Guid", Customer_Group_Guid);

                SqlParameter[] param = { customername, country_guid, Customer_Group_Guid1 };

                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetCustomerList", param);
                dt = ds.Tables[0];
            }
            catch (Exception ex)
            {

            }
            return ds;

        }
       
        public DataSet GetCustomerEidtList(Guid ConsigneeGuid)
        {

            List<Customer_ViewModel> listcustomer = new List<Customer_ViewModel>();

            try
            {

                SqlParameter country_guid = new SqlParameter("@ConsigneeGuid", ConsigneeGuid);

                SqlParameter[] param = { country_guid };

                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetCustomerEditList", param);
                dt = ds.Tables[0];
                //foreach (DataRow dr in dt.Rows)
                //{
                //    listcustomer.Add(new Customer_ViewModel
                //    {
                //        GUID = Convert.ToString(dr["GUID"]),
                //        CustomerFullName = Convert.ToString(dr["CustomerFullName"]),
                //        MasterCountryName = Convert.ToString(dr["MasterCountryName"]),
                //        CustomerEmail = Convert.ToString(dr["CustomerEmail"]),
                //        FaxNo = Convert.ToString(dr["FaxNo"]),
                //        TelephoneNo = Convert.ToString(dr["TelephoneNo"]),
                //        PostelCode = Convert.ToString(dr["PostelCode"]),
                //        CustomerCodeExternalReference = Convert.ToString(dr["CustomerCodeExternalReference"]),
                //        CitryName = Convert.ToString(dr["CitryName"]),
                //        sitecode = Convert.ToInt32(dr["sitecode"])

                //    });
                //}
            }
            catch (Exception ex)
            {

            }
            return ds;

        }

        public List<OwnerChangeShipment> SearchOwnerShipDetails(OwnerChangeShipment obj)
        {
            throw new NotImplementedException();
        }

        public List<OrigineSite_Viewmodel> GetOrigineSite_List()
        {
            List<OrigineSite_Viewmodel> listsite = new List<OrigineSite_Viewmodel>();

            try
            {
                //SqlParameter[] param = { new SqlParameter() };
                //ds = _dbConn.GetStoreProcedureScalarResult("usp_GetBrinksSite", param);
                //dt = ds.Tables[0];

                int UserID = Convert.ToInt16(SessionParam.UserID);

                SqlParameter[] param = {
                        new SqlParameter("@UserID", UserID)};

                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetBrinksSite", param);
                dt = ds.Tables[0];

                foreach (DataRow dr in dt.Rows)
                {
                    listsite.Add(new OrigineSite_Viewmodel
                    {
                        GUID = (System.Guid)(dr["GUID"]),
                        SiteName = Convert.ToString(dr["SiteName"]),
                        SiteCode = Convert.ToInt32(dr["SiteCode"]),
                        Phone = Convert.ToString(dr["Phone"]),
                        Fax = Convert.ToString(dr["Fax"]),
                        MasterCountryAbbreviation = Convert.ToString(dr["MasterCountryAbbreviation"]),
                        MasterCountryName = Convert.ToString(dr["MasterCountryName"]),
                        PostalCode = Convert.ToString(dr["PostalCode"]),
                        State = Convert.ToString(dr["State"]),
                        City = Convert.ToString(dr["City"]),
                        Address = Convert.ToString(dr["Address"]),
                        Airportcode = Convert.ToString(dr["Airportcode"])

                    });
                }
            }
            catch (Exception ex)
            {


            }
            return listsite;

        }
        public List<DischargePortViewmodel> GetPortDischarge_List()
        {
            List<DischargePortViewmodel> listsite = new List<DischargePortViewmodel>();
            try
            {
                SqlParameter[] param = { new SqlParameter() };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetPortDischargeList");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listsite.Add(new DischargePortViewmodel
                    {
                        seaportid = (System.Guid)(dr["seaportid"]),
                        StateName = Convert.ToString(dr["StateName"]),
                        StateGuid = Convert.ToString(dr["StateGuid"]),
                        CityName = Convert.ToString(dr["CityName"]),
                        CityGuid = Convert.ToString(dr["CityGuid"]),
                        portcode = Convert.ToString(dr["portcode"]),
                        portname = Convert.ToString(dr["portname"])
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return listsite;
        }
        public List<CommodityViewModel> GetCommodity()
        {
            List<CommodityViewModel> listcommodity = new List<CommodityViewModel>();
            try
            {
                SqlParameter[] param = { new SqlParameter() };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetCommodity");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodity.Add(new CommodityViewModel
                    {
                        guid = (System.Guid)(dr["guid"]),
                        description = Convert.ToString(dr["description"])
                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listcommodity;
        }
        //insert packinglist added by rupali
        public int insertPackingListData(DataTable dt, int username, string shipmentid)
        {
            int result = 0;
            try
            {
                SqlParameter pTableValue = new SqlParameter("@udt_TblShipmentPackingList", dt);
                pTableValue.SqlDbType = SqlDbType.Structured;
                pTableValue.TypeName = "[dbo].[udt_TblShipmentPackingList]";
                SqlParameter puName = new SqlParameter("@UserName", username);
                SqlParameter pushipmentid = new SqlParameter("@Shipmentid_Guid_Edit", new Guid(shipmentid));
                SqlParameter[] param = { pTableValue, puName, pushipmentid };

                //   result = _dbConn.GetExecuteScalarForUDT("usp_InsertShipmentPackingList", param);
                result = _dbConn.GetExecuteScalarForUDT("usp_UpdateShipmentPackingList", param);
                return result;
            }
            catch (Exception)
            {
                throw;
            }
            
        }

        public int insertPackingListDataDOM(DataTable dt, int username, string shipmentid)
        {
            int result = 0;
            try
            {
                SqlParameter pTableValue = new SqlParameter("@udtTblShipmentPackingList_DOM", dt);
                pTableValue.SqlDbType = SqlDbType.Structured;
                pTableValue.TypeName = "[dbo].[udtTblShipmentPackingList_DOM]";
                SqlParameter puName = new SqlParameter("@addedby", username);
                SqlParameter pushipmentid = new SqlParameter("@shipmentid_guid", new Guid(shipmentid));
                SqlParameter oup = new SqlParameter("@retStatus", SqlDbType.VarChar, 25);
                oup.Direction = ParameterDirection.Output;
                SqlParameter oup1 = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000);
                oup1.Direction = ParameterDirection.Output;
                SqlParameter[] param = { pTableValue, puName, pushipmentid, oup, oup1 };

                //   result = _dbConn.GetExecuteScalarForUDT("usp_InsertShipmentPackingList", param);
                result = _dbConn.GetExecuteScalarForUDT("uspInsertShipmentPackingList_DOM", param);
                return result;
            }
            catch (Exception ex)
            {
                throw;
            }

        }
        public Dictionary<string, string> UpdateShipmentDomestic(string shipperid, int branchid, string mawbno, string invoiceno, string mawbdate, string pickupdate, decimal netweight, int contentqty, string customevalue, decimal grossweight, string noofpackages, string commoditygroup_Guid, string routeno_pickup, string custodian1name_domestic, string vehicleno, string sealno, string liablitycoverdby, string billofentry, string invoicetype, string remarks, Guid shipper_customer_Guid, Guid netweight_UOM_Guid, Guid grossweight_UOM_Guid, Guid BillToCustomer, string shipperaddress, string primarypickup, string primarypickupbranchid, string gstno, string shipid, int statusid, string Docketno, string billEntryDate, string ispackinglistrequired, string wetrequired, bool isThisRoundTrip, string primaryGuid, string executiondate, DataTable multipleInvoicedt)
        {
            if (multipleInvoicedt.Columns.Contains("DelCity"))
            {
                multipleInvoicedt.Columns.Remove("DelCity");
            }
            var result = new Dictionary<string, string>();
            int username = Convert.ToInt16(SessionParam.UserID);
            string country_guid = Convert.ToString(SessionParam.country_guid);
            Guid Shipmentid_Guid_Edit;
            try
            {
                if (!string.IsNullOrEmpty(shipperid))
                {
                    Shipmentid_Guid_Edit = new Guid(shipperid);
                }
                else
                {
                    Shipmentid_Guid_Edit = new Guid("00000000-0000-0000-0000-000000000000");
                }

                Guid HAW_GUID = new Guid();

                SqlParameter ShipmentidGuidEdit = new SqlParameter("@Shipmentid_Guid", shipid);
                SqlParameter branch = new SqlParameter("@branchid", branchid);
                SqlParameter mawbdate1 = new SqlParameter("@mawbdate", mawbdate);
                SqlParameter pickupdate1 = new SqlParameter("@pickupdate", pickupdate);
                SqlParameter pickupdateadd = new SqlParameter("@Pickup_Address", shipperaddress);
                SqlParameter GSTNo = new SqlParameter("@pickup_customer_gstnno", gstno);
                SqlParameter shippercustomerguid = new SqlParameter("@shipper_customer_guid", shipper_customer_Guid);
                // Updated on 18/06/2024
                SqlParameter NetWeightGuid = new SqlParameter("@netweight_UOM_Guid", netweight_UOM_Guid);
                SqlParameter GrossWeightGuid = new SqlParameter("@grossweight_UOM_Guid", grossweight_UOM_Guid);
                SqlParameter BillCust = new SqlParameter("@BillToCustomer_Guid", BillToCustomer);

                SqlParameter invoiceno1 = new SqlParameter("@invoiceno", invoiceno);
                SqlParameter commoditygroup = new SqlParameter("@commoditygroupid", commoditygroup_Guid);
                SqlParameter grosseWt = new SqlParameter("@grossweight", grossweight);
                SqlParameter netwt = new SqlParameter("@netweight", netweight);
                SqlParameter contentquantity = new SqlParameter("@contentqty", contentqty);
                SqlParameter noofpackage = new SqlParameter("@noofpackages", noofpackages);
                SqlParameter routenopickup = new SqlParameter("@routeno_pickup", routeno_pickup);
                SqlParameter custodian1namedomestic = new SqlParameter("@custodian1name_domestic", custodian1name_domestic);
                SqlParameter vehicleno1 = new SqlParameter("@vehicleno", vehicleno);
                SqlParameter customeval = new SqlParameter("@customevalue", customevalue);
                SqlParameter sealno1 = new SqlParameter("@sealno", sealno);
                SqlParameter liablitycoverd = new SqlParameter("@liablitycoverdby", liablitycoverdby);
                SqlParameter billofentry1 = new SqlParameter("@billofentry", billofentry);
                SqlParameter invoicetype1 = new SqlParameter("@invoicetype", invoicetype);
                SqlParameter isprimarypickup = new SqlParameter("@isprimarypickup", primarypickup);
                SqlParameter isprimarypickupbranch = new SqlParameter("@primarypickupbranchid", primarypickupbranchid);
                SqlParameter remarks1 = new SqlParameter("@Remarks", remarks);
                SqlParameter Status = new SqlParameter("@status", statusid);
                SqlParameter Shipmentval = new SqlParameter("@shipmentvalue", customevalue);
                SqlParameter billentry = new SqlParameter("@billEntryDate", billEntryDate);
                SqlParameter docketno1 = new SqlParameter("@docketno", Docketno);
                SqlParameter ispackinglist = new SqlParameter("@ispackinglistrequired", ispackinglistrequired);
                SqlParameter WetReq = new SqlParameter("@Isweightreq", wetrequired);
                SqlParameter exceutiondate = new SqlParameter("@executiondate", executiondate);
                SqlParameter isThisRoundTrip1 = new SqlParameter("@isThisRoundTrip", isThisRoundTrip);
                SqlParameter primarypickup_shipmentid_guid = new SqlParameter("@primarypickup_shipmentid_guid", primaryGuid);
                SqlParameter Userid = new SqlParameter("@addedby", username);
                SqlParameter ship = new SqlParameter("@Shipment_Guid", SqlDbType.UniqueIdentifier);
                ship.Direction = ParameterDirection.Output;
                SqlParameter hawbid = new SqlParameter("@hawbid", SqlDbType.UniqueIdentifier);
                hawbid.Direction = ParameterDirection.Output;
                //UDT
                SqlParameter ShipUDT = new SqlParameter("@udt_TblDomesticShipmentInvoice_DOM", multipleInvoicedt);
                ShipUDT.SqlDbType = SqlDbType.Structured;
                ShipUDT.TypeName = "[dbo].[udt_TblDomesticShipmentInvoice_DOM]";

                SqlParameter oup = new SqlParameter("@retStatus", SqlDbType.VarChar, 25);
                oup.Direction = ParameterDirection.Output;
                SqlParameter oup1 = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000);
                oup1.Direction = ParameterDirection.Output;
                // Updated on 18/06/2024
                SqlParameter[] param = { ShipmentidGuidEdit, branch, mawbdate1, pickupdate1, pickupdateadd, GSTNo, shippercustomerguid, NetWeightGuid, GrossWeightGuid, BillCust, invoiceno1, commoditygroup, grosseWt, netwt, contentquantity, noofpackage, routenopickup, custodian1namedomestic, vehicleno1, customeval, sealno1, liablitycoverd, billofentry1, invoicetype1, isprimarypickup, isprimarypickupbranch, remarks1, Status, Shipmentval, Userid, ship, hawbid, billentry, docketno1, ispackinglist, WetReq, exceutiondate, isThisRoundTrip1, primarypickup_shipmentid_guid, ShipUDT, oup, oup1 };

                result = _dbConn.GetExecuteScalarForDOM("usp_InsertShipmentDomestic_CommonButton_DOM", param);

                return result;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public Dictionary<string, string> InsertShipmentDomestic(string shipperid, int branchid, string mawbno, string invoiceno, string mawbdate, string pickupdate, decimal netweight, int contentqty, string customevalue, decimal grossweight, string noofpackages, string commoditygroup_Guid, string routeno_pickup, string custodian1name_domestic, string vehicleno, string sealno, string liablitycoverdby, string billofentry, string invoicetype, string remarks, Guid shipper_customer_Guid, Guid netweight_UOM_Guid, Guid grossweight_UOM_Guid, Guid BillToCustomer, string shipperaddress, string primarypickup, string primarypickupbranchid, string gstno, int statusid, string Docketno, string ispackinglistrequired, string wetrequired, bool isThisRoundTrip, string primaryGuid, string executiondate, string billEntryDate, DataTable multipleInvoicedt)
        {
            if (multipleInvoicedt.Columns.Contains("DelCity"))
            {
                multipleInvoicedt.Columns.Remove("DelCity");
            }
            var result = new Dictionary<string, string>();
            int username = Convert.ToInt16(SessionParam.UserID);
            string country_guid = Convert.ToString(SessionParam.country_guid);
            Guid Shipmentid_Guid_Edit;
            try
            {
                if (!string.IsNullOrEmpty(shipperid))
                {
                    Shipmentid_Guid_Edit = new Guid(shipperid);
                }
                else
                {
                    Shipmentid_Guid_Edit = new Guid("00000000-0000-0000-0000-000000000000");
                }

                Guid HAW_GUID = new Guid();

                SqlParameter ShipmentidGuidEdit = new SqlParameter("@Shipmentid_Guid", Shipmentid_Guid_Edit);
                SqlParameter branch = new SqlParameter("@branchid", branchid);
                SqlParameter mawbdate1 = new SqlParameter("@mawbdate", mawbdate);
                SqlParameter pickupdate1 = new SqlParameter("@pickupdate", pickupdate);
                SqlParameter pickupdateadd = new SqlParameter("@Pickup_Address", shipperaddress);
                SqlParameter GSTNo = new SqlParameter("@pickup_customer_gstnno", gstno);
                SqlParameter shippercustomerguid = new SqlParameter("@shipper_customer_guid", shipper_customer_Guid);

                SqlParameter NetWeightGuid = new SqlParameter("@netweight_UOM_Guid", netweight_UOM_Guid);
                SqlParameter GrossWeightGuid = new SqlParameter("@grossweight_UOM_Guid", grossweight_UOM_Guid);
                SqlParameter BillCust = new SqlParameter("@BillToCustomer_Guid", BillToCustomer);

                SqlParameter invoiceno1 = new SqlParameter("@invoiceno", invoiceno);
                SqlParameter commoditygroup = new SqlParameter("@commoditygroupid", commoditygroup_Guid);
                SqlParameter grosseWt = new SqlParameter("@grossweight", grossweight);
                SqlParameter netwt = new SqlParameter("@netweight", netweight);
                SqlParameter contentquantity = new SqlParameter("@contentqty", contentqty);
                SqlParameter noofpackage = new SqlParameter("@noofpackages", noofpackages);
                SqlParameter routenopickup = new SqlParameter("@routeno_pickup", routeno_pickup);
                SqlParameter custodian1namedomestic = new SqlParameter("@custodian1name_domestic", custodian1name_domestic);
                SqlParameter vehicleno1 = new SqlParameter("@vehicleno", vehicleno);
                SqlParameter customeval = new SqlParameter("@customevalue", customevalue);
                SqlParameter sealno1 = new SqlParameter("@sealno", sealno);
                SqlParameter liablitycoverd = new SqlParameter("@liablitycoverdby", liablitycoverdby);
                SqlParameter billofentry1 = new SqlParameter("@billofentry", billofentry);
                SqlParameter invoicetype1 = new SqlParameter("@invoicetype", invoicetype);
                SqlParameter isprimarypickup = new SqlParameter("@isprimarypickup", primarypickup);
                SqlParameter isprimarypickupbranch = new SqlParameter("@primarypickupbranchid", primarypickupbranchid);
                SqlParameter remarks1 = new SqlParameter("@Remarks", remarks);
                SqlParameter Status = new SqlParameter("@status", statusid);
                SqlParameter Shipmentval = new SqlParameter("@shipmentvalue", customevalue);
                SqlParameter billentry = new SqlParameter("@billEntryDate", billEntryDate);
                SqlParameter docketno1 = new SqlParameter("@docketno", Docketno);
                SqlParameter ispackinglist = new SqlParameter("@ispackinglistrequired", ispackinglistrequired);
                SqlParameter WetReq = new SqlParameter("@Isweightreq", wetrequired);
                SqlParameter exceutiondate = new SqlParameter("@executiondate", executiondate);
                SqlParameter isThisRoundTrip1 = new SqlParameter("@isThisRoundTrip", isThisRoundTrip);
                SqlParameter primarypickup_shipmentid_guid = new SqlParameter("@primarypickup_shipmentid_guid", primaryGuid);

                SqlParameter Userid = new SqlParameter("@addedby", username);
                SqlParameter ship = new SqlParameter("@Shipment_Guid", SqlDbType.UniqueIdentifier);
                ship.Direction = ParameterDirection.Output;
                SqlParameter hawbid = new SqlParameter("@hawbid", SqlDbType.UniqueIdentifier);
                hawbid.Direction = ParameterDirection.Output;
  
                SqlParameter ShipUDT = new SqlParameter("@udt_TblDomesticShipmentInvoice_DOM", multipleInvoicedt);
                ShipUDT.SqlDbType = SqlDbType.Structured;
                ShipUDT.TypeName = "[dbo].[udt_TblDomesticShipmentInvoice_DOM]";

                SqlParameter oup = new SqlParameter("@retStatus", SqlDbType.VarChar, 25);
                oup.Direction = ParameterDirection.Output;
                SqlParameter oup1 = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000);
                oup1.Direction = ParameterDirection.Output;

                SqlParameter[] param = { ShipmentidGuidEdit, branch, mawbdate1, pickupdate1, pickupdateadd, GSTNo, shippercustomerguid, NetWeightGuid, GrossWeightGuid, BillCust, invoiceno1, commoditygroup, grosseWt, netwt, contentquantity, noofpackage, routenopickup, custodian1namedomestic, vehicleno1, customeval, sealno1, liablitycoverd, billofentry1, invoicetype1, isprimarypickup, isprimarypickupbranch, remarks1, Status, Shipmentval, ispackinglist, WetReq, exceutiondate, isThisRoundTrip1, primarypickup_shipmentid_guid, billentry, docketno1, Userid, ship, hawbid, ShipUDT, oup, oup1 };

                result = _dbConn.GetExecuteScalarForDOM("usp_InsertShipmentDomestic_CommonButton_DOM", param);

                return result;

            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public List<ShipmentCreationListModel> Search_ShipmetStatusDomestic(string statusearch, string mawbno, Guid Shipper, Guid Consignee, string Branch, string Fromdate, string Todate, string datetype, string RoundTrip)
        {
            List<ShipmentModel.ShipDetailModel.ShipmentCreationListModel> listcommodity = new List<ShipmentModel.ShipDetailModel.ShipmentCreationListModel>();
            int statusid = 0;
            if (statusearch != "")
            {
                statusid = Convert.ToInt32(statusearch);
            }
            if (datetype == "" || datetype == null)
            {
                datetype = "0";
            }
            try
            {
                SqlParameter[] param1 = {
                    new SqlParameter("@shipper_customer_Guid", Consignee),
                    new SqlParameter("@branchids", Branch),
                    new SqlParameter("@statusid", statusid),
                    new SqlParameter("@invoiceno", mawbno),
                    new SqlParameter("@datetype", datetype),
                    new SqlParameter("@fromdate", Fromdate),
                    new SqlParameter("@todate", Todate),
                    new SqlParameter ("@isRoundTrip", RoundTrip)
                };
                ds = _dbConn.GetStoreProcedureResult_DatasetDoM("usp_SearchShipment_DOM", param1);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodity.Add(new ShipmentModel.ShipDetailModel.ShipmentCreationListModel
                    {
                        shipper_name = dr["shipper_name"] != DBNull.Value ? Convert.ToString(dr["shipper_name"]) : string.Empty,
                        shipmentid = dr["shipmentid"] != DBNull.Value ? Convert.ToString(dr["shipmentid"]) : string.Empty,
                        parent_shipment_Guid = dr["parent_shipment_Guid"] != DBNull.Value ? Convert.ToString(dr["parent_shipment_Guid"]) : string.Empty,
                        consignee_name = dr["consignee_name"] != DBNull.Value ? Convert.ToString(dr["consignee_name"]) : string.Empty,
                        mawbno = dr["mawbno"] != DBNull.Value ? Convert.ToString(dr["mawbno"]) : string.Empty,
                        billofentry = dr["billofentry"] != DBNull.Value ? Convert.ToString(dr["billofentry"]) : string.Empty,
                        brinksliablity = dr["brinksliablity"] != DBNull.Value ? Convert.ToString(dr["brinksliablity"]) : string.Empty,
                        carrier = dr["carrier"] != DBNull.Value ? Convert.ToString(dr["carrier"]) : string.Empty,
                        carrier_Guid = dr["carrier_Guid"] != DBNull.Value ? Convert.ToString(dr["carrier_Guid"]) : string.Empty,
                        commodityGroup = dr["commodityGroup"] != DBNull.Value ? Convert.ToString(dr["commodityGroup"]) : string.Empty,
                        commoditygroup_Guid = dr["commoditygroup_Guid"] != DBNull.Value ? Convert.ToString(dr["commoditygroup_Guid"]) : string.Empty,
                        consignee_customer_Guid = dr["consignee_customer_Guid"] != DBNull.Value ? Convert.ToString(dr["consignee_customer_Guid"]) : string.Empty,
                        customvalue = dr["customvalue"] != DBNull.Value ? Convert.ToString(dr["customvalue"]) : string.Empty,
                        destination_duty_tax = dr["destination_duty_tax"] != DBNull.Value ? Convert.ToString(dr["destination_duty_tax"]) : string.Empty,
                        executiondate = dr["executiondate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["executiondate"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        grossweight = Convert.ToString(dr["grossweight"]),
                        invoicedate = dr["invoicedate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["invoicedate"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        invoiceno = dr["invoiceno"] != DBNull.Value ? Convert.ToString(dr["invoiceno"]) : string.Empty,
                        invoicevalue = dr["invoicevalue"] != DBNull.Value ? Convert.ToString(dr["invoicevalue"]) : string.Empty,
                        ispackinglistrequired = dr["ispackinglistrequired"] != DBNull.Value ? Convert.ToBoolean(dr["ispackinglistrequired"]) : false,
                        modeoftransport = dr["modeoftransport"] != DBNull.Value ? Convert.ToString(dr["modeoftransport"]) : string.Empty,
                        modeoftransportid_Guid = dr["modeoftransportid_Guid"] != DBNull.Value ? Convert.ToString(dr["modeoftransportid_Guid"]) : string.Empty,
                        netweight = dr["netweight"] != DBNull.Value ? Convert.ToString(dr["netweight"]) : string.Empty,
                        no_of_quantity = dr["no_of_quantity"] != DBNull.Value ? Convert.ToString(dr["no_of_quantity"]) : string.Empty,
                        number_of_pallet = dr["number_of_pallet"] != DBNull.Value ? Convert.ToString(dr["number_of_pallet"]) : string.Empty,
                        OfflineSite_code = dr["OfflineSite_code"] != DBNull.Value ? Convert.ToString(dr["OfflineSite_code"]) : string.Empty,
                        OfflineSite_Guid = dr["OfflineSite_Guid"] != DBNull.Value ? Convert.ToString(dr["OfflineSite_Guid"]) : string.Empty,
                        OfflineSite_name = dr["OfflineSite_name"] != DBNull.Value ? Convert.ToString(dr["OfflineSite_name"]) : string.Empty,
                        originsite_code = dr["originsite_code"] != DBNull.Value ? Convert.ToString(dr["originsite_code"]) : string.Empty,
                        originsite_name = dr["originsite_name"] != DBNull.Value ? Convert.ToString(dr["originsite_name"]) : string.Empty,
                        origin_site_Guid = dr["origin_site_Guid"] != DBNull.Value ? Convert.ToString(dr["origin_site_Guid"]) : string.Empty,
                        port_of_clearance_name = dr["port_of_clearance_name"] != DBNull.Value ? Convert.ToString(dr["port_of_clearance_name"]) : string.Empty,
                        port_of_clearance_site_code = dr["port_of_clearance_site_code"] != DBNull.Value ? Convert.ToString(dr["port_of_clearance_site_code"]) : string.Empty,
                        port_of_clearance_site_Guid = dr["port_of_clearance_site_Guid"] != DBNull.Value ? Convert.ToString(dr["port_of_clearance_site_Guid"]) : string.Empty,
                        remarks = dr["remarks"] != DBNull.Value ? Convert.ToString(dr["remarks"]) : string.Empty,
                        schedule_arrival_date = dr["schedule_arrival_date"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["schedule_arrival_date"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        servicetype = dr["servicetype"] != DBNull.Value ? Convert.ToString(dr["servicetype"]) : string.Empty,
                        servicetype_Guid = dr["servicetype_Guid"] != DBNull.Value ? Convert.ToString(dr["servicetype_Guid"]) : string.Empty,
                        ShipmentController = dr["ShipmentController"] != DBNull.Value ? Convert.ToString(dr["ShipmentController"]) : string.Empty,
                        shipmentcontroller_Guid = dr["shipmentcontroller_Guid"] != DBNull.Value ? Convert.ToString(dr["shipmentcontroller_Guid"]) : string.Empty,
                        shipmenttype = dr["shipmenttype"] != DBNull.Value ? Convert.ToString(dr["shipmenttype"]) : string.Empty,
                        shipmenttypeid_Guid = dr["shipmenttypeid_Guid"] != DBNull.Value ? Convert.ToString(dr["shipmenttypeid_Guid"]) : string.Empty,
                        shipper_customer_Guid = dr["shipper_customer_Guid"] != DBNull.Value ? Convert.ToString(dr["shipper_customer_Guid"]) : string.Empty,
                        statusid = dr["statusid"] != DBNull.Value ? Convert.ToInt32(dr["statusid"]) : 0,
                        statusname = dr["statusname"] != DBNull.Value ? Convert.ToString(dr["statusname"]) : string.Empty,
                        trackingno_BITS = dr["trackingno_BITS"] != DBNull.Value ? Convert.ToString(dr["trackingno_BITS"]) : string.Empty,
                        transport_expenses = dr["transport_expenses"] != DBNull.Value ? Convert.ToString(dr["transport_expenses"]) : string.Empty,
                        userclearancefees = dr["userclearancefees"] != DBNull.Value ? Convert.ToString(dr["userclearancefees"]) : string.Empty,
                        IsOnline = dr["IsOnline"] != DBNull.Value ? Convert.ToString(dr["IsOnline"]) : string.Empty,
                        VaultIn_Branch = dr["VaultIn_Branch"] != DBNull.Value ? Convert.ToString(dr["VaultIn_Branch"]) : string.Empty,
                        Is_FTWZ = dr["Is_FTWZ"] != DBNull.Value ? Convert.ToBoolean(dr["Is_FTWZ"]) : false,
                        FTWZ_Name = dr["FTWZ_Name"] != DBNull.Value ? Convert.ToString(dr["FTWZ_Name"]) : string.Empty,
                        InBound_OutBound = dr["InBound_OutBound"] != DBNull.Value ? Convert.ToString(dr["InBound_OutBound"]) : string.Empty,
                        out_bound_type = dr["out_bound_type"] != DBNull.Value ? Convert.ToString(dr["out_bound_type"]) : string.Empty,
                        Typeofdelivery = dr["Typeofdelivery"] != DBNull.Value ? Convert.ToString(dr["Typeofdelivery"]) : string.Empty,
                        Delivery_Destination_VaultIn_Branch = dr["Delivery_Destination_VaultIn_Branch"] != DBNull.Value ? Convert.ToString(dr["Delivery_Destination_VaultIn_Branch"]) : string.Empty,
                        InTranstBranch = dr["InTranstBranch"] != DBNull.Value ? Convert.ToString(dr["InTranstBranch"]) : string.Empty,
                        DeliveryCustomer = dr["DeliveryCustomer"] != DBNull.Value ? Convert.ToString(dr["DeliveryCustomer"]) : string.Empty,
                        DeliveryAddress = dr["DeliveryAddress"] != DBNull.Value ? Convert.ToString(dr["DeliveryAddress"]) : string.Empty,
                        delivery_customer_gstnno = dr["delivery_customer_gstnno"] != DBNull.Value ? Convert.ToString(dr["delivery_customer_gstnno"]) : string.Empty,
                        VehicleNo = dr["VehicleNo"] != DBNull.Value ? Convert.ToString(dr["VehicleNo"]) : string.Empty,
                        VaultModeOfTansfer = dr["modeoftransport_domestic"] != DBNull.Value ? Convert.ToString(dr["modeoftransport_domestic"]) : string.Empty,
                        pickupdate = dr["pickupdate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["pickupdate"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        BrinksDocNo = dr["BrinksDocNo"] != DBNull.Value ? Convert.ToString(dr["BrinksDocNo"]) : string.Empty,
                        PrimaryPickupBrinksDocNo = dr["PrimaryPickupBrinksDocNo"] != DBNull.Value ? Convert.ToString(dr["PrimaryPickupBrinksDocNo"]) : string.Empty
                    });
                }
                /*START : Direct Shippment -> Shipment Controller= direct -> Status Should be Delived - April2023 - Anitha Byval */
                listcommodity.ForEach(s =>
                {
                    s.statusname = (!s.Is_FTWZ && (s.ShipmentController == "Direct") && (s.statusname.ToLower().Trim() == "vault in")) ? "Delivered" : s.statusname;
                });
                //END
            }
            catch (Exception ex)
            {
                throw;
            }

            return listcommodity;
        }

        public List<ShipmentCreationListModel> Search_ShipmetStatusDomestic(string statusearch, string mawbno, Guid Consignee, string Branch, string FromDate, string Todate, string datetype, string RoundTrip)
        {
            List<ShipmentModel.ShipDetailModel.ShipmentCreationListModel> listcommodity = new List<ShipmentModel.ShipDetailModel.ShipmentCreationListModel>();
            int statusid = 0;
            if (statusearch != "")
            {
                statusid = Convert.ToInt32(statusearch);
            }

            try
            {
                SqlParameter[] param1 = {
                    new SqlParameter("@shipper_customer_Guid", Consignee),
                    new SqlParameter("@branchids", Branch),
                    new SqlParameter("@statusid", statusid),
                    new SqlParameter("@invoiceno", mawbno),
                    new SqlParameter("@datetype", datetype),
                    new SqlParameter("@fromdate", FromDate),
                    new SqlParameter("@todate", Todate),
                    new SqlParameter("@isRoundTrip", RoundTrip)
                };
                ds = _dbConn.GetStoreProcedureResult_DatasetDoM("usp_SearchShipment_DOM", param1);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodity.Add(new ShipmentModel.ShipDetailModel.ShipmentCreationListModel
                    {
                        shipper_name = dr["shipper_name"] != DBNull.Value ? Convert.ToString(dr["shipper_name"]) : string.Empty,
                        shipmentid = dr["shipmentid"] != DBNull.Value ? Convert.ToString(dr["shipmentid"]) : string.Empty,
                        parent_shipment_Guid = dr["parent_shipment_Guid"] != DBNull.Value ? Convert.ToString(dr["parent_shipment_Guid"]) : string.Empty,
                        consignee_name = dr["consignee_name"] != DBNull.Value ? Convert.ToString(dr["consignee_name"]) : string.Empty,
                        mawbno = dr["mawbno"] != DBNull.Value ? Convert.ToString(dr["mawbno"]) : string.Empty,
                        billofentry = dr["billofentry"] != DBNull.Value ? Convert.ToString(dr["billofentry"]) : string.Empty,
                        brinksliablity = dr["brinksliablity"] != DBNull.Value ? Convert.ToString(dr["brinksliablity"]) : string.Empty,
                        carrier = dr["carrier"] != DBNull.Value ? Convert.ToString(dr["carrier"]) : string.Empty,
                        carrier_Guid = dr["carrier_Guid"] != DBNull.Value ? Convert.ToString(dr["carrier_Guid"]) : string.Empty,
                        commodityGroup = dr["commodityGroup"] != DBNull.Value ? Convert.ToString(dr["commodityGroup"]) : string.Empty,
                        commoditygroup_Guid = dr["commoditygroup_Guid"] != DBNull.Value ? Convert.ToString(dr["commoditygroup_Guid"]) : string.Empty,
                        consignee_customer_Guid = dr["consignee_customer_Guid"] != DBNull.Value ? Convert.ToString(dr["consignee_customer_Guid"]) : string.Empty,
                        customvalue = dr["customvalue"] != DBNull.Value ? Convert.ToString(dr["customvalue"]) : string.Empty,
                        destination_duty_tax = dr["destination_duty_tax"] != DBNull.Value ? Convert.ToString(dr["destination_duty_tax"]) : string.Empty,
                        executiondate = dr["executiondate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["executiondate"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        grossweight = Convert.ToString(dr["grossweight"]),
                        invoicedate = dr["invoicedate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["invoicedate"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        invoiceno = dr["invoiceno"] != DBNull.Value ? Convert.ToString(dr["invoiceno"]) : string.Empty,
                        invoicevalue = dr["invoicevalue"] != DBNull.Value ? Convert.ToString(dr["invoicevalue"]) : string.Empty,
                        ispackinglistrequired = dr["ispackinglistrequired"] != DBNull.Value ? Convert.ToBoolean(dr["ispackinglistrequired"]) : false,
                        modeoftransport = dr["modeoftransport"] != DBNull.Value ? Convert.ToString(dr["modeoftransport"]) : string.Empty,
                        modeoftransportid_Guid = dr["modeoftransportid_Guid"] != DBNull.Value ? Convert.ToString(dr["modeoftransportid_Guid"]) : string.Empty,
                        netweight = dr["netweight"] != DBNull.Value ? Convert.ToString(dr["netweight"]) : string.Empty,
                        no_of_quantity = dr["no_of_quantity"] != DBNull.Value ? Convert.ToString(dr["no_of_quantity"]) : string.Empty,
                        number_of_pallet = dr["number_of_pallet"] != DBNull.Value ? Convert.ToString(dr["number_of_pallet"]) : string.Empty,
                        OfflineSite_code = dr["OfflineSite_code"] != DBNull.Value ? Convert.ToString(dr["OfflineSite_code"]) : string.Empty,
                        OfflineSite_Guid = dr["OfflineSite_Guid"] != DBNull.Value ? Convert.ToString(dr["OfflineSite_Guid"]) : string.Empty,
                        OfflineSite_name = dr["OfflineSite_name"] != DBNull.Value ? Convert.ToString(dr["OfflineSite_name"]) : string.Empty,
                        originsite_code = dr["originsite_code"] != DBNull.Value ? Convert.ToString(dr["originsite_code"]) : string.Empty,
                        originsite_name = dr["originsite_name"] != DBNull.Value ? Convert.ToString(dr["originsite_name"]) : string.Empty,
                        origin_site_Guid = dr["origin_site_Guid"] != DBNull.Value ? Convert.ToString(dr["origin_site_Guid"]) : string.Empty,
                        port_of_clearance_name = dr["port_of_clearance_name"] != DBNull.Value ? Convert.ToString(dr["port_of_clearance_name"]) : string.Empty,
                        port_of_clearance_site_code = dr["port_of_clearance_site_code"] != DBNull.Value ? Convert.ToString(dr["port_of_clearance_site_code"]) : string.Empty,
                        port_of_clearance_site_Guid = dr["port_of_clearance_site_Guid"] != DBNull.Value ? Convert.ToString(dr["port_of_clearance_site_Guid"]) : string.Empty,
                        remarks = dr["remarks"] != DBNull.Value ? Convert.ToString(dr["remarks"]) : string.Empty,
                        schedule_arrival_date = dr["schedule_arrival_date"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["schedule_arrival_date"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        servicetype = dr["servicetype"] != DBNull.Value ? Convert.ToString(dr["servicetype"]) : string.Empty,
                        servicetype_Guid = dr["servicetype_Guid"] != DBNull.Value ? Convert.ToString(dr["servicetype_Guid"]) : string.Empty,
                        ShipmentController = dr["ShipmentController"] != DBNull.Value ? Convert.ToString(dr["ShipmentController"]) : string.Empty,
                        shipmentcontroller_Guid = dr["shipmentcontroller_Guid"] != DBNull.Value ? Convert.ToString(dr["shipmentcontroller_Guid"]) : string.Empty,
                        shipmenttype = dr["shipmenttype"] != DBNull.Value ? Convert.ToString(dr["shipmenttype"]) : string.Empty,
                        shipmenttypeid_Guid = dr["shipmenttypeid_Guid"] != DBNull.Value ? Convert.ToString(dr["shipmenttypeid_Guid"]) : string.Empty,
                        shipper_customer_Guid = dr["shipper_customer_Guid"] != DBNull.Value ? Convert.ToString(dr["shipper_customer_Guid"]) : string.Empty,
                        statusid = dr["statusid"] != DBNull.Value ? Convert.ToInt32(dr["statusid"]) : 0,
                        statusname = dr["statusname"] != DBNull.Value ? Convert.ToString(dr["statusname"]) : string.Empty,
                        trackingno_BITS = dr["trackingno_BITS"] != DBNull.Value ? Convert.ToString(dr["trackingno_BITS"]) : string.Empty,
                        transport_expenses = dr["transport_expenses"] != DBNull.Value ? Convert.ToString(dr["transport_expenses"]) : string.Empty,
                        userclearancefees = dr["userclearancefees"] != DBNull.Value ? Convert.ToString(dr["userclearancefees"]) : string.Empty,
                        IsOnline = dr["IsOnline"] != DBNull.Value ? Convert.ToString(dr["IsOnline"]) : string.Empty,
                        VaultIn_Branch = dr["VaultIn_Branch"] != DBNull.Value ? Convert.ToString(dr["VaultIn_Branch"]) : string.Empty,
                        Is_FTWZ = dr["Is_FTWZ"] != DBNull.Value ? Convert.ToBoolean(dr["Is_FTWZ"]) : false,
                        FTWZ_Name = dr["FTWZ_Name"] != DBNull.Value ? Convert.ToString(dr["FTWZ_Name"]) : string.Empty,
                        InBound_OutBound = dr["InBound_OutBound"] != DBNull.Value ? Convert.ToString(dr["InBound_OutBound"]) : string.Empty,
                        out_bound_type = dr["out_bound_type"] != DBNull.Value ? Convert.ToString(dr["out_bound_type"]) : string.Empty,
                        Typeofdelivery = dr["Typeofdelivery"] != DBNull.Value ? Convert.ToString(dr["Typeofdelivery"]) : string.Empty,
                        Delivery_Destination_VaultIn_Branch = dr["Delivery_Destination_VaultIn_Branch"] != DBNull.Value ? Convert.ToString(dr["Delivery_Destination_VaultIn_Branch"]) : string.Empty,
                        InTranstBranch = dr["InTranstBranch"] != DBNull.Value ? Convert.ToString(dr["InTranstBranch"]) : string.Empty,
                        DeliveryCustomer = dr["DeliveryCustomer"] != DBNull.Value ? Convert.ToString(dr["DeliveryCustomer"]) : string.Empty,
                        DeliveryAddress = dr["DeliveryAddress"] != DBNull.Value ? Convert.ToString(dr["DeliveryAddress"]) : string.Empty,
                        delivery_customer_gstnno = dr["delivery_customer_gstnno"] != DBNull.Value ? Convert.ToString(dr["delivery_customer_gstnno"]) : string.Empty,
                        VehicleNo = dr["VehicleNo"] != DBNull.Value ? Convert.ToString(dr["VehicleNo"]) : string.Empty,
                        VaultModeOfTansfer = dr["modeoftransport_domestic"] != DBNull.Value ? Convert.ToString(dr["modeoftransport_domestic"]) : string.Empty,
                        pickupdate = dr["pickupdate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["pickupdate"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        BrinksDocNo = dr["BrinksDocNo"] != DBNull.Value ? Convert.ToString(dr["BrinksDocNo"]) : string.Empty,
                        PrimaryPickupBrinksDocNo = dr["PrimaryPickupBrinksDocNo"] != DBNull.Value ? Convert.ToString(dr["PrimaryPickupBrinksDocNo"]) : string.Empty
                    });
                }
                listcommodity.ForEach(s =>
                {
                    s.statusname = (!s.Is_FTWZ && (s.ShipmentController == "Direct") && (s.statusname.ToLower().Trim() == "vault in")) ? "Delivered" : s.statusname;
                });

            }
            catch (Exception ex)
            {
                throw;
            }

            return listcommodity;
        }

        public Dictionary<string, string> Insert_SaveDarftShipmentDomestic(string shipperid, int branchid, string mawbno, string invoiceno, string mawbdate, string pickupdate, decimal netweight, int contentqty, string customevalue, decimal grossweight, string noofpackages, string commoditygroup_Guid, string routeno_pickup, string custodian1name_domestic, string vehicleno, string sealno, string liablitycoverdby, string billofentry, string invoicetype, string remarks, Guid shipper_customer_Guid, Guid netweight_UOM_Guid, Guid grossweight_UOM_Guid, Guid BillToCustomer, string shipperaddress, string primarypickup, string primarypickupbranchid, string gstno, string Docketno, string billEntryDate, string ispackinglistrequired, string wetrequired, bool isThisRoundTrip, string primaryGuid, string executiondate, DataTable multipleInvoicedt, DataTable dt_pack, int statusid)
        {
            if (multipleInvoicedt.Columns.Contains("DelCity"))
            {
                multipleInvoicedt.Columns.Remove("DelCity");
            }
            var result = new Dictionary<string, string>();
            int username = Convert.ToInt16(SessionParam.UserID);
            string country_guid = Convert.ToString(SessionParam.country_guid);
            Guid Shipmentid_Guid_Edit;
            try
            {
                if (!string.IsNullOrEmpty(shipperid))
                {
                    Shipmentid_Guid_Edit = new Guid(shipperid);
                }
                else
                {
                    Shipmentid_Guid_Edit = new Guid("00000000-0000-0000-0000-000000000000");
                }

                Guid HAW_GUID = new Guid();

                SqlParameter ShipmentidGuidEdit = new SqlParameter("@Shipmentid_Guid", Shipmentid_Guid_Edit);
                SqlParameter branch = new SqlParameter("@branchid", branchid);
                SqlParameter mawbdate1 = new SqlParameter("@mawbdate", mawbdate);
                SqlParameter pickupdate1 = new SqlParameter("@pickupdate", pickupdate);
                SqlParameter pickupdateadd = new SqlParameter("@Pickup_Address", shipperaddress);
                SqlParameter GSTNo = new SqlParameter("@pickup_customer_gstnno", gstno);
                SqlParameter shippercustomerguid = new SqlParameter("@shipper_customer_guid", shipper_customer_Guid);

                SqlParameter NetWeightGuid = new SqlParameter("@netweight_UOM_Guid", netweight_UOM_Guid);
                SqlParameter GrossWeightGuid = new SqlParameter("@grossweight_UOM_Guid", grossweight_UOM_Guid);
                SqlParameter BillCust = new SqlParameter("@BillToCustomer_Guid", BillToCustomer);

                SqlParameter invoiceno1 = new SqlParameter("@invoiceno", invoiceno);
                SqlParameter commoditygroup = new SqlParameter("@commoditygroupid", commoditygroup_Guid);
                SqlParameter grosseWt = new SqlParameter("@grossweight", grossweight);
                SqlParameter netwt = new SqlParameter("@netweight", netweight);
                SqlParameter contentquantity = new SqlParameter("@contentqty", contentqty);
                SqlParameter noofpackage = new SqlParameter("@noofpackages", noofpackages);
                SqlParameter routenopickup = new SqlParameter("@routeno_pickup", routeno_pickup);
                SqlParameter custodian1namedomestic = new SqlParameter("@custodian1name_domestic", custodian1name_domestic);
                SqlParameter vehicleno1 = new SqlParameter("@vehicleno", vehicleno);
                SqlParameter customeval = new SqlParameter("@customevalue", customevalue);
                SqlParameter sealno1 = new SqlParameter("@sealno", sealno);
                SqlParameter liablitycoverd = new SqlParameter("@liablitycoverdby", liablitycoverdby);
                SqlParameter billofentry1 = new SqlParameter("@billofentry", billofentry);
                SqlParameter invoicetype1 = new SqlParameter("@invoicetype", invoicetype);
                SqlParameter isprimarypickup = new SqlParameter("@isprimarypickup", primarypickup);
                SqlParameter isprimarypickupbranch = new SqlParameter("@primarypickupbranchid", primarypickupbranchid);
                SqlParameter docketno = new SqlParameter("@docketno", Docketno);
                SqlParameter billEntryofDate = new SqlParameter("@billEntryDate", billEntryDate);
                SqlParameter ispackinglist = new SqlParameter("@ispackinglistrequired", ispackinglistrequired);
                SqlParameter WetReq = new SqlParameter("@Isweightreq", wetrequired);
                SqlParameter isThisRoundTrip1 = new SqlParameter("@isThisRoundTrip", isThisRoundTrip);
                SqlParameter primarypickup_shipmentid_guid = new SqlParameter("@primarypickup_shipmentid_guid", primaryGuid);
                SqlParameter exceutiondate = new SqlParameter("@executiondate", executiondate);
                SqlParameter remarks1 = new SqlParameter("@Remarks", remarks);
                SqlParameter Status = new SqlParameter("@status", statusid);
                SqlParameter Shipmentval = new SqlParameter("@shipmentvalue", customevalue);
                SqlParameter Userid = new SqlParameter("@addedby", username);
                SqlParameter ship = new SqlParameter("@Shipment_Guid", SqlDbType.UniqueIdentifier);
                ship.Direction = ParameterDirection.Output;
                SqlParameter hawbid = new SqlParameter("@hawbid", SqlDbType.UniqueIdentifier);
                hawbid.Direction = ParameterDirection.Output;
                //UDT
                SqlParameter ShipUDT = new SqlParameter("@udt_TblDomesticShipmentInvoice_DOM", multipleInvoicedt);
                ShipUDT.SqlDbType = SqlDbType.Structured;
                ShipUDT.TypeName = "[dbo].[udt_TblDomesticShipmentInvoice_DOM]";

                SqlParameter packtable = new SqlParameter("@udtTblShipmentPackingList_DOM", dt_pack);
                packtable.SqlDbType = SqlDbType.Structured;
                packtable.TypeName = "[dbo].[udtTblShipmentPackingList_DOM]";

                SqlParameter oup = new SqlParameter("@retStatus", SqlDbType.VarChar, 25);
                oup.Direction = ParameterDirection.Output;
                SqlParameter oup1 = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000);
                oup1.Direction = ParameterDirection.Output;


                SqlParameter[] param = { ShipmentidGuidEdit, branch, mawbdate1, pickupdate1, pickupdateadd, GSTNo, shippercustomerguid, NetWeightGuid, GrossWeightGuid, BillCust, invoiceno1, commoditygroup, grosseWt, netwt, contentquantity, noofpackage, routenopickup, custodian1namedomestic, vehicleno1, customeval, sealno1, liablitycoverd, billofentry1, invoicetype1, isprimarypickup, isprimarypickupbranch, remarks1, Status, Shipmentval, Userid, ship, hawbid, docketno, billEntryofDate, ispackinglist, WetReq, isThisRoundTrip1, primarypickup_shipmentid_guid, exceutiondate, ShipUDT, packtable, oup, oup1 };

                result = _dbConn.GetExecuteScalarForDOM("usp_InsertShipmentDomestic_CommonButton_DOM", param);

                return result;

            }
            catch (Exception ex)
            {
                throw;
            }

        }


        public List<DomesticMultipleInvoiceviewmodel> getMultipleInvoiceShipmentDataOBDOM(Guid Shipmentid)
        {
            List<DomesticMultipleInvoiceviewmodel> listInvoices = new List<DomesticMultipleInvoiceviewmodel>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@parent_shipmentid_Guid", Shipmentid)
                };
                ds = _dbConn.GetStoreProcedureScalarResult("uspGetShipmentInvoiceDetailMainListing_DOM", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listInvoices.Add(new DomesticMultipleInvoiceviewmodel
                    {
                        commodityQtyType = dr["invoicedate"] != DBNull.Value ? Convert.ToString(dr["invoicedate"]) : string.Empty,
                        invoiceno = dr["invoiceno"] != DBNull.Value ? Convert.ToString(dr["invoiceno"]) : string.Empty,
                        //commoditytypied = dr["CommodityTypeDisplay"] != DBNull.Value ? Convert.ToString(dr["CommodityTypeDisplay"]) : string.Empty,
                        noofqty = Convert.ToInt32(dr["qty"]),
                        netweight = Convert.ToDecimal(dr["netweight"]),
                        delivery_customer_name = Convert.ToString(dr["DeliveryCustomer"]),
                        Delivery_Destination_VaultIn_Branchid = Convert.ToString(dr["DeliveryBranch"]),
                        Typeofdelivery = Convert.ToString(dr["Activity"])
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return listInvoices;
        }
        public List<DomesticMultipleInvoiceviewmodel> getInvoiceListDataDOM(string shipmentId)
        {
            List<DomesticMultipleInvoiceviewmodel> invoiceList = new List<DomesticMultipleInvoiceviewmodel>();
            SqlParameter sparam = new SqlParameter("@shipmentid_guid", new Guid(shipmentId));
            SqlParameter[] param = { sparam };
            try
            {
                var ds = _dbConn.GetStoreProcedureScalarResult("usp_GetShipmentInvoiceList_DOM", param);
                if (ds != null)
                {
                    dt = ds.Tables[0];
                    foreach (DataRow dr in dt.Rows)
                    {
                        invoiceList.Add(new DomesticMultipleInvoiceviewmodel
                        {
                            shipmentinvoiceid = (System.Guid)(dr["shipmentInvoceid"].ToString() == "00000000-0000-0000-0000-000000000000" ? default(Guid) : dr["shipmentInvoceid"]),
                            shipmentInvocecommodityid = (System.Guid)(dr["shipmentInvocecommodityid"].ToString() == "00000000-0000-0000-0000-000000000000" ? default(Guid) : dr["shipmentInvocecommodityid"]),
                            invoiceno = Convert.ToString(dr["invoiceno"]),
                            invoicedate = Convert.ToDateTime(dr["invoicedate"]),
                            invoicedate1 = Convert.ToString(dr["invoicedate1"]),
                            invoicevalue = Convert.ToDecimal(dr["invoicevalue"]),
                            commoditytypied = (System.Guid)(dr["commoditytypeid"]),
                            noofqty = Convert.ToInt32(dr["noofqty"]),
                            delivery_customer_guid = (Guid)(dr["delivery_customer_guid"] == DBNull.Value || dr["delivery_customer_guid"].ToString() == "00000000-0000-0000-0000-000000000000" ? default(Guid) : dr["delivery_customer_guid"]),
                            //delivery_customer_guid = (System.Guid)(dr["delivery_customer_guid"].ToString() == "00000000-0000-0000-0000-000000000000" ? default(Guid) : dr["delivery_customer_guid"]),//(System.Guid)(dr["delivery_customer_guid"]),
                            Delivery_Destination_VaultIn_Branchid = Convert.ToString(dr["Delivery_Destination_VaultIn_Branchid"]),
                            delivery_customer_name = Convert.ToString(dr["delivery_customer_Name"]),
                            modeoftransport_domestic = Convert.ToString(dr["modeoftransport_domestic"]),
                            netweight = Convert.ToDecimal(dr["netweight"]),
                            commodityQtyType = Convert.ToString(dr["CommodityType"]),
                            hsncode = Convert.ToString(dr["hsncode"]),
                            Transitbranch = Convert.ToString(dr["intransitbranchid"]),
                            vehicleno = Convert.ToString(dr["VehicalNo"]),
                            delivery_Address = Convert.ToString(dr["delivery_Address"]),
                            delivery_customer_gstnno = Convert.ToString(dr["delivery_customer_gstnno"]),
                            Typeofdelivery = Convert.ToString(dr["Typeofdelivery"]),
                            DelCity = Convert.ToString(dr["CityName"]),
                            DeliveryCity = (Guid)(dr["Delivery_City"] == DBNull.Value || dr["Delivery_City"].ToString() == "00000000-0000-0000-0000-000000000000" ? default(Guid) : dr["Delivery_City"]),
                            action = "UPDATE",
                        });
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return invoiceList;
        }
        public List<ShipmentRichemontMultipleInvoiceviewmodel> getRichemontInvoiceListDataDOM(string shipmentId)
        {
            List<ShipmentRichemontMultipleInvoiceviewmodel> invoiceList = new List<ShipmentRichemontMultipleInvoiceviewmodel>();
            SqlParameter sparam = new SqlParameter("@shipmentid_guid", new Guid(shipmentId));
            SqlParameter[] param = { sparam };
            try
            {
                var ds = _dbConn.GetStoreProcedureScalarResult("usp_GetShipmentInvoiceList_Richemont", param);
                if (ds != null)
                {
                    dt = ds.Tables[0];
                    foreach (DataRow dr in dt.Rows)
                    {
                        invoiceList.Add(new ShipmentRichemontMultipleInvoiceviewmodel
                        {
                            shipmentinvoiceid = dr["shipmentInvoceid"] != DBNull.Value
                                ? (Guid)dr["shipmentInvoceid"]
                                : Guid.Empty,
                            shipmentInvocecommodityid = dr["shipmentInvocecommodityid"] != DBNull.Value
                                ? (Guid)dr["shipmentInvocecommodityid"]
                                : Guid.Empty,
                            invoiceno = dr["invoiceno"]?.ToString(),
                            invoicedate = dr["invoicedate"] != DBNull.Value
                                        ? Convert.ToDateTime(dr["invoicedate"])
                                        : DateTime.UtcNow,
                            invoicedate1 = dr["invoicedate1"]?.ToString(),
                            invoicevalue = dr["invoicevalue"] != DBNull.Value
                                ? Convert.ToDecimal(dr["invoicevalue"])
                                : 0,
                            commoditytypied = dr["commoditytypeid"] != DBNull.Value
                                ? (Guid)dr["commoditytypeid"]
                                : Guid.Empty,
                            noofqty = dr["noofqty"] != DBNull.Value
                                ? Convert.ToInt32(dr["noofqty"])
                                : 0,
                            delivery_customer_guid = dr["delivery_customer_guid"] != DBNull.Value
                                ? (Guid)dr["delivery_customer_guid"]
                                : Guid.Empty,
                            Delivery_Destination_VaultIn_Branchid = dr["Delivery_Destination_VaultIn_Branchid"]?.ToString(),
                            delivery_customer_name = dr["delivery_customer_name"]?.ToString(),
                            customername = dr["delivery_customer_dom"]?.ToString(),
                            modeoftransport_domestic = dr["modeoftransport_domestic"]?.ToString(),
                            netweight = dr["netweight"] != DBNull.Value
                                ? Convert.ToDecimal(dr["netweight"])
                                : 0,
                            Brand = dr["Brand"].ToString(),
                            commodityQtyType = dr["CommodityType"]?.ToString(),
                            hsncode = dr["hsncode"]?.ToString(),
                            VaultInBranch = dr["vaultin_branch"]?.ToString(),
                            DeliveryBranch = dr["delivery_branch"]?.ToString(),
                            Transitbranch = dr["intransitbranchid"]?.ToString(),
                            vehicleno = dr["VehicalNo"]?.ToString(),
                            delivery_Address = dr["delivery_Address"]?.ToString(),
                            delivery_customer_gstnno = dr["delivery_customer_gstnno"]?.ToString(),
                            Typeofdelivery = dr["Typeofdelivery"]?.ToString(),
                            action = "UPDATE",
                        });
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return invoiceList;
        }
        public List<DomesticMultipleInvoiceviewmodel> getMultipleInvoiceShipmentDataDOM(Guid Shipmentid)
        {
            List<DomesticMultipleInvoiceviewmodel> listInvoices = new List<DomesticMultipleInvoiceviewmodel>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@parent_shipmentid_Guid", Shipmentid)
                };
                ds = _dbConn.GetStoreProcedureScalarResult("uspGetShipmentInvoiceDetailMainListing_DOM", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listInvoices.Add(new DomesticMultipleInvoiceviewmodel
                    {
                        commodityQtyType = dr["invoicedate"] != DBNull.Value ? Convert.ToString(dr["invoicedate"]) : string.Empty,
                        invoiceno = dr["invoiceno"] != DBNull.Value ? Convert.ToString(dr["invoiceno"]) : string.Empty,
                        //commoditytypied = dr["CommodityTypeDisplay"] != DBNull.Value ? Convert.ToString(dr["CommodityTypeDisplay"]) : string.Empty,
                        noofqty = Convert.ToInt32(dr["qty"]),
                        netweight = Convert.ToDecimal(dr["netweight"]),
                        delivery_customer_name = Convert.ToString(dr["DeliveryCustomer"]),
                        Delivery_Destination_VaultIn_Branchid = Convert.ToString(dr["DeliveryBranch"]),
                        Typeofdelivery = Convert.ToString(dr["Activity"])
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return listInvoices;
        }
        //insert packinglist added by rupali
        public int insertOutBoundPackingListData(DataTable dt, int username, string shipmentid, string inboundshipmentid, string out_bound_type)
        {
            int result = 0;
            try
            {
                dt.Columns.Remove("CommodityName");
                dt.Columns.Remove("MawbNo");
                dt.Columns.Remove("shipment_commodity_id");
                dt.Columns.Remove("invoiceno");
                dt.Columns.Remove("inbound_invoice_no");
                //      dt.Columns.Add("InOz");
                SqlParameter pTableValue = new SqlParameter("@udt_TblShipmentPackingList", dt);
                pTableValue.SqlDbType = SqlDbType.Structured;
                pTableValue.TypeName = "[dbo].[udt_TblShipmentPackingList]";
                SqlParameter puName = new SqlParameter("@UserName", username);
                SqlParameter pushipmentid = new SqlParameter("@Shipmentid_Guid_Edit", new Guid(shipmentid));
                SqlParameter inboundshipmentid1 = new SqlParameter("@InBoundShipmentid_Guid", new Guid(inboundshipmentid));
                SqlParameter out_bound_type1 = new SqlParameter("@out_bound_type", out_bound_type);
                SqlParameter[] param = { pTableValue, puName, pushipmentid, inboundshipmentid1, out_bound_type1 };

                //   result = _dbConn.GetExecuteScalarForUDT("usp_InsertShipmentPackingList", param);
                result = _dbConn.GetExecuteScalarForUDT("usp_InsertOBANDUpdateIBShipmentPackingList", param);

            }
            catch (Exception)
            {
                throw;
            }
            return result;
        }
        public int InsetVaultTransferPackingListData(DataTable dt, int username, string shipmentid, string inboundshipmentid)
        {
            int result = 0;
            try
            {
                dt.Columns.Remove("CommodityName");
                dt.Columns.Remove("MawbNo");
                dt.Columns.Remove("shipment_commodity_id");
                dt.Columns.Remove("invoiceno");
                dt.Columns.Remove("inbound_invoice_no");
                //      dt.Columns.Add("InOz");
                SqlParameter pTableValue = new SqlParameter("@udt_TblShipmentPackingList", dt);
                pTableValue.SqlDbType = SqlDbType.Structured;
                pTableValue.TypeName = "[dbo].[udt_TblShipmentPackingList]";
                SqlParameter puName = new SqlParameter("@UserName", username);
                SqlParameter pushipmentid = new SqlParameter("@Shipmentid_Guid_Edit", new Guid(shipmentid));
                SqlParameter inboundshipmentid1 = new SqlParameter("@InBoundShipmentid_Guid", new Guid(inboundshipmentid));
                SqlParameter[] param = { pTableValue, puName, pushipmentid, inboundshipmentid1 };

                //   result = _dbConn.GetExecuteScalarForUDT("usp_InsertShipmentPackingList", param);
                result = _dbConn.GetExecuteScalarForUDT("usp_InsertVaultTransferShipmentPackingList", param);

            }
            catch (Exception)
            {
                throw;
            }
            return result;
        }

        
        //fetch packinglist added by rupali
        public List<Pakcingviewmodel> getPackingListData(string shipmentId)
        {
          
            List<Pakcingviewmodel> pckList = new List<Pakcingviewmodel>();
            SqlParameter sparam = new SqlParameter("@shipemntId", new Guid(shipmentId));
            SqlParameter[] param = { sparam };
            try
            {
            var ds = _dbConn.GetStoreProcedureScalarResult("usp_GetShipmentPackingList", param);
            if (ds != null)
            {
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    pckList.Add(new Pakcingviewmodel
                    {
                        packinglistid = (System.Guid)(dr["packingListid"]),
                        shipmentid_Guid = (System.Guid)(dr["shipmentid_Guid"]),
                        hawbid_Guid = (System.Guid)(dr["hawbid_Guid"]),
                        //weight_UOM_Guid = (System.Guid)(dr["weight_UOM_Guid"]),
                        bar_type_Guid = (System.Guid)(dr["bar_type_Guid"]),
                        weight_Unit = Convert.ToString(dr["weight_Unit"]),
                        weight_UOM_Guid = (System.Guid)(dr["weight_UOM_Guid"]),
                        barno = Convert.ToString(dr["barno"]),
                        boxmark = Convert.ToString(dr["boxmark"]),
                        brand = Convert.ToString(dr["brand"]),
                        fineness = Convert.ToString(dr["fineness"]),
                        statusid = Convert.ToInt32(dr["statusid"]),
                        weight = Convert.ToDecimal(dr["weight"]),
                        action = "UPDATE",
                        shipment_invoice_commodity_id = (System.Guid)(dr["shipment_invoice_commodity_id"].ToString() == "" || dr["shipment_invoice_commodity_id"].ToString() == "00000000-0000-0000-0000-000000000000" ? default(Guid) : dr["shipment_invoice_commodity_id"]),
                        shipment_invoice_id = (System.Guid)(dr["shipment_invoice_id"].ToString() == "" || dr["shipment_invoice_id"].ToString() == "00000000-0000-0000-0000-000000000000" ? default(Guid) : dr["shipment_invoice_id"]),
                        shipment_commodity_id = (System.Guid)(dr["shipment_commodity_id"]),
                        containerno = Convert.ToString(dr["containerno"]),
                        InKgs = Convert.ToDecimal(dr["InKgs"]),
                        InOz = Convert.ToDecimal(dr["InOz"])
                    });
                }
            }
            }
            catch (Exception ex)
            {

                
            }
            return pckList;
        }
        //added by rupali 12-03-2018
        public DataSet getShipmentDetailForEDIT(string shipmentId)
        {
            List<Pakcingviewmodel> pckList = new List<Pakcingviewmodel>();
            SqlParameter sparam = new SqlParameter("@shipmentid_Guid", shipmentId);
            SqlParameter[] param = { sparam };

            var ds = _dbConn.GetStoreProcedureScalarResult("usp_GetShipmentDetailForEDIT", param);
            var hwabdt = ds.Tables[3];
            hwabdt.Columns.Add("action", typeof(System.String));
            hwabdt.Columns["action"].Expression = "'UPDATE'";
            var dt = ds.Tables[4];
            dt.Columns.Add("dbStatus", typeof(System.String));
            dt.Columns["dbStatus"].Expression = "'inserted'";
            dt.Columns.Add("action", typeof(System.String));
            dt.Columns["action"].Expression = "'UPDATE'";
            return ds;
        }

        public DataSet getShipmentDetailForEDITDOM(string shipmentId)
        {
            List<Pakcingviewmodel> pckList = new List<Pakcingviewmodel>();
            SqlParameter sparam = new SqlParameter("@shipmentid_Guid", shipmentId);
            SqlParameter[] param = { sparam };

            var ds = _dbConn.GetStoreProcedureScalarResult("uspGetShipmentDetailForOpenDetail_DOM", param);
            var hwabdt = ds.Tables[1];
            hwabdt.Columns.Add("action", typeof(System.String));
            hwabdt.Columns["action"].Expression = "'UPDATE'";
            var dt = ds.Tables[2];
            dt.Columns.Add("dbStatus", typeof(System.String));
            dt.Columns["dbStatus"].Expression = "'inserted'";
            dt.Columns.Add("action", typeof(System.String));
            dt.Columns["action"].Expression = "'UPDATE'";
            return ds;
        }
        public ShipmentCreationListModel getShipmentDetailForView(string shipmentId)
        {
            List<Pakcingviewmodel> pckList = new List<Pakcingviewmodel>();
       
            SqlParameter sparam = new SqlParameter("@shipmentid_Guid", shipmentId);
            SqlParameter[] param = { sparam };
            ShipmentCreationListModel details = new ShipmentCreationListModel();
            try
            {
                var ds = _dbConn.GetStoreProcedureScalarResult("usp_GetShipmentDetailForView", param);
            if (ds != null)
            {
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    details = new ShipmentCreationListModel
                    {
                        shipper_name = Convert.ToString(dr["shipperName"]),
                        shipmentid = Convert.ToString(dr["shipmentid"]),
                        consignee_name = Convert.ToString(dr["consineeName"]),
                        mawbno = Convert.ToString(dr["mawbno"])
                    };
                }
            }


            }
            catch (Exception ex)
            {

             
            }
            return details;
        }

        public List<ShipmentCreationListModel> getshipmentDetails()
        {
            List<ShipmentCreationListModel> List = new List<ShipmentCreationListModel>();
            try
            {
            var ds = _dbConn.GetStoreProcedureScalarResult("usp_GetShipmentDetail", null);
            if (ds != null)
            {
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    var details = new ShipmentCreationListModel
                    {
                        shipper_name = dr["shipper_name"] != DBNull.Value ? Convert.ToString(dr["shipper_name"]) : string.Empty,
                        shipmentid = dr["shipmentid"] != DBNull.Value ? Convert.ToString(dr["shipmentid"]) : string.Empty,
                        consignee_name = dr["consignee_name"] != DBNull.Value ? Convert.ToString(dr["consignee_name"]) : string.Empty,
                        mawbno = dr["mawbno"] != DBNull.Value ? Convert.ToString(dr["mawbno"]) : string.Empty,
                        billofentry = dr["billofentry"] != DBNull.Value ? Convert.ToString(dr["billofentry"]) : string.Empty,
                        brinksliablity = dr["brinksliablity"] != DBNull.Value ? Convert.ToString(dr["brinksliablity"]) : string.Empty,
                        carrier = dr["carrier"] != DBNull.Value ? Convert.ToString(dr["carrier"]) : string.Empty,
                        carrier_Guid = dr["carrier_Guid"] != DBNull.Value ? Convert.ToString(dr["carrier_Guid"]) : string.Empty,
                        commodityGroup = dr["commodityGroup"] != DBNull.Value ? Convert.ToString(dr["commodityGroup"]) : string.Empty,
                        commoditygroup_Guid = dr["commoditygroup_Guid"] != DBNull.Value ? Convert.ToString(dr["commoditygroup_Guid"]) : string.Empty,
                        consignee_customer_Guid = dr["consignee_customer_Guid"] != DBNull.Value ? Convert.ToString(dr["consignee_customer_Guid"]) : string.Empty,
                        customvalue = dr["customvalue"] != DBNull.Value ? Convert.ToString(dr["customvalue"]) : string.Empty,
                        destination_duty_tax = dr["destination_duty_tax"] != DBNull.Value ? Convert.ToString(dr["destination_duty_tax"]) : string.Empty,
                        executiondate = dr["executiondate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["executiondate"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        grossweight = Convert.ToString(dr["grossweight"]),
                        invoicedate = dr["invoicedate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["invoicedate"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        invoiceno = dr["invoiceno"] != DBNull.Value ? Convert.ToString(dr["invoiceno"]) : string.Empty,
                        invoicevalue = dr["invoicevalue"] != DBNull.Value ? Convert.ToString(dr["invoicevalue"]) : string.Empty,
                        ispackinglistrequired = dr["ispackinglistrequired"] != DBNull.Value ? Convert.ToBoolean(dr["ispackinglistrequired"]) : false,
                        modeoftransport = dr["modeoftransport"] != DBNull.Value ? Convert.ToString(dr["modeoftransport"]) : string.Empty,
                        modeoftransportid_Guid = dr["modeoftransportid_Guid"] != DBNull.Value ? Convert.ToString(dr["modeoftransportid_Guid"]) : string.Empty,
                        netweight = dr["netweight"] != DBNull.Value ? Convert.ToString(dr["netweight"]) : string.Empty,
                        no_of_quantity = dr["no_of_quantity"] != DBNull.Value ? Convert.ToString(dr["no_of_quantity"]) : string.Empty,
                        number_of_pallet = dr["number_of_pallet"] != DBNull.Value ? Convert.ToString(dr["number_of_pallet"]) : string.Empty,
                        OfflineSite_code = dr["OfflineSite_code"] != DBNull.Value ? Convert.ToString(dr["OfflineSite_code"]) : string.Empty,
                        OfflineSite_Guid = dr["OfflineSite_Guid"] != DBNull.Value ? Convert.ToString(dr["OfflineSite_Guid"]) : string.Empty,
                        OfflineSite_name = dr["OfflineSite_name"] != DBNull.Value ? Convert.ToString(dr["OfflineSite_name"]) : string.Empty,
                        originsite_code = dr["originsite_code"] != DBNull.Value ? Convert.ToString(dr["originsite_code"]) : string.Empty,
                        originsite_name = dr["originsite_name"] != DBNull.Value ? Convert.ToString(dr["originsite_name"]) : string.Empty,
                        origin_site_Guid = dr["origin_site_Guid"] != DBNull.Value ? Convert.ToString(dr["origin_site_Guid"]) : string.Empty,
                        port_of_clearance_name = dr["port_of_clearance_name"] != DBNull.Value ? Convert.ToString(dr["port_of_clearance_name"]) : string.Empty,
                        port_of_clearance_site_code = dr["port_of_clearance_site_code"] != DBNull.Value ? Convert.ToString(dr["port_of_clearance_site_code"]) : string.Empty,
                        port_of_clearance_site_Guid = dr["port_of_clearance_site_Guid"] != DBNull.Value ? Convert.ToString(dr["port_of_clearance_site_Guid"]) : string.Empty,
                        remarks = dr["remarks"] != DBNull.Value ? Convert.ToString(dr["remarks"]) : string.Empty,
                        schedule_arrival_date = dr["schedule_arrival_date"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["schedule_arrival_date"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        servicetype = dr["servicetype"] != DBNull.Value ? Convert.ToString(dr["servicetype"]) : string.Empty,
                        servicetype_Guid = dr["servicetype_Guid"] != DBNull.Value ? Convert.ToString(dr["servicetype_Guid"]) : string.Empty,
                        ShipmentController = dr["ShipmentController"] != DBNull.Value ? Convert.ToString(dr["ShipmentController"]) : string.Empty,
                        shipmentcontroller_Guid = dr["shipmentcontroller_Guid"] != DBNull.Value ? Convert.ToString(dr["shipmentcontroller_Guid"]) : string.Empty,
                        shipmenttype = dr["shipmenttype"] != DBNull.Value ? Convert.ToString(dr["shipmenttype"]) : string.Empty,
                        shipmenttypeid_Guid = dr["shipmenttypeid_Guid"] != DBNull.Value ? Convert.ToString(dr["shipmenttypeid_Guid"]) : string.Empty,
                        shipper_customer_Guid = dr["shipper_customer_Guid"] != DBNull.Value ? Convert.ToString(dr["shipper_customer_Guid"]) : string.Empty,
                        statusid = dr["statusid"] != DBNull.Value ? Convert.ToInt32(dr["statusid"]) : 0,
                        statusname = dr["statusname"] != DBNull.Value ? Convert.ToString(dr["statusname"]) : string.Empty,
                        trackingno_BITS = dr["trackingno_BITS"] != DBNull.Value ? Convert.ToString(dr["trackingno_BITS"]) : string.Empty,
                        transport_expenses = dr["transport_expenses"] != DBNull.Value ? Convert.ToString(dr["transport_expenses"]) : string.Empty,
                        userclearancefees = dr["userclearancefees"] != DBNull.Value ? Convert.ToString(dr["userclearancefees"]) : string.Empty,
                    };
                    List.Add(details);

                }
            }


            }
            catch (Exception)
            {

              
            }
            return List;
        }



        //Ashish Code 19-03-2018
        //public List<ShipmentModel.ShipDetailModel.CommodityGroup> GetCommodityGroup()
        //{
        //    List<ShipmentModel.ShipDetailModel.CommodityGroup> listcommodityGrp = new List<ShipmentModel.ShipDetailModel.CommodityGroup>();
        //    try
        //    {
        //        SqlParameter[] param = { new SqlParameter() };
        //        ds = _dbConn.GetStoreProcedureScalarResult("usp_GetCommodityGroup");
        //        dt = ds.Tables[0];
        //        foreach (DataRow dr in dt.Rows)
        //        {
        //            listcommodityGrp.Add(new ShipmentModel.ShipDetailModel.CommodityGroup
        //            {
        //                Guid = Convert.ToString(dr["guid"]),
        //                Name = Convert.ToString(dr["name"])
        //            });
        //        }
        //    }
        //    catch (Exception ex)
        //    {

        //    }

        //    return listcommodityGrp;
        //}


        public DataSet Get_ShipmentMultipledropdown()
        {
            try
            {
                SqlParameter[] param = { new SqlParameter() };
                ds = _dbConn.GetStoreProcedureResult_Dataset("multi_ShipmentDropdown");

            }
            catch (Exception ex)
            {

            }

            return ds;
        }

        public List<ShipmentModel.ShipDetailModel.Tblflight> GetFlight_List()
        {
            List<ShipmentModel.ShipDetailModel.Tblflight> listflight = new List<ShipmentModel.ShipDetailModel.Tblflight>();

            try
            {
                //SqlParameter[] param = { new SqlParameter() };
                //ds = _dbConn.GetStoreProcedureScalarResult("usp_GetBrinksSite", param);
                //dt = ds.Tables[0];

                SqlParameter[] param = { new SqlParameter() };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetFlightDetail");
                dt = ds.Tables[0];

                foreach (DataRow dr in dt.Rows)
                {
                    listflight.Add(new ShipmentModel.ShipDetailModel.Tblflight
                    {
                        Guid = (System.Guid)(dr["Flight_Guid"]),
                        flightno = Convert.ToString(dr["FlightNo"]),
                        FromAirPort = Convert.ToString(dr["FromAirPort"]),
                        ToAirPort = Convert.ToString(dr["ToAirPort"]),
                        FromCity = Convert.ToString(dr["FromCity"]),
                        ToCity = Convert.ToString(dr["ToCity"])
                    });
                }
            }
            catch (Exception ex)
            {


            }
            return listflight;

        }


        public DataSet GetCommodityTypeByGroupID(string CommodityGrID)
        {
            try
            {
                SqlParameter[] param = { new SqlParameter() };
                ds = _dbConn.GetStoreProcedureResult_Dataset("usp_GetCommodity");

            }
            catch (Exception ex)
            {

            }

            return ds;
        }
        //public DataSet Get_CommodityTypeByGroupID(string CommodityGrID)
        //{
        //    //Guid = "A79C90EF-92BB-4C5E-AF82-EF17ECA3E46F";
        //    List<ShipmentModel.ShipDetailModel.CommodityType> listcustomer = new List<ShipmentModel.ShipDetailModel.CommodityType>();

        //    try
        //    {
        //        SqlParameter[] param = { new SqlParameter("@commoditygroup_Guid", CommodityGrID) };
        //        ds = _dbConn.GetStoreProcedureScalarResult("usp_GetCommodity", param);

        //    }
        //    catch (Exception ex)
        //    {

        //    }
        //    return ds;

        //}
        public string InsertShipment(DataTable dtshipment, DataTable comdt, DataTable fdt, DataTable multipleInvoicedt)
        {
            string res = "";
            int username = Convert.ToInt16(SessionParam.UserID);
            string country_guid = Convert.ToString(SessionParam.country_guid);
            try
            {
                SqlParameter shiptable = new SqlParameter("@udt_TblShipmentMasterNew", dtshipment);
                shiptable.SqlDbType = SqlDbType.Structured;
                shiptable.TypeName = "[dbo].[udt_TblShipmentMasterNew]";

                SqlParameter comtable = new SqlParameter("@udt_TblShipmentCommodityDetail", comdt);
                comtable.SqlDbType = SqlDbType.Structured;
                comtable.TypeName = "[dbo].[udt_TblShipmentCommodityDetail]";

                SqlParameter ftable = new SqlParameter("@udt_TblShipmentFlightDetail", fdt);
                ftable.SqlDbType = SqlDbType.Structured;
                ftable.TypeName = "[dbo].[udt_TblShipmentFlightDetail]";
                multipleInvoicedt.Columns.Remove("IBInvoiceNumber");
                SqlParameter multipleInvoiceTable = new SqlParameter("@udt_TblShipmentInvoiceDetail", multipleInvoicedt);
                multipleInvoiceTable.SqlDbType = SqlDbType.Structured;
                multipleInvoiceTable.TypeName = "[dbo].[udt_TblShipmentInvoiceDetail]";

                SqlParameter uname = new SqlParameter("@UserName", username);
                SqlParameter country_guid1 = new SqlParameter("@country_guid", country_guid);
                

                SqlParameter oup = new SqlParameter("@Shipmentid_Guid", SqlDbType.UniqueIdentifier);
                oup.Direction = ParameterDirection.Output;


                SqlParameter[] param = { shiptable, comtable, ftable, multipleInvoiceTable, uname, country_guid1, oup };

                res = _dbConn.GetExecuteScalarForUDT_Return("usp_InsertShipmentHeader", param);


            }
            catch (Exception ex)
            {
                throw;
            }
            return res;
        }


        public string UpdateShipment(DataTable dtshipment, DataTable comdt, DataTable fdt, string shipment_id, DataTable multipleInvoicedt)
        {
            string res = "";
            int username = Convert.ToInt16(SessionParam.UserID);

            try
            {
                SqlParameter shiptable = new SqlParameter("@udt_TblShipmentMasterNew", dtshipment);
                shiptable.SqlDbType = SqlDbType.Structured;
                shiptable.TypeName = "[dbo].[udt_TblShipmentMasterNew]";

                SqlParameter comtable = new SqlParameter("@udt_TblShipmentCommodityDetail", comdt);
                comtable.SqlDbType = SqlDbType.Structured;
                comtable.TypeName = "[dbo].[udt_TblShipmentCommodityDetail]";

                SqlParameter ftable = new SqlParameter("@udt_TblShipmentFlightDetail", fdt);
                ftable.SqlDbType = SqlDbType.Structured;
                ftable.TypeName = "[dbo].[udt_TblShipmentFlightDetail]";
                multipleInvoicedt.Columns.Remove("IBInvoiceNumber");
                SqlParameter multipleInvoiceTable = new SqlParameter("@udt_TblShipmentInvoiceDetail", multipleInvoicedt);
                multipleInvoiceTable.SqlDbType = SqlDbType.Structured;
                multipleInvoiceTable.TypeName = "[dbo].[udt_TblShipmentInvoiceDetail]";

                SqlParameter uname = new SqlParameter("@UserName", username);

                SqlParameter oup = new SqlParameter("@Shipmentid_Guid", new Guid(shipment_id));
                oup.SqlDbType = SqlDbType.UniqueIdentifier;


                SqlParameter[] param = { shiptable, comtable, ftable, multipleInvoiceTable, uname, oup };

                res = _dbConn.GetExecuteScalarForUDT_Return("usp_UpdateShipmentHeader", param);
                return res;
            }
            catch (Exception)
            {
                throw;
            }
            
        }
        public DataSet GetPrimaryPickupDOM(string Customer_Group_Guid, string branch)
        {
            List<PrimaryPickup> listcustomer = new List<PrimaryPickup>();

            try
            {
                SqlParameter branch1 = new SqlParameter("@branchid", branch);
                SqlParameter customer1 = new SqlParameter("@Customer_Group_Guid", Customer_Group_Guid);

                SqlParameter[] param = { branch1, customer1 };

                ds = _dbConn.GetStoreProcedureScalarResult("GetPrimaryPickup_DOM", param);
                dt = ds.Tables[0];
            }
            catch (Exception ex)
            {

            }
            return ds;

        }
        public List<ShipmentModel.ShipDetailModel.CommodityGroupView> GetNewCommodityGroup()
        {
            List<ShipmentModel.ShipDetailModel.CommodityGroupView> listcommodity = new List<ShipmentModel.ShipDetailModel.CommodityGroupView>();
            try
            {
                SqlParameter[] param = { new SqlParameter() };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetCommodityGroup");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodity.Add(new ShipmentModel.ShipDetailModel.CommodityGroupView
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
        public List<ShipmentModel.ShipDetailModel.CommodityGroupView> GetRichemontCommodityGroup()
        {
            List<ShipmentModel.ShipDetailModel.CommodityGroupView> listcommodity = new List<ShipmentModel.ShipDetailModel.CommodityGroupView>();
            try
            {
                SqlParameter[] param = { new SqlParameter() };
                ds = _dbConn.GetStoreProcedureScalarResult("uspGetCommodityDetails_Richemont");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodity.Add(new ShipmentModel.ShipDetailModel.CommodityGroupView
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

        public List<ShipmentModel.ShipDetailModel.CommodityTypeViewModel> GetNewCommodityType(string commoditygroup_Guid)
        {
            // string Guid = "CC80278D-DD37-4372-8BF5-0D0B2CDF90E7";
            List<ShipmentModel.ShipDetailModel.CommodityTypeViewModel> listcommodity = new List<ShipmentModel.ShipDetailModel.CommodityTypeViewModel>();
            try
            {

                SqlParameter[] param = { new SqlParameter("@commoditygroup_Guid", commoditygroup_Guid) };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetCommodity", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodity.Add(new ShipmentModel.ShipDetailModel.CommodityTypeViewModel
                    {
                        guid = (System.Guid)(dr["guid"]),
                        description = Convert.ToString(dr["description"])
                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listcommodity;
        }

        public List<ShipmentModel.ShipDetailModel.Tblshipmentype> GetNewShipmentype()
        {
            List<ShipmentModel.ShipDetailModel.Tblshipmentype> listcommodity = new List<ShipmentModel.ShipDetailModel.Tblshipmentype>();
            try
            {
                SqlParameter[] param = { new SqlParameter() };
                ds = _dbConn.GetStoreProcedureScalarResult("multi_ShipmentDropdown");
                dt = ds.Tables[3];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodity.Add(new ShipmentModel.ShipDetailModel.Tblshipmentype
                    {
                        Guid = (System.Guid)(dr["Guid"]),
                        ShipmentType = Convert.ToString(dr["ShipmentType"])
                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listcommodity;
        }

        public List<ShipmentModel.ShipDetailModel.Tblshipmentcontroller> GetNewshipmentcontroller()
        {
            List<ShipmentModel.ShipDetailModel.Tblshipmentcontroller> listcommodity = new List<ShipmentModel.ShipDetailModel.Tblshipmentcontroller>();
            try
            {
                SqlParameter[] param = { new SqlParameter() };
                ds = _dbConn.GetStoreProcedureScalarResult("multi_ShipmentDropdown");
                dt = ds.Tables[4];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodity.Add(new ShipmentModel.ShipDetailModel.Tblshipmentcontroller
                    {
                        Guid = (System.Guid)(dr["Guid"]),
                        ShipmentController = Convert.ToString(dr["ShipmentController"])
                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listcommodity;
        }

        public List<ShipmentModel.ShipDetailModel.TblCommodityUOM> GetNewCommodityUOM()
        {
            List<ShipmentModel.ShipDetailModel.TblCommodityUOM> listcommodity = new List<ShipmentModel.ShipDetailModel.TblCommodityUOM>();
            try
            {
                SqlParameter[] param = { new SqlParameter() };
                ds = _dbConn.GetStoreProcedureScalarResult("multi_ShipmentDropdown");
                dt = ds.Tables[6];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodity.Add(new ShipmentModel.ShipDetailModel.TblCommodityUOM
                    {
                        Guid = (System.Guid)(dr["Guid"]),
                        Code = Convert.ToString(dr["Code"])
                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listcommodity;
        }

        public List<ShipmentModel.ShipDetailModel.Tblcarrier> GetNewcarrier()
        {
            List<ShipmentModel.ShipDetailModel.Tblcarrier> listcommodity = new List<ShipmentModel.ShipDetailModel.Tblcarrier>();
            try
            {
                SqlParameter[] param = { new SqlParameter() };
                ds = _dbConn.GetStoreProcedureScalarResult("multi_ShipmentDropdown");
                dt = ds.Tables[2];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodity.Add(new ShipmentModel.ShipDetailModel.Tblcarrier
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

        public List<ShipmentModel.ShipDetailModel.TblServiceType> GetNewServicelist()
        {
            List<ShipmentModel.ShipDetailModel.TblServiceType> listcommodity = new List<ShipmentModel.ShipDetailModel.TblServiceType>();
            try
            {
                SqlParameter[] param = { new SqlParameter() };
                ds = _dbConn.GetStoreProcedureScalarResult("multi_ShipmentDropdown");
                dt = ds.Tables[5];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodity.Add(new ShipmentModel.ShipDetailModel.TblServiceType
                    {
                        guid = (System.Guid)(dr["guid"]),
                        description = Convert.ToString(dr["description"])
                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listcommodity;
        }
        public List<ShipmentModel.ShipDetailModel.ModeTransfer> GetNewModetransfer()
        {
            List<ShipmentModel.ShipDetailModel.ModeTransfer> listcommodity = new List<ShipmentModel.ShipDetailModel.ModeTransfer>();
            try
            {
                SqlParameter[] param = { new SqlParameter() };
                ds = _dbConn.GetStoreProcedureScalarResult("multi_ShipmentDropdown");
                dt = ds.Tables[1];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodity.Add(new ShipmentModel.ShipDetailModel.ModeTransfer
                    {
                        Guid = (System.Guid)(dr["Guid"]),
                        Description = Convert.ToString(dr["Description"])
                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listcommodity;
        }

        public List<ShipmentModel.ShipDetailModel.TblCommodityUOM> GetUnitList()
        {
            List<ShipmentModel.ShipDetailModel.TblCommodityUOM> listcommodity = new List<ShipmentModel.ShipDetailModel.TblCommodityUOM>();
            try
            {
                SqlParameter[] param = { new SqlParameter() };
                ds = _dbConn.GetStoreProcedureScalarResult("multi_ShipmentDropdown");
                dt = ds.Tables[6];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodity.Add(new ShipmentModel.ShipDetailModel.TblCommodityUOM
                    {
                        Guid = (System.Guid)(dr["Guid"]),
                        Code = Convert.ToString(dr["Code"])
                    });
                }
            }
            catch (Exception ex)
            {

            }
            return listcommodity;
        }
        public List<ShipmentModel.ShipDetailModel.TblCommodityUOM> GetRealeseOrderType()
        {
            List<ShipmentModel.ShipDetailModel.TblCommodityUOM> listcommodity = new List<ShipmentModel.ShipDetailModel.TblCommodityUOM>();
            try
            {
                SqlParameter[] param = { new SqlParameter() };
                ds = _dbConn.GetStoreProcedureScalarResult("USP_GetReleaseOrderType");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodity.Add(new ShipmentModel.ShipDetailModel.TblCommodityUOM
                    {
                        ID = Convert.ToInt32(dr["releaseordertypeid"]),
                        Code = Convert.ToString(dr["releaseordertype"])
                    });
                }
            }
            catch (Exception ex)
            {

            }
            return listcommodity;
        }
        public List<ShipmentModel.ShipDetailModel.TblCustomerGroupMaster> GetCustomerCodeList()
        {
            List<ShipmentModel.ShipDetailModel.TblCustomerGroupMaster> listcommodity = new List<ShipmentModel.ShipDetailModel.TblCustomerGroupMaster>();
            try
            {
                SqlParameter[] param = { new SqlParameter() };
                ds = _dbConn.GetStoreProcedureScalarResult("multi_ShipmentDropdown");
                dt = ds.Tables[12];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodity.Add(new ShipmentModel.ShipDetailModel.TblCustomerGroupMaster
                    {
                        guid = (System.Guid)(dr["Guid"]),
                        Customer_Group_Code = Convert.ToString(dr["Customer_Group_Code"])
                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listcommodity;
        }
        public List<ShipmentModel.ShipDetailModel.Tblcarrier> GetCountryList()
        {
            List<ShipmentModel.ShipDetailModel.Tblcarrier> listcommodity = new List<ShipmentModel.ShipDetailModel.Tblcarrier>();
            try
            {
                SqlParameter[] param = { new SqlParameter() };
                ds = _dbConn.GetStoreProcedureScalarResult("multi_ShipmentDropdown");
                dt = ds.Tables[10];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodity.Add(new ShipmentModel.ShipDetailModel.Tblcarrier
                    {
                        guid = (System.Guid)(dr["Guid"]),
                        name = Convert.ToString(dr["Name"])
                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listcommodity;
        }

        public List<ShipmentModel.ShipDetailModel.TblCommodityUOM> GetBarList()
        {
            List<ShipmentModel.ShipDetailModel.TblCommodityUOM> listcommodity = new List<ShipmentModel.ShipDetailModel.TblCommodityUOM>();
            try
            {
                SqlParameter[] param = { new SqlParameter() };
                ds = _dbConn.GetStoreProcedureScalarResult("multi_ShipmentDropdown");
                dt = ds.Tables[9];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodity.Add(new ShipmentModel.ShipDetailModel.TblCommodityUOM
                    {
                        Guid = (System.Guid)(dr["Guid"]),
                        Code = Convert.ToString(dr["Name"])
                    });
                }
            }
            catch (Exception ex)
            {

            }
            return listcommodity;
        }
        public List<ShipmentModel.ShipDetailModel.TblCommodityUOM> GetCurrencyList()
        {
            List<ShipmentModel.ShipDetailModel.TblCommodityUOM> listCurrency = new List<TblCommodityUOM>();
            try
            {
                SqlParameter[] param = { new SqlParameter() };
                ds = _dbConn.GetStoreProcedureScalarResult("multi_ShipmentDropdown");
                dt = ds.Tables[8];
                foreach (DataRow dr in dt.Rows)
                {
                    listCurrency.Add(new ShipmentModel.ShipDetailModel.TblCommodityUOM
                    {
                        Guid = (System.Guid)(dr["Guid"]),
                        Code = Convert.ToString(dr["Code"])
                    });
                }
            }
            catch
            {
            }
            return listCurrency;
        }
        public List<ShipmentModel.ShipDetailModel.CommodityTypeViewModel> GetCommodityType(string commoditygroup_Guid)
        {
            List<ShipmentModel.ShipDetailModel.CommodityTypeViewModel> listcommodity = new List<ShipmentModel.ShipDetailModel.CommodityTypeViewModel>();
            try
            {

                SqlParameter[] param = { new SqlParameter("@Guid", commoditygroup_Guid) };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetWeightReq_Dom", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodity.Add(new ShipmentModel.ShipDetailModel.CommodityTypeViewModel
                    {
                        guid = (System.Guid)(dr["Guid"]),
                        description = Convert.ToString(dr["isweightrequired"])
                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listcommodity;
        }
        public List<ShipmentModel.ShipDetailModel.CommodityTypeViewModel> GetNEW_CommodityDefault()
        {
            // string Guid = "CC80278D-DD37-4372-8BF5-0D0B2CDF90E7";
            List<ShipmentModel.ShipDetailModel.CommodityTypeViewModel> listcommodity = new List<ShipmentModel.ShipDetailModel.CommodityTypeViewModel>();
            try
            {

                SqlParameter[] param = { new SqlParameter() };
                ds = _dbConn.GetStoreProcedureScalarResult("multi_ShipmentDropdown");
                dt = ds.Tables[7];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodity.Add(new ShipmentModel.ShipDetailModel.CommodityTypeViewModel
                    {
                        guid = (System.Guid)(dr["guid"]),
                        description = Convert.ToString(dr["description"])
                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listcommodity;
        }
        public List<ShipmentCreationListModel> Search_ShipmetStatus(string statusearch, string mawbno, Guid Shipper, Guid Consignee, string Branch, bool? isFTWZ)
        {
            List<ShipmentModel.ShipDetailModel.ShipmentCreationListModel> listcommodity = new List<ShipmentModel.ShipDetailModel.ShipmentCreationListModel>();
            int statusid = 0;
            if (statusearch != "")
            {
                statusid = Convert.ToInt32(statusearch);
            }

            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@shipper_customer_Guid", Shipper),
                    new SqlParameter("@consignee_customer_Guid", Consignee),
                    new SqlParameter("@branchids", Branch),
                    new SqlParameter("@statusid", statusid),
                    new SqlParameter("@mawbno", mawbno),
                    new SqlParameter("@isFTWZ", isFTWZ),
                };
                ds = _dbConn.GetStoreProcedureResult_Dataset("usp_SearchShipment", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodity.Add(new ShipmentModel.ShipDetailModel.ShipmentCreationListModel
                    {
                        shipper_name = dr["shipper_name"] != DBNull.Value ? Convert.ToString(dr["shipper_name"]) : string.Empty,
                        shipmentid = dr["shipmentid"] != DBNull.Value ? Convert.ToString(dr["shipmentid"]) : string.Empty,
                        consignee_name = dr["consignee_name"] != DBNull.Value ? Convert.ToString(dr["consignee_name"]) : string.Empty,
                        mawbno = dr["mawbno"] != DBNull.Value ? Convert.ToString(dr["mawbno"]) : string.Empty,
                        billofentry = dr["billofentry"] != DBNull.Value ? Convert.ToString(dr["billofentry"]) : string.Empty,
                        brinksliablity = dr["brinksliablity"] != DBNull.Value ? Convert.ToString(dr["brinksliablity"]) : string.Empty,
                        carrier = dr["carrier"] != DBNull.Value ? Convert.ToString(dr["carrier"]) : string.Empty,
                        carrier_Guid = dr["carrier_Guid"] != DBNull.Value ? Convert.ToString(dr["carrier_Guid"]) : string.Empty,
                        commodityGroup = dr["commodityGroup"] != DBNull.Value ? Convert.ToString(dr["commodityGroup"]) : string.Empty,
                        commoditygroup_Guid = dr["commoditygroup_Guid"] != DBNull.Value ? Convert.ToString(dr["commoditygroup_Guid"]) : string.Empty,
                        consignee_customer_Guid = dr["consignee_customer_Guid"] != DBNull.Value ? Convert.ToString(dr["consignee_customer_Guid"]) : string.Empty,
                        customvalue = dr["customvalue"] != DBNull.Value ? Convert.ToString(dr["customvalue"]) : string.Empty,
                        destination_duty_tax = dr["destination_duty_tax"] != DBNull.Value ? Convert.ToString(dr["destination_duty_tax"]) : string.Empty,
                        executiondate = dr["executiondate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["executiondate"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        grossweight = Convert.ToString(dr["grossweight"]),
                        invoicedate = dr["invoicedate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["invoicedate"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        invoiceno = dr["invoiceno"] != DBNull.Value ? Convert.ToString(dr["invoiceno"]) : string.Empty,
                        invoicevalue = dr["invoicevalue"] != DBNull.Value ? Convert.ToString(dr["invoicevalue"]) : string.Empty,
                        ispackinglistrequired = dr["ispackinglistrequired"] != DBNull.Value ? Convert.ToBoolean(dr["ispackinglistrequired"]) : false,
                        modeoftransport = dr["modeoftransport"] != DBNull.Value ? Convert.ToString(dr["modeoftransport"]) : string.Empty,
                        modeoftransportid_Guid = dr["modeoftransportid_Guid"] != DBNull.Value ? Convert.ToString(dr["modeoftransportid_Guid"]) : string.Empty,
                        netweight = dr["netweight"] != DBNull.Value ? Convert.ToString(dr["netweight"]) : string.Empty,
                        no_of_quantity = dr["no_of_quantity"] != DBNull.Value ? Convert.ToString(dr["no_of_quantity"]) : string.Empty,
                        number_of_pallet = dr["number_of_pallet"] != DBNull.Value ? Convert.ToString(dr["number_of_pallet"]) : string.Empty,
                        OfflineSite_code = dr["OfflineSite_code"] != DBNull.Value ? Convert.ToString(dr["OfflineSite_code"]) : string.Empty,
                        OfflineSite_Guid = dr["OfflineSite_Guid"] != DBNull.Value ? Convert.ToString(dr["OfflineSite_Guid"]) : string.Empty,
                        OfflineSite_name = dr["OfflineSite_name"] != DBNull.Value ? Convert.ToString(dr["OfflineSite_name"]) : string.Empty,
                        originsite_code = dr["originsite_code"] != DBNull.Value ? Convert.ToString(dr["originsite_code"]) : string.Empty,
                        originsite_name = dr["originsite_name"] != DBNull.Value ? Convert.ToString(dr["originsite_name"]) : string.Empty,
                        origin_site_Guid = dr["origin_site_Guid"] != DBNull.Value ? Convert.ToString(dr["origin_site_Guid"]) : string.Empty,
                        port_of_clearance_name = dr["port_of_clearance_name"] != DBNull.Value ? Convert.ToString(dr["port_of_clearance_name"]) : string.Empty,
                        port_of_clearance_site_code = dr["port_of_clearance_site_code"] != DBNull.Value ? Convert.ToString(dr["port_of_clearance_site_code"]) : string.Empty,
                        port_of_clearance_site_Guid = dr["port_of_clearance_site_Guid"] != DBNull.Value ? Convert.ToString(dr["port_of_clearance_site_Guid"]) : string.Empty,
                        remarks = dr["remarks"] != DBNull.Value ? Convert.ToString(dr["remarks"]) : string.Empty,
                        schedule_arrival_date = dr["schedule_arrival_date"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["schedule_arrival_date"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        servicetype = dr["servicetype"] != DBNull.Value ? Convert.ToString(dr["servicetype"]) : string.Empty,
                        servicetype_Guid = dr["servicetype_Guid"] != DBNull.Value ? Convert.ToString(dr["servicetype_Guid"]) : string.Empty,
                        ShipmentController = dr["ShipmentController"] != DBNull.Value ? Convert.ToString(dr["ShipmentController"]) : string.Empty,
                        shipmentcontroller_Guid = dr["shipmentcontroller_Guid"] != DBNull.Value ? Convert.ToString(dr["shipmentcontroller_Guid"]) : string.Empty,
                        shipmenttype = dr["shipmenttype"] != DBNull.Value ? Convert.ToString(dr["shipmenttype"]) : string.Empty,
                        shipmenttypeid_Guid = dr["shipmenttypeid_Guid"] != DBNull.Value ? Convert.ToString(dr["shipmenttypeid_Guid"]) : string.Empty,
                        shipper_customer_Guid = dr["shipper_customer_Guid"] != DBNull.Value ? Convert.ToString(dr["shipper_customer_Guid"]) : string.Empty,
                        statusid = dr["statusid"] != DBNull.Value ? Convert.ToInt32(dr["statusid"]) : 0,
                        statusname = dr["statusname"] != DBNull.Value ? Convert.ToString(dr["statusname"]) : string.Empty,
                        trackingno_BITS = dr["trackingno_BITS"] != DBNull.Value ? Convert.ToString(dr["trackingno_BITS"]) : string.Empty,
                        transport_expenses = dr["transport_expenses"] != DBNull.Value ? Convert.ToString(dr["transport_expenses"]) : string.Empty,
                        userclearancefees = dr["userclearancefees"] != DBNull.Value ? Convert.ToString(dr["userclearancefees"]) : string.Empty,
                        IsOnline = dr["IsOnline"] != DBNull.Value ? Convert.ToString(dr["IsOnline"]) : string.Empty,
                        VaultIn_Branch = dr["VaultIn_Branch"] != DBNull.Value ? Convert.ToString(dr["VaultIn_Branch"]) : string.Empty,
                        Is_FTWZ = dr["Is_FTWZ"] != DBNull.Value ? Convert.ToBoolean(dr["Is_FTWZ"]) : false,
                        FTWZ_Name = dr["FTWZ_Name"] != DBNull.Value ? Convert.ToString(dr["FTWZ_Name"]) : string.Empty,
                        InBound_OutBound = dr["InBound_OutBound"] != DBNull.Value ? Convert.ToString(dr["InBound_OutBound"]) : string.Empty,
                        out_bound_type = dr["out_bound_type"] != DBNull.Value ? Convert.ToString(dr["out_bound_type"]) : string.Empty
                    });
                }
                /*START : Direct Shippment -> Shipment Controller= direct -> Status Should be Delived - April2023 - Anitha Byval */
                listcommodity.ForEach(s =>
                {
                    s.statusname = (!s.Is_FTWZ && (s.ShipmentController == "Direct") && (s.statusname.ToLower().Trim() == "vault in")) ? "Delivered" : s.statusname;
                });
                //END
            }
            catch (Exception)
            {
                throw;
            }

            return listcommodity;
        }
        public List<ShipmentModel.ShipDetailModel.TblStatus> GetStatuslist(int parentid)
        {
            List<ShipmentModel.ShipDetailModel.TblStatus> listcommodity = new List<ShipmentModel.ShipDetailModel.TblStatus>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@parentid", parentid)};
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetShipmentStatus", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodity.Add(new ShipmentModel.ShipDetailModel.TblStatus
                    {
                        statusid = Convert.ToInt32(dr["statusid"]),
                        statusname = Convert.ToString(dr["statusname"])
                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listcommodity;
        }

        public List<ShipmentModel.ShipDetailModel.TblShipmentOrigin> GetShipmentOrigin()
        {
            List<ShipmentModel.ShipDetailModel.TblShipmentOrigin> listcommodity = new List<ShipmentModel.ShipDetailModel.TblShipmentOrigin>();
            try
            {


                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetShipmentOrigin");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodity.Add(new ShipmentModel.ShipDetailModel.TblShipmentOrigin
                    {
                        shipmentid = Convert.ToInt32(dr["shipmentid"]),
                        shipmentname = Convert.ToString(dr["shipmentname"])
                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listcommodity;
        }

        public string ShipmentCancel(string shipment_id,string CancelRemarks, int cancelby)
        {
            int res = 0;

            try
            {
                SqlParameter modifiedby = new SqlParameter("@modifiedby", cancelby);
                SqlParameter oup = new SqlParameter("@shipmentid_Guid", new Guid(shipment_id));
                SqlParameter CancelRemarks1 = new SqlParameter("@CancelRemarks", CancelRemarks);
                oup.SqlDbType = SqlDbType.UniqueIdentifier;


                SqlParameter[] param = { oup, CancelRemarks1, modifiedby };

                res = _dbConn.GetExecuteScalarForUDT("usp_CancelShipment", param);


            }
            catch (Exception ex)
            {

            }
            return res.ToString();
        }

        public string ShipmentOutboundCancel(string shipment_id,string CancelRemarks, int cancelby)
        {
            int res = 0;
            try
            {
                SqlParameter modifiedby = new SqlParameter("@modifiedby", cancelby);
                SqlParameter oup = new SqlParameter("@shipmentid_Guid", new Guid(shipment_id));
                SqlParameter CancelRemarks1 = new SqlParameter("@CancelRemarks", CancelRemarks);
                oup.SqlDbType = SqlDbType.UniqueIdentifier;

                SqlParameter[] param = { oup, CancelRemarks1, modifiedby };

                res = _dbConn.GetExecuteScalarForUDT("usp_CancelOutboundShipment", param);
            }
            catch (Exception ex)
            {
            }
            return res.ToString();
        }

        public string Shipmentapproved(string shipment_id, int approvedby)
        {
            int res = 0;

            try
            {

                SqlParameter uname = new SqlParameter("@approvedby", approvedby);

                SqlParameter oup = new SqlParameter("@shipmentid_Guid", new Guid(shipment_id));
                oup.SqlDbType = SqlDbType.UniqueIdentifier;


                SqlParameter[] param = { oup, uname };

                res = _dbConn.GetExecuteScalarForUDT("usp_ApproveShipment", param);


            }
            catch (Exception ex)
            {

            }
            return res.ToString();
        }
        public string Shipmentapproved_DOM(string shipment_id, int approvedby)
        {
            int res = 0;

            try
            {

                SqlParameter uname = new SqlParameter("@approvedby", approvedby);

                SqlParameter oup = new SqlParameter("@shipmentid_Guid", new Guid(shipment_id));
                oup.SqlDbType = SqlDbType.UniqueIdentifier;


                SqlParameter[] param = { oup, uname };

                res = _dbConn.GetExecuteScalarForUDT("usp_ApproveShipment_DOM", param);


            }
            catch (Exception ex)
            {

            }
            return res.ToString();
        }
        public string Shipmentroleback(string shipment_id, int fromstatusid, int tostatusid, int rollbackdby)
        {
            int res = 0;

            try
            {
                SqlParameter fromstatus = new SqlParameter("@fromstatusid", fromstatusid);
                SqlParameter tostatus = new SqlParameter("@tostatusid", tostatusid);
                SqlParameter rollbackdbyid = new SqlParameter("@rollbackdby", rollbackdby);

                SqlParameter oup = new SqlParameter("@shipmentid_Guid", new Guid(shipment_id));
                oup.SqlDbType = SqlDbType.UniqueIdentifier;


                SqlParameter[] param = { oup, fromstatus, tostatus, rollbackdbyid };

                res = _dbConn.GetExecuteScalarForUDT("usp_RollbackShipment", param);


            }
            catch (Exception ex)
            {

            }
            return res.ToString();
        }

        //ended code

        #region --Priyank--
        public string InsertShipmentHAW(DataTable dt, Guid shipperid, Guid HAWID)
        {
            string res = "-1";
            int username = Convert.ToInt16(SessionParam.UserID);
            try
            {
                SqlParameter shipHAWtable = new SqlParameter("@udt_TblShipmentHawbMaster", dt);
                shipHAWtable.SqlDbType = SqlDbType.Structured;
                shipHAWtable.TypeName = "[dbo].[udt_TblShipmentHawbMaster]";
                SqlParameter uname = new SqlParameter("@UserName", username);
                SqlParameter Shippment_Guid = new SqlParameter("@shipmentid_Guid", shipperid);
                SqlParameter hawbid_Guid = new SqlParameter("@hawbid_Guid", HAWID);

                SqlParameter[] param = { shipHAWtable, Shippment_Guid, uname, hawbid_Guid };

                //res = _dbConn.GetExecuteScalarForUDT("usp_UpdateShipmentHAWB", param);
                res = _dbConn.GetExecuteScalarForUDT_ReturnHAW("usp_UpdateShipmentHAWB", param);
                return res;
            }
            catch (Exception)
            {
                throw;
            }
            
        }

        public List<ShipmentModel.HAWBDetails> getHAWListData(string shipmentId)
        {
            List<ShipmentModel.HAWBDetails> HAWList = new List<ShipmentModel.HAWBDetails>();
            try
            {
            SqlParameter sparam = new SqlParameter("@shipemntId", new Guid(shipmentId));
            SqlParameter[] param = { sparam };

            var ds = _dbConn.GetStoreProcedureScalarResult("Usp_GetShipmentHAWList", param);
            if (ds != null)
            {
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    HAWList.Add(new ShipmentModel.HAWBDetails
                    {
                        hawbid = (System.Guid)(dr["hawbid"]),
                        shipmentid_Guid = Convert.ToString(dr["shipmentid_Guid"]),
                        consignee_customer_Guid = Convert.ToString(dr["consignee_customer_Guid"]),
                        consignee_customer_name = Convert.ToString(dr["consignee_customer_name"]),
                        hawbno = Convert.ToString(dr["hawbno"]),
                        commoditygroup_Guid = Convert.ToString(dr["commoditygroup_Guid"]),
                        commodity_Guid = Convert.ToString(dr["commodity_Guid"]),
                        netweight = Convert.ToDecimal(dr["netweight"]),
                        netweight_UOM_Guid = Convert.ToString(dr["netweight_UOM_Guid"]),
                        grossweight = Convert.ToDecimal(dr["grossweight"]),
                        grossweight_UOM_Guid = Convert.ToString(dr["grossweight_UOM_Guid"]),
                        noofpackages = Convert.ToInt32(dr["noofpackages"]),
                        contentqty = Convert.ToInt32(dr["contentqty"]),
                        action = "UPDATE"
                    });
                }
            }
            }
            catch (Exception)
            {

                
            }
            return HAWList;
        }

        #endregion
        //Get flight under shipmentid

        public List<ImportShipmentPackingListExcelData> importExcelData(DataTable dt, string filepath, string filename, int uploadedby)
        {
            List<ImportShipmentPackingListExcelData> listflight = new List<ImportShipmentPackingListExcelData>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@udt_TblShipmentPackingList_ExcelUpload", dt),
                    new SqlParameter("@filepath",filepath ),
                    new SqlParameter("@filename", filename),
                    new SqlParameter("@uploadedby", uploadedby),

                };
                ds = _dbConn.GetStoreProcedureScalarResult_shipmentExport("usp_UploadShipmentPackingList", param);
                dt = ds.Tables[0];

                foreach (DataRow dr in dt.Rows)
                {
                    listflight.Add(new ImportShipmentPackingListExcelData
                    {
                        packinglistid_Guid = Convert.ToString(dr["packinglistid_Guid"]),
                        shipmentid_Guid = (System.Guid)(dr["shipmentid_Guid"]),
                        hawbid_Guid = (System.Guid)(dr["hawbid_Guid"]),
                        mawbNo = Convert.ToString(dr["mawbno"]),
                        bar_type_Guid = Convert.ToString(dr["bar_type_guid"]),
                        barno = Convert.ToString(dr["barno"]),
                        weight = Convert.ToDecimal(dr["weight"]),
                        weighttype = Convert.ToString(dr["weighttype"]),
                        weight_Unit = Convert.ToString(dr["weight_Unit"]),
                        weight_UOM_Guid = (System.Guid)(dr["weight_UOM_Guid"]),
                        brand = Convert.ToString(dr["brand"]),
                        boxmark = Convert.ToString(dr["boxmark"]),
                        fineness = Convert.ToString(dr["fineness"]),
                        problem = Convert.ToString(dr["problem"]),
                        isproblematic = Convert.ToBoolean(dr["isproblematic"]),
                        shipment_invoice_id = (System.Guid)(dr["shipmentinvoiceid"]),
                        shipment_invoice_commodity_id = (System.Guid)(dr["shipmentinvoicecommodityid"]),
                        shipment_commodity_id = (System.Guid)(dr["shipment_commodity_id"]),
                        containerno = Convert.ToString(dr["containerno"]),
                        InKgs = Convert.ToDecimal(dr["InKgs"]),
                        InOz = Convert.ToDecimal(dr["InOz"]),
                        BarType = Convert.ToString(dr["bartype"]),
                        invoice = Convert.ToString(dr["invoice"]),
                        commoditytype = Convert.ToString(dr["commoditytype"]),
                    });
                }
            }
            catch (Exception ex)
            {
                throw;

            }
            return listflight;

        }

        public List<ImportShipmentPackingListExcelData> importExcelDataDOM(DataTable dt, string filepath, string filename, int uploadedby)
        {
            List<ImportShipmentPackingListExcelData> listflight = new List<ImportShipmentPackingListExcelData>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@udt_TblShipmentPackingList_ExcelUpload", dt),
                    new SqlParameter("@filepath",filepath ),
                    new SqlParameter("@filename", filename),
                    new SqlParameter("@uploadedby", uploadedby),

                };
                ds = _dbConn.GetStoreProcedureScalarResult_shipmentExport("usp_UploadShipmentPackingList", param);
                dt = ds.Tables[0];

                foreach (DataRow dr in dt.Rows)
                {
                    listflight.Add(new ImportShipmentPackingListExcelData
                    {
                        packinglistid_Guid = Convert.ToString(dr["packinglistid_Guid"]),
                        shipmentid_Guid = (System.Guid)(dr["shipmentid_Guid"]),
                        hawbid_Guid = (System.Guid)(dr["hawbid_Guid"]),
                        mawbNo = Convert.ToString(dr["mawbno"]),
                        bar_type_Guid = Convert.ToString(dr["bar_type_guid"]),
                        barno = Convert.ToString(dr["barno"]),
                        weight = Convert.ToDecimal(dr["weight"]),
                        weighttype = Convert.ToString(dr["weighttype"]),
                        weight_Unit = Convert.ToString(dr["weight_Unit"]),
                        weight_UOM_Guid = (System.Guid)(dr["weight_UOM_Guid"]),
                        brand = Convert.ToString(dr["brand"]),
                        boxmark = Convert.ToString(dr["boxmark"]),
                        fineness = Convert.ToString(dr["fineness"]),
                        problem = Convert.ToString(dr["problem"]),
                        isproblematic = Convert.ToBoolean(dr["isproblematic"]),
                        shipment_invoice_id = (System.Guid)(dr["shipmentinvoiceid"]),
                        shipment_invoice_commodity_id = (System.Guid)(dr["shipmentinvoicecommodityid"]),
                        shipment_commodity_id = (System.Guid)(dr["shipment_commodity_id"]),
                        containerno = Convert.ToString(dr["containerno"]),
                        InKgs = Convert.ToDecimal(dr["InKgs"]),
                        InOz = 0,
                        BarType = Convert.ToString(dr["bartype"]),
                        invoice = Convert.ToString(dr["invoice"]),
                        commoditytype = Convert.ToString(dr["commoditytype"]),
                    });
                }
            }
            catch (Exception ex)
            {
                throw;

            }
            return listflight;

        }

        //Get flight under shipmentid
        public List<ShipmentModel.ShipDetailModel.Tblflight> FlightList_ShipmentID(string shipmentID)
        {
            List<ShipmentModel.ShipDetailModel.Tblflight> listflight = new List<ShipmentModel.ShipDetailModel.Tblflight>();

            try
            {
                //SqlParameter[] param = { new SqlParameter() };
                //ds = _dbConn.GetStoreProcedureScalarResult("usp_GetBrinksSite", param);
                //dt = ds.Tables[0];


                SqlParameter oup = new SqlParameter("@shipmentid_Guid", new Guid(shipmentID));
                oup.SqlDbType = SqlDbType.UniqueIdentifier;
                SqlParameter[] param = { oup };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_Getshipmentflight", param);
                dt = ds.Tables[0];

                foreach (DataRow dr in dt.Rows)
                {
                    listflight.Add(new ShipmentModel.ShipDetailModel.Tblflight
                    {
                        Guid = (System.Guid)(dr["Flight_Guid"]),
                        flightno = Convert.ToString(dr["FlightNo"]),
                        FromAirPort = Convert.ToString(dr["FromAirPort"]),
                        ToAirPort = Convert.ToString(dr["ToAirPort"]),
                        FromCity = Convert.ToString(dr["FromCity"]),
                        ToCity = Convert.ToString(dr["ToCity"])
                    });
                }
            }
            catch (Exception ex)
            {


            }
            return listflight;

        }
        public string ShipmentDocumentLog(Guid shipmentid_Guid, int UserID)
        {
            int res = 0;
            int username = Convert.ToInt16(SessionParam.UserID);

            try
            {
                SqlParameter[] para ={
                   new SqlParameter("@shipmentid_Guid", shipmentid_Guid),
                    new SqlParameter("@loggedby", UserID),
                    new SqlParameter("@action", "Re-Upload")
                };


                res = _dbConn.GetExecuteScalarForUDT("usp_ShipmentDocumentLog", para);


            }
            catch (Exception ex)
            {

            }
            return res.ToString();
        }
        public string Insert_Ship_document(TblShipmentDocument filelist)
        {
            int res = 0;
            int username = Convert.ToInt16(SessionParam.UserID);

            try
            {
                SqlParameter[] para ={

                   new SqlParameter("@shipmentid_Guid", filelist.shipmentid_Guid),
                   new SqlParameter("@documenttype", filelist.document_type),
                   new SqlParameter("@path", filelist.path),
                   new SqlParameter ("@filename",filelist.filename),
                   new SqlParameter("@remarks",filelist.remarks),
                   new SqlParameter ("@userid",filelist.CreatedBy),
                   new SqlParameter("@individual_consolidated",filelist.individual_consolidate)
                };


                res = _dbConn.GetExecuteScalarForUDT("usp_InsertShipmentDocument", para);

                return res.ToString();
            }
            catch (Exception)
            {
                throw;
            }
            
        }

        public string Insert_SaveDarftShipment(DataTable dtshipment, DataTable multipleInvoicedt, DataTable fdt, DataTable dthwab, DataTable dt_pack, string shipperid, string HAWID, int statusid, decimal? weightdifference, string weightdifferenceremark)
        {
            string res = "";
            int username = Convert.ToInt16(SessionParam.UserID);
            string country_guid = Convert.ToString(SessionParam.country_guid);
            Guid Shipmentid_Guid_Edit;
            try
            {
                if (!string.IsNullOrEmpty(shipperid))
                {
                    Shipmentid_Guid_Edit = new Guid(shipperid);
                }
                else
                {
                    Shipmentid_Guid_Edit = new Guid("00000000-0000-0000-0000-000000000000");
                }
                SqlParameter shiptable = new SqlParameter("@udt_TblShipmentMasterNew", dtshipment);
                shiptable.SqlDbType = SqlDbType.Structured;
                shiptable.TypeName = "[dbo].[udt_TblShipmentMasterNew]";
                multipleInvoicedt.Columns.Remove("IBInvoiceNumber");
                //multipleInvoicedt.Columns.Remove("IBInvoice");
                SqlParameter MulInvoicetable = new SqlParameter("@udt_TblShipmentInvoiceDetail", multipleInvoicedt);
                MulInvoicetable.SqlDbType = SqlDbType.Structured;
                MulInvoicetable.TypeName = "[dbo].[udt_TblShipmentInvoiceDetail]";

                SqlParameter ftable = new SqlParameter("@udt_TblShipmentFlightDetail", fdt);
                ftable.SqlDbType = SqlDbType.Structured;
                ftable.TypeName = "[dbo].[udt_TblShipmentFlightDetail]";

                SqlParameter hwabtable = new SqlParameter("@udt_TblShipmentHawbMaster", dthwab);
                hwabtable.SqlDbType = SqlDbType.Structured;
                hwabtable.TypeName = "[dbo].[udt_TblShipmentHawbMaster]";

                SqlParameter packtable = new SqlParameter("@udt_TblShipmentPackingList", dt_pack);
                packtable.SqlDbType = SqlDbType.Structured;
                packtable.TypeName = "[dbo].[udt_TblShipmentPackingList]";

                SqlParameter uname = new SqlParameter("@UserName", username);

                SqlParameter status = new SqlParameter("@statusid", statusid);
                SqlParameter weightdifference1 = new SqlParameter("@weightdifference", weightdifference != null ? weightdifference : 0000);
                SqlParameter weightdifferenceremark1 = new SqlParameter("@weightdifferenceremark", weightdifferenceremark);
                SqlParameter country_guid1 = new SqlParameter("@country_guid", country_guid);
                SqlParameter ship = new SqlParameter("@Shipmentid_Guid_Edit", Shipmentid_Guid_Edit);



                SqlParameter oup = new SqlParameter("@Shipmentid_Guid", Shipmentid_Guid_Edit);
                oup.Direction = ParameterDirection.Output;


                SqlParameter[] param = { ship, shiptable, MulInvoicetable, ftable, hwabtable, packtable, uname, status, weightdifference1, weightdifferenceremark1, country_guid1, oup };

                res = _dbConn.GetExecuteScalarForUDT_Return("usp_InsertShipmentHeader_CommonButton", param);
                return res;

            }
            catch (Exception )
            {
                throw;
            }
           
        }

        public string Insert_SaveDarftOutBoundShipment(DataTable dtshipment, DataTable comdt, DataTable fdt, DataTable dthwab, DataTable dt_pack, string shipperid, string HAWID, int statusid, Guid shipmentid, Guid FTWZGuid, string out_bound_type, string packing_list, string country_Guid, Guid tolocation_Guid, int branchid, Guid original_shipment_Guid, Guid parent_shipment_Guid, string shipmentCode, string shipmentMode, Guid outboundshipment_Guid, DataTable multipleInboundDatatable, DataTable ShipmentInvoicelistDatatable, decimal? weightdifference, string weightdifferenceremark)

        {

            string res = "";

            int username = Convert.ToInt16(SessionParam.UserID);

            Guid Shipmentid_Guid_Edit;

            Guid FTWZ_Guid;

            try

            {
                multipleInboundDatatable.Columns["ShipmentGuid"].ColumnName = "inbound_shipment_guid";
                multipleInboundDatatable.Columns["ShipmentInvoiceGuid"].ColumnName = "inbound_invoice_guid";
                multipleInboundDatatable.Columns["ShipmentInvoiceCommodityGuid"].ColumnName = "inbound_invoice_commoditytype_guid";
                multipleInboundDatatable.Columns["SelectedQuantity"].ColumnName = "selected_qty";
                multipleInboundDatatable.Columns["SelectedWeight"].ColumnName = "selected_weight";
                multipleInboundDatatable.Columns["Action"].ColumnName = "action";
                multipleInboundDatatable.Columns["OutboundShipmentGuid"].ColumnName = "outbound_shipment_guid";
                multipleInboundDatatable.Columns.Remove("commoditytypeid");
                multipleInboundDatatable.Columns.Remove("IOMapping");
                multipleInboundDatatable.Columns.Remove("InvoiceNumber");
                multipleInboundDatatable.Columns.Remove("CommodityName");
                multipleInboundDatatable.Columns.Remove("AvailableQuantity");
                multipleInboundDatatable.Columns.Remove("AvailableWeight");
                multipleInboundDatatable.Columns.Remove("NetQuantity");
                multipleInboundDatatable.Columns.Remove("NetWeight");
                multipleInboundDatatable.Columns.Remove("OutBoundInvoiceId");
                multipleInboundDatatable.Columns.Remove("OutBoundInvoiceCommodityId");
                multipleInboundDatatable.Columns.Remove("MawbNo");
                multipleInboundDatatable.Columns.Remove("IBInvoiceNumber");
                ShipmentInvoicelistDatatable.Columns.Remove("IBInvoice");
                ShipmentInvoicelistDatatable.Columns.Remove("commoditytypeid");
                multipleInboundDatatable.Columns.Remove("finnessid_commodity");
                multipleInboundDatatable.Columns.Remove("Finness");
                // ShipmentInvoicelistDatatable.Columns.Add("finnessid");

                if (dt_pack != null)
                {
                    dt_pack.Columns.Remove("shipment_commodity_id");
                }

                Shipmentid_Guid_Edit = new Guid("00000000-0000-0000-0000-000000000000");
                FTWZ_Guid = FTWZGuid;
                SqlParameter shiptable = new SqlParameter("@udt_TblOutBoundShipmentMaster", dtshipment);
                shiptable.SqlDbType = SqlDbType.Structured;
                shiptable.TypeName = "[dbo].[udt_TblOutBoundShipmentMaster]";
                SqlParameter comtable = new SqlParameter("@udt_TblShipmentCommodityDetail", comdt);
                comtable.SqlDbType = SqlDbType.Structured;
                comtable.TypeName = "[dbo].[udt_TblShipmentCommodityDetail]";
                SqlParameter ftable = new SqlParameter("@udt_TblShipmentFlightDetail", fdt);
                ftable.SqlDbType = SqlDbType.Structured;
                ftable.TypeName = "[dbo].[udt_TblShipmentFlightDetail]";
                SqlParameter hwabtable = new SqlParameter("@udt_TblShipmentHawbMaster", dthwab);

                hwabtable.SqlDbType = SqlDbType.Structured;

                hwabtable.TypeName = "[dbo].[udt_TblShipmentHawbMaster]";
                SqlParameter packtable = new SqlParameter("@udt_TblShipmentPackingList", dt_pack);

                packtable.SqlDbType = SqlDbType.Structured;

                packtable.TypeName = "[dbo].[udt_TblShipmentPackingList]";
                SqlParameter uname = new SqlParameter("@UserName", username);

                SqlParameter status = new SqlParameter("@statusid", statusid);

                SqlParameter ship = new SqlParameter("@Shipmentid_Guid_Edit", Shipmentid_Guid_Edit);

                SqlParameter FTWZ_Guid1 = new SqlParameter("@FTWZ_Guid", FTWZ_Guid);

                SqlParameter outboundtype = new SqlParameter("@out_bound_type", out_bound_type);

                if (packing_list == null)
                {
                    packing_list = "Partial";
                }
                SqlParameter packinglist = new SqlParameter("@packing_list", packing_list);
                SqlParameter countryGuid = new SqlParameter("@country_Guid", country_Guid);
                SqlParameter tolocationGuid = new SqlParameter("@tolocation_Guid", tolocation_Guid);

                SqlParameter oup = new SqlParameter("@Shipmentid_Guid", Shipmentid_Guid_Edit);
                oup.Direction = ParameterDirection.Output;
                SqlParameter branchid1 = new SqlParameter("@BranchId", branchid);
                SqlParameter original_shipment_Guid1 = new SqlParameter("@original_shipment_Guid", original_shipment_Guid);
                SqlParameter parent_shipment_Guid1 = new SqlParameter("@parent_shipment_Guid", parent_shipment_Guid);
                SqlParameter shipmentCode1 = new SqlParameter("@shipmentCode", shipmentCode);
                SqlParameter shipmentMode1 = new SqlParameter("@shipmentMode", shipmentMode);
                SqlParameter outboundshipment_Guid1 = new SqlParameter("@outboundshipment_Guid", outboundshipment_Guid);

                SqlParameter multipleInbound = new SqlParameter("@udt_TblShipmentOutBoundInvoiceDetail", multipleInboundDatatable);
                SqlParameter ShipmentInvoicelist = new SqlParameter("@udt_TblShipmentInvoiceDetail", ShipmentInvoicelistDatatable);
                //SqlParameter outboundshipment_Guid1 =
                SqlParameter weightdifference1 = new SqlParameter("@weightdifference", weightdifference);
                SqlParameter weightdifferenceremark1 = new SqlParameter("@weightdifferenceremark", weightdifferenceremark);
                SqlParameter[] param = { branchid1, outboundtype, packinglist, countryGuid,tolocationGuid, FTWZ_Guid1, ship, shiptable, comtable, ftable, hwabtable, packtable, uname, status, original_shipment_Guid1, parent_shipment_Guid1, shipmentCode1, shipmentMode1, outboundshipment_Guid1,
                    weightdifference1, weightdifferenceremark1,ShipmentInvoicelist,multipleInbound,
                    oup


            };
                res = _dbConn.GetExecuteScalarForUDT_Return("usp_InsertOutBoundShipmentHeader_CommonButton", param);
                return res;
            }

            catch (Exception)
            {
                throw;
            }
        

        }

        public List<ShipmentModel.ShipDetailModel.TblShipStatus> ShipStatus(string shipmentID)
        {
            List<ShipmentModel.ShipDetailModel.TblShipStatus> ShipmentStatus = new List<ShipmentModel.ShipDetailModel.TblShipStatus>();
            try
            {
                SqlParameter oup = new SqlParameter("@shipmentid_Guid", new Guid(shipmentID));
                oup.SqlDbType = SqlDbType.UniqueIdentifier;
                SqlParameter[] param = { oup };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_getshipstatus", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    ShipmentStatus.Add(new ShipmentModel.ShipDetailModel.TblShipStatus
                    {
                        ShipmentId = (System.Guid)(dr["shipmentid"]),
                        OpenDate = dr["Open"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["Open"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        ReadyDate = dr["Ready"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["Ready"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        ArrivedDate = dr["ArrivedAtAirport"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["ArrivedAtAirport"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        CustomClearedDate = dr["CustomCleared"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["CustomCleared"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        TransitDate = dr["InTransit"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["InTransit"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        VaultInDate = dr["VaultIn"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["VaultIn"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat)
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return ShipmentStatus;
        }
        public List<ShipmentModel.ShipDetailModel.TblShipStatus> ShipStatus_DOM(string shipmentID)
        {
            List<ShipmentModel.ShipDetailModel.TblShipStatus> ShipmentStatus = new List<ShipmentModel.ShipDetailModel.TblShipStatus>();
            try
            {
                SqlParameter oup = new SqlParameter("@shipmentid_Guid", new Guid(shipmentID));
                oup.SqlDbType = SqlDbType.UniqueIdentifier;
                SqlParameter[] param = { oup };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_getshipstatus_DOM", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    ShipmentStatus.Add(new ShipmentModel.ShipDetailModel.TblShipStatus
                    {
                        ShipmentId = (System.Guid)(dr["shipmentid"]),
                        OpenDate = dr["Open"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["Open"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        ReadyDate = dr["Ready"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["Ready"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        ArrivedDate = dr["ArrivedAtAirport"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["ArrivedAtAirport"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        CustomClearedDate = dr["CustomCleared"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["CustomCleared"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        TransitDate = dr["InTransit"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["InTransit"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        VaultInDate = dr["VaultIn"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["VaultIn"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        DeliveredDate = dr["Delivered"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["Delivered"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        ModeOfTransport = dr["VTModeOfTransfer"].ToString(),
                        TruckNumber = dr["VOTruckNumber"].ToString(),
                        AWBNumber = dr["VOAWBNumber"].ToString(),
                        DocketNo = dr["docketno"].ToString(),
                        typeofvehicle = dr["TypeOfVehical"].ToString(),
                        vendorname = dr["vendorname"].ToString(),
                        BankRefNo = dr["BankRefNo"].ToString(),
                        AirLineName = dr["VOAirLineName"].ToString()
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return ShipmentStatus;
        }
        public List<ShipmentModel.ShipDetailModel.TblShipStatus> ShipStatusInBound(string shipmentID)
        {
            List<ShipmentModel.ShipDetailModel.TblShipStatus> ShipmentStatus = new List<ShipmentModel.ShipDetailModel.TblShipStatus>();
            try
            {
                SqlParameter oup = new SqlParameter("@shipmentid_Guid", new Guid(shipmentID));
                oup.SqlDbType = SqlDbType.UniqueIdentifier;
                SqlParameter[] param = { oup };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_getshipstatusinbound", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    ShipmentStatus.Add(new ShipmentModel.ShipDetailModel.TblShipStatus
                    {
                        ShipmentId = (System.Guid)(dr["shipmentid"]),
                        SaveDraftDate = dr["SaveAsDraft"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["SaveAsDraft"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        RequestedDate = dr["Requested"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["Requested"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        OpenDate = dr["Open"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["Open"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        ArrAtAirportDate = dr["ArrivedAtAirport"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["ArrivedAtAirport"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        TransitDate = dr["InTransit"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["InTransit"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        ArrAtBranchDate = dr["ArriveatBranch"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["ArriveatBranch"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        CustomClearedDate = dr["CustomCleared"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["CustomCleared"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        VaultInDate = dr["VaultIn"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["VaultIn"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat)
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return ShipmentStatus;
        }

        public List<ShipmentModel.ShipDetailModel.TblShipStatus> ShipStatusOutBound(string shipmentID)
        {
            List<ShipmentModel.ShipDetailModel.TblShipStatus> ShipmentStatus = new List<ShipmentModel.ShipDetailModel.TblShipStatus>();
            try
            {
                SqlParameter oup = new SqlParameter("@shipmentid_Guid", new Guid(shipmentID));
                oup.SqlDbType = SqlDbType.UniqueIdentifier;
                SqlParameter[] param = { oup };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_getshipstatusoutbound", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    ShipmentStatus.Add(new ShipmentModel.ShipDetailModel.TblShipStatus
                    {
                        ShipmentId = (System.Guid)(dr["shipmentid"]),
                        SaveDraftDate = dr["SaveAsDraft"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["SaveAsDraft"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        RequestedDate = dr["Requested"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["Requested"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        OpenDate = dr["Open"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["Open"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        CustomClearedDate = dr["CustomCleared"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["CustomCleared"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        VaultOutfromSRICityDate = dr["VaultOutfromFTWZ"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["VaultOutfromFTWZ"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        VaultOut = dr["VaultOut"] == DBNull.Value ? false : Convert.ToBoolean(dr["VaultOut"]),
                        OBTruckNumber = dr["OBTruckNumber"].ToString(),
                        OBAWBNumber = dr["OBAWBNumber"].ToString(),
                        TransitDate = dr["InTransit"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["InTransit"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        ArrAtBranchDate = dr["ArriveatBranch"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["ArriveatBranch"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        QualityCheckDate = dr["QualityCheck"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["QualityCheck"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        VaultInDate = dr["VaultIn"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["VaultIn"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat)
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return ShipmentStatus;
        }
        public List<ShipmentModel.ShipDetailModel.TblShipStatus> ShipStatusDeliveredOutBound(string shipmentID)
        {
            List<ShipmentModel.ShipDetailModel.TblShipStatus> ShipmentStatus = new List<ShipmentModel.ShipDetailModel.TblShipStatus>();
            try
            {
                SqlParameter oup = new SqlParameter("@shipmentid_Guid", new Guid(shipmentID));
                oup.SqlDbType = SqlDbType.UniqueIdentifier;
                SqlParameter[] param = { oup };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_getshipstatusdeliveredoutbound", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    ShipmentStatus.Add(new ShipmentModel.ShipDetailModel.TblShipStatus
                    {
                        ShipmentId = (System.Guid)(dr["shipmentid"]),
                        SaveDraftDate = dr["SaveAsDraft"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["SaveAsDraft"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        RequestedDate = dr["Requested"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["Requested"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        OpenDate = dr["Open"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["Open"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        CustomClearedDate = dr["CustomCleared"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["CustomCleared"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        VaultOutfromSRICityDate = dr["VaultOutfromFTWZ"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["VaultOutfromFTWZ"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        VaultOut = dr["VaultOut"] == DBNull.Value ? false : Convert.ToBoolean(dr["VaultOut"]),
                        OBTruckNumber = dr["OBTruckNumber"].ToString(),
                        OBAWBNumber = dr["OBAWBNumber"].ToString(),
                        TransitDate = dr["InTransit"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["InTransit"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        ArrAtBranchDate = dr["Delivered"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["Delivered"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                      
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return ShipmentStatus;
        }

        public string InsertTrackingStatus(DataTable dt, Guid shipperid, int statusid, int userId, string Remark, string VaultOut, string OBTruckNumber, string OBAWBNumber, string ModeOfTransport, string TruckNumber, string AilrLinename, string AWBNumber, string typeofvehicle, string vendorname, string DocketNumber, string Bankrefno)
        {
            string res = "-1";
            try
            {
                SqlParameter trackingtable = new SqlParameter("@udt_TblTrackingStatus", dt);
                trackingtable.SqlDbType = SqlDbType.Structured;
                trackingtable.TypeName = "[dbo].[udt_TblTrackingStatus]";
                SqlParameter uname = new SqlParameter("@UserName", userId);
                SqlParameter ShipmentId = new SqlParameter("@ShipmentId", shipperid);
                SqlParameter Status_id = new SqlParameter("@status_id", statusid);
                SqlParameter Rmk = new SqlParameter("@Remark", Remark);
                SqlParameter VaultOut1 = new SqlParameter("@VaultOut", VaultOut);
                SqlParameter OBTruckNumber1 = new SqlParameter("@OBTruckNumber", OBTruckNumber);
                SqlParameter OBAWBNumber1 = new SqlParameter("@OBAWBNumber", OBAWBNumber);
                SqlParameter ModeOfTransport1 = new SqlParameter("@ModeofTransport", ModeOfTransport);
                SqlParameter TruckNumber1 = new SqlParameter("@TruckNumber", TruckNumber);
                SqlParameter AilrLinename1 = new SqlParameter("@AirLineName", AilrLinename);
                SqlParameter AWBNumber1 = new SqlParameter("@AWBNumber", AWBNumber);
                SqlParameter typeofvehicle1 = new SqlParameter("@Typeofvehicle", typeofvehicle);
                SqlParameter vendorname1 = new SqlParameter("@Vendorname", vendorname);
                SqlParameter DocketNumber1 = new SqlParameter("@docketno", DocketNumber);
                SqlParameter Bankrefno1 = new SqlParameter("@BankRefNo", Bankrefno);
                SqlParameter[] param = { trackingtable, ShipmentId, uname, Status_id, Rmk, VaultOut1, OBTruckNumber1, OBAWBNumber1, ModeOfTransport1, TruckNumber1, AilrLinename1, AWBNumber1, typeofvehicle1, vendorname1, DocketNumber1, Bankrefno1 };
                res = _dbConn.GetExecuteScalarForTracking("usp_InsertShippmentStatus", param);
            }
            catch (Exception ex)
            {
            }
            return res;
        }
        public string RollBackTrackingStatus(Guid shipperid, int statusid, int UserID, string remark)
        {
            string res = "-1";

            try
            {
                SqlParameter uname = new SqlParameter("@UserName", UserID);
                SqlParameter ShipmentId = new SqlParameter("@ShipmentId", shipperid);
                SqlParameter Statusid = new SqlParameter("@Statusid", statusid);
                SqlParameter Remark = new SqlParameter("@Remark", remark);
                SqlParameter[] param = { ShipmentId, uname, Statusid, Remark };
                res = _dbConn.GetExecuteScalarForTracking("usp_RollBackTrackingStatus", param);
            }
            catch (Exception ex)
            {
            }
            return res;
        }


        public string CompleteRollbackstatus(Guid shipperid, int statusid, int UserID, string remark)
        {
            string res = "-1";

            try
            {
                SqlParameter uname = new SqlParameter("@UserName", UserID);
                SqlParameter ShipmentId = new SqlParameter("@ShipmentId", shipperid);
                SqlParameter Statusid = new SqlParameter("@Statusid", statusid);
                SqlParameter Remark = new SqlParameter("@Remark", remark);
                SqlParameter[] param = { ShipmentId, uname, Statusid, Remark };
                res = _dbConn.GetExecuteScalarForTracking("usp_CompleteShipmentRollBackTrackingStatus", param);
            }
            catch (Exception ex)
            {
            }
            return res;
        }




        public string RollBackTrackingStatusOB(Guid shipperid, int statusid, int UserID, string remark)
        {
            string res = "-1";

            try
            {
                SqlParameter uname = new SqlParameter("@UserName", UserID);
                SqlParameter ShipmentId = new SqlParameter("@ShipmentId", shipperid);
                SqlParameter Statusid = new SqlParameter("@Statusid", statusid);
                SqlParameter Remark = new SqlParameter("@Remark", remark);
                SqlParameter[] param = { ShipmentId, uname, Statusid, Remark };
                res = _dbConn.GetExecuteScalarForTracking("usp_RollBackTrackingStatusOB", param);
            }
            catch (Exception ex)
            {
            }
            return res;
        }
        public string CompleteShipmentRollBackTrackingStatusOB(Guid shipperid, int statusid, int UserID, string remark)
        {
            string res = "-1";

            try
            {
                SqlParameter uname = new SqlParameter("@UserName", UserID);
                SqlParameter ShipmentId = new SqlParameter("@ShipmentId", shipperid);
                SqlParameter Statusid = new SqlParameter("@Statusid", statusid);
                SqlParameter Remark = new SqlParameter("@Remark", remark);
                SqlParameter[] param = { ShipmentId, uname, Statusid, Remark };
                res = _dbConn.GetExecuteScalarForTracking("usp_CompleteShipmentRollBackTrackingStatusOB", param);
            }
            catch (Exception ex)
            {
            }
            return res;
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

        public List<BranchList_ViewModel> GetBranchDataList(string branchId)
        {
            List<BranchList_ViewModel> listbranch = new List<BranchList_ViewModel>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@Branchids", branchId)};
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetBranch", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listbranch.Add(new BranchList_ViewModel
                    {
                        BranchId = Convert.ToInt16(dr["branchid"]),
                        BranchName = Convert.ToString(dr["branchname"]),
                        site_Guid = (System.Guid)(dr["site_Guid"].ToString() == "00000000-0000-0000-0000-000000000000" ? default(Guid) : dr["site_Guid"])
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return listbranch;
        }


        public List<BranchList_ViewModel> GetBranch(string branchId)
        {
            List<BranchList_ViewModel> listbranch = new List<BranchList_ViewModel>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@Branchids", branchId)};
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetBranch", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listbranch.Add(new BranchList_ViewModel
                    {
                        BranchId = Convert.ToInt16(dr["branchid"]),
                        BranchName = Convert.ToString(dr["branchname"]),
                        site_Guid = (System.Guid)(dr["site_Guid"].ToString() == "00000000-0000-0000-0000-000000000000" ? default(Guid) : dr["site_Guid"])
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return listbranch;
        }

        public DataSet GetReleaseManagementSearch(ReleaseManagementSearch obj)
        {
            List<ReleaseManagementSearch> lstReleaseManagement = new List<ReleaseManagementSearch>();

            SqlParameter[] param = {
                new SqlParameter("@shipper_Guid", obj.ShipperGuid),
                new SqlParameter("@consignee_Guid", obj.ConsigneeGuid),
                new SqlParameter("@branchid", obj.Branchid),
                new SqlParameter("@mawbno", obj.Mawbno),
                new SqlParameter("@fromdate", obj.TransactionFromDate),
                new SqlParameter("@todate", obj.TransactionToDate),
                new SqlParameter("@shipment_status_id", obj.ShipmentStatusId),
                new SqlParameter("@releaseorder_status_id", obj.ReleaseOrderStatusId),
                new SqlParameter("@deliveryorder_status_id", obj.DeliveryOrderStatusId),
                new SqlParameter("@deliveryout_status_id", obj.DeliveryOutStatusId),
                new SqlParameter("@vaulttransfer_status_id", obj.VaultTransferStatusId),
                new SqlParameter("@ownershipchange_status_id", obj.OwnsershipTransferStatusId)
            };
            ds = _dbConn.GetStoreProcedureResult_Dataset("usp_GetDataForReleaseManagement_Search", param);

            return ds;

        }

        public List<ShipmentModel.ShipDetailModel.FTWZModel> GetFTWZList()
        {
            List<ShipmentModel.ShipDetailModel.FTWZModel> listFtwz = new List<ShipmentModel.ShipDetailModel.FTWZModel>();
            try
            {
                SqlParameter[] param = { new SqlParameter() };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetFTWZ");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listFtwz.Add(new ShipmentModel.ShipDetailModel.FTWZModel
                    {
                        guid = (System.Guid)(dr["guid"]),
                        name = Convert.ToString(dr["name"])
                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listFtwz;
        }

        public List<BranchList_ViewModel> GetOBBranchDataList()
        {
            List<BranchList_ViewModel> listbranch = new List<BranchList_ViewModel>();
            try
            {
                int UserID = Convert.ToInt16(SessionParam.UserID);
                //    SqlParameter[] param = {
                //        new SqlParameter("@Branchids", branchId)};
                //ds = _dbConn.GetStoreProcedureScalarResult("usp_GetBranch", param);

                SqlParameter[] param = {
                        new SqlParameter("@UserID", UserID)};

                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetBranchForOB", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listbranch.Add(new BranchList_ViewModel
                    {
                        BranchId = Convert.ToInt16(dr["branchid"]),
                        BranchName = Convert.ToString(dr["branchname"]),
                        site_Guid = (System.Guid)(dr["site_Guid"].ToString() == "00000000-0000-0000-0000-000000000000" ? default(Guid) : dr["site_Guid"])
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return listbranch;
        }

        public List<ShipmentModel.ShipDetailModel.FPDModel> GetFPDList()
        {
            List<ShipmentModel.ShipDetailModel.FPDModel> listFtwz = new List<ShipmentModel.ShipDetailModel.FPDModel>();
            try
            {
                SqlParameter[] param = { new SqlParameter() };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetFPD");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listFtwz.Add(new ShipmentModel.ShipDetailModel.FPDModel
                    {
                        guid = (System.Guid)(dr["guid"]),
                        name = Convert.ToString(dr["name"])
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return listFtwz;
        }
        public List<ShipmentModel.ShipDetailModel.ShipmentListForOutbound> GetShipmentListForOutbound()
        {
            List<ShipmentModel.ShipDetailModel.ShipmentListForOutbound> shipmentListForOutbound = new List<ShipmentModel.ShipDetailModel.ShipmentListForOutbound>();
            try
            {
                SqlParameter[] param = { new SqlParameter() };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetShipperListOB");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    shipmentListForOutbound.Add(new ShipmentModel.ShipDetailModel.ShipmentListForOutbound
                    {
                        Shipper_Guid = (System.Guid)(dr["GUID"]),
                        Shipper_Name = Convert.ToString(dr["Customer_Group_Name"])
                    });
                }
            }
            catch (Exception ex)
            {

            }

            return shipmentListForOutbound;
        }



        public int checkOutboundShipmentCreatedForMAWB(Guid shipmentid)
        {
            int result = 0;
            try
            {
                SqlParameter[] param = { new SqlParameter("@shipmentid", shipmentid) };
                result = _dbConn.GetExecuteScalarForUDT("usp_checkOutboundShipmetCreatedforMAWB", param);
            }
            catch (Exception)
            { }
            return result;
        }

        ///////////////////// Multiple invoice changes
        // outer grid
        public List<MultipleInvoiceviewmodel> getMultipleInvoiceShipmentData(Guid Shipmentid)
        {
            List<MultipleInvoiceviewmodel> listInvoices = new List<MultipleInvoiceviewmodel>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@Shipment_Guid", Shipmentid)
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetShip_MultipleInvoiceData", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listInvoices.Add(new MultipleInvoiceviewmodel
                    {
                        Invoice = dr["Invoice"] != DBNull.Value ? Convert.ToString(dr["Invoice"]) : string.Empty,
                        InvoiceDateDisplay = dr["InvoiceDateDisplay"] != DBNull.Value ? Convert.ToString(dr["InvoiceDateDisplay"]) : string.Empty,
                        InvoiceValue = Convert.ToDecimal(dr["InvoiceValue"]),
                        CommodityTypeDisplay = dr["CommodityTypeDisplay"] != DBNull.Value ? Convert.ToString(dr["CommodityTypeDisplay"]) : string.Empty,
                        quantity = Convert.ToInt32(dr["quantity"]),
                        weight = Convert.ToDecimal(dr["weight"]),
                        InvoiceValue_Unit = dr["InvoiceValue_Unit"] != DBNull.Value ? Convert.ToString(dr["InvoiceValue_Unit"]) : string.Empty,
                        CommodityWT_Unit = dr["CommodityWT_Unit"] != DBNull.Value ? Convert.ToString(dr["CommodityWT_Unit"]) : string.Empty,
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return listInvoices;
        }
        public List<MultipleInvoiceviewmodel> getMultipleInvoiceShipmentDataOB(Guid Shipmentid)
        {
            List<MultipleInvoiceviewmodel> listInvoices = new List<MultipleInvoiceviewmodel>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@Shipment_Guid", Shipmentid)
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetShip_MultipleInvoiceDataOB", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listInvoices.Add(new MultipleInvoiceviewmodel
                    {
                        InvoiceDateDisplay = dr["InvoiceDateDisplay"] != DBNull.Value ? Convert.ToString(dr["InvoiceDateDisplay"]) : string.Empty,
                        Invoice = dr["Invoice"] != DBNull.Value ? Convert.ToString(dr["Invoice"]) : string.Empty,                                           
                        CommodityTypeDisplay = dr["CommodityTypeDisplay"] != DBNull.Value ? Convert.ToString(dr["CommodityTypeDisplay"]) : string.Empty,
                        quantity = Convert.ToInt32(dr["quantity"]),
                        weight = Convert.ToDecimal(dr["weight"])                      
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return listInvoices;
        }
        public List<ShipmentModel.ShipDetailModel.CommodityGroupView> GetInvoiceListOfShipment(Guid shipmentid)
        {
            List<ShipmentModel.ShipDetailModel.CommodityGroupView> listcommodity = new List<ShipmentModel.ShipDetailModel.CommodityGroupView>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@Shipment_Guid", shipmentid)
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetInvoiceListFromShipment", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodity.Add(new ShipmentModel.ShipDetailModel.CommodityGroupView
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
        public List<ShipmentModel.ShipDetailModel.CommodityTypeViewModel> GetCommodityListOfShipmentInvoice(string packinglistInvoice_Guid, string shipmentid)
        {
            List<ShipmentModel.ShipDetailModel.CommodityTypeViewModel> listcommodity = new List<ShipmentModel.ShipDetailModel.CommodityTypeViewModel>();
            try
            {
                SqlParameter ppackinglistInvoice_Guid = new SqlParameter("@Invoice_Guid", packinglistInvoice_Guid);
                SqlParameter pshipmentid = new SqlParameter("@Shipment_Guid", shipmentid);
                SqlParameter[] param = { ppackinglistInvoice_Guid, pshipmentid };

                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetCommodityListFromShipmentInvoice", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodity.Add(new ShipmentModel.ShipDetailModel.CommodityTypeViewModel
                    {
                        guid = (System.Guid)(dr["guid"]),
                        description = Convert.ToString(dr["description"])
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return listcommodity;
        }
        //fetch invoicelist 
        public List<MultipleInvoiceviewmodel> getInvoiceListData(string shipmentId)
        {
            List<MultipleInvoiceviewmodel> invoiceList = new List<MultipleInvoiceviewmodel>();
            SqlParameter sparam = new SqlParameter("@shipemntId", new Guid(shipmentId));
            SqlParameter[] param = { sparam };

            try
            {
                var ds = _dbConn.GetStoreProcedureScalarResult("usp_GetShipmentInvoiceList", param);
                if (ds != null)
                {
                    dt = ds.Tables[0];
                    foreach (DataRow dr in dt.Rows)
                    {
                        invoiceList.Add(new MultipleInvoiceviewmodel
                        {
                            shipmentinvoiceid = (System.Guid)(dr["shipmentInvoceid"].ToString() == "00000000-0000-0000-0000-000000000000" ? default(Guid) : dr["shipmentInvoceid"]),
                            Invoice = Convert.ToString(dr["invoiceno"]),
                            InvoiceDate = Convert.ToDateTime(dr["invoicedate"]),
                            //InvoiceDate = dr["invoicedate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["invoicedate"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                            InvoiceValue = Convert.ToDecimal(dr["invoicevalue"]),
                            InvoiceValue_Unit = Convert.ToString(dr["InvoiceCurrency_Guid"]),
                            shipmentInvocecommodityid = (System.Guid)(dr["shipmentInvocecommodityid"].ToString() == "00000000-0000-0000-0000-000000000000" ? default(Guid) : dr["shipmentInvocecommodityid"]),
                            CommodityType = (System.Guid)(dr["commoditytypeid"]),
                            quantity = Convert.ToInt32(dr["noofqty"]),
                            weight = Convert.ToDecimal(dr["netweight"]),
                            CommodityWT_Unit = Convert.ToString(dr["netweight_UOM_Guid"]),
                            action = "UPDATE",
                            finnessid = (System.Guid)(dr["finnessid"].ToString() == "00000000-0000-0000-0000-000000000000" ? default(Guid) : dr["finnessid"]),
                        });
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return invoiceList;
        }

        public List<MultipleInboundForOutboundViewModel> ChildInboundShipmentRead(string InboundShipmentGuid, string OutboundShipmentGuid)
        {
            List<MultipleInboundForOutboundViewModel> multipleInboundForOutboundList = new List<MultipleInboundForOutboundViewModel>();
            SqlParameter sparam = new SqlParameter("@inbound_shipment_id", InboundShipmentGuid);
            SqlParameter ShipmentGuid = new SqlParameter("@outbound_shipment_id", OutboundShipmentGuid);
            SqlParameter[] param = { sparam, ShipmentGuid };

            try
            {
                var ds = _dbConn.GetStoreProcedureScalarResult("usp_GetInvoiceDetailsForOB", param);
                if (ds != null)
                {
                    dt = ds.Tables[0];
                    foreach (DataRow dr in dt.Rows)
                    {
                        multipleInboundForOutboundList.Add(new MultipleInboundForOutboundViewModel
                        {
                            ShipmentGuid = (System.Guid)(dr["shipmentid"]),
                            ShipmentInvoiceGuid = (System.Guid)(dr["shipmentInvoceid"]),
                            InvoiceNumber = Convert.ToString(dr["invoiceno"]),
                            ShipmentInvoiceCommodityGuid = (System.Guid)(dr["shipmentInvocecommodityid"]),
                            CommodityName = Convert.ToString(dr["commodityName"]),
                            AvailableQuantity = Convert.ToInt32(dr["avQty"]),
                            AvailableWeight = Convert.ToDecimal(dr["avWt"]),
                            NetQuantity = Convert.ToInt32(dr["netQty"]),
                            NetWeight = Convert.ToInt32(dr["netWt"]),
                            SelectedQuantity = Convert.ToInt32(dr["selectedQty"]),
                            SelectedWeight = Convert.ToDecimal(dr["selectedWt"]),
                            commoditytypeid = (System.Guid)(dr["commoditytypeid"]),
                            IOMapping = (System.Guid)(dr["IOMapping"].ToString() == "" || dr["IOMapping"].ToString() == "00000000-0000-0000-0000-000000000000" ? default(Guid) : dr["IOMapping"]),
                            OutBoundInvoiceId = (System.Guid)(dr["OutBoundInvoiceId"].ToString() == "" || dr["OutBoundInvoiceId"].ToString() == "00000000-0000-0000-0000-000000000000" ? default(Guid) : dr["OutBoundInvoiceId"]),
                            OutBoundInvoiceCommodityId = (System.Guid)(dr["OutBoundInvoiceCommodityId"].ToString() == "" || dr["OutBoundInvoiceCommodityId"].ToString() == "00000000-0000-0000-0000-000000000000" ? default(Guid) : dr["OutBoundInvoiceCommodityId"]),
                            outbound_inbound_invoice_mapping_guid = (System.Guid)(dr["IOMapping"].ToString() == "" || dr["IOMapping"].ToString() == "00000000-0000-0000-0000-000000000000" ? default(Guid) : dr["IOMapping"]),
                            MawbNo = Convert.ToString(dr["MawbNo"]),
                            finnessid_commodity = (System.Guid)(dr["finnessid"].ToString() == "" || dr["finnessid"].ToString() == "00000000-0000-0000-0000-000000000000" ? default(Guid) : dr["finnessid"]),
                            Finness = Convert.ToInt32(dr["Finness"])
                        });
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return multipleInboundForOutboundList;
        }

        public List<ShipmentModel.ShipDetailModel.FinnessViewModel> GetFinnessList()
        {
            List<ShipmentModel.ShipDetailModel.FinnessViewModel> listFinness = new List<FinnessViewModel>();
            try
            {
                SqlParameter[] param = { new SqlParameter() };
                ds = _dbConn.GetStoreProcedureScalarResult("multi_ShipmentDropdown");
                dt = ds.Tables[11];
                foreach (DataRow dr in dt.Rows)
                {
                    listFinness.Add(new ShipmentModel.ShipDetailModel.FinnessViewModel
                    {
                        finnessid = (System.Guid)(dr["finnessid"]),
                        Finness = Convert.ToString(dr["Finness"])
                    });
                }
            }
            catch
            {
            }
            return listFinness;
        }

        public List<ShipmentModel.ShipDetailModel.BranchViewModel> GetBranchIdsList()
        {
            List<ShipmentModel.ShipDetailModel.BranchViewModel> listbranch = new List<BranchViewModel>();
            try
            {
                string branchId = SessionParam.User_BranchIDs;
                SqlParameter BranchID = new SqlParameter("@Branchids", branchId);
                BranchID.SqlDbType = SqlDbType.VarChar;
                SqlParameter[] param = { BranchID };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetBranch", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listbranch.Add(new ShipmentModel.ShipDetailModel.BranchViewModel
                    {
                        branchid = Convert.ToInt16(dr["branchid"]),
                        branchname = Convert.ToString(dr["branchname"]),
                        site_Guid = (System.Guid)(dr["site_Guid"].ToString() == "00000000-0000-0000-0000-000000000000" ? default(Guid) : dr["site_Guid"])
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return listbranch;
        }
        public List<ShipmentModel.ShipDetailModel.FinnessViewModel> GetFinnessListByCommodityGroup(string CommodityGroupGuid, string CommodityTypeGuid)
        {
            List<ShipmentModel.ShipDetailModel.FinnessViewModel> listFinness = new List<FinnessViewModel>();
            try
            {
                SqlParameter CommodityGroupGuid1 = new SqlParameter("@CommodityGroupGuid", CommodityGroupGuid);
                CommodityGroupGuid1.SqlDbType = SqlDbType.VarChar;
                SqlParameter CommodityTypeGuid1 = new SqlParameter("@CommodityTypeGuid", CommodityTypeGuid);
                CommodityTypeGuid1.SqlDbType = SqlDbType.VarChar;
                SqlParameter[] param = { CommodityGroupGuid1, CommodityTypeGuid1 };
                ds = _dbConn.GetStoreProcedureScalarResult("uspGetFinness", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listFinness.Add(new ShipmentModel.ShipDetailModel.FinnessViewModel
                    {
                        finnessid = (System.Guid)(dr["finnessid"]),
                        Finness = Convert.ToString(dr["Finness"])
                    });
                }
            }
            catch
            {
            }
            return listFinness;
        }
        public List<ShipmentModel.ShipDetailModel.BranchAccess> GetBranchwiseAccessToTracking(string shipmentID)
        {
            List<ShipmentModel.ShipDetailModel.BranchAccess> ShipmentStatus = new List<ShipmentModel.ShipDetailModel.BranchAccess>();
            try
            {
                SqlParameter oup = new SqlParameter("@shipmentid_Guid", new Guid(shipmentID));
                oup.SqlDbType = SqlDbType.UniqueIdentifier;
                SqlParameter[] param = { oup };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetBranchIdofShipment", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    ShipmentStatus.Add(new ShipmentModel.ShipDetailModel.BranchAccess
                    {
                        LoginUserBranch = SessionParam.User_BranchID,
                        LoginUserBranchAccessList = SessionParam.User_BranchIDs,
                        ShipmentBranch = dr["ShipmentBranchId"] == DBNull.Value ? "" : dr["ShipmentBranchId"].ToString()
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return ShipmentStatus;
        }
        public List<ShipmentModel.ShipDetailModel.BranchAccess> GetBranchwiseAccessToTrackingRichemont(string shipmentID)
        {
            List<ShipmentModel.ShipDetailModel.BranchAccess> ShipmentStatus = new List<ShipmentModel.ShipDetailModel.BranchAccess>();
            try
            {
                SqlParameter oup = new SqlParameter("@shipmentid_Guid", new Guid(shipmentID));
                oup.SqlDbType = SqlDbType.UniqueIdentifier;
                SqlParameter[] param = { oup };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetBranchIdof_RichemontShipment", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    ShipmentStatus.Add(new ShipmentModel.ShipDetailModel.BranchAccess
                    {
                        LoginUserBranch = SessionParam.User_BranchID,
                        LoginUserBranchAccessList = SessionParam.User_BranchIDs,
                        ShipmentBranch = dr["ShipmentBranchId"] == DBNull.Value ? "" : dr["ShipmentBranchId"].ToString(),
                        DeliveryBranch = dr["DeliveryBranchId"] == DBNull.Value ? "" : dr["DeliveryBranchId"].ToString()
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return ShipmentStatus;
        }
        public List<ShipmentModel.ShipDetailModel.BranchAccess> GetBranchwiseAccessToTrackingOB(string shipmentID)
        {
            List<ShipmentModel.ShipDetailModel.BranchAccess> ShipmentStatus = new List<ShipmentModel.ShipDetailModel.BranchAccess>();
            try
            {
                SqlParameter oup = new SqlParameter("@shipmentid_Guid", new Guid(shipmentID));
                oup.SqlDbType = SqlDbType.UniqueIdentifier;
                SqlParameter[] param = { oup };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetBranchIdofOutBoundShipment", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    ShipmentStatus.Add(new ShipmentModel.ShipDetailModel.BranchAccess
                    {
                        LoginUserBranch = SessionParam.User_BranchID,
                        LoginUserBranchAccessList = SessionParam.User_BranchIDs,
                        OutBoundToBranchID = dr["Out Bound To Branch ID"] == DBNull.Value ? "" : dr["Out Bound To Branch ID"].ToString(),
                        OutBoundFromBranch = dr["Out Bound From Branch"] == DBNull.Value ? "" : dr["Out Bound From Branch"].ToString()
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return ShipmentStatus;
        }

        public string DeleteSelectedPackingListBarsFromShipment(DataTable packingListBarList, string shipmentid)
        {
            string res = "";
            try
            {
                SqlParameter bartable = new SqlParameter("@udt_TblShipmentPackingListToDelete", packingListBarList);
                bartable.SqlDbType = SqlDbType.Structured;
                bartable.TypeName = "[dbo].[udt_TblShipmentPackingListToDelete]";

                SqlParameter shipment_id = new SqlParameter("@shipmentid_Guid", new Guid(shipmentid));
                shipment_id.SqlDbType = SqlDbType.UniqueIdentifier;

                SqlParameter[] param = { bartable, shipment_id };

                res = _dbConn.GetExecuteScalarForUDT_Return("usp_DeleteSelectedShipmentPackingListBars", param);
            }
            catch (Exception)
            {
                throw;
            }
            return res;
        }
        public string DeleteAllPackingListBarsFromShipment(string shipmentid)
        {
            string res = "";
            try
            {
                SqlParameter shipment_id = new SqlParameter("@shipmentid_Guid", new Guid(shipmentid));
                shipment_id.SqlDbType = SqlDbType.UniqueIdentifier;
                
                SqlParameter[] param = {shipment_id };

                res = _dbConn.GetExecuteScalarForUDT_Return("usp_DeleteAllShipmentPackingListBars", param);
                return res;
            }
            catch (Exception ex)
            {
                throw;
            }
      
        }


        public Dictionary<string, string> EodDataCancel(int headerid, int cancelledby)

        {
            var result = new Dictionary<string, string>();

            try
            {

                //SqlParameter headerid1 = new SqlParameter("@headerid", headerid);
                //SqlParameter cancelledby1 = new SqlParameter("@cancelledby", cancelledby);


                SqlParameter oup = new SqlParameter("@retStatus", SqlDbType.VarChar, 25);
                oup.Direction = ParameterDirection.Output;
                SqlParameter oup1 = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000);
                oup1.Direction = ParameterDirection.Output;

                //headerid.SqlDbType = SqlDbType.UniqueIdentifier;


                //SqlParameter[] param = { headerid1, cancelledby1 };

                SqlParameter[] param = {
                                            new SqlParameter("@headerid", headerid) ,
                                            new SqlParameter("@cancelledby", cancelledby) ,
                                           oup,
                                           oup1
                                           };
                result = _dbConn.GetExecuteScalarForEOD("usp_CancelEOD_EOD", param);

                return result;
            }
            catch (Exception)
            {
                throw;
            }

        }
        public List<ShipmentModel.Inventrydata> GeneratedViewEOD(int headerid)


        {
            //var result;
            ////var result ="";
            //var result = new Dictionary<string, string>();
            List<ShipmentModel.Inventrydata> listcommodity = new List<ShipmentModel.Inventrydata>();
            try
            {

                //SqlParameter headerid1 = new SqlParameter("@headerid", headerid);
                //SqlParameter cancelledby1 = new SqlParameter("@cancelledby", cancelledby);


                //SqlParameter headerid1 = new SqlParameter("@headerid", headerid);
                SqlParameter[] param = {
                    new SqlParameter("@headerid", headerid)};

                //SqlParameter[] param = { headerid1 };

                //return _dbConn.GetStoreProcedureScalarResult("usp_ViewEOD_EOD", param);
                ds = _dbConn.GetStoreProcedureScalarResult("usp_ViewEOD_EOD", param);

                dt = ds.Tables[0];

                foreach (DataRow dr in dt.Rows)
                {

                    Inventrydata obj = new Inventrydata();
                    obj.eoddate = Convert.ToString(dr["EOD Date"]);
                    obj.branchname = Convert.ToString(dr["Branch"]);
                    obj.Shipper = Convert.ToString(dr["Shipper"]);

                    obj.Consignee = Convert.ToString(dr["Consignee"]);
                    obj.MAWB = Convert.ToString(dr["MAWB"]);
                    obj.InvoiceNo = Convert.ToString(dr["InvoiceNo"]);
                    obj.COMMODITY = Convert.ToString(dr["COMMODITY"]);
                    obj.CommodityType = Convert.ToString(dr["CommodityType"]) == "" ? 0 : Convert.ToInt32(dr["CommodityType"]);
                    obj.OPENING_BAL_QTY = Convert.ToString(dr["Vault Opening Balance in Qty"]) == "" ? 0 : Convert.ToInt32(dr["Vault Opening Balance in Qty"]);

                    // OPENING_BAL_QTY = Convert.ToInt32(dr["OPENING_BAL_QTY"]),
                    obj.OPENING_BAL_WT = Convert.ToString(dr["Vault Opening Balance in Weight"]);

                    obj.DOQty_Todays = Convert.ToString(dr["Vault In Qty"]) == "" ? 0 : Convert.ToInt32(dr["Vault In Qty"]);
                    obj.DOWT_Todays = Convert.ToString(dr["Vault In Weight"]);
                    obj.NoOfDeliveries_Todays = Convert.ToString(dr["Delivered Qty"]) == "" ? 0 : Convert.ToInt32(dr["Delivered Qty"]);
                    obj.NoOfWindowDeliveries_Todays = Convert.ToString(dr["Delivered Weight"]);
                    obj.NoOfDoorDeliveries_Todays = Convert.ToString(dr["Total Deliveries"]);
                    obj.VTQty_Todays = Convert.ToString(dr["Window Deliveries"]);
                    obj.VTWT_Todays = Convert.ToString(dr["Door Deliveries"]);
                    obj.VTWT_Total_AsOnEodDate = Convert.ToString(dr["Vault Out Qty"]);
                    obj.ROWT_Total_AsOnEodDate = Convert.ToString(dr["Vault Out Weight"]) == "" ? 0 : Convert.ToInt32(dr["Vault Out Weight"]);
                    obj.ROQTY_Total_AsOnEodDate = Convert.ToString(dr["Vault Closing Balance in Qty Physical"]);
                    obj.DOWT_Total_AsOnEodDate = Convert.ToString(dr["Vault Closing Balance in Weight Physical"]);
                    //obj.DOQTY_Total_AsOnEodDate = Convert.ToString(dr["DOQTY_Total_AsOnEodDate"]) == "" ? 0 : Convert.ToInt32(dr["DOQTY_Total_AsOnEodDate"]); 
                    //obj.DOQTY_Total_AsOnEodDate = Convert.ToInt32(dr["DOQTY_Total_AsOnEodDate"]);
                    obj.DOQTY_Total_AsOnEodDate = Convert.ToString(dr["Release Qty"]);
                    //obj.Shipper_Customer_Group_Guid = Convert.ToString(dr["Release Qty"]) == "" ? 0 : Convert.ToInt32(dr["Release Qty"]);
                    obj.ROWT_Todays = Convert.ToString(dr["Release Weight"]);
                    obj.BALVAULTWT = Convert.ToString(dr["Balance Under Shipper Qty"]);
                    obj.ROQty_Todays = Convert.ToString(dr["Balance Under Shipper Weight"]);
                    obj.BALSHIPPERQTY = Convert.ToString(dr["Balance Under Consignee Qty"]);
                    obj.BALSHIPPERWT = Convert.ToString(dr["Balance Under Consignee Weight"]);
                    obj.BALCONSIGNEEQTY = Convert.ToString(dr["Vault Opening Balance in Qty Virtual"]);
                    obj.BALCONSIGNEEWT = Convert.ToString(dr["Vault Opening Balance in Weight Virtual"]);

                    listcommodity.Add(obj);

                    //listcommodity.Add(new ShipmentModel.Inventrydata
                    //{

                    // Shipper = Convert.ToString(dr["Shipper"]),
                    // Consignee = Convert.ToString(dr["Consignee"]),
                    // MAWB = Convert.ToString(dr["MAWB"]),
                    // InvoiceNo = Convert.ToString(dr["InvoiceNo"]),
                    // COMMODITY = Convert.ToString(dr["COMMODITY"]),
                    // CommodityType = Convert.ToInt32(dr["CommodityType"]),
                    // OPENING_BAL_QTY = Convert.ToInt32(dr["Vault Opening Balance in Qty"]),

                    //// OPENING_BAL_QTY = Convert.ToInt32(dr["OPENING_BAL_QTY"]),
                    // OPENING_BAL_WT = Convert.ToString(dr["Vault Opening Balance in Weight"]),
                    // DOQty_Todays = Convert.ToInt32(dr["Vault In Qty"]),
                    // DOWT_Todays = Convert.ToString(dr["Vault In Weight"]),
                    // NoOfDeliveries_Todays = Convert.ToInt32(dr["Delivered Qty"]),
                    // NoOfWindowDeliveries_Todays = Convert.ToString(dr["Delivered Weight"]),
                    // NoOfDoorDeliveries_Todays = Convert.ToString(dr["Total Deliveries"]),
                    // VTQty_Todays = Convert.ToString(dr["Window Deliveries"]),
                    // VTWT_Todays = Convert.ToString(dr["Door Deliveries"]),
                    // VTWT_Total_AsOnEodDate = Convert.ToString(dr["Vault Out Qty"]),
                    // ROWT_Total_AsOnEodDate = Convert.ToInt32(dr["Vault Out Weight"]),
                    // ROQTY_Total_AsOnEodDate = Convert.ToString(dr["Vault Closing Balance in Qty Physical"]),
                    // DOWT_Total_AsOnEodDate = Convert.ToString(dr["Vault Closing Balance in Weight Physical"]),
                    // DOQTY_Total_AsOnEodDate = Convert.ToString(dr["DOQTY_Total_AsOnEodDate"]),
                    // Shipper_Customer_Group_Guid = Convert.ToString(dr["Release Qty"]),
                    // ROWT_Todays = Convert.ToString(dr["Release Weight"]),
                    // BALVAULTWT = Convert.ToString(dr["Balance Under Shipper Qty"]),
                    // ROQty_Todays = Convert.ToString(dr["Balance Under Shipper Weight"]),
                    // BALSHIPPERQTY = Convert.ToString(dr["Balance Under Consignee Qty"]),
                    //  BALSHIPPERWT = Convert.ToString(dr["Balance Under Consignee Weight"]),
                    //  BALCONSIGNEEQTY = Convert.ToString(dr["Vault Opening Balance in Qty Virtual"]),
                    //  BALCONSIGNEEWT = Convert.ToString(dr["Vault Opening Balance in Weight Virtual"]), 

                    //Release Weight = Convert.ToString(dr["Vault Closing Balance in Qty Virtual"]),
                    //Release Weight = Convert.ToString(dr["Vault Closing Balance in Weight Virtual"]),
                    //});
                }
                return listcommodity;
            }



            catch (Exception ex)
            {
                return null;
            }
            //return result;


        }

        public DataSet GetDirectDeliveryShipDoc(string shipmentId)
        {
            try
            {
                SqlParameter sparam = new SqlParameter("@shipmentid_Guid", shipmentId);
                SqlParameter[] param = { sparam };

                var ds = _dbConn.GetStoreProcedureScalarResult("usp_GetDirectDeliveryShipDoc", param);
                return ds;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public List<BranchList_ViewModel> GetBranchDetailEOD(string branchId)
        {
            List<BranchList_ViewModel> listbranch = new List<BranchList_ViewModel>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@Branchids", branchId)};
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetBranch", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listbranch.Add(new BranchList_ViewModel
                    {
                        BranchId = Convert.ToInt16(dr["branchid"]),
                        BranchName = Convert.ToString(dr["branchname"]),
                        site_Guid = (System.Guid)(dr["site_Guid"].ToString() == "00000000-0000-0000-0000-000000000000" ? default(Guid) : dr["site_Guid"])
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return listbranch;
        }
        public List<ShipmentModel.ShipDetailModel.TblShipStatusExp> ShipStatusExport(string shipmentID)
        {
            List<ShipmentModel.ShipDetailModel.TblShipStatusExp> ShipmentStatus = new List<ShipmentModel.ShipDetailModel.TblShipStatusExp>();
            try
            {
                SqlParameter oup = new SqlParameter("@shipmentid_Guid", new Guid(shipmentID));
                oup.SqlDbType = SqlDbType.UniqueIdentifier;
                SqlParameter[] param = { oup };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_getshipstatusexport ", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    ShipmentStatus.Add(new ShipmentModel.ShipDetailModel.TblShipStatusExp
                    {
                        ShipmentId = (System.Guid)(dr["shipmentid"]),
                        Open = dr["Open"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["Open"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        In_Transit = dr["InTransit"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["InTransit"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        Export = dr["Exported"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["Exported"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat)

                    });
                }
            }
            catch (Exception ex)
            {
            }
            return ShipmentStatus;
        }
        public Dictionary<string, string> DealInShipmentCancel(Guid DealId, Guid ETFShipmentId, int StatusId, string ActnBtn, int reasonid, string remarks)
        {
            var result = new Dictionary<string, string>();
            int cancelby = Convert.ToInt16(SessionParam.UserID);
            try
            {

                SqlParameter Deald = new SqlParameter("@dealinid", DealId);
                SqlParameter ETFShipId = new SqlParameter("@etfshipmentid", ETFShipmentId);
                SqlParameter Statusid = new SqlParameter("@statusid", StatusId);
                SqlParameter ActionBtn = new SqlParameter("@actionButton", ActnBtn);
                SqlParameter Reasonid = new SqlParameter("@reasonid", reasonid);
                SqlParameter remark = new SqlParameter("@remarks", remarks);
                SqlParameter uname = new SqlParameter("@cancelledby", cancelby);

                SqlParameter retStatus1 = new SqlParameter("@retStatus", SqlDbType.VarChar, 25);
                retStatus1.Direction = ParameterDirection.Output;
                SqlParameter retMessage1 = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000);
                retMessage1.Direction = ParameterDirection.Output;


                SqlParameter[] param = { Deald, ETFShipId, Statusid, ActionBtn, Reasonid, remark, uname, retStatus1, retMessage1 };

                result = _dbConn.GetExecuteScalarForInsertETFDeatailApproved("uspCancellDealInRequest_ETF", param);


            }
            catch (Exception ex)
            {

            }
            return result;
        }
        public Dictionary<string, string> DealInShipmentApproved(Guid DealId, Guid ETFShipmentId, int qty, string Weight, int StatusId, string ActnBtn)
        {
            var result = new Dictionary<string, string>();
            int approvedby = Convert.ToInt16(SessionParam.UserID);
            try
            {

                SqlParameter Deald = new SqlParameter("@dealinid", DealId);
                SqlParameter ETFShipId = new SqlParameter("@etfshipmentid", ETFShipmentId);
                SqlParameter Qy = new SqlParameter("@qty", qty);
                SqlParameter WT = new SqlParameter("@weight", Weight);
                SqlParameter Statusid = new SqlParameter("@statusid", StatusId);
                SqlParameter ActionBtn = new SqlParameter("@actionButton", ActnBtn);
                SqlParameter uname = new SqlParameter("@approveby", approvedby);

                SqlParameter retStatus1 = new SqlParameter("@retStatus", SqlDbType.VarChar, 25);
                retStatus1.Direction = ParameterDirection.Output;
                SqlParameter retMessage1 = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000);
                retMessage1.Direction = ParameterDirection.Output;


                SqlParameter[] param = { Deald, ETFShipId, Qy, WT, Statusid, ActionBtn, uname, retStatus1, retMessage1 };

                result = _dbConn.GetExecuteScalarForInsertETFDeatailApproved("uspAppoveDealIn_ETF", param);


            }
            catch (Exception ex)
            {

            }
            return result;
        }
        public List<DealInGridData> GetDealInSearchDeatails_etf(DealInSearch obj)
        {
            int username = Convert.ToInt16(SessionParam.UserID);
            List<DealInGridData> lastGridData = new List<DealInGridData>();
            try
            {

                SqlParameter[] param = {
                    new SqlParameter("@custodianid", obj.custodianid),
                    new SqlParameter("@mutualfunid", obj.mutualfunid),
                    new SqlParameter("@authorizePartyID", obj.authorizePartyID),
                    new SqlParameter("@commodityID", obj.commodityID),
                    new SqlParameter("@branchid", obj.branchid),
                    new SqlParameter("@userid",username),
                    new SqlParameter("@statusid",obj.statusid),
                       new SqlParameter("@assignePalletStatus",obj.assignePalletStatus),
                    new SqlParameter("@fromDate",obj.FromDate),
                    new SqlParameter("@toDate",obj.Todate),
                    new SqlParameter("@action",obj.Action)
                };
                ds = _dbConn.GetStoreProcedureResult_Dataset("uspGetDealInDetail_MainListing_ETF", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    lastGridData.Add(new DealInGridData
                    {
                        DealInId = (System.Guid)(dr["dealinId"]),
                        ETFShipmentID = (System.Guid)(dr["ETFShipmentID"]),
                        MutualFund_Name = Convert.ToString(dr["MutualFund_Name"]),
                        branchname = Convert.ToString(dr["branchname"]),
                        Commodity = Convert.ToString(dr["Commodity"]),
                        AuthorizePartyName = Convert.ToString(dr["AuthorizePartyName"]),
                        qty = Convert.ToInt32(dr["qty"]),
                        weight = Convert.ToDecimal(dr["weight"]),
                        dealindate = Convert.ToDateTime(dr["dealindate"]),
                        referencenumber = Convert.ToString(dr["referencenumber"]),
                        statusname = Convert.ToString(dr["statusname"]),
                        Custodian_Name = Convert.ToString(dr["Custodian_Name"]),
                        isDeleteAllowed = Convert.ToInt32(dr["isDeleteAllowed"]),
                        isCancelledAllowed = Convert.ToInt32(dr["isCancelledAllowed"]),
                        isRejectAllowed = Convert.ToString(dr["isRejectAllowed"]),
                        isApproveAllowed = Convert.ToString(dr["isApproveAllowed"]),
                        Subcommodity = Convert.ToString(dr["SubCommodity"]),
                        PalletAssignedStatus = Convert.ToString(dr["PalletAssignedStatus"])

                    });
                }
            }
            catch (Exception ex)
            {
            }
            return lastGridData;
        }
        public List<ShipmentModel.TblCust> GetCustList()
        {


            List<ShipmentModel.TblCust> listCustodian = new List<TblCust>();
            try
            {
                ds = _dbConn.GetStoreProcedureScalarResult("uspGetCustodian_ETF", null);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listCustodian.Add(new ShipmentModel.TblCust
                    {
                        Guid = (System.Guid)(dr["Guid"]),
                        Custodian_Code = Convert.ToString(dr["Custodian_Code"]),
                        Custodian_Name = Convert.ToString(dr["Custodian_Name"])
                    });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return listCustodian;
        }
        public List<ShipmentModel.TblQrMutualFund> GetQRMutualFund()
        {
            List<ShipmentModel.TblQrMutualFund> listQrMF = new List<TblQrMutualFund>();
            try
            {
                ds = _dbConn.GetStoreProcedureScalarResult("uspGetMutualFund_ETF", null);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listQrMF.Add(new ShipmentModel.TblQrMutualFund
                    {
                        guid = (System.Guid)(dr["Guid"]),
                        MutualFund_Code = Convert.ToString(dr["MutualFund_Code"]),
                        MutualFund_Name = Convert.ToString(dr["MutualFund_Name"])
                    });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return listQrMF;
        }
        public List<ShipmentModel.TblAuthorize> GetAuPartyList()
        {
            List<ShipmentModel.TblAuthorize> listAuParty = new List<TblAuthorize>();
            try
            {
                ds = _dbConn.GetStoreProcedureScalarResult("uspGetAuthorizeParty_ETF", null);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listAuParty.Add(new ShipmentModel.TblAuthorize
                    {
                        guid = (System.Guid)(dr["GUID"]),
                        Customer_Code = Convert.ToString(dr["Customer_Group_Code"]),
                        Customer_Name = Convert.ToString(dr["Customer_Group_Name"])
                    });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return listAuParty;
        }
        public List<ShipmentModel.TblCommodity> GetCommodityList(int branchid, string custodianId, string MumutualfundId)
        {
            List<ShipmentModel.TblCommodity> listCommodity = new List<TblCommodity>();
            try
            {
                SqlParameter branchid1 = new SqlParameter("@branchid", branchid);
                SqlParameter custodianId1 = new SqlParameter("@custodianId", custodianId);
                SqlParameter MumutualfundId1 = new SqlParameter("@mutualfundId", MumutualfundId);
                SqlParameter[] param = { branchid1, custodianId1, MumutualfundId1 };
                ds = _dbConn.GetStoreProcedureScalarResult("uspGetCommodityGroup_ETF", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listCommodity.Add(new ShipmentModel.TblCommodity
                    {
                        guid = (System.Guid)(dr["guid"]),
                        Name = Convert.ToString(dr["name"])
                    });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return listCommodity;
        }
        public Dictionary<string, string> uspDeleteDealInDoc_ETF(long documentid)
        {
            var result = new Dictionary<string, string>();

            SqlParameter retStatus1 = new SqlParameter("@retStatus", SqlDbType.VarChar, 25);
            retStatus1.Direction = ParameterDirection.Output;
            SqlParameter retMessage1 = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000);
            retMessage1.Direction = ParameterDirection.Output;
            try
            {
                SqlParameter[] para ={

                   new SqlParameter("@documentid",documentid),
                      retStatus1,
                      retMessage1
            };


                result = _dbConn.GetExecuteScalarForInsertETFDeatail("uspDeleteDealInDoc_ETF", para);

                return result;
            }
            catch (Exception)
            {
                throw;
            }

        }
        public Dictionary<string, string> InsertDealIn_CommonButton_ETF(Guid DealIn_Edit, Guid ETFShipId, string DealInDate, string DealInReferenceNo, Guid AuthorizePartyGuid, int qty, string weight, int StatusId, string ActionBtn, string Remarks, string DoNumber)
        {
            var result = new Dictionary<string, string>();
            int username = Convert.ToInt16(SessionParam.UserID);
            try
            {
                SqlParameter Deal_Edit = new SqlParameter("@dealinid_edit", DealIn_Edit);
                SqlParameter ETFShiId = new SqlParameter("@etfshipmentid", ETFShipId);
                SqlParameter DealDate = new SqlParameter("@dealindate", DealInDate);
                SqlParameter DealRefNo = new SqlParameter("@referencenumber", DealInReferenceNo);
                SqlParameter AuthPartyId = new SqlParameter("@authorizePartyID", AuthorizePartyGuid);
                SqlParameter DealQTY = new SqlParameter("@qty", qty);
                SqlParameter wt = new SqlParameter("@weight", weight);
                SqlParameter StatId = new SqlParameter("@statusid", StatusId);
                SqlParameter ActnBtn = new SqlParameter("@actionButton", ActionBtn);
                SqlParameter AddedBy = new SqlParameter("@addedby", username);
                SqlParameter remarks = new SqlParameter("@Remarks", Remarks);
                SqlParameter DONO = new SqlParameter("@donumber", DoNumber);

                SqlParameter DealInId_oup = new SqlParameter("@dealinid", SqlDbType.UniqueIdentifier);
                DealInId_oup.Direction = ParameterDirection.Output;
                SqlParameter retStatus1 = new SqlParameter("@retStatus", SqlDbType.VarChar, 25);
                retStatus1.Direction = ParameterDirection.Output;
                SqlParameter retMessage1 = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000);
                retMessage1.Direction = ParameterDirection.Output;

                SqlParameter[] param = { Deal_Edit, ETFShiId, DealDate, DealRefNo, AuthPartyId, DealQTY, wt, StatId, ActnBtn, AddedBy, remarks, DONO, DealInId_oup, retStatus1, retMessage1 };
                result = _dbConn.GetExecuteScalarForDealInETF_retStatus_retMsg_DealInId("uspInsertDealIn_CommonButton_ETF", param);

            }
            catch (Exception er)
            {

                // Console.WriteLine(er);
            }
            return result;
        }
        public Dictionary<string, string> uspInsertBarDealIn_ETF(Guid dealInId, Guid ETFShipId, DataTable dt)
        {
            var result = new Dictionary<string, string>();
            try
            {

                int username = Convert.ToInt16(SessionParam.UserID);

                SqlParameter dealid = new SqlParameter("@dealinid", dealInId);
                SqlParameter EtfshiId = new SqlParameter("@ETFShipmentID", ETFShipId);

                SqlParameter InsertBar = new SqlParameter("@udt_InsertBarDealIn_ETF", dt);
                InsertBar.SqlDbType = SqlDbType.Structured;
                InsertBar.TypeName = "[dbo].[udt_InsertBarDealIn_ETF]";

                SqlParameter Uploadby = new SqlParameter("@uploadedby", username);

                SqlParameter retStatus1 = new SqlParameter("@retStatus", SqlDbType.VarChar, 25);
                retStatus1.Direction = ParameterDirection.Output;
                SqlParameter retMessage1 = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000);
                retMessage1.Direction = ParameterDirection.Output;

                SqlParameter[] param = { dealid, EtfshiId, InsertBar, Uploadby, retStatus1, retMessage1 };
                result = _dbConn.GetExecuteScalarForInsertETFDeatail("uspInsertBarDealIn_ETF", param);


            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in ValidateBarDealInETF: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
            }
            return result;
        }
        public Dictionary<string, string> UploadDealInDocument(DealInDeocumentETF filelist)
        {
            var result = new Dictionary<string, string>();
            int username = Convert.ToInt16(SessionParam.UserID);
            SqlParameter retStatus1 = new SqlParameter("@retStatus", SqlDbType.VarChar, 25);
            retStatus1.Direction = ParameterDirection.Output;
            SqlParameter retMessage1 = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000);
            retMessage1.Direction = ParameterDirection.Output;
            SqlParameter documentid = new SqlParameter("@documentid", SqlDbType.BigInt, 1000);
            documentid.Direction = ParameterDirection.Output;
            try
            {
                SqlParameter[] para ={

                   new SqlParameter("@dealinid", filelist.DealInId),
                   new SqlParameter("@documentname", filelist.DocumentName),
                   new SqlParameter("@path", filelist.Path),
                   new SqlParameter ("@filename",filelist.FileName),
                   new SqlParameter("@uploadedby",username),
                      documentid,
                      retStatus1,
                      retMessage1
            };


                result = _dbConn.GetExecuteScalarForInsertETFDocument("uspUploadDealInDocument_ETF", para);

                return result;
            }
            catch (Exception)
            {
                throw;
            }

        }
        public Dictionary<string, string> InsertDealInForDraftSubApprovedButton(Guid DealIn_Edit, Guid ETFShipId, Guid AuthorizePartyGuid, string DealInDate, string DealInReferenceNo, int qty, string weight, int StatusId, string ActionBtn, string Remarks, string DoNumber)
        {
            var result = new Dictionary<string, string>();
            int username = Convert.ToInt16(SessionParam.UserID);
            try
            {
                SqlParameter Deal_Edit = new SqlParameter("@dealinid_edit", DealIn_Edit);
                SqlParameter ETFShiId = new SqlParameter("@etfshipmentid", ETFShipId);
                SqlParameter AuthPartyId = new SqlParameter("@authorizePartyID", AuthorizePartyGuid);
                SqlParameter DealDate = new SqlParameter("@dealindate", DealInDate);
                SqlParameter DealRefNo = new SqlParameter("@referencenumber", DealInReferenceNo);
                SqlParameter DealQTY = new SqlParameter("@qty", qty);
                SqlParameter wt = new SqlParameter("@weight", weight);
                SqlParameter StatId = new SqlParameter("@statusid", StatusId);
                SqlParameter ActnBtn = new SqlParameter("@actionButton", ActionBtn);
                SqlParameter AddedBy = new SqlParameter("@addedby", username);
                SqlParameter remarks = new SqlParameter("@Remarks", Remarks);
                SqlParameter DONO = new SqlParameter("@donumber", DoNumber);

                SqlParameter DealInId_oup = new SqlParameter("@dealinid", SqlDbType.UniqueIdentifier);
                DealInId_oup.Direction = ParameterDirection.Output;
                SqlParameter retStatus1 = new SqlParameter("@retStatus", SqlDbType.VarChar, 25);
                retStatus1.Direction = ParameterDirection.Output;
                SqlParameter retMessage1 = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000);
                retMessage1.Direction = ParameterDirection.Output;

                SqlParameter[] param = { Deal_Edit, DealDate, ETFShiId, DealRefNo, AuthPartyId, DealQTY, wt, StatId, ActnBtn, AddedBy, remarks, DONO, DealInId_oup, retStatus1, retMessage1 };
                result = _dbConn.GetExecuteScalarForDealInETF_retStatus_retMsg_DealInId("uspInsertDealIn_CommonButton_ETF", param);

            }
            catch (Exception er)
            {

                // Console.WriteLine(er);
            }
            return result;
        }
        public List<ShipmentModel.TblBranch> GetbranchlistQRetf()
        {
            int username = Convert.ToInt16(SessionParam.UserID);
            SqlParameter Userid = new SqlParameter("@userid", username);
            SqlParameter[] param = { Userid };
            List<ShipmentModel.TblBranch> listBranch = new List<ShipmentModel.TblBranch>();
            try
            {

                ds = _dbConn.GetStoreProcedureScalarResult("uspGetBranchDetail_ETF", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listBranch.Add(new ShipmentModel.TblBranch
                    {
                        BranchId = Convert.ToInt32(dr["branchid"]),
                        branchName = Convert.ToString(dr["branchname"])
                    });

                }
            }
            catch (Exception)
            {

                throw;
            }
            return listBranch;
        }
        public List<ShipmentModel.tblCustDetails> GetCustodianList(int branchId)
        {
            SqlParameter BrId = new SqlParameter("@branchid", branchId);
            SqlParameter[] param = { BrId };

            List<ShipmentModel.tblCustDetails> listCustodian = new List<tblCustDetails>();
            try
            {
                ds = _dbConn.GetStoreProcedureScalarResult("uspGetCustodianDetail_ETF", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listCustodian.Add(new ShipmentModel.tblCustDetails
                    {
                        CustodianId = (System.Guid)(dr["CustodianId"]),
                        Custodian_Name = Convert.ToString(dr["CustodianName"])
                    });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return listCustodian;
        }
        public List<ShipmentModel.TblMutualFundQRETF> GetMutualFundList(Guid CustodianId, int barnchId, Guid Commodityid)
        {
            SqlParameter BrId = new SqlParameter("@branchid", barnchId);
            SqlParameter CusId = new SqlParameter("@custodianId", CustodianId);
            SqlParameter ComdityId = new SqlParameter("@commodityid", Commodityid);

            SqlParameter[] param = { BrId, CusId, ComdityId };

            List<ShipmentModel.TblMutualFundQRETF> listMutualFund = new List<TblMutualFundQRETF>();
            try
            {
                ds = _dbConn.GetStoreProcedureScalarResult("uspGetMutualFundDetail_ETF", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listMutualFund.Add(new ShipmentModel.TblMutualFundQRETF
                    {
                        MutualFund_Guid = (System.Guid)(dr["MutualFund_Guid"]),
                        MutualFund_Name = Convert.ToString(dr["MutualFundName"])          
                    });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return listMutualFund;
        }
        public DataSet getDealInForEDITETF(string DealId, Guid ETFShipmentID)
        {
            SqlParameter DealId1 = new SqlParameter("@dealinid", DealId);
            SqlParameter ETFShipmentID1 = new SqlParameter("@ETFShipmentID", ETFShipmentID);
            SqlParameter maxGroupNo1 = new SqlParameter("@maxGroupNo", SqlDbType.VarChar, 25);
            maxGroupNo1.Direction = ParameterDirection.Output;

            SqlParameter[] param = { DealId1, ETFShipmentID1, maxGroupNo1 };

            var ds = _dbConn.GetExecuteScalarForEtfDIEdit("uspGetDealInDetailOpenDeatil_ETF", param);

            return ds;
        }
        public List<BranchList_ViewModel> GetBranchDetaiForEtfDeal_In(string branchId)
        {
            List<BranchList_ViewModel> listbranch = new List<BranchList_ViewModel>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@Branchids", branchId)};
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetBranch", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listbranch.Add(new BranchList_ViewModel
                    {
                        BranchId = Convert.ToInt16(dr["branchid"]),
                        BranchName = Convert.ToString(dr["branchname"]),
                        site_Guid = (System.Guid)(dr["site_Guid"].ToString() == "00000000-0000-0000-0000-000000000000" ? default(Guid) : dr["site_Guid"])
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return listbranch;
        }
        public Dictionary<string, string> uspInsertPallet_AddPallet_ETF(Guid ETFshipmentId, Guid RackId, string NewBoxNumber, int MaxCapacity, string ManualBoxNo)
        {
            var result = new Dictionary<string, string>();
            int username = Convert.ToInt16(SessionParam.UserID);
            try
            {

                SqlParameter ETFShiId = new SqlParameter("@etfshipmentid", ETFshipmentId);
                SqlParameter rckId = new SqlParameter("@rackid", RackId);
                SqlParameter newBoxNo = new SqlParameter("@newboxnumber", NewBoxNumber);
                SqlParameter maxCap = new SqlParameter("@maxCapacity", MaxCapacity);
                SqlParameter AddedBy = new SqlParameter("@addedby", username);
                SqlParameter ManualBNo = new SqlParameter("@manualBoxNumber", ManualBoxNo);

                SqlParameter retStatus1 = new SqlParameter("@retStatus", SqlDbType.VarChar, 25);
                retStatus1.Direction = ParameterDirection.Output;
                SqlParameter retMessage1 = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000);
                retMessage1.Direction = ParameterDirection.Output;

                SqlParameter[] param = { ETFShiId, rckId, newBoxNo, ManualBNo, maxCap, AddedBy, retStatus1, retMessage1 };
                result = _dbConn.GetExecuteScalarForDealInETFForBarInsert("uspInsertPallet_AddPallet_ETF", param);

            }
            catch (Exception er)
            {

                // Console.WriteLine(er);
            }
            return result;
        }
        public OpenrackDetailResult uspGetOpenRackDetail_AddPallet_ETF(Guid ETFShipmentId)
        {
            List<ShipmentModel.OpenrackDetail_AddPallet> listOpenrackETFDetail = new List<OpenrackDetail_AddPallet>();
            string NewBoxNumber = string.Empty;
            try
            {
                SqlParameter ETFShipId = new SqlParameter("@etfshipmentid", ETFShipmentId);
                SqlParameter newBoxNo = new SqlParameter("@newBoxNumber", SqlDbType.VarChar, 25);
                newBoxNo.Direction = ParameterDirection.Output;
                SqlParameter[] param = { ETFShipId, newBoxNo };
                var result = _dbConn.GetExecuteScalarForOpenrackDetail_PalletAdd("uspGetOpenRackDetail_AddPallet_ETF", param);

                if (result.ContainsKey("DataSet"))
                {
                    var ds = result["DataSet"] as DataSet;
                    if (ds != null && ds.Tables.Count > 0)
                    {
                        var dt = ds.Tables[0];
                        foreach (DataRow dr in dt.Rows)
                        {
                            listOpenrackETFDetail.Add(new OpenrackDetail_AddPallet
                            {
                                RackId = (System.Guid)(dr["rackid"]),
                                RackNo = Convert.ToString(dr["rackno"]),
                                RackMaxCapacity = Convert.ToInt32(dr["RackMaxCapacity"]),
                                BoxCount = Convert.ToInt32(dr["BoxCount"]),
                                ToBeaddedBox = Convert.ToInt32(dr["ToBeAddedBox"])
                            });
                        }
                    }
                }

                if (result.ContainsKey("NewBoxNumber"))
                {
                    NewBoxNumber = result["NewBoxNumber"] as string;
                }

                if (result.ContainsKey("Error"))
                {
                    throw new Exception(result["Error"] as string);
                }
            }
            catch (Exception)
            {
                throw;
            }

            return new OpenrackDetailResult
            {
                ListOpenrackETFDetail = listOpenrackETFDetail,
                NewBoxNumber = NewBoxNumber
            };
        }
        public Dictionary<string, string> uspInsertNewRack_AddRack_ETF(Guid ETFshipmentId, string ClickFrom, Guid RackId, string RackNo, string BinShelfNo, int RackMaxCapacity, int BoxMaxCapacity, int BoxNumber, string ManualBoxNo)
        {
            var result = new Dictionary<string, string>();
            int username = Convert.ToInt16(SessionParam.UserID);
            try
            {

                SqlParameter ETFShiId = new SqlParameter("@etfshipmentid", ETFshipmentId);
                SqlParameter ClckFrom = new SqlParameter("@clickfrom", ClickFrom);
                SqlParameter rckId = new SqlParameter("@rackid", RackId);
                SqlParameter RckNo = new SqlParameter("@rackno", RackNo);
                SqlParameter BShelfno = new SqlParameter("@bin_shelf_no", BinShelfNo);
                SqlParameter RmaxCapacity = new SqlParameter("@rackmaxcapacity", RackMaxCapacity);
                SqlParameter BMaxCapacity = new SqlParameter("@boxmaxcapacity", BoxMaxCapacity);
                SqlParameter ManualBNo = new SqlParameter("@manualBoxNUmber", ManualBoxNo);
                SqlParameter BNO = new SqlParameter("@boxnumber", BoxNumber);
                SqlParameter AddedBy = new SqlParameter("@addedby", username);


                SqlParameter retStatus1 = new SqlParameter("@retStatus", SqlDbType.VarChar, 25);
                retStatus1.Direction = ParameterDirection.Output;
                SqlParameter retMessage1 = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000);
                retMessage1.Direction = ParameterDirection.Output;

                SqlParameter[] param = { ETFShiId, ClckFrom, rckId, RckNo, BShelfno, RmaxCapacity, BMaxCapacity, BNO, ManualBNo, AddedBy, retStatus1, retMessage1 };
                result = _dbConn.GetExecuteScalarForInsertETFDeatail("uspInsertNewRack_AddRack_ETF", param);

            }
            catch (Exception er)
            {

                // Console.WriteLine(er);
            }
            return result;
        }
        public AddRackGridDetails uspGetOpenRackDetail_AddRack_ETF(Guid ETFShipmentId, string ClickFrom)
        {
            List<ShipmentModel.AddRackDetailToGrid> listOpenrackETFDetail = new List<AddRackDetailToGrid>();
            string newBoxNumber = string.Empty;
            string retStatus = "";
            string retMessage = "";
            try
            {
                SqlParameter ETFShipId = new SqlParameter("@ETFShipmentID", ETFShipmentId);
                SqlParameter clikFrom = new SqlParameter("@ClickFrom", ClickFrom);
                SqlParameter newBoxNo = new SqlParameter("@newBoxNumber", SqlDbType.VarChar, 25);
                newBoxNo.Direction = ParameterDirection.Output;

                SqlParameter retStatus1 = new SqlParameter("@retStatus", SqlDbType.VarChar, 25);
                retStatus1.Direction = ParameterDirection.Output;
                SqlParameter retMessage1 = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000);
                retMessage1.Direction = ParameterDirection.Output;

                SqlParameter[] param = { ETFShipId, clikFrom, newBoxNo, retStatus1, retMessage1 };
                var result = _dbConn.GetExecuteScalarForOpenrackDetail_RackAdd("uspGetOpenRackDetail_AddRack_ETF", param);

                if (result.ContainsKey("DataSet"))
                {
                    var ds = result["DataSet"] as DataSet;
                    if (ds != null && ds.Tables.Count > 0)
                    {
                        var dt = ds.Tables[0];
                        foreach (DataRow dr in dt.Rows)
                        {
                            listOpenrackETFDetail.Add(new AddRackDetailToGrid
                            {
                                RackId = (System.Guid)(dr["rackid"]),
                                RackNo = Convert.ToString(dr["rackno"]),
                                RackMaxCapacity = Convert.ToInt32(dr["RackMaxCapacity"]),
                                BoxCount = Convert.ToInt32(dr["BoxCount"]),
                                ToBeaddedBox = Convert.ToInt32(dr["ToBeAddedBox"])
                            });
                        }
                    }
                }

                if (result.ContainsKey("newBoxNumber"))
                {
                    newBoxNumber = result["newBoxNumber"] as string;
                }

                if (result.ContainsKey("Error"))
                {
                    throw new Exception(result["Error"] as string);
                }
                if (result.ContainsKey("retStatus"))
                {
                    retStatus = result["retStatus"] as string;
                }
                if (result.ContainsKey("retMessage"))
                {
                    retMessage = result["retMessage"] as string;
                }
            }
            catch (Exception)
            {
                throw;
            }

            return new AddRackGridDetails
            {
                ListOpenrackETFDetail = listOpenrackETFDetail,
                NewBoxNumber = newBoxNumber,
                RetStatus = retStatus,
                RetMessage = retMessage
            };
        }
        public List<PalletBoxDetails> GetPalletGridDetails(RackPalletShipIdParameter obj)
        {
            List<PalletBoxDetails> PalletGridData = new List<PalletBoxDetails>();
            try
            {

                SqlParameter[] param = {
                    new SqlParameter("@etfshipmentid", obj.ETFShipId),
                };

                ds = _dbConn.GetStoreProcedureResult_Dataset("uspShipmentRackBoxDetail_ETF", param);
                dt = ds.Tables[1];
                foreach (DataRow dr in dt.Rows)
                {
                    PalletGridData.Add(new PalletBoxDetails
                    {

                        rackNo = Convert.ToString(dr["rackno"]),
                        BoxNo = Convert.ToString(dr["boxnumber"]),
                        BoxStatus = Convert.ToString(dr["BoxStatus"]),
                        NoOfBars = Convert.ToInt32(dr["noofbars"]),
                        RemainingBars = Convert.ToInt32(dr["Remaining Bars"]),
                        Weight = Convert.ToDecimal(dr["weight"]),
                        BoxAddedOn = DateTime.ParseExact(dr["boxAddedon"].ToString(), "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture)
                        //BoxAddedOn = Convert.ToDateTime(dr["boxAddedon"])

                    });
                }
            }
            catch (Exception ex)
            {
            }
            return PalletGridData;
        }
        public List<RackBoxDetails> GetRackGridDetails(RackPalletShipIdParameter obj)
        {
            List<RackBoxDetails> RackGridData = new List<RackBoxDetails>();
            try
            {

                SqlParameter[] param = {
                    new SqlParameter("@etfshipmentid", obj.ETFShipId),
                };

                ds = _dbConn.GetStoreProcedureResult_Dataset("uspShipmentRackBoxDetail_ETF", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    RackGridData.Add(new RackBoxDetails
                    {

                        rackNo = Convert.ToString(dr["rackno"]),
                        RackStatus = Convert.ToString(dr["RackStatus"]),
                        NoOfPallets = Convert.ToInt32(dr["noofpallet"]),
                        NoOfBars = Convert.ToInt32(dr["noofbars"]),
                        RemainingPallet = Convert.ToInt32(dr["Remaining Pallet"]),
                        Weight = Convert.ToDecimal(dr["weight"]),
                        RackAddedOn = DateTime.ParseExact(dr["rackAddedon"].ToString(), "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture)
                        //RackAddedOn = Convert.ToDateTime(dr["rackAddedon"])                     

                    });
                }
            }
            catch (Exception ex)
            {
            }
            return RackGridData;
        }
        public Dictionary<string, string> uspCheckPalletAvailabilityStatus_ETF(Guid ETFShipmentId)
        {
            var result = new Dictionary<string, string>();
            try
            {

                SqlParameter EtfshiId = new SqlParameter("@etfshipmentid", ETFShipmentId);

                SqlParameter isRackVisible = new SqlParameter("@isRackVisible", SqlDbType.VarChar, 25);
                isRackVisible.Direction = ParameterDirection.Output;
                SqlParameter isPalletVisible = new SqlParameter("@isPalletVisible", SqlDbType.VarChar, 1000);
                isPalletVisible.Direction = ParameterDirection.Output;

                SqlParameter[] param = { EtfshiId, isRackVisible, isPalletVisible };
                result = _dbConn.GetExecuteScalarForRackAvaialability("uspCheckRackAvailablityStatus_AddPalletRack_ETF", param);


            }
            catch (Exception ex)
            {

                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
            }
            return result;
        }
        public ETFValidationResponse ValidateBarDealInETF(string add_Edit, Guid dealInId, Guid ETFShipmentId, DataTable dt)
        {
            List<ETFBarDealInValidationResult> results = new List<ETFBarDealInValidationResult>();
            ETFValidationResponse response = new ETFValidationResponse();
            try
            {
                SqlParameter ExcelUpload = new SqlParameter("@udt_ExcelUploadBarDealIn_ETF", dt);
                ExcelUpload.SqlDbType = SqlDbType.Structured;
                ExcelUpload.TypeName = "[dbo].[udt_ExcelUploadBarDealIn_ETF]";

                SqlParameter retStatus1 = new SqlParameter("@retStatus", SqlDbType.VarChar, 25);
                retStatus1.Direction = ParameterDirection.Output;
                SqlParameter retMessage1 = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000);
                retMessage1.Direction = ParameterDirection.Output;
                SqlParameter isProblematic1 = new SqlParameter("@isProlematic", SqlDbType.Int);
                isProblematic1.Direction = ParameterDirection.Output;
                SqlParameter problematicDispMessage1 = new SqlParameter("@problematicDispMessage", SqlDbType.VarChar, 1000);
                problematicDispMessage1.Direction = ParameterDirection.Output;

                SqlParameter[] param = {
                  new SqlParameter("@add_edit",add_Edit),
                  new SqlParameter("@dealinid",dealInId),
                  new SqlParameter("@ETFShipmentID", ETFShipmentId),
                  ExcelUpload,
                     isProblematic1,
                     problematicDispMessage1,
                   retStatus1,
                   retMessage1

                };

                Console.WriteLine($"Calling SP with ETFShipmentID: {ETFShipmentId}");
                Console.WriteLine($"Excel data row count: {dt.Rows.Count}");

                var result = _dbConn.GetExecuteScalarForExcelUpload("UspValidateUploadBarDealIn_ETF", param);
                var ds = result.Item1; // DataSet
                var statusMessages = result.Item2; // Dictionary<string, string>

                if (ds != null)
                {
                    Console.WriteLine($"DataSet returned. Table count: {ds.Tables.Count}");
                    if (ds.Tables.Count > 0)
                    {
                        Console.WriteLine($"First table row count: {ds.Tables[0].Rows.Count}");
                        if (ds.Tables[0].Rows.Count == 0)
                        {
                            Console.WriteLine("No rows returned from stored procedure.");
                        }
                        else
                        {
                            foreach (DataRow row in ds.Tables[0].Rows)
                            {
                                try
                                {
                                    results.Add(new ETFBarDealInValidationResult
                                    {
                                        SrNo = row["srno"].ToString(),
                                        ETFPackingListID = row["ETFPackingListID"].ToString(),
                                        rackid = row["rackid"].ToString(),
                                        RACKNO = row["rackno"].ToString(),
                                        BoxNumber = row["BoxNumber"].ToString(),
                                        PalletId = row["palletid"].ToString(),
                                        barno = row["barno"].ToString(),
                                        weight = Convert.ToString(row["weightinkg"]),
                                        purity = row["purity"].ToString(),
                                        brandname = row["brand"].ToString(),
                                        mawbno = row["mawbno"].ToString(),
                                        invoiceno = row["invoiceno"].ToString(),
                                        AddEdit = row["Add_Edit"].ToString(),
                                        isProblematic = row["isProblematic"].ToString(),
                                        Message = row["Message"].ToString(),
                                        GroupNo = row["groupno"].ToString()
                                    });
                                }
                                catch (Exception rowEx)
                                {
                                    Console.WriteLine($"Error processing row: {rowEx.Message}");
                                    Console.WriteLine($"Row data: {string.Join(", ", row.ItemArray)}");
                                }
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("DataSet contains no tables.");
                    }
                }
                else
                {
                    Console.WriteLine("Null DataSet returned from stored procedure.");
                }
                response.Results = results;
                response.ReturnStatus = statusMessages["ReturnStatus"];
                response.ReturnMessage = statusMessages["Retmessage"];
                response.IsProlematic = statusMessages["IsProlematic"];
                response.ProblematicDispMessage = statusMessages["ProblematicDispMessage"];
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in ValidateBarDealInETF: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
            }

            return response;
        }
        public List<ShipmentModel.TblMutualFund> GetMutualFundList()
        {
            List<ShipmentModel.TblMutualFund> listMutualFund = new List<TblMutualFund>();
            try
            {
                ds = _dbConn.GetStoreProcedureScalarResult("uspGetMutualFund_ETF", null);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listMutualFund.Add(new ShipmentModel.TblMutualFund
                    {
                        guid = (System.Guid)(dr["guid"]),
                        MutualFund_Code = Convert.ToString(dr["guid"]),
                        MutualFund_Name = Convert.ToString(dr["MutualFund_Name"])
                    });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return listMutualFund;
        }
        public List<PalletBoxModel> ETFPalletBoxDetails(Guid MutualFund, int branchId)
        {

            List<ShipmentModel.PalletBoxModel> listPalletBoxETFDetail = new List<PalletBoxModel>();

            try
            {
                SqlParameter MF = new SqlParameter("@mutualfundid", MutualFund);
                SqlParameter brid = new SqlParameter("@branchid", branchId);

                SqlParameter[] param = { MF, brid };

                var ds = _dbConn.GetStoreProcedureScalarResult("uspGetGenerateQrCodeByPallet_ETF", param);
                if (ds != null)
                {
                    var dt = ds.Tables[0];
                    foreach (DataRow dr in dt.Rows)
                    {
                        listPalletBoxETFDetail.Add(new PalletBoxModel
                        {
                            ETFShipmentID = (System.Guid)(dr["ETFShipmentID"]),
                            rackid = (System.Guid)(dr["rackid"]),
                            palletid = (System.Guid)(dr["palletid"]),
                            RackNo = dr["binno"] != DBNull.Value ? Convert.ToString(dr["binno"]) : string.Empty,
                            palletno = dr["palletno"] != DBNull.Value ? Convert.ToString(dr["palletno"]) : string.Empty,
                            noofbars = Convert.ToInt32(dr["noofbars"]),
                            weight = Convert.ToDecimal(dr["weight"]),
                            MF = Convert.ToString(dr["ShortCodeForQRCode_MF"]),
                            Custodian = Convert.ToString(dr["ShortCodeForQRCode_CUST"])

                        });
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }

            return listPalletBoxETFDetail;
        }
        public List<RackModelcs> ETFRackDetails(Guid MutualFund, int branchId)
        {

            List<ShipmentModel.RackModelcs> listRackETFDetail = new List<RackModelcs>();

            try
            {
                SqlParameter MF = new SqlParameter("@mutualfundid", MutualFund);
                SqlParameter brid = new SqlParameter("@branchid", branchId);

                SqlParameter[] param = { MF, brid };

                var ds = _dbConn.GetStoreProcedureScalarResult("uspGetGenerateQrCodeByRack_ETF", param);
                if (ds != null)
                {
                    var dt = ds.Tables[0];
                    foreach (DataRow dr in dt.Rows)
                    {
                        listRackETFDetail.Add(new RackModelcs
                        {
                            ETFShipmentID = (System.Guid)(dr["ETFShipmentID"]),
                            rackid = (System.Guid)(dr["rackid"]),
                            binno = dr["binno"] != DBNull.Value ? Convert.ToString(dr["binno"]) : string.Empty,
                            noofpallet = Convert.ToInt32(dr["noofpallet"]),
                            noofbars = Convert.ToInt32(dr["noofbars"]),
                            weight = Convert.ToDecimal(dr["weight"]),
                            MF = Convert.ToString(dr["ShortCodeForQRCode_MF"]),
                            Custodian = Convert.ToString(dr["ShortCodeForQRCode_CUST"])

                        });
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }

            return listRackETFDetail;
        }
        public List<ShipmentDealOutModel> GetDealInDetailsETF(ShipmentDealOutModel obj)
        {
            int username = Convert.ToInt16(SessionParam.UserID);
            List<ShipmentDealOutModel> lastGridData = new List<ShipmentDealOutModel>();
            if (obj.Authorizepartyname == null)
            {
                obj.Authorizepartyname = "00000000-0000-0000-0000-000000000000";
            }

            try
            {

                SqlParameter[] param = {
                    new SqlParameter("@custodianid", obj.Custodian),
                    new SqlParameter("@mutualfunid", obj.Mutualfund),
                    new SqlParameter("@authorizePartyID", obj.Authrizeparty),
                    new SqlParameter("@commodityID", obj.commodity),
                    new SqlParameter("@branchid", obj.branch),
                    new SqlParameter("@userid",username),
                    new SqlParameter("@statusid",obj.statusid),
                    new SqlParameter("@fromDate",obj.FromDate),
                    new SqlParameter("@toDate",obj.Todate),
                    new SqlParameter("@action",obj.action)
                };
                ds = _dbConn.GetStoreProcedureResult_Dataset("uspGetDealOutDetail_MainListing_ETF", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    lastGridData.Add(new ShipmentDealOutModel
                    {
                        DealId = (System.Guid)(dr["dealOutID"]),
                        shipmentdealoutid = Convert.ToString(dr["ETFShipmentID"]),
                        Mutualfundname = Convert.ToString(dr["MutualFund_Name"]),
                        branch = Convert.ToString(dr["branchname"]),
                        commodityname = Convert.ToString(dr["Commodity"]),
                        Authorizepartyname = Convert.ToString(dr["AuthorizePartyName"]),
                        RemainingQty = Convert.ToInt32(dr["qty"]),
                        RemainingWeight = Convert.ToDecimal(dr["weight"]),
                        DealDate = Convert.ToString(dr["dealoutdate"]),
                        RefNo = Convert.ToString(dr["referenceno"]),
                        statusid = Convert.ToString(dr["statusname"]),
                        CustodianName = Convert.ToString(dr["Custodian_Name"]),

                    });
                }
            }
            catch (Exception ex)
            {
            }
            return lastGridData;
        }
        public List<ShipmentModel.TblCustodian> GetCustodianList()
        {
            List<ShipmentModel.TblCustodian> listCustodian = new List<TblCustodian>();
            try
            {

                ds = _dbConn.GetStoreProcedureScalarResult("uspGetCustodian_ETF", null);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listCustodian.Add(new ShipmentModel.TblCustodian
                    {
                        guid = (System.Guid)(dr["guid"]),
                        Custodian_Code = Convert.ToString(dr["Custodian_Code"]),
                        Custodian_Name = Convert.ToString(dr["Custodian_Name"])
                    });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return listCustodian;

        }
        public Dictionary<string, string> DealOutCancel(string shipmentdealoutid, string dealoutID, string qty, string weight, int approvedby)
        {
            var result = new Dictionary<string, string>();

            try
            {

                SqlParameter etfshipmentid = new SqlParameter("@etfshipmentid", shipmentdealoutid);
                SqlParameter dealoutId = new SqlParameter("@dealoutid", dealoutID);
                SqlParameter Quantity = new SqlParameter("@statusid", "15");
                SqlParameter Click = new SqlParameter("@clickButton", "LISTING CANCELL BUTTON");
                SqlParameter Approved = new SqlParameter("@cancelledby", approvedby);

                SqlParameter retStatus = new SqlParameter("@retStatus", SqlDbType.VarChar, 25);
                retStatus.Direction = ParameterDirection.Output;
                SqlParameter retMessage = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000);
                retMessage.Direction = ParameterDirection.Output;



                SqlParameter[] param = { etfshipmentid, dealoutId, Quantity, Click, Approved, retStatus, retMessage };

                result = _dbConn.GetExecuteScalarForETF("uspCancellDealoutRequest_ETF", param);


            }
            catch (Exception ex)
            {

            }
            return result;
        }
        public Dictionary<string, string> DealOutapproved(string shipmentdealoutid, string dealoutID, string qty, string weight, int approvedby)
        {
            var result = new Dictionary<string, string>();

            try
            {

                SqlParameter etfshipmentid = new SqlParameter("@etfshipmentid", shipmentdealoutid);
                SqlParameter dealoutId = new SqlParameter("@dealoutID", dealoutID);
                SqlParameter Quantity = new SqlParameter("@qty", qty);
                SqlParameter Weight = new SqlParameter("@weight", weight);
                SqlParameter Click = new SqlParameter("@clickButton", "LISTING APPROVE BUTTON");
                SqlParameter Approved = new SqlParameter("@approvedby", approvedby);

                SqlParameter retStatus = new SqlParameter("@retStatus", SqlDbType.VarChar, 25);
                retStatus.Direction = ParameterDirection.Output;
                SqlParameter retMessage = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000);
                retMessage.Direction = ParameterDirection.Output;



                SqlParameter[] param = { etfshipmentid, dealoutId, Quantity, Weight, Click, Approved, retStatus, retMessage };

                result = _dbConn.GetExecuteScalarForETF("uspApproveDealOut_ETF", param);


            }
            catch (Exception ex)
            {

            }
            return result;
        }
        public Dictionary<string, string> uspDeleteDealOutDoc_ETF(long documentid)
        {
            var result = new Dictionary<string, string>();

            SqlParameter retStatus1 = new SqlParameter("@retStatus", SqlDbType.VarChar, 25);
            retStatus1.Direction = ParameterDirection.Output;
            SqlParameter retMessage1 = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000);
            retMessage1.Direction = ParameterDirection.Output;
            try
            {
                SqlParameter[] para ={

                   new SqlParameter("@documentid",documentid),
                      retStatus1,
                      retMessage1
            };


                result = _dbConn.GetExecuteScalarForInsertETFDeatail("uspDeleteDealOutDoc_ETF", para);

                return result;
            }
            catch (Exception)
            {
                throw;
            }

        }
        public DataSet getShipmentDetailForEDITDealOut(string shipmentId)
        {
            List<Pakcingviewmodel> pckList = new List<Pakcingviewmodel>();
            SqlParameter sparam = new SqlParameter("@dealoutid", shipmentId);
            SqlParameter[] param = { sparam };

            var ds = _dbConn.GetStoreProcedureScalarResult("uspGetDealOutDetailOpenDeatil_ETF", param);
            var hwabdt = ds.Tables[1];
            hwabdt.Columns.Add("action", typeof(System.String));
            hwabdt.Columns["action"].Expression = "'UPDATE'";
            var dt = ds.Tables[2];
            dt.Columns.Add("dbStatus", typeof(System.String));
            dt.Columns["dbStatus"].Expression = "'inserted'";
            dt.Columns.Add("action", typeof(System.String));
            dt.Columns["action"].Expression = "'UPDATE'";
            return ds;
        }
        public List<ShipmentDealPackinglistModel> GetShipmentDealOutPackinglist(string shipmentId, string Quantity, string dealoutid, string AddEdit)
        {
            if (AddEdit == "ADD")
            {
                dealoutid = "00000000-0000-0000-0000-000000000000";
            }
            List<ShipmentDealPackinglistModel> PackingList = new List<ShipmentDealPackinglistModel>();
            SqlParameter etfshipmentid = new SqlParameter("@etfshipmentid", shipmentId);
            SqlParameter qty = new SqlParameter("@qty", Quantity);
            SqlParameter dealout = new SqlParameter("@dealoutid", dealoutid);
            SqlParameter ADDEDIT = new SqlParameter("@add_edit", AddEdit);
            SqlParameter[] param = { etfshipmentid, qty, dealout, ADDEDIT };
            try
            {
                var ds = _dbConn.GetStoreProcedureScalarResult("uspGetFIFOBarListDealOut_ETF", param);
                if (ds != null)
                {
                    dt = ds.Tables[0];
                    foreach (DataRow dr in dt.Rows)
                    {
                        PackingList.Add(new ShipmentDealPackinglistModel
                        {
                            RackGuid = (System.Guid)(dr["rackid"].ToString() == "00000000-0000-0000-0000-000000000000" ? default(Guid) : dr["rackid"]),
                            PalletGuid = (System.Guid)(dr["palletid"].ToString() == "00000000-0000-0000-0000-000000000000" ? default(Guid) : dr["palletid"]),
                            RackName = Convert.ToString(dr["Rackno"]),
                            PalletName = Convert.ToString(dr["boxnumber"]),
                            BarNo = Convert.ToString(dr["barno"]),
                            Brand = Convert.ToString(dr["brandname"]),
                            Mawbno = Convert.ToString(dr["mawbno"]),
                            Invoiceno = Convert.ToString(dr["invoiceno"]),
                            Packinglist_Guid = (System.Guid)(dr["ETFPackingListID"].ToString() == "00000000-0000-0000-0000-000000000000" ? default(Guid) : dr["ETFPackingListID"])
                        });
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return PackingList;
        }
        public Dictionary<string, string> Update_SaveDarftShipmentDealOut(string shipmentdealoutid, Guid commodity, Guid Custodian, Guid SubCommodity, string DealDate, string branch, string Dealqty, string Deatweight, string Dealrefno, string remarks, string statusid, string clickButton, Guid Authrizeparty, string VTRefNo)
        {
            var result = new Dictionary<string, string>();
            int username = Convert.ToInt16(SessionParam.UserID);
            string country_guid = Convert.ToString(SessionParam.country_guid);
            Guid ShipmentidDealout_Guid_Edit;
            try
            {
                if (!string.IsNullOrEmpty(shipmentdealoutid))
                {
                    ShipmentidDealout_Guid_Edit = new Guid(shipmentdealoutid);
                }
                else
                {
                    ShipmentidDealout_Guid_Edit = new Guid("00000000-0000-0000-0000-000000000000");
                }


                SqlParameter ShipmentidDealGuidEdit = new SqlParameter("@dealoutID_edit", ShipmentidDealout_Guid_Edit);
                SqlParameter ShipmentidETFID = new SqlParameter("@etfshipmentid", SubCommodity);
                SqlParameter DealoutDate = new SqlParameter("@dealoutdate", DealDate);
                SqlParameter Referanceno = new SqlParameter("@referenceno", Dealrefno);
                SqlParameter DealQty = new SqlParameter("@qty", Dealqty);
                SqlParameter DealWeight = new SqlParameter("@weight", Deatweight);
                SqlParameter Dealstatus = new SqlParameter("@statusid", statusid);
                SqlParameter Button = new SqlParameter("@clickButton", clickButton);
                SqlParameter User = new SqlParameter("@addedby", username);
                SqlParameter Authorizeparty = new SqlParameter("@Customer_Group_Guid", Authrizeparty);
                SqlParameter Remarks = new SqlParameter("@Remarks", remarks);
                SqlParameter VTRefNo1 = new SqlParameter("@VTInRefNo", VTRefNo);
                SqlParameter DealoutId = new SqlParameter("@dealoutid", SqlDbType.UniqueIdentifier);
                DealoutId.Direction = ParameterDirection.Output;
                SqlParameter oup = new SqlParameter("@retStatus", SqlDbType.VarChar, 25);
                oup.Direction = ParameterDirection.Output;
                SqlParameter oup1 = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000);
                oup1.Direction = ParameterDirection.Output;

                SqlParameter[] param = { ShipmentidDealGuidEdit, ShipmentidETFID, DealoutDate, Referanceno, DealQty, DealWeight, Dealstatus, Button, User, Authorizeparty, Remarks, VTRefNo1, DealoutId, oup, oup1 };

                result = _dbConn.GetExecuteScalarForETF("uspInsertDealOut_CommonButton_ETF", param);

                return result;

            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public Dictionary<string, string> Insert_SaveDarftShipmentDealOut(string shipmentdealoutid, Guid commodity, Guid Custodian, Guid SubCommodity, string DealDate, string branch, string Dealqty, string Deatweight, string Dealrefno, string remarks, string statusid, string clickButton, Guid Authrizeparty, string VTRefNo)
        {
            var result = new Dictionary<string, string>();
            int username = Convert.ToInt16(SessionParam.UserID);
            string country_guid = Convert.ToString(SessionParam.country_guid);
            Guid ShipmentidDealout_Guid_Edit;
            try
            {
                if (!string.IsNullOrEmpty(shipmentdealoutid))
                {
                    ShipmentidDealout_Guid_Edit = new Guid(shipmentdealoutid);
                }
                else
                {
                    ShipmentidDealout_Guid_Edit = new Guid("00000000-0000-0000-0000-000000000000");
                }


                SqlParameter ShipmentidDealGuidEdit = new SqlParameter("@dealoutID_edit", ShipmentidDealout_Guid_Edit);
                SqlParameter ShipmentidETFID = new SqlParameter("@etfshipmentid", SubCommodity);
                SqlParameter DealoutDate = new SqlParameter("@dealoutdate", DealDate);
                SqlParameter Referanceno = new SqlParameter("@referenceno", Dealrefno);
                SqlParameter DealQty = new SqlParameter("@qty", Dealqty);
                SqlParameter DealWeight = new SqlParameter("@weight", Deatweight);
                SqlParameter Dealstatus = new SqlParameter("@statusid", statusid);
                SqlParameter Button = new SqlParameter("@clickButton", clickButton);
                SqlParameter User = new SqlParameter("@addedby", username);
                SqlParameter Authorizeparty = new SqlParameter("@Customer_Group_Guid", Authrizeparty);
                SqlParameter Remarks = new SqlParameter("@Remarks", remarks);
                SqlParameter VTRefNo1 = new SqlParameter("@VTInRefNo", VTRefNo);
                SqlParameter DealoutId = new SqlParameter("@dealoutid", SqlDbType.UniqueIdentifier);
                DealoutId.Direction = ParameterDirection.Output;
                SqlParameter oup = new SqlParameter("@retStatus", SqlDbType.VarChar, 25);
                oup.Direction = ParameterDirection.Output;
                SqlParameter oup1 = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000);
                oup1.Direction = ParameterDirection.Output;

                SqlParameter[] param = { ShipmentidDealGuidEdit, ShipmentidETFID, DealoutDate, Referanceno, DealQty, DealWeight, Dealstatus, Button, User, Authorizeparty, Remarks, VTRefNo1, DealoutId, oup, oup1 };

                result = _dbConn.GetExecuteScalarForETF("uspInsertDealOut_CommonButton_ETF", param);

                return result;

            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public List<DealOut_PackingList> ValidateBar_DealOut_ETF(Guid ETFShipmentId, DataTable dt)
        {
            List<DealOut_PackingList> results = new List<DealOut_PackingList>();
            try
            {
                SqlParameter ExcelUpload = new SqlParameter("@PackingList", dt);
                ExcelUpload.SqlDbType = SqlDbType.Structured;
                ExcelUpload.TypeName = "[dbo].[udtTblDealoutPackingList]";

                SqlParameter retStatus1 = new SqlParameter("@retStatus", SqlDbType.VarChar, 25);
                retStatus1.Direction = ParameterDirection.Output;
                SqlParameter retMessage1 = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000);
                retMessage1.Direction = ParameterDirection.Output;

                SqlParameter[] param = {
                  new SqlParameter("@ETFShipmentID", ETFShipmentId),
                  ExcelUpload,
                   retStatus1,
                   retMessage1
            };

                Console.WriteLine($"Calling SP with ETFShipmentID: {ETFShipmentId}");
                Console.WriteLine($"Excel data row count: {dt.Rows.Count}");

                var result = _dbConn.GetExecuteScalarForExcelUploadDO("usp_getpackinglistfordealout_ETF", param);
                var ds = result.Item1; // DataSet
                var statusMessages = result.Item2; // Dictionary<string, string>

                if (ds != null)
                {
                    Console.WriteLine($"DataSet returned. Table count: {ds.Tables.Count}");
                    if (ds.Tables.Count > 0)
                    {
                        Console.WriteLine($"First table row count: {ds.Tables[0].Rows.Count}");
                        if (ds.Tables[0].Rows.Count == 0)
                        {
                            Console.WriteLine("No rows returned from stored procedure.");
                        }
                        else
                        {
                            foreach (DataRow row in ds.Tables[0].Rows)
                            {
                                try
                                {
                                    results.Add(new DealOut_PackingList
                                    {
                                        ETFShipmentID = row["ETFShipmentID"].ToString(),
                                        rackid = row["rackid"].ToString(),
                                        PalletId = row["palletid"].ToString(),
                                        ETFPackingListID = row["ETFPackingListID"].ToString(),
                                        brandname = row["brandname"].ToString(),
                                        mawbno = row["mawbno"].ToString(),
                                        invoiceno = row["invoiceno"].ToString(),
                                        barno = row["Barno"].ToString(),
                                        Rackno = row["Rackno"].ToString(),
                                        boxnumber = row["boxnumber"].ToString(),
                                        isProblematic = Convert.ToBoolean(row["isProblematic"]),
                                        Problem = row["Problem"]?.ToString(),
                                        weight = Convert.ToDecimal(row["weight"])

                                    });
                                }
                                catch (Exception rowEx)
                                {
                                    Console.WriteLine($"Error processing row: {rowEx.Message}");
                                    Console.WriteLine($"Row data: {string.Join(", ", row.ItemArray)}");
                                }
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("DataSet contains no tables.");
                    }
                }
                else
                {
                    Console.WriteLine("Null DataSet returned from stored procedure.");
                }

                // You can use statusMessages here if needed
                Console.WriteLine($"Return Status: {statusMessages["ReturnStatus"]}");
                Console.WriteLine($"Return Message: {statusMessages["Retmessage"]}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in ValidateBarDealInETF: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
            }

            return results;
        }
        public Dictionary<string, string> insertPackingListDealoutData(DataTable dt, string Etfshipmentid, string shipmentid, int username, string rdoPackingListUpld)
        {
            var result = new Dictionary<string, string>();
            try
            {
                SqlParameter pTableValue = new SqlParameter("@udt_PackingListId_DealOut_ETF", dt);
                pTableValue.SqlDbType = SqlDbType.Structured;
                pTableValue.TypeName = "[dbo].[udt_PackingListId_DealOut_ETF]";
                SqlParameter Etfshipmentid1 = new SqlParameter("@etfshipmentid", Etfshipmentid);
                SqlParameter rdoPLUpload = new SqlParameter("@Packinglistupload", rdoPackingListUpld);
                SqlParameter shipmentiddealout = new SqlParameter("@dealoutid", shipmentid);
                SqlParameter userName = new SqlParameter("@uplaodedby", username);

                SqlParameter retStatus = new SqlParameter("@retStatus", SqlDbType.VarChar, 25);
                retStatus.Direction = ParameterDirection.Output;
                SqlParameter retMessage = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000);
                retMessage.Direction = ParameterDirection.Output;

                SqlParameter[] param = { pTableValue, Etfshipmentid1, shipmentiddealout, userName, rdoPLUpload, retStatus, retMessage };

                result = _dbConn.GetExecuteScalarForUDTETF("uspInsertPackingList_DealOut_ETF", param);
                return result;
            }
            catch (Exception)
            {
                throw;
            }

        }
        public Dictionary<string, string> UploadDealDocsDealOut(string shipmentdealoutId, string path, string documentname, string FileName, int addedby)
        {
            var result = new Dictionary<string, string>();
            int username = Convert.ToInt16(SessionParam.UserID);

            try
            {
                SqlParameter dealoutid = new SqlParameter("@dealoutid", shipmentdealoutId);
                SqlParameter documentname1 = new SqlParameter("@documentname", "Consolidated");
                SqlParameter path1 = new SqlParameter("@path", path);
                SqlParameter filename = new SqlParameter("@filename", FileName);
                SqlParameter uploadedby = new SqlParameter("@uploadedby", addedby);


                SqlParameter retStatus = new SqlParameter("@retStatus", SqlDbType.VarChar, 25);
                retStatus.Direction = ParameterDirection.Output;
                SqlParameter retMessage = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000);
                retMessage.Direction = ParameterDirection.Output;
                SqlParameter documentid = new SqlParameter("@documentid", SqlDbType.BigInt, 1000);
                documentid.Direction = ParameterDirection.Output;

                SqlParameter[] param = { dealoutid, documentname1, path1, filename, uploadedby, retStatus, retMessage, documentid };

                result = _dbConn.GetExecuteScalarForInsertETFDocument("uspUploadDealOutDocument_ETF", param);

                return result;
            }
            catch (Exception)
            {
                throw;
            }

        }
        public List<ShipmentModel.TblMutualFund> GetMutualFundList_Dealout(string branchId, Guid custodianId, Guid commodityId)
        {
            List<ShipmentModel.TblMutualFund> listMutualFund = new List<TblMutualFund>();
            try
            {
                SqlParameter[] param = {
                                                new SqlParameter("@branchid", branchId) ,
                                                new SqlParameter("@custodianId", custodianId),
                                                new SqlParameter("@commodityId", commodityId)
                                           };

                ds = _dbConn.GetStoreProcedureScalarResult("uspGetMutualFundDetail_DealOut_ETF", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listMutualFund.Add(new ShipmentModel.TblMutualFund
                    {
                        MutualFund_Code = Convert.ToString(dr["MutualFund_Guid"]),
                        MutualFund_Name = Convert.ToString(dr["MutualFundName"]),
                        etfavailableweight = Convert.ToString(dr["ETF_available_weight"]),
                        etfavailableqty = Convert.ToString(dr["ETF_available_qty"])
                    });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return listMutualFund;
        }

        public DataSet uspGetCustomerGroupMaster_DOM(string CustomerName)
        {

            List<Customer_ViewModel> listcustomer = new List<Customer_ViewModel>();

            try
            {
                SqlParameter customername = new SqlParameter("@CustomerName", CustomerName);

                SqlParameter[] param = { customername };

                ds = _dbConn.GetStoreProcedureScalarResult("uspGetCustomerGroupMaster_DOM", param);
                dt = ds.Tables[0];
            }
            catch (Exception ex)
            {

            }
            return ds;

        }
        public List<ShipmentModel.TblSubCommodity> GetSub_CommodityList(int branchid, string custodianId, string MumutualfundId, string commodityGroup_Guid)
        {
            List<ShipmentModel.TblSubCommodity> listSubCommodity = new List<TblSubCommodity>();
            try
            {
                SqlParameter branchid1 = new SqlParameter("@branchid", branchid);
                SqlParameter custodianId1 = new SqlParameter("@custodianId", custodianId);
                SqlParameter MumutualfundId1 = new SqlParameter("@mutualfundId", MumutualfundId);
                SqlParameter commodityGroup_Guid1 = new SqlParameter("@commodityGroup_Guid", commodityGroup_Guid);

                SqlParameter[] param = { branchid1, custodianId1, MumutualfundId1, commodityGroup_Guid1 };

                ds = _dbConn.GetStoreProcedureScalarResult("uspGetSubCommodityGroup_ETF", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listSubCommodity.Add(new ShipmentModel.TblSubCommodity
                    {
                        ETFShipmentID = (System.Guid)(dr["ETFShipmentID"]),
                        SubCommodity = Convert.ToString(dr["SubCommodity"]),
                        GroupNo = Convert.ToString(dr["MaxGroupNo"]),
                        palletNo = Convert.ToString(dr["PalletNo"]),
                        AvailableCapacity = Convert.ToInt32(dr["AvailableCapacity"]),
                        etfavailableweight = Convert.ToString(dr["ETF_available_weight"]),
                        etfavailableqty = Convert.ToString(dr["ETF_available_qty"])
                    });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return listSubCommodity;
        }
        public List<ShipmentModel.OpenBoxdetail> uspGetOpenBoxDetail_ETF(string ETFShipmentID)
        {
            List<ShipmentModel.OpenBoxdetail> OpenBoxdetail = new List<OpenBoxdetail>();

            try
            {
                SqlParameter ETFShipmentID1 = new SqlParameter("@etfshipmentid", ETFShipmentID);
                SqlParameter[] param = { ETFShipmentID1 };

                ds = _dbConn.GetStoreProcedureScalarResult("uspGetOpenBoxDetail_ETF", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    OpenBoxdetail.Add(new ShipmentModel.OpenBoxdetail
                    {
                        BoxNumber = Convert.ToString(dr["BoxNumber"]),
                        AvailableQty = Convert.ToInt32(dr["AvailableQty"]),
                        Palletno = Convert.ToString(dr["palletno"])
                    });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return OpenBoxdetail;
        }
        public List<ShipmentModel.RejectReason> uspGetReasonForDeletedDealIn_ETF()
        {
            List<ShipmentModel.RejectReason> listReasons = new List<RejectReason>();
            try
            {
                ds = _dbConn.GetStoreProcedureScalarResult("uspGetReasonForDeletedDealIn_ETF", null);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listReasons.Add(new ShipmentModel.RejectReason
                    {
                        reasonid = Convert.ToInt32(dr["reasonid"]),
                        reason = Convert.ToString(dr["reason"])
                    });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return listReasons;
        }
        public Dictionary<string, string> uspdeletedealin_etf(Guid DealId, int Reason, string Reamrks)
        {
            var result = new Dictionary<string, string>();

            int deletedBy = Convert.ToInt16(SessionParam.UserID);

            SqlParameter retStatus1 = new SqlParameter("@retStatus", SqlDbType.VarChar, 25);
            retStatus1.Direction = ParameterDirection.Output;
            SqlParameter retMessage1 = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000);
            retMessage1.Direction = ParameterDirection.Output;
            try
            {
                SqlParameter[] para ={

                   new SqlParameter("@dealinid",DealId),
                   new SqlParameter("@deletedby",deletedBy),
                   new SqlParameter("@delete_reject_reason",Reason),
                   new SqlParameter("@delete_reject_remarks",Reamrks),
                      retStatus1,
                      retMessage1
               };


                result = _dbConn.GetExecuteScalarForInsertETFDeatail("uspdeletedealin_etf", para);

                return result;
            }
            catch (Exception)
            {
                throw;
            }

        }
        public List<ShipmentModel.RejectReason> uspGetReasonForCancelDealIn_ETF()
        {
            List<ShipmentModel.RejectReason> listReasons = new List<RejectReason>();
            try
            {
                ds = _dbConn.GetStoreProcedureScalarResult("uspGetReasonForCancelDealIn_ETF", null);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listReasons.Add(new ShipmentModel.RejectReason
                    {
                        reasonid = Convert.ToInt32(dr["reasonid"]),
                        reason = Convert.ToString(dr["reason"])
                    });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return listReasons;
        }
        public Dictionary<string, string> uspRejectDealInRequest_ETF(Guid DealId, Guid ETFShipmentId, int StatusId, string ActnBtn, int reasonid, string remarks)
        {
            var result = new Dictionary<string, string>();
            int Rejectby = Convert.ToInt16(SessionParam.UserID);
            try
            {

                SqlParameter Deald = new SqlParameter("@dealinid", DealId);
                SqlParameter ETFShipId = new SqlParameter("@etfshipmentid", ETFShipmentId);
                SqlParameter Statusid = new SqlParameter("@statusid", StatusId);
                SqlParameter ActionBtn = new SqlParameter("@actionButton", ActnBtn);
                SqlParameter Reasonid = new SqlParameter("@reasonid", reasonid);
                SqlParameter remark = new SqlParameter("@remarks", remarks);
                SqlParameter uname = new SqlParameter("@rejectedby", Rejectby);

                SqlParameter retStatus1 = new SqlParameter("@retStatus", SqlDbType.VarChar, 25);
                retStatus1.Direction = ParameterDirection.Output;
                SqlParameter retMessage1 = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000);
                retMessage1.Direction = ParameterDirection.Output;


                SqlParameter[] param = { Deald, ETFShipId, Statusid, ActionBtn, Reasonid, remark, uname, retStatus1, retMessage1 };

                result = _dbConn.GetExecuteScalarForInsertETFDeatailApproved("uspRejectDealInRequest_ETF", param);


            }
            catch (Exception ex)
            {

            }
            return result;
        }
        public List<ShipmentModel.RejectReason> uspGetReasonForRejectDealIn_ETF()
        {
            List<ShipmentModel.RejectReason> listReasons = new List<RejectReason>();
            try
            {
                ds = _dbConn.GetStoreProcedureScalarResult("uspGetReasonForRejectDealIn_ETF", null);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listReasons.Add(new ShipmentModel.RejectReason
                    {
                        reasonid = Convert.ToInt32(dr["reasonid"]),
                        reason = Convert.ToString(dr["reason"])
                    });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return listReasons;
        }

        public string uspGetReportNameForConsigneeShipperReport(string custodianid, string InventoryDate, string ReportType)
        {

            string ReportName = "";
            try
            {
                SqlParameter custodianid1 = new SqlParameter("@customerGroupGuid", custodianid);
                SqlParameter InventoryDate1 = new SqlParameter("@inventorydate", InventoryDate);
                SqlParameter ReportType1 = new SqlParameter("@reportType", ReportType);
                SqlParameter[] param = { custodianid1, InventoryDate1, ReportType1 };

                ReportName = _dbConn.GeReportName("uspGetReportNameForConsigneeShipperReport", param);

            }
            catch (Exception)
            {

                throw;
            }
            return ReportName;
        }
        public List<ShipmentModel.SendReportMFGrdBind> GetMFMaster(string custodianid)
        {
            int requestedby = Convert.ToInt16(SessionParam.UserID);
            List<ShipmentModel.SendReportMFGrdBind> listMF = new List<SendReportMFGrdBind>();
            try
            {

                SqlParameter custodianid1 = new SqlParameter("@custodianid", custodianid);
                SqlParameter UserId = new SqlParameter("@userid", requestedby);
                SqlParameter[] param = { custodianid1, UserId };

                ds = _dbConn.GetStoreProcedureScalarResult("uspGetMutualFundForAutomailer_ETF", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listMF.Add(new ShipmentModel.SendReportMFGrdBind
                    {
                        mutualfund_guid = (System.Guid)(dr["mutualfund_guid"]),
                        MutualFund_Name = Convert.ToString(dr["MutualFund_Name"]),
                        isSendReportIconEnable = Convert.ToInt16(dr["isSendReportIconEnable"]),
                    });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return listMF;
        }
        public Dictionary<string, string> uspInsertStockHoldingReportRequest_Automailer_ETF(DataTable dt)
        {
            int requestedby = Convert.ToInt16(SessionParam.UserID);
            var result = new Dictionary<string, string>();
            try
            {
                SqlParameter SHTableValue = new SqlParameter("@udt_tblStockHoldingReportAutomailer_AuditTrail_ETF", dt);
                SHTableValue.SqlDbType = SqlDbType.Structured;
                SHTableValue.TypeName = "[dbo].[udt_tblStockHoldingReportAutomailer_AuditTrail_ETF]";
                SqlParameter requestedBy = new SqlParameter("@requestedby", requestedby);

                SqlParameter retStatus = new SqlParameter("@retStatus", SqlDbType.VarChar, 25);
                retStatus.Direction = ParameterDirection.Output;
                SqlParameter retMessage = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000);
                retMessage.Direction = ParameterDirection.Output;

                SqlParameter[] param = { SHTableValue, requestedBy, retStatus, retMessage };

                result = _dbConn.GetExecuteScalarForUDTETF("uspInsertStockHoldingReportRequest_Automailer_ETF", param);
                return result;
            }
            catch (Exception)
            {
                throw;
            }

        }
        public List<ShipmentModel.SendRptGrd> uspGetStockHoldingReporAutomailer_AuditTrail_ETF(string custodianid, string MutualFund_Guid)
        {

            List<ShipmentModel.SendRptGrd> Grdlist = new List<SendRptGrd>();
            try
            {
                SqlParameter custodianid1 = new SqlParameter("@custodian_guid", custodianid);
                SqlParameter MutualFund_Guid1 = new SqlParameter("@mutualfund_guid", MutualFund_Guid);
                SqlParameter[] param = { custodianid1, MutualFund_Guid1 };

                ds = _dbConn.GetStoreProcedureScalarResult("uspGetStockHoldingReporAutomailer_AuditTrail_ETF", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    Grdlist.Add(new ShipmentModel.SendRptGrd
                    {
                        Custodian = Convert.ToString(dr["Custodian_Name"]),
                        MutualFund = Convert.ToString(dr["MutualFund_Name"]),
                        RequestedOn = Convert.ToString(dr["requestedOn"]),
                        SendOn = Convert.ToString(dr["emailSentOn"])
                    });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return Grdlist;
        }
        public List<ClubbedShipmentListingGrid> uspGetClubMovementForMainListing_DOM(ClubMovementSearchDOM obj)
        {
            int username = Convert.ToInt16(SessionParam.UserID);
            List<ClubbedShipmentListingGrid> lastGridData = new List<ClubbedShipmentListingGrid>();
            try
            {

                SqlParameter[] param = {
                    new SqlParameter("@billtocustomerid", obj.BilltoCustomerId),
                    new SqlParameter("@clientid", obj.ClientId),
                    new SqlParameter("@branchid", obj.BranchId),
                    new SqlParameter("@fromdate",obj.FromDate),
                    new SqlParameter("@todate",obj.ToDate),
                    new SqlParameter("@statusid",obj.StatusId),
                    new SqlParameter("@userid",username)

                };
                ds = _dbConn.GetStoreProcedureResult_Dataset("uspGetClubMovementForMainListing_DOM", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    lastGridData.Add(new ClubbedShipmentListingGrid
                    {
                        clubmovementheaderid = Convert.ToInt64(dr["clubmovementheaderid"]),
                        branchname = Convert.ToString(dr["branchname"]),
                        BillingCustomer = Convert.ToString(dr["BillingCustomer"]),
                        ClientName = Convert.ToString(dr["ClientName"]),
                        ClubbedOn = Convert.ToDateTime(dr["ClubbedOn"]),
                        StatusName = Convert.ToString(dr["StatusName"]),
                        ClubbedBy = Convert.ToString(dr["ClubbedBy"])
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return lastGridData;
        }
        public DataSet uspGetShipmentDataByClubMovementHeader_DOM(long clubmovementheaderid)
        {
            SqlParameter sparam = new SqlParameter("@clubmovementheaderid", clubmovementheaderid);
            SqlParameter[] param = { sparam };

            var ds = _dbConn.GetStoreProcedureScalarResult("uspGetShipmentDataByClubMovementHeader_DOM", param);

            return ds;
        }
        public List<ClubShipGrid> GetClubShipMovement(long clubmovementheaderid)
        {

            List<ClubShipGrid> lastGridData = new List<ClubShipGrid>();
            try
            {

                SqlParameter[] param = {
                    new SqlParameter("@clubmovementheaderid",clubmovementheaderid),
                };
                ds = _dbConn.GetStoreProcedureResult_Dataset("uspGeClubMovementShipmentForOpenDetail_DOM", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    lastGridData.Add(new ClubShipGrid
                    {
                        clubmovementdetailid = Convert.ToInt64(dr["clubmovementdetailid"]),
                        clubmovementheaderid = Convert.ToInt64(dr["clubmovementheaderid"]),
                        shipmentId = dr["shipmentid"] as Guid? ?? Guid.Empty,
                        DocketNo = Convert.ToString(dr["docketno"]),
                        InvoiceDate = Convert.ToDateTime(dr["invoicedate"]),
                        InvoiceNo = Convert.ToString(dr["invoiceno"]),
                        noofpackages = dr["noofpackages"] != DBNull.Value ? Convert.ToInt32(dr["noofpackages"]) : 0,
                        NetWeight = dr["netweight"] != DBNull.Value ? Convert.ToDecimal(dr["netweight"]) : 0,
                        Commodity = Convert.ToString(dr["commodity"]),
                        TypeOfDelivery = Convert.ToString(dr["Typeofdelivery"]),
                        CustomerFullName = Convert.ToString(dr["CustomerFullName"]),
                        billToCustomer = Convert.ToString(dr["Billtocustomer"]),
                        branchName = Convert.ToString(dr["branchname"]),
                        Type = Convert.ToString(dr["Type"])

                    }); ;
                }
            }
            catch (Exception ex)
            {
            }
            return lastGridData;
        }
        public List<ClubShipGrid> GetClubShipSearch(ClubShipSearch obj)
        {

            List<ClubShipGrid> lastGridData = new List<ClubShipGrid>();
            try
            {

                SqlParameter[] param = {
                    new SqlParameter("@shipmentdate", obj.ShipmentDate),
                    new SqlParameter("@branchid", obj.BranchId),
                     new SqlParameter("@shipper_customer_group_Guid",obj.ShipperCustGuid),
                    new SqlParameter("@billtocustomer_Guid",obj.BillToCustGuid),
                     new SqlParameter("@type", obj.Type)

                };
                ds = _dbConn.GetStoreProcedureResult_Dataset("[uspGetShipmentForClubMovement_DOM]", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    lastGridData.Add(new ClubShipGrid
                    {
                        shipmentId = dr["shipmentid"] as Guid? ?? Guid.Empty,
                        DocketNo = Convert.ToString(dr["docketno"]),
                        InvoiceDate = Convert.ToDateTime(dr["invoicedate"]),
                        InvoiceNo = Convert.ToString(dr["invoiceno"]),
                        noofpackages = dr["noofpackages"] != DBNull.Value ? Convert.ToInt32(dr["noofpackages"]) : 0,
                        NetWeight = dr["netweight"] != DBNull.Value ? Convert.ToDecimal(dr["netweight"]) : 0,
                        Commodity = Convert.ToString(dr["commodity"]),
                        TypeOfDelivery = Convert.ToString(dr["Typeofdelivery"]),
                        CustomerFullName = Convert.ToString(dr["CustomerFullName"]),
                        billToCustomer = Convert.ToString(dr["Billtocustomer"]),
                        branchName = Convert.ToString(dr["branchname"]),
                        Type = Convert.ToString(dr["Type"])

                    });
                }
            }
            catch (Exception ex)
            {
            }
            return lastGridData;
        }
        public Dictionary<string, string> uspInsertUpdateClubMovement_DOM(long clubmovementheaderid_edit, DataTable dt, int branchid, Guid billingcustomerid, Guid customer_group_guid, string movementdate, string remarks, string add_edit)
        {
            var result = new Dictionary<string, string>();
            int username = Convert.ToInt16(SessionParam.UserID);

            try
            {
                SqlParameter clubheraderId = new SqlParameter("@clubmovementheaderid_edit", clubmovementheaderid_edit);

                SqlParameter shipmentId = new SqlParameter("@udt_ShipmentIdsDeliveryOrderIdsForClubMovement_DOM", dt);
                shipmentId.SqlDbType = SqlDbType.Structured;
                shipmentId.TypeName = "[dbo].[udt_ShipmentIdsDeliveryOrderIdsForClubMovement_DOM]";

                SqlParameter brnachID = new SqlParameter("@branchid", branchid);
                SqlParameter BillCust = new SqlParameter("@billingcustomerid", billingcustomerid);
                SqlParameter CustGuid = new SqlParameter("@customer_group_guid", customer_group_guid);
                SqlParameter MovDate = new SqlParameter("@movementdate", movementdate);
                SqlParameter Rmarks = new SqlParameter("@remarks", remarks);
                SqlParameter AddEdit = new SqlParameter("@add_edit", add_edit);
                SqlParameter uploadedby = new SqlParameter("@addedby", username);

                SqlParameter ClubMovHeaderID = new SqlParameter("@clubmovementheaderid", SqlDbType.BigInt, 1000);
                ClubMovHeaderID.Direction = ParameterDirection.Output;
                SqlParameter retStatus = new SqlParameter("@retStatus", SqlDbType.VarChar, 25);
                retStatus.Direction = ParameterDirection.Output;
                SqlParameter retMessage = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000);
                retMessage.Direction = ParameterDirection.Output;


                SqlParameter[] param = { clubheraderId, shipmentId, brnachID, BillCust, CustGuid, MovDate, Rmarks, AddEdit, uploadedby, ClubMovHeaderID, retStatus, retMessage };

                result = _dbConn.GetExecuteScalarForClubShip("uspInsertUpdateClubMovement_DOM", param);

                return result;
            }
            catch (Exception)
            {
                throw;
            }

        }
        public Dictionary<string, string> uspDeleteClubMovementShipment_DOM(long clubmovementdetailid, long clubmovementheaderid)
        {
            var result = new Dictionary<string, string>();
            int DeletedBy = Convert.ToInt16(SessionParam.UserID);

            SqlParameter retStatus1 = new SqlParameter("@retStatus", SqlDbType.VarChar, 25);
            retStatus1.Direction = ParameterDirection.Output;
            SqlParameter retMessage1 = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000);
            retMessage1.Direction = ParameterDirection.Output;
            try
            {
                SqlParameter[] para ={

                   new SqlParameter("@clubmovementdetailid",clubmovementdetailid),
                   new SqlParameter("@clubmovementheaderid",clubmovementheaderid),
                   new SqlParameter("@deletedby",DeletedBy),
                      retStatus1,
                      retMessage1
                };


                result = _dbConn.GetExecuteScalarForInsertETFDeatail("uspDeleteClubMovementShipment_DOM", para);

                return result;
            }
            catch (Exception)
            {
                throw;
            }

        }

        public List<ShipmentModel.ShipDetailModel.TblCommodityUOM> GetUnitListRichemont()
        {
            List<ShipmentModel.ShipDetailModel.TblCommodityUOM> listcommodity = new List<ShipmentModel.ShipDetailModel.TblCommodityUOM>();
            try
            {
                SqlParameter[] param = { new SqlParameter() };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_getCommodityUOM_Richemont");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodity.Add(new ShipmentModel.ShipDetailModel.TblCommodityUOM
                    {
                        Guid = (System.Guid)(dr["Guid"]),
                        Code = Convert.ToString(dr["Code"])
                    });
                }
            }
            catch (Exception ex)
            {

            }
            return listcommodity;
        }
        public List<ShipmentModel.ShipDetailModel.TblCustomerGroupMaster> GetBillToCustomerCodeList()
        {
            List<ShipmentModel.ShipDetailModel.TblCustomerGroupMaster> listCustomer = new List<ShipmentModel.ShipDetailModel.TblCustomerGroupMaster>();
            try
            {
                SqlParameter[] param = { new SqlParameter() };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetBillingCustome_Richemont");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listCustomer.Add(new ShipmentModel.ShipDetailModel.TblCustomerGroupMaster
                    {
                        guid = (System.Guid)(dr["GUID"]),
                        Customer_Group_Code = Convert.ToString(dr["Customer_Group_Name"])
                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listCustomer;
        }
        public List<ShipmentCreationListModel> SearchShipmentRichemont(Guid shipperCustomerGuid, string branchIds, int? statusId, string invoiceNo, int dateType,
            string fromDate, string toDate, string branchname, string customername, string docketno)
        {
            var list = new List<ShipmentCreationListModel>();

            SqlParameter[] parameters =
            {
                new SqlParameter("@shipper_customer_Guid", shipperCustomerGuid == Guid.Empty ? (object)DBNull.Value : shipperCustomerGuid),
                new SqlParameter("@branchids", branchIds),
                new SqlParameter("@statusid", statusId.HasValue && statusId > 0 ? statusId : (object)DBNull.Value),
                new SqlParameter("@invoiceno", string.IsNullOrWhiteSpace(invoiceNo) ? (object)DBNull.Value : invoiceNo),
                new SqlParameter("@datetype", dateType),
                new SqlParameter("@branchname", string.IsNullOrWhiteSpace(branchname) ? (object)DBNull.Value : branchname),
                new SqlParameter("@customername", string.IsNullOrWhiteSpace(customername) ? (object)DBNull.Value : customername),
                new SqlParameter("@docketno", string.IsNullOrWhiteSpace(docketno) ? (object)DBNull.Value : docketno),
                new SqlParameter("@fromdate", string.IsNullOrWhiteSpace(fromDate) ? (object)DBNull.Value : fromDate),
                new SqlParameter("@todate", string.IsNullOrWhiteSpace(toDate) ? (object)DBNull.Value : toDate)
            };

            DataSet ds = _dbConn.GetStoreProcedureResult_DatasetDoM("usp_SearchShipment_Richemont", parameters);

            if (ds == null || ds.Tables.Count == 0)
                return list;

            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                list.Add(new ShipmentCreationListModel
                {
                    shipmentid = dr["shipmentid"].ToString(),
                    parent_shipment_Guid = dr["parent_shipment_Guid"].ToString(),
                    mawbno = dr["mawbno"].ToString(),
                    shipper_name = dr["shipper_name"].ToString(),
                    consignee_name = dr["consignee_name"].ToString(),
                    statusid = Convert.ToInt32(dr["statusid"]),
                    statusname = dr["statusname"].ToString(),
                    executiondate = dr["executiondate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["executiondate"]),
                    pickupdate = dr["pickupdate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["pickupdate"]),
                    invoicedate = dr["invoicedate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["invoicedate"]),
                    invoiceno = dr["invoiceno"].ToString(),
                    BrinksDocNo = dr["BrinksDocNo"].ToString(),
                    modeoftransport = dr["modeoftransport"].ToString(),
                    shipmenttype = dr["shipmenttype"].ToString(),
                    number_of_pallet = dr["number_of_pallet"].ToString(),
                    grossweight = dr["grossweight"].ToString(),
                    netweight = dr["netweight"].ToString(),
                    no_of_quantity = dr["no_of_quantity"].ToString(),
                    invoicevalue = dr["invoicevalue"].ToString(),
                    servicetype = dr["servicetype"].ToString(),
                    IsOnline = dr["IsOnline"].ToString(),
                    Combine_Tracking_No = dr["Combine_Tracking_No"].ToString(),
                    pickuptype = dr["pickuptype"].ToString(),
                });
            }

            return list;
        }
        public List<ShipmentModel.Delivery.DeliveryOutDocument> GetShipmentDetailsForTracking(string parentShipmentGuid)
        {
            List<ShipmentModel.Delivery.DeliveryOutDocument> list =
                new List<ShipmentModel.Delivery.DeliveryOutDocument>();

            try
            {
                SqlParameter[] param = new SqlParameter[]
                {
                    new SqlParameter("@Shipmentid", parentShipmentGuid),
                    new SqlParameter("@branchids", SessionParam.User_BranchIDs)
                };

                ds = _dbConn.GetStoreProcedureScalarResult("Get_ShipmentDetailsfortracking_Richemont", param);

                dt = ds.Tables[0];

                foreach (DataRow dr in dt.Rows)
                {
                    list.Add(new ShipmentModel.Delivery.DeliveryOutDocument
                    {
                        ParentShipmentId = dr["parent_shipment_Guid"]?.ToString(),
                        ShipmentId = dr["shipmentid"]?.ToString(),
                        document_type = dr["invoiceno"]?.ToString(),
                        Combine_Tracking_No = dr["Combine_Tracking_No"]?.ToString(),
                        DocketNo = dr["docketno"]?.ToString(),
                        filename = dr["ConsigneeName_dom"]?.ToString(),
                        remarks = dr["consignee_address"]?.ToString(),
                        DeliveryType = dr["Typeofdelivery_inv"]?.ToString(),
                        DeliveryCustomer = dr["delivery_customer_dom"].ToString(),
                        DeliveryAddress = dr["delivery_address_inv"].ToString(),
                        IntransitBranch = dr["intransitbranchid_inv"].ToString(),
                        StatusId = dr["statusid"].ToString(),
                        StatusName = dr["StatusName"].ToString(),
                        IntransitBranchName = dr["IntransitBranchName"].ToString(),
                    });
                }
            }
            catch (Exception ex)
            {
                // LOG THIS — don't swallow silently in production
            }

            return list;
        }
        public static DataTable ToRichemontInvoiceTVP(
            List<InvoiceRowDTO> data,
            ShipmentVM model)
        {
            var dt = new DataTable();
            dt.Locale = CultureInfo.InvariantCulture;

            dt.Columns.Add("shipmentinvoiceid", typeof(Guid));
            dt.Columns.Add("InvoiceNo", typeof(string));
            dt.Columns.Add("invoicedate", typeof(string));
            dt.Columns.Add("InvoiceValue", typeof(double));
            dt.Columns.Add("Commodity", typeof(string));
            dt.Columns.Add("NetWeight", typeof(double));
            dt.Columns.Add("contentqty", typeof(int));
            dt.Columns.Add("noofqty", typeof(int));
            dt.Columns.Add("Quantity", typeof(int));
            dt.Columns.Add("MergeBoxNo", typeof(string));
            dt.Columns.Add("Brand", typeof(string));
            dt.Columns.Add("ConsigneeName", typeof(string));
            dt.Columns.Add("DeliveryCustomer", typeof(string));
            dt.Columns.Add("DeliveryAddress", typeof(string));
            dt.Columns.Add("TypeOfDelivery", typeof(string));
            dt.Columns.Add("DeliveryBranch", typeof(string));
            dt.Columns.Add("VaultInBranch", typeof(string));
            dt.Columns.Add("Remarks", typeof(string));
            dt.Columns.Add("commoditytypeid", typeof(Guid));
            dt.Columns.Add("BranchID", typeof(int));
            dt.Columns.Add("shipmentInvocecommodityid", typeof(Guid));
            dt.Columns.Add("action", typeof(string));

            var invoiceNoWithGuid = new Dictionary<string, Guid>();

            foreach (var r in data)
            {
                var invoiceNo = r.InvoiceNo ?? string.Empty;

                Guid shipmentInvoiceId;
                var action = "New";

                if (r.shipmentinvoiceid != Guid.Empty)
                {
                    shipmentInvoiceId = r.shipmentinvoiceid;
                    action = "Update";
                }
                else if (invoiceNoWithGuid.TryGetValue(invoiceNo, out var existingGuid))
                {
                    shipmentInvoiceId = existingGuid;
                    action = "Update";
                }
                else
                {
                    shipmentInvoiceId = r.shipmentinvoiceid;
                    invoiceNoWithGuid[invoiceNo] = shipmentInvoiceId;
                }

                var shipmentInvoiceCommodityId =
                    r.shipmentInvocecommodityid != Guid.Empty
                        ? r.shipmentInvocecommodityid
                        : Guid.NewGuid();

                dt.Rows.Add(
                    shipmentInvoiceId,
                    invoiceNo,
                    model.InvoiceDate,
                    Convert.ToDouble(r.InvoiceValue),
                    r.Commodity,
                    Convert.ToDouble(r.NetWeight),
                    r.contentqty ?? Convert.ToString(r.noofqty),
                    r.noofqty,
                    r.Quantity,
                    r.MergeBoxNo,
                    r.Brand,
                    r.ConsigneeName,
                    r.DeliveryCustomer,
                    r.DeliveryAddress,
                    r.Typeofdelivery,
                    r.DeliveryBranch,
                    r.VaultInBranch,
                    r.remarks,
                    r.CommodityId,
                    r.BranchId ?? Convert.ToString(model.branchid),
                    shipmentInvoiceCommodityId,
                    action
                );
            }

            return dt;
        }

        public (string retStatus, string retMessage, Guid shipmentGuid) SaveRichemontShipment(ShipmentVM model)
        {
            try
            {
                SqlParameter shipmentGuid = new SqlParameter("@Shipmentid_Guid", SqlDbType.UniqueIdentifier)
                {
                    Value = model.Shipmentid_Guid
                };
                SqlParameter branchId = new SqlParameter("@branchid", SqlDbType.Int)
                {
                    Value = model.branchid
                };
                DateTime mawbDateValue;

                SqlParameter mawbDate = new SqlParameter("@mawbdate", SqlDbType.DateTime)
                {
                    Value = string.IsNullOrWhiteSpace(model.DateOfReq)
                        ? (object)DBNull.Value
                        : DateTime.TryParseExact(
                            model.DateOfReq,
                            "dd-MM-yyyy",
                            CultureInfo.InvariantCulture,
                            DateTimeStyles.None,
                            out mawbDateValue)
                                ? mawbDateValue
                                : throw new Exception("Invalid DateOfReq: " + model.DateOfReq)
                };
                SqlParameter invoiceDate = new SqlParameter("@InvoiceDate", SqlDbType.VarChar, 50)
                {
                    Value = model.InvoiceDate
                };

                SqlParameter pickupAddress = new SqlParameter("@Pickup_Address", SqlDbType.VarChar, 500)
                {
                    Value = model.Pickup_Address ?? string.Empty
                };
                SqlParameter pickupCustomerGst = new SqlParameter("@pickup_customer_gstnno", SqlDbType.VarChar, 100)
                {
                    Value = DBNull.Value
                };
                SqlParameter shipperCustomerGuid = new SqlParameter("@shipper_customer_guid", SqlDbType.UniqueIdentifier)
                {
                    Value = model.shipper_customer_guid
                };
                SqlParameter pickupDate = new SqlParameter("@pickupdate", SqlDbType.VarChar, 50)
                {
                    Value = model.pickupdate
                };

                SqlParameter noOfPallets = new SqlParameter("@noofpallets", SqlDbType.VarChar, 50)
                {
                    Value = model.noOfPallets
                };
                SqlParameter pickupDocketNo = new SqlParameter("@pickupdocketno", SqlDbType.VarChar, 50)
                {
                    Value = model.pickupdocketno
                };
                SqlParameter routeNoPickup = new SqlParameter("@routeno_pickup", SqlDbType.VarChar, 50)
                {
                    Value = Guid.Empty.ToString()
                };
                SqlParameter pickupType = new SqlParameter("@pickuptype", SqlDbType.VarChar, 50)
                {
                    Value = model.pickupby ?? string.Empty
                };
                SqlParameter liabilityCoveredBy = new SqlParameter("@liablitycoverdby", SqlDbType.VarChar, 50)
                {
                    Value = model.liablitycoverdby ?? string.Empty
                };
                SqlParameter invoiceType = new SqlParameter("@invoicetype", SqlDbType.VarChar, 50)
                {
                    Value = model.invoicetype ?? string.Empty
                };
                SqlParameter remarks = new SqlParameter("@Remarks", SqlDbType.VarChar, 100)
                {
                    Value = model.remarks ?? string.Empty
                };
                SqlParameter status = new SqlParameter("@status", SqlDbType.VarChar, 50)
                {
                    Value = model.status
                };
                SqlParameter addedBy = new SqlParameter("@addedby", SqlDbType.Int)
                {
                    Value = SessionParam.UserID
                };
                SqlParameter shipmentOutGuid = new SqlParameter("@Shipment_Guid", SqlDbType.UniqueIdentifier)
                {
                    Direction = ParameterDirection.Output
                };
                SqlParameter hawbOutGuid = new SqlParameter("@hawbid", SqlDbType.UniqueIdentifier)
                {
                    Direction = ParameterDirection.Output
                };
                SqlParameter netweightUomGuid = new SqlParameter("@netweight_UOM_Guid", SqlDbType.UniqueIdentifier)
                {
                    Value = model.BillToCustomer_Guid
                };
                SqlParameter billToCustomerGuid = new SqlParameter("@BillToCustomer_Guid", SqlDbType.UniqueIdentifier)
                {
                    Value = model.BillToCustomer_Guid
                };
                var invoiceDtTable = ToRichemontInvoiceTVP(model.InvoiceTable, model);
                SqlParameter invoiceTVP = new SqlParameter("@UAT_tblshipmentInvoicetable_Richemont", SqlDbType.Structured)
                {
                    TypeName = "dbo.UAT_tblshipmentInvoicetable_Richemont",
                    Value = invoiceDtTable
                };
                SqlParameter retStatus = new SqlParameter("@retStatus", SqlDbType.VarChar, 10)
                {
                    Direction = ParameterDirection.Output
                };
                SqlParameter retMessage = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000)
                {
                    Direction = ParameterDirection.Output
                };
                SqlParameter[] parameters =
                {
                    shipmentGuid,
                    branchId,
                    mawbDate,
                    invoiceDate,
                    pickupAddress,
                    pickupCustomerGst,
                    shipperCustomerGuid,
                    pickupDate,
                    noOfPallets,
                    pickupDocketNo,
                    routeNoPickup,
                    pickupType,
                    liabilityCoveredBy,
                    invoiceType,
                    remarks,
                    status,
                    addedBy,
                    shipmentOutGuid,
                    hawbOutGuid,
                    netweightUomGuid,
                    billToCustomerGuid,
                    invoiceTVP,
                    retStatus,
                    retMessage
                };
                _dbConn.ExecuteNonQuery(
                    "usp_InsertShipmentRichemont_CommonButton_Richemont",
                    parameters
                );
                return (
                    retStatus.Value?.ToString(),
                    retMessage.Value?.ToString(),
                    shipmentOutGuid.Value == DBNull.Value
                        ? Guid.Empty
                        : (Guid)shipmentOutGuid.Value
                );
            }
            catch
            {
                throw;
            }
        }
        private DataTable ToTrackingShipmentTVP(List<TrackingShipmentRowVM> list)
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("ShipmentId", typeof(Guid));
            dt.Columns.Add("InvoiceNo", typeof(string));
            dt.Columns.Add("InvoiceDate", typeof(string));
            dt.Columns.Add("DocketNo", typeof(string));
            dt.Columns.Add("ConsigneeName", typeof(string));
            dt.Columns.Add("DeliveryType", typeof(string));
            dt.Columns.Add("DeliveryAddress", typeof(string));
            dt.Columns.Add("Statusid", typeof(int));
            dt.Columns.Add("DeliveryBranch", typeof(string));
            dt.Columns.Add("CustomerName", typeof(string));
            dt.Columns.Add("Reject", typeof(bool));
            dt.Columns.Add("Type", typeof(string));
            dt.Columns.Add("Reason", typeof(string));

            foreach (var item in list)
            {
                dt.Rows.Add(
                    item.ShipmentId,
                    item.InvoiceNo,
                    item.InvoiceDate,
                    item.DocketNo,
                    item.ConsigneeName,
                    item.DeliveryType,
                    item.DeliveryAddress,
                    item.Statusid,
                    item.DeliveryBranch,
                    item.CustomerName,
                    item.Reject,
                    item.Type,
                    item.Reason
                );
            }

            return dt;
        }
        public DataTable GetInTransitDetails(Guid shipmentId)
        {
            try
            {
                SqlParameter[] parameters =
                {
                    new SqlParameter("@ShipmentId", shipmentId)
                };

                DataTable dt = _dbConn.GetDataTableForExcelValidation(
                    "usp_GetInTransitDetails_Richemont",
                    parameters
                );

                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public (string retStatus, string retMessage) SaveRichemontShipmentTracking(TrackingShipmentVM model)
        {
            try
            {
                var rejectedRows = model.TrackingList?.Where(x => x.Reject).ToList();

                if (rejectedRows != null && rejectedRows.Any())
                {
                    foreach (var rejectedRow in rejectedRows)
                    {
                        model.Reject = "1";
                        model.Type = rejectedRow.Type ?? string.Empty;
                        model.Reason = rejectedRow.Reason ?? string.Empty;

                        model.TrackingList = new List<TrackingShipmentRowVM> { rejectedRow };

                        var trackingDt = ToTrackingShipmentTVP(model.TrackingList);

                        var retStatusParam = new SqlParameter("@retstatus", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };

                        var retValueParam = new SqlParameter("@retvalue", SqlDbType.VarChar, 500)
                        {
                            Direction = ParameterDirection.Output
                        };

                        SqlParameter[] parameters =
                        {
                            new SqlParameter("@udt_TblTrackingShipment_Richemont", SqlDbType.Structured)
                            {
                                TypeName = "dbo.udt_TblTrackingShipment_Richemont",
                                Value = trackingDt
                            },
                            new SqlParameter("@parent_shipmentid_guid", model.ShipmentId),
                            new SqlParameter("@USERNAME", SessionParam.UserID),
                            new SqlParameter("@status_id", model.StatusId),
                            new SqlParameter("@Remark", model.Remark ?? string.Empty),
                            new SqlParameter("@OBTruckNumber", model.OBTruckNumber ?? string.Empty),
                            new SqlParameter("@OBAWBNumber", model.OBAWBNumber ?? string.Empty),
                            new SqlParameter("@ModeofTransport", model.ModeofTransport ?? string.Empty),
                            new SqlParameter("@TruckNumber", model.TruckNumber ?? string.Empty),
                            new SqlParameter("@AirLineName", model.AirLineName ?? string.Empty),
                            new SqlParameter("@AWBNumber", model.AWBNumber ?? string.Empty),
                            new SqlParameter("@Typeofvehicle", model.Typeofvehicle ?? string.Empty),
                            new SqlParameter("@Vendorname", model.Vendorname ?? string.Empty),
                            new SqlParameter("@docketno", model.DocketNo ?? string.Empty),
                            new SqlParameter("@AddlCharges", model.AddlCharges ?? string.Empty),
                            new SqlParameter("@BankRefNo", model.BankRefNo ?? string.Empty),
                            new SqlParameter("@intrsnasit_status_datetime", model.IntrsnasitStatusDatetime),
                            new SqlParameter("@vaulting_delivery_datetime", model.VaultingDeliveryDatetime),
                            new SqlParameter("@OpenStatusDatetime", model.OpenStatusDatetime),
                            new SqlParameter("@RejectShipment", model.Reject),
                            new SqlParameter("@RejectType", model.Type),
                            new SqlParameter("@RejectRemarks", model.Reason),
                            new SqlParameter("@PickupDocketno",model.PickupDocketNo ?? string.Empty),
                            retStatusParam,
                            retValueParam
                        };

                        _dbConn.ExecuteNonQuery(
                            "usp_InsertShippmentStatus_Richemont",
                            parameters
                        );

                        var retStatus = retStatusParam.Value?.ToString();
                        var retMessage = retValueParam.Value?.ToString();

                        if (retStatus != "0")
                            return (retStatus, retMessage);
                    }

                    return ("0", "Rejected invoices updated successfully.");
                }

                model.Reject = "0";
                model.Type = string.Empty;
                model.Reason = string.Empty;

                var normalTrackingDt = ToTrackingShipmentTVP(model.TrackingList);

                var normalRetStatusParam = new SqlParameter("@retstatus", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };

                var normalRetValueParam = new SqlParameter("@retvalue", SqlDbType.VarChar, 500)
                {
                    Direction = ParameterDirection.Output
                };

                SqlParameter[] normalParameters =
                {
                    new SqlParameter("@udt_TblTrackingShipment_Richemont", SqlDbType.Structured)
                    {
                        TypeName = "dbo.udt_TblTrackingShipment_Richemont",
                        Value = normalTrackingDt
                    },
                    new SqlParameter("@parent_shipmentid_guid", model.ShipmentId),
                    new SqlParameter("@USERNAME", SessionParam.UserID),
                    new SqlParameter("@status_id", model.StatusId),
                    new SqlParameter("@Remark", model.Remark ?? string.Empty),
                    new SqlParameter("@OBTruckNumber", model.OBTruckNumber ?? string.Empty),
                    new SqlParameter("@OBAWBNumber", model.OBAWBNumber ?? string.Empty),
                    new SqlParameter("@ModeofTransport", model.ModeofTransport ?? string.Empty),
                    new SqlParameter("@TruckNumber", model.TruckNumber ?? string.Empty),
                    new SqlParameter("@AirLineName", model.AirLineName ?? string.Empty),
                    new SqlParameter("@AWBNumber", model.AWBNumber ?? string.Empty),
                    new SqlParameter("@Typeofvehicle", model.Typeofvehicle ?? string.Empty),
                    new SqlParameter("@Vendorname", model.Vendorname ?? string.Empty),
                    new SqlParameter("@docketno", model.DocketNo ?? string.Empty),
                    new SqlParameter("@BankRefNo", model.BankRefNo ?? string.Empty),
                    new SqlParameter("@AddlCharges", model.AddlCharges ?? string.Empty),
                    new SqlParameter("@intrsnasit_status_datetime", model.IntrsnasitStatusDatetime),
                    new SqlParameter("@vaulting_delivery_datetime", model.VaultingDeliveryDatetime),
                    new SqlParameter("@OpenStatusDatetime", model.OpenStatusDatetime),
                    new SqlParameter("@RejectShipment", model.Reject),
                    new SqlParameter("@RejectType", model.Type),
                    new SqlParameter("@RejectRemarks", model.Reason),
                    new SqlParameter("@PickupDocketno", model.PickupDocketNo),
                    normalRetStatusParam,
                    normalRetValueParam
                };

                _dbConn.ExecuteNonQuery(
                    "usp_InsertShippmentStatus_Richemont",
                    normalParameters
                );

                var finalStatus = normalRetStatusParam.Value?.ToString();
                var finalMessage = normalRetValueParam.Value?.ToString();

                return (finalStatus, finalMessage);
            }
            catch (Exception ex)
            {
                return ("-1", ex.Message);
            }
        }
        public DataTable ValidateExcelInvoices(DataTable excelInvoices, DataTable tableInvoices)
        {
            DataTable result = new DataTable();

            try
            {
                SqlParameter existingInvoices = new SqlParameter("@ExistingInvoices", SqlDbType.Structured)
                {
                    TypeName = "dbo.UAT_tblshipmentInvoicetable_Richemont",
                    Value = tableInvoices
                };

                SqlParameter excelParam = new SqlParameter("@ExcelInvoices", SqlDbType.Structured)
                {
                    TypeName = "dbo.UAT_tblshipmentInvoiceExcel_Richemont",
                    Value = excelInvoices
                };

                SqlParameter retStatus = new SqlParameter("@ReturnStatus", SqlDbType.VarChar, 10)
                {
                    Direction = ParameterDirection.Output
                };

                SqlParameter retMessage = new SqlParameter("@ReturnMessage", SqlDbType.NVarChar, -1)
                {
                    Direction = ParameterDirection.Output
                };

                SqlParameter[] param =
                {
                    existingInvoices,
                    excelParam,
                    retStatus,
                    retMessage
                };

                result = _dbConn.GetDataTableForExcelValidation(
                             "usp_InsertInvoicesExcel_Richemont",
                             param);
            }
            catch (Exception)
            {
                throw;
            }

            return result;
        }
        public DataSet getShipmentRichemontDetailForEDITDOM(string shipmentId)
        {
            List<Pakcingviewmodel> pckList = new List<Pakcingviewmodel>();
            SqlParameter sparam = new SqlParameter("@shipmentid_Guid", shipmentId);
            SqlParameter[] param = { sparam };

            var ds = _dbConn.GetStoreProcedureScalarResult("uspGetShipmentDetailForOpenDetail_Richemont", param);
            var hwabdt = ds.Tables[1];
            hwabdt.Columns.Add("action", typeof(System.String));
            hwabdt.Columns["action"].Expression = "'UPDATE'";
            var dt = ds.Tables[2];
            dt.Columns.Add("dbStatus", typeof(System.String));
            dt.Columns["dbStatus"].Expression = "'inserted'";
            dt.Columns.Add("action", typeof(System.String));
            dt.Columns["action"].Expression = "'UPDATE'";
            return ds;
        }
        public SPResult GetHeaderSilverETF(string DealId)
        {
            SqlParameter DealId1 = new SqlParameter("@dealinid", DealId);

            SqlParameter retStatus1 = new SqlParameter("@retStatus", SqlDbType.VarChar, 25);
            retStatus1.Direction = ParameterDirection.Output;
            SqlParameter retMessage1 = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000);
            retMessage1.Direction = ParameterDirection.Output;

            SqlParameter[] param = { DealId1, retStatus1, retMessage1 };

            // Deconstruct tuple
            var (resultDict, ds) = _dbConn.GetDatasetDictResult("uspGetBarsForAssignPallet_Silver_DealIn_ETF", param);

            var result = new SPResult
            {
                OutputParams = new Dictionary<string, string>
        {
            { "retStatus", Convert.ToString(retStatus1.Value) },
            { "retMessage", Convert.ToString(retMessage1.Value) }
        },
                Data = ds // ds is a DataSet
            };

            return result;
        }
        public DataSet uspGetBarDetailOnConfirmScreen_AssignPallet_Silver_ETF(string DealId)
        {

            SqlParameter DealId1 = new SqlParameter("@dealinid", DealId);

            SqlParameter[] param = { DealId1 };

            ds = _dbConn.GetStoreProcedureScalarResult("uspGetBarDetailOnConfirmScreen_AssignPallet_Silver_ETF", param);

            return ds;
        }
        public Dictionary<string, string> uspInsertAssignPalletDataTempTable_Silver_ETF(Guid dealInId, Guid ETFShipId, string action, DataTable dt)
        {
            var result = new Dictionary<string, string>();
            try
            {

                int addedby = Convert.ToInt16(SessionParam.UserID);

                SqlParameter dealid = new SqlParameter("@dealinid", dealInId);
                SqlParameter EtfshiId = new SqlParameter("@ETFShipmentID", ETFShipId);
                SqlParameter Action1 = new SqlParameter("@Action", action);

                SqlParameter InsertBar = new SqlParameter("@udtPalletAllocation_ETF", dt);
                InsertBar.SqlDbType = SqlDbType.Structured;
                InsertBar.TypeName = "[dbo].[udtPalletAllocation_ETF]";

                SqlParameter Uploadby = new SqlParameter("@addedby", addedby);

                SqlParameter retStatus1 = new SqlParameter("@retStatus", SqlDbType.VarChar, 25);
                retStatus1.Direction = ParameterDirection.Output;
                SqlParameter retMessage1 = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000);
                retMessage1.Direction = ParameterDirection.Output;

                SqlParameter[] param = { InsertBar, dealid, EtfshiId, Uploadby, Action1, retStatus1, retMessage1 };
                result = _dbConn.GetExecuteScalarForInsertETFDeatail("uspInsertAssignPalletDataTempTable_Silver_ETF", param);


            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in ValidateBarDealInETF: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
            }
            return result;
        }
        public Dictionary<string, string> uspConfirmReject_AssignPallet_Silver_ETF(Guid DealId, string Reject_Approve, string Rejected_Remarks)
        {
            var result = new Dictionary<string, string>();
            int Rejectby = Convert.ToInt16(SessionParam.UserID);
            try
            {

                SqlParameter Deald = new SqlParameter("@dealinid", DealId);
                SqlParameter Reject_Approve1 = new SqlParameter("@reject_approve", Reject_Approve);
                SqlParameter Rejected_Remarks1 = new SqlParameter("@rejected_remarks", Rejected_Remarks);
                SqlParameter RejectapprovedBy = new SqlParameter("@reject_approve_by", Rejectby);

                SqlParameter retStatus1 = new SqlParameter("@retStatus", SqlDbType.VarChar, 25);
                retStatus1.Direction = ParameterDirection.Output;
                SqlParameter retMessage1 = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000);
                retMessage1.Direction = ParameterDirection.Output;


                SqlParameter[] param = { Deald, Reject_Approve1, Rejected_Remarks1, RejectapprovedBy, retStatus1, retMessage1 };

                result = _dbConn.GetExecuteScalarForInsertETFDeatailApproved("uspConfirmReject_AssignPallet_Silver_ETF", param);


            }
            catch (Exception ex)
            {

            }
            return result;
        }
        public ETFValidationResponseSilver ValidatePalletAssignment(Guid dealInId, DataTable dt)
        {
            List<PalletValidationResult> results = new List<PalletValidationResult>();
            ETFValidationResponseSilver response = new ETFValidationResponseSilver();

            try
            {
                SqlParameter inputData = new SqlParameter("@InputData", dt);
                inputData.SqlDbType = SqlDbType.Structured;
                inputData.TypeName = "dbo.UDT_PalletAssignValidation_ETFNew";

                SqlParameter retStatus = new SqlParameter("@retStatus", SqlDbType.VarChar, 20);
                retStatus.Direction = ParameterDirection.Output;

                SqlParameter retMessage = new SqlParameter("@retMessage", SqlDbType.VarChar, 500);
                retMessage.Direction = ParameterDirection.Output;

                SqlParameter[] param = {
            new SqlParameter("@dealinid", dealInId),
            inputData,
            retStatus,
            retMessage
        };

                var result = _dbConn.GetExecuteScalarForExcelUploadDO("uspValidatePalletAssignment_ETF", param);

                var ds = result.Item1;
                var status = result.Item2;

                response.ReturnStatus = status["ReturnStatus"];
                response.ReturnMessage = status["Retmessage"];

                if (response.ReturnStatus == "Failed")
                {
                    if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow row in ds.Tables[0].Rows)
                        {
                            results.Add(new PalletValidationResult
                            {
                                barno = row["barno"].ToString(),
                                palletno = row["palletno"].ToString(),
                                weight = row["weight"].ToString(),
                                brandname = row["brandname"].ToString(),
                                Reason = row["Reason"].ToString()
                            });
                        }
                    }

                    response.Results = results;
                }


                else if (response.ReturnStatus == "Success")
                {
                    response.DataTable = ds.Tables[0];
                }
            }
            catch (Exception ex)
            {
                response.ReturnStatus = "Failed";
                response.ReturnMessage = ex.Message;
            }

            return response;
        }
        public Dictionary<string, object> uspCreatePallet_ETF(Guid ETFShipmentID, string PalletNo, int MaxCapacity)
        {
            var result = new Dictionary<string, object>();
            int CreatedBy = Convert.ToInt16(SessionParam.UserID);
            try
            {

                SqlParameter ETFShipID = new SqlParameter("@ETFShipmentID", ETFShipmentID);
                SqlParameter PaletNo = new SqlParameter("@PalletNo", PalletNo);
                SqlParameter MCapacity = new SqlParameter("@BoxCapacity", MaxCapacity);
                SqlParameter Created = new SqlParameter("@CreatedBy", CreatedBy);

                SqlParameter retStatus1 = new SqlParameter("@retStatus", SqlDbType.VarChar, 25);
                retStatus1.Direction = ParameterDirection.Output;
                SqlParameter retMessage1 = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000);
                retMessage1.Direction = ParameterDirection.Output;


                SqlParameter[] param = { ETFShipID, PaletNo, MCapacity, Created, retStatus1, retMessage1 };

                result = _dbConn.GetScalarSilverPalletAddResponse("uspCreatePallet_ETF", param);


            }
            catch (Exception ex)
            {

            }
            return result;
        }
        public Dictionary<string, string> usp_AddShipmentETF(int Brnachid, Guid MF, Guid Custodian, Guid Commodity, Guid SubCommodity)
        {
            var result = new Dictionary<string, string>();
            int CreatedBy = Convert.ToInt16(SessionParam.UserID);
            try
            {

                SqlParameter Brnachid1 = new SqlParameter("@BranchId", Brnachid);
                SqlParameter Custodian1 = new SqlParameter("@CustodianId", Custodian);
                SqlParameter MF1 = new SqlParameter("@MutualFundId", MF);
                SqlParameter Commodity1 = new SqlParameter("@CommodityId", Commodity);
                SqlParameter SubCommodity1 = new SqlParameter("@SubCommodityId", SubCommodity);
                SqlParameter Created = new SqlParameter("@addedby", CreatedBy);

                SqlParameter retStatus1 = new SqlParameter("@retStatus", SqlDbType.VarChar, 25);
                retStatus1.Direction = ParameterDirection.Output;
                SqlParameter retMessage1 = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000);
                retMessage1.Direction = ParameterDirection.Output;


                SqlParameter[] param = { Brnachid1, Custodian1, MF1, Commodity1, SubCommodity1, Created, retStatus1, retMessage1 };

                result = _dbConn.GetExecuteScalarForUDTETF("usp_AddShipmentETF", param);


            }
            catch (Exception ex)
            {

            }
            return result;
        }
        public Dictionary<string, string> usp_DisableShipmentETF(int Brnachid, Guid MF, Guid Custodian, Guid Commodity, Guid SubCommodity)
        {
            var result = new Dictionary<string, string>();
            int CreatedBy = Convert.ToInt16(SessionParam.UserID);
            try
            {

                SqlParameter Brnachid1 = new SqlParameter("@BranchId", Brnachid);
                SqlParameter Custodian1 = new SqlParameter("@CustodianId", Custodian);
                SqlParameter MF1 = new SqlParameter("@MutualFundId", MF);
                SqlParameter Commodity1 = new SqlParameter("@CommodityId", Commodity);
                SqlParameter SubCommodity1 = new SqlParameter("@SubCommodityId", SubCommodity);
                SqlParameter Created = new SqlParameter("@addedby", CreatedBy);

                SqlParameter retStatus1 = new SqlParameter("@retStatus", SqlDbType.VarChar, 25);
                retStatus1.Direction = ParameterDirection.Output;
                SqlParameter retMessage1 = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000);
                retMessage1.Direction = ParameterDirection.Output;


                SqlParameter[] param = { Brnachid1, Custodian1, MF1, Commodity1, SubCommodity1, Created, retStatus1, retMessage1 };

                result = _dbConn.GetExecuteScalarForUDTETF("usp_DisableShipmentETF", param);


            }
            catch (Exception ex)
            {

            }
            return result;
        }
        public List<ShipmentModel.TblSubCommodity> uspSub_CommodityList(string commodityGroup_Guid)
        {
            List<ShipmentModel.TblSubCommodity> listSubCommodity = new List<TblSubCommodity>();
            try
            {
                SqlParameter commodityGroup_Guid1 = new SqlParameter("@commodityGroup_Guid", commodityGroup_Guid);

                SqlParameter[] param = { commodityGroup_Guid1 };

                ds = _dbConn.GetStoreProcedureScalarResult("uspGetSubCommodity_ETF", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listSubCommodity.Add(new ShipmentModel.TblSubCommodity
                    {
                        SubCommodity_Guid = (System.Guid)(dr["SubCommodity_Guid"]),
                        SubCommodity = Convert.ToString(dr["SubCommodity"])
                    });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return listSubCommodity;
        }
        public List<DealOut_SilverPackingList> ValidateSilverBar_DealOut_ETF(Guid ETFShipmentId, DataTable dt)
        {
            List<DealOut_SilverPackingList> results = new List<DealOut_SilverPackingList>();
            try
            {
                SqlParameter ExcelUpload = new SqlParameter("@PackingList", dt);
                ExcelUpload.SqlDbType = SqlDbType.Structured;
                ExcelUpload.TypeName = "[dbo].[udtTblDealoutPackingListSilver]";

                SqlParameter retStatus1 = new SqlParameter("@retStatus", SqlDbType.VarChar, 25);
                retStatus1.Direction = ParameterDirection.Output;
                SqlParameter retMessage1 = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000);
                retMessage1.Direction = ParameterDirection.Output;

                SqlParameter[] param = {
                  new SqlParameter("@ETFShipmentID", ETFShipmentId),
                  ExcelUpload,
                   retStatus1,
                   retMessage1
                  };

                Console.WriteLine($"Calling SP with ETFShipmentID: {ETFShipmentId}");
                Console.WriteLine($"Excel data row count: {dt.Rows.Count}");

                var result = _dbConn.GetExecuteScalarForExcelUploadDO("usp_getpackinglistfordealoutSilver_ETF", param);
                var ds = result.Item1; // DataSet
                var statusMessages = result.Item2; // Dictionary<string, string>

                if (ds != null)
                {
                    Console.WriteLine($"DataSet returned. Table count: {ds.Tables.Count}");
                    if (ds.Tables.Count > 0)
                    {
                        Console.WriteLine($"First table row count: {ds.Tables[0].Rows.Count}");
                        if (ds.Tables[0].Rows.Count == 0)
                        {
                            Console.WriteLine("No rows returned from stored procedure.");
                        }
                        else
                        {
                            foreach (DataRow row in ds.Tables[0].Rows)
                            {
                                try
                                {
                                    results.Add(new DealOut_SilverPackingList
                                    {
                                        ETFShipmentID = row["ETFShipmentID"].ToString(),
                                        rackid = row["rackid"].ToString(),
                                        PalletId = row["palletid"].ToString(),
                                        ETFPackingListID = row["ETFPackingListID"].ToString(),
                                        brandname = row["brandname"].ToString(),
                                        mawbno = row["mawbno"].ToString(),
                                        invoiceno = row["invoiceno"].ToString(),
                                        barno = row["Barno"].ToString(),
                                        Rackno = row["Rackno"].ToString(),
                                        boxnumber = row["boxnumber"].ToString(),
                                        isProblematic = Convert.ToBoolean(row["isProblematic"]),
                                        Problem = row["Problem"]?.ToString(),
                                        weight = Convert.ToDecimal(row["weight"])

                                    });
                                }
                                catch (Exception rowEx)
                                {
                                    Console.WriteLine($"Error processing row: {rowEx.Message}");
                                    Console.WriteLine($"Row data: {string.Join(", ", row.ItemArray)}");
                                }
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("DataSet contains no tables.");
                    }
                }
                else
                {
                    Console.WriteLine("Null DataSet returned from stored procedure.");
                }

                // You can use statusMessages here if needed
                Console.WriteLine($"Return Status: {statusMessages["ReturnStatus"]}");
                Console.WriteLine($"Return Message: {statusMessages["Retmessage"]}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in ValidateBarDealInETF: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
            }

            return results;
        }
    }
}
