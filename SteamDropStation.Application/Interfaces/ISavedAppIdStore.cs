using SteamDropStation.Application.Models;

namespace SteamDropStation.Application.Interfaces;

public interface ISavedAppIdStore
{
    IReadOnlyList<SavedAppIdEntry> GetAll();

    void SaveAll(IReadOnlyList<SavedAppIdEntry> entries);
}
