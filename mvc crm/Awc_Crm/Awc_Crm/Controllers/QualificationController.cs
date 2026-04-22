using Awc_Crm.DTOs;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Awc_Crm.Controllers
{
    public class QualificationController : Controller
    {
        private readonly HttpClient _httpClient;

        public QualificationController(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7154/api/");
        }

        public async Task<IActionResult> Index()
        {
            var pendingQualifications = new List<PendingQualificationDto>();

            var response = await _httpClient.GetAsync("TechnicalQualification/pending");

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonConvert.DeserializeObject<PendingQualificationApiResponse>(content);
                pendingQualifications = apiResponse?.Data ?? new List<PendingQualificationDto>();
            }

            return View(pendingQualifications);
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

        public async Task<IActionResult> ViewLeadForTechnicalQualify(long id)
        {
            var lead = await GetLeadById(id);

            if (lead == null)
            {
                return NotFound();
            }

            return View(lead);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateTechnicalDecision([FromBody] TechnicalDecisionRequest request)
        {
            if (request == null || request.LeadId <= 0 || string.IsNullOrWhiteSpace(request.Decision))
            {
                return Json(new { success = false, message = "Invalid request." });
            }

            var response = await _httpClient.PostAsJsonAsync("TechnicalQualification/review-decision", request);
            var content = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                return Json(new { success = false, message = string.IsNullOrWhiteSpace(content) ? "Failed to update technical status." : content });
            }

            return Json(new { success = true, message = "Technical status updated successfully." });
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

        private class PendingQualificationApiResponse
        {
            [JsonProperty("success")]
            public bool Success { get; set; }

            [JsonProperty("data")]
            public List<PendingQualificationDto> Data { get; set; } = new();
        }

        public class TechnicalDecisionRequest
        {
            public long LeadId { get; set; }
            public string? Decision { get; set; }
            public string? Comment { get; set; }
            public int? UpdatedBy { get; set; }
        }
    }
}
