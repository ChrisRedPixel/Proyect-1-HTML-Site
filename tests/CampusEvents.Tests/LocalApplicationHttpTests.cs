using System.Data.Common;
using System.Net;
using CampusEvents.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;

namespace CampusEvents.Tests;

public class LocalApplicationHttpTests
{
    private const string SimulatedDatabaseError = "Internal database failure used only by this test.";

    [Fact]
    public async Task Home_RendersNavigationAndServesItsStylesheet()
    {
        using var host = CreateHost();
        using var browser = CreateBrowser(host);
        using var response = await browser.GetAsync("/");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Campus", await response.Content.ReadAsStringAsync());

        using var stylesheet = await browser.GetAsync("/css/site.css");
        Assert.Equal(HttpStatusCode.OK, stylesheet.StatusCode);
        Assert.Equal("text/css", stylesheet.Content.Headers.ContentType?.MediaType);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("abc")]
    public async Task Events_InvalidPageSizeRendersAnHtmlBadRequest(string pageSize)
    {
        using var host = CreateHost();
        using var browser = CreateBrowser(host);
        using var response = await browser.GetAsync($"/Events?pageSize={pageSize}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("Choose a page size of 10, 25, or 50.", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task DeleteConfirmed_RejectsGetAndRoutesPostToOrganizerAuthorization()
    {
        using var host = CreateHost();
        using var browser = CreateBrowser(host);

        using var response = await browser.GetAsync("/Events/DeleteConfirmed/1");

        Assert.Equal(HttpStatusCode.MethodNotAllowed, response.StatusCode);
        Assert.Contains("POST", response.Content.Headers.Allow);

        using var post = await browser.PostAsync("/Events/DeleteConfirmed/1", new FormUrlEncodedContent([]));
        Assert.Equal(HttpStatusCode.Redirect, post.StatusCode);
        var location = new Uri(browser.BaseAddress!, Assert.IsType<Uri>(post.Headers.Location));
        Assert.Equal("/Account/Login", location.AbsolutePath);
        Assert.Equal("/Events/DeleteConfirmed/1", QueryHelpers.ParseQuery(location.Query)["ReturnUrl"].ToString());
    }

    [Fact]
    public async Task Anonymous_ParticipantRequest_RedirectsToLoginWithLocalReturnUrl()
    {
        using var host = CreateHost();
        using var browser = CreateBrowser(host);
        using var response = await browser.GetAsync("/Participant");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        var location = new Uri(browser.BaseAddress!, Assert.IsType<Uri>(response.Headers.Location));
        Assert.Equal(browser.BaseAddress!.Host, location.Host);
        Assert.Equal("/Account/Login", location.AbsolutePath);
        Assert.Equal("/Participant", QueryHelpers.ParseQuery(location.Query)["ReturnUrl"].ToString());
    }

    [Fact]
    public async Task AccountPosts_RejectRequestsAboveTheConfiguredBudget()
    {
        using var host = CreateHost();
        using var browser = CreateBrowser(host);

        for (var attempt = 0; attempt < 5; attempt++)
        {
            using var response = await browser.PostAsync("/Account/Login", new FormUrlEncodedContent([]));
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        using var limited = await browser.PostAsync("/Account/Login", new FormUrlEncodedContent([]));
        Assert.Equal(HttpStatusCode.TooManyRequests, limited.StatusCode);
        Assert.Contains("Too many attempts", await limited.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Events_UnexpectedFailureReturnsSafeErrorPage()
    {
        using var host = CreateHost(services =>
            services.ConfigureDbContext<ApplicationDbContext>(options => options.AddInterceptors(new DatabaseFailure())));
        using var browser = CreateBrowser(host);
        using var response = await browser.GetAsync("/Events");

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.True(response.Headers.CacheControl?.NoStore);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("Something went wrong", html);
        Assert.Contains("Reference:", html);
        Assert.DoesNotContain(SimulatedDatabaseError, html);
    }

    private static WebApplicationFactory<Program> CreateHost(Action<IServiceCollection>? configureServices = null)
    {
        return new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            // The failure test intercepts opening the connection. The other requests finish without a database.
            builder.UseSetting("ConnectionStrings:DefaultConnection",
                @"Server=(localdb)\MSSQLLocalDB;Database=CemsHttpBoundaryUnused;Integrated Security=True");
            if (configureServices is not null)
            {
                builder.ConfigureTestServices(configureServices);
            }
        });
    }

    private static HttpClient CreateBrowser(WebApplicationFactory<Program> host)
    {
        return host.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            BaseAddress = new Uri("https://localhost")
        });
    }

    private sealed class DatabaseFailure : DbConnectionInterceptor
    {
        public override ValueTask<InterceptionResult> ConnectionOpeningAsync(
            DbConnection connection,
            ConnectionEventData eventData,
            InterceptionResult result,
            CancellationToken cancellationToken = default)
        {
            throw new InvalidOperationException(SimulatedDatabaseError);
        }
    }
}
