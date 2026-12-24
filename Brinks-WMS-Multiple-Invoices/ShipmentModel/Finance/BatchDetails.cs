using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.Finance
{
    public class BatchDetails
    {
        public string SHIPMENT_ID { get; set; } //Guid SHIPMENT_ID { get; set; }
        public string REVENUE_ID { get; set; }//Guid REVENUE_ID { get; set; }
        public string BATCH_ID { get; set; }    //Guid BATCH_ID { get; set; }
        public string INVOICE_BATCH_NO { get; set; }
        public string BATCH_TYPE { get; set; }//Guid BATCH_TYPE { get; set; }
        public Nullable<DateTime> DATE_GENERATED { get; set; }
        public Nullable<DateTime> DATE_CREATED { get; set; }
        public int USER_ID { get; set; }
        public Nullable<DateTime> DELIVERY_DATE { get; set; }
        public string STATUS { get; set; }//Guid STATUS { get; set; }

        public string MISSING_ACCT_NO { get; set; }
        public string SHIPMENT_NO { get; set; }
        public string TYPE { get; set; }
        public string HAWB_NO { get; set; }
        public string SHIPPER_NAME { get; set; }
        public string CONSIGNEE_NAME { get; set; }
        public string INBOUND { get; set; }

        public string INVOICE_TO { get; set; }
        public string BRANCH { get; set; }
        public string ACCOUNT_NO { get; set; }
        public string REF_TYPE { get; set; }
        public string DESCRIPTION { get; set; }
        public string INVOICE_NO { get; set; }
        public decimal TRANSACTION_AMOUNT { get; set; }

    }
}
