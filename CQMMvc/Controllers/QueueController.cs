using Microsoft.AspNetCore.Mvc;
using CQMMvc.Services;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using CQMMvc.Models;

namespace CQMMvc.Controllers
{
    [CheckAccess]
    [RoleBasedAccess("receptionist")]
    public class QueueController : Controller
    {
        private readonly HttpClient _httpClient;

        public QueueController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri("https://cmsback.sampaarsh.cloud/");
        }

        private void AddToken(HttpRequestMessage request)
        {
            string token = CommonVariables.Token();
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

       
        public async Task<IActionResult> Index()
        {
            return await Queue(DateTime.Today.ToString("yyyy-MM-dd"));
        }

        
        public async Task<IActionResult> Queue(string date)
        {
            if (string.IsNullOrEmpty(date))
                date = DateTime.Today.ToString("yyyy-MM-dd");

            var request = new HttpRequestMessage(HttpMethod.Get, $"queue?date={date}");
            AddToken(request);

            var response = await _httpClient.SendAsync(request);
            var jsonData = await response.Content.ReadAsStringAsync();

            var queueEntries = JsonConvert.DeserializeObject<List<QueueEntry>>(jsonData);

            ViewBag.SelectedDate = date;
            return View(queueEntries);
        }

       
        [HttpPost]
        public async Task<IActionResult> Update(int id, QueueUpdateRequest model)
        {
            if (!ModelState.IsValid)
                return RedirectToAction("Index");

            var json = JsonConvert.SerializeObject(model);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            var request = new HttpRequestMessage(HttpMethod.Patch, $"queue/{id}");
            AddToken(request);
            request.Content = content;

            var response = await _httpClient.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            var error = await response.Content.ReadAsStringAsync();
            ViewBag.Error = error;
            return RedirectToAction("Index");
        }
    }
}
