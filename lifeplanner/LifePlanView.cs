using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace lifeplanner
{
    public partial class LifePlanView : UserControl
    {
        // 金額の保持
        private decimal currentBalance = 0;
        private decimal targetBalance = 0;

        // 生活計画期間
        private DateTime? planStartDate = null;
        private DateTime? planEndDate = null;

        // 週間区切りの設定
        private bool useWeekday = false;
        private DayOfWeek weekStartDay = DayOfWeek.Monday;

        // 週間計画データの保持
        private readonly List<WeeklyPlan> weeklyPlans = new();


        // 支払済金額の保持（二重減算防止）
        private readonly Dictionary<DataGridViewRow, decimal>
            paidAmounts = new();

        // イベントの重複処理防止
        private bool isUpdating = false;

        // 収支明細の復元処理中かどうか
        private bool isRestoring = false;

        public LifePlanView()
        {
            InitializeComponent();
            InitializeLifePlanTheme();
            InitializeWeeklyTheme();
            InitializePaymentsTheme();

            btnEditPlanPeriod.Click += EditPlanPeriod;

            UpdatePlanPeriod();

            // ツールチップの設定
            toolTipDashboard.SetToolTip(
                btneditbalance, "現在残高を編集");

            toolTipDashboard.SetToolTip(
                btnEditTarget, "目標残高を編集");

            // ボタンのクリック処理
            btneditbalance.Click += EditBalance;
            btnEditTarget.Click += EditTarget;

            // 支払い予定表の変更検知
            dgvPayments.CellValueChanged +=
                PaymentCellValueChanged;

            // 支払予定表の入力値チェック
            dgvPayments.CellValidating += PaymentCellValidating;

            // 支払金額の3桁区切り
            dgvPayments.CellEndEdit += PaymentCellEndEdit;

            dgvPayments.RowsRemoved +=
                (sender, e) => UpdateDashboard();

            // 支払済の行の削除防止
            dgvPayments.UserDeletingRow +=
                PaymentRowDeleting;

            // チェックボックスの即時反映
            dgvPayments.CurrentCellDirtyStateChanged +=
                (sender, e) =>
                {
                    if (dgvPayments.IsCurrentCellDirty &&
                        dgvPayments.CurrentCell
                        is DataGridViewCheckBoxCell)
                    {
                        dgvPayments.CommitEdit(
                            DataGridViewDataErrorContexts.Commit);
                    }
                };
            // 週次目標残高のツールチップ
            toolTipDashboard.SetToolTip(
                btnEditWeeklyTarget, "週次計画を編集");

            // 週次目標残高の編集
            btnEditWeeklyTarget.Click += EditWeeklyTarget;

            // 週の切り替え時に表示を更新
            tabWeekly.SelectedIndexChanged +=
                (sender, e) =>
                {
                    UpdateWeeklyTarget();
                    UpdateWeeklyBalance();
                };

            dgvWeek1.CellValueChanged += (sender, e) =>
            {
                if (e.RowIndex >= 0 &&
    e.ColumnIndex == dgvWeek1.Columns["colAmount"]?.Index)
                {
                    UpdateWeeklyBalance();
                }
            };

            dgvWeek1.RowsRemoved +=
                (sender, e) => UpdateWeeklyBalance();
            dgvWeek1.CellValidating += WeeklyCellValidating;
            dgvWeek1.CellEndEdit += WeeklyCellEndEdit;

            UpdateWeeklyTarget();

            UpdateDashboard();
            // 保存済みの生活計画データを読み込む
            LoadLifePlan();
        }

        // メイン口座管理：ヘッダーとダッシュボードの共通テーマ
        private void InitializeLifePlanTheme()
        {
            SuspendLayout();
            tlpLifePlan.SuspendLayout();
            try
            {
                BackColor = AppTheme.BackgroundColor;
                ForeColor = AppTheme.TextColor;
                tlpLifePlan.BackColor = AppTheme.BackgroundColor;
                tlpLifePlan.CellBorderStyle = TableLayoutPanelCellBorderStyle.None;
                tlpLifePlan.Padding = new Padding(AppTheme.PagePadding);
                tlpLifePlan.RowStyles[0].Height = 96;
                tlpLifePlan.RowStyles[1].Height = 140;
                panelPlanHeader.BackColor = AppTheme.BackgroundColor;
                lbTitle.Text = "メイン口座管理";
                lbTitle.Font = new Font(AppTheme.TitleFontName, AppTheme.TitleFontSize, FontStyle.Bold);
                lbTitle.ForeColor = AppTheme.TextColor;
                lbTitle.Location = new Point(6, 4);
                var subtitle = new Label
                {
                    Text = "PRIMARY ACCOUNT MANAGEMENT",
                    AutoSize = true,
                    Location = new Point(8, 49),
                    ForeColor = AppTheme.AccentColor,
                    Font = new Font(AppTheme.EnglishFontName, AppTheme.SubtitleFontSize)
                };
                panelPlanHeader.Controls.Add(subtitle);
                panelPlanHeader.Controls.Add(new Panel { Dock = DockStyle.Bottom, Height = AppTheme.BorderWidth, BackColor = AppTheme.AccentColor });
                AppTheme.ApplyButtonStyle(btnEditPlanPeriod);
                btnEditPlanPeriod.Size = new Size(112, AppTheme.ButtonHeight);
                lblPlanPeriod.Font = new Font(AppTheme.MainFontName, 11F);
                lblPlanPeriod.ForeColor = AppTheme.AccentColor;
                lblPlanPeriod.Size = new Size(280, 30);
                void LayoutHeader()
                {
                    btnEditPlanPeriod.Location = new Point(panelPlanHeader.ClientSize.Width - 6 - btnEditPlanPeriod.Width, 38);
                    lblPlanPeriod.Location = new Point(panelPlanHeader.ClientSize.Width - 6 - lblPlanPeriod.Width, 2);
                }
                panelPlanHeader.SizeChanged += (s, e) => LayoutHeader();
                LayoutHeader();

                panelDashboard.Margin = new Padding(0, 16, 0, 8);
                panelDashboard.BackColor = AppTheme.BackgroundColor;
                tlpDashboard.BackColor = AppTheme.BackgroundColor;
                tlpDashboard.CellBorderStyle = TableLayoutPanelCellBorderStyle.None;
                tlpDashboard.RowStyles[0].Height = 48;
                Label[] titles = { lblBalanceTitle, lblPaymentTitle, lblAvailableTitle, lblTargetTitle };
                Label[] values = { lblBalanceValue, lblPaymentValue, lblAvailableValue, lblTargetValue };
                string[] english = { "CURRENT BALANCE", "REMAINING PAYMENTS", "AVAILABLE FUNDS", "TARGET BALANCE" };
                // 既存のラベル・編集ボタンを保持し、カード内へ再配置する。
                tlpDashboard.SuspendLayout();
                tlpDashboard.Controls.Clear();
                tlpDashboard.RowCount = 1;
                tlpDashboard.RowStyles.Clear();
                tlpDashboard.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
                for (int i = 0; i < 4; i++)
                {
                    var card = new Panel
                    {
                        Dock = DockStyle.Fill,
                        BackColor = AppTheme.PanelColor,
                        Margin = new Padding(0, 0, i == 3 ? 0 : AppTheme.PanelSpacing, 0)
                    };
                    Label title = titles[i];
                    title.Dock = DockStyle.None;
                    title.AutoSize = true;
                    title.Location = new Point(12, 8);
                    title.BackColor = AppTheme.PanelColor;
                    title.ForeColor = AppTheme.TextColor;
                    title.Font = new Font(AppTheme.MainFontName, AppTheme.CardTitleFontSize, FontStyle.Bold);
                    card.Controls.Add(title);
                    card.Controls.Add(new Label
                    {
                        Text = english[i],
                        AutoSize = true,
                        Location = new Point(12, 33),
                        ForeColor = AppTheme.SubTextColor,
                        Font = new Font(AppTheme.EnglishFontName, AppTheme.SubtitleFontSize)
                    });
                    Label value = values[i];
                    value.Dock = DockStyle.Fill;
                    value.BackColor = AppTheme.PanelColor;
                    value.ForeColor = AppTheme.TextColor;
                    value.Font = new Font(AppTheme.NumericFontName, AppTheme.AmountFontSize);
                    value.TextAlign = ContentAlignment.MiddleLeft;
                    value.Padding = new Padding(12, 0, 0, 0);
                    Control amountArea = i == 0 ? panelBalance : i == 3 ? panelTarget : value;
                    amountArea.Dock = DockStyle.None;
                    amountArea.BackColor = AppTheme.PanelColor;
                    card.Controls.Add(amountArea);
                    void LayoutAmount()
                    {
                        amountArea.SetBounds(0, 51, card.ClientSize.Width, Math.Max(0, card.ClientSize.Height - 51));
                    }
                    card.SizeChanged += (s, e) => LayoutAmount();
                    LayoutAmount();
                    tlpDashboard.Controls.Add(card, i, 0);
                }
                tlpDashboard.ResumeLayout(true);
                foreach (var button in new[] { btneditbalance, btnEditTarget })
                {
                    button.UseVisualStyleBackColor = false;
                    button.BackColor = AppTheme.PanelColor;
                    button.ForeColor = AppTheme.AccentColor;
                    button.FlatAppearance.MouseOverBackColor = AppTheme.HoverColor;
                    button.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
                    var host = button.Parent!;
                    void LayoutEdit()
                    {
                        button.Location = new Point(host.ClientSize.Width - button.Width - 4, host.ClientSize.Height - button.Height - 4);
                    }
                    host.SizeChanged += (s, e) => LayoutEdit();
                    LayoutEdit();
                    button.BringToFront();
                }
            }
            finally
            {
                tlpLifePlan.ResumeLayout(true);
                ResumeLayout(true);
            }
        }

        // 週間計画の共通テーマと独立した見出し
        private void InitializeWeeklyTheme()
        {
            panelWeekly.SuspendLayout();
            panelWeekly.BackColor = AppTheme.BackgroundColor;
            panelWeekly.Margin = new Padding(0, 0, 0, AppTheme.ControlSpacing);
            var header = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = AppTheme.BackgroundColor };
            header.Controls.Add(new Label
            {
                Text = "週間計画",
                AutoSize = true,
                Location = new Point(4, 0),
                Font = new Font(AppTheme.MainFontName, AppTheme.SectionFontSize, FontStyle.Bold),
                ForeColor = AppTheme.TextColor
            });
            header.Controls.Add(new Label
            {
                Text = "WEEKLY PLAN",
                AutoSize = true,
                Location = new Point(4, 27),
                Font = new Font(AppTheme.EnglishFontName, AppTheme.SubtitleFontSize),
                ForeColor = AppTheme.SubTextColor
            });
            panelWeeklyTarget.BackColor = AppTheme.BackgroundColor;
            panelWeeklyTarget.Size = new Size(340, 40);
            panelWeeklyTarget.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblWeeklyTargetTitle.SetBounds(0, 0, 110, 40);
            lblWeeklyTargetTitle.Font = new Font(AppTheme.MainFontName, AppTheme.NormalFontSize);
            lblWeeklyTargetTitle.ForeColor = AppTheme.TextColor;
            lblWeeklyTargetValue.SetBounds(110, 0, 194, 40);
            lblWeeklyTargetValue.Font = new Font(AppTheme.NumericFontName, 14F);
            lblWeeklyTargetValue.ForeColor = AppTheme.AccentColor;
            btnEditWeeklyTarget.SetBounds(308, 6, 28, 28);
            btnEditWeeklyTarget.UseVisualStyleBackColor = false;
            btnEditWeeklyTarget.BackColor = AppTheme.BackgroundColor;
            btnEditWeeklyTarget.ForeColor = AppTheme.AccentColor;
            btnEditWeeklyTarget.FlatAppearance.BorderSize = 0;
            btnEditWeeklyTarget.FlatAppearance.MouseOverBackColor = AppTheme.HoverColor;
            header.Controls.Add(panelWeeklyTarget);
            void LayoutTarget() => panelWeeklyTarget.Location = new Point(Math.Max(0, header.ClientSize.Width - panelWeeklyTarget.Width), 0);
            header.SizeChanged += (s, e) => LayoutTarget();
            panelWeekly.Controls.Add(header);
            panelWeekly.Controls.SetChildIndex(tabWeekly, 0);
            panelWeekly.Controls.SetChildIndex(header, 1);
            LayoutTarget();
            tabWeekly.Font = new Font(AppTheme.MainFontName, AppTheme.NormalFontSize);
            tabWeekly.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabWeekly.Padding = new Point(10, 6);
            tabWeekly.SelectedIndexChanged += (s, e) => tabWeekly.Invalidate();
            foreach (TabPage page in tabWeekly.TabPages)
            {
                page.UseVisualStyleBackColor = false;
                page.BackColor = AppTheme.BackgroundColor;
            }
            ApplyWeeklyGridTheme(dgvWeek1);
            panelWeekly.ResumeLayout(true);
        }

        // 支払予定の共通テーマと独立した見出し
        private void InitializePaymentsTheme()
        {
            tlpLifePlan.SuspendLayout();
            try
            {
                var section = new Panel
                {
                    Dock = DockStyle.Fill,
                    Margin = new Padding(0),
                    BackColor = AppTheme.BackgroundColor
                };
                var header = new Panel
                {
                    Dock = DockStyle.Top,
                    Height = 52,
                    BackColor = AppTheme.BackgroundColor
                };
                header.Controls.Add(new Label
                {
                    Text = "支払予定",
                    AutoSize = true,
                    Location = new Point(4, 0),
                    Font = new Font(AppTheme.MainFontName, AppTheme.SectionFontSize, FontStyle.Bold),
                    ForeColor = AppTheme.TextColor
                });
                header.Controls.Add(new Label
                {
                    Text = "SCHEDULED PAYMENTS",
                    AutoSize = true,
                    Location = new Point(4, 27),
                    Font = new Font(AppTheme.EnglishFontName, AppTheme.SubtitleFontSize),
                    ForeColor = AppTheme.SubTextColor
                });

                dgvPayments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
                AppTheme.ApplyGridStyle(dgvPayments);
                dgvPayments.AllowUserToDeleteRows = true;
                dgvPayments.RowHeadersVisible = true;
                dgvPayments.RowHeadersWidth = 24;
                dgvPayments.SelectionMode = DataGridViewSelectionMode.RowHeaderSelect;
                dgvPayments.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
                dgvPayments.RowHeadersDefaultCellStyle.BackColor = AppTheme.PanelColor;
                dgvPayments.RowHeadersDefaultCellStyle.ForeColor = AppTheme.SubTextColor;
                dgvPayments.RowHeadersDefaultCellStyle.SelectionBackColor = AppTheme.SelectionColor;
                dgvPayments.RowHeadersDefaultCellStyle.SelectionForeColor = AppTheme.TextColor;
                dgvPayments.Columns["colPaymentDate"]!.FillWeight = 15F;
                dgvPayments.Columns["colPaymentName"]!.FillWeight = 40F;
                dgvPayments.Columns["colPaymentAmount"]!.FillWeight = 17.5F;
                dgvPayments.Columns["colPaymentActual"]!.FillWeight = 17.5F;
                dgvPayments.Columns["colPaymentStatus"]!.FillWeight = 10F;
                dgvPayments.Columns["colPaymentAmount"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvPayments.Columns["colPaymentActual"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvPayments.CellFormatting += (sender, e) =>
                {
                    if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.CellStyle == null) return;
                    var row = dgvPayments.Rows[e.RowIndex];
                    bool paid = row.Cells["colPaymentStatus"].Value is bool status && status;
                    Color color = paid ? AppTheme.SubTextColor :
                        dgvPayments.Columns[e.ColumnIndex].Name == "colPaymentActual"
                            ? AppTheme.ExpenseColor : AppTheme.TextColor;
                    e.CellStyle.ForeColor = color;
                    e.CellStyle.SelectionForeColor = color;
                };

                tlpLifePlan.Controls.Remove(dgvPayments);
                dgvPayments.Margin = new Padding(0);
                dgvPayments.Dock = DockStyle.Fill;
                section.Controls.Add(dgvPayments);
                section.Controls.Add(header);
                tlpLifePlan.Controls.Add(section, 0, 3);
                panelWeekly.Margin = new Padding(0, 0, 0, AppTheme.PanelSpacing);
                // 両方の明細領域を確保するため、配分を調整する。
                tlpLifePlan.RowStyles[2].Height = 55F;
                tlpLifePlan.RowStyles[3].Height = 45F;
            }
            finally
            {
                tlpLifePlan.ResumeLayout(true);
            }
        }

        private void ApplyWeeklyGridTheme(DataGridView grid)
        {
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            AppTheme.ApplyGridStyle(grid);
            grid.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.RowHeadersDefaultCellStyle.BackColor = AppTheme.PanelColor;
            grid.RowHeadersDefaultCellStyle.ForeColor = AppTheme.SubTextColor;
            grid.RowHeadersDefaultCellStyle.SelectionBackColor = AppTheme.SelectionColor;
            grid.RowHeadersDefaultCellStyle.SelectionForeColor = AppTheme.TextColor;
            grid.Columns["colDate"]!.FillWeight = 15;
            grid.Columns["colDescription"]!.FillWeight = 45;
            grid.Columns["colAmount"]!.FillWeight = 20;
            grid.Columns["colBalance"]!.FillWeight = 20;
            grid.Columns["colBalance"]!.DefaultCellStyle.BackColor = AppTheme.PanelColor;
            grid.CellFormatting += (sender, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
                string name = grid.Columns[e.ColumnIndex].Name;
                if (name != "colAmount" && name != "colBalance") return;
                Color color = AppTheme.TextColor;
                if (decimal.TryParse(Convert.ToString(e.Value), out decimal amount))
                {
                    if (amount < 0) color = AppTheme.ExpenseColor;
                    else if (amount > 0 && name == "colAmount") color = AppTheme.IncomeColor;
                }
                e.CellStyle.ForeColor = color;
                e.CellStyle.SelectionForeColor = color;
            };
        }

        // 現在残高の編集
        private void EditBalance(object? sender, EventArgs e)
        {
            using var form = new AmountEditForm(
                "現在残高", currentBalance);

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                currentBalance = form.Amount;
                UpdateDashboard();
            }
        }

        // 目標残高の編集
        private void EditTarget(object? sender, EventArgs e)
        {
            using var form = new AmountEditForm(
                "目標残高", targetBalance);

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                targetBalance = form.Amount;
                UpdateDashboard();
            }
        }

        // 週次目標残高の編集
        private void EditWeeklyTarget(object? sender, EventArgs e)
        {
            // 選択中の週間計画データを取得
            if (tabWeekly.SelectedTab?.Tag is not WeeklyPlan week)
                return;

            // 週初残高が未設定の場合は現在残高を使用
            decimal startBalance =
                week.StartBalance ?? currentBalance;

            decimal target = week.TargetBalance;

            // 週次計画編集画面を表示
            using var form =
                new WeeklyPlanEditForm(startBalance, target);

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                // 週間計画データに保存
                week.StartBalance = form.StartBalance;
                week.TargetBalance = form.WeeklyTarget;

                // 画面表示を更新
                UpdateWeeklyTarget();
                UpdateWeeklyBalance();
            }
        }
        private void EditPlanPeriod(object? sender, EventArgs e)
        {
            // 未設定の場合の初期値
            DateTime startDate =
                planStartDate ?? DateTime.Today;

            DateTime endDate =
                planEndDate ?? startDate.AddMonths(1).AddDays(-1);

            // 期間設定画面を表示
            using var form = new PlanPeriodEditForm(
                startDate,
                endDate,
                useWeekday,
                weekStartDay);

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                // 次期計画の作成が要求された場合
                if (form.CreateNextPeriodRequested)
                {
                    CreateNextPeriod();
                    return;
                }

                // 設定内容に変更があるか確認
                bool periodChanged =
                    planStartDate != form.StartDate ||
                    planEndDate != form.EndDate ||
                    useWeekday != form.UseWeekday ||
                    (form.UseWeekday &&
                     weekStartDay != form.WeekStartDay);

                // 既存の週間計画に入力済みデータがあるか確認
                bool hasExistingData = false;

                foreach (WeeklyPlan week in weeklyPlans)
                {
                    if (week.Transactions.Count > 0 ||
                        week.TargetBalance != 0 ||
                        week.StartBalance.HasValue)
                    {
                        hasExistingData = true;
                        break;
                    }
                }

                // データ消失防止の確認
                if (periodChanged && hasExistingData)
                {
                    DialogResult result = MessageBox.Show(
                        "既存の週間計画データがあります。\n\n" +
                        "期間や週間区切りを変更すると、\n" +
                        "入力済みのデータが失われる可能性があります。\n\n" +
                        "変更を続行しますか？",
                        "生活計画期間の変更確認",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning,
                        MessageBoxDefaultButton.Button2);

                    if (result != DialogResult.Yes)
                        return;
                }

                // 変更前の期間設定を退避
                DateTime? oldStartDate = planStartDate;
                DateTime? oldEndDate = planEndDate;
                bool oldUseWeekday = useWeekday;
                DayOfWeek oldWeekStartDay = weekStartDay;

                // 新しい期間設定を保持
                planStartDate = form.StartDate;
                planEndDate = form.EndDate;
                useWeekday = form.UseWeekday;
                weekStartDay = form.WeekStartDay;

                // 週間計画の生成
                if (!GenerateWeeklyPlans())
                {
                    // 生成に失敗した場合は設定を戻す
                    planStartDate = oldStartDate;
                    planEndDate = oldEndDate;
                    useWeekday = oldUseWeekday;
                    weekStartDay = oldWeekStartDay;

                    return;
                }

                // 期間表示を更新
                UpdatePlanPeriod();

                // 週間タブを生成
                GenerateWeeklyTabs();

            }
        }

        // 計画期間変更時の支払予定日を確認する
        private bool ValidatePaymentDatesForPeriodChange(
            DateTime newStartDate,
            DateTime newEndDate)
        {
            foreach (DataGridViewRow row in dgvPayments.Rows)
            {
                // 新規入力用の空行は除外
                if (row.IsNewRow)
                    continue;

                string? text = Convert.ToString(
                    row.Cells["colPaymentDate"].Value);

                // 日付が空欄の場合は変更を許可
                if (string.IsNullOrWhiteSpace(text))
                    continue;

                // 変更前の計画期間を基準に日付を取得
                if (!TryParsePaymentDate(
                    text,
                    out DateTime paymentDate))
                {
                    MessageBox.Show(
                        $"無効な支払予定日があります：{text}\n\n" +
                        "支払予定日を確認してください。\n" +
                        "データ保護のため期間変更を中止します。",
                        "データ保護",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return false;
                }

                // 変更後の計画期間に含まれるか確認
                if (paymentDate.Date < newStartDate.Date ||
                    paymentDate.Date > newEndDate.Date)
                {
                    MessageBox.Show(
                        "変更後の計画期間に含まれない支払予定があります。\n\n" +
                        $"支払予定日：{paymentDate:yyyy/MM/dd}\n" +
                        $"変更後の期間：\n" +
                        $"{newStartDate:yyyy/MM/dd} ～ " +
                        $"{newEndDate:yyyy/MM/dd}\n\n" +
                        "データ保護のため期間変更を中止します。",
                        "データ保護",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return false;
                }
            }

            return true;
        }

        // 次期計画を作成する
        private void CreateNextPeriod()
        {
            // 現在の計画期間を確認
            if (!planStartDate.HasValue ||
                !planEndDate.HasValue)
            {
                MessageBox.Show(
                    "現在の計画期間が設定されていません。",
                    "確認",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // 次期計画の期間を計算
            DateTime nextStartDate =
                planEndDate.Value.Date.AddDays(1);

            DateTime nextEndDate =
                nextStartDate.AddMonths(1).AddDays(-1);

            // 現在の計画を履歴として保存
            try
            {
                LifePlanData currentData = CreateSaveData();

                LifePlanStorage.SaveHistory(currentData);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "履歴の保存に失敗したため、次期計画の作成を中止しました。\n\n" +
                    ex.Message,
                    "履歴保存エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            // 次期計画のデータを作成
            LifePlanData nextData = new LifePlanData
            {
                // 現在残高は引き継ぐ
                CurrentBalance = currentBalance,

                // 目標残高は初期化
                TargetBalance = 0,

                // 次期計画期間
                PlanStartDate = nextStartDate,
                PlanEndDate = nextEndDate,

                // 週間区切り設定は引き継ぐ
                UseWeekday = useWeekday,
                WeekStartDay = weekStartDay,

                // 週間計画と支払予定は初期化
                WeeklyPlans = new List<WeeklyPlan>(),
                Payments = new List<PaymentData>()
            };

            // 次期計画を保存
            try
            {
                LifePlanStorage.Save(nextData);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "次期計画の保存に失敗しました。\n\n" +
                    "画面の切り替えは行っていません。\n\n" +
                    ex.Message,
                    "保存エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            // 次期計画を画面へ反映
            currentBalance = nextData.CurrentBalance;
            targetBalance = nextData.TargetBalance;

            planStartDate = nextData.PlanStartDate;
            planEndDate = nextData.PlanEndDate;

            useWeekday = nextData.UseWeekday;
            weekStartDay = nextData.WeekStartDay;

            // 古い週間計画をクリア
            weeklyPlans.Clear();

            // 新しい週間計画を生成
            if (!GenerateWeeklyPlans())
            {
                MessageBox.Show(
                    "次期計画の週間データを生成できませんでした。",
                    "生成エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            // 支払予定をクリア
            isUpdating = true;

            try
            {
                dgvPayments.Rows.Clear();
                paidAmounts.Clear();
            }
            finally
            {
                isUpdating = false;
            }

            // 期間表示を更新
            UpdatePlanPeriod();

            // 週間タブを生成
            GenerateWeeklyTabs();

            // ダッシュボードを更新
            UpdateDashboard();

            // 完了メッセージ
            MessageBox.Show(
                "次期計画を作成しました。\n\n" +
                $"計画期間：{nextStartDate:yyyy/MM/dd} ～ {nextEndDate:yyyy/MM/dd}\n\n" +
                "前期の計画は履歴として保存されています。",
                "次期計画作成完了",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void UpdatePlanPeriod()
        {
            if (planStartDate.HasValue && planEndDate.HasValue)
            {
                lblPlanPeriod.Text =
                    $"{planStartDate.Value:yyyy/MM/dd} ～ " +
                    $"{planEndDate.Value:yyyy/MM/dd}";
            }
            else
            {
                lblPlanPeriod.Text = "計画期間未設定";
            }
        }

        private bool GenerateWeeklyPlans()
        {
            // 計画期間が未設定の場合は処理しない
            if (!planStartDate.HasValue ||
                !planEndDate.HasValue)
                return false;

            DateTime start = planStartDate.Value.Date;
            DateTime end = planEndDate.Value.Date;

            // 不正な期間は処理しない
            if (end < start)
                return false;

            // 既存の週間計画データを退避
            List<WeeklyPlan> oldPlans = new(weeklyPlans);

            // 新しい週間計画の一時保存先
            List<WeeklyPlan> newPlans = new();

            DateTime weekStart = start;
            int weekNumber = 1;

            // 新しい週間計画を生成
            while (weekStart <= end)
            {
                DateTime weekEnd;

                if (useWeekday)
                {
                    // 指定曜日を基準とする場合
                    int daysUntilNextWeek =
                        ((int)weekStartDay
                        - (int)weekStart.DayOfWeek + 7) % 7;

                    if (daysUntilNextWeek == 0)
                        daysUntilNextWeek = 7;

                    weekEnd = weekStart.AddDays(
                        daysUntilNextWeek - 1);
                }
                else
                {
                    // 計画開始日を基準とする場合
                    weekEnd = weekStart.AddDays(6);
                }

                // 計画終了日を超えないようにする
                if (weekEnd > end)
                    weekEnd = end;

                // 同じ期間の既存データを検索
                WeeklyPlan? existingPlan = oldPlans.Find(
                    plan =>
                        plan.StartDate.Date == weekStart &&
                        plan.EndDate.Date == weekEnd);

                // 新しい週間計画を作成
                WeeklyPlan newPlan = new WeeklyPlan
                {
                    WeekNumber = weekNumber,
                    StartDate = weekStart,
                    EndDate = weekEnd,
                    StartBalance = existingPlan?.StartBalance,
                    TargetBalance = existingPlan?.TargetBalance ?? 0
                };

                newPlans.Add(newPlan);

                // 次の週へ進む
                weekStart = weekEnd.AddDays(1);
                weekNumber++;
            }

            // 既存の収支明細を新しい週間計画へ移動
            foreach (WeeklyPlan oldPlan in oldPlans)
            {
                foreach (WeeklyTransaction transaction
                         in oldPlan.Transactions)
                {
                    WeeklyPlan? destination;

                    if (transaction.Date.HasValue)
                    {
                        // 日付を基準に移動先を検索
                        DateTime date = transaction.Date.Value.Date;

                        destination = newPlans.Find(
                            plan =>
                                date >= plan.StartDate &&
                                date <= plan.EndDate);
                    }
                    else
                    {
                        // 日付未入力の場合は同じ期間の週を検索
                        destination = newPlans.Find(
                            plan =>
                                plan.StartDate == oldPlan.StartDate &&
                                plan.EndDate == oldPlan.EndDate);
                    }

                    // 移動先が存在しない場合は処理を中止
                    if (destination == null)
                    {
                        MessageBox.Show(
                            "移動先を特定できない収支明細があります。\n\n" +
                            "データ保護のため期間変更を中止します。\n" +
                            "明細の日付や計画期間を確認してください。",
                            "データ保護",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return false;
                    }

                    // 収支明細を引き継ぐ
                    destination.Transactions.Add(transaction);
                }
            }

            // すべての明細の移動に成功した場合のみ更新
            weeklyPlans.Clear();
            weeklyPlans.AddRange(newPlans);

            return true;
        }
        private void ShowWeeklyPlans()
        {
            string message = "";

            foreach (WeeklyPlan week in weeklyPlans)
            {
                message +=
                    $"第{week.WeekNumber}週：" +
                    $"{week.StartDate:yyyy/MM/dd} ～ " +
                    $"{week.EndDate:yyyy/MM/dd}\n";
            }

            MessageBox.Show(
                message,
                "週間分割結果",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void GenerateWeeklyTabs()
        {
            // 既存の週間タブを取り外す
            tabWeekly.TabPages.Clear();

            // 週間計画データをもとにタブを生成
            foreach (WeeklyPlan week in weeklyPlans)
            {
                TabPage page = new TabPage();

                // タブの名前
                page.Name = $"tabWeek{week.WeekNumber}";

                // タブの表示内容
                page.Text =
                    $"第{week.WeekNumber}週 " +
                    $"({week.StartDate:M/d}～{week.EndDate:M/d})";

                // 背景色
                page.UseVisualStyleBackColor = false;
                page.BackColor = AppTheme.BackgroundColor;

                // 週間計画データとの紐づけ
                page.Tag = week;

                // 収支表を生成
                DataGridView grid = CreateWeeklyGrid();

                // 内部データから収支明細を復元
                RestoreWeeklyTransactions(grid, week);

                // タブに収支表を配置
                page.Controls.Add(grid);

                // タブを追加
                tabWeekly.TabPages.Add(page);
            }

            // 復元完了後に表示と残高を更新
            UpdateWeeklyTarget();
            UpdateWeeklyBalance();
        }

        // 内部データから収支明細を復元
        private void RestoreWeeklyTransactions(
            DataGridView grid, WeeklyPlan week)
        {
            isRestoring = true;

            try
            {
                foreach (WeeklyTransaction transaction in week.Transactions)
                {
                    grid.Rows.Add(
                        transaction.Date?.ToString("M/d") ?? "",
                        transaction.Description,
                        transaction.Amount?.ToString("N0") ?? "",
                        ""
                    );
                }
            }
            finally
            {
                isRestoring = false;
            }
        }

        private DataGridView CreateWeeklyGrid()
        {
            DataGridView grid = new DataGridView();

            // 基本設定
            grid.Dock = DockStyle.Fill;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.FixedSingle;

            // 行の追加・削除を許可
            grid.AllowUserToAddRows = true;
            grid.AllowUserToDeleteRows = true;

            // 行・列の表示設定
            grid.RowHeadersVisible = true;
            grid.RowHeadersWidth = 24;
            grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            grid.SelectionMode =
                DataGridViewSelectionMode.RowHeaderSelect;

            grid.AllowUserToResizeRows = false;

            // 日付
            grid.Columns.Add("colDate", "日付");

            // 内容
            grid.Columns.Add("colDescription", "内容");

            // 収支
            grid.Columns.Add("colAmount", "収支");

            // 使用可能残高
            grid.Columns.Add("colBalance", "使用可能残高");

            // 使用可能残高列の設定
            if (grid.Columns["colBalance"] is DataGridViewColumn balanceColumn)
            {
                balanceColumn.ReadOnly = true;

                balanceColumn.DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;
            }

            // 収支金額列を右寄せ
            if (grid.Columns["colAmount"] is DataGridViewColumn amountColumn)
            {
                amountColumn.DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;
            }

            // 列の並べ替えを無効化
            foreach (DataGridViewColumn column in grid.Columns)
            {
                column.SortMode =
                    DataGridViewColumnSortMode.NotSortable;
            }

            // 入力内容の変更時にデータを更新
            grid.CellValueChanged += (sender, e) =>
            {
                // 復元処理中は処理しない
                if (isRestoring)
                    return;

                if (e.RowIndex < 0 || e.ColumnIndex < 0)
                    return;

                string columnName =
                    grid.Columns[e.ColumnIndex].Name;

                // 日付・内容・収支の変更を保存
                if (columnName == "colDate" ||
                    columnName == "colDescription" ||
                    columnName == "colAmount")
                {
                    SaveWeeklyTransactions(grid);
                }

                // 収支変更時に残高を再計算
                if (columnName == "colAmount")
                {
                    UpdateWeeklyBalance();
                }
            };

            // 行削除時にデータと残高を更新
            grid.RowsRemoved += (sender, e) =>
            {
                // 復元処理中は処理しない
                if (isRestoring)
                    return;
                SaveWeeklyTransactions(grid);
                UpdateWeeklyBalance();
            };
            // 入力値のチェック
            grid.CellValidating += WeeklyCellValidating;

            // 金額の3桁区切り
            grid.CellEndEdit += WeeklyCellEndEdit;

            ApplyWeeklyGridTheme(grid);
            return grid;
        }

        // 週間計画の期間を基準に日付を変換する
        // 週間計画の期間を基準に日付を変換する
        private bool TryParseWeeklyDate(
            string? text,
            WeeklyPlan week,
            out DateTime date)
        {
            return TryParsePeriodDate(
                text,
                week.StartDate,
                week.EndDate,
                out date);
        }

        // 指定された期間を基準に日付を変換する共通処理
        private bool TryParsePeriodDate(
            string? text,
            DateTime startDate,
            DateTime endDate,
            out DateTime date)
        {
            date = default;

            if (string.IsNullOrWhiteSpace(text))
                return false;

            text = text.Trim();

            // 年を省略した日付の場合
            string[] parts = text.Split('/');

            if (parts.Length == 2)
            {
                if (!int.TryParse(parts[0], out int month) ||
                    !int.TryParse(parts[1], out int day))
                {
                    return false;
                }

                // 期間の開始年から終了年まで確認
                for (int year = startDate.Year;
                     year <= endDate.Year;
                     year++)
                {
                    if (month < 1 || month > 12)
                        return false;

                    if (day < 1 ||
                        day > DateTime.DaysInMonth(year, month))
                    {
                        continue;
                    }

                    DateTime candidate =
                        new DateTime(year, month, day);

                    // 指定された期間の範囲内か確認
                    if (candidate >= startDate.Date &&
                        candidate <= endDate.Date)
                    {
                        date = candidate;
                        return true;
                    }
                }

                return false;
            }

            // 年を含む日付の場合
            if (DateTime.TryParseExact(
                text,
                new[] { "yyyy/M/d", "yyyy-M-d" },
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out DateTime parsedDate))
            {
                if (parsedDate.Date >= startDate.Date &&
                    parsedDate.Date <= endDate.Date)
                {
                    date = parsedDate.Date;
                    return true;
                }
            }

            return false;
        }

        // 生活計画の期間を基準に支払予定日を変換する
        private bool TryParsePaymentDate(
            string? text,
            out DateTime date)
        {
            date = default;

            // 生活計画期間が未設定の場合は変換しない
            if (!planStartDate.HasValue ||
                !planEndDate.HasValue)
            {
                return false;
            }

            // 共通の日付変換処理を使用
            return TryParsePeriodDate(
                text,
                planStartDate.Value,
                planEndDate.Value,
                out date);
        }

        // 週間収支データの保持
        private void SaveWeeklyTransactions(DataGridView grid)
        {
            // テーブルが所属する週間タブを取得
            if (grid.Parent is not TabPage page)
                return;

            // タブに紐づく週間計画を取得
            if (page.Tag is not WeeklyPlan week)
                return;

            // 既存の収支明細を初期化
            week.Transactions.Clear();

            foreach (DataGridViewRow row in grid.Rows)
            {
                // 新規入力用の空行を除外
                if (row.IsNewRow)
                    continue;

                // 収支金額を取得（未入力の場合はnull）
                decimal? amount = null;

                string? amountText =
                    Convert.ToString(row.Cells["colAmount"].Value);

                if (!string.IsNullOrWhiteSpace(amountText))
                {
                    if (decimal.TryParse(amountText, out decimal parsedAmount))
                    {
                        amount = parsedAmount;
                    }
                }

                // 週間計画の期間を基準に日付を取得
                DateTime? date = null;

                if (TryParseWeeklyDate(
                    Convert.ToString(row.Cells["colDate"].Value),
                    week,
                    out DateTime parsedDate))
                {
                    date = parsedDate.Date;
                }

                // 内容を取得
                string description =
                    Convert.ToString(
                        row.Cells["colDescription"].Value) ?? "";

                // すべて未入力の行は保存しない
                if (!date.HasValue &&
                    string.IsNullOrWhiteSpace(description) &&
                    !amount.HasValue)
                {
                    continue;
                }

                // 収支明細を保存
                week.Transactions.Add(new WeeklyTransaction
                {
                    Date = date,
                    Description = description,
                    Amount = amount
                });
            }
        }

        // 週次目標残高の表示更新
        private void UpdateWeeklyTarget()
        {
            if (tabWeekly.SelectedTab?.Tag is not WeeklyPlan week)
            {
                lblWeeklyTargetValue.Text = "¥0";
                return;
            }

            lblWeeklyTargetValue.Text =
                $"¥{week.TargetBalance:N0}";
        }

        private void UpdateWeeklyBalance()
        {
            TabPage? week = tabWeekly.SelectedTab;

            if (week == null)
                return;

            // 対象の週のDataGridViewを取得
            DataGridView? grid = null;

            foreach (Control control in week.Controls)
            {
                if (control is DataGridView dgv)
                {
                    grid = dgv;
                    break;
                }
            }

            if (grid == null)
                return;

            // 週間計画データを取得
            if (week.Tag is not WeeklyPlan plan)
                return;

            // 週初残高と週次目標残高を取得
            bool hasStartBalance = plan.StartBalance.HasValue;
            bool hasTarget = hasStartBalance;

            // 週間使用可能額を計算
            decimal remaining = plan.Budget ?? 0;

            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow)
                    continue;

                // 週次計画が未設定の場合
                if (!hasStartBalance || !hasTarget)
                {
                    row.Cells["colBalance"].Value = null;
                    continue;
                }

                // 収支を取得
                if (decimal.TryParse(
                    Convert.ToString(row.Cells["colAmount"].Value),
                    out decimal amount))
                {
                    remaining += amount;

                    row.Cells["colBalance"].Value =
                        remaining.ToString("N0");
                    row.Cells["colBalance"].Style.ForeColor =
    remaining < 0 ? AppTheme.ExpenseColor : AppTheme.TextColor;
                }
                else
                {
                    row.Cells["colBalance"].Value = null;
                }
            }
        }

        // 週間収支の入力値チェック
        private void WeeklyCellValidating(
            object? sender,
            DataGridViewCellValidatingEventArgs e)
        {
            if (sender is not DataGridView grid)
                return;

            string? text = Convert.ToString(e.FormattedValue);

            // 空欄は許可
            if (string.IsNullOrWhiteSpace(text))
                return;

            // 日付列の入力チェック
            if (e.ColumnIndex == grid.Columns["colDate"]?.Index)
            {
                // テーブルが所属する週間タブを取得
                if (grid.Parent is not TabPage page)
                    return;

                // タブに紐づく週間計画を取得
                if (page.Tag is not WeeklyPlan week)
                    return;

                // 日付形式と週間計画の範囲を確認
                if (!TryParseWeeklyDate(text, week, out _))
                {
                    e.Cancel = true;

                    MessageBox.Show(
                        "週間計画の期間内で有効な日付を入力してください。\n\n" +
                        $"入力可能期間：\n" +
                        $"{week.StartDate:yyyy/MM/dd} ～ " +
                        $"{week.EndDate:yyyy/MM/dd}",
                        "日付の入力確認",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }

                return;
            }

            // 収支金額列の入力チェック
            if (e.ColumnIndex != grid.Columns["colAmount"]?.Index)
                return;

            // 金額として正しいか確認
            if (!long.TryParse(
                text,
                System.Globalization.NumberStyles.Integer |
                System.Globalization.NumberStyles.AllowThousands,
                System.Globalization.CultureInfo.CurrentCulture,
                out _))
            {
                e.Cancel = true;

                MessageBox.Show(
                    "収支には整数の金額を入力してください。",
                    "入力確認",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void WeeklyCellEndEdit(
    object? sender,
    DataGridViewCellEventArgs e)
        {
            if (sender is not DataGridView grid)
                return;

            if (e.RowIndex < 0 ||
    e.ColumnIndex < 0 ||
    e.ColumnIndex != grid.Columns["colAmount"]?.Index)
            {
                return;
            }

            DataGridViewCell cell =
                grid.Rows[e.RowIndex].Cells[e.ColumnIndex];

            if (decimal.TryParse(
                Convert.ToString(cell.Value),
                out decimal amount))
            {
                cell.Value = amount.ToString("N0");
            }
        }

        // 保存済みの支払金額を表示用に変換する
        private string FormatPaymentAmount(decimal? amount)
        {
            // 未入力の場合は空欄
            if (!amount.HasValue)
                return "";

            // 有効な金額は3桁区切りで表示
            if (amount.Value >= 0 &&
                amount.Value <= long.MaxValue &&
                decimal.Truncate(amount.Value) == amount.Value)
            {
                return amount.Value.ToString("N0");
            }

            // 旧データの不正な金額は加工せず保持
            return amount.Value.ToString();
        }

        // 支払金額が有効な整数か確認する
        private bool TryParsePaymentAmount(
            string? text,
            out decimal amount)
        {
            amount = 0;

            // 整数および3桁区切りの金額を許可
            if (!long.TryParse(
                text,
                System.Globalization.NumberStyles.Integer |
                System.Globalization.NumberStyles.AllowThousands,
                System.Globalization.CultureInfo.CurrentCulture,
                out long parsedAmount))
            {
                return false;
            }

            // 負の金額は許可しない
            if (parsedAmount < 0)
                return false;

            amount = parsedAmount;

            return true;
        }

        // 支払予定表の入力値チェック
        private void PaymentCellValidating(
            object? sender,
            DataGridViewCellValidatingEventArgs e)
        {
            // データ復元中などは処理しない
            if (isUpdating)
                return;

            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            // 編集対象の列名を取得
            string columnName =
                dgvPayments.Columns[e.ColumnIndex].Name;

            // 入力値を取得
            string? text = Convert.ToString(e.FormattedValue);

            // 空欄は許可
            if (string.IsNullOrWhiteSpace(text))
                return;

            // 予定金額・確定金額の入力チェック
            if (columnName == "colPaymentAmount" ||
                columnName == "colPaymentActual")
            {
                if (!TryParsePaymentAmount(text, out _))
                {
                    e.Cancel = true;

                    MessageBox.Show(
                        "支払金額には0以上の整数を入力してください。",
                        "金額の入力確認",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }

                return;
            }

            // 支払予定日列以外は処理しない
            if (columnName != "colPaymentDate")
                return;

            // 生活計画期間が設定されているか確認
            if (!planStartDate.HasValue ||
                !planEndDate.HasValue)
            {
                e.Cancel = true;

                MessageBox.Show(
                    "先に生活計画期間を設定してください。",
                    "日付の入力確認",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // 日付形式と生活計画期間の範囲を確認
            if (!TryParsePaymentDate(text, out _))
            {
                e.Cancel = true;

                MessageBox.Show(
                    "生活計画の期間内で有効な日付を入力してください。\n\n" +
                    "入力可能期間：\n" +
                    $"{planStartDate.Value:yyyy/MM/dd} ～ " +
                    $"{planEndDate.Value:yyyy/MM/dd}",
                    "日付の入力確認",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // 支払金額の入力確定後に表示形式を整える
        private void PaymentCellEndEdit(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            // データ復元中などは処理しない
            if (isUpdating)
                return;

            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            // 編集対象の列名を取得
            string columnName =
                dgvPayments.Columns[e.ColumnIndex].Name;

            // 予定金額・確定金額以外は処理しない
            if (columnName != "colPaymentAmount" &&
                columnName != "colPaymentActual")
            {
                return;
            }

            // 編集したセルを取得
            DataGridViewCell cell =
                dgvPayments.Rows[e.RowIndex].Cells[e.ColumnIndex];

            // 有効な金額の場合は3桁区切りで表示
            if (TryParsePaymentAmount(
                Convert.ToString(cell.Value),
                out decimal amount))
            {
                cell.Value = amount.ToString("N0");
            }
        }

        // 支払金額の取得
        private bool TryGetPaymentAmount(
            DataGridViewRow row, out decimal amount)
        {
            // 確定金額を優先
            string? actual = Convert.ToString(
                row.Cells["colPaymentActual"].Value);

            if (!string.IsNullOrWhiteSpace(actual))
            {
                return TryParsePaymentAmount(actual, out amount);
            }

            // 確定金額がなければ予定金額
            return TryParsePaymentAmount(
                Convert.ToString(
                    row.Cells["colPaymentAmount"].Value),
                out amount);
        }

        // 支払い予定表の変更処理
        private void PaymentCellValueChanged(
            object? sender, DataGridViewCellEventArgs e)
        {
            if (isUpdating || e.RowIndex < 0 ||
                e.ColumnIndex < 0)
                return;

            DataGridViewRow row =
                dgvPayments.Rows[e.RowIndex];

            if (row.IsNewRow)
                return;

            // 支払済チェックの変更
            if (dgvPayments.Columns[e.ColumnIndex].Name
                == "colPaymentStatus")
            {
                bool paid =
                    row.Cells["colPaymentStatus"].Value
                    is bool status && status;

                isUpdating = true;

                try
                {
                    if (paid)
                    {
                        // 有効な金額が入力されているか確認
                        if (!TryGetPaymentAmount(
                            row, out decimal amount))
                        {
                            row.Cells["colPaymentStatus"].Value
                                = false;

                            MessageBox.Show(
                                "正しい支払金額を入力してください。",
                                "入力確認",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                        }
                        else if (!paidAmounts.ContainsKey(row))
                        {

                            // 減算した金額を記録
                            paidAmounts.Add(row, amount);

                            // 支払済の表示
                            SetPaidStyle(row, true);
                        }
                    }
                    else
                    {
                        // 支払済みの記録を解除
                        paidAmounts.Remove(row);

                        SetPaidStyle(row, false);
                    }
                }
                finally
                {
                    isUpdating = false;
                }
            }

            UpdateDashboard();
        }

        // 支払済の表示と編集制限
        private void SetPaidStyle(
            DataGridViewRow row, bool paid)
        {
            row.DefaultCellStyle.BackColor =
    paid ? AppTheme.HoverColor : Color.Empty;

            row.DefaultCellStyle.ForeColor =
                paid ? AppTheme.SubTextColor : Color.Empty;

            foreach (DataGridViewCell cell in row.Cells)
            {
                // チェックボックス以外は編集を制限
                if (cell.OwningColumn is DataGridViewColumn column &&
                    column.Name != "colPaymentStatus")
                {
                    cell.ReadOnly = paid;
                }
            }
        }

        // 支払済の行の削除防止
        private void PaymentRowDeleting(
            object? sender,
            DataGridViewRowCancelEventArgs e)
        {
            // 削除対象行が取得できない場合は削除を中止
            if (e.Row == null)
            {
                e.Cancel = true;
                return;
            }

            if (paidAmounts.ContainsKey(e.Row))
            {
                e.Cancel = true;

                MessageBox.Show(
                    "支払済チェックを解除してから削除してください。",
                    "削除確認",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        // 現在の生活計画データを保存用にまとめる
        private LifePlanData CreateSaveData()
        {
            LifePlanData data = new LifePlanData
            {
                // ダッシュボード
                CurrentBalance = currentBalance,
                TargetBalance = targetBalance,

                // 生活計画期間
                PlanStartDate = planStartDate,
                PlanEndDate = planEndDate,

                // 週間区切り
                UseWeekday = useWeekday,
                WeekStartDay = weekStartDay,

                // 週間計画
                WeeklyPlans = new List<WeeklyPlan>(weeklyPlans)
            };

            // 支払予定表のデータを取得
            foreach (DataGridViewRow row in dgvPayments.Rows)
            {
                // 新規入力用の空行は除外
                if (row.IsNewRow)
                    continue;

                // 支払予定日を取得
                string paymentDate =
                    Convert.ToString(
                        row.Cells["colPaymentDate"].Value) ?? "";

                // 支払予定日を年を含む形式に変換
                if (!string.IsNullOrWhiteSpace(paymentDate))
                {
                    if (TryParsePaymentDate(
                        paymentDate,
                        out DateTime parsedPaymentDate))
                    {
                        paymentDate =
                            parsedPaymentDate.ToString(
                                "yyyy-MM-dd",
                                System.Globalization.CultureInfo.InvariantCulture);
                    }
                    else
                    {
                        // 不正な日付によるデータ消失を防止
                        throw new InvalidOperationException(
                            $"支払予定日「{paymentDate}」が無効です。\n" +
                            "支払予定日と生活計画期間を確認してください。");
                    }
                }
                else
                {
                    paymentDate = "";
                }

                // 支払内容
                string description =
                    Convert.ToString(
                        row.Cells["colPaymentName"].Value) ?? "";

                // 予定金額
                decimal? plannedAmount = null;

                string? plannedText = Convert.ToString(
                    row.Cells["colPaymentAmount"].Value);

                if (!string.IsNullOrWhiteSpace(plannedText))
                {
                    if (!TryParsePaymentAmount(
                        plannedText, out decimal planned))
                    {
                        throw new InvalidOperationException(
                            $"予定金額「{plannedText}」が無効です。\n" +
                            "支払予定表の金額を確認してください。");
                    }

                    plannedAmount = planned;
                }

                // 確定金額
                decimal? actualAmount = null;

                string? actualText = Convert.ToString(
                    row.Cells["colPaymentActual"].Value);

                if (!string.IsNullOrWhiteSpace(actualText))
                {
                    if (!TryParsePaymentAmount(
                        actualText, out decimal actual))
                    {
                        throw new InvalidOperationException(
                            $"確定金額「{actualText}」が無効です。\n" +
                            "支払予定表の金額を確認してください。");
                    }

                    actualAmount = actual;
                }
                // 支払済み状態
                bool isPaid =
                    row.Cells["colPaymentStatus"].Value
                    is bool status && status;

                // 支払済みにした際の減算金額
                decimal? paidAmount = null;

                if (paidAmounts.TryGetValue(
                    row, out decimal amount))
                {
                    paidAmount = amount;
                }

                // 完全な空行は除外
                if (string.IsNullOrWhiteSpace(paymentDate) &&
                    string.IsNullOrWhiteSpace(description) &&
                    !plannedAmount.HasValue &&
                    !actualAmount.HasValue &&
                    !isPaid)
                {
                    continue;
                }

                // 保存データに追加
                data.Payments.Add(new PaymentData
                {
                    PaymentDate = paymentDate,
                    Description = description,
                    PlannedAmount = plannedAmount,
                    ActualAmount = actualAmount,
                    IsPaid = isPaid,
                    PaidAmount = paidAmount
                });
            }

            return data;
        }

        // 生活計画データを保存する
        public bool SaveLifePlan()
        {
            try
            {
                // 現在のデータを保存用にまとめる
                LifePlanData data = CreateSaveData();

                // JSONファイルへ保存
                LifePlanStorage.Save(data);

                // 保存成功
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "生活計画データの保存に失敗しました。\n\n" +
                    ex.Message,
                    "保存エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                // 保存失敗
                return false;
            }
        }

        // JSONファイルから生活計画データを読み込む
        private void LoadLifePlan()
        {
            try
            {
                // JSONファイルを読み込む
                LifePlanData? data = LifePlanStorage.Load();

                // 保存ファイルが存在しない場合は何もしない
                if (data == null)
                    return;

                // 現在残高・目標残高を復元
                currentBalance = data.CurrentBalance;
                targetBalance = data.TargetBalance;

                // 生活計画期間を復元
                planStartDate = data.PlanStartDate;
                planEndDate = data.PlanEndDate;

                // 週間区切りの設定を復元
                useWeekday = data.UseWeekday;
                weekStartDay = data.WeekStartDay;

                // 週間計画を復元
                weeklyPlans.Clear();

                if (data.WeeklyPlans != null)
                {
                    weeklyPlans.AddRange(data.WeeklyPlans);
                }

                // 週間計画が空の場合は、保存された期間設定から生成する
                if (weeklyPlans.Count == 0 &&
                    planStartDate.HasValue &&
                    planEndDate.HasValue)
                {
                    if (!GenerateWeeklyPlans())
                    {
                        return;
                    }
                }

                // 期間表示と週間タブを復元
                UpdatePlanPeriod();
                GenerateWeeklyTabs();

                // 支払予定表を復元
                isUpdating = true;

                try
                {
                    dgvPayments.Rows.Clear();
                    paidAmounts.Clear();

                    if (data.Payments != null)
                    {
                        foreach (PaymentData payment in data.Payments)
                        {
                            int rowIndex = dgvPayments.Rows.Add();

                            DataGridViewRow row =
                                dgvPayments.Rows[rowIndex];

                            // 支払予定日を月日形式で復元
                            if (TryParsePaymentDate(
                                payment.PaymentDate,
                                out DateTime parsedPaymentDate))
                            {
                                row.Cells["colPaymentDate"].Value =
                                    parsedPaymentDate.ToString("M/d");
                            }
                            else
                            {
                                // 変換できない場合は元のデータを保持
                                row.Cells["colPaymentDate"].Value =
                                    payment.PaymentDate;
                            }

                            row.Cells["colPaymentName"].Value =
                                payment.Description;

                            // 予定金額を復元
                            row.Cells["colPaymentAmount"].Value =
                                FormatPaymentAmount(payment.PlannedAmount);

                            // 確定金額を復元
                            row.Cells["colPaymentActual"].Value =
                                FormatPaymentAmount(payment.ActualAmount);

                            row.Cells["colPaymentStatus"].Value =
                                payment.IsPaid;

                            // 支払済みの状態を復元
                            if (payment.IsPaid)
                            {
                                if (payment.PaidAmount.HasValue)
                                {
                                    paidAmounts[row] =
                                        payment.PaidAmount.Value;
                                }

                                SetPaidStyle(row, true);
                            }
                        }
                    }
                }
                finally
                {
                    isUpdating = false;
                }

                // ダッシュボードを更新
                UpdateDashboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "生活計画データの読み込みに失敗しました。\n\n" +
                    ex.Message,
                    "読み込みエラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ダッシュボードの自動計算
        private void UpdateDashboard()
        {
            decimal paymentRemaining = 0;

            foreach (DataGridViewRow row in dgvPayments.Rows)
            {
                // 新規入力用の空行を除外
                if (row.IsNewRow)
                    continue;

                // 支払済の行を除外
                bool paid =
                    row.Cells["colPaymentStatus"].Value
                    is bool status && status;

                if (paid)
                    continue;

                // 未払い金額の集計
                if (TryGetPaymentAmount(
                    row, out decimal amount))
                {
                    paymentRemaining += amount;
                }
            }

            // 生活可能資金の計算
            decimal available =
                currentBalance - paymentRemaining;

            // ダッシュボードの表示更新
            lblBalanceValue.Text =
                $"¥{currentBalance:N0}";

            lblPaymentValue.Text =
                $"¥{paymentRemaining:N0}";

            lblAvailableValue.Text =
                $"¥{available:N0}";

            lblTargetValue.Text =
                $"¥{targetBalance:N0}";

            lblBalanceValue.ForeColor = currentBalance < 0 ? AppTheme.ExpenseColor : AppTheme.TextColor;
            lblPaymentValue.ForeColor = paymentRemaining != 0 ? AppTheme.ExpenseColor : AppTheme.TextColor;
            lblAvailableValue.ForeColor = available < 0 ? AppTheme.ExpenseColor : AppTheme.TextColor;
            lblTargetValue.ForeColor = targetBalance < 0 ? AppTheme.ExpenseColor : AppTheme.AccentColor;
        }

        private void dgvWeek1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

