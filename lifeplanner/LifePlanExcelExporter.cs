using System;
using ClosedXML.Excel;

namespace lifeplanner
{
    public static class LifePlanExcelExporter
    {
        // 支払予定日を計画期間に基づいて変換する
        private static bool TryParseExportPaymentDate(
        string? text,
        LifePlanData data,
        out DateTime date)
    {
        date = default;

        if (string.IsNullOrWhiteSpace(text))
            return false;

        text = text.Trim();

        // 年を含む日付形式（新形式）
        if (DateTime.TryParseExact(
            text,
            new[] { "yyyy-MM-dd", "yyyy/M/d", "yyyy-M-d" },
            System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.None,
            out date))
        {
            return true;
        }

        // 計画期間が設定されていない場合
        if (!data.PlanStartDate.HasValue ||
            !data.PlanEndDate.HasValue)
        {
            return false;
        }

        // 年を含まない月日形式（旧形式）
        string[] parts = text.Split('/');

        if (parts.Length != 2)
            return false;

        if (!int.TryParse(parts[0], out int month) ||
            !int.TryParse(parts[1], out int day))
        {
            return false;
        }

        if (month < 1 || month > 12)
            return false;

        DateTime startDate = data.PlanStartDate.Value.Date;
        DateTime endDate = data.PlanEndDate.Value.Date;

        // 計画期間内の年を使用して日付を判定
        for (int year = startDate.Year;
             year <= endDate.Year;
             year++)
        {
            if (day < 1 ||
                day > DateTime.DaysInMonth(year, month))
            {
                continue;
            }

            DateTime candidate =
                new DateTime(year, month, day);

            if (candidate >= startDate &&
                candidate <= endDate)
            {
                date = candidate;
                return true;
            }
        }

        return false;
    }


        public static void Export(LifePlanData data, string filePath)
        {
            using var workbook = new XLWorkbook();

            // ワークシートを1枚作成
            var sheet = workbook.Worksheets.Add("生活計画");

            // タイトル
            sheet.Cell("A1").Value = "生活計画";
            sheet.Range("A1:E1").Merge();
            sheet.Cell("A1").Style.Font.Bold = true;
            sheet.Cell("A1").Style.Font.FontSize = 16;

            // 基本情報
            sheet.Cell("A3").Value = "基本情報";
            sheet.Cell("A3").Style.Font.Bold = true;

            sheet.Cell("A4").Value = "計画開始日";
            if (data.PlanStartDate.HasValue)
            {
                sheet.Cell("B4").Value = data.PlanStartDate.Value;
                sheet.Cell("B4").Style.DateFormat.Format = "yyyy/mm/dd";
            }

            sheet.Cell("A5").Value = "計画終了日";
            if (data.PlanEndDate.HasValue)
            {
                sheet.Cell("B5").Value = data.PlanEndDate.Value;
                sheet.Cell("B5").Style.DateFormat.Format = "yyyy/mm/dd";
            }

            sheet.Cell("A6").Value = "現在残高";
            sheet.Cell("B6").Value = data.CurrentBalance;

            sheet.Cell("A7").Value = "目標残高";
            sheet.Cell("B7").Value = data.TargetBalance;

            // 金額の表示形式
            sheet.Range("B6:B7").Style.NumberFormat.Format = "#,##0\"円\"";

            // 週間計画
            int row = 10;

            sheet.Cell(row, 1).Value = "週間計画";
            sheet.Cell(row, 1).Style.Font.Bold = true;
            row += 2;

            if (data.WeeklyPlans != null)
            {
                foreach (var week in data.WeeklyPlans)
                {
                    // 週の見出し
                    sheet.Cell(row, 1).Value =
                        $"第{week.WeekNumber}週 " +
                        $"({week.StartDate:MM/dd}～{week.EndDate:MM/dd})";

                    sheet.Range(row, 1, row, 3).Merge();
                    sheet.Cell(row, 1).Style.Font.Bold = true;
                    sheet.Range(row, 1, row, 3)
                        .Style.Fill.BackgroundColor = XLColor.LightBlue;

                    row++;

                    // 開始残高
                    sheet.Cell(row, 1).Value = "開始残高";
                    if (week.StartBalance.HasValue)
                    {
                        sheet.Cell(row, 3).Value = week.StartBalance.Value;
                    }
                    row++;

                    // 目標残高
                    sheet.Cell(row, 1).Value = "目標残高";
                    sheet.Cell(row, 3).Value = week.TargetBalance;
                    row++;

                    // 使用可能予算
                    sheet.Cell(row, 1).Value = "使用可能予算";
                    if (week.Budget.HasValue)
                    {
                        sheet.Cell(row, 3).Value = week.Budget.Value;
                    }
                    row++;

                    // 収支明細の見出し
                    sheet.Cell(row, 1).Value = "日付";
                    sheet.Cell(row, 2).Value = "内容";
                    sheet.Cell(row, 3).Value = "収支";

                    sheet.Range(row, 1, row, 3)
                        .Style.Font.Bold = true;

                    row++;

                    // 収支明細
                    if (week.Transactions != null)
                    {
                        foreach (var transaction in week.Transactions)
                        {
                            if (transaction.Date.HasValue)
                            {
                                sheet.Cell(row, 1).Value =
                                    transaction.Date.Value;

                                // 年は保持したまま、月/日のみ表示する
                                sheet.Cell(row, 1)
                                    .Style.DateFormat.Format = "m/d";
                            }

                            sheet.Cell(row, 2).Value =
                                transaction.Description ?? "";

                            sheet.Cell(row, 3).Value =
                                transaction.Amount;

                            row++;
                        }
                    }

                    // 週と週の間に空行
                    row += 2;
                }
            }

            // 金額の表示形式
            sheet.Range(12, 3, Math.Max(row, 12), 3)
                .Style.NumberFormat.Format = "#,##0\"円\"";

            // ========================================
            // 支払予定一覧
            // ========================================

            // 見出し
            sheet.Cell(row, 1).Value = "支払予定一覧";
            sheet.Range(row, 1, row, 5).Merge();
            sheet.Cell(row, 1).Style.Font.Bold = true;
            sheet.Cell(row, 1).Style.Font.FontSize = 12;
            sheet.Range(row, 1, row, 5)
                .Style.Fill.BackgroundColor = XLColor.LightBlue;

            row++;

            // 列見出し
            sheet.Cell(row, 1).Value = "支払予定日";
            sheet.Cell(row, 2).Value = "支払内容";
            sheet.Cell(row, 3).Value = "予定金額";
            sheet.Cell(row, 4).Value = "確定金額";
            sheet.Cell(row, 5).Value = "支払済";

            sheet.Range(row, 1, row, 5).Style.Font.Bold = true;
            row++;

            // 支払予定データ
            if (data.Payments != null)
            {
                foreach (var payment in data.Payments)
                {
                    // 支払予定日
                    if (!string.IsNullOrWhiteSpace(payment.PaymentDate))
                    {
                        // 日付として変換できる場合は月/日形式で出力
                        if (TryParseExportPaymentDate(
                         payment.PaymentDate,
                         data,
                         out DateTime paymentDate))
                        {
                            sheet.Cell(row, 1).Value = paymentDate;
                            sheet.Cell(row, 1).Style.DateFormat.Format = "m/d";
                        }
                        else
                        {
                            // 日付に変換できない場合は文字列のまま出力
                            sheet.Cell(row, 1).Value = payment.PaymentDate;
                        }
                    }

                    // 支払内容
                    sheet.Cell(row, 2).Value = payment.Description ?? "";

                    // 予定金額
                    sheet.Cell(row, 3).Value = payment.PlannedAmount;

                    // 確定金額
                    if (payment.ActualAmount.HasValue)
                    {
                        sheet.Cell(row, 4).Value = payment.ActualAmount.Value;
                    }

                    // 支払状態
                    sheet.Cell(row, 5).Value =
                        payment.IsPaid ? "済" : "未";

                    row++;
                }
            }

            /// 金額の表示形式（予定金額・確定金額）
            sheet.Range(1, 3, Math.Max(row, 1), 4)
                .Style.NumberFormat.Format = "#,##0\"円\"";

            // 列幅を自動調整
            sheet.Columns().AdjustToContents();

            // 金額が ####### にならないよう列幅を確保
            sheet.Column(1).Width = Math.Max(sheet.Column(1).Width, 18);
            sheet.Column(2).Width = Math.Max(sheet.Column(2).Width, 18);
            sheet.Column(3).Width = Math.Max(sheet.Column(3).Width, 15);
            sheet.Column(4).Width = Math.Max(sheet.Column(4).Width, 15);
            sheet.Column(5).Width = Math.Max(sheet.Column(5).Width, 12);

            // Excelファイルを保存
            workbook.SaveAs(filePath);
        }
    }
}