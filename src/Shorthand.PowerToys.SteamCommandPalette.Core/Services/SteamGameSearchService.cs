using System.Globalization;
using Shorthand.PowerToys.SteamCommandPalette.Core.Contracts;
using Shorthand.PowerToys.SteamCommandPalette.Core.Models;

namespace Shorthand.PowerToys.SteamCommandPalette.Core.Services;

public class SteamGameSearchService : ISteamGameSearchService {
    private const int _minimumQueryLength = 2;
    private const CompareOptions _compareOptions = CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace;
    private static readonly TimeSpan _cacheDuration = TimeSpan.FromMinutes(1);
    private static readonly CompareInfo _compareInfo = CultureInfo.InvariantCulture.CompareInfo;

    private readonly ISteamLibraryService _steamLibraryService;
    private readonly TimeProvider _timeProvider;
    private readonly Lock _cacheLock = new();

    private IReadOnlyList<SearchableGame> _cachedGames = [];
    private DateTimeOffset _cacheExpiresAt = DateTimeOffset.MinValue;

    public SteamGameSearchService(ISteamLibraryService steamLibraryService, TimeProvider timeProvider) {
        _steamLibraryService = steamLibraryService;
        _timeProvider = timeProvider;
    }

    public IReadOnlyList<SteamGame> Search(string query) {
        var queryWords = GetWords(query);
        var joinedQuery = string.Concat(queryWords);
        if(joinedQuery.Length < _minimumQueryLength) {
            return [];
        }

        // The sort is stable, so equally good matches stay ordered by when they were last played.
        return [.. GetGames()
            .Where(game => queryWords.All(word => _compareInfo.IndexOf(game.JoinedName, word, _compareOptions) >= 0))
            .OrderBy(game => GetRank(game, joinedQuery, queryWords[0]))
            .Select(game => game.Game)];
    }

    // A search runs on every keystroke, which is too often to read all the manifests from disk.
    private IReadOnlyList<SearchableGame> GetGames() {
        lock(_cacheLock) {
            var now = _timeProvider.GetUtcNow();
            if(now >= _cacheExpiresAt) {
                _cachedGames = [.. _steamLibraryService.GetInstalledGames().Select(CreateSearchableGame)];
                _cacheExpiresAt = now + _cacheDuration;
            }

            return _cachedGames;
        }
    }

    private static int GetRank(SearchableGame game, string joinedQuery, string firstQueryWord) {
        if(_compareInfo.IsPrefix(game.JoinedName, joinedQuery, _compareOptions)) {
            return 0;
        }

        if(game.Words.Any(word => _compareInfo.IsPrefix(word, firstQueryWord, _compareOptions))) {
            return 1;
        }

        return 2;
    }

    private static SearchableGame CreateSearchableGame(SteamGame game) {
        var words = GetWords(game.Name);

        return new SearchableGame(game, words, string.Concat(words));
    }

    // Punctuation is dropped so that "sid meiers" finds "Sid Meier's".
    private static string[] GetWords(string text) {
        return [.. text
            .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
            .Select(word => string.Concat(word.Where(char.IsLetterOrDigit)))
            .Where(word => word.Length > 0)];
    }

    private sealed record SearchableGame(SteamGame Game, string[] Words, string JoinedName);
}
