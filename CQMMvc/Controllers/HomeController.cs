using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using CQMMvc.Models;
using CQMMvc.Services;
using Newtonsoft.Json;
using System.Net.Http.Headers;

namespace CQMMvc.Controllers;

[CheckAccess]
public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly HttpClient _httpClient;

    public HomeController(ILogger<HomeController> logger, IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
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
        var role = HttpContext.Session.GetString("UserRole");
        ViewBag.UserRole = role;

        switch (role?.ToLower())
        {
            case "admin":
                return await AdminDashboard();
            case "doctor":
                return await DoctorDashboard();
            case "patient":
                return await PatientDashboard();
            case "receptionist":
                return await ReceptionistDashboard();
            default:
                return View();
        }
    }

    private async Task<IActionResult> AdminDashboard()
    {
       
        var clinicRequest = new HttpRequestMessage(HttpMethod.Get, "admin/clinic");
        AddToken(clinicRequest);
        var clinicResponse = await _httpClient.SendAsync(clinicRequest);
        var clinicData = await clinicResponse.Content.ReadAsStringAsync();
        var clinic = JsonConvert.DeserializeObject<dynamic>(clinicData);

        ViewBag.ClinicData = clinic;
        return View("AdminDashboard");
    }

    private async Task<IActionResult> DoctorDashboard()
    {
        
        var queueRequest = new HttpRequestMessage(HttpMethod.Get, "doctor/queue");
        AddToken(queueRequest);
        var queueResponse = await _httpClient.SendAsync(queueRequest);
        var queueData = await queueResponse.Content.ReadAsStringAsync();
        var queueItems = JsonConvert.DeserializeObject<List<DoctorQueueItem>>(queueData);

        ViewBag.QueueItems = queueItems;
        return View("DoctorDashboard");
    }

    private async Task<IActionResult> PatientDashboard()
    {
        
        var appointmentsRequest = new HttpRequestMessage(HttpMethod.Get, "appointments/my");
        AddToken(appointmentsRequest);
        var appointmentsResponse = await _httpClient.SendAsync(appointmentsRequest);
        var appointmentsData = await appointmentsResponse.Content.ReadAsStringAsync();
        var appointments = JsonConvert.DeserializeObject<List<Appointment>>(appointmentsData);

        ViewBag.Appointments = appointments;
        return View("PatientDashboard");
    }

    private async Task<IActionResult> ReceptionistDashboard()
    {
        
        var today = DateTime.Today.ToString("yyyy-MM-dd");
        var queueRequest = new HttpRequestMessage(HttpMethod.Get, $"queue?date={today}");
        AddToken(queueRequest);
        var queueResponse = await _httpClient.SendAsync(queueRequest);
        var queueData = await queueResponse.Content.ReadAsStringAsync();
        var queueEntries = JsonConvert.DeserializeObject<List<QueueEntry>>(queueData);

        ViewBag.QueueEntries = queueEntries;
        return View("ReceptionistDashboard");
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
