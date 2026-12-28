using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace BasketIQ.IntegrationTests;

public class HealthCheckTests
{
    [Test]
    public async Task GetHealth_ShouldReturnHealthy()
    {
        // Arrange
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        // Act
        using var response = await client.GetAsync("/health");
        var content = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(content, Is.EqualTo("Healthy"));
    }
}