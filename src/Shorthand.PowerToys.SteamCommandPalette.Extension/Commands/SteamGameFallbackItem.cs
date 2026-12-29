using Microsoft.CommandPalette.Extensions.Toolkit;
using Shorthand.PowerToys.SteamCommandPalette.Core.Contracts;

namespace Shorthand.PowerToys.SteamCommandPalette.Extension.Commands;

/// <summary>
/// Shows a single match for the text typed on the Command Palette start page. A fallback can only show
/// one result, so several of these are registered to show the best matches.
/// </summary>
internal sealed partial class SteamGameFallbackItem : FallbackCommandItem {
    private readonly ISteamGameSearchService _steamGameSearchService;
    private readonly int _matchIndex;
    private readonly Lock _updateLock = new();

    public SteamGameFallbackItem(ISteamGameSearchService steamGameSearchService, int matchIndex)
        : base(new NoOpCommand(), $"Steam game, match {matchIndex + 1}", $"Shorthand.SteamCommandPalette.Fallback.{matchIndex + 1}") {
        _steamGameSearchService = steamGameSearchService;
        _matchIndex = matchIndex;

        Hide();
    }

    public override void UpdateQuery(string query) {
        // Command Palette may send a new query before the previous one has completed.
        lock(_updateLock) {
            var game = _steamGameSearchService.Search(query).ElementAtOrDefault(_matchIndex);
            if(game is null) {
                Hide();
                return;
            }

            Command = new LaunchGameCommand(game);
            Icon = Icons.ForGame(game);
            Subtitle = "Steam game";
            Title = game.Name;
        }
    }

    // Command Palette leaves out fallbacks without a title. The title defaults to the name of the command, so that has to be empty as well.
    private void Hide() {
        Title = string.Empty;
        Subtitle = string.Empty;
        Command = new NoOpCommand { Name = string.Empty };
    }
}
