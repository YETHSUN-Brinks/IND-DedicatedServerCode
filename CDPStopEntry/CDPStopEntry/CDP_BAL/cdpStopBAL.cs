using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using CDPStopEntry.Models;
using CDPStopEntry.CDP_DAL;
using System.Data;
using System.IO;
using System.Drawing;
using System.Text;
using System.Data.SqlClient;
using System.Configuration;

namespace CDPStopEntry.CDP_BAL
{
    public class cdpStopBAL
    {
        public List<branch> getBranchListBAL(string branchids)
        {
            List<branch> brList = new List<branch>();
            cdpStopDAL objDAL = new cdpStopDAL();
            try
            {
                string spName = "CIT_GetBranch_MVC";
                string param = "branchids";
                DataSet ds = objDAL.getBranchDataDAL(spName, param, branchids);
                if (ds.Tables.Count != 0)
                {
                    DataTable dt = ds.Tables[0];
                    brList = (from DataRow row in dt.Rows
                                    select new branch()
                                    {
                                        branchid = Convert.ToInt32(string.IsNullOrEmpty(row["branchid"].ToString()) ? "-1" : row["branchid"].ToString()),
                                        branchname = string.IsNullOrEmpty(row["branchname"].ToString()) ? "-1" : row["branchname"].ToString()
                                    }).ToList();
                }
                //errorLogging.logError("CDPStopPage getBranchListBAL Success");
                return brList;
        }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStopPage getBranchListBAL Error : " + ex.Message);
                return brList;
            }
}
        public List<billingCustomer> getcustomerListBAL(string branchids)
        {
            List<billingCustomer> brList = new List<billingCustomer>();
            cdpStopDAL objDAL = new cdpStopDAL();
            try
            {
                string spName = "CIT_GetBillingCustomer_MVC";
                string param = "branchids";
                DataSet ds = objDAL.getBranchDataDAL(spName, param, branchids);
                if (ds.Tables.Count != 0)
                {
                    DataTable dt = ds.Tables[0];
                    brList = (from DataRow row in dt.Rows
                                    select new billingCustomer()
                                    {
                                        billtocustomerid = Convert.ToInt32(string.IsNullOrEmpty(row["billtocustomerid"].ToString()) ? "-1" : row["billtocustomerid"].ToString()),
                                        billtocustomer = string.IsNullOrEmpty(row["billtocustomer"].ToString()) ? "-1" : row["billtocustomer"].ToString()
                                    }).ToList();
                }
               // errorLogging.logError("CDPStopPage getcustomerListBAL Success");
                return brList;
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStopPage getcustomerListBAL Error : " + ex.Message);
                return brList;
            }
        }
        public List<billingCustomer> getBillToCustomer()
        {
            List<billingCustomer> brList = new List<billingCustomer>();
            cdpStopDAL objDAL = new cdpStopDAL();
            try
            {
                string spName = "SprC_FetchBillToCust";
                DataSet ds = objDAL.getBranchCustomerList(spName);
                if (ds.Tables.Count != 0)
                {
                    DataTable dt = ds.Tables[0];
                    brList = (from DataRow row in dt.Rows
                              select new billingCustomer()
                              {
                                  billtocustomerid = Convert.ToInt32(string.IsNullOrEmpty(row["billtocustomerid"].ToString()) ? "-1" : row["billtocustomerid"].ToString()),
                                  billtocustomer = string.IsNullOrEmpty(row["billtocustomer"].ToString()) ? "-1" : row["billtocustomer"].ToString()
                              }).ToList();
                }
                // errorLogging.logError("CDPStopPage getcustomerListBAL Success");
                return brList;
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStopPage getcustomerListBAL Error : " + ex.Message);
                return brList;
            }
        }
        public List<dailyRunRoute> getRunRouteListBAL(string currentDate, string branchids)
        {
            List<dailyRunRoute> brList = new List<dailyRunRoute>();
            cdpStopDAL objDAL = new cdpStopDAL();
            //string currentDate = DateTime.Now.ToString("dd-mm-yy");
            try
            {
                string spName = "CIT_GetDailyRunRoute_MVC";
                errorLogging.logError("CDPStopPage getRunRouteListBAL Date ", currentDate);
                DataSet ds = objDAL.getRunRouteDataDAL(spName, currentDate, branchids);
                if (ds.Tables.Count != 0)
                {
                    DataTable dt = ds.Tables[0];
                    if (dt.Rows.Count > 0)
                    {
                        brList = (from DataRow row in dt.Rows
                                  select new dailyRunRoute()
                                  {
                                      dailyrunid = string.IsNullOrEmpty(row["dailyrunid"].ToString()) ? "-1" : row["dailyrunid"].ToString(),
                                      routeno = string.IsNullOrEmpty(row["routeno"].ToString()) ? "-1" : row["routeno"].ToString()
                                  }).ToList();
                    }
                    errorLogging.logError("CDPStopPage getRunRouteListBAL RowsCount - ", ds.Tables[0].Rows.Count.ToString());
                }
                errorLogging.logError("CDPStopPage getRunRouteListBAL Success - ", ds.Tables[0].Rows.Count.ToString());
                return brList;
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStopPage getRunRouteListBAL Error : " + ex.Message);
                return brList;
            }
        }

        public List<serviceCustomer> getServiceCustomerListBAL(string billtocustomerid)
        {
            List<serviceCustomer> brList = new List<serviceCustomer>();
            cdpStopDAL objDAL = new cdpStopDAL();
            try
            {
                string spName = "CIT_GetServiceCustomer_MVC";
                string param = "billtocustomerid";
                DataSet ds = objDAL.getBranchDataDAL(spName, param, billtocustomerid);
                if (ds.Tables.Count != 0)
                {
                    DataTable dt = ds.Tables[0];
                    brList = (from DataRow row in dt.Rows
                              select new serviceCustomer()
                              {
                                  customerid = Convert.ToInt32(string.IsNullOrEmpty(row["customerid"].ToString()) ? "-1" : row["customerid"].ToString()),
                                  customername = string.IsNullOrEmpty(row["customername"].ToString()) ? "-1" : row["customername"].ToString()
                              }).ToList();
                }
                errorLogging.logError("CDPStopPage getServiceCustomerListBAL Success");
                return brList;
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStopPage getServiceCustomerListBAL Error : " + ex.Message);
                return brList;
            }
        }
        public List<serviceCustomer> getServiceCustomerListATM(string branchId, string billtocustomerId)
        {
            List<serviceCustomer> brList = new List<serviceCustomer>();
            cdpStopDAL objDAL = new cdpStopDAL();
            try
            {
                string spName = "SprC_FetchServiceCustomer";
                DataSet ds = objDAL.getCustomerListATM(spName, branchId, billtocustomerId);
                if (ds.Tables.Count != 0)
                {
                    DataTable dt = ds.Tables[0];
                    brList = (from DataRow row in dt.Rows
                              select new serviceCustomer()
                              {
                                  customerid = Convert.ToInt32(string.IsNullOrEmpty(row["customerid"].ToString()) ? "-1" : row["customerid"].ToString()),
                                  customername = string.IsNullOrEmpty(row["customername"].ToString()) ? "-1" : row["customername"].ToString()
                              }).ToList();
                }
                errorLogging.logError("CDPStopPage getServiceCustomerListATM Success");
                return brList;
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStopPage getServiceCustomerListATM Error : " + ex.Message);
                return brList;
            }
        }
        public List<FeederBranch> getFeederBranchATM(string branchId, string billtocustomerId, string customerId)
        {
            List<FeederBranch> brList = new List<FeederBranch>();
            cdpStopDAL objDAL = new cdpStopDAL();
            try
            {
                string spName = "GetFeederBrnachs";
                DataSet ds = objDAL.getFeederBranchListATM(spName, branchId, billtocustomerId, customerId);
                if (ds.Tables.Count != 0)
                {
                    DataTable dt = ds.Tables[0];
                    brList = (from DataRow row in dt.Rows
                              select new FeederBranch()
                              {
                                  FeederBranchId = Convert.ToInt32(string.IsNullOrEmpty(row["FeederBranchId"].ToString()) ? "-1" : row["FeederBranchId"].ToString()),
                                  FeederBranchName = string.IsNullOrEmpty(row["FeederBranchName"].ToString()) ? "-1" : row["FeederBranchName"].ToString()
                              }).ToList();
                }
                errorLogging.logError("CDPStopPage getServiceCustomerListBAL Success");
                return brList;
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStopPage getServiceCustomerListBAL Error : " + ex.Message);
                return brList;
            }
        }
        public List<servicePickup> getServiceTypeATM()
        {
            List<servicePickup> brList = new List<servicePickup>();
            cdpStopDAL objDAL = new cdpStopDAL();
            try
            {
                string spName = "sp_getservicetype";
                DataSet ds = objDAL.getServiceListATM(spName);
                if (ds.Tables.Count != 0)
                {
                    DataTable dt = ds.Tables[0];
                    brList = (from DataRow row in dt.Rows
                              select new servicePickup()
                              {
                                  servicetype = string.IsNullOrEmpty(row["servicetype"].ToString()) ? "-1" : row["servicetype"].ToString(),
                                  servicetypeid = string.IsNullOrEmpty(row["servicetypeid"].ToString()) ? "-1" : row["servicetypeid"].ToString()
                              }).ToList();
                }
                errorLogging.logError("CDPStopPage getServiceCustomerListBAL Success");
                return brList;
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStopPage getServiceCustomerListBAL Error : " + ex.Message);
                return brList;
            }
        }

        public List<servicePickup> getServiceTypeCheque()
        {
            List<servicePickup> brList = new List<servicePickup>();
            cdpStopDAL objDAL = new cdpStopDAL();
            try
            {
                string spName = "CIT_GetChequePickupServiceType_MVC";
                DataSet ds = objDAL.getServiceListCheque(spName);
                if (ds.Tables.Count != 0)
                {
                    DataTable dt = ds.Tables[0];
                    brList = (from DataRow row in dt.Rows
                              select new servicePickup()
                              {
                                  servicetype = string.IsNullOrEmpty(row["servicetype"].ToString()) ? "-1" : row["servicetype"].ToString(),
                                  servicetypeid = string.IsNullOrEmpty(row["servicetypeid"].ToString()) ? "-1" : row["servicetypeid"].ToString()
                              }).ToList();
                }
                errorLogging.logError("CDPStopPage getServiceCustomerListBAL Success");
                return brList;
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStopPage getServiceCustomerListBAL Error : " + ex.Message);
                return brList;
            }
        }

        public searchCdpStop_new getCDPStopListBAL(searchCdpStop_new cdp)
        {
            List<cdpStopList> brList = new List<cdpStopList>();
            cdpStopDAL objDAL = new cdpStopDAL();
            try
            {
                string spName = "CIT_GetRouteStop_MVC_new";
                DataSet ds = objDAL.getServiceCustomerListDAL_new(cdp, spName);
                if (ds.Tables.Count != 0)
                {
                    DataTable dt = ds.Tables[0];
                    brList = (from DataRow row in dt.Rows
                              select new cdpStopList()
                              {
                                  stopid = string.IsNullOrEmpty(row["stopid"].ToString()) ? "" : row["stopid"].ToString(),
                                  dailyrunstopid = string.IsNullOrEmpty(row["dailyrunstopid"].ToString()) ? "" : row["dailyrunstopid"].ToString(),
                                  rundate = string.IsNullOrEmpty(row["rundate"].ToString()) ? "-1" : row["rundate"].ToString(),
                                  servicetype = string.IsNullOrEmpty(row["servicetype"].ToString()) ? "" : row["servicetype"].ToString(),
                                  srvicetypeid = string.IsNullOrEmpty(row["srvicetypeid"].ToString()) ? "" : row["srvicetypeid"].ToString(),
                                  drservicetypeid = string.IsNullOrEmpty(row["drservicetypeid"].ToString()) ? "" : row["drservicetypeid"].ToString(),
                                  nil_servicetypeid = string.IsNullOrEmpty(row["nil_servicetypeid"].ToString()) ? "" : row["nil_servicetypeid"].ToString(),
                                  no_servicetypeid = string.IsNullOrEmpty(row["no_servicetypeid"].ToString()) ? "" : row["no_servicetypeid"].ToString(),
                                  routeno = string.IsNullOrEmpty(row["routeno"].ToString()) ? "" : row["routeno"].ToString(),
                                  stopname = string.IsNullOrEmpty(row["stopname"].ToString()) ? "" : row["stopname"].ToString(),
                                  pickupamount = string.IsNullOrEmpty(row["pickupamount"].ToString()) ? "" : row["pickupamount"].ToString(),
                                  pickuptype = string.IsNullOrEmpty(row["pickuptype"].ToString()) ? "" : row["pickuptype"].ToString(),
                                  pickuptypenew = string.IsNullOrEmpty(row["pickuptypenew"].ToString()) ? "" : row["pickuptypenew"].ToString(),
                                  statusid = string.IsNullOrEmpty(row["statusid"].ToString()) ? "" : row["statusid"].ToString(),
                                  addedit = string.IsNullOrEmpty(row["addedit"].ToString()) ? "" : row["addedit"].ToString(),
                                  depslipno = string.IsNullOrEmpty(row["depslipno"].ToString()) ? "" : row["depslipno"].ToString(),
                                  billtocustomerid = string.IsNullOrEmpty(row["billtocustomerid"].ToString()) ? "" : row["billtocustomerid"].ToString(),
                                  stopclientcodeid = string.IsNullOrEmpty(row["stopclientcodeid"].ToString()) ? "" : row["stopclientcodeid"].ToString(),
                                  customer = string.IsNullOrEmpty(row["customer"].ToString()) ? "" : row["customer"].ToString(),
                                  billingcustomer = string.IsNullOrEmpty(row["billingcustomer"].ToString()) ? "" : row["billingcustomer"].ToString(),
                                  stopdesc = string.IsNullOrEmpty(row["stopdesc"].ToString()) ? "" : row["stopdesc"].ToString(),
                                  dailyrunid = string.IsNullOrEmpty(row["dailyrunid"].ToString()) ? "" : row["dailyrunid"].ToString(),
                                  arrivaltime = string.IsNullOrEmpty(row["arrivaltime"].ToString()) ? "" : row["arrivaltime"].ToString(),
                                  departuretime = string.IsNullOrEmpty(row["departuretime"].ToString()) ? "" : row["departuretime"].ToString(),
                                  km = string.IsNullOrEmpty(row["km"].ToString()) ? "" : row["km"].ToString(),
                                  libamount = string.IsNullOrEmpty(row["libamount"].ToString()) ? "" : row["libamount"].ToString(),
                                  kmout = string.IsNullOrEmpty(row["kmout"].ToString()) ? "" : row["kmout"].ToString(),
                                  starttime = string.IsNullOrEmpty(row["starttime"].ToString()) ? "" : row["starttime"].ToString(),
                                  Reason = string.IsNullOrEmpty(row["Reason"].ToString()) ? "" : row["Reason"].ToString(),
                                  activity = string.IsNullOrEmpty(row["activity"].ToString()) ? "" : row["activity"].ToString(),
                                  activity1 = string.IsNullOrEmpty(row["activity1"].ToString()) ? "" : row["activity1"].ToString(),
                                  arrival_date = string.IsNullOrEmpty(row["arrival_date"].ToString()) ? "" : row["arrival_date"].ToString(),
                                  arrival_time = string.IsNullOrEmpty(row["arrival_time"].ToString()) ? "" : row["arrival_time"].ToString(),
                                  departure_date = string.IsNullOrEmpty(row["departure_date"].ToString()) ? "" : row["departure_date"].ToString(),
                                  departure_time = string.IsNullOrEmpty(row["departure_time"].ToString()) ? "" : row["departure_time"].ToString(),
                                  vehicletypeid = string.IsNullOrEmpty(row["vehicletypeid"].ToString()) ? "" : row["vehicletypeid"].ToString(),
                                  depslip_isalphanumeric = string.IsNullOrEmpty(row["depslip_isalphanumeric"].ToString()) ? "0" : row["depslip_isalphanumeric"].ToString(),
                                  depslip_minimum_legth = string.IsNullOrEmpty(row["depslip_minimum_legth"].ToString()) ? "0" : row["depslip_minimum_legth"].ToString(),
                                  depslip_maximum_legth = string.IsNullOrEmpty(row["depslip_maximum_legth"].ToString()) ? "0" : row["depslip_maximum_legth"].ToString(),
                                  scratchcard_isalphanumeric = string.IsNullOrEmpty(row["scratchcard_isalphanumeric"].ToString()) ? "0" : row["scratchcard_isalphanumeric"].ToString(),
                                  scratchcard_minimum_legth = string.IsNullOrEmpty(row["scratchcard_minimum_legth"].ToString()) ? "0" : row["scratchcard_minimum_legth"].ToString(),
                                  scratchcard_maximum_legth = string.IsNullOrEmpty(row["scratchcard_maximum_legth"].ToString()) ? "0" : row["scratchcard_maximum_legth"].ToString(),
                                  entryFrom = string.IsNullOrEmpty(row["entryFrom"].ToString()) ? "N/A" : row["entryFrom"].ToString(),
                                  stoptype = string.IsNullOrEmpty(row["stoptype"].ToString()) ? "" : row["stoptype"].ToString(),
                                  IsDfsVisible = string.IsNullOrEmpty(row["IsDfsVisible"].ToString()) ? "" : row["IsDfsVisible"].ToString(),
                                  IsCancelIconVisible = string.IsNullOrEmpty(row["isCancelIconVisible"].ToString()) ? "" : row["isCancelIconVisible"].ToString(),
                                  isBurialCustomerVCBCompleted = string.IsNullOrEmpty(row["isBurialCustomerVCBCompleted"].ToString()) ? "" : row["isBurialCustomerVCBCompleted"].ToString(),
                                  ExtratColumn1_displayText = string.IsNullOrEmpty(row["ExtraField1_displayText"].ToString()) ? "" : row["ExtraField1_displayText"].ToString(),
                                  ExtratColumn1_minlength = string.IsNullOrEmpty(row["ExtraField1_maxlength"].ToString()) ? "" : row["ExtraField1_maxlength"].ToString(),
                                  ExtratColumn1_maxlength = string.IsNullOrEmpty(row["ExtraField1_minlength"].ToString()) ? "" : row["ExtraField1_minlength"].ToString(),
                                  ExtratColumn1_isalphanumeric = string.IsNullOrEmpty(row["ExtraField1_isAlphaNumeric"].ToString()) ? "" : row["ExtraField1_isAlphaNumeric"].ToString(),
                                  isExtraField1mandatory = string.IsNullOrEmpty(row["isExtraField1mandatory"].ToString()) ? "" : row["isExtraField1mandatory"].ToString()
                              }).ToList();
                }
                errorLogging.logError("CDPStopPage getCDPStopListBAL Success");
                cdp.stopList = brList;
                return cdp;
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStopPage getCDPStopListBAL Error : " + ex.Message);
                return cdp;
                throw;

            }
        }
        public List<cdpStopList> getDepositeSlipUnderStopList(searchCdpStop_new cdps)
        {
            List<cdpStopList> brList = new List<cdpStopList>();
            cdpStopDAL objDAL = new cdpStopDAL();
            try
            {
                string spName = "CIT_GetRouteStop_MVC_new";
                DataSet ds = objDAL.getServiceCustomerListDAL_new(cdps, spName);
                if (ds.Tables.Count != 0)
                {
                    DataTable dt = ds.Tables[0];
                    brList = (from DataRow row in dt.Rows
                              select new cdpStopList()
                              {
                                  stopid = string.IsNullOrEmpty(row["stopid"].ToString()) ? "" : row["stopid"].ToString(),
                                  dailyrunstopid = string.IsNullOrEmpty(row["dailyrunstopid"].ToString()) ? "" : row["dailyrunstopid"].ToString(),
                                  rundate = string.IsNullOrEmpty(row["rundate"].ToString()) ? "-1" : row["rundate"].ToString(),
                                  servicetype = string.IsNullOrEmpty(row["servicetype"].ToString()) ? "" : row["servicetype"].ToString(),
                                  srvicetypeid = string.IsNullOrEmpty(row["srvicetypeid"].ToString()) ? "" : row["srvicetypeid"].ToString(),
                                  drservicetypeid = string.IsNullOrEmpty(row["drservicetypeid"].ToString()) ? "0" : row["drservicetypeid"].ToString(),
                                  nil_servicetypeid = string.IsNullOrEmpty(row["nil_servicetypeid"].ToString()) ? "0" : row["nil_servicetypeid"].ToString(),
                                  no_servicetypeid = string.IsNullOrEmpty(row["no_servicetypeid"].ToString()) ? "0" : row["no_servicetypeid"].ToString(),
                                  routeno = string.IsNullOrEmpty(row["routeno"].ToString()) ? "" : row["routeno"].ToString(),
                                  stopname = string.IsNullOrEmpty(row["stopname"].ToString()) ? "" : row["stopname"].ToString(),
                                  pickupamount = string.IsNullOrEmpty(row["pickupamount"].ToString()) ? "" : row["pickupamount"].ToString(),
                                  pickuptype = string.IsNullOrEmpty(row["pickuptype"].ToString()) ? "" : row["pickuptype"].ToString(),
                                  pickuptypenew = string.IsNullOrEmpty(row["pickuptypenew"].ToString()) ? "" : row["pickuptypenew"].ToString(),
                                  statusid = string.IsNullOrEmpty(row["statusid"].ToString()) ? "" : row["statusid"].ToString(),
                                  addedit = string.IsNullOrEmpty(row["addedit"].ToString()) ? "" : row["addedit"].ToString().Trim(),
                                  depslipno = string.IsNullOrEmpty(row["depslipno"].ToString()) ? "" : row["depslipno"].ToString(),
                                  billtocustomerid = string.IsNullOrEmpty(row["billtocustomerid"].ToString()) ? "" : row["billtocustomerid"].ToString(),
                                  stopclientcodeid = string.IsNullOrEmpty(row["stopclientcodeid"].ToString()) ? "" : row["stopclientcodeid"].ToString(),
                                  customer = string.IsNullOrEmpty(row["customer"].ToString()) ? "" : row["customer"].ToString(),
                                  billingcustomer = string.IsNullOrEmpty(row["billingcustomer"].ToString()) ? "" : row["billingcustomer"].ToString(),
                                  stopdesc = string.IsNullOrEmpty(row["stopdesc"].ToString()) ? "" : row["stopdesc"].ToString(),
                                  dailyrunid = string.IsNullOrEmpty(row["dailyrunid"].ToString()) ? "" : row["dailyrunid"].ToString(),
                                  arrivaltime = string.IsNullOrEmpty(row["arrivaltime"].ToString()) ? "" : row["arrivaltime"].ToString(),
                                  departuretime = string.IsNullOrEmpty(row["departuretime"].ToString()) ? "" : row["departuretime"].ToString(),
                                  km = string.IsNullOrEmpty(row["km"].ToString()) ? "" : row["km"].ToString(),
                                  libamount = string.IsNullOrEmpty(row["libamount"].ToString()) ? "" : row["libamount"].ToString(),
                                  kmout = string.IsNullOrEmpty(row["kmout"].ToString()) ? "" : row["kmout"].ToString(),
                                  starttime = string.IsNullOrEmpty(row["starttime"].ToString()) ? "" : row["starttime"].ToString(),
                                  Reason = string.IsNullOrEmpty(row["Reason"].ToString()) ? "" : row["Reason"].ToString(),
                                  activity = string.IsNullOrEmpty(row["activity"].ToString()) ? "" : row["activity"].ToString(),
                                  activity1 = string.IsNullOrEmpty(row["activity1"].ToString()) ? "" : row["activity1"].ToString(),
                                  arrival_date = string.IsNullOrEmpty(row["arrival_date"].ToString()) ? "" : row["arrival_date"].ToString(),
                                  arrival_time = string.IsNullOrEmpty(row["arrival_time"].ToString()) ? "" : row["arrival_time"].ToString(),
                                  departure_date = string.IsNullOrEmpty(row["departure_date"].ToString()) ? "" : row["departure_date"].ToString(),
                                  departure_time = string.IsNullOrEmpty(row["departure_time"].ToString()) ? "" : row["departure_time"].ToString(),
                                  vehicletypeid = string.IsNullOrEmpty(row["vehicletypeid"].ToString()) ? "" : row["vehicletypeid"].ToString(),
                                  depslip_isalphanumeric = string.IsNullOrEmpty(row["depslip_isalphanumeric"].ToString()) ? "0" : row["depslip_isalphanumeric"].ToString(),
                                  depslip_minimum_legth = string.IsNullOrEmpty(row["depslip_minimum_legth"].ToString()) ? "0" : row["depslip_minimum_legth"].ToString(),
                                  depslip_maximum_legth = string.IsNullOrEmpty(row["depslip_maximum_legth"].ToString()) ? "0" : row["depslip_maximum_legth"].ToString(),
                                  scratchcard_isalphanumeric = string.IsNullOrEmpty(row["scratchcard_isalphanumeric"].ToString()) ? "0" : row["scratchcard_isalphanumeric"].ToString(),
                                  scratchcard_minimum_legth = string.IsNullOrEmpty(row["scratchcard_minimum_legth"].ToString()) ? "0" : row["scratchcard_minimum_legth"].ToString(),
                                  scratchcard_maximum_legth = string.IsNullOrEmpty(row["scratchcard_maximum_legth"].ToString()) ? "0" : row["scratchcard_maximum_legth"].ToString(),
                                  entryFrom = string.IsNullOrEmpty(row["entryFrom"].ToString()) ? "N/A" : row["entryFrom"].ToString()
                              }).ToList();
                }
                //return cdp;
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStopPage getDepositeSlipUnderStopList Error : " + ex.Message);
                throw;
               // return cdp;
            }
            return brList;
        }

        public clsCDPStopEntryByStop getCDPStopEntryByStopData(string stopID)
        {
            clsCDPStopEntryByStop cdp = new clsCDPStopEntryByStop();
            List<clsStopClientCodeList> clientCodeList = new List<clsStopClientCodeList>();
            List<clsCurrencyList> countryList = new List<clsCurrencyList>();
            cdpStopDAL objDAL = new cdpStopDAL();
            try
            {
                string spName = "CIT_GetStopClientCode_MVC";
                string param = "StopId";
                DataSet ds = objDAL.getStopClientCodeDataDAL(spName, param, stopID);
                if (ds.Tables.Count != 0)
                {
                    DataTable dt = ds.Tables[0];
                    clientCodeList = (from DataRow row in dt.Rows
                              select new clsStopClientCodeList()
                              {
                                  ClientCodeID = string.IsNullOrEmpty(row["ClientCodeID"].ToString()) ? "-1" : row["ClientCodeID"].ToString(),
                                  ClientCode = string.IsNullOrEmpty(row["ClientCode"].ToString()) ? "-1" : row["ClientCode"].ToString(),
                                  StopId = string.IsNullOrEmpty(row["StopId"].ToString()) ? "-1" : row["StopId"].ToString(),
                                  StopClientCodeID = string.IsNullOrEmpty(row["StopClientCodeID"].ToString()) ? "-1" : row["StopClientCodeID"].ToString(),
                                  DFSStop = string.IsNullOrEmpty(row["DFSStop"].ToString()) ? "-1" : row["DFSStop"].ToString()
                              }).ToList();
                }
                errorLogging.logError("CDPStopPage getCDPStopEntryByStopData Success");
                cdp.clientCodeList = clientCodeList;
                cdp.clsReason = getCDPReasonData();
                cdp.clsService = getCDPServiceTypeData();
                cdp.currencyList = getCurrencyListData();
                return cdp;
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStopPage getCDPStopEntryByStopData Error : " + ex.Message);
                return cdp;
            }
        }

        public clsCDPStopEntryByStop getCDPStopEntryByStopDataC(string stopID)
        {
            clsCDPStopEntryByStop cdp = new clsCDPStopEntryByStop();
            List<clsStopClientCodeList> clientCodeList = new List<clsStopClientCodeList>();
            List<clsCurrencyList> countryList = new List<clsCurrencyList>();
            cdpStopDAL objDAL = new cdpStopDAL();
            try
            {
                string spName = "CIT_GetStopClientCode_MVC";
                string param = "StopId";
                DataSet ds = objDAL.getStopClientCodeDataDAL(spName, param, stopID);
                if (ds.Tables.Count != 0)
                {
                    DataTable dt = ds.Tables[0];
                    clientCodeList = (from DataRow row in dt.Rows
                                      select new clsStopClientCodeList()
                                      {
                                          ClientCodeID = string.IsNullOrEmpty(row["ClientCodeID"].ToString()) ? "-1" : row["ClientCodeID"].ToString(),
                                          ClientCode = string.IsNullOrEmpty(row["ClientCode"].ToString()) ? "-1" : row["ClientCode"].ToString(),
                                          StopId = string.IsNullOrEmpty(row["StopId"].ToString()) ? "-1" : row["StopId"].ToString(),
                                          StopClientCodeID = string.IsNullOrEmpty(row["StopClientCodeID"].ToString()) ? "-1" : row["StopClientCodeID"].ToString(),
                                          DFSStop = string.IsNullOrEmpty(row["DFSStop"].ToString()) ? "-1" : row["DFSStop"].ToString()
                                      }).ToList();
                }
                errorLogging.logError("CDPStopPage getCDPStopEntryByStopData Success");
                cdp.clientCodeList = clientCodeList;
                cdp.clsReason = getCDPReasonData();
                cdp.clsService = getCDPServiceTypeData();
                cdp.currencyList = getCurrencyListData();
                return cdp;
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStopPage getCDPStopEntryByStopData Error : " + ex.Message);
                return cdp;
            }
        }
        private static List<clsCurrencyList> getCurrencyListData()
        {
            List<clsCurrencyList> countryList = new List<clsCurrencyList>();
            DataSet dsRoute = new DataSet();
            string proc = "CIT_GetCurrency_MVC";
            cdpStopDAL objDAL = new cdpStopDAL();
            dsRoute = objDAL.getDataWithoutParameterDAL(proc);
            if (dsRoute.Tables.Count != 0)
            {
                if (dsRoute.Tables[0].Rows.Count > 0)
                {
                    countryList = (from DataRow row in dsRoute.Tables[0].Rows
                                   select new clsCurrencyList()
                                   {
                                       currencyid = String.IsNullOrEmpty(row["currencyid"].ToString()) ? "" : row["currencyid"].ToString(),
                                       currencycode = String.IsNullOrEmpty(row["currencycode"].ToString()) ? "" : row["currencycode"].ToString()
                                   }).ToList();
                }
            }
            return countryList;
        }
        private static clsServiceType getCDPServiceTypeData()
        {
            clsServiceType service = new clsServiceType();
            List<servicePickup> PickList = new List<servicePickup>();
            List<serviceNILPickup> nilPickList = new List<serviceNILPickup>();
            List<serviceFailurePickup> failPickList = new List<serviceFailurePickup>();


            DataSet dsRoute = new DataSet();
            string proc = "CIT_Servicetype_MVC";
            cdpStopDAL objDAL = new cdpStopDAL();
            dsRoute = objDAL.getDataWithoutParameterDAL(proc);
            if (dsRoute.Tables.Count != 0)
            {
                if (dsRoute.Tables[0].Rows.Count > 0)
                {
                    PickList = (from DataRow row in dsRoute.Tables[0].Rows
                                    select new servicePickup()
                                    {
                                        servicetypeid = String.IsNullOrEmpty(row["servicetypeid"].ToString()) ? "" : row["servicetypeid"].ToString(),
                                        servicetype = String.IsNullOrEmpty(row["servicetype"].ToString()) ? "" : row["servicetype"].ToString()
                                    }).ToList();
                }
                if (dsRoute.Tables[1].Rows.Count > 0)
                {
                    nilPickList = (from DataRow row in dsRoute.Tables[1].Rows
                                select new serviceNILPickup()
                                {
                                    servicetypeid = String.IsNullOrEmpty(row["servicetypeid"].ToString()) ? "" : row["servicetypeid"].ToString(),
                                    servicetype = String.IsNullOrEmpty(row["servicetype"].ToString()) ? "" : row["servicetype"].ToString()
                                }).ToList();
                }
                if (dsRoute.Tables[2].Rows.Count > 0)
                {
                    failPickList = (from DataRow row in dsRoute.Tables[2].Rows
                                   select new serviceFailurePickup()
                                   {
                                       servicetypeid = String.IsNullOrEmpty(row["servicetypeid"].ToString()) ? "" : row["servicetypeid"].ToString(),
                                       servicetype = String.IsNullOrEmpty(row["servicetype"].ToString()) ? "" : row["servicetype"].ToString()
                                   }).ToList();
                }
            }
            service.PickList = PickList;
            service.nilPickList = nilPickList;
            service.failPickList = failPickList;
            return service;
        }
        private static classReason getCDPReasonData()
        {
            classReason reason = new classReason();
            List<nillPickupReasonList> nillPickList = new List<nillPickupReasonList>();
            List<noPickupReasonList> noPickList = new List<noPickupReasonList>();
            List<cancelPickupReasonList> cancelPickList = new List<cancelPickupReasonList>();


            DataSet dsRoute = new DataSet();
            string proc = "CIT_GetReason_MVC";
            cdpStopDAL objDAL = new cdpStopDAL();
            dsRoute = objDAL.getDataWithoutParameterDAL(proc);
            if (dsRoute.Tables.Count != 0)
            {
                if (dsRoute.Tables[0].Rows.Count > 0)
                {
                    nillPickList = (from DataRow row in dsRoute.Tables[0].Rows
                                    select new nillPickupReasonList()
                                    {
                                        rejectedreasonid = String.IsNullOrEmpty(row["rejectedreasonid"].ToString()) ? "" : row["rejectedreasonid"].ToString(),
                                        rejectedreason = String.IsNullOrEmpty(row["rejectedreason"].ToString()) ? "" : row["rejectedreason"].ToString()
                                    }).ToList();
                }
                if (dsRoute.Tables[1].Rows.Count > 0)
                {
                    noPickList = (from DataRow row in dsRoute.Tables[1].Rows
                                    select new noPickupReasonList()
                                    {
                                        rejectedreasonid = String.IsNullOrEmpty(row["rejectedreasonid"].ToString()) ? "" : row["rejectedreasonid"].ToString(),
                                        rejectedreason = String.IsNullOrEmpty(row["rejectedreason"].ToString()) ? "" : row["rejectedreason"].ToString()
                                    }).ToList();
                }
                if (dsRoute.Tables[2].Rows.Count > 0)
                {
                    cancelPickList = (from DataRow row in dsRoute.Tables[2].Rows
                                    select new cancelPickupReasonList()
                                    {
                                        rejectedreasonid = String.IsNullOrEmpty(row["rejectedreasonid"].ToString()) ? "" : row["rejectedreasonid"].ToString(),
                                        rejectedreason = String.IsNullOrEmpty(row["rejectedreason"].ToString()) ? "" : row["rejectedreason"].ToString()
                                    }).ToList();
                }
            }
            reason.nillPickList = nillPickList;
            reason.noPickList = noPickList;
            reason.cancelPickList = cancelPickList;
            return reason;
        }
        public PickUpDataATM SubmitPickupDataATM(PickUpDataATM pickupData)
        {
            clsCDPStopEntryByStop cdp = new clsCDPStopEntryByStop();
            cdpStopDAL objDAL = new cdpStopDAL();
            try
            {
                pickupData = objDAL.SubmitATMPickupDataDAL(pickupData);

                return pickupData;
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStopPage SubmitPickupDataATM Error : " + ex.Message);
                return pickupData;
            }
        }
        /// kumaran for cheque pickup 31-7-2023
        public PickUpDataCheque SubmitPickupDataCheque(PickUpDataCheque pickUpDatas)
        {
            cdpStopDAL objDAL = new cdpStopDAL();
            try
            {
                pickUpDatas = objDAL.SubmitChequePickupDataDAL(pickUpDatas);

                return pickUpDatas;
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStopPage SubmitPickupDataCheque Error : " + ex.Message);
                return pickUpDatas;
            }
        }

        public PickUpDataCheque updatePickupDataChequeBAL(PickUpDataCheque pickUpDatas)
        {
            clsCDPStopEntryByStop cdp = new clsCDPStopEntryByStop();
            cdpStopDAL objDAL = new cdpStopDAL();
            try
            {
                pickUpDatas = objDAL.updateChequePickupDataDAL(pickUpDatas);

                return pickUpDatas;
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStopPage updatePickupDataChequeBAL Error : " + ex.Message);
                return pickUpDatas;
            }
        }
        public classPickupData SubmitPickupDataBAL(classPickupData PickupData)
        {
            clsCDPStopEntryByStop cdp = new clsCDPStopEntryByStop();
            cdpStopDAL objDAL = new cdpStopDAL();
            try
            {
                PickupData = objDAL.SubmitPickupDataDAL(PickupData);

                return PickupData;
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStopPage SubmitPickupDataBAL Error : " + ex.Message);
                return PickupData;
            }
        }
        public classPickupData updateSubmitPickupDataBAL(classPickupData PickupData)
        {
            clsCDPStopEntryByStop cdp = new clsCDPStopEntryByStop();
            cdpStopDAL objDAL = new cdpStopDAL();
            try
            {
                PickupData = objDAL.updateSubmitPickupDataDAL(PickupData);

                return PickupData;
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStopPage updateSubmitPickupDataBAL Error : " + ex.Message);
                return PickupData;
            }
        }
        public classNilPickupData SubmitNilPickupDataBAL(classNilPickupData PickupData)
        {
            cdpStopDAL objDAL = new cdpStopDAL();
            try
            {
                PickupData = objDAL.SubmitNilPickupDataDAL(PickupData);

                return PickupData;
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStopPage SubmitNilPickupDataBAL Error : " + ex.Message);
                return PickupData;
            }
        }
        public classNoPickupData SubmitNoPickupDataBAL(classNoPickupData PickupData)
        {
            cdpStopDAL objDAL = new cdpStopDAL();
            try
            {
                PickupData = objDAL.SubmitNoPickupDataDAL(PickupData);

                return PickupData;
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStopPage SubmitNoPickupDataBAL Error : " + ex.Message);
                return PickupData;
            }
        }        
        public classCancelPickupData SubmitCancelPickupDataBAL(classCancelPickupData PickupData)
        {
            cdpStopDAL objDAL = new cdpStopDAL();
            try
            {
                PickupData = objDAL.SubmitCancelPickupDataDAL(PickupData);

                return PickupData;
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStopPage SubmitCancelPickupDataBAL Error : " + ex.Message);
                return PickupData;
            }
        }

        public classCancelPickupData SubmitCancelPickupDataBALCheque(classCancelPickupData PickupData)
        {
            cdpStopDAL objDAL = new cdpStopDAL();
            try
            {
                PickupData = objDAL.SubmitCancelPickupDataDAL(PickupData);

                return PickupData;
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStopPage SubmitCancelPickupDataBAL Error : " + ex.Message);
                return PickupData;
            }
        }
        public classDepositeSlipDetails getDepositeSlipDetailsListBAL(classDepositeSlipDetails cdp)
        {
            //List<cdpStopList> brList = new List<cdpStopList>();
            searchCdpStop_new search = new searchCdpStop_new();
            cdpStopDAL objDAL = new cdpStopDAL();
            try
            {
                cdp.DepositeSlipList = getDepositeSlipUnderStopList(cdp);
                cdp.CompletedStopList = getCompletedStopList(cdp);
                //-----
                search.branchid = cdp.branchid;
                search.billtocustomerid = cdp.billtocustomerid;
                search.customerid = cdp.customerid;
                search.pickupdate = cdp.pickupdate;
                search.dailyrunid = cdp.dailyrunid;  //uncommented on 11-08-2022
                search.stopName = cdp.stopName;
                search.depslipno = cdp.depslipno;
                search.scratchcardno = cdp.scratchcardno;
                search.flag = cdp.flag;
                search.cdpid = cdp.cdpid;
                 cdp.stopList = getDepositeSlipUnderStopList(search); //commented on 4-5-2022
                errorLogging.logError("CDPStopPage getDepositeSlipDetailsListBAL Success");
                return cdp;
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStopPage getDepositeSlipDetailsListBAL Error : " + ex.Message);
                return cdp;
                throw;

            }
        }
       
        public classDepositeSlipDetails getDepositeSlipDetailsListBALATM(classDepositeSlipDetails cdp)
        {
            
            searchCdpStop_new search = new searchCdpStop_new();
            cdpStopDAL objDAL = new cdpStopDAL();
            cdpStopBAL bal = new cdpStopBAL();
            try
            {
                cdp.DepositeSlipListATM = getDepositeSlipUnderStopListATM(cdp);
                cdp.CompletedStopList = getCompletedStopList(cdp);

                search.branchid = cdp.branchid;
                search.billtocustomerid = cdp.billtocustomerid;
                search.customerid = cdp.customerid;
                search.pickupdate = cdp.pickupdate;
                search.dailyrunid = cdp.dailyrunid;  //uncommented on 11-08-2022
                search.stopName = cdp.stopName;
                search.depslipno = cdp.depslipno;
                search.scratchcardno = cdp.scratchcardno;
                search.flag = cdp.flag;
                search.cdpid = cdp.cdpid;
                cdp.stopList = getDepositeSlipUnderStopList(search); //commented on 4-5-2022

                cdp.billingCustomerList = bal.getBillToCustomer();
                //cdp.CustomerList = bal.getServiceCustomerListATM(search.branchid, search.billtocustomerid);
                //cdp.FeederBranchList = bal.getFeederBranchATM(search.branchid, search.billtocustomerid, search.customerid);

                errorLogging.logError("CDPStopPage getDepositeSlipDetailsListBALATM Success");
                return cdp;
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStopPage getDepositeSlipDetailsListBALATM Error : " + ex.Message);
                return cdp;
            }
        }

        public classDepositeSlipDetails getChequeDetailsBAL(classDepositeSlipDetails cdp)
        {

            searchCdpStop_new search = new searchCdpStop_new();
            cdpStopDAL objDAL = new cdpStopDAL();
            cdpStopBAL bal = new cdpStopBAL();
            try
            {
                cdp.DepositeSlipListATM = getDepositeSlipUnderStopListATMcheque(cdp);
                cdp.CompletedStopList = getCompletedStopList(cdp);

                search.branchid = cdp.branchid;
                search.billtocustomerid = cdp.billtocustomerid;
                search.customerid = cdp.customerid;
                search.pickupdate = cdp.pickupdate;
                search.dailyrunid = cdp.dailyrunid; 
                search.stopName = cdp.stopName;
                search.depslipno = cdp.depslipno;
                search.scratchcardno = cdp.scratchcardno;
                search.flag = cdp.flag;
                search.cdpid = cdp.cdpid;
                cdp.stopList = getDepositeSlipUnderStopList(search);

                cdp.billingCustomerList = bal.getBillToCustomer();

                errorLogging.logError("CDPStopPage getDepositeSlipDetailsListBALATM Success");
                return cdp;
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStopPage getDepositeSlipDetailsListBALATM Error : " + ex.Message);
                return cdp;
            }
        }
        public classDepositeSlipDetails getDepositeSlipDetailsListBALCheque(classDepositeSlipDetails cdp)
        {

            searchCdpStop_new search = new searchCdpStop_new();
            cdpStopDAL objDAL = new cdpStopDAL();
            cdpStopBAL bal = new cdpStopBAL();
            try
            {
                cdp.DepositeSlipListCheque = getDepositeSlipUnderStopListCheque(cdp);
                cdp.CompletedStopList = getCompletedStopList(cdp);
                search.branchid = cdp.branchid;
                search.billtocustomerid = cdp.billtocustomerid;
                search.customerid = cdp.customerid;
                search.pickupdate = cdp.pickupdate;
                search.dailyrunid = cdp.dailyrunid;  
                search.stopName = cdp.stopName;
                search.depslipno = cdp.depslipno;
                search.scratchcardno = cdp.scratchcardno;
                search.flag = cdp.flag;
                search.cdpid = cdp.cdpid;
                cdp.stopList = getDepositeSlipUnderStopList(search);
                cdp.cancelPickListCheque = getCDPReasonData();
                errorLogging.logError("CDPStopPage getDepositeSlipDetailsListBALCheque Success");
                return cdp;
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStopPage getDepositeSlipDetailsListBALCheque Error : " + ex.Message);
                return cdp;
            }
        }

        public List<classDepositeSlipUnderStopList> getDepositeSlipUnderStopList(classDepositeSlipDetails cdps)
        {
            List<classDepositeSlipUnderStopList> deposite = new List<classDepositeSlipUnderStopList>();
            cdpStopDAL objDAL = new cdpStopDAL();
            string spName = "CIT_GetPickupDetail_BottomGrid_MVC";
            DataSet ds = objDAL.DepositeSlipUnderStopListDAL(cdps, spName);
            if (ds.Tables.Count != 0)
            {
                DataTable dt = ds.Tables[0];
                deposite = (from DataRow row in dt.Rows
                          select new classDepositeSlipUnderStopList()
                          {
                              RowNumber = string.IsNullOrEmpty(row["RowNumber"].ToString()) ? "" : row["RowNumber"].ToString(),
                              cdpid = string.IsNullOrEmpty(row["cdpid"].ToString()) ? "" : row["cdpid"].ToString(),
                              dailyrunstopid = string.IsNullOrEmpty(row["dailyrunstopid"].ToString()) ? "-1" : row["dailyrunstopid"].ToString(),
                              stopid = string.IsNullOrEmpty(row["stopid"].ToString()) ? "" : row["stopid"].ToString(),
                              cdpsealid = string.IsNullOrEmpty(row["cdpsealid"].ToString()) ? "" : row["cdpsealid"].ToString(),
                              stopname = string.IsNullOrEmpty(row["stopname"].ToString()) ? "" : row["stopname"].ToString(),
                              depslipno = string.IsNullOrEmpty(row["depslipno"].ToString()) ? "" : row["depslipno"].ToString(),
                              scratchcardno = string.IsNullOrEmpty(row["scratchcardno"].ToString()) ? "" : row["scratchcardno"].ToString(),
                              sealno = string.IsNullOrEmpty(row["sealno"].ToString()) ? "" : row["sealno"].ToString(),
                              Reason = string.IsNullOrEmpty(row["Reason"].ToString()) ? "" : row["Reason"].ToString(),
                              header_sealno = string.IsNullOrEmpty(row["header_sealno"].ToString()) ? "" : row["header_sealno"].ToString(),
                              NOTE_DS_PCS_2000 = string.IsNullOrEmpty(row["2000_DS_PCS_NOTE"].ToString()) ? "" : row["2000_DS_PCS_NOTE"].ToString(),
                              NOTE_DS_AMT_2000 = string.IsNullOrEmpty(row["2000_DS_AMT_NOTE"].ToString()) ? "" : row["2000_DS_AMT_NOTE"].ToString(),
                              NOTE_PHY_PCS_2000 = string.IsNullOrEmpty(row["2000_PHY_PCS_NOTE"].ToString()) ? "" : row["2000_PHY_PCS_NOTE"].ToString(),
                              NOTE_PHY_AMT_2000 = string.IsNullOrEmpty(row["2000_PHY_AMT_NOTE"].ToString()) ? "" : row["2000_PHY_AMT_NOTE"].ToString(),
                              NOTE_DIFF_PCS_2000 = string.IsNullOrEmpty(row["2000_DIFF_PCS_Note"].ToString()) ? "" : row["2000_DIFF_PCS_Note"].ToString(),
                              //-----------
                              NOTE_DS_PCS_500 = string.IsNullOrEmpty(row["500_DS_PCS_NOTE"].ToString()) ? "" : row["500_DS_PCS_NOTE"].ToString(),
                              NOTE_DS_AMT_500 = string.IsNullOrEmpty(row["500_DS_AMT_NOTE"].ToString()) ? "" : row["500_DS_AMT_NOTE"].ToString(),
                              NOTE_PHY_PCS_500 = string.IsNullOrEmpty(row["500_PHY_PCS_NOTE"].ToString()) ? "" : row["500_PHY_PCS_NOTE"].ToString(),
                              NOTE_PHY_AMT_500 = string.IsNullOrEmpty(row["500_PHY_AMT_NOTE"].ToString()) ? "" : row["500_PHY_AMT_NOTE"].ToString(),
                              NOTE_DIFF_PCS_500 = string.IsNullOrEmpty(row["500_DIFF_PCS_Note"].ToString()) ? "" : row["500_DIFF_PCS_Note"].ToString(),
                              //-----------
                              NOTE_DS_PCS_200 = string.IsNullOrEmpty(row["200_DS_PCS_NOTE"].ToString()) ? "" : row["200_DS_PCS_NOTE"].ToString(),
                              NOTE_DS_AMT_200 = string.IsNullOrEmpty(row["200_DS_AMT_NOTE"].ToString()) ? "" : row["200_DS_AMT_NOTE"].ToString(),
                              NOTE_PHY_PCS_200 = string.IsNullOrEmpty(row["200_PHY_PCS_NOTE"].ToString()) ? "" : row["200_PHY_PCS_NOTE"].ToString(),
                              NOTE_PHY_AMT_200 = string.IsNullOrEmpty(row["200_PHY_AMT_NOTE"].ToString()) ? "" : row["200_PHY_AMT_NOTE"].ToString(),
                              NOTE_DIFF_PCS_200 = string.IsNullOrEmpty(row["200_DIFF_PCS_Note"].ToString()) ? "" : row["200_DIFF_PCS_Note"].ToString(),
                              //-----------
                              NOTE_DS_PCS_100 = string.IsNullOrEmpty(row["100_DS_PCS_NOTE"].ToString()) ? "" : row["100_DS_PCS_NOTE"].ToString(),
                              NOTE_DS_AMT_100 = string.IsNullOrEmpty(row["100_DS_AMT_NOTE"].ToString()) ? "" : row["100_DS_AMT_NOTE"].ToString(),
                              NOTE_PHY_PCS_100 = string.IsNullOrEmpty(row["100_PHY_PCS_NOTE"].ToString()) ? "" : row["100_PHY_PCS_NOTE"].ToString(),
                              NOTE_PHY_AMT_100 = string.IsNullOrEmpty(row["100_PHY_AMT_NOTE"].ToString()) ? "" : row["100_PHY_AMT_NOTE"].ToString(),
                              NOTE_DIFF_PCS_100 = string.IsNullOrEmpty(row["100_DIFF_PCS_Note"].ToString()) ? "" : row["100_DIFF_PCS_Note"].ToString(),
                              //-----------
                              NOTE_DS_PCS_OLD_50 = string.IsNullOrEmpty(row["50_OLD_DS_PCS_NOTE"].ToString()) ? "" : row["50_OLD_DS_PCS_NOTE"].ToString(),
                              NOTE_DS_AMT_OLD_50 = string.IsNullOrEmpty(row["50_OLD_DS_AMT_NOTE"].ToString()) ? "" : row["50_OLD_DS_AMT_NOTE"].ToString(),
                              NOTE_PHY_PCS_OLD_50 = string.IsNullOrEmpty(row["50_OLD_PHY_PCS_NOTE"].ToString()) ? "" : row["50_OLD_PHY_PCS_NOTE"].ToString(),
                              NOTE_PHY_AMT_OLD_50 = string.IsNullOrEmpty(row["50_OLD_PHY_AMT_NOTE"].ToString()) ? "" : row["50_OLD_PHY_AMT_NOTE"].ToString(),
                              NOTE_DIFF_PCS_OLD_50 = string.IsNullOrEmpty(row["50_OLD_DIFF_PCS_Note"].ToString()) ? "" : row["50_OLD_DIFF_PCS_Note"].ToString(),
                              //-----------
                              NOTE_DS_PCS_NEW_50 = string.IsNullOrEmpty(row["50_NEW_DS_PCS_NOTE"].ToString()) ? "" : row["50_NEW_DS_PCS_NOTE"].ToString(),
                              NOTE_DS_AMT_NEW_50 = string.IsNullOrEmpty(row["50_NEW_DS_AMT_NOTE"].ToString()) ? "" : row["50_NEW_DS_AMT_NOTE"].ToString(),
                              NOTE_PHY_PCS_NEW_50 = string.IsNullOrEmpty(row["50_NEW_PHY_PCS_NOTE"].ToString()) ? "" : row["50_NEW_PHY_PCS_NOTE"].ToString(),
                              NOTE_PHY_AMT_NEW_50 = string.IsNullOrEmpty(row["50_NEW_PHY_AMT_NOTE"].ToString()) ? "" : row["50_NEW_PHY_AMT_NOTE"].ToString(),
                              NOTE_DIFF_PCS_NEW_50 = string.IsNullOrEmpty(row["50_NEW_DIFF_PCS_Note"].ToString()) ? "" : row["50_NEW_DIFF_PCS_Note"].ToString(),
                              //-----------
                              NOTE_DS_PCS_20 = string.IsNullOrEmpty(row["20_DS_PCS_NOTE"].ToString()) ? "" : row["20_DS_PCS_NOTE"].ToString(),
                              NOTE_DS_AMT_20 = string.IsNullOrEmpty(row["20_DS_AMT_NOTE"].ToString()) ? "" : row["20_DS_AMT_NOTE"].ToString(),
                              NOTE_PHY_PCS_20 = string.IsNullOrEmpty(row["20_PHY_PCS_NOTE"].ToString()) ? "" : row["20_PHY_PCS_NOTE"].ToString(),
                              NOTE_PHY_AMT_20 = string.IsNullOrEmpty(row["20_PHY_AMT_NOTE"].ToString()) ? "" : row["20_PHY_AMT_NOTE"].ToString(),
                              NOTE_DIFF_PCS_20 = string.IsNullOrEmpty(row["20_DIFF_PCS_Note"].ToString()) ? "" : row["20_DIFF_PCS_Note"].ToString(),
                              //-----------
                              NOTE_DS_PCS_10 = string.IsNullOrEmpty(row["10_DS_PCS_NOTE"].ToString()) ? "" : row["10_DS_PCS_NOTE"].ToString(),
                              NOTE_DS_AMT_10 = string.IsNullOrEmpty(row["10_DS_AMT_NOTE"].ToString()) ? "" : row["10_DS_AMT_NOTE"].ToString(),
                              NOTE_PHY_PCS_10 = string.IsNullOrEmpty(row["10_PHY_PCS_NOTE"].ToString()) ? "" : row["10_PHY_PCS_NOTE"].ToString(),
                              NOTE_PHY_AMT_10 = string.IsNullOrEmpty(row["10_PHY_AMT_NOTE"].ToString()) ? "" : row["10_PHY_AMT_NOTE"].ToString(),
                              NOTE_DIFF_PCS_10 = string.IsNullOrEmpty(row["10_DIFF_PCS_Note"].ToString()) ? "" : row["10_DIFF_PCS_Note"].ToString(),
                              //-----------
                              NOTE_DS_PCS_5 = string.IsNullOrEmpty(row["5_DS_PCS_NOTE"].ToString()) ? "" : row["5_DS_PCS_NOTE"].ToString(),
                              NOTE_DS_AMT_5 = string.IsNullOrEmpty(row["5_DS_AMT_NOTE"].ToString()) ? "" : row["5_DS_AMT_NOTE"].ToString(),
                              NOTE_PHY_PCS_5 = string.IsNullOrEmpty(row["5_PHY_PCS_NOTE"].ToString()) ? "" : row["5_PHY_PCS_NOTE"].ToString(),
                              NOTE_PHY_AMT_5 = string.IsNullOrEmpty(row["5_PHY_AMT_NOTE"].ToString()) ? "" : row["5_PHY_AMT_NOTE"].ToString(),
                              NOTE_DIFF_PCS_5 = string.IsNullOrEmpty(row["5_DIFF_PCS_Note"].ToString()) ? "" : row["5_DIFF_PCS_Note"].ToString(),
                              //-----------
                              NOTE_DS_PCS_2 = string.IsNullOrEmpty(row["2_DS_PCS_NOTE"].ToString()) ? "" : row["2_DS_PCS_NOTE"].ToString(),
                              NOTE_DS_AMT_2 = string.IsNullOrEmpty(row["2_DS_AMT_NOTE"].ToString()) ? "" : row["2_DS_AMT_NOTE"].ToString(),
                              NOTE_PHY_PCS_2 = string.IsNullOrEmpty(row["2_PHY_PCS_NOTE"].ToString()) ? "" : row["2_PHY_PCS_NOTE"].ToString(),
                              NOTE_PHY_AMT_2 = string.IsNullOrEmpty(row["2_PHY_AMT_NOTE"].ToString()) ? "" : row["2_PHY_AMT_NOTE"].ToString(),
                              NOTE_DIFF_PCS_2 = string.IsNullOrEmpty(row["2_DIFF_PCS_Note"].ToString()) ? "" : row["2_DIFF_PCS_Note"].ToString(),
                              //-----------
                              NOTE_DS_PCS_1 = string.IsNullOrEmpty(row["1_DS_PCS_NOTE"].ToString()) ? "" : row["1_DS_PCS_NOTE"].ToString(),
                              NOTE_DS_AMT_1 = string.IsNullOrEmpty(row["1_DS_AMT_NOTE"].ToString()) ? "" : row["1_DS_AMT_NOTE"].ToString(),
                              NOTE_PHY_PCS_1 = string.IsNullOrEmpty(row["1_PHY_PCS_NOTE"].ToString()) ? "" : row["1_PHY_PCS_NOTE"].ToString(),
                              NOTE_PHY_AMT_1 = string.IsNullOrEmpty(row["1_PHY_AMT_NOTE"].ToString()) ? "" : row["1_PHY_AMT_NOTE"].ToString(),
                              NOTE_DIFF_PCS_1 = string.IsNullOrEmpty(row["1_DIFF_PCS_Note"].ToString()) ? "" : row["1_DIFF_PCS_Note"].ToString(),
                              //-----------
                              COIN_DS_PCS_50 = string.IsNullOrEmpty(row["50_DS_PCS_COIN"].ToString()) ? "" : row["50_DS_PCS_COIN"].ToString(),
                              COIN_DS_AMT_50 = string.IsNullOrEmpty(row["50_DS_AMT_COIN"].ToString()) ? "" : row["50_DS_AMT_COIN"].ToString(),
                              COIN_PHY_PCS_50 = string.IsNullOrEmpty(row["50_PHY_PCS_COIN"].ToString()) ? "" : row["50_PHY_PCS_COIN"].ToString(),
                              COIN_PHY_AMT_50 = string.IsNullOrEmpty(row["50_PHY_AMT_COIN"].ToString()) ? "" : row["50_PHY_AMT_COIN"].ToString(),
                              COIN_DIFF_PCS_50 = string.IsNullOrEmpty(row["50_DIFF_PCS_COIN"].ToString()) ? "" : row["50_DIFF_PCS_COIN"].ToString(),
                              //-----------
                              COIN_DS_PCS_20 = string.IsNullOrEmpty(row["20_DS_PCS_COIN"].ToString()) ? "" : row["20_DS_PCS_COIN"].ToString(),
                              COIN_DS_AMT_20 = string.IsNullOrEmpty(row["20_DS_AMT_COIN"].ToString()) ? "" : row["20_DS_AMT_COIN"].ToString(),
                              COIN_PHY_PCS_20 = string.IsNullOrEmpty(row["20_PHY_PCS_COIN"].ToString()) ? "" : row["20_PHY_PCS_COIN"].ToString(),
                              COIN_PHY_AMT_20 = string.IsNullOrEmpty(row["20_PHY_AMT_COIN"].ToString()) ? "" : row["20_PHY_AMT_COIN"].ToString(),
                              COIN_DIFF_PCS_20 = string.IsNullOrEmpty(row["20_DIFF_PCS_COIN"].ToString()) ? "" : row["20_DIFF_PCS_COIN"].ToString(),
                              //-----------
                              COIN_DS_PCS_10 = string.IsNullOrEmpty(row["10_DS_PCS_COIN"].ToString()) ? "" : row["10_DS_PCS_COIN"].ToString(),
                              COIN_DS_AMT_10 = string.IsNullOrEmpty(row["10_DS_AMT_COIN"].ToString()) ? "" : row["10_DS_AMT_COIN"].ToString(),
                              COIN_PHY_PCS_10 = string.IsNullOrEmpty(row["10_PHY_PCS_COIN"].ToString()) ? "" : row["10_PHY_PCS_COIN"].ToString(),
                              COIN_PHY_AMT_10 = string.IsNullOrEmpty(row["10_PHY_AMT_COIN"].ToString()) ? "" : row["10_PHY_AMT_COIN"].ToString(),
                              COIN_DIFF_PCS_10 = string.IsNullOrEmpty(row["10_DIFF_PCS_COIN"].ToString()) ? "" : row["10_DIFF_PCS_COIN"].ToString(),
                              //-----------
                              COIN_DS_PCS_5 = string.IsNullOrEmpty(row["5_DS_PCS_COIN"].ToString()) ? "" : row["5_DS_PCS_COIN"].ToString(),
                              COIN_DS_AMT_5 = string.IsNullOrEmpty(row["5_DS_AMT_COIN"].ToString()) ? "" : row["5_DS_AMT_COIN"].ToString(),
                              COIN_PHY_PCS_5 = string.IsNullOrEmpty(row["5_PHY_PCS_COIN"].ToString()) ? "" : row["5_PHY_PCS_COIN"].ToString(),
                              COIN_PHY_AMT_5 = string.IsNullOrEmpty(row["5_PHY_AMT_COIN"].ToString()) ? "" : row["5_PHY_AMT_COIN"].ToString(),
                              COIN_DIFF_PCS_5 = string.IsNullOrEmpty(row["5_DIFF_PCS_COIN"].ToString()) ? "" : row["5_DIFF_PCS_COIN"].ToString(),
                              //-----------
                              COIN_DS_PCS_2 = string.IsNullOrEmpty(row["2_DS_PCS_COIN"].ToString()) ? "" : row["2_DS_PCS_COIN"].ToString(),
                              COIN_DS_AMT_2 = string.IsNullOrEmpty(row["2_DS_AMT_COIN"].ToString()) ? "" : row["2_DS_AMT_COIN"].ToString(),
                              COIN_PHY_PCS_2 = string.IsNullOrEmpty(row["2_PHY_PCS_COIN"].ToString()) ? "" : row["2_PHY_PCS_COIN"].ToString(),
                              COIN_PHY_AMT_2 = string.IsNullOrEmpty(row["2_PHY_AMT_COIN"].ToString()) ? "" : row["2_PHY_AMT_COIN"].ToString(),
                              COIN_DIFF_PCS_2 = string.IsNullOrEmpty(row["2_DIFF_PCS_COIN"].ToString()) ? "" : row["2_DIFF_PCS_COIN"].ToString(),
                              //-----------
                              COIN_DS_PCS_1 = string.IsNullOrEmpty(row["1_DS_PCS_COIN"].ToString()) ? "" : row["1_DS_PCS_COIN"].ToString(),
                              COIN_DS_AMT_1 = string.IsNullOrEmpty(row["1_DS_AMT_COIN"].ToString()) ? "" : row["1_DS_AMT_COIN"].ToString(),
                              COIN_PHY_PCS_1 = string.IsNullOrEmpty(row["1_PHY_PCS_COIN"].ToString()) ? "" : row["1_PHY_PCS_COIN"].ToString(),
                              COIN_PHY_AMT_1 = string.IsNullOrEmpty(row["1_PHY_AMT_COIN"].ToString()) ? "" : row["1_PHY_AMT_COIN"].ToString(),
                              COIN_DIFF_PCS_1 = string.IsNullOrEmpty(row["1_DIFF_PCS_COIN"].ToString()) ? "" : row["1_DIFF_PCS_COIN"].ToString(),
                              //-----------
                              COIN_DS_PCS_001 = string.IsNullOrEmpty(row["001_DS_PCS_COIN"].ToString()) ? "" : row["001_DS_PCS_COIN"].ToString(),
                              COIN_DS_AMT_001 = string.IsNullOrEmpty(row["001_DS_AMT_COIN"].ToString()) ? "" : row["001_DS_AMT_COIN"].ToString(),
                              COIN_PHY_PCS_001 = string.IsNullOrEmpty(row["001_PHY_PCS_COIN"].ToString()) ? "" : row["001_PHY_PCS_COIN"].ToString(),
                              COIN_PHY_AMT_001 = string.IsNullOrEmpty(row["001_PHY_AMT_COIN"].ToString()) ? "" : row["001_PHY_AMT_COIN"].ToString(),
                              COIN_DIFF_PCS_001 = string.IsNullOrEmpty(row["001_DIFF_PCS_COIN"].ToString()) ? "" : row["001_DIFF_PCS_COIN"].ToString(),
                              //-----------
                              DetailPickupAmount = string.IsNullOrEmpty(row["DetailPickupAmount"].ToString()) ? "" : row["DetailPickupAmount"].ToString(),
                              reasonid = string.IsNullOrEmpty(row["reasonid"].ToString()) ? "" : row["reasonid"].ToString(),
                              remarks = string.IsNullOrEmpty(row["remarks"].ToString()) ? "" : row["remarks"].ToString(),
                              challannumber = string.IsNullOrEmpty(row["challannumber"].ToString()) ? "" : row["challannumber"].ToString(),
                              uniquecode = string.IsNullOrEmpty(row["uniquecode"].ToString()) ? "" : row["uniquecode"].ToString(),
                              requestno = string.IsNullOrEmpty(row["requestno"].ToString()) ? "" : row["requestno"].ToString(),
                              quantitycheque = string.IsNullOrEmpty(row["quantitycheque"].ToString()) ? "" : row["quantitycheque"].ToString(),
                              chequeaddress = string.IsNullOrEmpty(row["chequeaddress"].ToString()) ? "" : row["chequeaddress"].ToString(),
                              chequecustname = string.IsNullOrEmpty(row["chequecustname"].ToString()) ? "" : row["chequecustname"].ToString(),
                              StopClientCodeId = string.IsNullOrEmpty(row["StopClientCodeId"].ToString()) ? "" : row["StopClientCodeId"].ToString(),
                              IsSaveButtonVisible = string.IsNullOrEmpty(row["IsSaveButtonVisible"].ToString()) ? "" : row["IsSaveButtonVisible"].ToString(),
                              IsDfsVisible = string.IsNullOrEmpty(row["IsDfsVisible"].ToString()) ? "" : row["IsDfsVisible"].ToString(),
                              posno = string.IsNullOrEmpty(row["posno"].ToString()) ? "" : row["posno"].ToString(),
                              casherno = string.IsNullOrEmpty(row["casherno"].ToString()) ? "" : row["casherno"].ToString(),
                              shiftno = string.IsNullOrEmpty(row["shiftno"].ToString()) ? "" : row["shiftno"].ToString(),
                              activity = string.IsNullOrEmpty(row["activity"].ToString()) ? "" : row["activity"].ToString(),
                              NOTE_AMT_TOTAL = string.IsNullOrEmpty(row["NOTE_AMT_TOTAL"].ToString()) ? "" : row["NOTE_AMT_TOTAL"].ToString(),
                              COIN_AMT_TOTAL = string.IsNullOrEmpty(row["COIN_AMT_TOTAL"].ToString()) ? "" : row["COIN_AMT_TOTAL"].ToString(),
                              FINAL_AMT_TOTAL = string.IsNullOrEmpty(row["FINAL_AMT_TOTAL"].ToString()) ? "" : row["FINAL_AMT_TOTAL"].ToString(),
                              ByDenoAmt = string.IsNullOrEmpty(row["ByDenoAmt"].ToString()) ? "" : row["ByDenoAmt"].ToString(),
                              entryFrom = string.IsNullOrEmpty(row["entryFrom"].ToString()) ? "N/A" : row["entryFrom"].ToString(),
                              isExtraField1mandatory = string.IsNullOrEmpty(row["isExtraField1mandatory"].ToString()) ? "N/A" : row["isExtraField1mandatory"].ToString(),
                              ExtratColumn1_displayText = string.IsNullOrEmpty(row["ExtraField1_displayText"].ToString()) ? "N/A" : row["ExtraField1_displayText"].ToString(),
                              ExtratColumn1_maxlength = string.IsNullOrEmpty(row["ExtraField1_maxlength"].ToString()) ? "N/A" : row["ExtraField1_maxlength"].ToString(),
                              ExtratColumn1_minlength = string.IsNullOrEmpty(row["ExtraField1_minlength"].ToString()) ? "N/A" : row["ExtraField1_minlength"].ToString(),
                              ExtratColumn1_isalphanumeric = string.IsNullOrEmpty(row["ExtraField1_isAlphaNumeric"].ToString()) ? "N/A" : row["ExtraField1_isAlphaNumeric"].ToString()
                          }).ToList();
            }
            return deposite;
        }

        

        public List<classDepositeSlipUnderStopListATM> getDepositeSlipUnderStopListATM(classDepositeSlipDetails cdps)
        {
            List<classDepositeSlipUnderStopListATM> deposite = new List<classDepositeSlipUnderStopListATM>();
            cdpStopDAL objDAL = new cdpStopDAL();
            string spName = "CIT_GetPickupDetail_CDP_ATM_WITHDRWAL_MVC";
            DataSet ds = objDAL.DepositeSlipUnderStopListDALATM(cdps, spName);
            if (ds.Tables.Count != 0)
            {
                DataTable dt = ds.Tables[0];
                deposite = (from DataRow row in dt.Rows
                            select new classDepositeSlipUnderStopListATM()
                            {
                                cdpid = string.IsNullOrEmpty(row["cdpid"].ToString()) ? "" : row["cdpid"].ToString(),
                                sealno = string.IsNullOrEmpty(row["sealno"].ToString()) ? "" : row["sealno"].ToString(),
                                DetailPickupAmount = string.IsNullOrEmpty(row["DetailPickupAmount"].ToString()) ? "" : row["DetailPickupAmount"].ToString(),
                                billtocustomer = string.IsNullOrEmpty(row["billtocustomer"].ToString()) ? "" : row["billtocustomer"].ToString(),
                                customername = string.IsNullOrEmpty(row["customername"].ToString()) ? "" : row["customername"].ToString(),
                                FeederBranchName = string.IsNullOrEmpty(row["FeederBranchName"].ToString()) ? "" : row["FeederBranchName"].ToString()
                            }).ToList();
            }
            return deposite;
        }

        // priyanka 09012024
        public List<classDepositeSlipUnderStopListATM> getDepositeSlipUnderStopListATMcheque(classDepositeSlipDetails cdps)
        {
            List<classDepositeSlipUnderStopListATM> deposite = new List<classDepositeSlipUnderStopListATM>();
            cdpStopDAL objDAL = new cdpStopDAL();
            string spName = "CIT_GetCDPStopEntryCheque_MVC";
            DataSet ds = objDAL.DepositeSlipUnderStopListDALATM(cdps, spName);
            if (ds.Tables.Count != 0)
            {
                DataTable dt = ds.Tables[0];
                deposite = (from DataRow row in dt.Rows
                            select new classDepositeSlipUnderStopListATM()
                            {
                                cdpid = string.IsNullOrEmpty(row["cdpid"].ToString()) ? "" : row["cdpid"].ToString(),
                                sealno1 = string.IsNullOrEmpty(row["sealno"].ToString()) ? "" : row["sealno"].ToString(),
                                cilentcode = string.IsNullOrEmpty(row["StopClientCodeId"].ToString()) ? "" : row["StopClientCodeId"].ToString(),
                                pickupAmt = string.IsNullOrEmpty(row["pickupamount"].ToString())? "": string.Format("{0:0.00}", double.Parse(row["pickupamount"].ToString())),
                                pickupQty = string.IsNullOrEmpty(row["quantitycheque"].ToString()) ? "" : row["quantitycheque"].ToString(),
                                requestno = string.IsNullOrEmpty(row["requestno"].ToString()) ? "" : row["requestno"].ToString(),
                                sealno = string.IsNullOrEmpty(row["sealno1"].ToString()) ? "" : row["sealno1"].ToString()

                            }).ToList();
            }
            return deposite;
        }
        public List<classDepositeSlipUnderStopListCheque> getDepositeSlipUnderStopListCheque(classDepositeSlipDetails cdps)
        {
            List<classDepositeSlipUnderStopListCheque> deposite = new List<classDepositeSlipUnderStopListCheque>();
            cdpStopDAL objDAL = new cdpStopDAL();
            string spName = "CIT_GetChequePickupDataForEdit_MVC";
            DataSet ds = objDAL.DepositeSlipUnderStopListDALCheque(cdps, spName);
            if (ds.Tables.Count != 0)
            {
                DataTable dt = ds.Tables[0];
                deposite = (from DataRow row in dt.Rows
                            select new classDepositeSlipUnderStopListCheque()
                            {
                                ChequeAddress = string.IsNullOrEmpty(row["ChequeAddress"].ToString()) ? "" : row["ChequeAddress"].ToString(),
                                ChequeCustName = string.IsNullOrEmpty(row["ChequeCustName"].ToString()) ? "" : row["ChequeCustName"].ToString(),
                                PickupAmount = string.IsNullOrEmpty(row["PickupAmount"].ToString()) ? "" : row["PickupAmount"].ToString(),
                                RequestNo = string.IsNullOrEmpty(row["RequestNo"].ToString()) ? "" : row["RequestNo"].ToString(),
                                quantitycheque = Convert.ToInt32(string.IsNullOrEmpty(row["quantitycheque"].ToString()) ? "-1" : row["quantitycheque"].ToString()),
                                CdpId = string.IsNullOrEmpty(row["CdpId"].ToString()) ? "" : row["CdpId"].ToString(),
                                sealno = string.IsNullOrEmpty(row["sealno"].ToString()) ? "" : row["sealno"].ToString()
                            }).ToList();
            }
            return deposite;
        }

        public List<classCompletedStopInRouteList> getCompletedStopList(classDepositeSlipDetails cdps)
        {
            List<classCompletedStopInRouteList> deposite = new List<classCompletedStopInRouteList>();
            cdpStopDAL objDAL = new cdpStopDAL();
            string spName = "CIT_RouteSheetData_MVC";
            DataSet ds = objDAL.CompletedStopListDAL(cdps, spName);
            if (ds.Tables.Count != 0)
            {
                DataTable dt = ds.Tables[0];
                deposite = (from DataRow row in dt.Rows
                            select new classCompletedStopInRouteList()
                            {
                                dailyrunatmid = string.IsNullOrEmpty(row["dailyrunatmid"].ToString()) ? "" : row["dailyrunatmid"].ToString(),
                                billtocustomer = string.IsNullOrEmpty(row["billtocustomer"].ToString()) ? "" : row["billtocustomer"].ToString(),
                                km = string.IsNullOrEmpty(row["km"].ToString()) ? "" : row["km"].ToString(),
                                arrivaltime = string.IsNullOrEmpty(row["arrivaltime"].ToString()) ? "" : row["arrivaltime"].ToString(),
                                departuretime = string.IsNullOrEmpty(row["departuretime"].ToString()) ? "" : row["departuretime"].ToString(),
                                closeseal = string.IsNullOrEmpty(row["closeseal"].ToString()) ? "" : row["closeseal"].ToString(),
                                auditcount = string.IsNullOrEmpty(row["auditcount"].ToString()) ? "" : row["auditcount"].ToString(),
                                atmid = string.IsNullOrEmpty(row["atmid"].ToString()) ? "" : row["atmid"].ToString(),
                                atmnumber = string.IsNullOrEmpty(row["atmnumber"].ToString()) ? "" : row["atmnumber"].ToString(),
                                statusid = string.IsNullOrEmpty(row["statusid"].ToString()) ? "" : row["statusid"].ToString(),
                                rundate = string.IsNullOrEmpty(row["rundate"].ToString()) ? "" : row["rundate"].ToString(),
                                dailyrunid = string.IsNullOrEmpty(row["dailyrunid"].ToString()) ? "" : row["dailyrunid"].ToString(),
                                upperlockid = string.IsNullOrEmpty(row["upperlockid"].ToString()) ? "" : row["upperlockid"].ToString(),
                                lowerlockid = string.IsNullOrEmpty(row["lowerlockid"].ToString()) ? "" : row["lowerlockid"].ToString(),
                                statusname = string.IsNullOrEmpty(row["statusname"].ToString()) ? "" : row["statusname"].ToString(),
                                atmofficer1name = string.IsNullOrEmpty(row["atmofficer1name"].ToString()) ? "" : row["atmofficer1name"].ToString(),
                                rsp1 = string.IsNullOrEmpty(row["rsp1"].ToString()) ? "" : row["rsp1"].ToString(),
                                rsp2 = string.IsNullOrEmpty(row["rsp2"].ToString()) ? "" : row["rsp2"].ToString(),
                                comodity = string.IsNullOrEmpty(row["comodity"].ToString()) ? "" : row["comodity"].ToString(),
                                parcelvalue = string.IsNullOrEmpty(row["parcelvalue"].ToString()) ? "" : row["parcelvalue"].ToString(),
                                comodityid = string.IsNullOrEmpty(row["comodityid"].ToString()) ? "" : row["comodityid"].ToString(),
                                servicetype = string.IsNullOrEmpty(row["servicetype"].ToString()) ? "" : row["servicetype"].ToString(),
                                servicetypeid = string.IsNullOrEmpty(row["servicetypeid"].ToString()) ? "" : row["servicetypeid"].ToString(),
                                quantity = string.IsNullOrEmpty(row["quantity"].ToString()) ? "" : row["quantity"].ToString(),
                                servicegroupid = string.IsNullOrEmpty(row["servicegroupid"].ToString()) ? "" : row["servicegroupid"].ToString(),
                                iscounted = string.IsNullOrEmpty(row["iscounted"].ToString()) ? "" : row["iscounted"].ToString(),
                                oprresult = string.IsNullOrEmpty(row["oprresult"].ToString()) ? "" : row["oprresult"].ToString(),
                                stoptypeid = string.IsNullOrEmpty(row["stoptypeid"].ToString()) ? "" : row["stoptypeid"].ToString(),
                                swapamount = string.IsNullOrEmpty(row["swapamount"].ToString()) ? "" : row["swapamount"].ToString(),
                                repleamount = string.IsNullOrEmpty(row["repleamount"].ToString()) ? "" : row["repleamount"].ToString(),
                                atmamount = string.IsNullOrEmpty(row["atmamount"].ToString()) ? "" : row["atmamount"].ToString(),
                                operators = string.IsNullOrEmpty(row["operator"].ToString()) ? "" : row["operator"].ToString(),
                                atmofficer1id = string.IsNullOrEmpty(row["atmofficer1id"].ToString()) ? "" : row["atmofficer1id"].ToString(),
                                vehicleid = string.IsNullOrEmpty(row["vehicleid"].ToString()) ? "" : row["vehicleid"].ToString(),
                                isamtrequired = string.IsNullOrEmpty(row["isamtrequired"].ToString()) ? "" : row["isamtrequired"].ToString(),
                                isotccloserequired = string.IsNullOrEmpty(row["isotccloserequired"].ToString()) ? "" : row["isotccloserequired"].ToString(),
                                atmofficer2id = string.IsNullOrEmpty(row["atmofficer2id"].ToString()) ? "" : row["atmofficer2id"].ToString(),
                                atmsite = string.IsNullOrEmpty(row["atmsite"].ToString()) ? "" : row["atmsite"].ToString(),
                                atmstatusid = string.IsNullOrEmpty(row["atmstatusid"].ToString()) ? "" : row["atmstatusid"].ToString(),
                                shipmenttypeid = string.IsNullOrEmpty(row["shipmenttypeid"].ToString()) ? "" : row["shipmenttypeid"].ToString(),
                                runtypeid = string.IsNullOrEmpty(row["runtypeid"].ToString()) ? "" : row["runtypeid"].ToString(),
                                flmcallid = string.IsNullOrEmpty(row["flmcallid"].ToString()) ? "" : row["flmcallid"].ToString(),
                                DBCheque = string.IsNullOrEmpty(row["DBCheque"].ToString()) ? "" : row["DBCheque"].ToString(),
                                StopAtm = string.IsNullOrEmpty(row["StopAtm"].ToString()) ? "" : row["StopAtm"].ToString(),
                                vehicletypeid = string.IsNullOrEmpty(row["vehicletypeid"].ToString()) ? "" : row["vehicletypeid"].ToString()
                            }).ToList();
            }
            return deposite;
        }

        public List<headerInformation> viewHeaderInformationBAL(string stopID)
        {
            List<headerInformation> HList = new List<headerInformation>();
            cdpStopDAL objDAL = new cdpStopDAL();
            try
            {
                string spName = "CIT_ViewHeaderDetail_MVC";
                string param = "dailyrunid";
                DataSet ds = objDAL.getStopClientCodeDataDAL(spName, param, stopID);
                if (ds.Tables.Count != 0)
                {
                    DataTable dt = ds.Tables[0];
                    HList = (from DataRow row in dt.Rows
                                      select new headerInformation()
                                      {
                                          dailyrunid = string.IsNullOrEmpty(row["dailyrunid"].ToString()) ? "0" : row["dailyrunid"].ToString(),
                                          routeno = string.IsNullOrEmpty(row["routeno"].ToString()) ? "N/A" : row["routeno"].ToString(),
                                          rundate = string.IsNullOrEmpty(row["rundate"].ToString()) ? "N/A" : row["rundate"].ToString(),
                                          vehicleno = string.IsNullOrEmpty(row["vehicleno"].ToString()) ? "N/A" : row["vehicleno"].ToString(),
                                          crew1 = string.IsNullOrEmpty(row["crew1"].ToString()) ? "N/A" : row["crew1"].ToString(),
                                          crew2 = string.IsNullOrEmpty(row["crew2"].ToString()) ? "N/A" : row["crew2"].ToString(),
                                          cellnumber1 = string.IsNullOrEmpty(row["cellnumber1"].ToString()) ? "N/A" : row["cellnumber1"].ToString(),
                                          cellnumber2 = string.IsNullOrEmpty(row["cellnumber2"].ToString()) ? "N/A" : row["cellnumber2"].ToString(),
                                          driver = string.IsNullOrEmpty(row["driver"].ToString()) ? "N/A" : row["driver"].ToString(),
                                          Gunman1 = string.IsNullOrEmpty(row["Gunman1"].ToString()) ? "N/A" : row["Gunman1"].ToString(),
                                          Gunman2 = string.IsNullOrEmpty(row["Gunman2"].ToString()) ? "N/A" : row["Gunman2"].ToString(),
                                          Loader1 = string.IsNullOrEmpty(row["Loader1"].ToString()) ? "N/A" : row["Loader1"].ToString(),
                                          Loader2 = string.IsNullOrEmpty(row["Loader2"].ToString()) ? "N/A" : row["Loader2"].ToString(),
                                          kmout = string.IsNullOrEmpty(row["kmout"].ToString()) ? "N/A" : row["kmout"].ToString(),
                                          starttime = string.IsNullOrEmpty(row["starttime"].ToString()) ? "N/A" : row["starttime"].ToString()
                                      }).ToList();
                }
                return HList;
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStopPage viewHeaderInformationBAL Error : " + ex.Message);
                return HList;
            }
        }

        public List<DepositeBindingDataATM> GetDepositeBindingDataATMBAL(string cdpid)
        {
            List<DepositeBindingDataATM> HList = new List<DepositeBindingDataATM>();
            cdpStopDAL objDAL = new cdpStopDAL();
            try
            {
                string spName = "CIT_GetAtmWithdrawalDataForEdit_MVC";
                string param = "cdpid";
                DataSet ds = objDAL.GetAtmWithdrawalDataForEditDAL(spName, param, cdpid);
                if (ds.Tables.Count != 0)
                {
                    DataTable dt = ds.Tables[0];
                    HList = (from DataRow row in dt.Rows
                             select new DepositeBindingDataATM()
                             {
                                 Cdpid = string.IsNullOrEmpty(row["cdpid"].ToString()) ? "0" : row["cdpid"].ToString(),
                                 BillToCustomerid = Convert.ToInt32(string.IsNullOrEmpty(row["billtocustomerid_Withdrawal"].ToString()) ? "N/A" : row["billtocustomerid_Withdrawal"].ToString()),
                                 CustomerId = Convert.ToInt32(string.IsNullOrEmpty(row["customerid_Withdrawal"].ToString()) ? "N/A" : row["customerid_Withdrawal"].ToString()),
                                 FeederBranchid = Convert.ToInt32(string.IsNullOrEmpty(row["feederbranchid_Withdrawal"].ToString()) ? "N/A" : row["feederbranchid_Withdrawal"].ToString()),
                                 Sealno = string.IsNullOrEmpty(row["sealno"].ToString()) ? "N/A" : row["sealno"].ToString(),
                                 W2000 = string.IsNullOrEmpty(row["dsn2000_pcs"].ToString()) ? "N/A" : row["dsn2000_pcs"].ToString(),
                                 W2000_Amt = string.IsNullOrEmpty(row["dsn2000_amt"].ToString()) ? "N/A" : row["dsn2000_amt"].ToString(),
                                 W500 = string.IsNullOrEmpty(row["dsn500_pcs"].ToString()) ? "N/A" : row["dsn500_pcs"].ToString(),
                                 W500_Amt = string.IsNullOrEmpty(row["dsn500_amt"].ToString()) ? "N/A" : row["dsn500_amt"].ToString(),
                                 W200 = string.IsNullOrEmpty(row["dsn200_pcs"].ToString()) ? "N/A" : row["dsn200_pcs"].ToString(),
                                 W200_Amt = string.IsNullOrEmpty(row["dsn200_amt"].ToString()) ? "N/A" : row["dsn200_amt"].ToString(),
                                 W100 = string.IsNullOrEmpty(row["dsn100_pcs"].ToString()) ? "N/A" : row["dsn100_pcs"].ToString(),
                                 W100_Amt = string.IsNullOrEmpty(row["dsn100_amt"].ToString()) ? "N/A" : row["dsn100_amt"].ToString(),
                                 W50 = string.IsNullOrEmpty(row["dsn50_pcs"].ToString()) ? "N/A" : row["dsn50_pcs"].ToString(),
                                 W50_Amt = string.IsNullOrEmpty(row["dsn50_amt"].ToString()) ? "N/A" : row["dsn50_amt"].ToString(),
                                 W2000_Actual = string.IsNullOrEmpty(row["actualpickup_2000"].ToString()) ? "N/A" : row["actualpickup_2000"].ToString(),
                                 W500_Actual = string.IsNullOrEmpty(row["actualpickup_500"].ToString()) ? "N/A" : row["actualpickup_500"].ToString(),
                                 W200_Actual = string.IsNullOrEmpty(row["actualpickup_200"].ToString()) ? "N/A" : row["actualpickup_200"].ToString(),
                                 W100_Actual = string.IsNullOrEmpty(row["actualpickup_100"].ToString()) ? "N/A" : row["actualpickup_100"].ToString(),
                                 W50_Actual = string.IsNullOrEmpty(row["actualpickup_50"].ToString()) ? "N/A" : row["actualpickup_50"].ToString(),
                                 W2000_Diff = string.IsNullOrEmpty(row["diff_2000"].ToString()) ? "N/A" : row["diff_2000"].ToString(),
                                 W500_Diff = string.IsNullOrEmpty(row["diff_500"].ToString()) ? "N/A" : row["diff_500"].ToString(),
                                 W200_Diff = string.IsNullOrEmpty(row["diff_200"].ToString()) ? "N/A" : row["diff_200"].ToString(),
                                 W100_Diff = string.IsNullOrEmpty(row["diff_100"].ToString()) ? "N/A" : row["diff_100"].ToString(),
                                 W50_Diff = string.IsNullOrEmpty(row["diff_50"].ToString()) ? "N/A" : row["diff_50"].ToString()
                             }).ToList();
                }
                return HList;
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStopPage GetDepositeBindingDataATMBAL Error : " + ex.Message);
                return HList;
            }
        }

        public List<classDepositeSlipUnderStopList> GetDepositeBindingDataChequeBAL(string cdpid)
        {
            List<classDepositeSlipUnderStopList> HList = new List<classDepositeSlipUnderStopList>();
            cdpStopDAL objDAL = new cdpStopDAL();
            try
            {
                string spName = "CIT_GetChequeDataForEdit_MVC";
                string param = "cdpid";
                DataSet ds = objDAL.GetAtmWithdrawalDataForEditDAL(spName, param, cdpid);
                if (ds.Tables.Count != 0)
                {
                    DataTable dt = ds.Tables[0];
                    HList = (from DataRow row in dt.Rows
                             select new classDepositeSlipUnderStopList()
                             {
                                 cdpid = string.IsNullOrEmpty(row["cdpid"].ToString()) ? "0" : row["cdpid"].ToString(),
                                 requestno = Convert.ToString(string.IsNullOrEmpty(row["requestno"].ToString()) ? "N/A" : row["requestno"].ToString()),
                                 StopClientCodeId = string.IsNullOrEmpty(row["stopclientcodeid"].ToString()) ? "N/A" : row["stopclientcodeid"].ToString(),
                                 DetailPickupAmount = string.IsNullOrEmpty(row["pickupamount"].ToString()) ? "N/A" : row["pickupamount"].ToString(),
                                 quantitycheque = string.IsNullOrEmpty(row["quantitycheque"].ToString()) ? "N/A" : row["quantitycheque"].ToString(),
                                 chequecustname = Convert.ToString(string.IsNullOrEmpty(row["chequecustname"].ToString()) ? "N/A" : row["chequecustname"].ToString()),
                                 chequeaddress = Convert.ToString(string.IsNullOrEmpty(row["chequeaddress"].ToString()) ? "N/A" : row["chequeaddress"].ToString()),
                                 sealno = Convert.ToString(string.IsNullOrEmpty(row["sealno"].ToString()) ? "N/A" : row["sealno"].ToString()),

                             }).ToList();
                }
                return HList;
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStopPage GetDepositeBindingDataChequeBAL Error : " + ex.Message);
                return HList;
            }
        }


        public List<depSlipDetails> getDepositeSlipsDetailsBAL(string dailyrunStopId, string isBrinksIndiaURL)
        {
            List<depSlipDetails> brList = new List<depSlipDetails>();
            cdpStopDAL objDAL = new cdpStopDAL();
            try
            {
                string spName = "CIT_GetImagePath_MVC";
                DataSet ds = objDAL.getDepositeSlipsDetailsDal(spName, dailyrunStopId, isBrinksIndiaURL);

                if (ds.Tables.Count != 0)
                {
                    DataTable dt = ds.Tables[0];
                    //string cdpSiteURL = ConfigurationManager.AppSettings["cdpSiteURL"];
                    //string photoPathURL = ConfigurationManager.AppSettings["photoPath"];
                    string cdpSiteURL = "https://brinksindia.com/CDPStopEntry";
                    string photoPathURL = "https://cit.brinksindia.com/";


                    brList = (from DataRow row in dt.Rows
                              select new depSlipDetails()
                              {
                                  photoid = string.IsNullOrEmpty(row["photoid"].ToString()) ? "N/A" : row["photoid"].ToString(),
                                  dailyrunstopid = string.IsNullOrEmpty(row["dailyrunstopid"].ToString()) ? "N/A" : row["dailyrunstopid"].ToString(),
                                  capturedon = string.IsNullOrEmpty(row["capturedon"].ToString()) ? "N/A" : row["capturedon"].ToString(),
                                  depslipno = string.IsNullOrEmpty(row["depslipno"].ToString()) ? "N/A" : row["depslipno"].ToString(),
                                  sealno = string.IsNullOrEmpty(row["sealno"].ToString()) ? "N/A" : row["sealno"].ToString(),
                                  phototype = string.IsNullOrEmpty(row["phototype"].ToString()) ? "N/A" : row["phototype"].ToString(),
                                  photoURL = ConvertPhotoURL(string.IsNullOrEmpty(row["photoURL"].ToString()) ? "N/A" : row["photoURL"].ToString(), cdpSiteURL, photoPathURL)
                              }).ToList();
                }

                errorLogging.logError("CDPStopPage getDepositeSlipsDetailsBAL Success");
                return brList;
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStopPage getDepositeSlipsDetailsBAL Error: " + ex.Message);
                return brList;
            }
        }

        private string ConvertPhotoURL(string photoURL, string cdpSiteURL, string photoPathURL)
        {
            photoURL = photoURL.Replace("\\", "/");
            string targetString = "PDAPhoto";

            if (cdpSiteURL.StartsWith("https://"))
            {

                if (photoURL.Contains(targetString))
                {

                    int index = photoURL.IndexOf(targetString);
                    string newURL = photoPathURL + photoURL.Substring(index);

                    return newURL;
                }
            }
            return photoURL;
        }

        public List<ImageModel> getSignatureDetailsBAL(string dailyrunStopId, string StopClientCodeID, string cdpid)
        {
            List<ImageModel> imgList = new List<ImageModel>();
            ImageModel img = new ImageModel();
            cdpStopDAL objDAL = new cdpStopDAL();
            try
            {
                string spName = "CIT_GetSignature_MVC";
                DataSet ds = objDAL.getSignatureDetailsDal(spName, dailyrunStopId, StopClientCodeID, cdpid);
                if (ds.Tables.Count != 0)
                {
                    DataTable dt = ds.Tables[0];
                    if (dt.Rows.Count > 0)
                    {
                        string type = Convert.ToString(dt.Rows[0]["type"]);
                        //string.IsNullOrEmpty(row["photoid"].ToString()) ? "N/A" : row["photoid"].ToString()
                        img.cdpid = Convert.ToString(dt.Rows[0]["cdpid"]);
                        img.dailyrunStopId = Convert.ToString(dt.Rows[0]["dailyrunStopId"]);
                        img.type = Convert.ToString(dt.Rows[0]["type"]);
                        img.path = Convert.ToString(dt.Rows[0]["path"]);
                        //Encoding.ASCII.GetBytes(
                        //dt.Rows[0]["varbinary_sign"].ToString().
                        if (type == "table")
                        {
                            //img.sign = Convert.ToBase64String((byte[])dt.Rows[0]["sign"]);
                            img.sign = dt.Rows[0]["sign"].ToString();
                            //img.Data = (byte[])dt.Rows[0]["varbinary_sign"];
                            img.Data = (byte[])dt.Rows[0]["sign"];

                        }
                        else
                        {
                            img.sign = string.Empty;
                        }
                        imgList.Add(img);
                    }
                    //brList = (from DataRow row in dt.Rows
                    //          select new ImageModel()
                    //          {
                    //              Id = Convert.ToInt32(string.IsNullOrEmpty(row["Id"].ToString()) ? "0" : row["Id"].ToString()),
                    //              Name = string.IsNullOrEmpty(row["Name"].ToString()) ? "N/A" : row["Name"].ToString(),
                    //              image = Convert.ToBase64String((byte[])row["ContentType"].ToString() ? "N/A" : row["ContentType"].ToString()),
                    //          }).ToList();
                }
                errorLogging.logError("CDPStopPage getSignatureDetailsBAL Success");
                return imgList;
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStopPage getSignatureDetailsBAL Error : " + ex.Message);
                return imgList;
            }
        }

        //------25-3-2022 CDP List
        public List<cdpList> getCDPListBAL(searchCdplist cdp)
        {
            List<cdpList> brList = new List<cdpList>();
            cdpStopDAL objDAL = new cdpStopDAL();
            try
            {
                string spName = "CIT_GetCdpDataForMailListing_MVC";
                DataSet ds = objDAL.getCDPListDAL(cdp, spName);
                if (ds.Tables.Count != 0)
                {
                    DataTable dt = ds.Tables[0];
                    brList = (from DataRow row in dt.Rows
                              select new cdpList()
                              {
                                  cdpid = string.IsNullOrEmpty(row["cdpid"].ToString()) ? "" : row["cdpid"].ToString(),
                                  branch = string.IsNullOrEmpty(row["branchname"].ToString()) ? "" : row["branchname"].ToString(),
                                  stopid = string.IsNullOrEmpty(row["stopname"].ToString()) ? "-1" : row["stopname"].ToString(),
                                  custstopid = string.IsNullOrEmpty(row["customerunid"].ToString()) ? "" : row["customerunid"].ToString(),
                                  depslipno = string.IsNullOrEmpty(row["depslipno"].ToString()) ? "" : row["depslipno"].ToString(),
                                  stopname = string.IsNullOrEmpty(row["stopdesc"].ToString()) ? "" : row["stopdesc"].ToString(),
                                  addedon = string.IsNullOrEmpty(row["addedon"].ToString()) ? "" : row["addedon"].ToString(),
                                  slipAmt = string.IsNullOrEmpty(row["TotalAmtDS"].ToString()) ? "" : row["TotalAmtDS"].ToString(),
                                  PhyAmt = string.IsNullOrEmpty(row["TotalAmtPC"].ToString()) ? "" : row["TotalAmtPC"].ToString(),
                                  disc = string.IsNullOrEmpty(row["DiscrepAmt"].ToString()) ? "" : row["DiscrepAmt"].ToString(),
                                  stoptype = string.IsNullOrEmpty(row["stoptype"].ToString()) ? "" : row["stoptype"].ToString(),
                                  entryfrom = string.IsNullOrEmpty(row["entryfrom"].ToString()) ? "" : row["entryfrom"].ToString(),
                                  pickupDate = string.IsNullOrEmpty(row["pickupdate"].ToString()) ? "" : Convert.ToDateTime(row["pickupdate"].ToString()).ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture),
                                  branchid = string.IsNullOrEmpty(row["branchid"].ToString()) ? "" : row["branchid"].ToString()
                              }).ToList();
                }
                errorLogging.logError("CDPStopPage getCDPListBAL Success");
                //cdp.stopList = brList;
                return brList;
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStopPage getCDPListBAL Error : " + ex.Message);
                return null;
            }
        }

        //--------Adhoc Charges---------

        public List<AdhocDataModel> GetAdhocBillingDataBAL(string branchid, string billtocustomer, string stopname,string fromdate,string todate, string stoptype, string status)
        {
            List<AdhocDataModel> HList = new List<AdhocDataModel>();
            cdpStopDAL objDAL = new cdpStopDAL();
            try
            {
                string spName = "uspGetAdhocStopForCharges_ADHOCBILLING";

                //string finalBranchId = (string.IsNullOrEmpty(branchid) || branchid == "0")
                //                        ? (SessionParam.User_BranchIDs ?? "0")
                //                        : branchid;
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@branchid", string.IsNullOrWhiteSpace(branchid) ? "0" : branchid),
                    new SqlParameter("@billtocustomer", string.IsNullOrWhiteSpace(billtocustomer) ? "0" : billtocustomer),
                    new SqlParameter("@stopname", string.IsNullOrWhiteSpace(stopname) ? "0" : stopname),
                    new SqlParameter("@fromdate",string.IsNullOrEmpty(fromdate)? string.Empty: DateTime.Parse(fromdate).ToString("MM/dd/yyyy")),
                    new SqlParameter("@todate",string.IsNullOrEmpty(todate)? string.Empty: DateTime.Parse(todate).ToString("MM/dd/yyyy")),
                    new SqlParameter("@stoptype", string.IsNullOrWhiteSpace(stoptype) ? (object)DBNull.Value : stoptype),
                    new SqlParameter("@statusid", string.IsNullOrWhiteSpace(status) ? (object)DBNull.Value : status),
                    new SqlParameter("@branchids", SessionParam.User_BranchIDs)
            };

                DataSet ds = objDAL.getDataWithParameterDAL(spName, parameters);

                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    DataTable dt = ds.Tables[0];
                    HList = (from DataRow row in dt.Rows
                             select new AdhocDataModel()
                             {
                                 dailyrunstopid = string.IsNullOrEmpty(row["dailyrunstopid"].ToString()) ? "" : row["dailyrunstopid"].ToString(),
                                 cdpid = string.IsNullOrEmpty(row["cdpid"].ToString()) ? "" : row["cdpid"].ToString(),
                                 branchid = string.IsNullOrEmpty(row["branchname"].ToString()) ? "" : row["branchname"].ToString(),
                                 stopId = string.IsNullOrEmpty(row["stopname"].ToString()) ? "" : row["stopname"].ToString(),
                                 branchName = string.IsNullOrEmpty(row["branchname"].ToString()) ? "" : row["branchname"].ToString(),
                                 dateOfTransit = string.IsNullOrEmpty(row["pickupdate"].ToString()) ? "" : row["pickupdate"].ToString(),
                                 bankName = string.IsNullOrEmpty(row["billtocustomer"].ToString()) ? "" : row["billtocustomer"].ToString(),
                                 fromLocation = string.IsNullOrEmpty(row["fromlocation"].ToString()) ? "" : row["fromlocation"].ToString(),
                                 toLocation = string.IsNullOrEmpty(row["tolocation"].ToString()) ? "" : row["tolocation"].ToString(),
                                 amount = string.IsNullOrEmpty(row["pickupamount"].ToString()) ? "" : row["pickupamount"].ToString(),
                                 type = string.IsNullOrEmpty(row["stoptypename"].ToString()) ? "" : row["stoptypename"].ToString(),
                                 Status = string.IsNullOrEmpty(row["Status"].ToString()) ? " " : row["Status"].ToString(),
                                 stop = string.IsNullOrEmpty(row["stopid"].ToString()) ? " " : row["stopid"].ToString(),
                                 AdhocId = string.IsNullOrEmpty(row["AdhocId"].ToString()) ? " " : row["AdhocId"].ToString(),
                                 ADD_EDIT = string.IsNullOrEmpty(row["ADD_EDIT"].ToString()) ? " " : row["ADD_EDIT"].ToString(),
                                 isEditIconVisible = string.IsNullOrEmpty(row["isEditIconVisible"].ToString()) ? " " : row["isEditIconVisible"].ToString(),
                                 isBMApprovedIconVisible = string.IsNullOrEmpty(row["isBMApprovedIconVisible"].ToString()) ? " " : row["isBMApprovedIconVisible"].ToString(),
                                 isHOApprovedIconVisible = string.IsNullOrEmpty(row["isHOApprovedIconVisible"].ToString()) ? " " : row["isHOApprovedIconVisible"].ToString(),
                                 TotalCharges = string.IsNullOrEmpty(row["TotalCharges"].ToString()) ? " " : row["TotalCharges"].ToString(),
                                 displaytype = string.IsNullOrEmpty(row["displayStoptypeName"].ToString()) ? " " : row["displayStoptypeName"].ToString(),
                                 adhoc_requestno = string.IsNullOrEmpty(row["adhoc_requestno"].ToString()) ? " " : row["adhoc_requestno"].ToString(),
                                 adhoc_dailyrunid = string.IsNullOrEmpty(row["dailyrunid"].ToString()) ? " " : row["dailyrunid"].ToString(),
                                 RouteNo = string.IsNullOrEmpty(row["routeno"].ToString()) ? " " : row["routeno"].ToString(),
                             }).ToList();
                }
                return HList;
            }
            catch (Exception ex)
            {
                //errorLogging.logError("CDPStopPage GetDepositeBindingDataChequeBAL Error : " + ex.Message);
                return HList;
            }
        }

        public DataSet GetGridDataByDailyRunStopId(string dailyRunStopId, string typeValue)
        {
            cdpStopDAL objDAL = new cdpStopDAL();
            SqlParameter[] parameters = new SqlParameter[]
            {
                 new SqlParameter("@dailyrunstopid", dailyRunStopId),
                  new SqlParameter("@stoptype", typeValue)
            };

            DataSet ds = objDAL.getDataWithParameterDAL("uspGetAdhocDenomination_AddMode_ADHOCBILLING", parameters);

            return ds;
        }

        public AdhocChargesModel SaveAdhocChargesBAL(AdhocChargesModel model)
        {
            cdpStopDAL objDAL = new cdpStopDAL();
            try
            {
                model = objDAL.SaveAdhocChargesDAL(model);

                return model;
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStopPage SaveAdhocChargesBAL Error : " + ex.Message);
                return model;
            }
        }
        public AdhocChargesModel GetDailyRunsStopDetailsBAL(string AdhocId)
        {
            cdpStopDAL objDAL = new cdpStopDAL();
            AdhocChargesModel model = new AdhocChargesModel();

            try
            {
                model = objDAL.GetDailyRunsStopDetailsDAL(AdhocId);
                return model;
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStopPage GetDailyRunsStopDetailsBAL Error : " + ex.Message);
                return model;
            }
        }

        public int SaveFileUpload(string filename, string originalFileName, string filePath, long adhocId)
        {
            cdpStopDAL objDAL = new cdpStopDAL();
            return objDAL.InsertFileUpload(filename, originalFileName, filePath, adhocId);
        }
        public AdhocChargesModel ApprovedAdhocChargesBal(AdhocChargesModel model)
        {
            cdpStopDAL objDAL = new cdpStopDAL();
            try
            {
                model = objDAL.ApprovedAdhocChargesDAL(model);

                return model;
            }
            catch (Exception ex)
            {
                errorLogging.logError("ApprovedAdhocCharges Error : " + ex.Message);
                return model;
            }

        }
        public RejectionModel SubmitRejectionBal(RejectionModel model)
        {
            cdpStopDAL objDAL = new cdpStopDAL();
            try
            {
                 model = objDAL.SubmitRejectionDAL(model);

                return model;
            }
            catch (Exception ex)
            {
                errorLogging.logError("SubmitRejection Error : " + ex.Message);
                return model;
            }

        }
        //Remidance
        public AdhocBillingRemidance SaveRemInterFixedChargesBAL(AdhocBillingRemidance model)
        {
            cdpStopDAL objDAL = new cdpStopDAL();
            try
            {
                model = objDAL.SaveRemInterFixedChargesDAL(model);

                return model;
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStopPage SaveRemInterFixedChargesBAL Error : " + ex.Message);
                return model;
            }

        }
        public AdhocBillingRemidance GetDailyRunsStopRemittanceBAL(string AdhocId)
        {
            cdpStopDAL objDAL = new cdpStopDAL();
            AdhocBillingRemidance model = new AdhocBillingRemidance();

            try
            {
                model = objDAL.GetDailyRunsStopRemittanceDAL(AdhocId);
                return model;
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStopPage GetDailyRunsStopRemittanceBAL Error : " + ex.Message);
                return model;
            }
        }
        public List<UploadedFile> GetUploadedFilesbal(long dailyrunstopid)
        {
            cdpStopDAL objDAL = new cdpStopDAL();
            List<UploadedFile> files = new List<UploadedFile>();

            try
            {
                files = objDAL.GetUploadedFilesdal(dailyrunstopid);
                return files;
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStopPage GetUploadedFilesBAL Error : " + ex.Message);
                return new List<UploadedFile>();
            }
        }
        public AdhocBillingRemidance ApprovedRemidanceChargesBal(AdhocBillingRemidance model)
        {
            cdpStopDAL objDAL = new cdpStopDAL();
            try
            {
                model = objDAL.ApprovedRemidanceChargesDAL(model);

                return model;
            }
            catch (Exception ex)
            {
                errorLogging.logError("ApprovedAdhocCharges Error : " + ex.Message);
                return model;
            }

        }
        public NoChargePickup SaveNoChargeBal(NoChargePickup model)
        {
            cdpStopDAL objDAL = new cdpStopDAL();
            try
            {
                model = objDAL.SaveNoChargeDAL(model);

                return model;
            }
            catch (Exception ex)
            {
                errorLogging.logError("ApprovedAdhocCharges Error : " + ex.Message);
                return model;
            }

        }
        public AdhocBillingRemidance ApprovedNoChargesBal(AdhocBillingRemidance model)
        {
            cdpStopDAL objDAL = new cdpStopDAL();
            try
            {
                model = objDAL.ApprovedNOChargesDAL(model);

                return model;
            }
            catch (Exception ex)
            {
                errorLogging.logError("ApprovedAdhocCharges Error : " + ex.Message);
                return model;
            }

        }
    }
}