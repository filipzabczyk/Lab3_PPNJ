using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using System.Net.Http;
using Lab3_PPNJ.Models;


using System.Text.Json;
using Lab3_PPNJ.Models;

namespace Lab3_PPNJ.Services
{
    public class APITest
    {
        public HttpClient client;

        public async Task<WeatherResponse?> GetData(string city)
        {
            client = new HttpClient();

            string apiKey = "180a611fdb887a05417f4f9db90b724e";
            string call = $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={apiKey}&units=metric&lang=pl";

            string response = await client.GetStringAsync(call);

            WeatherResponse? weather = JsonSerializer.Deserialize<WeatherResponse>(
                response,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );

            return weather;
        }
    }
}