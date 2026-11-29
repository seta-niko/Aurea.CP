using System;
using System.IO;
using System.Text.Json;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace lifeplanner
{
    /// <summary>
    /// 家計簿データの保存・読み込み
    /// </summary>
    public static class HouseholdStorage
    {
        // 家計簿データの保存先
        private static string SaveFilePath =>
            Path.Combine(
                LifePlanStorage.SaveDirectory,
                "household.json");

        // 家計簿履歴の保存先
        private static string HistoryDirectory =>
            Path.Combine(
                LifePlanStorage.SaveDirectory,
                "HouseholdHistory");

        // 管理年月に対応する履歴ファイルのパス
        private static string GetHistoryFilePath(
            int year,
            int month)
        {
            return Path.Combine(
                HistoryDirectory,
                $"{year:D4}-{month:D2}.json");
        }

        /// <summary>
        /// 保存されている家計簿履歴の年月一覧を取得
        /// </summary>
        public static List<DateTime> GetHistoryPeriods()
        {
            List<DateTime> periods = new();

            string[] files;

            try
            {
                files = Directory.GetFiles(
                    HistoryDirectory,
                    "*.json",
                    SearchOption.TopDirectoryOnly);
            }
            catch (DirectoryNotFoundException)
            {
                // 履歴がまだ作成されていない場合
                return periods;
            }

            foreach (string file in files)
            {
                string fileName =
                    Path.GetFileNameWithoutExtension(file);

                if (DateTime.TryParseExact(
                    fileName,
                    "yyyy-MM",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime period))
                {
                    periods.Add(
                        new DateTime(
                            period.Year,
                            period.Month,
                            1));
                }
            }

            return periods
                .Distinct()
                .OrderByDescending(period => period)
                .ToList();
        }


        /// <summary>
        /// 指定された年月の家計簿履歴を読み込む
        /// </summary>
        public static HouseholdData LoadHistory(
            int year,
            int month)
        {
            // 年月の妥当性を確認
            _ = new DateTime(year, month, 1);

            string filePath =
                GetHistoryFilePath(year, month);

            string json =
                File.ReadAllText(filePath);

            // 必須項目の存在を確認
            using JsonDocument document =
                JsonDocument.Parse(json);

            JsonElement root = document.RootElement;

            if (root.ValueKind != JsonValueKind.Object ||
                !root.TryGetProperty("Year", out _) ||
                !root.TryGetProperty("Month", out _) ||
                !root.TryGetProperty("OpeningBalance", out _) ||
                !root.TryGetProperty("Transactions", out _))
            {
                throw new InvalidDataException(
                    "履歴データに必要な項目がありません。");
            }

            HouseholdData data =
                JsonSerializer.Deserialize<HouseholdData>(json)
                ?? throw new InvalidDataException(
                    "家計簿履歴の内容が無効です。");

            // ファイル名とデータ内の年月を照合
            if (data.Year != year ||
                data.Month != month)
            {
                throw new InvalidDataException(
                    "履歴ファイル名と管理対象年月が一致しません。");
            }

            return data;
        }

        // JSON出力設定
        private static readonly JsonSerializerOptions JsonOptions =
            new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.Create(
                    UnicodeRanges.All)
            };

        /// <summary>
        /// 家計簿の月次繰越処理
        /// </summary>
        public static void Rollover(
            HouseholdData currentData,
            HouseholdData nextData)
        {
            DateTime currentPeriod = new DateTime(
                currentData.Year,
                currentData.Month,
                1);

            DateTime nextPeriod = new DateTime(
                nextData.Year,
                nextData.Month,
                1);

            // 過去または同じ年月への繰越を禁止
            if (nextPeriod <= currentPeriod)
            {
                throw new InvalidOperationException(
                    "繰越先の管理年月が無効です。");
            }

            // 繰越先に明細が存在する場合は中止
            if (nextData.Transactions.Count != 0)
            {
                throw new InvalidOperationException(
                    "繰越先に収支明細が存在します。");
            }

            Directory.CreateDirectory(HistoryDirectory);

            string historyFilePath =
                GetHistoryFilePath(
                    currentData.Year,
                    currentData.Month);

            // 既存の履歴を上書きしない
            if (File.Exists(historyFilePath) ||
                Directory.Exists(historyFilePath))
            {
                throw new IOException(
                    "対象年月の履歴ファイルが既に存在します。\n" +
                    historyFilePath);
            }

            string tempFilePath =
                historyFilePath + "." +
                Guid.NewGuid().ToString("N") +
                ".tmp";

            bool historyCreated = false;

            try
            {
                // 現在の家計簿データをJSON化
                string json = JsonSerializer.Serialize(
                    currentData,
                    JsonOptions);

                // 一時ファイルに履歴を書き込む
                File.WriteAllText(tempFilePath, json);

                // 履歴ファイルを確定
                // 既存ファイルの上書きは禁止
                File.Move(
                    tempFilePath,
                    historyFilePath);

                historyCreated = true;

                // 繰越先の家計簿データを保存
                Save(nextData);
            }
            catch (Exception rolloverException)
            {
                // 繰越先の保存に失敗した場合は
                // 今回作成した履歴を取り消す
                if (historyCreated)
                {
                    try
                    {
                        File.Delete(historyFilePath);
                    }
                    catch (Exception rollbackException)
                    {
                        throw new IOException(
                            "月次繰越に失敗し、履歴ファイルの" +
                            "取り消しにも失敗しました。\n\n" +
                            "履歴ファイル：\n" +
                            historyFilePath + "\n\n" +
                            "繰越エラー：\n" +
                            rolloverException.Message + "\n\n" +
                            "取り消しエラー：\n" +
                            rollbackException.Message,
                            rollbackException);
                    }
                }

                throw;
            }
            finally
            {
                // 不要な一時ファイルを削除
                try
                {
                    if (File.Exists(tempFilePath))
                    {
                        File.Delete(tempFilePath);
                    }
                }
                catch
                {
                    // 一時ファイルの削除失敗によって
                    // 本来の処理結果を変更しない
                }
            }
        }

        /// <summary>
        /// 家計簿データの保存
        /// </summary>
        public static void Save(HouseholdData data)
        {
            Directory.CreateDirectory(
                LifePlanStorage.SaveDirectory);

            string saveFilePath = SaveFilePath;

            string tempFilePath =
                saveFilePath + "." +
                Guid.NewGuid().ToString("N") +
                ".tmp";

            string json =
                JsonSerializer.Serialize(data, JsonOptions);

            try
            {
                // 一時ファイルへ書き込む
                File.WriteAllText(tempFilePath, json);

                // 書き込み完了後に保存ファイルを更新
                if (File.Exists(saveFilePath))
                {
                    File.Replace(
                        tempFilePath,
                        saveFilePath,
                        null);
                }
                else
                {
                    File.Move(
                        tempFilePath,
                        saveFilePath);
                }
            }
            finally
            {
                // 不要になった一時ファイルを削除
                try
                {
                    if (File.Exists(tempFilePath))
                    {
                        File.Delete(tempFilePath);
                    }
                }
                catch
                {
                    // 一時ファイルの削除失敗によって
                    // 本来の保存結果を変更しない
                }
            }
        }

        /// <summary>
        /// 家計簿データの読み込み
        /// </summary>
        public static HouseholdData Load()
        {
            try
            {
                string json =
                    File.ReadAllText(SaveFilePath);

                return JsonSerializer
                    .Deserialize<HouseholdData>(json)
                    ?? throw new InvalidDataException(
                        "家計簿データの内容が無効です。");
            }
            catch (FileNotFoundException)
            {
                // 初回起動時
                return new HouseholdData();
            }
            catch (DirectoryNotFoundException)
            {
                // 保存フォルダーが未作成の場合
                return new HouseholdData();
            }
        }
    }
}