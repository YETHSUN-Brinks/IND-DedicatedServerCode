using CDPStopEntry.DAL;
using CDPStopEntry.Models;
using System;
using System.Collections.Generic;

namespace CDPStopEntry.BAL
{
    public class FeasibilityBAL
    {
        private FeasibilityDAL feasibilityDAL = new FeasibilityDAL();

        public List<FeasibilityModel> GetFeasibilityModelsByApi(string api, DateTime fromDate, DateTime toDate, string shopId, string feasible, string uniqueId, string status, int? topN)
        {
            return feasibilityDAL.GetFeasibilityModelsByApi(api, fromDate, toDate, shopId, feasible, uniqueId, status, topN);
        }
        public List<AuditTrialModel> GetAuditTrialDetails(string uniqueLeadId, string apicode)
        {
            return feasibilityDAL.GetAuditTrialDetails(uniqueLeadId,apicode);
        }
        public string GetPdfHexById(int id)
        {
            return feasibilityDAL.GetPdfHexById(id);
        }

    }
}
