using System;
using System.Collections.Generic;

namespace lifeplanner
{
    // 生活計画全体の保存データ
    public class LifePlanData
    {
        // 現在残高
        public decimal CurrentBalance { get; set; }

        // 目標残高
        public decimal TargetBalance { get; set; }

        // 生活計画期間
        public DateTime? PlanStartDate { get; set; }

        public DateTime? PlanEndDate { get; set; }

        // 週間区切りの設定
        public bool UseWeekday { get; set; }

        public DayOfWeek WeekStartDay { get; set; }
            = DayOfWeek.Monday;

        // 週間計画
        public List<WeeklyPlan> WeeklyPlans { get; set; }
            = new();

        // 支払予定
        public List<PaymentData> Payments { get; set; }
            = new();
    }

    // 支払予定1件分の保存データ
    public class PaymentData
    {
        // 支払予定日
        public string PaymentDate { get; set; } = "";

        // 支払内容
        public string Description { get; set; } = "";

        // 予定金額
        public decimal? PlannedAmount { get; set; }

        // 確定金額
        public decimal? ActualAmount { get; set; }

        // 支払済み
        public bool IsPaid { get; set; }

        // 支払済みにした際に減算した金額
        public decimal? PaidAmount { get; set; }
    }
}