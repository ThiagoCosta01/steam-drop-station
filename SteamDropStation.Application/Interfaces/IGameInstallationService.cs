using System;
using System.Collections.Generic;
using System.Text;

namespace SteamDropStation.Application.Interfaces
{
    public interface IGameInstallationService
    {
        bool IsInstalled(int appId);

        string? GetInstallPath(int appId);

        bool InstallGame(int appId);

        void Launch(string gamePath);
    }
}
