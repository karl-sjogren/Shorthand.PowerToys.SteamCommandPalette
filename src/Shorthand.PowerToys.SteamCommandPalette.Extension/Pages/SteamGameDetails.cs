using System.Globalization;
using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;
using Shorthand.PowerToys.SteamCommandPalette.Core.Models;

namespace Shorthand.PowerToys.SteamCommandPalette.Extension.Pages;

internal sealed partial class SteamGameDetails : Details {
    private const double _bytesPerMegabyte = 1024 * 1024;
    private const double _bytesPerGigabyte = _bytesPerMegabyte * 1024;

    public SteamGameDetails(SteamGame game) {
        Title = game.Name;
        Size = ContentSize.Medium;
        Metadata = [
            CreateTextElement("Last played", game.LastPlayed?.ToLocalTime().ToString("D", CultureInfo.CurrentCulture) ?? "Never"),
            CreateTextElement("Size on disk", FormatSize(game.SizeOnDisk))
        ];

        if(game.ArtworkPath is not null) {
            // HeroImage is only rendered as a 64 pixel icon, while images in the body can fill the width of the pane.
            Body = $"![Artwork](<{new Uri(game.ArtworkPath).AbsoluteUri}?--x-cmdpal-fit=fit>)";
        }
    }

    private static string FormatSize(long bytes) {
        if(bytes < _bytesPerGigabyte) {
            return string.Create(CultureInfo.CurrentCulture, $"{bytes / _bytesPerMegabyte:N0} MB");
        }

        return string.Create(CultureInfo.CurrentCulture, $"{bytes / _bytesPerGigabyte:N1} GB");
    }

    private static DetailsElement CreateTextElement(string key, string text) {
        return new DetailsElement {
            Key = key,
            Data = new DetailsLink { Text = text }
        };
    }
}
