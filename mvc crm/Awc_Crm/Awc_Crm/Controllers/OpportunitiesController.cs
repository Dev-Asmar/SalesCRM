using Awc_Crm.DTOs;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http;
using static Awc_Crm.Controllers.QualificationController;

namespace Awc_Crm.Controllers
{
    public class OpportunitiesController : Controller
    {
        private readonly HttpClient _httpClient;
        public OpportunitiesController(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7154/api/");
        }
        public async Task<IActionResult> Index()
        {
            var pendingOpprtunityForApproval = new List<PendingOpportunityForApprovalDto>();
            var response = await _httpClient.GetAsync("QualifiedOpportunity/pending");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonConvert.DeserializeObject<PendingOpprtunityApiResponse>(content);
                pendingOpprtunityForApproval = apiResponse?.Data ?? new List<PendingOpportunityForApprovalDto>();
            }

            return View(pendingOpprtunityForApproval);

        }


        public async Task<IActionResult> ViewLead(long id)
        {
            var lead = await GetLeadById(id);

            if (lead == null)
            {
                return NotFound();
            }

            return View(lead);
        }


      
        [HttpPost]
        public async Task<IActionResult> UpdateOpportunityDecision([FromBody] OpprtunityDecisionRequest request)
        {
            if (request == null || request.LeadId <= 0 || string.IsNullOrWhiteSpace(request.Decision))
            {
                return Json(new { success = false, message = "Invalid request." });
            }

            var response = await _httpClient.PostAsJsonAsync("QualifiedOpportunity/review-decision-opportunity", request);
            var content = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                return Json(new { success = false, message = string.IsNullOrWhiteSpace(content) ? "Failed to update Opportunity status." : content });
            }

            return Json(new { success = true, message = "Opportunity status updated successfully." });
        }


        private async Task<LeadViewDto?> GetLeadById(long id)
        {
            var response = await _httpClient.GetAsync($"https://localhost:7154/api/Leads/GetLeads?leadId={id}");

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            var data = await response.Content.ReadAsStringAsync();
            var leads = JsonConvert.DeserializeObject<List<LeadViewDto>>(data);
            return leads?.FirstOrDefault();
        }


        private class PendingOpprtunityApiResponse
        {
            [JsonProperty("success")]
            public bool Success { get; set; }

            [JsonProperty("data")]
            public List<PendingOpportunityForApprovalDto> Data { get; set; } = new();
        }

        public class OpprtunityDecisionRequest
        {
            public long LeadId { get; set; }
            public string? Decision { get; set; }
            public string? Comment { get; set; }
            public int? UpdatedBy { get; set; }
        }
    }
}
