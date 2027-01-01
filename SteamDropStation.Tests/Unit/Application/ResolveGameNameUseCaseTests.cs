using Microsoft.Extensions.Logging.Abstractions;
using SteamDropStation.Application.Interfaces;
using SteamDropStation.Application.UseCases;
using Xunit;

namespace SteamDropStation.Tests.Unit.Application;

public class ResolveGameNameUseCaseTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-42)]
    public async Task Should_Return_Null_Without_Calling_Service_When_AppId_Is_Invalid(int invalidAppId)
    {
        var service = new FakeGameInfoService("Ignored");
        var useCase = new ResolveGameNameUseCase(service, NullLogger<ResolveGameNameUseCase>.Instance);

        var name = await useCase.ExecuteAsync(invalidAppId);

        Assert.Null(name);
        Assert.Equal(0, service.CallCount);
    }

    [Fact]
    public async Task Should_Return_Game_Name_When_Found()
    {
        var service = new FakeGameInfoService("Team Fortress 2");
        var useCase = new ResolveGameNameUseCase(service, NullLogger<ResolveGameNameUseCase>.Instance);

        var name = await useCase.ExecuteAsync(440);

        Assert.Equal("Team Fortress 2", name);
        Assert.Equal(1, service.CallCount);
    }

    [Fact]
    public async Task Should_Return_Null_When_Service_Throws()
    {
        var service = new FakeGameInfoService(exception: new HttpRequestException("Sem internet"));
        var useCase = new ResolveGameNameUseCase(service, NullLogger<ResolveGameNameUseCase>.Instance);

        var name = await useCase.ExecuteAsync(440);

        Assert.Null(name);
    }

    private sealed class FakeGameInfoService(string? response = null, Exception? exception = null)
        : ISteamGameInfoService
    {
        public int CallCount { get; private set; }

        public Task<string?> GetGameNameAsync(int appId, CancellationToken cancellationToken = default)
        {
            CallCount++;
            if (exception is not null)
            {
                throw exception;
            }

            return Task.FromResult(response);
        }
    }
}
