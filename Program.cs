using System;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

class Program
{
    // 👇 Replace with your OpenWeatherMap API Key
    private static string apiKey = "b339de660206262840519bb36257f35d";  

    static async Task Main(string[] args)
    {
        Console.WriteLine("=== Weather App ===");
        Console.Write("Enter city name: ");
        string city = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(city))
        {
            Console.WriteLine("City name cannot be empty!");
            return;
        }

        await GetWeatherAsync(city);
    }

    static async Task GetWeatherAsync(string city)
    {
        string url = $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={apiKey}&units=metric";

        using (HttpClient client = new HttpClient())
        {
            try
            {
                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();

                string responseBody = await response.Content.ReadAsStringAsync();

                JObject weatherData = JObject.Parse(responseBody);

                string cityName = weatherData["name"].ToString();
                string description = weatherData["weather"][0]["description"].ToString();
                string temperature = weatherData["main"]["temp"].ToString();
                string humidity = weatherData["main"]["humidity"].ToString();

                Console.WriteLine($"\nWeather in {cityName}:");
                Console.WriteLine($"🌡 Temperature: {temperature}°C");
                Console.WriteLine($"💧 Humidity: {humidity}%");
                Console.WriteLine($"☁ Condition: {description}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching weather data: " + ex.Message);
            }
        }
    }
}
