using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace lifeplanner
{
    public partial class AmountEditForm : Form
    {
        public AmountEditForm()
        {
            InitializeComponent();

            // 実行時のみ共通デザインを適用
            if (LicenseManager.UsageMode !=
                LicenseUsageMode.Designtime)
            {
                InitializeDialogAppearance();
            }
        }

        public AmountEditForm(
            string title,
            decimal currentAmount)
            : this()
        {
            Text = title + "の編集";

            lblMessage.Text =
                title + "を入力してください";

            nudAmount.Value = currentAmount;

            // 編集対象に応じたタイトルを表示
            AppTheme.AddDialogHeader(
                this,
                title + "の編集",
                "AMOUNT EDIT");
        }

        // 入力された金額を外部に渡す
        public decimal Amount
        {
            get { return nudAmount.Value; }
        }

        // ========================================
        // ダイアログのデザイン
        // ========================================

        private void InitializeDialogAppearance()
        {
            SuspendLayout();

            try
            {
                AppTheme.ApplyDialogStyle(this);

                ClientSize = new Size(440, 270);

                // 入力項目ラベル
                AppTheme.ApplyDialogLabelStyle(
                    lblMessage);

                lblMessage.Location =
                    new Point(24, 104);

                // 金額入力欄
                AppTheme.ApplyNumericInputStyle(
                    nudAmount);

                nudAmount.Location =
                    new Point(24, 134);

                nudAmount.Width = 392;

                // キャンセルボタン
                AppTheme.ApplyCancelButtonStyle(
                    btnCancel);

                btnCancel.Location =
                    new Point(160, 202);

                btnCancel.Size =
                    new Size(
                        120,
                        AppTheme.ButtonHeight);

                // 確定ボタン
                AppTheme.ApplyButtonStyle(btnOK);

                btnOK.Text = "確定";

                btnOK.Location =
                    new Point(292, 202);

                btnOK.Size =
                    new Size(
                        124,
                        AppTheme.ButtonHeight);
            }
            finally
            {
                ResumeLayout(true);
            }
        }
    }
}