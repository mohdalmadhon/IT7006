using System;
using System.IO;
using App.Helpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace App.Tests
{
    // Tests for saving, loading and applying appearance settings
    [TestClass]
    public class AppearanceTests
    {
        private string folder;

        [TestInitialize]
        public void SetUp()
        {
            folder = Path.Combine(Path.GetTempPath(), "scais-tests-" + Guid.NewGuid().ToString("N"));
        }

        [TestCleanup]
        public void TearDown()
        {
            Theme.Apply(AppearanceSettings.Default);
            if (Directory.Exists(folder))
            {
                Directory.Delete(folder, true);
            }
        }

        [TestMethod]
        public void Serialize_ThenParse_KeepsEverySetting()
        {
            AppearanceSettings settings = new AppearanceSettings
            {
                Mode = ThemeMode.Dark,
                AccentName = "Purple",
                Size = TextSize.Large
            };

            AppearanceSettings parsed = AppearanceSettings.Parse(settings.Serialize());

            Assert.AreEqual(ThemeMode.Dark, parsed.Mode);
            Assert.AreEqual("Purple", parsed.AccentName);
            Assert.AreEqual(TextSize.Large, parsed.Size);
        }

        [TestMethod]
        public void Parse_WithBrokenText_FallsBackToDefaults()
        {
            AppearanceSettings parsed = AppearanceSettings.Parse("mode=Neon\nnonsense\naccent=Rainbow\nsize=99");

            Assert.AreEqual(ThemeMode.Light, parsed.Mode);
            Assert.AreEqual("Blue", parsed.AccentName);
            Assert.AreEqual(TextSize.Normal, parsed.Size);
        }

        [TestMethod]
        public void Parse_WithNull_ReturnsDefaults()
        {
            AppearanceSettings parsed = AppearanceSettings.Parse(null);

            Assert.AreEqual(ThemeMode.Light, parsed.Mode);
        }

        [TestMethod]
        public void Store_SaveThenLoad_ReturnsSameSettingsForThatUser()
        {
            AppearanceStore store = new AppearanceStore(folder);
            Guid user = Guid.NewGuid();

            store.Save(user, new AppearanceSettings { Mode = ThemeMode.Dark, AccentName = "Green" });
            AppearanceSettings loaded = store.Load(user);

            Assert.AreEqual(ThemeMode.Dark, loaded.Mode);
            Assert.AreEqual("Green", loaded.AccentName);
        }

        [TestMethod]
        public void Store_Load_ForUserWithoutFile_ReturnsDefaults()
        {
            AppearanceStore store = new AppearanceStore(folder);
            store.Save(Guid.NewGuid(), new AppearanceSettings { Mode = ThemeMode.Dark });

            AppearanceSettings loaded = store.Load(Guid.NewGuid());

            Assert.AreEqual(ThemeMode.Light, loaded.Mode);
        }

        [TestMethod]
        public void ThemeApply_Dark_ChangesBackgroundAndText()
        {
            Theme.Apply(AppearanceSettings.Default);
            var lightBackground = Theme.Background;

            Theme.Apply(new AppearanceSettings { Mode = ThemeMode.Dark });

            Assert.AreNotEqual(lightBackground, Theme.Background);
            Assert.IsTrue(Theme.Main.GetBrightness() > Theme.Background.GetBrightness());
        }

        [TestMethod]
        public void ThemeApply_Accent_UsesThatColour()
        {
            Theme.Apply(new AppearanceSettings { AccentName = "Orange" });

            Assert.AreEqual(Theme.AccentColor("Orange"), Theme.Accent);
        }

        [TestMethod]
        public void ThemeApply_UnknownAccent_FallsBackToBlue()
        {
            Theme.Apply(new AppearanceSettings { AccentName = "Rainbow" });

            Assert.AreEqual(Theme.AccentColor("Blue"), Theme.Accent);
        }
    }
}
