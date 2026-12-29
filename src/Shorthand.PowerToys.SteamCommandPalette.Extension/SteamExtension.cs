using System.Runtime.InteropServices;
using Microsoft.CommandPalette.Extensions;

namespace Shorthand.PowerToys.SteamCommandPalette.Extension;

// The GUID has to match the class id in Package.appxmanifest.
[Guid("73D2634E-1A05-4592-AC11-55214CD41577")]
public sealed partial class SteamExtension : IExtension, IDisposable {
    private readonly SteamCommandProvider _commandProvider;
    private readonly ManualResetEvent _extensionDisposedEvent;

    public SteamExtension(SteamCommandProvider commandProvider, ManualResetEvent extensionDisposedEvent) {
        _commandProvider = commandProvider;
        _extensionDisposedEvent = extensionDisposedEvent;
    }

    public object? GetProvider(ProviderType providerType) {
        return providerType switch {
            ProviderType.Commands => _commandProvider,
            _ => null
        };
    }

    public void Dispose() {
        _extensionDisposedEvent.Set();
    }
}
