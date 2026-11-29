namespace lifeplanner
{
    public class PaymentMethodData
    {
        // 支払方法の識別用ID
        public Guid Id { get; set; } = Guid.NewGuid();

        // 支払方法名
        public string Name { get; set; } = "";

        // 有効・無効
        public bool IsActive { get; set; } = true;
    }
}