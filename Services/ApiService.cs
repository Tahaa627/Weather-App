using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherApp2.Models;

namespace WeatherApp2.Services
{
    internal static class ApiService
    {
        // Static HttpClient to reuse for all requests
        private static readonly HttpClient HttpClient = new HttpClient();

        static ApiService()
        {
            // Optionally set default headers or timeouts if needed
            HttpClient.DefaultRequestHeaders.Add("Accept", "application/json");
        }

        public static async Task<Root> GetWeather(double latitude, double longitude, string unit)
        {
            try
            {
                var response = string.Empty;
                if (unit == "Fahrenheit")
                {
                     response = await HttpClient.GetStringAsync(string.Format("https://api.openweathermap.org/data/2.5/forecast?lat={0}&lon={1}&appid=8e5dace6166b8081153e50dac3dc9e8d", latitude, longitude));
                }
                else
                {
                     response = await HttpClient.GetStringAsync(string.Format("https://api.openweathermap.org/data/2.5/forecast?lat={0}&lon={1}&units=metric&appid=8e5dace6166b8081153e50dac3dc9e8d", latitude, longitude));
                }
                return JsonConvert.DeserializeObject<Root>(response);
            }
            catch (Exception ex)
            {
                // Log error to the console for debugging in the MAUI output
                Console.WriteLine($"Error retrieving weather data: {ex.Message}");

                // Show an error alert to the user using MAUI
                await DisplayErrorMessage($"Error retrieving weather data: {ex.Message}");

                return null;
            }
        }

        public static async Task<Root> GetCityName(string city,string unit)
        {
            try
            {
                var response = string.Empty;
                if (unit == "Fahrenheit")
                {
                     response = await HttpClient.GetStringAsync(string.Format("https://api.openweathermap.org/data/2.5/forecast?q={0}&appid=8e5dace6166b8081153e50dac3dc9e8d", city));
                }
                else
                {
                    response = await HttpClient.GetStringAsync(string.Format("https://api.openweathermap.org/data/2.5/forecast?q={0}&units=metric&appid=8e5dace6166b8081153e50dac3dc9e8d", city));

                }
                return JsonConvert.DeserializeObject<Root>(response);
            }
            catch (Exception ex)
            {
                // Log error to the console for debugging in the MAUI output
                Console.WriteLine($"Error retrieving weather data for city {city}: {ex.Message}");

                // Show an error alert to the user using MAUI
                await DisplayErrorMessage($"Error retrieving weather data for city {city}: {ex.Message}");

                return null;
            }
        }

        // Method to display the error message to the user
        private static async Task DisplayErrorMessage(string message)
        {
            // Ensure you use the correct page context to show the message
            // This is for demonstration; in an actual MAUI app, you'll need to access the MainPage or another page context
            if (Application.Current.MainPage != null)
            {
                await Application.Current.MainPage.DisplayAlert("Error", message, "OK");
            }
        }
    }

}


