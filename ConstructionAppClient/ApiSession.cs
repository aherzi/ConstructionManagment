using ConstructionApp.Shared;
using Newtonsoft.Json;
using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ConstructionAppClient
{
    public static class ApiSession
    {
        public static CookieContainer Cookies { get; } = new CookieContainer();
        public static HttpClient HttpClient { get; } = new HttpClient(new HttpClientHandler
        {
            CookieContainer = Cookies,
            UseCookies = true
        }) { BaseAddress = new Uri("https://localhost:7071/") };

        public static async Task<bool> SignInAsync(User credentials)
        {
            using (var content = new StringContent(JsonConvert.SerializeObject(credentials), Encoding.UTF8, "application/json"))
            using (var response = await HttpClient.PostAsync("api/auth/login", content))
            {
                if (response.StatusCode == HttpStatusCode.Unauthorized) return false;
                response.EnsureSuccessStatusCode();
                var account = JsonConvert.DeserializeObject<User>(await response.Content.ReadAsStringAsync());
                if (account == null) throw new InvalidOperationException("The server did not return the signed-in account.");
                credentials.userid = account.userid;
                credentials.role = account.role;
                return true;
            }
        }

        public static async Task SignOutAsync()
        {
            using (var response = await HttpClient.PostAsync("api/auth/logout", null))
                response.EnsureSuccessStatusCode();
        }
    }
}
