using Microsoft.Extensions.Logging.Abstractions;
using SteamDropStation.Application.Interfaces;
using SteamDropStation.Application.Models;
using SteamDropStation.Application.UseCases;
using Xunit;

namespace SteamDropStation.Tests.Unit.Application;

public class ManageSavedAppIdsUseCaseTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Should_Fail_When_AppId_Is_Not_Positive(int invalidAppId)
    {
        var store = new FakeSavedAppIdStore();
        var useCase = new ManageSavedAppIdsUseCase(
            store,
            NullLogger<ManageSavedAppIdsUseCase>.Instance);

        var result = useCase.Add(invalidAppId, "Invalido");

        Assert.False(result.Success);
        Assert.Empty(store.Entries);
    }

    [Fact]
    public void Should_Add_Entry_With_Trimmed_Label_And_Prevent_Duplicates()
    {
        var store = new FakeSavedAppIdStore();
        var useCase = new ManageSavedAppIdsUseCase(
            store,
            NullLogger<ManageSavedAppIdsUseCase>.Instance);

        var added = useCase.Add(440, "  Team Fortress 2  ");
        var duplicate = useCase.Add(440, "TF2");

        Assert.True(added.Success);
        Assert.Equal(440, added.Entry?.AppId);
        Assert.Equal("Team Fortress 2", added.Entry?.Label);

        Assert.False(duplicate.Success);
        Assert.Single(store.Entries);
    }

    [Fact]
    public void Should_Normalize_Blank_Label_To_Null()
    {
        var store = new FakeSavedAppIdStore();
        var useCase = new ManageSavedAppIdsUseCase(
            store,
            NullLogger<ManageSavedAppIdsUseCase>.Instance);

        var added = useCase.Add(730, "   ");

        Assert.True(added.Success);
        Assert.Null(added.Entry?.Label);
    }

    [Fact]
    public void Should_Remove_Existing_AppId_And_Return_False_When_Missing()
    {
        var store = new FakeSavedAppIdStore([new SavedAppIdEntry(440, "TF2"), new SavedAppIdEntry(730, "CS2")]);
        var useCase = new ManageSavedAppIdsUseCase(
            store,
            NullLogger<ManageSavedAppIdsUseCase>.Instance);

        Assert.True(useCase.Remove(440));
        Assert.False(useCase.Remove(999));

        var remaining = useCase.GetAll();
        Assert.Single(remaining);
        Assert.Equal(730, remaining[0].AppId);
    }

    [Fact]
    public void Should_Update_Label_For_Existing_AppId()
    {
        var store = new FakeSavedAppIdStore([new SavedAppIdEntry(440, null)]);
        var useCase = new ManageSavedAppIdsUseCase(
            store,
            NullLogger<ManageSavedAppIdsUseCase>.Instance);

        Assert.True(useCase.UpdateLabel(440, "  Team Fortress 2  "));
        Assert.False(useCase.UpdateLabel(999, "Inexistente"));
        Assert.False(useCase.UpdateLabel(440, "   "));
        Assert.Equal("Team Fortress 2", store.Entries[0].Label);
    }

    private sealed class FakeSavedAppIdStore : ISavedAppIdStore
    {
        public List<SavedAppIdEntry> Entries { get; private set; }

        public FakeSavedAppIdStore(IEnumerable<SavedAppIdEntry>? initial = null)
        {
            Entries = initial?.ToList() ?? [];
        }

        public IReadOnlyList<SavedAppIdEntry> GetAll() => Entries.ToList();

        public void SaveAll(IReadOnlyList<SavedAppIdEntry> entries) => Entries = [.. entries];
    }
}
