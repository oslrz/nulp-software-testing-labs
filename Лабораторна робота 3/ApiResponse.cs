using System.Net;
using NUnit.Framework;
using RestSharp;

namespace Api.Tests;

internal static class ApiResponse
{
    public static void AssertStatus(RestResponse response, HttpStatusCode expected) =>
        Assert.That(response.StatusCode, Is.EqualTo(expected),
            $"{response.ResponseStatus} {response.ErrorMessage}\n{response.Content}");

    public static T RequireData<T>(RestResponse<T> response, HttpStatusCode status) where T : class
    {
        AssertStatus(response, status);
        Assert.That(response.Data, Is.Not.Null, response.Content);
        return response.Data!;
    }
}
