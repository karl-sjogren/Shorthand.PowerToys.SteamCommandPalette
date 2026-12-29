using Microsoft.CommandPalette.Extensions.Toolkit;
using Shorthand.PowerToys.SteamCommandPalette.Core.Models;

namespace Shorthand.PowerToys.SteamCommandPalette.Extension;

internal static class Icons {
    public static IconInfo GameController { get; } = new("\uE7FC");

    public static IconInfo ForGame(SteamGame game) =>
        game.IconPath is null ? GameController : new IconInfo(game.IconPath);
}
