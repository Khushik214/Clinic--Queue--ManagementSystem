using Microsoft.AspNetCore.Mvc;
using CQMMvc.Services;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using CQMMvc.Models;

namespace CQMMvc.Controllers
{
    [CheckAccess]
    [RoleBasedAccess("patient")]
    public class AppointmentController : Controller
    {
        private readonly HttpClient _httpClient;

        public AppointmentController(IHttpClientFactory httpClientFactory)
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
            var request = new HttpRequestMessage(HttpMethod.Get, "appointments/my");
            AddToken(request);

            var response = await _httpClient.SendAsync(request);
            var jsonData = await response.Content.ReadAsStringAsync();

            var appointments = JsonConvert.DeserializeObject<List<Appointment>>(jsonData);

            return View(appointments);
        }

        public IActionResult Create()
        {
            return View();
        }

       
        [HttpPost]
        public async Task<IActionResult> Create(BookAppointmentRequest model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var json = JsonConvert.SerializeObject(model);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            var request = new HttpRequestMessage(HttpMethod.Post, "appointments");
            AddToken(request);
            request.Content = content;

            var response = await _httpClient.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            var error = await response.Content.ReadAsStringAsync();
            ViewBag.Error = error;
            return View(model);
        }

        public async Task<IActionResult> Details(int id)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"appointments/{id}");
            AddToken(request);

            var response = await _httpClient.SendAsync(request);
            
            if (!response.IsSuccessStatusCode)
            {
                return NotFound();
            }

            var jsonData = await response.Content.ReadAsStringAsync();
            var appointment = JsonConvert.DeserializeObject<Appointment>(jsonData);

            return View(appointment);
        }
    }
}
