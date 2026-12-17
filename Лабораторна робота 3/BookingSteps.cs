using System.Net;
using System.Text.Json.Serialization;
using NUnit.Framework;
using RestSharp;
using TechTalk.SpecFlow;

namespace Api.Tests;

[Binding]
public sealed class BookingSteps
{
    private const string DefaultUrl = "https://restful-booker.herokuapp.com";
    private readonly RestClient client = new(new RestClientOptions(
        Environment.GetEnvironmentVariable("BOOKER_BASE_URL") ?? DefaultUrl)
    {
        Timeout = TimeSpan.FromSeconds(20)
    });
    private readonly Booking original = new("Lab23", $"Booking-{Guid.NewGuid():N}"[..20], 145, true,
        new("2027-01-10", "2027-01-12"), "Breakfast");
    private Booking Updated => original with { TotalPrice = 185, DepositPaid = false, AdditionalNeeds = "Late check-in" };
    private string? token;
    private int? bookingId;
    private bool deleted;
    private RestResponse<CreatedBooking> creation = null!;
    private RestResponse<Booking> current = null!;

    [Given("I have a Restful Booker auth token")]
    public async Task Authenticate()
    {
        var request = new RestRequest("auth", Method.Post).AddJsonBody(new
        {
            username = Environment.GetEnvironmentVariable("BOOKER_USERNAME") ?? "admin",
            password = Environment.GetEnvironmentVariable("BOOKER_PASSWORD") ?? "password123"
        });
        var response = await client.ExecuteAsync<AuthToken>(request);
        token = ApiResponse.RequireData(response, HttpStatusCode.OK).Token;
        Assert.That(token, Is.Not.Null.And.Not.Empty);
    }

    [When("I create a booking with valid details")]
    public async Task Create()
    {
        creation = await client.ExecuteAsync<CreatedBooking>(
            new RestRequest("booking", Method.Post).AddHeader("Accept", "application/json").AddJsonBody(original));
        if (creation.Data?.BookingId is > 0)
            bookingId = creation.Data.BookingId;
    }

    [Then("the API returns the new booking ID and its details")]
    public void AssertCreation()
    {
        var booking = ApiResponse.RequireData(creation, HttpStatusCode.OK);
        Assert.That(booking.BookingId, Is.GreaterThan(0));
        Assert.That(booking.Booking, Is.EqualTo(original));
    }

    [When("I fetch the new booking")]
    public async Task Read() => current = await client.ExecuteAsync<Booking>(BookingRequest(Method.Get));

    [Then("the returned booking matches the original details")]
    public void AssertRead() => Assert.That(ApiResponse.RequireData(current, HttpStatusCode.OK), Is.EqualTo(original));

    [When("I replace the booking details")]
    public async Task Update() =>
        current = await client.ExecuteAsync<Booking>(AuthorizedRequest(Method.Put).AddJsonBody(Updated));

    [Then("the update response and a fresh read contain the changed details")]
    public async Task AssertUpdate()
    {
        Assert.That(ApiResponse.RequireData(current, HttpStatusCode.OK), Is.EqualTo(Updated));
        await Read();
        Assert.That(ApiResponse.RequireData(current, HttpStatusCode.OK), Is.EqualTo(Updated));
    }

    [When("I delete the booking")]
    public async Task Delete()
    {
        var response = await client.ExecuteAsync(AuthorizedRequest(Method.Delete));
        ApiResponse.AssertStatus(response, HttpStatusCode.Created);
        deleted = true;
    }

    [Then("a fresh read returns 404")]
    public async Task AssertDeleted() =>
        ApiResponse.AssertStatus(await client.ExecuteAsync(BookingRequest(Method.Get)), HttpStatusCode.NotFound);

    [AfterScenario("booker")]
    public async Task CleanUp()
    {
        try
        {
            if (bookingId.HasValue && token is not null && !deleted)
            {
                var response = await client.ExecuteAsync(AuthorizedRequest(Method.Delete));
                TestContext.Progress.WriteLine($"Cleanup of test booking {bookingId}: {(int)response.StatusCode}.");
            }
        }
        finally
        {
            client.Dispose();
        }
    }

    private RestRequest BookingRequest(Method method) =>
        new RestRequest("booking/{id}", method)
            .AddUrlSegment("id", bookingId ?? throw new InvalidOperationException("The test booking has no ID."))
            .AddHeader("Accept", "application/json");

    private RestRequest AuthorizedRequest(Method method) =>
        BookingRequest(method).AddHeader("Cookie", $"token={token}");

    private sealed record AuthToken([property: JsonPropertyName("token")] string? Token);
    private sealed record CreatedBooking(
        [property: JsonPropertyName("bookingid")] int BookingId,
        [property: JsonPropertyName("booking")] Booking Booking);

    private sealed record Booking(
        [property: JsonPropertyName("firstname")] string FirstName,
        [property: JsonPropertyName("lastname")] string LastName,
        [property: JsonPropertyName("totalprice")] int TotalPrice,
        [property: JsonPropertyName("depositpaid")] bool DepositPaid,
        [property: JsonPropertyName("bookingdates")] Dates BookingDates,
        [property: JsonPropertyName("additionalneeds")] string AdditionalNeeds);

    private sealed record Dates(
        [property: JsonPropertyName("checkin")] string CheckIn,
        [property: JsonPropertyName("checkout")] string CheckOut);
}
