using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;
using Shorthand.PowerToys.SteamCommandPalette.Core.Contracts;
using Shorthand.PowerToys.SteamCommandPalette.Core.Models;
using Shorthand.PowerToys.SteamCommandPalette.Extension.Commands;

namespace Shorthand.PowerToys.SteamCommandPalette.Extension.Pages;

internal sealed partial class SteamGamesPage : ListPage {
    private readonly ISteamLibraryService _steamLibraryService;

    public SteamGamesPage(ISteamLibraryService steamLibraryService) {
        _steamLibraryService = steamLibraryService;

        Id = "Shorthand.SteamCommandPalette.Games";
        Name = "Open";
        Title = "Steam Games";
        Icon = Icons.GameController;
        PlaceholderText = "Search installed games";
        ShowDetails = true;
        EmptyContent = new CommandItem(new NoOpCommand()) {
            Title = "No installed Steam games found",
            Icon = Icons.GameController
        };
    }

    public override IListItem[] GetItems() {
        return [.. _steamLibraryService.GetInstalledGames().Select(CreateListItem)];
    }

    private static ListItem CreateListItem(SteamGame game) {
        return new ListItem(new LaunchGameCommand(game)) {
            Title = game.Name,
            Icon = Icons.ForGame(game),
            Details = new SteamGameDetails(game)
        };
    }
}
