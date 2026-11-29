namespace lifeplanner
{
    public class SubscriptionData
    {
        // サービス識別用ID
        public Guid Id { get; set; } = Guid.NewGuid();

        // サービス名
        public string Name { get; set; } = "";

        // 契約金額
        public decimal Amount { get; set; } = 0;

        // 年額契約かどうか
        public bool IsAnnual { get; set; } = false;

        // 支払方法のID
        public Guid? PaymentMethodId { get; set; }

        // 契約中かどうか
        public bool IsActive { get; set; } = true;

        // 備考
        public string Memo { get; set; } = "";

        // 月額換算金額
        [System.Text.Json.Serialization.JsonIgnore]
        public decimal MonthlyAmount =>
            IsAnnual ? Amount / 12m : Amount;

        // 年額換算金額
        [System.Text.Json.Serialization.JsonIgnore]
        public decimal AnnualAmount =>
            IsAnnual ? Amount : Amount * 12m;
    }
}