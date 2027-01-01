using Microsoft.Extensions.Logging.Abstractions;
using SteamDropStation.Infrastructure.Steam;
using System.Net;
using System.Text;
using Xunit;

namespace SteamDropStation.Tests.Unit.Infrastructure;

public class SteamStoreGameInfoServiceTests
{
    [Fact]
    public void Should_Parse_Game_Name_From_Valid_Steam_Store_Json()
    {
        const string json = """
            {
                "440": {
                    "success": true,
                    "data": {
                        "name": "Team Fortress 2"
                    }
                }
            }
            """;

        var name = SteamStoreGameInfoService.ParseGameName(json, 440);

        Assert.Equal("Team Fortress 2", name);
    }

    [Theory]
    [InlineData("""{"440":{"success":false}}""")]
    [InlineData("""{"440":{"success":true,"data":{}}}""")]
    [InlineData("""{"730":{"success":true,"data":{"name":"CS2"}}}""")]
    [InlineData("""{json invalido""")]
    [InlineData("")]
    public void Should_Return_Null_When_Json_Is_Unsuccessful_Or_Invalid(string json)
    {
        Assert.Null(SteamStoreGameInfoService.ParseGameName(json, 440));
    }

    [Fact]
    public async Task Should_Fetch_Name_From_Expected_Url_And_Cache_Result()
    {
        var handler = new StubHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                """{"730":{"success":true,"data":{"name":"Counter-Strike 2"}}}""",
                Encoding.UTF8,
                "application/json")
        });

        using var httpClient = new HttpClient(handler);
        var service = new SteamStoreGameInfoService(httpClient, NullLogger<SteamStoreGameInfoService>.Instance);

        var first = await service.GetGameNameAsync(730);
        var second = await service.GetGameNameAsync(730);

        Assert.Equal("Counter-Strike 2", first);
        Assert.Equal("Counter-Strike 2", second);
        Assert.Equal(1, handler.CallCount);
        Assert.Equal(
            "https://store.steampowered.com/api/appdetails?appids=730&filters=basic",
            handler.LastRequestUri?.ToString());
    }

    [Fact]
    public async Task Should_Return_Null_And_Not_Cache_When_Http_Fails()
    {
        var handler = new StubHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.InternalServerError));

        using var httpClient = new HttpClient(handler);
        var service = new SteamStoreGameInfoService(httpClient, NullLogger<SteamStoreGameInfoService>.Instance);

        var first = await service.GetGameNameAsync(440);
        var second = await service.GetGameNameAsync(440);

        Assert.Null(first);
        Assert.Null(second);
        Assert.Equal(2, handler.CallCount);
    }

    private sealed class StubHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> responder)
        : HttpMessageHandler
    {
        public int CallCount { get; private set; }
        public Uri? LastRequestUri { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            CallCount++;
            LastRequestUri = request.RequestUri;
            return Task.FromResult(responder(request));
        }
    }
}
