namespace Shorthand.PowerToys.SteamCommandPalette.Core.Models;

public class VdfNode {
    public required string Name { get; set; }
    public string? Value { get; set; }
    public List<VdfNode> Children { get; } = [];

    public string? GetValue(string name) =>
        Children.FirstOrDefault(child => child.Name.Equals(name, StringComparison.OrdinalIgnoreCase))?.Value;
}
