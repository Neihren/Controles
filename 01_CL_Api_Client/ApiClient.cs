using _01_CL_Achat;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Collections.Generic;
using System.Text.Json;

namespace _01_CL_Api_Client
{
    public class ApiClient
    {
        static HttpClient client = new HttpClient();

        

        static ApiClient()
        {
            // Remplacer l'url par celle de votre API
            client.BaseAddress = new Uri("https://localhost:7117/");
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        }

        public static async Task<List<Achat>?> GetAchatsAsync()
        {
            HttpResponseMessage response = await client.GetAsync("api/Achat");

            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync();

            List<Achat>? result = JsonSerializer.Deserialize<List<Achat>>(json);

            return result;
        }

        public static async Task<Uri> CreateAchatAsync(Achat achat)
        {

            HttpResponseMessage response = await client.PostAsJsonAsync("api/Achat", achat);

            response.EnsureSuccessStatusCode();

            return response.Headers.Location;
        }

        public static async Task<Uri> CreateAchatAsyncFromJson(string json)
        {
            StringContent content = new StringContent(json, new MediaTypeHeaderValue("application/json"));
            HttpResponseMessage response = await client.PostAsync("api/Achat", content);
            response.EnsureSuccessStatusCode();

            return response.Headers.Location;
        }
    }
}
