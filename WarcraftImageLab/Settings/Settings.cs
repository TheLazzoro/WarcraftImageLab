using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using WarcraftImageLab.ImageProcessing.Enums;

namespace WarcraftImageLab
{
    public class Settings
    {
        private static Settings? instance;
        private static readonly string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Warcraft Image Lab/settings.json");

        #region Window settings

        public int WindowX = 100;
        public int WindowY = 100;
        public int WindowWidth = 1000;
        public int WindowHeight = 600;

        #endregion

        #region Filter settings

        [JsonIgnore]
        public BorderModeEnum BorderMode = BorderModeEnum.None;
        [JsonIgnore]
        public bool BorderBTN = false;
        [JsonIgnore]
        public bool BorderPAS = false;
        [JsonIgnore]
        public bool BorderATC = false;
        [JsonIgnore]
        public bool BorderInfocard = false;
        [JsonIgnore]
        public bool BorderInfocardUpgrade = false;
        [JsonIgnore]
        public bool BorderDISBTN = false;
        [JsonIgnore]
        public bool BorderDISPAS = false;
        [JsonIgnore]
        public bool BorderDISATC = false;

        [JsonIgnore]
        public bool Resize = false;
        [JsonIgnore]
        public int WidthNew = 16;
        [JsonIgnore]
        public int HeightNew = 16;

        #endregion

        #region Export settings

        public ImageFormatExportable ImageFormat = ImageFormatExportable.JPG;
        public int QualityJPG = 5;
        public int QualityWebP = 5;
        public CompressionDDS CompressionDDS = CompressionDDS.BC1;
        public QualityDDS QualityDDS = QualityDDS.Balanced;
        public bool GenerateMipmapsDDS = true;
        public BlpType BlpType = BlpType.Compressed;
        public int BlpQuality = 80;
        public int BlpPalettedColors = 256;
        public bool BlpMergeHeaders = true;
        public bool BlpProgressiveEncoding = false;
        public bool BlpCompressPalette = true;
        public bool BlpErrorDiffusion = false;
        public int BlpMipmapCount = 1;

        public bool KeepFilename = false;

        #endregion

        /// <summary>
        /// Public so the JSON source generator can construct it. Use <see cref="Load"/> to get the shared instance.
        /// </summary>
        public Settings() { }

        public static Settings Load()
        {
            if (instance != null)
                return instance;

            Settings? settings = null;
            if (File.Exists(filePath))
            {
                try
                {
                    var file = File.ReadAllText(filePath);
                    settings = JsonSerializer.Deserialize(file, SettingsJsonContext.Default.Settings);
                }
                catch (Exception)
                {
                    // Corrupt or incompatible settings file. Fall back to defaults.
                }
            }
            instance = settings ?? new Settings();

            return instance;
        }

        public static void Save()
        {
            if (instance == null)
                return;

            string dir = Path.GetDirectoryName(filePath)!;

            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            File.WriteAllText(filePath, JsonSerializer.Serialize(instance, SettingsJsonContext.Default.Settings));
        }
    }

    [JsonSourceGenerationOptions(WriteIndented = true, IncludeFields = true)]
    [JsonSerializable(typeof(Settings))]
    internal partial class SettingsJsonContext : JsonSerializerContext
    {
    }
}
