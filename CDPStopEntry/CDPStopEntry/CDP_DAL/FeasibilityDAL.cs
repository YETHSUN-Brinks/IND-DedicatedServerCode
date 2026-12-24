using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Drawing;
using System.Net.NetworkInformation;
using CDPStopEntry.Models;

namespace CDPStopEntry.DAL
{
    public class FeasibilityDAL
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["connectionHDFC"].ConnectionString;
        public List<FeasibilityModel> GetFeasibilityModelsByApi(string api, DateTime fromDate, DateTime toDate, string shopId, string feasible, string uniqueId, string status, int? topN)
        {
            try
            {
                List<FeasibilityModel> list = new List<FeasibilityModel>();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("GetFeasibilityByApi_HDFC", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Api", api);
                    cmd.Parameters.AddWithValue("@FromDate", fromDate);
                    cmd.Parameters.AddWithValue("@ToDate", toDate);
                    cmd.Parameters.AddWithValue("@ShopId", shopId);
                    cmd.Parameters.AddWithValue("@Feasible", feasible);
                    cmd.Parameters.AddWithValue("@UniqueId", uniqueId);
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.Parameters.AddWithValue("@TopN", topN.HasValue ? (object)topN.Value : DBNull.Value);
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            FeasibilityModel model = new FeasibilityModel
                            {
                                FeasibilityID = reader["FeasibilityID"] != DBNull.Value ? Convert.ToInt64(reader["FeasibilityID"]) : default,
                                Api = GetStringValue(reader["api"]),
                                ApiCode = GetStringValue(reader["apiCode"]),
                                RequestUUId = GetStringValue(reader["requestUUId"]),
                                RequestDateAndTime = (DateTime)(reader["requestDateAndTime"] != DBNull.Value ? Convert.ToDateTime(reader["requestDateAndTime"]) : default(DateTime?)),
                                BankName = GetStringValue(reader["bankName"]),
                                BusinessUnit = GetStringValue(reader["businessUnit"]),
                                RequestType = GetStringValue(reader["requestType"]),
                                ExistingCustomer = GetStringValue(reader["existingCustomer"]),
                                AccountNo = GetStringValue(reader["accountNo"]),
                                ClientCode = GetStringValue(reader["clientCode"]),
                                MisCode = GetStringValue(reader["misCode"]),
                                State = GetStringValue(reader["state"]),
                                City = GetStringValue(reader["city"]),
                                Location = GetStringValue(reader["location"]),
                                Pincode = GetStringValue(reader["pincode"]),
                                CustomerName = GetStringValue(reader["customerName"]),
                                CompleteAddress = GetStringValue(reader["completeAddress"]),
                                TypeOfService = GetStringValue(reader["typeOfService"]),
                                Frequency = GetStringValue(reader["frequency"]),
                                DaysOfWeek = GetStringValue(reader["daysOfWeek"]),
                                AvgPickupDeliveryCashLimit = GetStringValue(reader["avgPickupDeliveryCashLimit"]),
                                UniqueLeadId = GetStringValue(reader["uniqueLeadId"]),
                                CountNVerificationRequired = GetStringValue(reader["countNVerificationRequired"]),
                                HolidayPickupRequired = GetStringValue(reader["holidayPickupRequired"]),
                                VaultingServiceRequired = GetStringValue(reader["vaultingServiceRequired"]),
                                ClOrBCL = GetStringValue(reader["clOrBCL"]),
                                InsuranceRequired = GetStringValue(reader["insuranceRequired"]),
                                PickupDate = reader["pickupDate"] != DBNull.Value ? (DateTime?)reader["pickupDate"] : null,
                                PickupTimingSlot = GetStringValue(reader["pickupTimingSlot"]),
                                AgencyName = GetStringValue(reader["agencyName"]),
                                AgencyCode = GetStringValue(reader["agencyCode"]),
                                CorporationCode = GetStringValue(reader["corporationCode"]),
                                ProductType = GetStringValue(reader["productType"]),
                                SeniorCitizen = GetStringValue(reader["seniorCitizen"]),
                                BranchCode = GetStringValue(reader["branchCode"]),
                                BranchName = GetStringValue(reader["branchName"]),
                                CustomerContactPersonName = GetStringValue(reader["customerContactPersonName"]),
                                AddressPickup = GetStringValue(reader["addressPickup"]),
                                AddressDelivery = GetStringValue(reader["addressDelivery"]),
                                Region = GetStringValue(reader["region"]),
                                Constitution = GetStringValue(reader["constitution"]),
                                CustomerContactNo = GetStringValue(reader["customerContactNo"]),
                                CashDepositBranchType = GetStringValue(reader["cashDepositBranchType"]),
                                CashDepositBranchCode = GetStringValue(reader["cashDepositBranchCode"]),
                                CashDepositBranchName = GetStringValue(reader["cashDepositBranchName"]),
                                RmBMBackupName = GetStringValue(reader["rmBMBackupName"]),
                                BranchAddress = GetStringValue(reader["branchAddress"]),
                                CashDepostiBranchApproval = GetStringValue(reader["cashDepostiBranchApproval"]),
                                CashDepositLocationCity = GetStringValue(reader["cashDepositLocationCity"]),
                                CashDeliveryBranchCode = GetStringValue(reader["cashDeliveryBranchCode"]),
                                CashDeliveryBranchName = GetStringValue(reader["cashDeliveryBranchName"]),
                                BranchManagerName = GetStringValue(reader["branchManagerName"]),
                                BmEmployeeId = GetStringValue(reader["bmEmployeeId"]),
                                BmContactNumber = GetStringValue(reader["bmContactNumber"]),
                                BackupBranchManager = GetStringValue(reader["backupBranchManager"]),
                                TrialRunDate = reader["trialRunDate"] != DBNull.Value ? (DateTime?)reader["trialRunDate"] : null,
                                ServiceCommencementDate = reader["serviceCommencementDate"] != DBNull.Value ? (DateTime?)reader["serviceCommencementDate"] : null,
                                MaximumLimitAssigned = GetStringValue(reader["maximumLimitAssigned"]),
                                StationeryindentNo = GetStringValue(reader["stationeryindentNo"]),
                                TypeOfCustomer = GetStringValue(reader["typeOfCustomer"]),
                                AccountantName = GetStringValue(reader["accountantName"]),
                                AccountantContactNo = GetStringValue(reader["accountantContactNo"]),
                                AccountantEmailId = GetStringValue(reader["accountantEmailId"]),
                                CustomerEmailId = GetStringValue(reader["customerEmailId"]),
                                ChargeWaiver = GetStringValue(reader["chargeWaiver"]),
                                DsbDocumentInPlace = GetStringValue(reader["dsbDocumentInPlace"]),
                                ManagedCategory = GetStringValue(reader["managedCategory"]),
                                PickupPointCode = GetStringValue(reader["pickupPointCode"]),
                                PickupLocationCode = GetStringValue(reader["pickupLocationCode"]),
                                ShopId = GetStringValue(reader["shopId"]),
                                TariffType = GetStringValue(reader["tariffType"]),
                                PickupPointLocationDescription = GetStringValue(reader["pickupPointLocationDescription"]),
                                AlternateContactNo = GetStringValue(reader["alternateContactNo"]),
                                BurialCharges = GetStringValue(reader["burialCharges"]),
                                Mha = GetStringValue(reader["mha"]),
                                Remarks = GetStringValue(reader["remarks"]),
                                LoiPDF = GetStringValue(reader["loiPDF"]),
                                Status = GetStringValue(reader["status"]),
                                ResponseSentHDFC = GetStringValue(reader["ResponseSentHDFC"]),
                                AddedOn = reader["addedon"] != DBNull.Value ? (DateTime?)reader["addedon"] : null,
                                PickUpDate = reader["PickUpDate"] != DBNull.Value ? (DateTime?)reader["PickUpDate"] : null,
                                ResponseDateAndTime = reader["ResponseDateAndTime"] != DBNull.Value ? (DateTime?)reader["ResponseDateAndTime"] : null,
                                Feasible = GetStringValue(reader["Feasible"]),
                                AgencyCashPickupCharges = GetStringValue(reader["agencyCashPickupCharges"]),
                                AgencyCountingNVerificationLimit = GetStringValue(reader["agencyCountingNVerificationLimit"]),
                                AgencyCountingNVerificationRate = GetStringValue(reader["agencyCountingNVerificationRate"]),
                                AgencyCashExceededLimit = GetStringValue(reader["agencyCashExceededLimit"]),
                                AgencyCashExceededRate = GetStringValue(reader["agencyCashExceededRate"]),
                                HolidayPickupCharges = GetStringValue(reader["holidayPickupCharges"]),
                                VaultingCharges = GetStringValue(reader["vaultingCharges"]),
                                DepositSlipNo = GetStringValue(reader["DepositSlipNo"]),
                                HclSlipNo = GetStringValue(reader["hclSlipNo"]),
                                PickupAmtDepositSlipWise = reader["pickupAmtDepositSlipWise"] != DBNull.Value ? Convert.ToDecimal(reader["pickupAmtDepositSlipWise"]) : 0,
                                PickupAmtBillingWise = reader["pickupAmtBillingWise"] != DBNull.Value ? Convert.ToDecimal(reader["pickupAmtBillingWise"]) : 0,
                                BeatCharge = reader["beatCharge"] != DBNull.Value ? Convert.ToDecimal(reader["beatCharge"]) : 0,
                                OnCallCharge = reader["onCallCharge"] != DBNull.Value ? Convert.ToDecimal(reader["onCallCharge"]) : 0,
                                TotalPickupCharge = reader["totalPickupCharge"] != DBNull.Value ? Convert.ToDecimal(reader["totalPickupCharge"]) : 0,
                                ExtraLimitCharge = reader["extraLimitCharge"] != DBNull.Value ? Convert.ToDecimal(reader["extraLimitCharge"]) : 0,
                                CountingCharge = reader["countingCharge"] != DBNull.Value ? Convert.ToDecimal(reader["countingCharge"]) : 0,
                                HolidayCharge = reader["holidayCharge"] != DBNull.Value ? Convert.ToDecimal(reader["holidayCharge"]) : 0,
                                BurialCharge = reader["burialCharge"] != DBNull.Value ? Convert.ToDecimal(reader["burialCharge"]) : 0,
                                InsuranceCharge = reader["insuranceCharge"] != DBNull.Value ? Convert.ToDecimal(reader["insuranceCharge"]) : 0,
                                TotalCharge = reader["totalCharge"] != DBNull.Value ? Convert.ToDecimal(reader["totalCharge"]) : 0,
                                GstCharge = reader["gstCharge"] != DBNull.Value ? Convert.ToDecimal(reader["gstCharge"]) : 0,
                                GrandTotalIncludingGST = reader["grandTotalIncludingGST"] != DBNull.Value ? Convert.ToDecimal(reader["grandTotalIncludingGST"]) : 0,
                                NoOfTrips = reader["noOfTrips"] != DBNull.Value ? Convert.ToInt32(reader["noOfTrips"]) : 0,
                                APIStatus = GetStringValue(reader["APIStatus"]),
                                APIResponseMessage = GetStringValue(reader["APIResponseMessage"]),
                                APISentOn = reader["APISentOn"] != DBNull.Value ? (DateTime?)reader["APISentOn"] : null,
                                loiconfirm = GetStringValue(reader["loiconfirm"]),
                            };
                            list.Add(model);
                        }
                    }
                }

                return list;
            }
            catch (Exception)
            {
                return null;
            }
        }
        private string GetStringValue(object value)
        {
            if (value == DBNull.Value)
                return null;

            string stringValue = value.ToString();
            return string.IsNullOrWhiteSpace(stringValue) ? null : stringValue.Trim();
        }

        public void SaveFeasibilityData(List<FeasibilityExcel> feasibilityData)
        {

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                foreach (var data in feasibilityData)
                {
                    using (SqlCommand cmd = new SqlCommand("sp_UpdateFeasibilityData", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@FeasibilityID", data.FeasibilityID);
                        cmd.Parameters.AddWithValue("@pickUpDate",
                            data.PickUpDate.HasValue && data.PickUpDate.Value >= SqlDateTime.MinValue.Value && data.PickUpDate.Value <= SqlDateTime.MaxValue.Value
                            ? (object)data.PickUpDate.Value
                            : DBNull.Value);
                        cmd.Parameters.AddWithValue("@avgPickupDeliveryCashLimit", data.AvgPickupDeliveryCashLimit);
                        cmd.Parameters.AddWithValue("@countNVerificationRequired", data.CountNVerificationRequired);
                        cmd.Parameters.AddWithValue("@holidayPickupRequired", data.HolidayPickupRequired);
                        cmd.Parameters.AddWithValue("@vaultingServiceRequired", data.VaultingServiceRequired);
                        cmd.Parameters.AddWithValue("@insuranceRequired", data.InsuranceRequired);
                        cmd.Parameters.AddWithValue("@pickupTimingSlot", data.PickupTimingSlot);
                        cmd.Parameters.AddWithValue("@requestUUId", data.RequestUUId);
                        cmd.Parameters.AddWithValue("@stationeryindentNo", data.StationeryindentNo);
                        cmd.Parameters.AddWithValue("@pickupPointCode", data.PickupPointCode);
                        cmd.Parameters.AddWithValue("@pickupLocationCode", data.PickupLocationCode);
                        cmd.Parameters.AddWithValue("@mha", data.Mha);
                        cmd.Parameters.AddWithValue("@responseDateAndTime",
                            data.ResponseDateAndTime.HasValue && data.ResponseDateAndTime.Value >= SqlDateTime.MinValue.Value && data.ResponseDateAndTime.Value <= SqlDateTime.MaxValue.Value
                            ? (object)data.ResponseDateAndTime.Value
                            : DBNull.Value);
                        cmd.Parameters.AddWithValue("@feasible", data.Feasible);
                        cmd.Parameters.AddWithValue("@agencyCashPickupCharges", data.AgencyCashPickupCharges);
                        cmd.Parameters.AddWithValue("@agencyCountingNVerificationLimit", data.AgencyCountingNVerificationLimit);
                        cmd.Parameters.AddWithValue("@agencyCountingNVerificationRate", data.AgencyCountingNVerificationRate);
                        cmd.Parameters.AddWithValue("@agencyCashExceededLimit", data.AgencyCashExceededLimit);
                        cmd.Parameters.AddWithValue("@agencyCashExceededRate", data.AgencyCashExceededRate);
                        cmd.Parameters.AddWithValue("@holidayPickupCharges", data.HolidayPickupCharges);
                        cmd.Parameters.AddWithValue("@vaultingCharges", data.VaultingCharges);
                        cmd.Parameters.AddWithValue("@depositSlipNo", data.DepositSlipNo);
                        cmd.Parameters.AddWithValue("@hclSlipNo", data.HclSlipNo);
                        cmd.Parameters.AddWithValue("@pickupAmtDepositSlipWise", data.PickupAmtDepositSlipWise);
                        cmd.Parameters.AddWithValue("@pickupAmtBillingWise", data.PickupAmtBillingWise);
                        cmd.Parameters.AddWithValue("@beatCharge", data.BeatCharge);
                        cmd.Parameters.AddWithValue("@onCallCharge", data.OnCallCharge);
                        cmd.Parameters.AddWithValue("@totalPickupCharge", data.TotalPickupCharge);
                        cmd.Parameters.AddWithValue("@extraLimitCharge", data.ExtraLimitCharge);
                        cmd.Parameters.AddWithValue("@countingCharge", data.CountingCharge);
                        cmd.Parameters.AddWithValue("@holidayCharge", data.HolidayCharge);
                        cmd.Parameters.AddWithValue("@burialCharge", data.BurialCharge);
                        cmd.Parameters.AddWithValue("@insuranceCharge", data.InsuranceCharge);
                        cmd.Parameters.AddWithValue("@totalCharge", data.TotalCharge);
                        cmd.Parameters.AddWithValue("@gstCharge", data.GstCharge);
                        cmd.Parameters.AddWithValue("@grandTotalIncludingGST", data.GrandTotalIncludingGST);
                        cmd.Parameters.AddWithValue("@noOfTrips", data.NoOfTrips);
                        DateTime responseUpdatedOn = (data.ResponseUpdatedOn != null && data.ResponseUpdatedOn >= SqlDateTime.MinValue.Value && data.ResponseUpdatedOn <= SqlDateTime.MaxValue.Value) ? data.ResponseUpdatedOn : DateTime.Now;
                        cmd.Parameters.AddWithValue("@ResponseUpdatedOn", responseUpdatedOn);
                        cmd.Parameters.AddWithValue("@ResponseSentBy", SessionParam.User_Name);
                        cmd.Parameters.AddWithValue("@uniqueLeadId", data.UniqueLeadId);
                        cmd.Parameters.AddWithValue("@shopId", data.ShopId);
                        cmd.Parameters.AddWithValue("@businessUnit", data.BusinessUnit);
                        cmd.Parameters.AddWithValue("@requestType", data.RequestType);
                        cmd.Parameters.AddWithValue("@clOrBCL", data.ClOrBCL);
                        cmd.Parameters.AddWithValue("@agencyName", data.AgencyName);
                        cmd.Parameters.AddWithValue("@agencyCode", data.AgencyCode);
                        cmd.Parameters.AddWithValue("@apicode", data.ApiCode);
                        cmd.Parameters.AddWithValue("@loiconfirm", data.loiconfirm);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }

        public List<long> GetExistingFeasibilityIDs()
        {
            List<long> feasibilityIds = new List<long>();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("uspGetExistingFeasibilityIDs", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            if (reader["FeasibilityID"] != DBNull.Value)
                            {
                                feasibilityIds.Add(Convert.ToInt64(reader["FeasibilityID"]));
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                return null;
            }

            return feasibilityIds;
        }

        public List<long> GetSameFeasibilityIDs()
        {
            List<long> feasibilityIds = new List<long>();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("uspGetSameFeasibilityIDs", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            if (reader["FeasibilityID"] != DBNull.Value)
                            {
                                feasibilityIds.Add(Convert.ToInt64(reader["FeasibilityID"]));
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                return null;
            }

            return feasibilityIds;
        }
        public List<AuditTrialModel> GetAuditTrialDetails(string uniqueLeadId, string apicode)
        {
            List<AuditTrialModel> auditTrialDetails = new List<AuditTrialModel>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_AuditTrial", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@UniqueLeadId", uniqueLeadId);
                    command.Parameters.AddWithValue("@Apicode", apicode);

                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    while (reader.Read())
                    {
                        AuditTrialModel model = new AuditTrialModel();
                        model.UniqueLeadId = reader["UniqueLeadId"].ToString();
                        model.RequestReceivedOn = reader["RequestReceivedOn"] != DBNull.Value ? Convert.ToDateTime(reader["RequestReceivedOn"]) : (DateTime?)null;
                        model.ResponseUpdatedOn = reader["ResponseUpdatedOn"] != DBNull.Value ? Convert.ToDateTime(reader["ResponseUpdatedOn"]) : (DateTime?)null;
                        model.ResponseSentOnAPI = reader["ResponseSentOnAPI"] != DBNull.Value ? Convert.ToDateTime(reader["ResponseSentOnAPI"]) : (DateTime?)null;
                        model.APIMessage = reader["APIMessage"].ToString();
                        model.APIStatus = reader["APIStatus"].ToString();

                        auditTrialDetails.Add(model);
                    }

                    reader.Close();
                }
            }

            return auditTrialDetails;
        }
        public bool CanUpdateFeasibility(string uniqueLeadId, string apiCode)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand("sp_CheckFeasibilityUpdateEligibility", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UniqueLeadId", uniqueLeadId);
                    cmd.Parameters.AddWithValue("@ApiCode", apiCode);
                    var result = (bool)cmd.ExecuteScalar();
                    return result;
                }
            }
        }
        public string GetPdfHexById(int id)
        {
            string pdfHex = null;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand("spGetPdfHexById", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Id", id);

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            pdfHex = reader["PdfHex"] as string;
                        }
                    }
                }
            }

            return pdfHex;
        }
        public bool UpdateLoiConfirm(int feasibilityId, string apiRef)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand("spUpdateLoiConfirm", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@FeasibilityID", feasibilityId);
                    command.Parameters.AddWithValue("@apiRef", apiRef);

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }
        public bool UpdateLoiconfirm(List<long> feasibilityIds)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand cmd = new SqlCommand("spUpdateLoiconfirmMultiple", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        string ids = string.Join(",", feasibilityIds);

                        cmd.Parameters.AddWithValue("@FeasibilityIDs", ids);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

    }
}

