using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace App.Helpers
{
    // Light or dark colour theme
    public enum ThemeMode
    {
        Light,
        Dark
    }

    // Text size used across the app
    public enum TextSize
    {
        Small,
        Normal,
        Large
    }

    // A user's appearance choices: theme, accent colour and text size
    public class AppearanceSettings
    {
        public ThemeMode Mode { get; set; } = ThemeMode.Light;

        public string AccentName { get; set; } = "Blue";

        public TextSize Size { get; set; } = TextSize.Normal;

        public static AppearanceSettings Default
        {
            get { return new AppearanceSettings(); }
        }

        public AppearanceSettings Copy()
        {
            return new AppearanceSettings { Mode = Mode, AccentName = AccentName, Size = Size };
        }

        public string Serialize()
        {
            return "mode=" + Mode + Environment.NewLine
                + "accent=" + AccentName + Environment.NewLine
                + "size=" + Size + Environment.NewLine;
        }

        // Reads settings saved by Serialize
        public static AppearanceSettings Parse(string text)
        {
            AppearanceSettings settings = Default;
            if (string.IsNullOrWhiteSpace(text))
            {
                return settings;
            }

            foreach (string line in text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
            {
                int split = line.IndexOf('=');
                if (split <= 0)
                {
                    continue;
                }
                string key = line.Substring(0, split).Trim().ToLowerInvariant();
                string value = line.Substring(split + 1).Trim();

                ThemeMode mode;
                TextSize size;
                if (key == "mode" && Enum.TryParse(value, true, out mode) && Enum.IsDefined(typeof(ThemeMode), mode))
                {
                    settings.Mode = mode;
                }
                else if (key == "accent" && Theme.AccentNames.Contains(value, StringComparer.OrdinalIgnoreCase))
                {
                    settings.AccentName = Theme.AccentNames.First(n => string.Equals(n, value, StringComparison.OrdinalIgnoreCase));
                }
                else if (key == "size" && Enum.TryParse(value, true, out size) && Enum.IsDefined(typeof(TextSize), size))
                {
                    settings.Size = size;
                }
            }
            return settings;
        }
    }

    // Saves and loads appearance settings per user in the local application data folder
    public class AppearanceStore
    {
        private readonly string folder;

        public AppearanceStore()
            : this(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SCAIS"))
        {
        }

        public AppearanceStore(string folder)
        {
            this.folder = folder;
        }

        public string PathFor(Guid userId)
        {
            return Path.Combine(folder, "appearance-" + userId.ToString("N", CultureInfo.InvariantCulture) + ".txt");
        }

        // Loads a user's settings, or the defaults if none are saved
        public AppearanceSettings Load(Guid userId)
        {
            try
            {
                string path = PathFor(userId);
                return File.Exists(path) ? AppearanceSettings.Parse(File.ReadAllText(path)) : AppearanceSettings.Default;
            }
            catch (IOException ex)
            {
                ErrorLogger.Log(ex, "Loading appearance settings");
                return AppearanceSettings.Default;
            }
            catch (UnauthorizedAccessException ex)
            {
                ErrorLogger.Log(ex, "Loading appearance settings");
                return AppearanceSettings.Default;
            }
        }

        // Saves a user's settings
        public bool Save(Guid userId, AppearanceSettings settings)
        {
            try
            {
                Directory.CreateDirectory(folder);
                File.WriteAllText(PathFor(userId), (settings ?? AppearanceSettings.Default).Serialize());
                return true;
            }
            catch (IOException ex)
            {
                ErrorLogger.Log(ex, "Saving appearance settings");
                return false;
            }
            catch (UnauthorizedAccessException ex)
            {
                ErrorLogger.Log(ex, "Saving appearance settings");
                return false;
            }
        }
    }
}
