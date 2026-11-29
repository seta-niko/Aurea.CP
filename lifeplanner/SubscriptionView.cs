using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace lifeplanner
{
    public partial class SubscriptionView : UserControl
    {
        // 支払方法プルダウンの更新中フラグ
        private bool isUpdatingPaymentMethods = false;

        // サブスクリプションデータの復元中フラグ
        private bool isLoadingSubscriptions = false;

        // サブスクリプションデータの読み込み成功フラグ
        private bool isSubscriptionLoadSuccessful = false;

        public SubscriptionView()
        {
            InitializeComponent();

            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
                InitializeSubscriptionAppearance();

            // 以下、既存の処理

            // 支払方法マスタの変更通知を受け取る
            PaymentMethodManager.PaymentMethodsChanged +=
                OnPaymentMethodsChanged;

            // 支払方法の使用状況を確認する処理を登録
            PaymentMethodManager.PaymentMethodUsageChecker =
                IsPaymentMethodInUse;

            // 新規登録行の初期値設定
            dgvSubscriptions.DefaultValuesNeeded +=
                SubscriptionDefaultValuesNeeded;
            // 契約金額の入力チェック
            dgvSubscriptions.CellValidating +=
                SubscriptionCellValidating;
            // 契約金額の3桁区切り表示
            dgvSubscriptions.CellEndEdit +=
                SubscriptionCellEndEdit;
            // チェックボックスの変更を即時確定する
            dgvSubscriptions.CurrentCellDirtyStateChanged +=
                SubscriptionCurrentCellDirtyStateChanged;
            // サブスク登録行の削除確認
            dgvSubscriptions.UserDeletingRow +=
                SubscriptionUserDeletingRow;
            // サブスク一覧の値変更を検知する
            dgvSubscriptions.CellValueChanged +=
                SubscriptionCellValueChanged;

            // 支払方法のプルダウンを1クリックで開く
            dgvSubscriptions.CellClick +=
                SubscriptionCellClick;


            // サブスク一覧の行削除時に集計を更新する
            dgvSubscriptions.RowsRemoved +=
                (sender, e) =>
                {
                    // データ復元中は集計を行わない
                    if (isLoadingSubscriptions)
                        return;

                    // サブスクリプション全体集計を更新
                    UpdateSubscriptionSummary();

                    // 支払方法別集計を更新
                    UpdatePaymentMethodSummary();
                };


            // 起動時に支払方法プルダウンを初期化する
            RefreshPaymentMethodOptions();

            // 起動時にサブスクリプションデータを読み込む
            LoadSubscriptions();


        }


        // STEP24-8-2～3: ヘッダー・集計カードの共通デザイン
        private void InitializeSubscriptionAppearance()
        {
            SuspendLayout();
            panelSubDashboard.SuspendLayout();
            try
            {
                BackColor = AppTheme.BackgroundColor;
                ForeColor = AppTheme.TextColor;
                Padding = new Padding(AppTheme.PagePadding);

                panelSubDashboard.BackColor = AppTheme.BackgroundColor;
                panelSubDashboard.Height = 240;
                panelSubDashboard.Controls.Clear();

                Panel header = new Panel
                {
                    Dock = DockStyle.Top,
                    Height = 96,
                    BackColor = AppTheme.BackgroundColor
                };
                lblTitle.Text = "サブスク管理";
                lblTitle.Font = new Font(AppTheme.TitleFontName,
                    AppTheme.TitleFontSize, FontStyle.Bold);
                lblTitle.ForeColor = AppTheme.TextColor;
                lblTitle.Location = new Point(8, 0);
                header.Controls.Add(lblTitle);
                Label subtitle = CreateSubscriptionSubtitle("SUBSCRIPTION MANAGEMENT");
                subtitle.ForeColor = AppTheme.AccentColor;
                subtitle.Location = new Point(10, 43);
                header.Controls.Add(subtitle);
                header.Controls.Add(new Panel
                {
                    Dock = DockStyle.Bottom,
                    Height = AppTheme.BorderWidth,
                    BackColor = AppTheme.AccentColor
                });

                TableLayoutPanel cards = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 3,
                    RowCount = 1,
                    Padding = new Padding(0, AppTheme.PanelSpacing, 0, AppTheme.PanelSpacing),
                    BackColor = AppTheme.BackgroundColor
                };
                for (int i = 0; i < 3; i++)
                    cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / 3F));
                cards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
                cards.Controls.Add(CreateSubscriptionCard(lblSubMonthlyTitle,
                    lblSubMonthlyTotal, "MONTHLY COST", true), 0, 0);
                cards.Controls.Add(CreateSubscriptionCard(lblSubAnnualTitle,
                    lblSubAnnualTotal, "ANNUAL COST", true), 1, 0);
                cards.Controls.Add(CreateSubscriptionCard(lblSubCountTitle,
                    lblSubActiveCount, "ACTIVE SERVICES", false), 2, 0);
                panelSubDashboard.Controls.Add(cards);
                panelSubDashboard.Controls.Add(header);

                panelSubSummary.Height = 54 + AppTheme.TableHeaderHeight + 3 * 30 + AppTheme.ControlSpacing + 2;
                ConfigureSubscriptionSection(panelSubSummary, lblSubSummaryTitle,
                    dgvSubSummary, "PAYMENT METHOD SUMMARY");
                ConfigureSubscriptionSection(panelSubList, lblSubListTitle,
                    dgvSubscriptions, "SUBSCRIPTIONS");
                ApplySubscriptionGridTheme();
            }
            finally
            {
                panelSubDashboard.ResumeLayout(true);
                ResumeLayout(true);
            }
        }

        // STEP24-8-4～6: テーブルの共通デザイン
        private void ApplySubscriptionGridTheme()
        {
            foreach (DataGridView grid in new[] { dgvSubSummary, dgvSubscriptions })
            {
                grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
                AppTheme.ApplyGridStyle(grid);
                grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
                grid.ScrollBars = ScrollBars.Both;
                grid.RowHeadersDefaultCellStyle.BackColor = AppTheme.PanelColor;
                grid.RowHeadersDefaultCellStyle.ForeColor = AppTheme.TextColor;
                grid.RowHeadersDefaultCellStyle.SelectionBackColor = AppTheme.SelectionColor;
                grid.RowHeadersDefaultCellStyle.SelectionForeColor = AppTheme.TextColor;
                grid.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            }

            dgvSubSummary.RowTemplate.Height = 30;
            foreach (DataGridViewRow row in dgvSubSummary.Rows)
                row.Height = 30;
            dgvSubSummary.RowHeadersVisible = false;
            dgvSubscriptions.RowHeadersVisible = true;
            dgvSubscriptions.RowHeadersWidth = 24;
            dgvSubscriptions.SelectionMode = DataGridViewSelectionMode.RowHeaderSelect;

            foreach (DataGridViewColumn column in new DataGridViewColumn[]
                { colSummaryMonthly, colSummaryAnnual, colSummaryCount, colSubAmount, colSubMonthly })
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            colSubMonthly.DefaultCellStyle.BackColor = AppTheme.PanelColor;
            colSubPaymentMethod.FlatStyle = FlatStyle.Flat;
            dgvSubscriptions.EditingControlShowing += (sender, e) =>
            {
                if (e.Control is DataGridViewComboBoxEditingControl comboBox)
                    AppTheme.ApplyComboBoxStyle(comboBox);
            };
        }

        private Label CreateSubscriptionSubtitle(string text)
        {
            return new Label
            {
                AutoSize = true,
                Text = text,
                Font = new Font(AppTheme.EnglishFontName, AppTheme.SubtitleFontSize),
                ForeColor = AppTheme.SubTextColor
            };
        }

        private Panel CreateSubscriptionCard(Label title, Label value,
            string englishTitle, bool addRightMargin)
        {
            Panel card = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, addRightMargin ? AppTheme.PanelSpacing : 0, 0),
                BackColor = AppTheme.PanelColor
            };
            title.Font = new Font(AppTheme.MainFontName, AppTheme.CardTitleFontSize, FontStyle.Bold);
            title.ForeColor = AppTheme.TextColor;
            title.Location = new Point(16, 8);
            card.Controls.Add(title);
            Label subtitle = CreateSubscriptionSubtitle(englishTitle);
            subtitle.Location = new Point(16, 32);
            card.Controls.Add(subtitle);
            value.Font = new Font(AppTheme.NumericFontName, AppTheme.AmountFontSize);
            value.ForeColor = AppTheme.TextColor;
            value.Location = new Point(16, 56);
            card.Controls.Add(value);
            return card;
        }

        private void ConfigureSubscriptionSection(Panel panel, Label title,
            DataGridView grid, string englishTitle)
        {
            panel.SuspendLayout();
            try
            {
                panel.BackColor = AppTheme.BackgroundColor;
                panel.Padding = new Padding(0, 0, 0, AppTheme.ControlSpacing);
                Panel header = new Panel
                {
                    Dock = DockStyle.Top,
                    Height = 54,
                    BackColor = AppTheme.BackgroundColor
                };
                title.Font = new Font(AppTheme.MainFontName, AppTheme.SectionFontSize, FontStyle.Bold);
                title.ForeColor = AppTheme.TextColor;
                title.Location = new Point(8, 0);
                header.Controls.Add(title);
                Label subtitle = CreateSubscriptionSubtitle(englishTitle);
                subtitle.Location = new Point(10, 27);
                header.Controls.Add(subtitle);
                grid.Dock = DockStyle.Fill;
                panel.Controls.Add(header);
                grid.BringToFront();
            }
            finally
            {
                panel.ResumeLayout(true);
            }
        }

        // 指定された支払方法がサブスクで使用されているか確認
        private bool IsPaymentMethodInUse(Guid id)
        {
            // サブスクリプションの読み込みに失敗している場合は
            // データ保護のため支払方法の削除を禁止する
            if (!isSubscriptionLoadSuccessful)
                return true;

            // 画面上のサブスクリプション一覧を確認
            foreach (DataGridViewRow row in dgvSubscriptions.Rows)
            {
                // 新規入力用の空行は対象外
                if (row.IsNewRow)
                    continue;

                // 登録されている支払方法のIDを確認
                if (row.Cells["colSubPaymentMethod"].Value
                    is Guid paymentMethodId &&
                    paymentMethodId == id)
                {
                    return true;
                }
            }

            try
            {
                // 保存済みのサブスクリプションデータを取得
                List<SubscriptionData> savedSubscriptions =
                    SubscriptionStorage.Load();

                // 保存済みデータの支払方法を確認
                foreach (SubscriptionData subscription
                    in savedSubscriptions)
                {
                    // 無効なデータが存在する場合は削除を禁止
                    if (subscription == null)
                        return true;

                    // 保存済みデータで使用されている場合
                    if (subscription.PaymentMethodId == id)
                    {
                        return true;
                    }
                }
            }
            catch (Exception)
            {
                // 保存済みデータを確認できない場合は削除を禁止
                return true;
            }

            // 画面上・保存済みデータのどちらでも使用されていない
            return false;
        }

        // 支払方法マスタが変更された際の処理
        private void OnPaymentMethodsChanged(
            object? sender,
            EventArgs e)
        {
            // 支払方法プルダウンを更新
            RefreshPaymentMethodOptions();

            // 支払方法別集計を更新
            UpdatePaymentMethodSummary();
        }
        // 支払方法プルダウンを更新する
        private void RefreshPaymentMethodOptions()
        {
            // 更新中の再呼び出しを防止
            if (isUpdatingPaymentMethods)
                return;

            isUpdatingPaymentMethods = true;

            try
            {
                // 支払方法列を取得
                if (dgvSubscriptions.Columns["colSubPaymentMethod"]
                    is not DataGridViewComboBoxColumn column)
                {
                    return;
                }

                // 有効な支払方法の一覧を作成
                var activeMethods = PaymentMethodManager.PaymentMethods
                    .Where(method => method.IsActive)
                    .ToList();

                // 新規登録行のテンプレートを設定
                if (column.CellTemplate is DataGridViewComboBoxCell template)
                {
                    template.DisplayMember = "Name";
                    template.ValueMember = "Id";
                    template.DataSource = activeMethods;
                }

                // 各契約の支払方法を確認
                foreach (DataGridViewRow row in dgvSubscriptions.Rows)
                {
                    if (row.Cells["colSubPaymentMethod"]
                        is not DataGridViewComboBoxCell cell)
                    {
                        continue;
                    }

                    // 現在選択されている支払方法
                    var currentId = cell.Value;

                    // 有効な支払方法と現在使用中の支払方法を取得
                    var availableMethods = PaymentMethodManager.PaymentMethods
                        .Where(method =>
                            method.IsActive ||
                            Equals(method.Id, currentId))
                        .ToList();

                    // 契約ごとの選択肢を設定
                    cell.DisplayMember = "Name";
                    cell.ValueMember = "Id";
                    cell.DataSource = availableMethods;
                }
            }
            finally
            {
                // 更新中フラグを解除
                isUpdatingPaymentMethods = false;
            }
        }

        // サブスク新規登録時の初期値
        private void SubscriptionDefaultValuesNeeded(
            object? sender,
            DataGridViewRowEventArgs e)
        {
            // 月額契約を初期値とする
            e.Row.Cells["colSubIsAnnual"].Value = false;

            // 契約中を初期値とする
            e.Row.Cells["colSubIsActive"].Value = true;
        }

        // 契約金額が有効な整数か確認する
        private bool TryParseSubscriptionAmount(
            string? text,
            out decimal amount)
        {
            amount = 0;

            if (string.IsNullOrWhiteSpace(text))
                return false;

            text = text.Trim();

            // 整数または正しい3桁区切りのみ許可
            if (!System.Text.RegularExpressions.Regex.IsMatch(
                text,
                @"\A(?:[0-9]+|[0-9]{1,3}(?:,[0-9]{3})+)\z"))
            {
                return false;
            }

            // カンマを除去して整数に変換
            if (!long.TryParse(
                text.Replace(",", ""),
                out long parsedAmount))
            {
                return false;
            }

            amount = parsedAmount;

            return true;
        }

        // サブスク一覧の入力値チェック
        private void SubscriptionCellValidating(
            object? sender,
            DataGridViewCellValidatingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            // 編集対象の列名を取得
            string columnName =
                dgvSubscriptions.Columns[e.ColumnIndex].Name;

            // 契約金額列以外は処理しない
            if (columnName != "colSubAmount")
                return;

            // 入力値を取得
            string? text = Convert.ToString(e.FormattedValue);

            // 空欄は許可
            if (string.IsNullOrWhiteSpace(text))
                return;

            // 契約金額の入力チェック
            if (!TryParseSubscriptionAmount(text, out _))
            {
                e.Cancel = true;

                MessageBox.Show(
                    "契約金額には0以上の整数を入力してください。\n\n" +
                    "入力例：1000 または 1,000",
                    "金額の入力確認",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // 契約金額の入力確定後に表示形式を整える
        private void SubscriptionCellEndEdit(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            // 編集対象の列名を取得
            string columnName =
                dgvSubscriptions.Columns[e.ColumnIndex].Name;

            // 契約金額列以外は処理しない
            if (columnName != "colSubAmount")
                return;

            // 編集したセルを取得
            DataGridViewCell cell =
                dgvSubscriptions.Rows[e.RowIndex]
                .Cells[e.ColumnIndex];

            // 有効な金額の場合は3桁区切りで表示
            if (TryParseSubscriptionAmount(
                Convert.ToString(cell.Value),
                out decimal amount))
            {
                cell.Value = amount.ToString("N0");
            }
        }

        // チェックボックスの変更を即時確定する
        private void SubscriptionCurrentCellDirtyStateChanged(
            object? sender,
            EventArgs e)
        {
            if (dgvSubscriptions.IsCurrentCellDirty &&
                dgvSubscriptions.CurrentCell is DataGridViewCheckBoxCell)
            {
                dgvSubscriptions.CommitEdit(
                    DataGridViewDataErrorContexts.Commit);
            }
        }

        // サブスク登録行の削除確認
        private void SubscriptionUserDeletingRow(
            object? sender,
            DataGridViewRowCancelEventArgs e)
        {
            // 削除対象行が取得できない場合は削除を中止
            if (e.Row == null)
            {
                e.Cancel = true;
                return;
            }

            // 新規入力用の空行は対象外
            if (e.Row.IsNewRow)
                return;

            // 削除対象のサービス名を取得
            string? serviceName =
                Convert.ToString(
                    e.Row.Cells["colSubName"].Value);

            // サービス名が未入力の場合
            if (string.IsNullOrWhiteSpace(serviceName))
                serviceName = "名称未設定のサービス";

            // 削除確認
            DialogResult result = MessageBox.Show(
                $"「{serviceName}」を削除しますか？\n\n" +
                "解約したサービスを記録として残す場合は、\n" +
                "契約中のチェックを解除してください。",
                "サブスクリプション削除確認",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            // 「はい」以外の場合は削除を中止
            if (result != DialogResult.Yes)
                e.Cancel = true;
        }

        // 支払方法のプルダウンを1クリックで開く
        private void SubscriptionCellClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            // ヘッダーのクリックは対象外
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            // 支払方法列以外は対象外
            if (dgvSubscriptions.Columns[e.ColumnIndex].Name
                != "colSubPaymentMethod")
                return;

            // 編集不可のセルは対象外
            if (dgvSubscriptions.Rows[e.RowIndex]
                .Cells[e.ColumnIndex].ReadOnly)
                return;

            // セルを編集状態にする
            dgvSubscriptions.BeginEdit(true);

            // プルダウンを開く
            if (dgvSubscriptions.EditingControl is ComboBox comboBox)
            {
                comboBox.DroppedDown = true;
            }
        }

        // サブスク一覧の値変更を検知する
        private void SubscriptionCellValueChanged(
    object? sender,
    DataGridViewCellEventArgs e)
        {
            // データ復元中は個別の更新処理を行わない
            if (isLoadingSubscriptions)
                return;

            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            // 変更対象の列名を取得
            string columnName =
                dgvSubscriptions.Columns[e.ColumnIndex].Name;

            // 変更された行を取得
            DataGridViewRow row =
                dgvSubscriptions.Rows[e.RowIndex];

            // 新規入力用の空行は対象外
            if (row.IsNewRow)
                return;

            // 契約金額または年額チェックの変更
            if (columnName == "colSubAmount" ||
                columnName == "colSubIsAnnual")
            {
                UpdateSubscriptionMonthlyAmount(row);
            }

            // 契約状態の変更
            if (columnName == "colSubIsActive")
            {
                UpdateSubscriptionRowStyle(row);
            }

            // 支払方法の変更
            if (columnName == "colSubPaymentMethod")
            {
                RefreshPaymentMethodOptions();
            }

            // 集計対象となる項目の変更
            if (columnName == "colSubAmount" ||
                columnName == "colSubIsAnnual" ||
                columnName == "colSubIsActive" ||
                columnName == "colSubPaymentMethod")
            {
                // サブスクリプション全体集計を更新
                UpdateSubscriptionSummary();

                // 支払方法別集計を更新
                UpdatePaymentMethodSummary();
            }
        }

        // 月額換算金額を更新する
        private void UpdateSubscriptionMonthlyAmount(
            DataGridViewRow row)
        {
            // 契約金額を取得
            string? amountText =
                Convert.ToString(
                    row.Cells["colSubAmount"].Value);

            // 金額が空欄または無効な場合
            if (!TryParseSubscriptionAmount(
                amountText, out decimal amount))
            {
                row.Cells["colSubMonthly"].Value = "";
                return;
            }

            // 年額チェックの状態を取得
            bool isAnnual =
                row.Cells["colSubIsAnnual"].Value
                is bool annual && annual;

            // 計算用データを作成
            SubscriptionData subscription =
                new SubscriptionData
                {
                    Amount = amount,
                    IsAnnual = isAnnual
                };

            // 月額換算金額を表示
            row.Cells["colSubMonthly"].Value =
                subscription.MonthlyAmount.ToString("N0");
        }

        // サブスクリプション全体の集計を更新する
        private void UpdateSubscriptionSummary()
        {
            decimal monthlyTotal = 0;
            decimal annualTotal = 0;
            int activeCount = 0;

            // サブスクリプション一覧を確認
            foreach (DataGridViewRow row in dgvSubscriptions.Rows)
            {
                // 新規入力用の空行は対象外
                if (row.IsNewRow)
                    continue;

                // 契約中か確認
                bool isActive =
                    row.Cells["colSubIsActive"].Value
                    is bool active && active;

                // 解約済みサービスは対象外
                if (!isActive)
                    continue;

                // 契約金額を取得
                string? amountText =
                    Convert.ToString(
                        row.Cells["colSubAmount"].Value);

                // 金額が空欄または無効な場合は対象外
                if (!TryParseSubscriptionAmount(
                    amountText, out decimal amount))
                {
                    continue;
                }

                // 年額契約か確認
                bool isAnnual =
                    row.Cells["colSubIsAnnual"].Value
                    is bool annual && annual;

                // 契約金額を集計
                if (isAnnual)
                {
                    annualTotal += amount;
                }
                else
                {
                    annualTotal += amount * 12;
                }

                // 契約中サービス数を加算
                activeCount++;
            }

            // 年額合計から月額換算合計を算出
            monthlyTotal = annualTotal / 12;

            // 集計結果を画面に反映
            lblSubMonthlyTotal.Text =
                $"¥{monthlyTotal:N0}";

            lblSubAnnualTotal.Text =
                $"¥{annualTotal:N0}";

            lblSubActiveCount.Text =
                $"{activeCount:N0}件";
        }

        // 支払方法別のサブスクリプション集計を更新する
        private void UpdatePaymentMethodSummary()
        {
            // 既存の集計結果をクリア
            dgvSubSummary.Rows.Clear();

            // 支払方法IDごとの年額合計と契約数を保持する
            var summary =
                new Dictionary<Guid, (decimal AnnualTotal, int Count)>();

            // 支払方法が未設定の契約を集計する
            decimal unassignedAnnualTotal = 0;
            int unassignedCount = 0;

            // サブスクリプション一覧を確認
            foreach (DataGridViewRow row in dgvSubscriptions.Rows)
            {
                // 新規入力用の空行は対象外
                if (row.IsNewRow)
                    continue;

                // 契約中か確認
                bool isActive =
                    row.Cells["colSubIsActive"].Value
                    is bool active && active;

                // 契約終了済みのサービスは対象外
                if (!isActive)
                    continue;

                // 契約金額を取得
                string? amountText =
                    Convert.ToString(
                        row.Cells["colSubAmount"].Value);

                // 金額が空欄または無効な場合は対象外
                if (!TryParseSubscriptionAmount(
                    amountText, out decimal amount))
                {
                    continue;
                }

                // 年額契約か確認
                bool isAnnual =
                    row.Cells["colSubIsAnnual"].Value
                    is bool annual && annual;

                // 年額換算金額を算出
                decimal annualAmount =
                    isAnnual ? amount : amount * 12;

                // 支払方法のIDを取得
                if (row.Cells["colSubPaymentMethod"].Value
                    is not Guid paymentMethodId)
                {
                    // 支払方法が未設定の場合
                    unassignedAnnualTotal += annualAmount;
                    unassignedCount++;

                    continue;
                }

                // 現在の集計値を取得
                summary.TryGetValue(
                    paymentMethodId, out var current);

                // 年額合計と契約数を加算
                summary[paymentMethodId] =
                (
                    current.AnnualTotal + annualAmount,
                    current.Count + 1
                );
            }

            // 支払方法マスタの登録順に集計結果を表示
            foreach (var method in PaymentMethodManager.PaymentMethods)
            {
                // 契約が存在しない支払方法は表示しない
                if (!summary.TryGetValue(
                    method.Id, out var total))
                {
                    continue;
                }

                // 集計表に行を追加
                int rowIndex = dgvSubSummary.Rows.Add();

                DataGridViewRow summaryRow =
                    dgvSubSummary.Rows[rowIndex];

                summaryRow.Cells["colSummaryMethod"].Value =
                    method.Name;

                summaryRow.Cells["colSummaryMonthly"].Value =
                    (total.AnnualTotal / 12).ToString("N0");

                summaryRow.Cells["colSummaryAnnual"].Value =
                    total.AnnualTotal.ToString("N0");

                summaryRow.Cells["colSummaryCount"].Value =
                    total.Count.ToString("N0");
            }

            // 支払方法が未設定の契約を表示
            if (unassignedCount > 0)
            {
                int rowIndex = dgvSubSummary.Rows.Add();

                DataGridViewRow summaryRow =
                    dgvSubSummary.Rows[rowIndex];

                summaryRow.Cells["colSummaryMethod"].Value =
                    "未設定";

                summaryRow.Cells["colSummaryMonthly"].Value =
                    (unassignedAnnualTotal / 12).ToString("N0");

                summaryRow.Cells["colSummaryAnnual"].Value =
                    unassignedAnnualTotal.ToString("N0");

                summaryRow.Cells["colSummaryCount"].Value =
                    unassignedCount.ToString("N0");
            }
        }

        // サブスクリプションデータを読み込む
        private void LoadSubscriptions()
        {
            // 読み込み成功フラグを初期化
            isSubscriptionLoadSuccessful = false;

            try
            {
                // JSONファイルからデータを取得
                List<SubscriptionData> subscriptions =
                    SubscriptionStorage.Load();

                // 保存データの整合性を確認
                HashSet<Guid> subscriptionIds = new();

                foreach (SubscriptionData subscription in subscriptions)
                {
                    // サービスデータの存在確認
                    if (subscription == null)
                    {
                        throw new InvalidOperationException(
                            "無効なサービスデータが存在します。");
                    }

                    // サービス識別用IDの確認
                    if (subscription.Id == Guid.Empty ||
                        !subscriptionIds.Add(subscription.Id))
                    {
                        throw new InvalidOperationException(
                            "サービス識別用IDが無効、または重複しています。");
                    }

                    // サービス名の確認
                    if (string.IsNullOrWhiteSpace(subscription.Name))
                    {
                        throw new InvalidOperationException(
                            "サービス名が未設定のデータが存在します。");
                    }

                    // 契約金額の確認
                    if (subscription.Amount < 0 ||
                        subscription.Amount > long.MaxValue ||
                        subscription.Amount !=
                            decimal.Truncate(subscription.Amount))
                    {
                        throw new InvalidOperationException(
                            $"「{subscription.Name}」の契約金額が無効です。");
                    }
                }

                // 保存データを画面に復元
                ApplySubscriptionData(subscriptions);

                // 読み込み成功
                isSubscriptionLoadSuccessful = true;
            }
            catch (Exception ex)
            {
                // 復元途中のデータをクリアする
                isLoadingSubscriptions = true;

                try
                {
                    dgvSubscriptions.Rows.Clear();
                }
                finally
                {
                    isLoadingSubscriptions = false;
                }

                // 集計表示を更新する
                UpdateSubscriptionSummary();
                UpdatePaymentMethodSummary();

                // 読み込み失敗時は一覧の編集を禁止する
                dgvSubscriptions.Enabled = false;

                // 読み込みエラーを通知する
                MessageBox.Show(
                    "サブスクリプションデータの読み込みに失敗しました。\n\n" +
                    ex.Message + "\n\n" +
                    "既存データを保護するため、" +
                    "サブスクリプションの編集と保存を禁止します。",
                    "読み込みエラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // 保存されたサブスクリプションデータを画面に復元する
        private void ApplySubscriptionData(
            List<SubscriptionData> subscriptions)
        {
            // 復元前に支払方法の整合性を確認する
            foreach (SubscriptionData subscription in subscriptions)
            {
                if (subscription.PaymentMethodId.HasValue &&
                    !PaymentMethodManager.PaymentMethods.Any(
                        method =>
                            method.Id == subscription.PaymentMethodId.Value))
                {
                    throw new InvalidOperationException(
                        $"「{subscription.Name}」に設定されている" +
                        "支払方法がマスタに存在しません。");
                }
            }

            // データ復元中フラグを設定
            isLoadingSubscriptions = true;

            try
            {
                // 既存の登録行をクリア
                dgvSubscriptions.Rows.Clear();

                // 保存データを1件ずつ復元する
                foreach (SubscriptionData subscription in subscriptions)
                {
                    // 登録行を追加
                    int rowIndex = dgvSubscriptions.Rows.Add();

                    DataGridViewRow row =
                        dgvSubscriptions.Rows[rowIndex];

                    // サービス識別用IDを復元
                    row.Tag = subscription.Id;

                    // サービス名を復元
                    row.Cells["colSubName"].Value =
                        subscription.Name;

                    // 契約金額を復元
                    row.Cells["colSubAmount"].Value =
                        subscription.Amount.ToString("N0");

                    // 年額契約の状態を復元
                    row.Cells["colSubIsAnnual"].Value =
                        subscription.IsAnnual;

                    // 契約状態を復元
                    row.Cells["colSubIsActive"].Value =
                        subscription.IsActive;

                    // 備考を復元
                    row.Cells["colSubMemo"].Value =
                        subscription.Memo;

                    // 支払方法の選択肢を設定
                    if (row.Cells["colSubPaymentMethod"]
                        is DataGridViewComboBoxCell cell)
                    {
                        // 有効な支払方法と保存済みの支払方法を取得
                        var availableMethods =
                            PaymentMethodManager.PaymentMethods
                            .Where(method =>
                                method.IsActive ||
                                method.Id == subscription.PaymentMethodId)
                            .ToList();

                        // 選択肢を設定
                        cell.DisplayMember = "Name";
                        cell.ValueMember = "Id";
                        cell.DataSource = availableMethods;

                        // 保存された支払方法を復元
                        cell.Value = subscription.PaymentMethodId;
                    }

                    // 月額換算金額を再計算
                    UpdateSubscriptionMonthlyAmount(row);

                    // 契約状態に応じた表示色を設定
                    UpdateSubscriptionRowStyle(row);
                }

                // 支払方法プルダウンを更新
                RefreshPaymentMethodOptions();
            }
            finally
            {
                // データ復元中フラグを解除
                isLoadingSubscriptions = false;
            }

            // サブスクリプション全体集計を更新
            UpdateSubscriptionSummary();

            // 支払方法別集計を更新
            UpdatePaymentMethodSummary();
        }

        // サブスクリプションの保存前チェックを行う
        public bool ValidateSubscriptionsForSave()
        {
            // 読み込みに失敗している場合は保存を禁止する
            if (!isSubscriptionLoadSuccessful)
            {
                MessageBox.Show(
                    "サブスクリプションデータの読み込みが" +
                    "正常に完了していないため、保存できません。",
                    "保存中止",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            try
            {
                // 編集中のセルの入力内容を確定する
                if (!dgvSubscriptions.EndEdit())
                {
                    MessageBox.Show(
                        "サブスクリプション一覧の入力内容を確認してください。",
                        "保存中止",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return false;
                }

                // 保存用データを作成し、入力内容と整合性を確認する
                CreateSaveData();

                // 保存前チェック成功
                return true;
            }
            catch (Exception ex)
            {
                // 保存前チェック失敗時のメッセージを表示する
                MessageBox.Show(
                    "サブスクリプションデータの保存前チェックに失敗しました。\n\n" +
                    ex.Message,
                    "保存中止",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }
        }

        // サブスクリプションデータを保存する
        public bool SaveSubscriptions()
        {
            // 読み込みに失敗している場合は保存を禁止する
            if (!isSubscriptionLoadSuccessful)
            {
                MessageBox.Show(
                    "サブスクリプションデータの読み込みが" +
                    "正常に完了していないため、保存できません。",
                    "保存中止",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            try
            {
                // 編集中のセルの入力内容を確定する
                if (!dgvSubscriptions.EndEdit())
                {
                    MessageBox.Show(
                        "サブスクリプション一覧の入力内容を確認してください。",
                        "保存中止",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return false;
                }

                // 画面から保存用データを取得する
                List<SubscriptionData> subscriptions =
                    CreateSaveData();

                // JSONファイルに保存する
                SubscriptionStorage.Save(subscriptions);

                // 保存成功
                return true;
            }
            catch (Exception ex)
            {
                // 保存失敗時のメッセージを表示する
                MessageBox.Show(
                    "サブスクリプションデータの保存に失敗しました。\n\n" +
                    ex.Message,
                    "保存エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }
        }

        // サブスクリプション一覧から保存用データを作成する
        private List<SubscriptionData> CreateSaveData()
        {
            List<SubscriptionData> subscriptions = new();

            foreach (DataGridViewRow row in dgvSubscriptions.Rows)
            {
                // 新規入力用の空行は対象外
                if (row.IsNewRow)
                    continue;

                // サービス名を取得
                string name =
                    Convert.ToString(
                        row.Cells["colSubName"].Value)?.Trim() ?? "";

                // 契約金額を取得
                string? amountText =
                    Convert.ToString(
                        row.Cells["colSubAmount"].Value);

                // 備考を取得
                string memo =
                    Convert.ToString(
                        row.Cells["colSubMemo"].Value) ?? "";

                // 支払方法のIDを取得
                Guid? paymentMethodId =
                    row.Cells["colSubPaymentMethod"].Value
                    is Guid methodId ? methodId : null;

                // 年額契約か確認
                bool isAnnual =
                    row.Cells["colSubIsAnnual"].Value
                    is bool annual && annual;

                // 契約中か確認
                bool isActive =
                    row.Cells["colSubIsActive"].Value
                    is bool active && active;

                // 入力内容がない行は保存しない
                if (string.IsNullOrWhiteSpace(name) &&
                    string.IsNullOrWhiteSpace(amountText) &&
                    string.IsNullOrWhiteSpace(memo) &&
                    !paymentMethodId.HasValue)
                {
                    continue;
                }

                // サービス名の入力チェック
                if (string.IsNullOrWhiteSpace(name))
                {
                    throw new InvalidOperationException(
                        $"{row.Index + 1}行目のサービス名を入力してください。");
                }

                // 契約金額の入力チェック
                if (!TryParseSubscriptionAmount(
                    amountText, out decimal amount))
                {
                    throw new InvalidOperationException(
                        $"「{name}」の契約金額を確認してください。");
                }

                // 支払方法マスタとの整合性を確認
                if (paymentMethodId.HasValue &&
                    !PaymentMethodManager.PaymentMethods.Any(
                        method => method.Id == paymentMethodId.Value))
                {
                    throw new InvalidOperationException(
                        $"「{name}」に設定されている" +
                        "支払方法がマスタに存在しません。");
                }

                // サービス識別用IDを取得
                if (row.Tag is not Guid id)
                {
                    // IDが存在しない場合は新規発行
                    id = Guid.NewGuid();

                    // 次回以降も同じIDを使用する
                    row.Tag = id;
                }

                // 保存用データを作成
                SubscriptionData subscription =
                    new SubscriptionData
                    {
                        Id = id,
                        Name = name,
                        Amount = amount,
                        IsAnnual = isAnnual,
                        PaymentMethodId = paymentMethodId,
                        IsActive = isActive,
                        Memo = memo
                    };

                // 保存用一覧に追加
                subscriptions.Add(subscription);
            }

            return subscriptions;
        }

        // 契約状態に応じて行の表示色を変更する
        private void UpdateSubscriptionRowStyle(
            DataGridViewRow row)
        {
            // 契約状態を取得
            bool isActive =
                row.Cells["colSubIsActive"].Value
                is bool active && active;

            // 背景は共通の交互行スタイルを継承する
            row.DefaultCellStyle.BackColor = Color.Empty;
            row.DefaultCellStyle.ForeColor = isActive
                ? AppTheme.TextColor : AppTheme.DisabledTextColor;
            row.DefaultCellStyle.SelectionForeColor = row.DefaultCellStyle.ForeColor;

            // 自動計算列は編集可能な列と区別する
            row.Cells["colSubMonthly"].Style.BackColor = AppTheme.PanelColor;
            row.Cells["colSubMonthly"].Style.ForeColor = row.DefaultCellStyle.ForeColor;
            row.Cells["colSubMonthly"].Style.SelectionForeColor = row.DefaultCellStyle.ForeColor;
        }

        private void lblSubMonthlyTotal_Click(object sender, EventArgs e)
        {

        }
    }
}
