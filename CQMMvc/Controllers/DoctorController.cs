using Microsoft.AspNetCore.Mvc;
using CQMMvc.Services;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using CQMMvc.Models;

namespace CQMMvc.Controllers
{
    [CheckAccess]
    [RoleBasedAccess("doctor")]
    public class DoctorController : Controller
    {
        private readonly HttpClient _httpClient;

        public DoctorController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri("https://cmsback.sampaarsh.cloud/");
        }

        private void AddToken(HttpRequestMessage request)
        {
            string token = CommonVariables.Token();
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Queue()
        {
            var request = new HttpRequestMessage(HttpMethod.Get, "doctor/queue");
            AddToken(request);

            var response = await _httpClient.SendAsync(request);
            var jsonData = await response.Content.ReadAsStringAsync();

            var queueItems = JsonConvert.DeserializeObject<List<DoctorQueueItem>>(jsonData);

            return View(queueItems);
        }
    }
}
