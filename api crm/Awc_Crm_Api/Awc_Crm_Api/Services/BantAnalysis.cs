using Awc_Crm_Api.Data;
using Awc_Crm_Api.DTOs;
using Awc_Crm_Api.Model;
using Awc_Crm_Api.Repositories;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Awc_Crm_Api.Services

{

    public class BantAnalysis : IBantAnalysis
    {
        private readonly ApplicationDbContext _context;
        public BantAnalysis(ApplicationDbContext context)
        {

            _context = context;
        }

        public async Task<ApiResponse> SaveLeadBantAsync(SaveLeadBantRequest request)
        {
            var response = new ApiResponse();

            try
            {
                var parameters = new[]
                {
                new SqlParameter("@LEAD_ID", request.LeadId),

                new SqlParameter("@COMPANY_NAME", (object?)request.CompanyName ?? DBNull.Value),
                new SqlParameter("@PROJECT_NAME", (object?)request.ProjectName ?? DBNull.Value),
                new SqlParameter("@BANTDOC_URL", (object?)request.BantDocUrl ?? DBNull.Value),

                new SqlParameter("@BUDGET_SCORE", (object?)request.BudgetScore ?? DBNull.Value),
                new SqlParameter("@AUTHORITY_SCORE", (object?)request.AuthorityScore ?? DBNull.Value),
                new SqlParameter("@NEED_SCORE", (object?)request.NeedScore ?? DBNull.Value),
                new SqlParameter("@TIMELINE_SCORE", (object?)request.TimelineScore ?? DBNull.Value),

                new SqlParameter("@BANT_SCORE", (object?)request.BantScore ?? DBNull.Value),
                new SqlParameter("@COMMENTS", (object?)request.Comments ?? DBNull.Value),

                new SqlParameter("@SALES_STATUS", request.SalesStatus),
                new SqlParameter("@USER_ID", request.UserId)
            };

                await _context.Database.ExecuteSqlRawAsync(
                    "EXEC USP_SaveLeadBantQualification " +
                    "@LEAD_ID, @COMPANY_NAME, @PROJECT_NAME, @BANTDOC_URL, " +
                    "@BUDGET_SCORE, @AUTHORITY_SCORE, @NEED_SCORE, @TIMELINE_SCORE, " +
                    "@BANT_SCORE, @COMMENTS, @SALES_STATUS, @USER_ID",
                    parameters
                );

                response.Success = true;
                response.Message = "Saved successfully";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }

            return response;
        }
    }
}
