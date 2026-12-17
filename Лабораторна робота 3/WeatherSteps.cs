using System.Globalization;
using System.Net;
using System.Text.Json;
using NUnit.Framework;
using RestSharp;
using TechTalk.SpecFlow;

namespace Api.Tests;

[Binding]
public sealed class WeatherSteps
{
    private RestResponse response = null!;

    [When(@"I request current temperature for latitude (\S+) and longitude (\S+)")]
    public async Task RequestTemperature(string latitude, string longitude)
    {
        var baseUrl = Environment.GetEnvironmentVariable("WEATHER_BASE_URL") ?? "https://api.open-meteo.com";
        using var client = new RestClient(new RestClientOptions(baseUrl) { Timeout = TimeSpan.FromSeconds(20) });
        var request = new RestRequest("v1/forecast")
            .AddQueryParameter("latitude", latitude)
            .AddQueryParameter("longitude", longitude)
            .AddQueryParameter("current", "temperature_2m")
            .AddQueryParameter("temperature_unit", "celsius");
        response = await client.ExecuteAsync(request);
    }

    [Then("the API returns a timestamp and a numerical temperature in Celsius")]
    public void AssertTemperature()
    {
        ApiResponse.AssertStatus(response, HttpStatusCode.OK);
        using var json = JsonDocument.Parse(response.Content!);
        var current = json.RootElement.GetProperty("current");
        var units = json.RootElement.GetProperty("current_units");
        Assert.Multiple(() =>
        {
            Assert.That(current.GetProperty("temperature_2m").TryGetDouble(out var value) && double.IsFinite(value), Is.True);
            Assert.That(units.GetProperty("temperature_2m").GetString(), Is.EqualTo("°C"));
            Assert.That(DateTime.TryParse(current.GetProperty("time").GetString(), CultureInfo.InvariantCulture,
                DateTimeStyles.None, out _), Is.True);
        });
    }

    [Then("the API returns HTTP 400 and explains the latitude error")]
    public void AssertInvalidLatitude()
    {
        ApiResponse.AssertStatus(response, HttpStatusCode.BadRequest);
        using var json = JsonDocument.Parse(response.Content!);
        Assert.That(json.RootElement.GetProperty("error").GetBoolean(), Is.True);
        Assert.That(json.RootElement.GetProperty("reason").GetString(), Does.Contain("latitude").IgnoreCase);
    }
}
