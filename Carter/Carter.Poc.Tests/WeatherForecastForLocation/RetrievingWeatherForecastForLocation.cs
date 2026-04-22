using System.Net;
using System.Net.Http.Json;
using Carter.Poc.Tests.Fixtures;

namespace Carter.Poc.Tests.WeatherForecastForLocation;

public class RetrievingWeatherForecastForLocation(ApiFixture fixture)
    : IClassFixture<ApiFixture>
{
    private readonly HttpClient _client = fixture.CreateClient();

    [Fact]
    public async Task ForLiege_ReturnsWeatherForecast()
    {
        var response = await _client.GetAsync("/weatherforecast/Liege");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task ForLiege_ResponseIncludesDescription()
    {
        var response = await _client.GetAsync("/weatherforecast/Liege");
        var forecast = await response.Content.ReadFromJsonAsync<WeatherForecast>();

        Assert.StartsWith("The weather for Liege is", forecast!.Description);
    }

    [Fact]
    public async Task ForLiege_ResponseIncludesTemperatureInCelsius()
    {
        var response = await _client.GetAsync("/weatherforecast/Liege");
        var forecast = await response.Content.ReadFromJsonAsync<WeatherForecast>();

        Assert.InRange(forecast!.TemperatureC, -60, 60);
    }

    [Fact]
    public async Task ForLiege_TemperatureFahrenheitMatchesCelsius()
    {
        var response = await _client.GetAsync("/weatherforecast/Liege");
        var forecast = await response.Content.ReadFromJsonAsync<WeatherForecast>();

        Assert.Equal(32 + (int)(forecast!.TemperatureC * 9.0 / 5.0), forecast.TemperatureF);
    }

    private record WeatherForecast(int TemperatureC, int TemperatureF, string Description);
}
