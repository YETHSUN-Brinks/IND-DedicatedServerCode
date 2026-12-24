using ShipmentDAL;
using ShipmentDAL.Repository;
using ShipmentModel;
using ShipmentModel.ShipDetailModel;
using ShipmentModel.ViewModel;
using System.Collections.Generic;
using System.Data;

namespace ShipmentBAL
{
    public class MasterDataInfo
    {
        public DataAccess _dbConn;
        public MasterRepository _Data;
        public MasterDataInfo()
        {
            _dbConn = new DataAccess();
            _Data = new MasterRepository(_dbConn);
        }

        #region CustomerMaster
        public List<ShipmentModel.CustomerMasterViewModel> getCustomerMasterDetails(CustomerMasterViewModel cmd)
        {
            var result = _Data.getCustomerMasterDetails(cmd);
            return result;
        }

        public string InsertCustomerMasterData(CustomerMasterViewModel obj)
        {
            var result = _Data.InsertCustomerMasterData(obj);
            return result;
        }

        #endregion

        #region User
        public List<ShipmentModel.UserMaster> getUserDetails(UserMaster cmd)
        {
            var result = _Data.GetUserDetails(cmd);
            return result;
        }
        public List<ShipmentModel.CustomerUserMaster> getCustomerUserDetails(CustomerUserMaster cmd)
        {
            var result = _Data.GetCustomerUserDetails(cmd);
            return result;
        }
        public List<ShipmentModel.GroupPermissionMaster> getGroupPermissionDetails(GroupPermissionMaster obj)
        {
            var result = _Data.getGroupPermissionDetails(obj);
            return result;
        }
        public List<ShipmentModel.GroupMaster> getGroupDetails(GroupMaster cmd)
        {
            var result = _Data.GetGroupDetails(cmd);
            return result;
        }

        public DataSet getGroupDetailsEdit(GroupMaster cmd)
        {
            var result = _Data.GetGroupDetailsEdit(cmd);
            return result;
        }

        public List<ShipmentModel.PageMaster> getPageDetails(PageMaster cmd)
        {
            var result = _Data.GetPageDetails(cmd);
            return result;
        }

        public GroupPermissionViewModel getGroupPageList(int? pageID, int? groupID)
        {
            var result = _Data.getGroupPageList(pageID, groupID);
            return result;
        }
        public List<ShipmentModel.PermssionModel> getPermissionDetails(PermssionModel cmd)
        {
            var result = _Data.GetPermissionDetails(cmd);
            return result;
        }

        public DataSet getPageDetailsEdit(PageMaster cmd)
        {
            var result = _Data.GetPageDetailsEdit(cmd);
            return result;
        }

        public List<BranchList_ViewModel> getBranchList()
        {
            var result = _Data.GetBranchList();
            return result;
        }
        public List<BranchList_ViewModel> getBranchListByCountry(string Country_Guid)
        {
            var result = _Data.GetBranchListByCountry(Country_Guid);
            return result;
        }

        public List<PagePermissionMaster> getPermissionList()
        {
            var result = _Data.GetPermissionList();
            return result;
        }

        public Dictionary<string, string> InsertUpdateUser(UserMaster obj)
        {
            var result = _Data.InsertUpdateUser(obj);
            return result;
        }

        public Dictionary<string, string> InsertUpdateColomnAccess(UserMaster obj)
        {
            var result = _Data.InsertUpdateColomnAccess(obj);
            return result;
        }

        public string InsertUpdateCustomerUser(CustomerUserMaster obj)
        {
            var result = _Data.InsertUpdateCustomerUser(obj);
            return result;
        }

        public Dictionary<string, string> InsertUpdateGroup(GroupMaster obj)
        {
            var result = _Data.InsertUpdateGroup(obj);
            return result;
        }

        public Dictionary<string, string> InsertUpdatePage(PageMaster obj, DataTable dt)
        {
            var result = _Data.InsertUpdatePage(obj, dt);
            return result;
        }

        public Dictionary<string, string> InsertUpdateGroupPermission(DataTable permissionList, int PageID, int GroupID)
        {
            var result = _Data.InsertUpdateGroupPermission(permissionList, PageID, GroupID);
            return result;
        }

        public Dictionary<string, string> InsertUpdatePermission(PermssionModel obj)
        {
            var result = _Data.InsertUpdatePermission(obj);
            return result;
        }

        public List<ShipmentModel.GroupMaster> GetGroupList()
        {
            var result = _Data.GetGroupList();
            return result;
        }

        public List<ShipmentModel.PageMaster> GetPageList()
        {
            var result = _Data.GetPageList();
            return result;
        }
        #endregion

        #region -----------Customer--------------
        public List<ShipmentModel.CustomerViewModel> getCustomerDetails(CustomerViewModel cmd)
        {
            var result = _Data.GetCustomerDetails(cmd);
            return result;
        }

        public string InsertCustomerData(CustomerViewModel obj)
        {
            var result = _Data.InsertCustomerData(obj);
            return result;
        }
        public CustomerViewModel GetCurrentCustomerDetails(CustomerViewModel obj)
        {
            CustomerViewModel data = new CustomerViewModel();
            data = _Data.GetCurrentCustomerDetails(obj);
            return data;
        }
        
        public List<SiteViewModel> GetSiteCodeList(string CityName, string SiteName)
        {
            var result = _Data.GetSiteCodeList(CityName, SiteName);
            return result;
        }
        #endregion

        #region-----------Email Mapping -------------------------
        public List<ShipmentModel.EmailMappingGridList> getMappingGridList(EmailMappingGridList cmd)
        {
            var result = _Data.GetMappingGridList(cmd);
            return result;
        }
        public List<EmailMappingEmailType> GetEmailTypeList(int EmailType)
        {
            return _Data.GetEmailTypeList(EmailType);
        }
        public List<EmailMappingEmailGroup> GetEmailGroupList()
        {
            return _Data.GetEmailGroupList();
        }
        public List<EmailMappingEmailSendOption> GetEmailSendOptionList()
        {
            return _Data.GetEmailSendOptionList();
        }
        public DataSet GetEmailMappingNewEmailDetails(string EmailTypeId, string EmailGroupId)
        {
            return _Data.GetEmailMappingNewEmailDetails(EmailTypeId, EmailGroupId);
        }
        public string SaveEmailMappingData(int EmailTypeId, int EmailGroupId, DataTable EmailMappingList, int UserId)
        {
            return _Data.SaveEmailMappingData(EmailTypeId, EmailGroupId, EmailMappingList, UserId);
        }
        public List<EmailMappingAllMailDetailList> GetAllEmailMappingList()
        {
            return _Data.GetAllEmailMappingList();
        }
        #endregion

        #region -----------AuthorizePerson--------------
        public List<ShipmentModel.AuthorizePersonViewModel> getAuthorizePersonDetails(AuthorizePersonViewModel cmd)
        {
            var result = _Data.GetAuthorizePersonDetails(cmd);
            return result;
        }

        public string InsertAuthorizePersonData(AuthorizePersonViewModel obj)
        {
            var result = _Data.InsertAuthorizePersonData(obj);
            return result;
        }

        public List<Customer_ViewModel> GetCustomerList(string CustomerName, string CustomerCity)
        {
            var result = _Data.GetCustomerList(CustomerName, CustomerCity);
            return result;
        }

        #endregion

        #region -----------Country--------------
        public List<ShipmentModel.COUNTRYViewModel> getCountryDetails(COUNTRYViewModel cmd)
        {
            var result = _Data.GetCountryDetails(cmd);
            return result;
        }

        public string InsertCountryData(COUNTRYViewModel obj)
        {
            var result = _Data.InsertCountryData(obj);
            return result;
        }

        #endregion

        //public List<ShipmentModel.CountryViewModel> GetCountry()
        //{
        //    var result = _Data.GetCountry();
        //    return result;
        //}

        public List<ShipmentModel.StateViewModel> GetState(string Country_Guid)
        {
            var result = _Data.GetState(Country_Guid);
            return result;
        }
        public List<ShipmentModel.StateViewModel> GetStateDOM(string Country_Guid)
        {
            var result = _Data.GetStateDOM(Country_Guid);
            return result;
        }
        public List<ShipmentModel.CityViewModel> GetCity(string State_Guid)
        {
            var result = _Data.GetCity(State_Guid);
            return result;
        }

        #region -----------State--------------

        public List<ShipmentModel.StateViewModel> getStateDetails(StateViewModel cmd)
        {
            var result = _Data.GetStateDetails(cmd);
            return result;
        }

        public string InsertStateData(StateViewModel obj)
        {
            var result = _Data.InsertStateData(obj);
            return result;
        }

        #endregion

        #region -----------City--------------

        public List<ShipmentModel.CITYViewModel> getCityDetails(CITYViewModel cmd)
        {
            var result = _Data.GetCityDetails(cmd);
            return result;
        }

        public string InsertCityData(CITYViewModel obj)
        {
            var result = _Data.InsertCityData(obj);
            return result;
        }


        #endregion

        #region----------------Flight-------------
        public List<ShipmentModel.FlightViewModel> getFlightDetails(FlightViewModel cmd)
        {
            var result = _Data.GetFlightDetails(cmd);
            return result;
        }

        public List<ShipmentModel.CountryViewModel> GetCountry()
        {
            var result = _Data.GetCountry();
            return result;
        }

        public List<ShipmentModel.AirPortViewModel> GetAirport(string country_guid)
        {
            var result = _Data.GetAirport(country_guid);
            return result;
        }

        public List<ShipmentModel.AirPortViewModel> GetAirportByCountry(string country_guid)
        {
            var result = _Data.GetAirportByCountry(country_guid);
            return result;
        }

        public List<ShipmentModel.AirLineViewModel> GetAirLine()
        {
            var result = _Data.GetAirLine();
            return result;
        }

        public List<ShipmentModel.CityViewModel> GetFromCity(string airport_guid)
        {
            var result = _Data.GetFromCity(airport_guid);
            return result;
        }

        public List<ShipmentModel.CityViewModel> GetToCity(string airport_guid)
        {
            var result = _Data.GetToCity(airport_guid);
            return result;
        }


        public string InsertFlightDetail(FlightViewModel obj)
        {
            var result = _Data.InsertFlightDetail(obj);
            return result;
        }

        #endregion


        #region---------NoteSeries----------
        public List<ShipmentModel.NoteSeriesViewModel> getNoteSeries(NoteSeriesViewModel cmd)
        {
            var result = _Data.GetNoteSeries(cmd);
            return result;
        }

        public List<ShipmentModel.DenominationViewModel> GetDenomination()
        {
            var result = _Data.GetDenomination();
            return result;
        }

        public string InsertNoteSeriesData(NoteSeriesViewModel obj)
        {
            var result = _Data.InsertNoteSeriesData(obj);
            return result;
        }
        #endregion


        #region---------NoteIssuingBank--------
        public List<ShipmentModel.NoteIssuingBankViewModel> getNoteIssuingBank(NoteIssuingBankViewModel cmd)
        {
            var result = _Data.GetNoteIssuingBank(cmd);
            return result;
        }

        //public List<ShipmentModel.CurrencyViewModel> GetCurrency()
        //{
        //    var result = _Data.GetCurrency();
        //    return result;
        //}

        public string InsertNoteIssuingBankData(NoteIssuingBankViewModel obj)
        {
            var result = _Data.InsertNoteIssuingBankData(obj);
            return result;
        }

        #endregion

        #region---------Denomination--------
        public List<ShipmentModel.DenominationViewModel> getDenomination(DenominationViewModel cmd)
        {
            var result = _Data.GetDenomination(cmd);
            return result;
        }

        public List<ShipmentModel.CurrencyViewModel> GetCurrency()
        {
            var result = _Data.GetCurrency();
            return result;
        }

        public List<ShipmentModel.LanguageViewModel> GetLanguage()
        {
            var result = _Data.GetLanguage();
            return result;
        }

        public string InsertDenominationData(DenominationViewModel obj)
        {
            var result = _Data.InsertDenominationData(obj);
            return result;
        }

        #endregion

        #region---------Commodity-----------------------
        public List<ShipmentModel.CommodityModel> getCommodity(CommodityModel cmd)
        {
            var result = _Data.GetCommodity(cmd);
            return result;
        }

        public string InsertCommdodityData(CommodityModel obj)
        {
            var result = _Data.InsertCommodityData(obj);
            return result;
        }

        public List<ShipmentModel.ShipDetailModel.CommodityTypeViewModel> GetNewCommodityType(string commoditygroup_Guid)
        {
            var result = _Data.GetNewCommodityType(commoditygroup_Guid);
            return result;
        }



        public List<ShipmentModel.GlobalCommodityViewModel> GetGlobalCommodity()
        {
            var result = _Data.GetGlobalCommodity();
            return result;
        }

        public List<ShipmentModel.RefineryViewModel> GetRefinery()
        {
            var result = _Data.GetRefinery();
            return result;
        }
        #endregion

        #region---------CommodityUOM-----------------------
        public List<ShipmentModel.CommodityUOMViewModel> getCommodityUOM(CommodityUOMViewModel cmd)
        {
            var result = _Data.GetCommodityUOM(cmd);
            return result;
        }

        public string InsertCommdodityUOMData(CommodityUOMViewModel obj)
        {
            var result = _Data.InsertCommodityUOMData(obj);
            return result;
        }
        #endregion

        #region-------Commodity Group---------

        public List<ShipmentModel.ShipDetailModel.CommodityGroupBaseUOMView> GetCommodityGroupBaseUOM()
        {
            var result = _Data.GetNewCommodityBaseUOM();
            return result;
        }
        public List<ShipmentModel.ShipDetailModel.CommodityGroupViewModel> getCommodityGroup(ShipmentModel.ShipDetailModel.CommodityGroupViewModel cmd)
        {
            var result = _Data.GetCommodityGroup(cmd);
            return result;
        }

        public string InsertCommdodityGroupData(ShipmentModel.ShipDetailModel.CommodityGroupViewModel obj)
        {
            var result = _Data.InsertCommodityGroupData(obj);
            return result;
        }


        #endregion

        #region----Commodity Type.........
        public List<ShipmentModel.ShipDetailModel.CommodityTypeViewModel> getCommodityType(CommodityTypeViewModel cmd)
        {
            var result = _Data.GetCommodityType(cmd);
            return result;
        }

        public string InsertCommdodityTypeData(CommodityTypeViewModel obj)
        {
            var result = _Data.InsertCommodityTypeData(obj);
            return result;
        }

        public List<CommodityTypeSearch> SearchOwnerShipDetails(CommodityTypeSearch obj)
        {
            var result = _Data.SearchCommodityTypeDetails(obj);
            return result;
        }

        #endregion

        #region----------Currency-----------
        public List<ShipmentModel.CurrencyViewModel> getCurrency(CurrencyViewModel cmd)
        {
            var result = _Data.GetCurrency(cmd);
            return result;
        }

        public string InsertCurrencyData(CurrencyViewModel obj)
        {
            var result = _Data.InsertCurrencyData(obj);
            return result;
        }

        #endregion

        #region----------Package Type-----------
        public List<ShipmentModel.PackageTypeViewModel> getPackageType(PackageTypeViewModel cmd)
        {
            var result = _Data.GetPackageType(cmd);
            return result;
        }

        public string InsertPackageTypeData(PackageTypeViewModel obj)
        {
            var result = _Data.InsertPackageTypeData(obj);
            return result;
        }

        #endregion

        #region----Refinery.........
        public List<ShipmentModel.RefineryViewModel> getRefinery(RefineryViewModel cmd)
        {
            var result = _Data.GetRefinery(cmd);
            return result;
        }

        public List<ShipmentModel.CountryViewModel> GetCountrylists()
        {
            var result = _Data.GetConutryList();
            return result;
        }

        public string InsertRefineryData(RefineryViewModel obj)
        {
            var result = _Data.InsertRefineryData(obj);
            return result;
        }



        #endregion

        #region----BrinksSite-----------------
        public List<ShipmentModel.BrinksSiteViewModel> GetBrinksSite(BrinksSiteViewModel cmd)
        {
            var result = _Data.GetBrinksSite(cmd);
            return result;
        }
        public string InsertSiteData(BrinksSiteViewModel brinksSiteViewModel)
        {
            var result = _Data.InsertSiteData(brinksSiteViewModel);
            return result;
        }

        public List<CityViewModel> GetCitiesByCountry(string strCountryGuid)
        {
            var result = _Data.GetCitiesByCountry(strCountryGuid);
            return result;
        }

        public List<ShipmentModel.BrinksSiteViewModel> GetBrinksSiteMaster(BrinksSiteViewModel cmd)
        {
            var result = _Data.GetBrinksSiteMaster(cmd);
            return result;
        }
        #endregion

        #region----Vault-----------------
        public List<ShipmentModel.VaultViewModel> GetVault(VaultViewModel cmd)
        {
            var result = _Data.GetVault(cmd);
            return result;
        }
        #endregion

        #region----Area-----------------
        public List<ShipmentModel.AreaViewModel> getArea(AreaViewModel cmd)
        {
            var result = _Data.GetArea(cmd);
            return result;
        }

        //public List<ShipmentModel.VaultViewModel> GetVault()
        //{
        //    var result = _Data.GetVault();
        //    return result;
        //}

        public List<ShipmentModel.VaultViewModel> GetVault(string site_guid)
        {
            var result = _Data.GetVault(site_guid);
            return result;
        }

        public List<ShipmentModel.BrinksSiteViewModel> GetSite()
        {
            var result = _Data.GetSite();
            return result;
        }


        public string InsertAreaData(AreaViewModel obj)
        {
            var result = _Data.InsertAreaData(obj);
            return result;
        }



        #endregion

        #region----Position-----------------
        public List<ShipmentModel.PositionViewModel> getPosition(PositionViewModel cmd)
        {
            var result = _Data.GetPosition(cmd);
            return result;
        }

        public List<ShipmentModel.VaultViewModel> GetArea()
        {
            var result = _Data.GetArea();
            return result;
        }

        public string InsertPositionData(PositionViewModel obj)
        {
            var result = _Data.InsertPositionData(obj);
            return result;
        }

        #endregion

        #region----Stack-----------------
        public List<ShipmentModel.StackViewModel> getStack(StackViewModel cmd)
        {
            var result = _Data.GetStack(cmd);
            return result;
        }

        public List<ShipmentModel.PositionViewModel> GetPosition()
        {
            var result = _Data.GetPosition();
            return result;
        }

        public string InsertStackData(StackViewModel obj)
        {
            var result = _Data.InsertStackData(obj);
            return result;
        }

        #endregion

        #region ------------CUSTOMER GROUP MASTER------------
        public string InsertCustomerGroupMaster(CustomerGroupModel customerGroupModelObj)
        {
            return _Data.InsertCustomerGroupMaster(customerGroupModelObj);

        }
        public List<CustomerGroupModel> GetCustomerGroupMasterList(CustomerGroupModel customerGroupModelObj = null)
        {
            if (customerGroupModelObj == null)
            {
                customerGroupModelObj = new CustomerGroupModel();
            }
            return _Data.GetCustomerGroupMasterList(customerGroupModelObj);
        }
        public List<CustomerGroupModel> GetCustomerGroupList()
        {
            var result = _Data.GetCustomerGroupList();
            return result;
        }
        //Developed by Snehal Pawar on 11 Nove 2022
        public List<CustomerGroupModel> GetCustomerGroupListNew()
        {
            var result = _Data.GetCustomerGroupListNew();
            return result;
        }
        public List<FTWZMasterModel> GetFTWZMasterList()
        {
            var result = _Data.GetFTWZMasterList();
            return result;
        }
        #endregion

        public EmailViewModel uspGetEmailIdsFor_WeightDiff(EmailViewModel model)
        {
            var result = _Data.uspGetEmailIdsFor_WeightDiff(model);
            return result;
        }

        public List<ShipmentModel.VaultTransfer.TblBranch> GetBranchByCountry(string branchId, string Country_Guid)
        {
            var result = _Data.GetBranchByCountry(branchId, Country_Guid);
            return result;
        }

        public List<MonthMasterViewModel> GetMonthMasterList(int year)
        {
            var result = _Data.GetMonthMasterList(year);
            return result;
        }
        public List<YearMasterViewModel> GetYearMasterList()
        {
            var result = _Data.GetYearMasterList();
            return result;
        }
        public List<ShipmentModel.UserViewModel> GetUserlists()
        {
            var result = _Data.GetUserList();
            return result;
        }
        public List<ColomnListViewModel> getColomnList()
        {
            var result = _Data.GetColomnList();
            return result;
        }
        public List<ShipmentModel.ColomnPermissionMaster> getColomnPermissionDetails()
        {
            var result = _Data.getColomnPermissionDetails();
            return result;
        }
        public List<ShipmentModel.ColomnPermissionMaster> getColomnDetails(ColomnPermissionMaster cmd)
        {
            var result = _Data.GetColomnDetails(cmd);
            return result;
        }

    }
}
