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
    public class burialReconBAL
    {
        public List<branchBurial> getBranchListBAL(string branchids)
        {
            List<branchBurial> brList = new List<branchBurial>();
            burialReconDAL objDAL = new burialReconDAL();
            try
            {
                string spName = "CIT_GetBranch_MVC";
                string param = "branchids";
                DataSet ds = objDAL.getBurialBranchDataDAL(spName, param, branchids);
                if (ds.Tables.Count != 0)
                {
                    DataTable dt = ds.Tables[0];
                    brList = (from DataRow row in dt.Rows
                              select new branchBurial()
                              {
                                  branchid = Convert.ToInt32(string.IsNullOrEmpty(row["branchid"].ToString()) ? "-1" : row["branchid"].ToString()),
                                  branchname = string.IsNullOrEmpty(row["branchname"].ToString()) ? "-1" : row["branchname"].ToString()
                              }).ToList();
                }
                errorLogging.logError("burialRecon getBranchListBAL Success");
                return brList;
            }
            catch (Exception ex)
            {
                errorLogging.logError("burialRecon getBranchListBAL Error : " + ex.Message);
                return brList;
            }
        }
        public List<bankBurial> getBankListBAL(string branchids)
        {
            List<bankBurial> brList = new List<bankBurial>();
            burialReconDAL objDAL = new burialReconDAL();
            try
            {
                string spName = "RECON_GetBank_MVC";
                string param = "branchids";
                DataSet ds = objDAL.getBurialBranchDataDAL(spName, param, branchids);
                if (ds.Tables.Count != 0)
                {
                    DataTable dt = ds.Tables[0];
                    brList = (from DataRow row in dt.Rows
                              select new bankBurial()
                              {
                                  burialbankid = Convert.ToInt32(string.IsNullOrEmpty(row["burialbankid"].ToString()) ? "-1" : row["burialbankid"].ToString()),
                                  bankname = string.IsNullOrEmpty(row["bankname"].ToString()) ? "N/A" : row["bankname"].ToString(),
                                  bankcode = string.IsNullOrEmpty(row["bankcode"].ToString()) ? "N/A" : row["bankcode"].ToString()
                              }).ToList();
                }
                errorLogging.logError("burialRecon getBranchListBAL Success");
                return brList;
            }
            catch (Exception ex)
            {
                errorLogging.logError("burialRecon getBranchListBAL Error : " + ex.Message);
                return brList;
            }
        }
        public List<bankAccount> getDepositAccountListBAL(string burialbankid)
        {
            List<bankAccount> brList = new List<bankAccount>();
            burialReconDAL objDAL = new burialReconDAL();
            try
            {
                string spName = "RECON_GetBankAccount_MVC";
                string param = "burialbankid";
                DataSet ds = objDAL.getBurialBranchDataDAL(spName, param, burialbankid);
                if (ds.Tables.Count != 0)
                {
                    DataTable dt = ds.Tables[0];
                    brList = (from DataRow row in dt.Rows
                              select new bankAccount()
                              {
                                  burialaccountid = Convert.ToInt32(string.IsNullOrEmpty(row["burialaccountid"].ToString()) ? "-1" : row["burialaccountid"].ToString()),
                                  accountnumber = string.IsNullOrEmpty(row["accountnumber"].ToString()) ? "N/A" : row["accountnumber"].ToString(),
                                  accountname = string.IsNullOrEmpty(row["accountname"].ToString()) ? "N/A" : row["accountname"].ToString()
                              }).ToList();
                }
                errorLogging.logError("burialRecon getDepositAccountListBAL Success");
                return brList;
            }
            catch (Exception ex)
            {
                errorLogging.logError("burialRecon getDepositAccountListBAL Error : " + ex.Message);
                return brList;
            }
        }
        public searchDepositData searchDepositeDataListBAL(searchDepositData cdp)
        {
            List<depositDataList> depList = new List<depositDataList>();
            burialReconDAL objDAL = new burialReconDAL();
            try
            {
                DataSet ds = objDAL.searchDepositDataListDAL(cdp);
                if (ds.Tables.Count != 0)
                {
                    DataTable dt = ds.Tables[0];
                    depList = (from DataRow row in dt.Rows
                              select new depositDataList()
                              {
                                  discripency = string.IsNullOrEmpty(row["discripency"].ToString()) ? "" : row["discripency"].ToString(),
                                  date = string.IsNullOrEmpty(row["date"].ToString()) ? "" : row["date"].ToString(),
                                  branch = string.IsNullOrEmpty(row["branch"].ToString()) ? "-1" : row["branch"].ToString(),
                                  bankName = string.IsNullOrEmpty(row["bankName"].ToString()) ? "" : row["bankName"].ToString(),
                                  accountNo = string.IsNullOrEmpty(row["accountNo"].ToString()) ? "" : row["accountNo"].ToString(),
                                  depSlip = string.IsNullOrEmpty(row["depSlip"].ToString()) ? "" : row["depSlip"].ToString(),
                                  depositAmt = string.IsNullOrEmpty(row["depositAmt"].ToString()) ? "" : row["depositAmt"].ToString()
                              }).ToList();
                }
                errorLogging.logError("burialRecon searchDepositeDataListBAL Success");
                return cdp;
            }
            catch (Exception ex)
            {
                errorLogging.logError("burialRecon searchDepositeDataListBAL Error : " + ex.Message);
                return cdp;
            }
        }
    }
}