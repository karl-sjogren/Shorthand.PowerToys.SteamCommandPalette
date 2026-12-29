using Shorthand.PowerToys.SteamCommandPalette.Core.Models;

namespace Shorthand.PowerToys.SteamCommandPalette.Core.Contracts;

public interface ISteamGameSearchService {
    IReadOnlyList<SteamGame> Search(string query);
}
