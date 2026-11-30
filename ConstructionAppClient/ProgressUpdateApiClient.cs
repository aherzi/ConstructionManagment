using ConstructionApp.Shared;
using System;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;


namespace ConstructionAppClient
{
    public class ProgressUpdateApiClient
    {
        private readonly HttpClient httpClient;

        public ProgressUpdateApiClient(HttpClient client)
        {
            httpClient = client;
        }

        public async Task<bool> SubmitUpdateAsync(SubmitUpdateDTO dto)
        {
            string json = JsonConvert.SerializeObject(dto);

            using (var content = new StringContent(
                json, Encoding.UTF8, "application/json"))
            {
                using (var response = await httpClient.PostAsync("api/progressupdates", content))
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        string detail = await response.Content.ReadAsStringAsync();
                        try
                        {
                            var problem = Newtonsoft.Json.Linq.JObject.Parse(detail);
                            detail = (string)problem["detail"] ?? (string)problem["title"] ?? detail;
                        }
                        catch (JsonException) { }
                        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                            detail = "Your session has expired. Sign out and sign in again.";
                        else if (response.StatusCode == System.Net.HttpStatusCode.Forbidden && string.IsNullOrWhiteSpace(detail))
                            detail = "You do not have permission to submit an update for this site.";
                        throw new InvalidOperationException("Submission failed (" + (int)response.StatusCode + "): " + detail);
                    }
                    return true;
                }
            }
        }
    }
}
