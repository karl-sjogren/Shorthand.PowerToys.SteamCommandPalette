using System.IO.Abstractions;
using Microsoft.CommandPalette.Extensions;
using Shmuelie.WinRTServer;
using Shmuelie.WinRTServer.CsWinRT;
using Shorthand.PowerToys.SteamCommandPalette.Core.Services;
using Shorthand.PowerToys.SteamCommandPalette.Extension;
using Shorthand.PowerToys.SteamCommandPalette.Extension.Services;

if(args is not ["-RegisterProcessAsComServer", ..]) {
    return;
}

using var extensionDisposedEvent = new ManualResetEvent(false);
var steamLibraryService = new SteamLibraryService(new RegistrySteamLocator(), new FileSystem());
var steamGameSearchService = new SteamGameSearchService(steamLibraryService, TimeProvider.System);
var extension = new SteamExtension(new SteamCommandProvider(steamLibraryService, steamGameSearchService), extensionDisposedEvent);

var server = new ComServer();
server.RegisterClass<SteamExtension, IExtension>(() => extension);
server.Start();

// Command Palette disposes the extension when it no longer needs the process.
extensionDisposedEvent.WaitOne();
server.Stop();
server.UnsafeDispose();
