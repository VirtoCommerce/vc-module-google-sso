using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Xunit;

namespace VirtoCommerce.GoogleSSO.Tests;

public class SignOutTests
{
    private const string Scheme = "GoogleSSO";

    [Theory]
    [InlineData("/admin", "/admin")]
    [InlineData(null, "https://localhost/")]
    public async Task SignOut_ByDefaultWhenProviderIsUnavailable_ReturnsToApplication(string redirectUri, string expectedLocation)
    {
        // Arrange
        var properties = new AuthenticationProperties { RedirectUri = redirectUri };
        var httpContext = GetHttpContext([], new UnavailableConfigurationManager());

        // Act
        await httpContext.SignOutAsync(Scheme, properties);

        // Assert
        Assert.Equal(StatusCodes.Status302Found, httpContext.Response.StatusCode);
        Assert.Equal(expectedLocation, httpContext.Response.Headers.Location);
    }

    [Fact]
    public async Task SignOut_WhenSignOutFromProviderIsEnabled_GoesToProvider()
    {
        // Arrange
        var settings = new Dictionary<string, string> { ["SignOutFromProvider"] = "true" };
        var properties = new AuthenticationProperties { RedirectUri = "/admin" };
        var configurationManager = new StaticConfigurationManager<OpenIdConnectConfiguration>(new OpenIdConnectConfiguration());
        var httpContext = GetHttpContext(settings, configurationManager);

        // Act
        await httpContext.SignOutAsync(Scheme, properties);

        // Assert
        Assert.Equal(StatusCodes.Status302Found, httpContext.Response.StatusCode);
        Assert.StartsWith("https://accounts.google.com/Logout?", httpContext.Response.Headers.Location);
    }

    [Theory]
    [InlineData(null, "select_account")]
    [InlineData("login", "login")]
    [InlineData("", null)]
    public void Prompt_IsConfigurable(string configured, string expected)
    {
        var settings = new Dictionary<string, string>();
        if (configured != null)
        {
            settings["Prompt"] = configured;
        }

        Assert.Equal(expected, GetOptions(settings).Prompt);
    }

    private static DefaultHttpContext GetHttpContext(Dictionary<string, string> settings, IConfigurationManager<OpenIdConnectConfiguration> configurationManager)
    {
        var services = GetServices(settings);
        services.Configure<OpenIdConnectOptions>(Scheme, options => options.ConfigurationManager = configurationManager);

        return new DefaultHttpContext
        {
            RequestServices = services.BuildServiceProvider(),
            Request = { Scheme = "https", Host = new HostString("localhost") },
        };
    }

    private static OpenIdConnectOptions GetOptions(Dictionary<string, string> settings)
    {
        return GetServices(settings).BuildServiceProvider().GetRequiredService<IOptionsMonitor<OpenIdConnectOptions>>().Get(Scheme);
    }

    private static ServiceCollection GetServices(Dictionary<string, string> settings)
    {
        var values = new Dictionary<string, string>
        {
            ["GoogleSSO:Enabled"] = "true",
            ["GoogleSSO:ApplicationId"] = "client-id",
        };

        foreach (var (key, value) in settings)
        {
            values[$"GoogleSSO:{key}"] = value;
        }

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddAuthentication(IdentityConstants.ExternalScheme).AddCookie(IdentityConstants.ExternalScheme);

        new Web.Module { Configuration = new ConfigurationBuilder().AddInMemoryCollection(values).Build() }.Initialize(services);

        return services;
    }

    private sealed class UnavailableConfigurationManager : IConfigurationManager<OpenIdConnectConfiguration>
    {
        public Task<OpenIdConnectConfiguration> GetConfigurationAsync(CancellationToken cancel)
        {
            throw new InvalidOperationException("The provider is unavailable.");
        }

        public void RequestRefresh()
        {
            // Nothing to do here
        }
    }
}
