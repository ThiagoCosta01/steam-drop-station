using Microsoft.Extensions.Logging.Abstractions;
using SteamDropStation.Domain.Constants;
using SteamDropStation.Infrastructure.Steam;
using Xunit;

namespace SteamDropStation.Tests.Integration.Infrastructure;

public class SteamServiceTests
{
    [Fact(Skip = "Teste manual: abre o cliente Steam para solicitar a instalação do Transformice.")]
    public void Should_Request_Transformice_Installation()
    {
        // Arrange
        var steamService = new SteamService(NullLogger<SteamService>.Instance);

        // Act
        var result = steamService.InstallGame(SteamConstants.TransformiceAppId);

        // Assert
        Assert.True(result);
    }
}
