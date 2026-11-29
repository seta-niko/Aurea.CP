using System;
using System.Collections.Generic;

namespace lifeplanner
{
    public static class PaymentMethodManager
    {
        // アプリケーション全体で共有する支払方法マスタ
        public static List<PaymentMethodData> PaymentMethods
        { get; } = new();

        // 支払方法マスタの変更通知
        public static event EventHandler? PaymentMethodsChanged;

        // 支払方法の使用状況を確認するための処理
        public static Func<Guid, bool>? PaymentMethodUsageChecker
        {
            get;
            set;
        }

        // 指定された支払方法が使用中か確認する
        public static bool IsPaymentMethodInUse(Guid id)
        {
            return PaymentMethodUsageChecker?.Invoke(id) ?? true;
        }

        // 支払方法マスタの変更を通知する
        public static void NotifyChanged()
        {
            PaymentMethodsChanged?.Invoke(null, EventArgs.Empty);
        }
    }
}