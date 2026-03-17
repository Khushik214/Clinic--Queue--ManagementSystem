using Newtonsoft.Json;
using System.Text;

namespace CQMMvc
{
    public class AuthService
    {
        private readonly HttpClient _httpClient;

        public AuthService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }

        public async Task<string?> AuthenticateUserAsync(string email, string password)
        {
            string url = "https://cmsback.sampaarsh.cloud/auth/login";

            var payload = new
            {
                email = email,
                password = password
            };

            var content = new StringContent(
                JsonConvert.SerializeObject(payload),
                Encoding.UTF8,
                "application/json"
            );

            Console.WriteLine("SENDING DATA:");
            Console.WriteLine(JsonConvert.SerializeObject(payload));

            HttpResponseMessage response = await _httpClient.PostAsync(url, content);

            string responseBody = await response.Content.ReadAsStringAsync();

           
            Console.WriteLine("STATUS: " + response.StatusCode);
            Console.WriteLine("RESPONSE: " + responseBody);

            return responseBody; 
        }
    }
}
