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

namespace CDPStopEntry.CDP_BAL
{
    public class mbcFinalizeBAL
    {
        public List<mbcbranch> getBranchListBAL(string branchids)
        {
            List<mbcbranch> brList = new List<mbcbranch>();
            mbcFinalizeDAL objDAL = new mbcFinalizeDAL();
            try
            {
                string spName = "MBC_GetBranch";
                string param = "branchids";
                DataSet ds = objDAL.getBranchDataDAL(spName, param, branchids);
                if (ds.Tables.Count != 0)
                {
                    DataTable dt = ds.Tables[0];
                    brList = (from DataRow row in dt.Rows
                              select new mbcbranch()
                              {
                                  branchid = Convert.ToInt32(string.IsNullOrEmpty(row["branchid"].ToString()) ? "-1" : row["branchid"].ToString()),
                                  branchname = string.IsNullOrEmpty(row["branchname"].ToString()) ? "-1" : row["branchname"].ToString()
                              }).ToList();
                }
                errorLogging.logError("MBCFinalize getBranchListBAL Success");
                return brList;
            }
            catch (Exception ex)
            {
                errorLogging.logError("MBCFinalize getBranchListBAL Error : " + ex.Message);
                return brList;
            }
        }
        public List<mbcbillingCustomer> GetBillingCustomerBAL(string branchids)
        {
            List<mbcbillingCustomer> brList = new List<mbcbillingCustomer>();
            mbcFinalizeDAL objDAL = new mbcFinalizeDAL();
            try
            {
                DataSet dscustomer = new DataSet();
                string proc = "MBC_GetBillingCustomer";
                dscustomer = objDAL.getDataWithoutParameterDAL(proc);
                if (dscustomer.Tables.Count != 0)
                {
                    DataTable dt = dscustomer.Tables[0];
                    brList = (from DataRow row in dt.Rows
                              select new mbcbillingCustomer()
                              {
                                  billtocustomerid = Convert.ToInt32(string.IsNullOrEmpty(row["billtocustomerid"].ToString()) ? "-1" : row["billtocustomerid"].ToString()),
                                  billtocustomer = string.IsNullOrEmpty(row["billtocustomer"].ToString()) ? "-1" : row["billtocustomer"].ToString()
                              }).ToList();
                }
                errorLogging.logError("MBCFinalize getcustomerListBAL Success");
                return brList;
            }
            catch (Exception ex)
            {
                errorLogging.logError("MBCFinalize getcustomerListBAL Error : " + ex.Message);
                return brList;
            }
        }
        public List<mbcbillingEmployee> GetBillingEmpoyeeBAL(string branchids)
        {
            List<mbcbillingEmployee> brList = new List<mbcbillingEmployee>();
            mbcFinalizeDAL objDAL = new mbcFinalizeDAL();
            try
            {
                DataSet dscustomer = new DataSet();
                //string proc = "MBC_GetEmployee";
                //dscustomer = objDAL.getDataWithoutParameterDAL(proc);
                string spName = "MBC_GetEmployee";
                string param = "branchid";
                dscustomer = objDAL.getBranchDataDAL(spName, param, branchids);
                if (dscustomer.Tables.Count != 0)
                {
                    DataTable dt = dscustomer.Tables[0];
                    string empname = string.Empty;
                    brList = (from DataRow row in dt.Rows
                              select new mbcbillingEmployee()
                              {

                                  employeeid = Convert.ToInt32(string.IsNullOrEmpty(row["employeeid"].ToString()) ? "-1" : row["employeeid"].ToString()),
                                  employeename = row["employeename"].ToString() + " - " + row["employeerole"].ToString(),
                                  employeerole = string.IsNullOrEmpty(row["employeerole"].ToString()) ? "N/A" : row["employeerole"].ToString()
                              }).ToList();
                }
                errorLogging.logError("MBCFinalize GetBillingEmpoyeeBAL Success");
                return brList;
            }
            catch (Exception ex)
            {
                errorLogging.logError("MBCFinalize GetBillingEmpoyeeBAL Error : " + ex.Message);
                return brList;
            }
        }
        public List<mbcbRejectedReason> GetBillingRejectedBAL()
        {
            List<mbcbRejectedReason> brList = new List<mbcbRejectedReason>();
            mbcFinalizeDAL objDAL = new mbcFinalizeDAL();
            try
            {
                DataSet dscustomer = new DataSet();
                string proc = "MBC_GetCanceledReason";
                dscustomer = objDAL.getDataWithoutParameterDAL(proc);
                if (dscustomer.Tables.Count != 0)
                {
                    DataTable dt = dscustomer.Tables[0];
                    brList = (from DataRow row in dt.Rows
                              select new mbcbRejectedReason()
                              {
                                  rejectedreasonid = Convert.ToInt32(string.IsNullOrEmpty(row["rejectedreasonid"].ToString()) ? "-1" : row["rejectedreasonid"].ToString()),
                                  rejectedreason = string.IsNullOrEmpty(row["rejectedreason"].ToString()) ? "N/A" : row["rejectedreason"].ToString()
                              }).ToList();
                }
                errorLogging.logError("MBCFinalize GetBillingRejectedBAL Success");
                return brList;
            }
            catch (Exception ex)
            {
                errorLogging.logError("MBCFinalize GetBillingRejectedBAL Error : " + ex.Message);
                return brList;
            }
        }

        public List<mbcServiceCustomer> getMBCServiceCustomerBAL(string billtocustomerid)
        {
            List<mbcServiceCustomer> brList = new List<mbcServiceCustomer>();
            cdpStopDAL objDAL = new cdpStopDAL();
            try
            {
                string spName = "MBC_GetServiceCustomer";
                string param = "billtocustomerid";
                DataSet ds = objDAL.getBranchDataDAL(spName, param, billtocustomerid);
                if (ds.Tables.Count != 0)
                {
                    DataTable dt = ds.Tables[0];
                    brList = (from DataRow row in dt.Rows
                              select new mbcServiceCustomer()
                              {
                                  customerid = Convert.ToInt32(string.IsNullOrEmpty(row["customerid"].ToString()) ? "-1" : row["customerid"].ToString()),
                                  customername = string.IsNullOrEmpty(row["customername"].ToString()) ? "-1" : row["customername"].ToString()
                              }).ToList();
                }
                errorLogging.logError("MBCFinalizeBAL getMBCServiceCustomerListBAL Success");
                return brList;
            }
            catch (Exception ex)
            {
                errorLogging.logError("MBCFinalizeBAL getMBCServiceCustomerListBAL Error : " + ex.Message);
                return brList;
            }
        }
        public searchMBCStopModel getMBCFinalizeListBAL(searchMBCStopModel cdp)
        {
            List<mbcFinalizeList> brList = new List<mbcFinalizeList>();
            List<EmployeeList> empList = new List<EmployeeList>();
            mbcFinalizeDAL objDAL = new mbcFinalizeDAL();
            try
            {
                string spName = "MBC_GetMBCStopsForFinalize";
                DataSet ds = objDAL.getMBCFinalizeListDAL(cdp, spName);
                if (ds.Tables.Count != 0)
                {
                    DataTable dt = ds.Tables[0];
                    DataTable dt1 = ds.Tables[1];
                    brList = (from DataRow row in dt.Rows
                              select new mbcFinalizeList()
                              {
                                  rundate = string.IsNullOrEmpty(row["rundate"].ToString()) ? "" : row["rundate"].ToString(),
                                  billtocustomerid = string.IsNullOrEmpty(row["billtocustomerid"].ToString()) ? "" : row["billtocustomerid"].ToString(),
                                  billtocustomer = string.IsNullOrEmpty(row["billtocustomer"].ToString()) ? "-1" : row["billtocustomer"].ToString(),
                                  customerid = string.IsNullOrEmpty(row["customerid"].ToString()) ? "" : row["customerid"].ToString(),
                                  customername = string.IsNullOrEmpty(row["customername"].ToString()) ? "" : row["customername"].ToString(),
                                  branchid = string.IsNullOrEmpty(row["branchid"].ToString()) ? "" : row["branchid"].ToString(),
                                  branchname = string.IsNullOrEmpty(row["branchname"].ToString()) ? "" : row["branchname"].ToString(),
                                  stopid = string.IsNullOrEmpty(row["stopid"].ToString()) ? "" : row["stopid"].ToString(),
                                  stopname = string.IsNullOrEmpty(row["stopname"].ToString()) ? "" : row["stopname"].ToString(),
                                  stopdesc = string.IsNullOrEmpty(row["stopdesc"].ToString()) ? "" : row["stopdesc"].ToString(),
                                  mbcrole = string.IsNullOrEmpty(row["mbcrole"].ToString()) ? "" : row["mbcrole"].ToString(),
                                  mbcroleid = string.IsNullOrEmpty(row["mbcroleid"].ToString()) ? "" : row["mbcroleid"].ToString(),
                                  mbcemployeeid = string.IsNullOrEmpty(row["mbcemployeeid"].ToString()) ? "" : row["mbcemployeeid"].ToString(),
                                  DataEntryStatus = string.IsNullOrEmpty(row["DataEntryStatus"].ToString()) ? "" : row["DataEntryStatus"].ToString(),
                                  dailyrunmbcheaderid = string.IsNullOrEmpty(row["dailyrunmbcheaderid"].ToString()) ? "" : row["dailyrunmbcheaderid"].ToString(),
                                  dailyrunmbcid = string.IsNullOrEmpty(row["dailyrunmbcid"].ToString()) ? "" : row["dailyrunmbcid"].ToString(),
                                  dataentryfrom = string.IsNullOrEmpty(row["dataentryfrom"].ToString()) ? "" : row["dataentryfrom"].ToString()
                              }).ToList();
                    if (dt1.Rows.Count > 0)
                    {
                        cdp.dailyrunmbcheaderid = dt1.Rows[0]["dailyrunmbcheaderid"].ToString();
                    }
                }
                
                errorLogging.logError("CDPStopPage getCDPStopListBAL Success");
                cdp.finalizeList = brList;
                cdp.EMPList = getEmployeeList(cdp.branchid);
                return cdp;
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStopPage getCDPStopListBAL Error : " + ex.Message);
                return cdp;
            }
        }
        public List<EmployeeList> getEmployeeList(string branchid)
        {
            List<EmployeeList> emplist = new List<EmployeeList>();
            mbcFinalizeDAL objDAL = new mbcFinalizeDAL();
            try
            {
                string spName = "MBC_GetEmployee";
                string param = "branchid";
                DataSet ds = objDAL.getBranchDataDAL(spName, param, branchid);
                if (ds.Tables.Count != 0)
                {
                    DataTable dt = ds.Tables[0];
                    emplist = (from DataRow row in dt.Rows
                              select new EmployeeList()
                              {
                                  employeeid = Convert.ToInt32(string.IsNullOrEmpty(row["employeeid"].ToString()) ? "-1" : row["employeeid"].ToString()),
                                  employeename = string.IsNullOrEmpty(row["employeename"].ToString()) ? "N/A" : row["employeename"].ToString(),
                                  employeerole = string.IsNullOrEmpty(row["employeerole"].ToString()) ? "" : row["employeerole"].ToString()
                              }).ToList();
                }
                errorLogging.logError("MBCFinalize getEmployeeList Success");
                return emplist;
            }
            catch (Exception ex)
            {
                errorLogging.logError("MBCFinalize getEmployeeList Error : " + ex.Message);
                return emplist;
            }

        }


        public classMBCFinalizeData SubmitMBCFinalizeBAL(classMBCFinalizeData finalizeData)
        {
            classMBCFinalizeData cdp = new classMBCFinalizeData();
            mbcFinalizeDAL objDAL = new mbcFinalizeDAL();
            try
            {
                finalizeData = objDAL.SubmitMBCFinalizeDataDAL(finalizeData);

                return finalizeData;
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStopPage SubmitMBCFinalizeBAL Error : " + ex.Message);
                return finalizeData;
            }
        }


        public searchMBCEntryModel getMBCDataEntryListBAL(searchMBCEntryModel cdp)
        {
            //searchMBCStopModel cdp = new searchMBCStopModel();
            List<dataEntryList> dEntryList = new List<dataEntryList>();
            List<dataEntryList> finalEntryList = new List<dataEntryList>();
            mbcFinalizeDAL objDAL = new mbcFinalizeDAL();
            try
            {
                string spName = "MBC_GetMBCStopsForDataEntry";
                DataSet ds = objDAL.getMBCDataEntryListDAL(cdp, spName);
                if (ds.Tables.Count != 0)
                {
                    ds.Tables[0].DefaultView.RowFilter = "statusid NOT IN (17, 18)";
                    DataTable dt = (ds.Tables[0].DefaultView).ToTable();
                    if (dt.Rows.Count > 0)
                    {
                        dEntryList = (from DataRow row in dt.Rows
                                      select new dataEntryList()
                                      {
                                          dailyrunmbcheaderid = string.IsNullOrEmpty(row["dailyrunmbcheaderid"].ToString()) ? "" : row["dailyrunmbcheaderid"].ToString(),
                                          dailyrunmbcid = string.IsNullOrEmpty(row["dailyrunmbcid"].ToString()) ? "" : row["dailyrunmbcid"].ToString(),
                                          branchid = string.IsNullOrEmpty(row["branchid"].ToString()) ? "" : row["branchid"].ToString(),
                                          branchname = string.IsNullOrEmpty(row["branchname"].ToString()) ? "" : row["branchname"].ToString(),
                                          billtocustomer = string.IsNullOrEmpty(row["billtocustomer"].ToString()) ? "" : row["billtocustomer"].ToString(),
                                          customerid = string.IsNullOrEmpty(row["customerid"].ToString()) ? "" : row["customerid"].ToString(),
                                          customername = string.IsNullOrEmpty(row["customername"].ToString()) ? "" : row["customername"].ToString(),
                                          stopid = string.IsNullOrEmpty(row["stopid"].ToString()) ? "" : row["stopid"].ToString(),
                                          stopname = string.IsNullOrEmpty(row["stopname"].ToString()) ? "" : row["stopname"].ToString(),
                                          stopdesc = string.IsNullOrEmpty(row["stopdesc"].ToString()) ? "" : row["stopdesc"].ToString(),
                                          arrivaldate = string.IsNullOrEmpty(row["arrivaldate"].ToString()) ? "" : row["arrivaldate"].ToString(),
                                          arrivaltime = string.IsNullOrEmpty(row["arrivaltime"].ToString()) ? "" : row["arrivaltime"].ToString(),
                                          arrivaldatetime = string.IsNullOrEmpty(row["arrivaldatetime"].ToString()) ? "" : row["arrivaldatetime"].ToString(),
                                          departuredate = string.IsNullOrEmpty(row["departuredate"].ToString()) ? "" : row["departuredate"].ToString(),
                                          departuretime = string.IsNullOrEmpty(row["departuretime"].ToString()) ? "" : row["departuretime"].ToString(),
                                          departuredatetime = string.IsNullOrEmpty(row["departuredatetime"].ToString()) ? "" : row["departuredatetime"].ToString(),
                                          bundelcount_physical = string.IsNullOrEmpty(row["bundelcount_physical"].ToString()) ? "" : row["bundelcount_physical"].ToString(),
                                          bundelcount_machine = string.IsNullOrEmpty(row["bundelcount_machine"].ToString()) ? "" : row["bundelcount_machine"].ToString(),
                                          employeeid = string.IsNullOrEmpty(row["employeeid"].ToString()) ? "" : row["employeeid"].ToString(),
                                          employeename = string.IsNullOrEmpty(row["employeename"].ToString()) ? "" : row["employeename"].ToString(),
                                          roleid = string.IsNullOrEmpty(row["roleid"].ToString()) ? "" : row["roleid"].ToString(),
                                          role = string.IsNullOrEmpty(row["role"].ToString()) ? "" : row["role"].ToString(),
                                          statusid = string.IsNullOrEmpty(row["statusid"].ToString()) ? "" : row["statusid"].ToString(),
                                          dataentrystatus = string.IsNullOrEmpty(row["dataentrystatus"].ToString()) ? "" : row["dataentrystatus"].ToString(),
                                          remarks = string.IsNullOrEmpty(row["remarks"].ToString()) ? "" : row["remarks"].ToString(),
                                          DutyHourSetting = string.IsNullOrEmpty(row["DutyHourSetting"].ToString()) ? "0" : row["DutyHourSetting"].ToString(),
                                          isMBCBudelCountRequired = string.IsNullOrEmpty(row["isMBCBudelCountRequired"].ToString()) ? "" : row["isMBCBudelCountRequired"].ToString(),
                                          dataentryfrom = string.IsNullOrEmpty(row["dataentryfrom"].ToString()) ? "" : row["dataentryfrom"].ToString()
                                      }).ToList();
                    }
                    //---- final Entry List
                    ds.Tables[0].DefaultView.RowFilter = "statusid NOT IN (16, 119)";
                    DataTable dt1 = (ds.Tables[0].DefaultView).ToTable();
                    if (dt1.Rows.Count > 0)
                    {
                        finalEntryList = (from DataRow row in dt1.Rows
                                          select new dataEntryList()
                                          {
                                              dailyrunmbcheaderid = string.IsNullOrEmpty(row["dailyrunmbcheaderid"].ToString()) ? "" : row["dailyrunmbcheaderid"].ToString(),
                                              dailyrunmbcid = string.IsNullOrEmpty(row["dailyrunmbcid"].ToString()) ? "" : row["dailyrunmbcid"].ToString(),
                                              branchid = string.IsNullOrEmpty(row["branchid"].ToString()) ? "" : row["branchid"].ToString(),
                                              branchname = string.IsNullOrEmpty(row["branchname"].ToString()) ? "" : row["branchname"].ToString(),
                                              billtocustomer = string.IsNullOrEmpty(row["billtocustomer"].ToString()) ? "" : row["billtocustomer"].ToString(),
                                              customerid = string.IsNullOrEmpty(row["customerid"].ToString()) ? "" : row["customerid"].ToString(),
                                              customername = string.IsNullOrEmpty(row["customername"].ToString()) ? "" : row["customername"].ToString(),
                                              stopid = string.IsNullOrEmpty(row["stopid"].ToString()) ? "" : row["stopid"].ToString(),
                                              stopname = string.IsNullOrEmpty(row["stopname"].ToString()) ? "" : row["stopname"].ToString(),
                                              stopdesc = string.IsNullOrEmpty(row["stopdesc"].ToString()) ? "" : row["stopdesc"].ToString(),
                                              arrivaldate = string.IsNullOrEmpty(row["arrivaldate"].ToString()) ? "" : row["arrivaldate"].ToString(),
                                              arrivaltime = string.IsNullOrEmpty(row["arrivaltime"].ToString()) ? "" : row["arrivaltime"].ToString(),
                                              arrivaldatetime = string.IsNullOrEmpty(row["arrivaldatetime"].ToString()) ? "" : row["arrivaldatetime"].ToString(),
                                              departuredate = string.IsNullOrEmpty(row["departuredate"].ToString()) ? "" : row["departuredate"].ToString(),
                                              departuretime = string.IsNullOrEmpty(row["departuretime"].ToString()) ? "" : row["departuretime"].ToString(),
                                              departuredatetime = string.IsNullOrEmpty(row["departuredatetime"].ToString()) ? "" : row["departuredatetime"].ToString(),
                                              bundelcount_physical = string.IsNullOrEmpty(row["bundelcount_physical"].ToString()) ? "" : row["bundelcount_physical"].ToString(),
                                              bundelcount_machine = string.IsNullOrEmpty(row["bundelcount_machine"].ToString()) ? "" : row["bundelcount_machine"].ToString(),
                                              employeeid = string.IsNullOrEmpty(row["employeeid"].ToString()) ? "" : row["employeeid"].ToString(),
                                              employeename = string.IsNullOrEmpty(row["employeename"].ToString()) ? "" : row["employeename"].ToString(),
                                              roleid = string.IsNullOrEmpty(row["roleid"].ToString()) ? "" : row["roleid"].ToString(),
                                              role = string.IsNullOrEmpty(row["role"].ToString()) ? "" : row["role"].ToString(),
                                              statusid = string.IsNullOrEmpty(row["statusid"].ToString()) ? "" : row["statusid"].ToString(),
                                              dataentrystatus = string.IsNullOrEmpty(row["dataentrystatus"].ToString()) ? "" : row["dataentrystatus"].ToString(),
                                              remarks = string.IsNullOrEmpty(row["remarks"].ToString()) ? "" : row["remarks"].ToString(),
                                              DutyHourSetting = string.IsNullOrEmpty(row["DutyHourSetting"].ToString()) ? "0" : row["DutyHourSetting"].ToString(),
                                              isMBCBudelCountRequired = string.IsNullOrEmpty(row["isMBCBudelCountRequired"].ToString()) ? "" : row["isMBCBudelCountRequired"].ToString(),
                                              reasonid = string.IsNullOrEmpty(row["reasonid"].ToString()) ? "" : row["reasonid"].ToString(),
                                              dataentryfrom = string.IsNullOrEmpty(row["dataentryfrom"].ToString()) ? "" : row["dataentryfrom"].ToString()
                                          }).ToList();
                    }
                }

                errorLogging.logError("MBC DataEntry getMBCDataEntryListBAL Success");
                cdp.dEntryList = dEntryList;
                cdp.finalEntryList = finalEntryList;
                return cdp;
            }
            catch (Exception ex)
            {
                errorLogging.logError("MBC DataEntry getMBCDataEntryListBAL Error : " + ex.Message);
                return cdp;
            }
        }

        public clsSubmitMBCDataEntry submitMBCDataEntryBAL(clsSubmitMBCDataEntry dataEntry)
        {
            classMBCFinalizeData cdp = new classMBCFinalizeData();
            mbcFinalizeDAL objDAL = new mbcFinalizeDAL();
            try
            {
                dataEntry = objDAL.submitMBCDataEntryDAL(dataEntry);

                return dataEntry;
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStopPage SubmitMBCFinalizeBAL Error : " + ex.Message);
                return dataEntry;
            }
        }
        public clsCancelSubmitMBCDataEntry submitCancelMBCDataEntryBAL(clsCancelSubmitMBCDataEntry dataEntry)
        {
            classMBCFinalizeData cdp = new classMBCFinalizeData();
            mbcFinalizeDAL objDAL = new mbcFinalizeDAL();
            try
            {
                dataEntry = objDAL.submitCancelMBCDataEntryDAL(dataEntry);

                return dataEntry;
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStopPage SubmitMBCFinalizeBAL Error : " + ex.Message);
                return dataEntry;
            }
        }
        public List<depSlipDetails> getImagePathDetailsBAL(string dailyrunmbcid, string isBrinksIndiaURL)
        {
            List<depSlipDetails> brList = new List<depSlipDetails>();
            mbcFinalizeDAL objDAL = new mbcFinalizeDAL();
            try
            {
                string spName = "MBC_GetImagePath";

                DataSet ds = objDAL.getImagePathDetailsDal(spName, dailyrunmbcid, isBrinksIndiaURL);
                if (ds.Tables.Count != 0)
                {
                    DataTable dt = ds.Tables[0];
                    brList = (from DataRow row in dt.Rows
                              select new depSlipDetails()
                              {
                                  photoid = string.IsNullOrEmpty(row["photoid"].ToString()) ? "N/A" : row["photoid"].ToString(),
                                  dailyrunstopid = string.IsNullOrEmpty(row["dailyrunmbcid"].ToString()) ? "N/A" : row["dailyrunmbcid"].ToString(),
                                  capturedon = string.IsNullOrEmpty(row["capturedon"].ToString()) ? "N/A" : row["capturedon"].ToString(),
                                  phototype = string.IsNullOrEmpty(row["phototype"].ToString()) ? "N/A" : row["phototype"].ToString(),
                                  photoURL = string.IsNullOrEmpty(row["photoURL"].ToString()) ? "N/A" : row["photoURL"].ToString()
                              }).ToList();
                }
                errorLogging.logError("CDPStopPage getDepositeSlipsDetailsBAL Success");
                return brList;
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStopPage getDepositeSlipsDetailsBAL Error : " + ex.Message);
                return brList;
            }
        }

    }
}