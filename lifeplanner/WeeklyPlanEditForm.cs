using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace lifeplanner
{
    public partial class WeeklyPlanEditForm : Form
    {
        // 入力された金額を外部に渡す
        public decimal StartBalance => nudStartBalance.Value;
        public decimal WeeklyTarget => nudWeeklyTarget.Value;

        public WeeklyPlanEditForm()
        {
            InitializeComponent();

            // 実行時のみ共通デザインを適用
            if (LicenseManager.UsageMode !=
                LicenseUsageMode.Designtime)
            {
                InitializeDialogAppearance();
            }

            // 金額変更時に週間予算を再計算
            nudStartBalance.ValueChanged +=
                (sender, e) => UpdateBudget();

            nudWeeklyTarget.ValueChanged +=
                (sender, e) => UpdateBudget();

            UpdateBudget();
        }

        public WeeklyPlanEditForm(
            decimal startBalance,
            decimal weeklyTarget) : this()
        {
            nudStartBalance.Value = startBalance;
            nudWeeklyTarget.Value = weeklyTarget;

            UpdateBudget();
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

                ClientSize = new Size(440, 420);

                AppTheme.AddDialogHeader(
                    this,
                    "週次計画の編集",
                    "WEEKLY PLAN EDIT");

                // 週初残高
                AppTheme.ApplyDialogLabelStyle(
                    blStartBalance);

                blStartBalance.Location =
                    new Point(24, 104);

                AppTheme.ApplyNumericInputStyle(
                    nudStartBalance);

                nudStartBalance.Location =
                    new Point(24, 130);

                nudStartBalance.Width = 392;

                // 週次目標残高
                AppTheme.ApplyDialogLabelStyle(
                    lblWeeklyTarget);

                lblWeeklyTarget.Location =
                    new Point(24, 184);

                AppTheme.ApplyNumericInputStyle(
                    nudWeeklyTarget);

                nudWeeklyTarget.Location =
                    new Point(24, 210);

                nudWeeklyTarget.Width = 392;

                // 週間予算カード
                Panel budgetPanel = new Panel
                {
                    BackColor = AppTheme.PanelColor,
                    Location = new Point(24, 264),
                    Size = new Size(392, 76)
                };

                budgetPanel.Controls.Add(lblBudgetTitle);
                budgetPanel.Controls.Add(lblBudgetValue);

                Controls.Add(budgetPanel);

                AppTheme.ApplyDialogLabelStyle(
                    lblBudgetTitle);

                lblBudgetTitle.Location =
                    new Point(12, 8);

                lblBudgetValue.AutoSize = false;

                lblBudgetValue.Font = new Font(
                    AppTheme.NumericFontName,
                    22F,
                    FontStyle.Regular);

                lblBudgetValue.Location =
                    new Point(12, 28);

                lblBudgetValue.Size =
                    new Size(368, 42);

                lblBudgetValue.TextAlign =
                    ContentAlignment.MiddleRight;

                // キャンセルボタン
                AppTheme.ApplyCancelButtonStyle(
                    btnCancel);

                btnCancel.Location =
                    new Point(160, 352);

                btnCancel.Size =
                    new Size(120, AppTheme.ButtonHeight);

                // 確定ボタン
                AppTheme.ApplyButtonStyle(btnOK);

                btnOK.Text = "確定";

                btnOK.Location =
                    new Point(292, 352);

                btnOK.Size =
                    new Size(124, AppTheme.ButtonHeight);
            }
            finally
            {
                ResumeLayout(true);
            }
        }

        // ========================================
        // 週間予算の計算
        // ========================================

        private void UpdateBudget()
        {
            decimal budget =
                nudStartBalance.Value -
                nudWeeklyTarget.Value;

            lblBudgetValue.Text = $"¥{budget:N0}";

            lblBudgetValue.ForeColor =
                budget < 0
                    ? AppTheme.ExpenseColor
                    : AppTheme.AccentColor;
        }
    }
}