using Awc_Crm.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Awc_Crm.DTOs;

namespace Awc_Crm.Controllers
{
    public class LeadController : Controller  
    {
        private readonly HttpClient _httpClient;

        public LeadController(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7154/api/");
        }

       

        public async Task<IActionResult> Index()
        {
            List<LeadViewDto> leads = new List<LeadViewDto>();

            var response = await _httpClient.GetAsync("https://localhost:7154/api/Leads/GetLeads");

            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadAsStringAsync();
                leads = JsonConvert.DeserializeObject<List<LeadViewDto>>(data);


            }

            return View(leads);
        }



        public async Task<IActionResult> LeadView(int id)
        {
            LeadViewDto lead = null;
            var response = await _httpClient.GetAsync($"https://localhost:7154/api/Leads/GetLeads?leadId={id}");

            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadAsStringAsync();
                var leads = JsonConvert.DeserializeObject<List<LeadViewDto>>(data);
                lead = leads?.FirstOrDefault();
            }

            if (lead == null)
            {
                return NotFound();
            }

            return View(lead);
        }

        public async Task<IActionResult> Edit(int id)
        {
            LeadViewDto lead = null;
            var response = await _httpClient.GetAsync($"https://localhost:7154/api/Leads/GetLeads?leadId={id}");

            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadAsStringAsync();
                var leads = JsonConvert.DeserializeObject<List<LeadViewDto>>(data);
                lead = leads?.FirstOrDefault();
            }

            if (lead == null)
            {
                return NotFound();
            }

            await LoadDropdowns();
            return View(lead);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateLeadToDb(Models.LeadDto model, IFormFile? sowbrdFile)
        {
            try
            {
                if (sowbrdFile != null && sowbrdFile.Length > 0)
                {
                    string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "leadSOWBRD");
                    if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(sowbrdFile.FileName);
                    string filePath = Path.Combine(folderPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await sowbrdFile.CopyToAsync(stream);
                    }
                    model.sowbrdDocUrl = "/leadSOWBRD/" + fileName;
                }

                model.UpdatedAt = DateTime.UtcNow;
                if (model.ProductTypeId == 2) {
                    model.Quantity = 1;
                }
                var response = await _httpClient.PutAsJsonAsync($"https://localhost:7154/api/Leads/Update-lead-details", model);

                if (response.IsSuccessStatusCode)
                {
                    return Json(new { success = true, message = "Lead updated successfully!" });
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    return Json(new { success = false, message = error });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteExistingLead(long id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"https://localhost:7154/api/Leads/DeleteExistingLead/{id}");

                if (response.IsSuccessStatusCode)
                {
                    return Json(new { success = true, message = "Lead deleted successfully!" });
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    return Json(new { success = false, message = error });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public IActionResult AddView()
        {
            return View();
        }

        private async Task LoadDropdowns()
        {
            ViewBag.Products = new List<ProductMasterDto>();
            ViewBag.Industries = new List<IndustryDto>();
            ViewBag.SubProducts = new List<SubProductDto>();
            ViewBag.Types = new List<ServiceTypeDto>();
            ViewBag.ProjectType = new List<ServiceCategoryDto>();
            ViewBag.TechPersonAWcName = new List<TechPersonAwc>();
            ViewBag.Leadsourcedata = new List<LeadSource>();
            ViewBag.OpportunityStatus = new List<OpportunityStatus>();

            var tasks = new List<Task>();

            tasks.Add(Task.Run(async () => {
                var res = await _httpClient.GetAsync("Industry");
                if (res.IsSuccessStatusCode) ViewBag.Industries = JsonConvert.DeserializeObject<List<IndustryDto>>(await res.Content.ReadAsStringAsync());
            }));

            //For the type Dropdown
            tasks.Add(Task.Run(async () => {
                var res = await _httpClient.GetAsync("ServiceType");
                if (res.IsSuccessStatusCode) ViewBag.Types = JsonConvert.DeserializeObject<List<ServiceTypeDto>>(await res.Content.ReadAsStringAsync());
            }));

            //For Project Type   dropDown
            tasks.Add(Task.Run(async () => {
                var res = await _httpClient.GetAsync("ServiceCategory");
                if (res.IsSuccessStatusCode) ViewBag.ProjectType = JsonConvert.DeserializeObject<List<ServiceCategoryDto>>(await res.Content.ReadAsStringAsync());
            }));

            tasks.Add(Task.Run(async () => {
                var res = await _httpClient.GetAsync("ProductMaster");
                if (res.IsSuccessStatusCode) ViewBag.Products = JsonConvert.DeserializeObject<List<ProductMasterDto>>(await res.Content.ReadAsStringAsync());
            }));

            tasks.Add(Task.Run(async () => {
                var res = await _httpClient.GetAsync("SubProduct");
                if (res.IsSuccessStatusCode) ViewBag.SubProducts = JsonConvert.DeserializeObject<List<SubProductDto>>(await res.Content.ReadAsStringAsync());
            }));


            tasks.Add(Task.Run(async () => {
                var res = await _httpClient.GetAsync("LeadSource");
                if (res.IsSuccessStatusCode) ViewBag.Leadsourcedata = JsonConvert.DeserializeObject<List<LeadSource>>(await res.Content.ReadAsStringAsync());
            }));

            tasks.Add(Task.Run(async () => {
                var res = await _httpClient.GetAsync("AwcEmployee/getAWcId");
                if (res.IsSuccessStatusCode) ViewBag.TechPersonAWcName = JsonConvert.DeserializeObject<List<TechPersonAwc>>(await res.Content.ReadAsStringAsync());
            }));

            tasks.Add(Task.Run(async () => {
                var res = await _httpClient.GetAsync("OpportunityStatus");
                if (res.IsSuccessStatusCode) ViewBag.OpportunityStatus = JsonConvert.DeserializeObject<List<OpportunityStatus>>(await res.Content.ReadAsStringAsync());
            }));

            await Task.WhenAll(tasks);
        }

        // LOAD PAGE + DROPDOWNS
        public async Task<IActionResult> AddNewLead()
        {
            await LoadDropdowns();
            return View();
        }

        // POST METHOD
        [HttpPost]
        public async Task<IActionResult> AddNewLeadToDb(LeadDto model, IFormFile? sowbrdFile)
        {
            try
            {
                if (sowbrdFile != null && sowbrdFile.Length > 0)
                {
                    string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "leadSOWBRD");
                    if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(sowbrdFile.FileName);
                    string filePath = Path.Combine(folderPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await sowbrdFile.CopyToAsync(stream);
                    }
                    model.sowbrdDocUrl = "/leadSOWBRD/" + fileName;
                }
        

                // Set default values
                model.CreatedById = 2;
                model.CreatedAt = DateTime.UtcNow;
                model.UpdatedAt = DateTime.UtcNow;
                model.IsActive = true;

                var response = await _httpClient.PostAsJsonAsync("Leads/create-new-lead", model);

                if (response.IsSuccessStatusCode)
                {
                    return Json(new { success = true, message = "Lead added successfully!" });
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    return Json(new { success = false, message = error });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveBantAssessment([FromForm] IFormFile attachment, [FromForm] string jsonData)
        {
            try
            {
                var model = JsonConvert.DeserializeObject<BantSubmissionDto>(jsonData);
                
                if (attachment != null && attachment.Length > 0)
                {
                    string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "BantDocs");
                    if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(attachment.FileName);
                    string filePath = Path.Combine(folderPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await attachment.CopyToAsync(stream);
                    }

                    model.bantDocUrl = "/BantDocs/" + fileName;
                }

                var response = await _httpClient.PostAsJsonAsync("https://localhost:7154/api/BantScore/Save-bantScore", model);

                if (response.IsSuccessStatusCode)
                {
                    return Json(new { success = true, message = "Assessment saved successfully." });
                }
                
                var error = await response.Content.ReadAsStringAsync();
                return Json(new { success = false, message = error });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public class BantSubmissionDto
        {
            public long leadId { get; set; }
            public string? companyName { get; set; }
            public string? projectName { get; set; }
            public string? bantDocUrl { get; set; }
            public int budgetScore { get; set; }
            public int authorityScore { get; set; }
            public int needScore { get; set; }
            public int timelineScore { get; set; }
            public int bantScore { get; set; }
            public string? comments { get; set; }
            public string? salesStatus { get; set; }
            public int userId { get; set; }
        }

        public class OpportunityStatus
        {
            public int StatusId { get; set; }
            public string? StatusName { get; set; }
            public string? StatusDescription { get; set; }
            public int DisplayOrder { get; set; }
            public string? ColorCode { get; set; }
        }
    }
}