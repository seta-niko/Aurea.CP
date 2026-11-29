using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace lifeplanner
{
    public static class SubscriptionStorage
    {
        // サブスクリプションの保存ファイル
        private static string SaveFilePath =>
            Path.Combine(
                LifePlanStorage.SaveDirectory,
                "subscriptions.json");

        // サブスクリプションデータを保存する
        public static void Save(
            List<SubscriptionData> subscriptions)
        {
            // 保存先フォルダを作成
            Directory.CreateDirectory(
                LifePlanStorage.SaveDirectory);

            // JSON形式に変換
            string json = JsonSerializer.Serialize(
                subscriptions,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            // JSONファイルに書き込む
            SafeFileStorage.WriteAllTextAtomic(
            SaveFilePath,
            json);
        }

        // サブスクリプションデータを読み込む
        public static List<SubscriptionData> Load()
        {
            // 保存ファイルが存在しない場合
            if (!File.Exists(SaveFilePath))
            {
                return new List<SubscriptionData>();
            }

            // JSONファイルを読み込む
            string json = File.ReadAllText(SaveFilePath);

            // JSONからサブスクリプションデータを復元
            return JsonSerializer.Deserialize<
                List<SubscriptionData>>(json)
                ?? throw new InvalidDataException(
                    "サブスクリプションデータの内容が無効です。");
        }
    }
}