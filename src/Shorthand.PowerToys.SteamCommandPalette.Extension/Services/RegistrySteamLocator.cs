using Microsoft.Win32;
using Shorthand.PowerToys.SteamCommandPalette.Core.Contracts;

namespace Shorthand.PowerToys.SteamCommandPalette.Extension.Services;

public class RegistrySteamLocator : ISteamLocator {
    public string? GetSteamPath() {
        using var key = Registry.CurrentUser.OpenSubKey(@"Software\Valve\Steam");

        return key?.GetValue("SteamPath") as string;
    }
}
