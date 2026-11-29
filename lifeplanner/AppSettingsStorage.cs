using System;
using System.IO;
using System.Text.Json;

namespace lifeplanner
{
    // アプリ全体の設定を保存するクラス
    public static class AppSettingsStorage
    {
        // アプリケーション本体のフォルダー
        private static readonly string AppDirectory =
            AppContext.BaseDirectory;

        // 設定ファイルの保存先
        private static readonly string SettingsDirectory =
            Path.Combine(AppDirectory, "Config");

        private static readonly string SettingsFilePath =
            Path.Combine(SettingsDirectory, "settings.json");

        // 保存先の設定を記録する
        public static void SaveDirectory(string directory)
        {
            Directory.CreateDirectory(SettingsDirectory);

            var settings = new AppSettings
            {
                SaveDirectory = directory
            };

            string json = JsonSerializer.Serialize(
                settings,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            SafeFileStorage.WriteAllTextAtomic(
            SettingsFilePath,
            json);
        }

        // 保存先の設定を読み込む
        public static string? LoadDirectory()
        {
            if (!File.Exists(SettingsFilePath))
            {
                return null;
            }

            string json = File.ReadAllText(SettingsFilePath);

            AppSettings? settings =
                JsonSerializer.Deserialize<AppSettings>(json);

            return settings?.SaveDirectory;
        }
    }

    // 設定ファイルに記録する項目
    public class AppSettings
    {
        public string SaveDirectory { get; set; } = "";
    }
}