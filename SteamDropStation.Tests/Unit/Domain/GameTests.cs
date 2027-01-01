using SteamDropStation.Domain.Constants;
using SteamDropStation.Domain.Entities;
using Xunit;

namespace SteamDropStation.Tests.Unit.Domain;

public class GameTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-999)]
    public void Should_Throw_When_AppId_Is_Not_Positive(int invalidAppId)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Game(invalidAppId, "Invalid"));
    }

    [Fact]
    public void Should_Create_TransformiceGame_With_Expected_Defaults()
    {
        var game = new TransformiceGame();

        Assert.Equal(SteamConstants.TransformiceAppId, game.AppId);
        Assert.Equal(SteamConstants.TransformiceName, game.Name);
        Assert.Null(game.RemainingDrops);
        Assert.Null(game.GamePath);
    }

    [Fact]
    public void Should_Set_And_Validate_Transformice_Installation_Path()
    {
        var game = new TransformiceGame();

        Assert.Throws<ArgumentException>(() => game.SetInstallationPath(""));
        Assert.Throws<ArgumentException>(() => game.SetInstallationPath("   "));

        game.SetInstallationPath(@"C:\Program Files (x86)\Steam\steamapps\common\Transformice");
        Assert.Equal(@"C:\Program Files (x86)\Steam\steamapps\common\Transformice", game.GamePath);
    }
}
