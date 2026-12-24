using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShipmentDAL.Interface;
using System.Data;
using ShipmentModel;
using System.Data.SqlClient;
using ShipmentModel.Finance;

namespace ShipmentDAL.Repository
{
    public class FinanceRepository : FinanceInterface
    {
        public DataSet ds;
        public DataTable dt;
        public SqlDataReader dr;
        public DataAccess _dbConn;

        public FinanceRepository(DataAccess _dbConn)
        {
            this._dbConn = _dbConn;
        }

        #region REVENUE
        public List<RevenueDetails> GetRevenueDetails(Guid ShipmentGuid)
        {
            List<ShipmentModel.Finance.RevenueDetails> listRevenueDetails = new List<ShipmentModel.Finance.RevenueDetails>();           
            try
            {
                //SqlParameter[] param = {
                //    new SqlParameter("@SHIPMENT_GUID", ShipmentGuid)
                //};
                //ds = _dbConn.GetStoreProcedureResult_Dataset("USP_GET_REVENUE_DETAILS", param);
                //dt = ds.Tables[0];
                //foreach (DataRow dr in dt.Rows)
                //{
                    listRevenueDetails.Add(new ShipmentModel.Finance.RevenueDetails
                    {
                        //SHIPMENT_ID = dr["SHIPMENT_ID"] != DBNull.Value ? (System.Guid)(dr["SHIPMENT_ID"]) : Guid.Empty,
                        //REVENUE_ID = dr["REVENUE_ID"] != DBNull.Value ? (System.Guid)(dr["REVENUE_ID"]) : Guid.Empty,
                        INVOICE_NO = "INV1254213",// dr["INVOICE_NO"] != DBNull.Value ? Convert.ToString(dr["INVOICE_NO"]) : string.Empty,
                        //RULE_ID = dr["RULE_ID"] != DBNull.Value ? (System.Guid)(dr["RULE_ID"]) : Guid.Empty,
                        //INVOICE_TO = dr["INVOICE_TO"] != DBNull.Value ? (System.Guid)(dr["INVOICE_TO"]) : Guid.Empty,
                        //DISCOUNT_FLAG = dr["DISCOUNT_FLAG"] != DBNull.Value ? (System.Guid)(dr["DISCOUNT_FLAG"]) : Guid.Empty,
                        //CATEGORY_TYPE = dr["CATEGORY_TYPE"] != DBNull.Value ? (System.Guid)(dr["CATEGORY_TYPE"]) : Guid.Empty,
                        //TAX_CATEGORY = dr["TAX_CATEGORY"] != DBNull.Value ? (System.Guid)(dr["TAX_CATEGORY"]) : Guid.Empty,
                        BRANCH_ID = 43,// dr["BRANCH_ID"] != DBNull.Value ? Convert.ToInt32(dr["BRANCH_ID"]) : 0,
                        ACCOUNT_NO = "ACC7889ST788",// dr["ACCOUNT_NO"] != DBNull.Value ? Convert.ToString(dr["ACCOUNT_NO"]) : string.Empty,
                        TRANS_AMOUNT = 41233,// dr["TRANS_AMOUNT"] != DBNull.Value ? Convert.ToDecimal(dr["TRANS_AMOUNT"]) : 0,
                        TRANS_TAX_AMOUNT = 343,//dr["TRANS_TAX_AMOUNT"] != DBNull.Value ? Convert.ToDecimal(dr["TRANS_TAX_AMOUNT"]) : 0,
                        //TRANS_AMOUNT_CURRENCY = dr["TRANS_AMOUNT_CURRENCY"] != DBNull.Value ? (System.Guid)(dr["TRANS_AMOUNT_CURRENCY"]) : Guid.Empty,
                        LOCAL_AMOUNT = 4233,// dr["LOCAL_AMOUNT"] != DBNull.Value ? Convert.ToDecimal(dr["LOCAL_AMOUNT"]) : 0,
                        LOCAL_AMOUNT_TAX = 423,//dr["LOCAL_AMOUNT_TAX"] != DBNull.Value ? Convert.ToDecimal(dr["LOCAL_AMOUNT_TAX"]) : 0,
                        //LOCAL_AMOUNT_CURRENCY = dr["LOCAL_AMOUNT_CURRENCY"] != DBNull.Value ? (System.Guid)(dr["LOCAL_AMOUNT_CURRENCY"]) : Guid.Empty,
                        USD_AMOUNT =664323,// dr["USD_AMOUNT"] != DBNull.Value ? Convert.ToDecimal(dr["USD_AMOUNT"]) : 0,
                        USD_AMOUNT_TAX = 473,//dr["USD_AMOUNT_TAX"] != DBNull.Value ? Convert.ToDecimal(dr["USD_AMOUNT_TAX"]) : 0,
                        //USD_AMOUNT_CURRENCY = dr["USD_AMOUNT_CURRENCY"] != DBNull.Value ? (System.Guid)(dr["USD_AMOUNT_CURRENCY"]) : Guid.Empty,
                        INVOICE_AMOUNT = 56743,//dr["INVOICE_AMOUNT"] != DBNull.Value ? Convert.ToDecimal(dr["INVOICE_AMOUNT"]) :0,
                        INVOICE_AMOUNT_TAX = 473,// dr["INVOICE_AMOUNT_TAX"] != DBNull.Value ? Convert.ToDecimal(dr["INVOICE_AMOUNT_TAX"]) : 0,
                        //INVOICE_AMOUNT_CURRENCY = dr["INVOICE_AMOUNT_CURRENCY"] != DBNull.Value ? (System.Guid)(dr["INVOICE_AMOUNT_CURRENCY"]) : Guid.Empty,
                        //EXPORT_BATCH_NO = dr["EXPORT_BATCH_NO"] != DBNull.Value ? Convert.ToString(dr["EXPORT_BATCH_NO"]) : string.Empty,
                        //TAX_PERIOD = dr["TAX_PERIOD"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["TAX_PERIOD"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        //EXPORT_DATE = dr["EXPORT_DATE"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["EXPORT_DATE"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        //ACCT_PERIOD = dr["ACCT_PERIOD"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["ACCT_PERIOD"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        //REVENUE_NATURE = dr["REVENUE_NATURE"] != DBNull.Value ? (System.Guid)(dr["REVENUE_NATURE"]) : Guid.Empty,
                        //TRANSIT_COLLECT = dr["TRANSIT_COLLECT"] != DBNull.Value ? Convert.ToString(dr["TRANSIT_COLLECT"]) : string.Empty,
                        //GLOBAL_ENTRY = dr["GLOBAL_ENTRY"] != DBNull.Value ? (System.Guid)(dr["GLOBAL_ENTRY"]) : Guid.Empty,
                        //CH_BILL_FROM = dr["CH_BILL_FROM"] != DBNull.Value ? Convert.ToString(dr["CH_BILL_FROM"]) : string.Empty,
                        //CH_BILL_TO = dr["CH_BILL_TO"] != DBNull.Value ? Convert.ToString(dr["CH_BILL_TO"]) : string.Empty,
                        //DESCRIPTION = dr["DESCRIPTION"] != DBNull.Value ? Convert.ToString(dr["DESCRIPTION"]) : string.Empty,
                        //COMMENTS = dr["COMMENTS"] != DBNull.Value ? Convert.ToString(dr["COMMENTS"]) : string.Empty,
                        //ADDED_ON = dr["ADDED_ON"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["ADDED_ON"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        //ADDED_BY = dr["ADDED_BY"] != DBNull.Value ? Convert.ToInt32(dr["ADDED_BY"]) : 0,
                        //MODIFIED_ON = dr["MODIFIED_ON"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["MODIFIED_ON"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        //MODIFIED_BY = dr["MODIFIED_BY"] != DBNull.Value ? Convert.ToInt32(dr["MODIFIED_BY"]) : 0,

                    });
               // }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return listRevenueDetails;
        }
        #endregion REVENUE


        #region BATCH
        public List<BatchDetails> GetBatchDetails(Guid BatchGuid)
        {
            List<ShipmentModel.Finance.BatchDetails> listBatchDetails = new List<ShipmentModel.Finance.BatchDetails>();
            try
            {
                //SqlParameter[] param = {
                //    new SqlParameter("@BATCH_GUID", BatchGuid)
                //};
                //ds = _dbConn.GetStoreProcedureResult_Dataset("USP_GET_BATCH_DETAILS", param);
                //dt = ds.Tables[0];
                //foreach (DataRow dr in dt.Rows)
                //{
                    listBatchDetails.Add(new ShipmentModel.Finance.BatchDetails
                    {
                        INVOICE_BATCH_NO = "290916", //   dr["INVOICE_BATCH_NO"] != DBNull.Value ? Convert.ToString(dr["INVOICE_BATCH_NO"]) : string.Empty,
                        BATCH_TYPE = "N", //  dr["BATCH_TYPE"] != DBNull.Value ? (System.Guid)(dr["BATCH_TYPE"]) : Guid.Empty,
                        DATE_GENERATED  = Convert.ToDateTime("26-01-2018", System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat), // dr["DATE_GENERATED"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["DATE_GENERATED"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        DATE_CREATED  = Convert.ToDateTime("26-01-2018", System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat), // dr["DATE_CREATED"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["DATE_CREATED"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        USER_ID = 551, //  dr["USER_ID"] != DBNull.Value ? Convert.ToInt32(dr["USER_ID"]) : 0,
                        DELIVERY_DATE  = Convert.ToDateTime("26-01-2018", System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat), // dr["DELIVERY_DATE"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["DELIVERY_DATE"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        STATUS = "NEW", //   dr["STATUS"] != DBNull.Value ? (System.Guid)(dr["STATUS"]) : Guid.Empty,                        
                    });
                //}
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return listBatchDetails;
        }

        public List<BatchDetails> getGrdBatchEdit1_Read(string shipmentId)
        {
            List<BatchDetails> GrdBatchEdit1 = new List<BatchDetails>();
            SqlParameter sparam = new SqlParameter("@shipemntId", shipmentId);
            SqlParameter[] param = { sparam };
            //var ds = _dbConn.GetStoreProcedureScalarResult("usp_GetShipmentPackingList", param);
            //if (ds != null)
            //{
            //    dt = ds.Tables[0];
            //    foreach (DataRow dr in dt.Rows)
            //    {
                    GrdBatchEdit1.Add(new BatchDetails
                    {
                        MISSING_ACCT_NO ="N", // Convert.ToString(dr["MISSING_ACCT_NO"]),
                        SHIPMENT_NO = "290916", //  Convert.ToString(dr["SHIPMENT_NO"]),
                        TYPE = "Inbound", //  Convert.ToString(dr["TYPE"]),
                        HAWB_NO = "1234", //  Convert.ToString(dr["HAWB_NO"]),
                        SHIPPER_NAME = "STANDARD BANK", //  Convert.ToString(dr["SHIPPER_NAME"]),
                        CONSIGNEE_NAME = "STANDARD BANK", //  Convert.ToString(dr["CONSIGNEE_NAME"]),                       
                        DATE_CREATED = Convert.ToDateTime("26-01-2018", System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        //DATE_CREATED =  dr["DATE_CREATED"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["DATE_CREATED"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        INBOUND = "", //  Convert.ToString(dr["INBOUND"])
                    });
            //    }
            //}
            return GrdBatchEdit1;
        }
        public List<BatchDetails> getGrdBatchEdit2_Read(string shipmentId)
        {
            List<BatchDetails> GrdBatchEdit2 = new List<BatchDetails>();
            SqlParameter sparam = new SqlParameter("@shipemntId", shipmentId);
            SqlParameter[] param = { sparam };
            //var ds = _dbConn.GetStoreProcedureScalarResult("usp_GetShipmentPackingList", param);
            //if (ds != null)
            //{
            //    dt = ds.Tables[0];
            //    foreach (DataRow dr in dt.Rows)
            //    {
            GrdBatchEdit2.Add(new BatchDetails
            {
                INVOICE_TO = "BRINK'S GLOBAL SERVICE", // Convert.ToString(dr["INVOICE_TO"]),
                BRANCH = "3410-BRINKS", //  Convert.ToString(dr["BRANCH"]),
                ACCOUNT_NO = "BGS", //  Convert.ToString(dr["ACCOUNT_NO"]),
                REF_TYPE = "INVOICE", //  Convert.ToString(dr["REF_TYPE"]),
                DESCRIPTION = "ONLINEHGRDSUP", //  Convert.ToString(dr["DESCRIPTION"]),
                INVOICE_NO = "34911", //  Convert.ToString(dr["DESCRIPTION"]),
                TRANSACTION_AMOUNT = 33.152M,//Convert.ToInt32(dr["TRANSACTION_AMOUNT"])
            });
            //    }
            //}
            return GrdBatchEdit2;
        }
        #endregion BATCH

        #region INVOICE
        public List<InvoiceDetails> GetInvoices()
        {
            List<ShipmentModel.Finance.InvoiceDetails> listInvoices = new List<ShipmentModel.Finance.InvoiceDetails>();
            try
            {
                //SqlParameter[] param = {
                //    new SqlParameter("@BATCH_GUID", BatchGuid)
                //};
                //ds = _dbConn.GetStoreProcedureResult_Dataset("USP_GET_BATCH_DETAILS", param);
                //dt = ds.Tables[0];
                //foreach (DataRow dr in dt.Rows)
                //{
                listInvoices.Add(new ShipmentModel.Finance.InvoiceDetails
                {
                    INVOICE_NO = "INV78944587",
                    INVOICE_DATE = Convert.ToDateTime("26-01-2018", System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat), // dr["DATE_GENERATED"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["DATE_GENERATED"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                    STATUS = "INBOUND",
                    TYPE = "NEW",
                    BRANCH_ID = 43,
                    INVOICE_BATCH_NO = "BTCH985148",
                    EXPORT_BATCH_NO = "EXP84114",
                    ACCOUNT_NO = "98952615464651",
                });
                //}
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return listInvoices;
        }

        public List<InvoiceDetails> GetInvoiceDetails()
        {
            List<ShipmentModel.Finance.InvoiceDetails> listInvoiceDetails = new List<ShipmentModel.Finance.InvoiceDetails>();
            try
            {
                //SqlParameter[] param = {
                //    new SqlParameter("@BATCH_GUID", BatchGuid)
                //};
                //ds = _dbConn.GetStoreProcedureResult_Dataset("USP_GET_BATCH_DETAILS", param);
                //dt = ds.Tables[0];
                //foreach (DataRow dr in dt.Rows)
                //{
                listInvoiceDetails.Add(new ShipmentModel.Finance.InvoiceDetails
                {
                    TYPE = "NEW",
                    SHIPMENT_NO = "INV78944587",
                    STATUS = "INBOUND",
                    INVOICE_AMOUNT = 1500.15M,
                    INVOICE_AMOUNT_CURRENCY = "INR",
                    INVOICE_AMOUNT_TAX = 33.152M,
                    TRANS_AMOUNT = 300.152M,
                    TRANS_AMOUNT_CURRENCY ="INR",
                    TRANS_TAX_AMOUNT = 13.12M,
                });
                //}
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return listInvoiceDetails;
        }
        #endregion INVOICE


        #region RULES
        public List<RuleDetails> getGrdRulesCreation_Read(string shipmentId)
        {
            List<RuleDetails> GrdRulesCreation = new List<RuleDetails>();
            SqlParameter sparam = new SqlParameter("@shipemntId", shipmentId);
            SqlParameter[] param = { sparam };
            //var ds = _dbConn.GetStoreProcedureScalarResult("usp_GetShipmentPackingList", param);
            //if (ds != null)
            //{
            //    dt = ds.Tables[0];
            //    foreach (DataRow dr in dt.Rows)
            //    {
            GrdRulesCreation.Add(new RuleDetails
            {
                No = 1, // Convert.ToInt32(dr["No"]),
                VARIABLE1 = "Destination Site",//(System.Guid)(dr["VARIABLE1"]),
                CONDITION ="=",//(System.Guid)(dr["CONDITION"]),
                VARIABLE2 = "1234", //  Convert.ToString(dr["VARIABLE2"])
            });
            //    }
            //}
            return GrdRulesCreation;
        }
        #endregion RULES
    }
}
