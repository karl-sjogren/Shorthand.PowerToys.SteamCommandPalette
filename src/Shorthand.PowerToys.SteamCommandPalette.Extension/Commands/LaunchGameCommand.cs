using Microsoft.CommandPalette.Extensions.Toolkit;
using Shorthand.PowerToys.SteamCommandPalette.Core.Models;

namespace Shorthand.PowerToys.SteamCommandPalette.Extension.Commands;

internal sealed partial class LaunchGameCommand : OpenUrlCommand {
    public LaunchGameCommand(SteamGame game) : base(game.LaunchUrl) {
        Id = $"Shorthand.SteamCommandPalette.Games.{game.AppId}";
        Name = "Play";
        Result = CommandResult.Dismiss();
    }
}
