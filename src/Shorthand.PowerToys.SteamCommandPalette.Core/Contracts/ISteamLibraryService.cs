using Shorthand.PowerToys.SteamCommandPalette.Core.Models;

namespace Shorthand.PowerToys.SteamCommandPalette.Core.Contracts;

public interface ISteamLibraryService {
    IReadOnlyList<SteamGame> GetInstalledGames();
}
