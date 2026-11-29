using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

namespace lifeplanner
{
    /// <summary>
    /// 家計簿の期間管理データ
    /// </summary>
    public class HouseholdData
    {
        // 管理対象年月
        public int Year { get; set; } = DateTime.Today.Year;

        public int Month { get; set; } = DateTime.Today.Month;

        // 期首財布残高
        public decimal OpeningBalance { get; set; } = 0;

        // 収支明細
        public List<HouseholdTransaction> Transactions { get; set; } = new();

        // 月間支出
        [JsonIgnore]
        public decimal TotalExpense =>
            Transactions.Sum(transaction => transaction.Expense);

        // 月間収入
        [JsonIgnore]
        public decimal TotalIncome =>
            Transactions.Sum(transaction => transaction.Income);

        // 残高調整額の合計
        [JsonIgnore]
        public decimal TotalAdjustment =>
            Transactions.Sum(transaction => transaction.Adjustment);

        // 現在の財布残高
        [JsonIgnore]
        public decimal WalletBalance =>
            OpeningBalance + TotalIncome - TotalExpense + TotalAdjustment;
    }

    /// <summary>
    /// 家計簿の収支明細
    /// </summary>
    public class HouseholdTransaction
    {
        // 明細識別ID
        public Guid Id { get; set; } = Guid.NewGuid();

        // 日付
        public DateTime Date { get; set; } = DateTime.Today;

        // 分類
        public string Category { get; set; } = "未分類";

        // 内容
        public string Description { get; set; } = "";

        // 支出
        public decimal Expense { get; set; } = 0;

        // 収入
        public decimal Income { get; set; } = 0;

        // 残高調整額
        public decimal Adjustment { get; set; } = 0;

        // メモ
        public string Memo { get; set; } = "";
    }
}