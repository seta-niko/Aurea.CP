using System;

namespace lifeplanner
{
    public class WeeklyTransaction
    {
        // 収支発生日
        public DateTime? Date { get; set; }

        // 収支内容
        public string Description { get; set; } = "";

        // 収支金額（未入力を許可）
        public decimal? Amount { get; set; }
    }
}