using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.Finance
{
    public class RevenueDetails
    {
        public string SHIPMENT_ID { get; set; } // Guid SHIPMENT_ID{ get; set; }
        public string REVENUE_ID { get; set; } //  Guid REVENUE_ID { get; set; }
        public string INVOICE_NO{ get; set; }
	    public string RULE_ID { get; set; }   // Guid RULE_ID { get; set; }
        public string INVOICE_TO { get; set; } //  Guid INVOICE_TO { get; set; }
        public string DISCOUNT_FLAG { get; set; }   // Guid DISCOUNT_FLAG { get; set; }
        public string CATEGORY_TYPE { get; set; }  // Guid CATEGORY_TYPE { get; set; }
        public string TAX_CATEGORY { get; set; }   // Guid TAX_CATEGORY { get; set; }
        public int BRANCH_ID { get; set; }
	    public string ACCOUNT_NO { get; set; }
        public decimal TRANS_AMOUNT { get; set; }
        public decimal TRANS_TAX_AMOUNT { get; set; }
        public string TRANS_AMOUNT_CURRENCY { get; set; }  //  Guid TRANS_AMOUNT_CURRENCY { get; set; }
        public decimal LOCAL_AMOUNT { get; set; }
        public decimal LOCAL_AMOUNT_TAX { get; set; }
        public string LOCAL_AMOUNT_CURRENCY { get; set; }  // Guid LOCAL_AMOUNT_CURRENCY { get; set; }
        public decimal USD_AMOUNT { get; set; }
        public decimal USD_AMOUNT_TAX { get; set; }
        public string USD_AMOUNT_CURRENCY { get; set; }   // Guid USD_AMOUNT_CURRENCY { get; set; }
        public decimal INVOICE_AMOUNT { get; set; }
        public decimal INVOICE_AMOUNT_TAX { get; set; }
        public string INVOICE_AMOUNT_CURRENCY { get; set; }  // Guid INVOICE_AMOUNT_CURRENCY { get; set; }
        public string EXPORT_BATCH_NO { get; set; }
        public Nullable<DateTime> TAX_PERIOD { get; set; }
        public Nullable<DateTime> EXPORT_DATE { get; set; }
        public Nullable<DateTime> ACCT_PERIOD { get; set; }
        public string REVENUE_NATURE { get; set; }
	    public string TRANSIT_COLLECT { get; set; }
        public string GLOBAL_ENTRY { get; set; } //   Guid GLOBAL_ENTRY { get; set; }
        public string CH_BILL_FROM { get; set; }
        public string CH_BILL_TO { get; set; }
        public string DESCRIPTION { get; set; }
        public string COMMENTS { get; set; }
        public Nullable<DateTime> ADDED_ON { get; set; }
        public int ADDED_BY{ get; set; }
	    public Nullable<DateTime> MODIFIED_ON { get; set; }
        public int MODIFIED_BY { get; set; }
    }
}
