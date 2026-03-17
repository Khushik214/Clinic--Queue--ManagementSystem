using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using CQMMvc.Models;

namespace CQMMvc.Controllers
{
    public class AuthController : Controller
    {
        private readonly AuthService _authService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthController(AuthService authService, IHttpContextAccessor httpContextAccessor)
        {
            _authService = authService;
            _httpContextAccessor = httpContextAccessor;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            var jsonData = await _authService.AuthenticateUserAsync(email, password);

            if (string.IsNullOrEmpty(jsonData))
            {
                ViewBag.Error = "No response from server!";
                return View();
            }

            var loginResponse = JsonConvert.DeserializeObject<LoginResponse>(jsonData);

            if (loginResponse == null || string.IsNullOrEmpty(loginResponse.token))
            {
                ViewBag.Error = "Login Failed! Check Email/Password";
                return View();
            }

            string token = loginResponse.token;
            string role = loginResponse.user.role;

            if (string.IsNullOrEmpty(token))
            {
                ViewBag.Error = "Invalid credentials.";
                return View();
            }

            _httpContextAccessor.HttpContext.Session.SetString("JWTToken", token);
            _httpContextAccessor.HttpContext.Session.SetString("UserRole", role);
            _httpContextAccessor.HttpContext.Session.SetString("UserName", loginResponse.user.name);

            if (role.Equals("patient", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToAction("Index", "Appointment");
            }
            else if (role.Equals("doctor", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToAction("Queue", "Doctor");
            }
            else if (role.Equals("receptionist", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToAction("Index", "Queue");
            }
            else if (role.Equals("admin", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToAction("Index", "Admin");
            }
            else
            {
                ViewBag.Error = "Unknown role.";
                return View();
            }
        }

        public IActionResult Logout()
        {
            _httpContextAccessor.HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}