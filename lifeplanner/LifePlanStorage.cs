using System;
using System.IO;
using System.Text.Json;

namespace lifeplanner
{
    // 生活計画データの保存・読み込み
    public static class LifePlanStorage
    {
        // 初期保存先フォルダー
        // アプリ本体と同じ場所にDataフォルダーを作成
        public static readonly string DefaultSaveDirectory =
            Path.Combine(
                AppContext.BaseDirectory,
                "Data");

        // 現在の保存先フォルダー
        public static string SaveDirectory { get; private set; }
            = DefaultSaveDirectory;

        // 保存ファイル
        private static string SaveFilePath =>
            Path.Combine(SaveDirectory, "lifeplan.json");

        // 保存先フォルダーを切り替える
        public static void SetSaveDirectory(string directory)
        {
            if (string.IsNullOrWhiteSpace(directory))
            {
                throw new ArgumentException(
                    "保存先フォルダーが指定されていません。");
            }

            SaveDirectory = Path.GetFullPath(directory);
        }

        // JSONの設定
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true
        };

        // データを保存
        public static void Save(LifePlanData data)
        {
            // 保存先フォルダーを作成
            Directory.CreateDirectory(SaveDirectory);

            // JSON形式に変換
            string json =
                JsonSerializer.Serialize(data, JsonOptions);

            // ファイルへ書き込み
            SafeFileStorage.WriteAllTextAtomic(
            SaveFilePath,
            json);
        }

        // 保存データを読み込み
        public static LifePlanData? Load()
        {
            // 保存ファイルがなければ何もしない
            if (!File.Exists(SaveFilePath))
                return null;

            // ファイルを読み込む
            string json = File.ReadAllText(SaveFilePath);

            // JSONからデータを復元
            return JsonSerializer.Deserialize<LifePlanData>(
                json, JsonOptions);
        }
        // 生活計画を履歴として保存
        public static void SaveHistory(LifePlanData data)
        {
            // 計画期間が設定されているか確認
            if (!data.PlanStartDate.HasValue ||
                !data.PlanEndDate.HasValue)
            {
                throw new InvalidOperationException(
                    "計画期間が設定されていません。");
            }

            // 履歴保存先フォルダー
            string historyDirectory =
                Path.Combine(SaveDirectory, "History");

            // 履歴保存先フォルダーを作成
            Directory.CreateDirectory(historyDirectory);

            // ファイル名を作成
            string fileName =
                $"{data.PlanStartDate.Value:yyyy-MM-dd}_" +
                $"{data.PlanEndDate.Value:yyyy-MM-dd}.json";

            // 履歴ファイルの保存先
            string historyFilePath =
                Path.Combine(historyDirectory, fileName);

            // JSON形式に変換
            string json =
                JsonSerializer.Serialize(data, JsonOptions);

            // 新しい履歴ファイルを安全に作成
            // 同名ファイルが存在する場合は上書きしない
            SafeFileStorage.CreateNewTextFile(
                historyFilePath,
                json);
        }
    }
}