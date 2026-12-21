namespace Loupedeck.EgoLitePlugin
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Text.Json;
    using System.Text.RegularExpressions;

    // Reads the list of browser profiles that ego lite keeps in its "Local State" file.
    // Only the directory and the display name of each profile are read.

    internal static class EgoLiteProfiles
    {
        // Directories of the profiles a user can open a window with. ego lite also keeps
        // internal profiles in the same list (for example "Ego Auth"), which are left out.
        private static readonly Regex UserProfileDirectory = new Regex(@"^(Default|Profile \d+)$", RegexOptions.CultureInvariant);

        private static String LocalStatePath => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            "Library", "Application Support", "Citro Labs", "ego lite", "Local State");

        public static Boolean IsUserProfileDirectory(String directory) =>
            !String.IsNullOrEmpty(directory) && UserProfileDirectory.IsMatch(directory);

        // Returns the profiles in the order ego lite created them, or an empty list if they cannot be read.
        public static IReadOnlyList<(String Directory, String Name)> Read()
        {
            var profiles = new List<(String Directory, String Name)>();

            try
            {
                using var document = JsonDocument.Parse(File.ReadAllText(LocalStatePath));

                if (document.RootElement.TryGetProperty("profile", out var profile)
                    && profile.TryGetProperty("info_cache", out var infoCache)
                    && infoCache.ValueKind == JsonValueKind.Object)
                {
                    foreach (var entry in infoCache.EnumerateObject())
                    {
                        if (!IsUserProfileDirectory(entry.Name))
                        {
                            continue;
                        }

                        var name = entry.Value.ValueKind == JsonValueKind.Object
                            && entry.Value.TryGetProperty("name", out var nameElement)
                            && nameElement.ValueKind == JsonValueKind.String
                            ? nameElement.GetString()
                            : null;

                        profiles.Add((entry.Name, String.IsNullOrWhiteSpace(name) ? entry.Name : name));
                    }
                }
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is JsonException)
            {
                PluginLog.Warning(ex, "Could not read the ego lite profile list");
            }

            profiles.Sort((a, b) => ProfileNumber(a.Directory).CompareTo(ProfileNumber(b.Directory)));
            return profiles;
        }

        // "Default" sorts first, then "Profile 1", "Profile 2", ... "Profile 10" by number.
        private static Int32 ProfileNumber(String directory) =>
            Int32.TryParse(directory.AsSpan(directory.LastIndexOf(' ') + 1), out var number) ? number : 0;
    }
}
