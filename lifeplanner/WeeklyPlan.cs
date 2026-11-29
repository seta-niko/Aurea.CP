using System;
using System.Collections.Generic;

namespace lifeplanner
{
    public class WeeklyPlan
    {
        // 週番号
        public int WeekNumber { get; set; }

        // 管理期間
        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        // 週初残高
        public decimal? StartBalance { get; set; }

        // 週次目標残高
        public decimal TargetBalance { get; set; }

        // 週間予算
        public decimal? Budget =>
            StartBalance - TargetBalance;

        // 収支明細一覧
        public List<WeeklyTransaction> Transactions
        { get; set; } = new();
    }
}