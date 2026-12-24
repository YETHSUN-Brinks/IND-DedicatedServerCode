using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.Finance
{
    public class InvoiceDetails
    {
        public string SHIPMENT_ID { get; set; } // Guid SHIPMENT_ID { get; set; }
        public string REVENUE_ID { get; set; } // Guid REVENUE_ID { get; set; }
        public string BATCH_ID { get; set; } // Guid BATCH_ID { get; set; }
        public string INVOICE_ID { get; set; } // Guid INVOICE_ID { get; set; }
        public string INVOICE_NO { get; set; }        
        public string DOCUMENT_NO { get; set; }
        public string ACCOUNT_NO { get; set; }
        public Nullable<DateTime> INVOICE_DATE { get; set; }
        public string INVOICE_BATCH_NO { get; set; }
        public string EXPORT_BATCH_NO { get; set; }
        public string STATUS { get; set; } // Guid INVOICE_ID { get; set; }
        public string CUSTOMER_ID { get; set; } // Guid CUSTOMER_ID { get; set; }
        public string TYPE { get; set; }  // Guid TYPE { get; set; }
        public int BRANCH_ID { get; set; }
        public Nullable<DateTime> EXCHANGE_DATE { get; set; }
        public Nullable<DateTime> EXPORT_DATE { get; set; }
        public Nullable<DateTime> ACCT_PERIOD { get; set; }
        public string MAWB_NO { get; set; }
        public string HAWB_NO { get; set; }
        public string SHIPMENT_NO { get; set; }

        public decimal TRANS_AMOUNT { get; set; }
        public decimal TRANS_TAX_AMOUNT { get; set; }
        public string TRANS_AMOUNT_CURRENCY { get; set; } //  Guid TRANS_AMOUNT_CURRENCY { get; set; }
        public decimal INVOICE_AMOUNT { get; set; }
        public decimal INVOICE_AMOUNT_TAX { get; set; }
        public string INVOICE_AMOUNT_CURRENCY { get; set; } //  Guid INVOICE_AMOUNT_CURRENCY { get; set; }
        public decimal LOCAL_AMOUNT { get; set; }
        public decimal LOCAL_AMOUNT_TAX { get; set; }
        public string LOCAL_AMOUNT_CURRENCY { get; set; }  // Guid LOCAL_AMOUNT_CURRENCY { get; set; }
        public decimal USD_AMOUNT { get; set; }
        public decimal USD_AMOUNT_TAX { get; set; }
        public string USD_AMOUNT_CURRENCY { get; set; } // Guid USD_AMOUNT_CURRENCY { get; set; }
    }
}
