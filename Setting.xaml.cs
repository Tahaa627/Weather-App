using System.Collections.ObjectModel;
using WeatherApp2.Services;

namespace WeatherApp2;

public partial class Setting : ContentPage
{
    private readonly string filepath;
    public Setting()
    {
        InitializeComponent();
        // Define the file path for storing city names
        filepath = "C:\\Users\\tahab\\source\\repos\\WeatherApp2\\Resources\\CityList.txt";
        LoadCitiesFromFile();
    }
    private async void OnPlusButtonClicked(object sender, EventArgs e)
    {
        string result = await DisplayPromptAsync("Add Country", "Enter the name of the country:");
        var city = await ApiService.GetCityName(result, "Celcius");
        if (!string.IsNullOrWhiteSpace(result) && city != null)
        {
            // Save the city name to the file
            SaveCityToFile(result);

            // Create a button for the new city
            AddCityButton(result);
        }

    }
    private void Clicked_ReturnMainPage(object sender, EventArgs e)
    {
        App.Current.MainPage = new WeatherPage();

    }
    private void AddCityButton(string cityName)
    {
        // Create a button for the city
        Color navyBlue = Colors.Navy;
        Color white = Colors.White;
        var cityButton = new Button
        {
            Text = cityName,
            FontSize = 16,
            HorizontalOptions = LayoutOptions.FillAndExpand,
            BackgroundColor = navyBlue,
            TextColor = white,
        };
        cityButton.Clicked += async (sender, e) =>
        {
            string removeCity = await Application.Current.MainPage.DisplayActionSheet(
                cityName,
                "What would you like to do?",
                null,
                "Remove",
                "Open"
            );

            if (removeCity == "Remove")
            {
                // Remove the city
                RemoveCity(cityName);
                CountryButtonsContainer.Children.Remove(cityButton);
            }
            else if(removeCity == "Open")
            {
                await DisplayAlert("Open", $"You selected {cityName}.", "OK");
                WeatherPage wp = new WeatherPage();
                wp.city = cityName;
                App.Current.MainPage = wp;
            }
        };
        // Add the button to the container
        CountryButtonsContainer.Children.Add(cityButton);
    }
    private void SaveCityToFile(string cityName)
    {
        if (File.Exists(filepath))
        {
            Console.WriteLine("File exists!");
            File.AppendAllText(filepath, cityName + Environment.NewLine);
        }
        else
        {
            Console.WriteLine("File does not exist!");
        }
        // Append the city name to the file
        
    }
    private void LoadCitiesFromFile()
    {
        // Check if the file exists
        if (File.Exists(filepath))
        {
            // Read all lines from the file
            var cityNames = File.ReadAllLines(filepath);

            // Create buttons for each city
            foreach (var cityName in cityNames)
            {
                if (!string.IsNullOrWhiteSpace(cityName))
                {
                    AddCityButton(cityName.Trim());
                }
            }
        }
    }
    private void RemoveCity(string cityName)
    {
        // Check if the file exists
        if (File.Exists(filepath))
        {
            // Read all cities and filter out the one to be removed
            var cityNames = new List<string>(File.ReadAllLines(filepath));
            cityNames.RemoveAll(name => name.Equals(cityName, StringComparison.OrdinalIgnoreCase));

            // Write the updated list back to the file
            File.WriteAllLines(filepath, cityNames);
        }
    }
}