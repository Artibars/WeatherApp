using System.Net.Http;
using System.Text.Json;
public partial class MainPage : ContentPage
{
    private readonly HttpClient client = new HttpClient();
    public MainPage()
    {
        InitializeComponent();
    }
    private async void OnGetWeatherClicked(object sender, EventArgs e)
    {
        try
        {
            string apiKey = "OpenWeatherMap"; // Замените на ключ OpenWeatherMap
            string url = $"https://api.openweathermap.org/data/2.5/weather?q={CityEntry.Text}&appid={apiKey}&units=metric";
            string json = await client.GetStringAsync(url);
            var weatherData = JsonSerializer.Deserialize<WeatherData>(json);
            WeatherLabel.Text = $"Погода: {weatherData.Main.Temp}°C, {weatherData.Weather[0].Description}";
        }
        catch (Exception ex)
        {
            WeatherLabel.Text = $"Ошибка: {ex.Message}";
        }
    }
}
public class WeatherData
{
    public MainData Main { get; set; }
    public WeatherInfo[] Weather { get; set; }
}
public class MainData
{
    public double Temp { get; set; }
}
public class WeatherInfo
{
    public string Description { get; set; }
}