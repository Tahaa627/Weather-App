using System.Security.Cryptography;
using WeatherApp2.Services;
using Microsoft.Maui.Controls;

namespace WeatherApp2;

public partial class WeatherPage : ContentPage
{
    public List<Models.List>WeatherList;
    private double latitude; 
    private double longitude;
    public string unit;
    public string city = "None";
	public WeatherPage()
	{
		InitializeComponent();
        WeatherList = new List<Models.List>();
	}
    protected async override void OnAppearing()
    {
       base.OnAppearing();
        if(city == "None")
        {
            await GetLocation();
            await GetWeatherDataByLocation(latitude, longitude,unit);

        }
        else
        {
            await GetWeatherDataByCity(city, unit);
            city = "None";
        }

    }
    private async void OnChooseTemperatureUnitClicked(object sender, EventArgs e)
    {
        // DisplayActionSheet allows you to show multiple options
        string action = await Application.Current.MainPage.DisplayActionSheet(
            "Select Temperature Unit", // Title
            "Cancel",                  // Cancel button text
            null,                      // Destructive button text (optional)
            "Celsius",                 // Option 1
            "Fahrenheit"               // Option 2
        );

        // Handle the selected option
        if (action == "Celsius")
        {
            unit = "Celsius";
            await DisplayAlert("Selection", "You selected Celsius.", "OK");

        }
        else if (action == "Fahrenheit")
        {
            unit = "Fahrenheit";
            await DisplayAlert("Selection", "You selected Fahrenheit.", "OK");
        }
        else if(action == "Cancel")
        {
            return;
        }
        string city = LblCity.Text;
        var response = await ApiService.GetCityName(city, unit);
        UpdateUI(response);
    }
    private void OnNavigateButtonClicked(object sender, EventArgs e)
    {
        App.Current.MainPage = new Setting();
    }

    public async Task GetLocation()
    {        
        var location = await Geolocation.GetLocationAsync();
        latitude = location.Latitude;
        longitude = location.Longitude; 
    }

    private async void TapLocation_Tapped(object sender, EventArgs e)
    {
        await GetLocation();
        await GetWeatherDataByLocation(latitude, longitude, unit);
    }

    public async Task GetWeatherDataByLocation(double latitude, double longitude, string unit)
    {
        var result = await ApiService.GetWeather(latitude, longitude, unit);
        UpdateUI(result);
        
    }

    private async void ImageButton_Clicked(object sender, EventArgs e)
    {
        var response = await DisplayPromptAsync(title: "", message: "", placeholder: "Search weather by city", accept: "Search", cancel: "Cancel");
        if (response != null)
        {
            await GetWeatherDataByCity(response, unit);
        }
    }

    public async Task GetWeatherDataByCity(string city, string unit)
    {
        var result = await ApiService.GetCityName(city, unit);
        UpdateUI(result);


    }
    public void UpdateUI(dynamic result)
    {
        if (result == null || result.list == null)
        {
            // Handle the error or return
            Console.WriteLine("Error: result or result.list is null.");
            return;
        }

        WeatherList.Clear();

        foreach (var item in result.list)
        {
            WeatherList.Add(item);
        }

        CvWeather.ItemsSource = null;
        CvWeather.ItemsSource = WeatherList;

        if (result.city != null)
            LblCity.Text = result.city.name ?? "Unknown City";

        if (result.list.Count > 0)
        {
            var firstItem = result.list[0];
            LblWeatherDescription.Text = firstItem.weather?[0]?.description ?? "No Description";
            if(unit == "Fahrenheit")
            {
                LblTemperature.Text = (firstItem.main?.temperature?.ToString() ?? "N/A") + "°F";
            }
            else
            {
                LblTemperature.Text = (firstItem.main?.temperature?.ToString() ?? "N/A") + "°C";
            }
            Lblhumidity.Text = (firstItem.main?.humidity?.ToString() ?? "N/A") + "%";
            Lblwind.Text = (firstItem.wind?.speed?.ToString() ?? "N/A") + "km/h";
            ImgWeatherIcon.Source = firstItem.weather?[0]?.customIcon ?? "defaultIcon.png";
        }
    }

}