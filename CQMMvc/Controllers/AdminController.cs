using Microsoft.AspNetCore.Mvc;
using CQMMvc.Services;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;
using CQMMvc.Models;

namespace CQMMvc.Controllers
{
    [CheckAccess]
    [RoleBasedAccess("admin")]
    public class AdminController : Controller
    {
        private readonly HttpClient _httpClient;

        #region ConfigurationField

        public AdminController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri("https://cmsback.sampaarsh.cloud/");
        }

        #endregion

        #region AddToken

        private void AddToken(HttpRequestMessage request)
        {
            string token = CommonVariables.Token();
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        #endregion

       
        public IActionResult Index()
        {
            return View();
        }

        #region Clinic Info
        public async Task<IActionResult> Clinic()
        {
            var request = new HttpRequestMessage(HttpMethod.Get, "admin/clinic");

            AddToken(request);

            var response = await _httpClient.SendAsync(request);
            var jsonData = await response.Content.ReadAsStringAsync();

            var clinic = JsonConvert.DeserializeObject<dynamic>(jsonData);

            return View(clinic);
        }
        #endregion

        #region List Users
        public async Task<IActionResult> Users()
        {
            var request = new HttpRequestMessage(HttpMethod.Get, "admin/users");

            AddToken(request);

            var response = await _httpClient.SendAsync(request);
            var jsonData = await response.Content.ReadAsStringAsync();

            var users = JsonConvert.DeserializeObject<dynamic>(jsonData);

            return View(users);
        }
        #endregion

        //  Create User (GET)
        [HttpGet]
        public IActionResult CreateUser()
        {
            return View();
        }

        //  Create User (POST)
        [HttpPost]
        public async Task<IActionResult> CreateUser(AdminCreateUserRequest model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var json = JsonConvert.SerializeObject(model);

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var request = new HttpRequestMessage(HttpMethod.Post, "admin/users");

            AddToken(request);

            request.Content = content;

            var response = await _httpClient.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Users");
            }

            var error = await response.Content.ReadAsStringAsync();
            ViewBag.Error = error;

            return View(model);
        }
    }
}