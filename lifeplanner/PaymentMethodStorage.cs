using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace lifeplanner
{
    public static class PaymentMethodStorage
    {
        // 支払方法マスタの保存ファイル
        private static string SaveFilePath =>
            Path.Combine(
                LifePlanStorage.SaveDirectory,
                "paymentmethods.json");

        // 支払方法マスタを保存する
        public static void Save(
            List<PaymentMethodData> paymentMethods)
        {
            // 保存先フォルダを作成
            Directory.CreateDirectory(
                LifePlanStorage.SaveDirectory);

            // JSON形式に変換
            string json = JsonSerializer.Serialize(
                paymentMethods,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            // JSONファイルに書き込む
            SafeFileStorage.WriteAllTextAtomic(
            SaveFilePath,
            json);
        }

        // 支払方法マスタを読み込む
        public static List<PaymentMethodData> Load()
        {
            // 保存ファイルが存在しない場合
            if (!File.Exists(SaveFilePath))
            {
                return new List<PaymentMethodData>();
            }

            // JSONファイルを読み込む
            string json = File.ReadAllText(SaveFilePath);

            // JSONから支払方法マスタを復元
            return JsonSerializer.Deserialize<
                List<PaymentMethodData>>(json)
                ?? throw new InvalidDataException(
                    "支払方法マスタの内容が無効です。");
        }
    }
}