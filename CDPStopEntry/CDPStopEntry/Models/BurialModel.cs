using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CDPStopEntry.Models
{
    public class FundingData
    {
        public int ID { get; set; }

        public bool IsSelected { get; set; }

        public string Branch { get; set; }

        public string BillingCustomer { get; set; }

        public string ServiceCustomer { get; set; }

        public DateTime PickupDate { get; set; }

        public string FormattedPickupDate => PickupDate.ToString("dd/MM/yyyy");

        public decimal PickupAmount { get; set; }

        public string FundingArrangement { get; set; }

        public int billtocustomerid { get; set; }

        public string billtocustomer { get; set; }

        public int clientarrangement { get; set; }

        public DateTime fundingdate { get; set; }

        public string FormattedFundingDate => fundingdate.ToString("dd/MM/yyyy");


    }

    public class MisData
    {
        public Guid? cpdid { get; set; }

        public int stopid { get; set; }

        public string branchname { get; set; }

        public int routeno { get; set; }

        public DateTime pickupDate { get; set; }
        public string FormattedPickupDate => pickupDate.ToString("dd/MM/yyyy");

        public string billtocustomer { get; set; }

        public string customername { get; set; }

        public string stopname { get; set; }

        public string stopdesc { get; set; }

        public int clientarrangement { get; set; }

        public Decimal pickupamount { get; set; }

        public string depslipno { get; set; }

        public string servicetype { get; set; }

        public DateTime fundingdate { get; set; }
        public string FormattedFundingDate => fundingdate.ToString("dd/MM/yyyy");

        public string LooseCash { get; set; }

    }

    public class MainFunding
    {

        public bool Checkbox { get; set; }

        public int FundingHeaderId { get; set; }

        public int BillToCustomerId { get; set; }

        public string BillToCustomer { get; set; }

        public DateTime FundingDate { get; set; }

        public string FormattedFundingDate => FundingDate.ToString("dd/MM/yyyy");

        public decimal FundingAmount { get; set; }

        public string GeneratedBy { get; set; }

        public DateTime GeneratedOn { get; set; }

        public string ApprovedBy { get; set; }

        public DateTime ApprovedOn { get; set; }

        public string Status { get; set; }

        public DateTime pickupDate { get; set; }
        public string FormattedPickupDate => pickupDate.ToString("dd/MM/yyyy");

        public int clientarrangement { get; set; }

        public string customerName { get; set; }

        public string BranchName { get; set; }

        public string StopName { get; set; }

        public string depslipno { get; set; }

        public string stopdesc { get; set; }

        public string billtocustomer { get; set; }

        public decimal pickupamount { get; set; }

        public decimal CreditReceivedAmount { get; set; }

        public string CreditreceivedDate { get; set; }


        public string CreditReceivedBankName { get; set; }

        public string CreditReceivedBankDepositSlipNo { get; set; }

        public string Discrepancy { get; set; }

        public string DiffRemarks { get; set; }

        public string UTRNo { get; set; }

        public string FundingBankName { get; set; }

        public string FinalRemark { get; set; }

        public int SrNo { get; set; }

        public string LocationSunCode { get; set; }

        public string BillingSunCode { get; set;}



    }

    public class Vaultentry
    {
        public int burialvaultid { get; set; }
        public string branchname { get; set; }
        public int branchid { get; set; }
        public string billtocustomer { get; set; }
        public int billtocustomerid { get; set; }
        public DateTime vaultdate { get; set; }
        public int OpeningBalance { get; set; }
        public int ClosingBalance { get; set; }
        public int isEditDeleteIconVisible { get; set; }

        public int isDeleteIconAllowed { get; set; }

    }

    public class VaultEntryModel
    {
        public int conversionid { get; set; }

        public int burialvaultid_OUT { get; set; }
        public string VaultDate { get; set; }
        public string Remarks { get; set; }
        public int ConversionOut_500N { get; set; }
        public int ConversionOut_200N { get; set; }
        public int ConversionOut_100N { get; set; }
        public int ConversionOut_50N { get; set; }
        public int ConversionOut_20N { get; set; }
        public int ConversionOut_10N { get; set; }
        public int ConversionOut_5N { get; set; }
        public int ConversionOut_2N { get; set; }
        public int ConversionOut_1N { get; set; }
        public int ConversionOut_20C { get; set; }
        public int ConversionOut_10C { get; set; }
        public int ConversionOut_5C { get; set; }
        public int ConversionOut_2C { get; set; }
        public int ConversionOut_1C { get; set; }
        public int ConversionOut_01C { get; set; }


        public int ConversionIn_500N { get; set; }
        public int ConversionIn_200N { get; set; }
        public int ConversionIn_100N { get; set; }
        public int ConversionIn_50N { get; set; }
        public int ConversionIn_20N { get; set; }
        public int ConversionIn_10N { get; set; }
        public int ConversionIn_5N { get; set; }
        public int ConversionIn_2N { get; set; }
        public int ConversionIn_1N { get; set; }
        public int ConversionIn_20C { get; set; }
        public int ConversionIn_10C { get; set; }
        public int ConversionIn_5C { get; set; }
        public int ConversionIn_2C { get; set; }
        public int ConversionIn_1C { get; set; }
        public int ConversionIn_01C { get; set; }
    }

    public class VaultTransferModel
    {
        public int BurialVaultTransferId { get; set; }
        public int Transferfrombranchid { get; set; }
        public int Transfertobranchid { get; set; }
        public int Trf_500N { get; set; }
        public int Trf_200N { get; set; }
        public int Trf_100N { get; set; }
        public int Trf_50N { get; set; }
        public int Trf_20N { get; set; }
        public int Trf_10N { get; set; }
        public int Trf_5N { get; set; }
        public int Trf_2N { get; set; }
        public int Trf_1N { get; set; }
        public int Trf_20C { get; set; }
        public int Trf_10C { get; set; }
        public int Trf_5C { get; set; }
        public int Trf_2C { get; set; }
        public int Trf_1C { get; set; }
    }

    public class ConversionModel
    {
        public long? ConversionId { get; set; }
        public long? BurialVaultIdOut { get; set; }
        public DateTime vaultdate { get; set; }

        public string Remarks { get; set; }
        public int? ConversionIN_500N { get; set; }
        public int? ConversionIN_200N { get; set; }
        public int? ConversionIN_100N { get; set; }
        public int? ConversionIN_50N { get; set; }
        public int? ConversionIN_20N { get; set; }
        public int? ConversionIN_10N { get; set; }
        public int? ConversionIN_5N { get; set; }
        public int? ConversionIN_2N { get; set; }
        public int? ConversionIN_1N { get; set; }
        public int? ConversionIN_20C { get; set; }
        public int? ConversionIN_10C { get; set; }
        public int? ConversionIN_5C { get; set; }
        public int? ConversionIN_2C { get; set; }
        public int? ConversionIN_1C { get; set; }


    }

    public class TransferDataModel
    {
        public string BurialVaultTransferId { get; set; }
        public string TransferDate { get; set; }
        public string TransferBranch { get; set; }
        public string Trf_500N { get; set; }
        public string Trf_200N { get; set; }
        public string Trf_100N { get; set; }
        public string Trf_50N { get; set; }
        public string Trf_20N { get; set; }
        public string Trf_10N { get; set; }
        public string Trf_5N { get; set; }
        public string Trf_2N { get; set; }
        public string Trf_1N { get; set; }
        public string Trf_20C { get; set; }
        public string Trf_10C { get; set; }
        public string Trf_5C { get; set; }
        public string Trf_2C { get; set; }
        public string Trf_1C { get; set; }
    }

    public class VaultDataModel
    {

        public int OpBal_Total { get; set; }
        public int OpBal_500N { get; set; }
        public int OpBal_200N { get; set; }
        public int OpBal_100N { get; set; }
        public int OpBal_50N { get; set; }
        public int OpBal_20N { get; set; }
        public int OpBal_10N { get; set; }
        public int OpBal_5N { get; set; }
        public int OpBal_2N { get; set; }
        public int OpBal_1N { get; set; }
        public int OpBal_20C { get; set; }
        public int OpBal_10C { get; set; }
        public int OpBal_5C { get; set; }
        public int OpBal_2C { get; set; }
        public int OpBal_1C { get; set; }
        public decimal OpBal_01C { get; set; }

        public int cashReceivedFromNonBurialVault_500N { get; set; }
        public int cashReceivedFromNonBurialVault_200N { get; set; }
        public int cashReceivedFromNonBurialVault_100N { get; set; }
        public int cashReceivedFromNonBurialVault_50N { get; set; }
        public int cashReceivedFromNonBurialVault_20N { get; set; }
        public int cashReceivedFromNonBurialVault_10N { get; set; }
        public int cashReceivedFromNonBurialVault_5N { get; set; }
        public int cashReceivedFromNonBurialVault_2N { get; set; }
        public int cashReceivedFromNonBurialVault_1N { get; set; }
        public int cashReceivedFromNonBurialVault_20C { get; set; }
        public int cashReceivedFromNonBurialVault_10C { get; set; }
        public int cashReceivedFromNonBurialVault_5C { get; set; }
        public int cashReceivedFromNonBurialVault_2C { get; set; }
        public int cashReceivedFromNonBurialVault_1C { get; set; }
        public decimal cashReceivedFromNonBurialVault_01C { get; set; }

        public int Cashpickup_500N { get; set; }
        public int Cashpickup_200N { get; set; }
        public int Cashpickup_100N { get; set; }
        public int Cashpickup_50N { get; set; }
        public int Cashpickup_20N { get; set; }
        public int Cashpickup_10N { get; set; }
        public int Cashpickup_5N { get; set; }
        public int Cashpickup_2N { get; set; }
        public int Cashpickup_1N { get; set; }
        public int Cashpickup_20C { get; set; }
        public int Cashpickup_10C { get; set; }
        public int Cashpickup_5C { get; set; }
        public int Cashpickup_2C { get; set; }
        public int Cashpickup_1C { get; set; }
        public decimal Cashpickup_01C { get; set; }

        public int OG_cashpickup_500N { get; set; }
        public int OG_cashpickup_200N { get; set; }
        public int OG_cashpickup_100N { get; set; }
        public int OG_cashpickup_50N { get; set; }
        public int OG_cashpickup_20N { get; set; }
        public int OG_cashpickup_10N { get; set; }
        public int OG_cashpickup_5N { get; set; }
        public int OG_cashpickup_2N { get; set; }
        public int OG_cashpickup_1N { get; set; }
        public int OG_cashpickup_20C { get; set; }
        public int OG_cashpickup_10C { get; set; }
        public int OG_cashpickup_5C { get; set; }
        public int OG_cashpickup_2C { get; set; }
        public int OG_cashpickup_1C { get; set; }
        public decimal OG_cashpickup_01C { get; set; }

        public int Overage_500N { get; set; }
        public int Overage_200N { get; set; }
        public int Overage_100N { get; set; }
        public int Overage_50N { get; set; }
        public int Overage_20N { get; set; }
        public int Overage_10N { get; set; }
        public int Overage_5N { get; set; }
        public int Overage_2N { get; set; }
        public int Overage_1N { get; set; }
        public int Overage_20C { get; set; }
        public int Overage_10C { get; set; }
        public int Overage_5C { get; set; }
        public int Overage_2C { get; set; }
        public int Overage_1C { get; set; }
        public decimal Overage_01C { get; set; }

        public int Shortage_500N { get; set; }
        public int Shortage_200N { get; set; }
        public int Shortage_100N { get; set; }
        public int Shortage_50N { get; set; }
        public int Shortage_20N { get; set; }
        public int Shortage_10N { get; set; }
        public int Shortage_5N { get; set; }
        public int Shortage_2N { get; set; }
        public int Shortage_1N { get; set; }
        public int Shortage_20C { get; set; }
        public int Shortage_10C { get; set; }
        public int Shortage_5C { get; set; }
        public int Shortage_2C { get; set; }
        public int Shortage_1C { get; set; }
        public decimal Shortage_01C { get; set; }

        public int Suspected_500N { get; set; }
        public int Suspected_200N { get; set; }
        public int Suspected_100N { get; set; }
        public int Suspected_50N { get; set; }
        public int Suspected_20N { get; set; }
        public int Suspected_10N { get; set; }
        public int Suspected_5N { get; set; }
        public int Suspected_2N { get; set; }
        public int Suspected_1N { get; set; }
        public int Suspected_20C { get; set; }
        public int Suspected_10C { get; set; }
        public int Suspected_5C { get; set; }
        public int Suspected_2C { get; set; }
        public int Suspected_1C { get; set; }
        public decimal Suspected_01C { get; set; }

        public int ShortRecovered_500N { get; set; }
        public int ShortRecovered_200N { get; set; }
        public int ShortRecovered_100N { get; set; }
        public int ShortRecovered_50N { get; set; }
        public int ShortRecovered_20N { get; set; }
        public int ShortRecovered_10N { get; set; }
        public int ShortRecovered_5N { get; set; }
        public int ShortRecovered_2N { get; set; }
        public int ShortRecovered_1N { get; set; }
        public int ShortRecovered_20C { get; set; }
        public int ShortRecovered_10C { get; set; }
        public int ShortRecovered_5C { get; set; }
        public int ShortRecovered_2C { get; set; }
        public int ShortRecovered_1C { get; set; }
        public decimal ShortRecovered_01C { get; set; }

        public int SuspectedRecovered_500N { get; set; }
        public int SuspectedRecovered_200N { get; set; }
        public int SuspectedRecovered_100N { get; set; }
        public int SuspectedRecovered_50N { get; set; }
        public int SuspectedRecovered_20N { get; set; }
        public int SuspectedRecovered_10N { get; set; }
        public int SuspectedRecovered_5N { get; set; }
        public int SuspectedRecovered_2N { get; set; }
        public int SuspectedRecovered_1N { get; set; }
        public int SuspectedRecovered_20C { get; set; }
        public int SuspectedRecovered_10C { get; set; }
        public int SuspectedRecovered_5C { get; set; }
        public int SuspectedRecovered_2C { get; set; }
        public int SuspectedRecovered_1C { get; set; }
        public decimal SuspectedRecovered_01C { get; set; }

        public int Shortage_NONCCV_500N { get; set; }
        public int Shortage_NONCCV_200N { get; set; }
        public int Shortage_NONCCV_100N { get; set; }
        public int Shortage_NONCCV_50N { get; set; }
        public int Shortage_NONCCV_20N { get; set; }
        public int Shortage_NONCCV_10N { get; set; }
        public int Shortage_NONCCV_5N { get; set; }
        public int Shortage_NONCCV_2N { get; set; }
        public int Shortage_NONCCV_1N { get; set; }
        public int Shortage_NONCCV_20C { get; set; }
        public int Shortage_NONCCV_10C { get; set; }
        public int Shortage_NONCCV_5C { get; set; }
        public int Shortage_NONCCV_2C { get; set; }
        public int Shortage_NONCCV_1C { get; set; }
        public decimal Shortage_NONCCV_01C { get; set; }

        public int Suspected_NONCCV_500N { get; set; }
        public int Suspected_NONCCV_200N { get; set; }
        public int Suspected_NONCCV_100N { get; set; }
        public int Suspected_NONCCV_50N { get; set; }
        public int Suspected_NONCCV_20N { get; set; }
        public int Suspected_NONCCV_10N { get; set; }
        public int Suspected_NONCCV_5N { get; set; }
        public int Suspected_NONCCV_2N { get; set; }
        public int Suspected_NONCCV_1N { get; set; }
        public int Suspected_NONCCV_20C { get; set; }
        public int Suspected_NONCCV_10C { get; set; }
        public int Suspected_NONCCV_5C { get; set; }
        public int Suspected_NONCCV_2C { get; set; }
        public int Suspected_NONCCV_1C { get; set; }
        public decimal Suspected_NONCCV_01C { get; set; }

        public int TransferToBranch_500N { get; set; }
        public int TransferToBranch_200N { get; set; }
        public int TransferToBranch_100N { get; set; }
        public int TransferToBranch_50N { get; set; }
        public int TransferToBranch_20N { get; set; }
        public int TransferToBranch_10N { get; set; }
        public int TransferToBranch_5N { get; set; }
        public int TransferToBranch_2N { get; set; }
        public int TransferToBranch_1N { get; set; }
        public int TransferToBranch_20C { get; set; }
        public int TransferToBranch_10C { get; set; }
        public int TransferToBranch_5C { get; set; }
        public int TransferToBranch_2C { get; set; }
        public int TransferToBranch_1C { get; set; }
        public decimal TransferToBranch_01C { get; set; }

        public int ClBalvault_500N { get; set; }
        public int ClBalvault_200N { get; set; }
        public int ClBalvault_100N { get; set; }
        public int ClBalvault_50N { get; set; }
        public int ClBalvault_20N { get; set; }
        public int ClBalvault_10N { get; set; }
        public int ClBalvault_5N { get; set; }
        public int ClBalvault_2N { get; set; }
        public int ClBalvault_1N { get; set; }
        public int ClBalvault_20C { get; set; }
        public int ClBalvault_10C { get; set; }
        public int ClBalvault_5C { get; set; }
        public int ClBalvault_2C { get; set; }
        public int ClBalvault_1C { get; set; }
        public decimal ClBalvault_01C { get; set; }



    }

    public class BranchDataModel
    {

        public int Overagereturn_500N { get; set; }
        public int Overagereturn_200N { get; set; }
        public int Overagereturn_100N { get; set; }
        public int Overagereturn_50N { get; set; }
        public int Overagereturn_20N { get; set; }
        public int Overagereturn_10N { get; set; }
        public int Overagereturn_5N { get; set; }
        public int Overagereturn_2N { get; set; }
        public int Overagereturn_1N { get; set; }

        public int Overagereturn_20C { get; set; }
        public int Overagereturn_10C { get; set; }
        public int Overagereturn_5C { get; set; }
        public int Overagereturn_2C { get; set; }
        public int Overagereturn_1C { get; set; }
        public decimal Overagereturn_01C { get; set; }

        public int Overagereturn_Total { get; set; }


        public int branch_OpBal_Total { get; set; }
        public int branch_OpBal_500N { get; set; }
        public int branch_OpBal_200N { get; set; }
        public int branch_OpBal_100N { get; set; }
        public int branch_OpBal_50N { get; set; }
        public int branch_OpBal_20N { get; set; }
        public int branch_OpBal_10N { get; set; }
        public int branch_OpBal_5N { get; set; }
        public int branch_OpBal_2N { get; set; }
        public int branch_OpBal_1N { get; set; }
        public int branch_OpBal_20C { get; set; }
        public int branch_OpBal_10C { get; set; }
        public int branch_OpBal_5C { get; set; }
        public int branch_OpBal_2C { get; set; }
        public int branch_OpBal_1C { get; set; }
        public decimal branch_OpBal_01C { get; set; }

        public int cashReceivedFromBurialCustomerVault_Total { get; set; }
        public int cashReceivedFromBurialCustomerVault_500N { get; set; }
        public int cashReceivedFromBurialCustomerVault_200N { get; set; }
        public int cashReceivedFromBurialCustomerVault_100N { get; set; }
        public int cashReceivedFromBurialCustomerVault_50N { get; set; }
        public int cashReceivedFromBurialCustomerVault_20N { get; set; }
        public int cashReceivedFromBurialCustomerVault_10N { get; set; }
        public int cashReceivedFromBurialCustomerVault_5N { get; set; }
        public int cashReceivedFromBurialCustomerVault_2N { get; set; }
        public int cashReceivedFromBurialCustomerVault_1N { get; set; }
        public int cashReceivedFromBurialCustomerVault_20C { get; set; }
        public int cashReceivedFromBurialCustomerVault_10C { get; set; }
        public int cashReceivedFromBurialCustomerVault_5C { get; set; }
        public int cashReceivedFromBurialCustomerVault_2C { get; set; }
        public int cashReceivedFromBurialCustomerVault_1C { get; set; }
        public decimal cashReceivedFromBurialCustomerVault_01C { get; set; }

        public int Deposit_Total { get; set; }
        public int Deposit_500N { get; set; }
        public int Deposit_200N { get; set; }
        public int Deposit_100N { get; set; }
        public int Deposit_50N { get; set; }
        public int Deposit_20N { get; set; }
        public int Deposit_10N { get; set; }
        public int Deposit_5N { get; set; }
        public int Deposit_2N { get; set; }
        public int Deposit_1N { get; set; }
        public int Deposit_20C { get; set; }
        public int Deposit_10C { get; set; }
        public int Deposit_5C { get; set; }
        public int Deposit_2C { get; set; }
        public int Deposit_1C { get; set; }
        public decimal Deposit_01C { get; set; }

        public int branch_TransferToBranch_Total { get; set; }
        public int branch_TransferToBranch_500N { get; set; }
        public int branch_TransferToBranch_200N { get; set; }
        public int branch_TransferToBranch_100N { get; set; }
        public int branch_TransferToBranch_50N { get; set; }
        public int branch_TransferToBranch_20N { get; set; }
        public int branch_TransferToBranch_10N { get; set; }
        public int branch_TransferToBranch_5N { get; set; }
        public int branch_TransferToBranch_2N { get; set; }
        public int branch_TransferToBranch_1N { get; set; }
        public int branch_TransferToBranch_20C { get; set; }
        public int branch_TransferToBranch_10C { get; set; }
        public int branch_TransferToBranch_5C { get; set; }
        public int branch_TransferToBranch_2C { get; set; }
        public int branch_TransferToBranch_1C { get; set; }
        public decimal branch_TransferToBranch_01C { get; set; }

        public int ReceivedFromBranch_Total { get; set; }
        public int ReceivedFromBranch_500N { get; set; }
        public int ReceivedFromBranch_200N { get; set; }
        public int ReceivedFromBranch_100N { get; set; }
        public int ReceivedFromBranch_50N { get; set; }
        public int ReceivedFromBranch_20N { get; set; }
        public int ReceivedFromBranch_10N { get; set; }
        public int ReceivedFromBranch_5N { get; set; }
        public int ReceivedFromBranch_2N { get; set; }
        public int ReceivedFromBranch_1N { get; set; }
        public int ReceivedFromBranch_20C { get; set; }
        public int ReceivedFromBranch_10C { get; set; }
        public int ReceivedFromBranch_5C { get; set; }
        public int ReceivedFromBranch_2C { get; set; }
        public int ReceivedFromBranch_1C { get; set; }
        public decimal ReceivedFromBranch_01C { get; set; }

        public int ConversionOut_Total { get; set; }
        public int ConversionOut_500N { get; set; }
        public int ConversionOut_200N { get; set; }
        public int ConversionOut_100N { get; set; }
        public int ConversionOut_50N { get; set; }
        public int ConversionOut_20N { get; set; }
        public int ConversionOut_10N { get; set; }
        public int ConversionOut_5N { get; set; }
        public int ConversionOut_2N { get; set; }
        public int ConversionOut_1N { get; set; }
        public int ConversionOut_20C { get; set; }
        public int ConversionOut_10C { get; set; }
        public int ConversionOut_5C { get; set; }
        public int ConversionOut_2C { get; set; }
        public int ConversionOut_1C { get; set; }
        public decimal ConversionOut_01C { get; set; }

        public int ConversionIn_500N { get; set; }
        public int ConversionIn_200N { get; set; }
        public int ConversionIn_100N { get; set; }
        public int ConversionIn_50N { get; set; }
        public int ConversionIn_20N { get; set; }
        public int ConversionIn_10N { get; set; }
        public int ConversionIn_5N { get; set; }
        public int ConversionIn_2N { get; set; }
        public int ConversionIn_1N { get; set; }
        public int ConversionIn_20C { get; set; }
        public int ConversionIn_10C { get; set; }
        public int ConversionIn_5C { get; set; }
        public int ConversionIn_2C { get; set; }
        public int ConversionIn_1C { get; set; }
        public decimal ConversionIn_01C { get; set; }


        public int ClosingBalTrfInTransit_500N { get; set; }
        public int ClosingBalTrfInTransit_200N { get; set; }
        public int ClosingBalTrfInTransit_100N { get; set; }
        public int ClosingBalTrfInTransit_50N { get; set; }
        public int ClosingBalTrfInTransit_20N { get; set; }
        public int ClosingBalTrfInTransit_10N { get; set; }
        public int ClosingBalTrfInTransit_5N { get; set; }
        public int ClosingBalTrfInTransit_2N { get; set; }
        public int ClosingBalTrfInTransit_1N { get; set; }
        public int ClosingBalTrfInTransit_20C { get; set; }
        public int ClosingBalTrfInTransit_10C { get; set; }
        public int ClosingBalTrfInTransit_5C { get; set; }
        public int ClosingBalTrfInTransit_2C { get; set; }
        public int ClosingBalTrfInTransit_1C { get; set; }
        public decimal ClosingBalTrfInTransit_01C { get; set; }

        public int branch_ClBal_500N { get; set; }
        public int branch_ClBal_200N { get; set; }
        public int branch_ClBal_100N { get; set; }
        public int branch_ClBal_50N { get; set; }
        public int branch_ClBal_20N { get; set; }
        public int branch_ClBal_10N { get; set; }
        public int branch_ClBal_5N { get; set; }
        public int branch_ClBal_2N { get; set; }
        public int branch_ClBal_1N { get; set; }
        public int branch_ClBal_20C { get; set; }
        public int branch_ClBal_10C { get; set; }
        public int branch_ClBal_5C { get; set; }
        public int branch_ClBal_2C { get; set; }
        public int branch_ClBal_1C { get; set; }
        public decimal branch_ClBal_01C { get; set; }

        public int branch_ClBalamt_500N { get; set; }
        public int branch_ClBalamt_200N { get; set; }
        public int branch_ClBalamt_100N { get; set; }
        public int branch_ClBalamt_50N { get; set; }
        public int branch_ClBalamt_20N { get; set; }
        public int branch_ClBalamt_10N { get; set; }
        public int branch_ClBalamt_5N { get; set; }
        public int branch_ClBalamt_2N { get; set; }
        public int branch_ClBalamt_1N { get; set; }
        public int branch_ClBalamt_20C { get; set; }
        public int branch_ClBalamt_10C { get; set; }
        public int branch_ClBalamt_5C { get; set; }
        public int branch_ClBalamt_2C { get; set; }
        public int branch_ClBalamt_1C { get; set; }
        public decimal branch_ClBalamt_01C { get; set; }


    }

    public class RecoveredModel
    {

        public int ShortageID { get; set; }
        public int SuspectID { get; set; }
        
        public int burialvaultid { get; set; }

        public int? recoveryidShortage { get; set; }
        public int? recoveryidSuspect { get; set; }
        public int SuspectRec_500N { get; set; }
        public int SuspectRec_200N { get; set; }
        public int SuspectRec_100N { get; set; }
        public int SuspectRec_50N { get; set; }
        public int SuspectRec_20N { get; set; }
        public int SuspectRec_10N { get; set; }
        public int SuspectRec_5N { get; set; }
        public int SuspectRec_2N { get; set; }
        public int SuspectRec_1N { get; set; }
        public int SuspectRec_20C { get; set; }
        public int SuspectRec_10C { get; set; }
        public int SuspectRec_5C { get; set; }
        public int SuspectRec_2C { get; set; }
        public int SuspectRec_1C { get; set; }

        public int shortRec_500N { get; set; }
        public int shortRec_200N { get; set; }
        public int shortRec_100N { get; set; }
        public int shortRec_50N { get; set; }
        public int shortRec_20N { get; set; }
        public int shortRec_10N { get; set; }
        public int shortRec_5N { get; set; }
        public int shortRec_2N { get; set; }
        public int shortRec_1N { get; set; }
        public int shortRec_20C { get; set; }
        public int shortRec_10C { get; set; }
        public int shortRec_5C { get; set; }
        public int shortRec_2C { get; set; }
        public int shortRec_1C { get; set; }

       
        public int recoveryamount_shortage { get; set; }
        public int recoveryamount_Suspect { get; set; }
        public int shortages { get; set; }
        public int suspect { get; set; }

        public DateTime? addedon { get; set; }
        public int? addedby { get; set; }
        public DateTime? editedon { get; set; }
        public int? editedby { get; set; }
        public DateTime? deletedon { get; set; }
        public int? deletedby { get; set; }
        public bool isdeleted { get; set; }

        public string ShortageRemarks { get; set; }
        public string SuspectRemarks { get; set; }
    }

    public class ShortageSuspectViewModel
    {
        public string VaultDate { get; set; }
        public string Type { get; set; } 
        public decimal Amount { get; set; }
        public decimal PendingAmount { get; set; }
        public int? VaultID { get; set; }
        public int? ShortageID { get; set; }
        public int? SuspectID { get; set; }
        public string Action { get; set; }
        public int? recoveryidShortage { get; set; }
        public int? recoveryidSuspect { get; set; }
        public int? Short_500N { get; set; }
        public int? Short_200N { get; set; }
        public int? Short_100N { get; set; }
        public int? Short_50N { get; set; }
        public int? Short_20N { get; set; }
        public int? Short_10N { get; set; }
        public int? Short_5N { get; set; }
        public int? Short_2N { get; set; }
        public int? Short_1N { get; set; }
        public int? Short_20C { get; set; }
        public int? Short_10C { get; set; }
        public int? Short_5C { get; set; }
        public int? Short_2C { get; set; }
        public int? Short_1C { get; set; }

        public int? ShortRec_500N { get; set; }
        public int? ShortRec_200N { get; set; }
        public int? ShortRec_100N { get; set; }
        public int? ShortRec_50N { get; set; }
        public int? ShortRec_20N { get; set; }
        public int? ShortRec_10N { get; set; }
        public int? ShortRec_5N { get; set; }
        public int? ShortRec_2N { get; set; }
        public int? ShortRec_1N { get; set; }
        public int? ShortRec_20C { get; set; }
        public int? ShortRec_10C { get; set; }
        public int? ShortRec_5C { get; set; }
        public int? ShortRec_2C { get; set; }
        public int? ShortRec_1C { get; set; }


        public int? Suspect_500N { get; set; }
        public int? Suspect_200N { get; set; }
        public int? Suspect_100N { get; set; }
        public int? Suspect_50N { get; set; }
        public int? Suspect_20N { get; set; }
        public int? Suspect_10N { get; set; }
        public int? Suspect_5N { get; set; }
        public int? Suspect_2N { get; set; }
        public int? Suspect_1N { get; set; }
        public int? Suspect_20C { get; set; }
        public int? Suspect_10C { get; set; }
        public int? Suspect_5C { get; set; }
        public int? Suspect_2C { get; set; }
        public int? Suspect_1C { get; set; }

        public int? SuspectRec_500N { get; set; }
        public int? SuspectRec_200N { get; set; }
        public int? SuspectRec_100N { get; set; }
        public int? SuspectRec_50N { get; set; }
        public int? SuspectRec_20N { get; set; }
        public int? SuspectRec_10N { get; set; }
        public int? SuspectRec_5N { get; set; }
        public int? SuspectRec_2N { get; set; }
        public int? SuspectRec_1N { get; set; }
        public int? SuspectRec_20C { get; set; }
        public int? SuspectRec_10C { get; set; }
        public int? SuspectRec_5C { get; set; }
        public int? SuspectRec_2C { get; set; }
        public int? SuspectRec_1C { get; set; }

        public string Remarks { get; set; }

    }

    public class CombinedResultModel
    {
        public List<ShortageSuspectViewModel> Shortages { get; set; }
        public List<ShortageSuspectViewModel> Suspect { get; set; }
    }


    public class CustomerTransferDataViewModel
    {
        public string Customer { get; set; }
        public decimal Amount { get; set; }

        public int CustomerData_500N { get; set; }
        public int CustomerData_200N { get; set; }
        public int CustomerData_100N { get; set; }
        public int CustomerData_50N { get; set; }
        public int CustomerData_20N { get; set; }
        public int CustomerData_10N { get; set; }
        public int CustomerData_5N { get; set; }
        public int CustomerData_2N { get; set; }
        public int CustomerData_1N { get; set; }

        public int CustomerData_20C { get; set; }
        public int CustomerData_10C { get; set; }
        public int CustomerData_5C { get; set; }
        public int CustomerData_2C { get; set; }
        public int CustomerData_1C { get; set; }
        public decimal CustomerData_01C { get; set; }

        public List<OveragePhotoModel> UploadedFiles { get; set; }
    }

    public class CustomerTDepositDataViewModel
    {
        public string BankName { get; set; }
        public string AccountNumber { get; set; }

        public int DepositData_500N { get; set; }
        public int DepositData_200N { get; set; }
        public int DepositData_100N { get; set; }
        public int DepositData_50N { get; set; }
        public int DepositData_20N { get; set; }
        public int DepositData_10N { get; set; }
        public int DepositData_5N { get; set; }
        public int DepositData_2N { get; set; }
        public int DepositData_1N { get; set; }
                  
        public int DepositData_20C { get; set; }
        public int DepositData_10C { get; set; }
        public int DepositData_5C { get; set; }
        public int DepositData_2C { get; set; }
        public int DepositData_1C { get; set; }
        public decimal DepositData_01C { get; set; }

    }

    public class OveragePhotoModel
    {
        public string Filename { get; set; }
        public string Filepath { get; set; }
    }

    public class DataModel
    {
        // Properties for table data

        public string Dep500N { get; set; }
        public string Dep200N { get; set; }
        public string Dep100N { get; set; }
        public string Dep50N { get; set; }
        public string Dep20N { get; set; }
        public string Dep10N { get; set; }
        public string Dep5N { get; set; }
        public string Dep2N { get; set; }
        public string Dep1N { get; set; }

        public string Dep20C { get; set; }
        public string Dep10C { get; set; }
        public string Dep5C { get; set; }
        public string Dep2C { get; set; }
        public string Dep1C { get; set; }
        public decimal Dep01C { get; set; }

        public string depositTotalPcs { get; set; }
        public string depositTotalAmt { get; set; }



        // Properties for additional variables
        public int DepositDetailId { get; set; }
        public int DepositHeaderId { get; set; }
        public int BranchId { get; set; }
        public int BillingCustomerId { get; set; }
        public string BillingDate { get; set; }
        public int BankId { get; set; }
        public int Accountid { get; set; }
        public string DepSlipNo { get; set; }
        public decimal DepositAmount { get; set; }
        public string Remarks { get; set; }
        public int StatusId { get; set; }
        public bool IsDeleted { get; set; }
        public string Mode { get; set; }
        public string DepositRemarks { get; set; }
    }

    public class DepositEntry
    {
        public string depositdate { get; set; }
        public string branchname { get; set; }
        public string bankname { get; set; }
        public string accountnumber { get; set; }
        public string depslipno { get; set; }
        public decimal depositamount { get; set; }
        public string statusname { get; set; }
        public string depositheaderid { get; set; }
        public string depositdetailid { get; set; }
        public int branchid { get; set; }
        public int bankid { get; set; }
        public int accountid { get; set; }
        public string remarks { get; set; }
        public int statusid { get; set; }

        public int TotalDepositPcs { get; set; }
        public int Dep500N { get; set; }
        public int Dep200N { get; set; }
        public int Dep100N { get; set; }
        public int Dep50N { get; set; }
        public int Dep20N { get; set; }
        public int Dep10N { get; set; }
        public int Dep5N { get; set; }
        public int Dep2N { get; set; }
        public int Dep1N { get; set; }
        public int Dep20C { get; set; }
        public int Dep10C { get; set; }
        public int Dep5C { get; set; }
        public int Dep2C { get; set; }
        public int Dep1C { get; set; }
        public decimal Dep01C { get; set; }

        public string FileRemarks { get; set; }
        public string filePath { get; set; }


    }

    public class PickupDetailStopWiseVM
    {
        public string StopName { get; set; }
        public string StopDesc { get; set; }
        public DateTime PickupDate { get; set; }
        public string DepSlipNo { get; set; }
        public string ScratchCardNo { get; set; }
        public string CustomerName { get; set; }
        public string BranchName { get; set; }
        public decimal PickupAmount { get; set; }
    }




}