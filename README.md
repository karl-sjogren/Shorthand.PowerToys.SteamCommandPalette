# Shorthand Steam Games for Command Palette

An extension for [PowerToys Command Palette](https://learn.microsoft.com/en-us/windows/powertoys/command-palette/overview)
that lists your installed Steam games and launches them.

Games are read from the local Steam installation, including additional library folders, so no
Steam account or API key is needed. The most recently played games are listed first.

Games can be found in two ways:

* Open `Steam Games` to browse and filter all installed games, with artwork and details for the
  selected game.
* Type part of a name on the Command Palette start page. The five best matches are shown under
  `Fallbacks`. To mix them with the other results, enable global results for each of the
  `Steam game, match` fallbacks in the Command Palette settings for this extension.

## Installing

Requires Windows 10 2004 or later with PowerToys Command Palette and Steam installed.

Install `Shorthand Steam Games for Command Palette` from the Microsoft Store, and run `Reload` (Reload Command Palette
extensions) in Command Palette.

## Installing from source

Requires the .NET SDK specified in `global.json` and Developer Mode enabled in the Windows settings. A version
installed from the Microsoft Store has to be uninstalled first, and the other way around.

```powershell
dotnet build
Add-AppxPackage -Register ./src/Shorthand.PowerToys.SteamCommandPalette.Extension/bin/x64/Debug/net11.0-windows10.0.26100.0/win-x64/AppxManifest.xml
```

Then run `Reload` (Reload Command Palette extensions) in Command Palette and open `Steam Games`.

The extension runs from the build output, so the folder has to stay in place. Command Palette keeps
the process running, which locks the files. Stop it before building again and reload afterwards:

```powershell
Stop-Process -Name Shorthand.PowerToys.SteamCommandPalette.Extension
```

To uninstall:

```powershell
Get-AppxPackage Karl-JohanSjgren.ShorthandSteamGamesforCommandPale | Remove-AppxPackage
```

## Project structure

* `src/Shorthand.PowerToys.SteamCommandPalette.Core` finds and parses the Steam library files.
* `src/Shorthand.PowerToys.SteamCommandPalette.Extension` contains the Command Palette integration and MSIX packaging.

## Tests

```powershell
dotnet test
```

## Releasing

See [docs/releasing.md](docs/releasing.md).
