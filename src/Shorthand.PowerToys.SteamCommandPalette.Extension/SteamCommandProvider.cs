using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;
using Shorthand.PowerToys.SteamCommandPalette.Core.Contracts;
using Shorthand.PowerToys.SteamCommandPalette.Extension.Commands;
using Shorthand.PowerToys.SteamCommandPalette.Extension.Pages;

namespace Shorthand.PowerToys.SteamCommandPalette.Extension;

public partial class SteamCommandProvider : CommandProvider {
    private const int _fallbackCount = 5;

    private readonly ICommandItem[] _commands;
    private readonly IFallbackCommandItem[] _fallbackCommands;

    public SteamCommandProvider(ISteamLibraryService steamLibraryService, ISteamGameSearchService steamGameSearchService) {
        Id = "Shorthand.SteamCommandPalette";
        DisplayName = "Steam Games";
        Icon = Icons.GameController;

        _commands = [
            new CommandItem(new SteamGamesPage(steamLibraryService)) {
                Title = "Steam Games",
                Subtitle = "Launch an installed Steam game"
            }
        ];

        _fallbackCommands = [.. Enumerable
            .Range(0, _fallbackCount)
            .Select(matchIndex => new SteamGameFallbackItem(steamGameSearchService, matchIndex))];
    }

    public override ICommandItem[] TopLevelCommands() =>
        _commands;

    public override IFallbackCommandItem[] FallbackCommands() =>
        _fallbackCommands;
}
