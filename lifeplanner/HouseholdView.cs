using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace lifeplanner
{
    public partial class HouseholdView : UserControl
    {
        // 現在の家計簿データ
        private HouseholdData householdData = new();

        // データ読み込み中のイベント抑止
        private bool isLoadingHousehold = false;

        // データ読み込み成功フラグ
        private bool isHouseholdLoadSuccessful = false;

        public HouseholdView()
        {
            InitializeComponent();

            // 収支明細の表示設定
            InitializeTransactionAppearance();

            // デザイナー上ではデータを読み込まない
            if (LicenseManager.UsageMode ==
                LicenseUsageMode.Designtime)
            {
                return;
            }

            // 共通デザインの適用
            ApplyHouseholdTheme();

            InitializeHouseholdEvents();

            LoadHousehold();
        }

        /// <summary>
        /// 家計簿画面に共通デザインを適用
        /// </summary>
        private void ApplyHouseholdTheme()
        {
            SuspendLayout();

            try
            {
                // ========================================
                // 背景・基本文字色
                // ========================================

                BackColor = AppTheme.BackgroundColor;
                ForeColor = AppTheme.TextColor;

                panelHeader.BackColor =
                    AppTheme.BackgroundColor;

                panelSummary.BackColor =
                    AppTheme.BackgroundColor;

                panelTransactions.BackColor =
                    AppTheme.BackgroundColor;

                panelTransactionsHeader.BackColor =
                    AppTheme.BackgroundColor;

                panelFooter.BackColor =
                    AppTheme.BackgroundColor;

                panelWalletCard.BackColor =
                    AppTheme.PanelColor;

                panelExpenseCard.BackColor =
                    AppTheme.PanelColor;

                panelHeaderLine.BackColor =
                    AppTheme.AccentColor;


                // ========================================
                // 画面タイトル
                // ========================================

                lblHouseholdTitle.Font = new Font(
                    AppTheme.TitleFontName,
                    AppTheme.TitleFontSize,
                    FontStyle.Bold);

                lblHouseholdTitle.ForeColor =
                    AppTheme.TextColor;

                lblHouseholdSubtitle.Font = new Font(
                    AppTheme.EnglishFontName,
                    AppTheme.SubtitleFontSize);

                lblHouseholdSubtitle.ForeColor =
                    AppTheme.AccentColor;


                // 管理対象年月

                lblHouseholdPeriod.Font = new Font(
                    AppTheme.MainFontName,
                    16F);

                lblHouseholdPeriod.ForeColor =
                    AppTheme.AccentColor;


                // ========================================
                // サマリーカード
                // ========================================

                Label[] summaryTitles =
                {
                    lblWalletTitle,
                    lblExpenseTitle
                };

                foreach (Label label in summaryTitles)
                {
                    label.Font = new Font(
                        AppTheme.MainFontName,
                        AppTheme.CardTitleFontSize,
                        FontStyle.Bold);

                    label.ForeColor =
                        AppTheme.TextColor;
                }


                Label[] summarySubtitles =
                {
                    lblWalletSubtitle,
                    lblExpenseSubtitle
                };

                foreach (Label label in summarySubtitles)
                {
                    label.Font = new Font(
                        AppTheme.EnglishFontName,
                        AppTheme.SubtitleFontSize);

                    label.ForeColor =
                        AppTheme.SubTextColor;
                }


                // 財布残高

                lblWalletBalance.Font = new Font(
                    AppTheme.NumericFontName,
                    AppTheme.AmountFontSize,
                    FontStyle.Bold);

                lblWalletBalance.ForeColor =
                    AppTheme.TextColor;


                // 月間支出

                lblMonthlyExpense.Font = new Font(
                    AppTheme.NumericFontName,
                    AppTheme.AmountFontSize,
                    FontStyle.Bold);

                lblMonthlyExpense.ForeColor =
                    AppTheme.ExpenseColor;


                // ========================================
                // 収支明細タイトル
                // ========================================

                lblTransactionsTitle.Font = new Font(
                    AppTheme.MainFontName,
                    AppTheme.SectionFontSize,
                    FontStyle.Bold);

                lblTransactionsTitle.ForeColor =
                    AppTheme.TextColor;

                lblTransactionsSubtitle.Font = new Font(
                    AppTheme.EnglishFontName,
                    AppTheme.SubtitleFontSize);

                lblTransactionsSubtitle.ForeColor =
                    AppTheme.SubTextColor;


                // ========================================
                // 収支明細テーブル
                // ========================================

                AppTheme.ApplyGridStyle(
                    dgvHouseholdTransactions);


                // 支出列

                colHouseholdExpense.DefaultCellStyle.ForeColor =
                    AppTheme.ExpenseColor;

                colHouseholdExpense.DefaultCellStyle.SelectionForeColor =
                    AppTheme.ExpenseColor;


                // 収入列

                colHouseholdIncome.DefaultCellStyle.ForeColor =
                    AppTheme.IncomeColor;

                colHouseholdIncome.DefaultCellStyle.SelectionForeColor =
                    AppTheme.IncomeColor;


                // ========================================
                // 操作ボタン
                // ========================================

                AppTheme.ApplyButtonStyle(
                    btnWalletAdjustment);

                AppTheme.ApplyButtonStyle(
                    btnHouseholdDelete,
                    isDanger: true);

                AppTheme.ApplyButtonStyle(
                    btnHouseholdHistory);


                // ========================================
                // 明細と操作ボタン間の余白
                // ========================================

                panelTransactions.Padding = new Padding(
                    0,
                    0,
                    0,
                    AppTheme.PanelSpacing);
            }
            finally
            {
                ResumeLayout(true);
            }
        }

        /// <summary>
        /// 収支明細の表示設定
        /// </summary>
        private void InitializeTransactionAppearance()
        {
            dgvHouseholdTransactions.RowTemplate.Height = 36;

            foreach (DataGridViewRow row
                in dgvHouseholdTransactions.Rows)
            {
                row.Height = AppTheme.TableRowHeight;
            }

            colHouseholdExpense.HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            colHouseholdIncome.HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            colHouseholdExpense.HeaderCell.Style.Padding =
                new Padding(8, 0, 8, 0);

            colHouseholdIncome.HeaderCell.Style.Padding =
                new Padding(8, 0, 8, 0);
        }

        /// <summary>
        /// イベントの登録
        /// </summary>
        private void InitializeHouseholdEvents()
        {
            dgvHouseholdTransactions.DefaultValuesNeeded +=
                HouseholdDefaultValuesNeeded;

            dgvHouseholdTransactions.CellValidating +=
                HouseholdCellValidating;

            dgvHouseholdTransactions.CellEndEdit +=
                HouseholdCellEndEdit;

            dgvHouseholdTransactions.CellValueChanged +=
                HouseholdCellValueChanged;

            dgvHouseholdTransactions.CellClick +=
                HouseholdCellClick;

            dgvHouseholdTransactions.UserDeletingRow +=
                HouseholdUserDeletingRow;

            dgvHouseholdTransactions.RowsRemoved +=
                HouseholdRowsRemoved;

            dgvHouseholdTransactions.CurrentCellDirtyStateChanged +=
                HouseholdCurrentCellDirtyStateChanged;
            // 明細削除ボタン
            btnHouseholdDelete.Click += HouseholdDeleteButtonClick;
            // 残高調整ボタン
            btnWalletAdjustment.Click += HouseholdWalletAdjustmentClick;
            // 履歴・支出分析ボタン
            btnHouseholdHistory.Click += HouseholdHistoryButtonClick;
        }

        /// <summary>
        /// 家計簿データの読み込み
        /// </summary>
        private void LoadHousehold()
        {
            isHouseholdLoadSuccessful = false;

            try
            {
                HouseholdData data = HouseholdStorage.Load();

                ValidateLoadedData(data);

                householdData = data;

                ApplyHouseholdData();

                isHouseholdLoadSuccessful = true;

                UpdateHouseholdSummary();
            }
            catch (Exception ex)
            {
                dgvHouseholdTransactions.Enabled = false;

                btnWalletAdjustment.Enabled = false;

                lblWalletBalance.Text = "―";

                lblMonthlyExpense.Text = "―";

                lblHouseholdPeriod.Text = "読込エラー";

                MessageBox.Show(
                    "家計簿データの読み込みに失敗しました。\n\n" +
                    ex.Message +
                    "\n\n既存データを保護するため、" +
                    "家計簿の編集を禁止します。",
                    "読み込みエラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 読み込んだデータの基本チェック
        /// </summary>
        private void ValidateLoadedData(HouseholdData data)
        {
            if (data.Year < 1 || data.Year > 9999 ||
                data.Month < 1 || data.Month > 12)
            {
                throw new InvalidOperationException(
                    "管理対象年月が無効です。");
            }

            // 期首財布残高のチェック
            if (decimal.Truncate(data.OpeningBalance) !=
                data.OpeningBalance)
            {
                throw new InvalidOperationException(
                    "期首財布残高が無効です。");
            }

            if (data.Transactions == null)
            {
                throw new InvalidOperationException(
                    "収支明細が無効です。");
            }

            HashSet<Guid> ids = new();

            foreach (HouseholdTransaction transaction
                in data.Transactions)
            {
                if (transaction == null)
                {
                    throw new InvalidOperationException(
                        "無効な収支明細が存在します。");
                }

                if (transaction.Id == Guid.Empty ||
                    !ids.Add(transaction.Id))
                {
                    throw new InvalidOperationException(
                        "収支明細の識別IDが無効または重複しています。");
                }

                if (transaction.Date.Year != data.Year ||
                    transaction.Date.Month != data.Month)
                {
                    throw new InvalidOperationException(
                        "管理対象月以外の明細が存在します。");
                }

                if (transaction.Expense < 0 ||
                    transaction.Income < 0 ||
                    transaction.Expense > long.MaxValue ||
                    transaction.Income > long.MaxValue ||
                    decimal.Truncate(transaction.Expense) !=
                        transaction.Expense ||
                    decimal.Truncate(transaction.Income) !=
                        transaction.Income)
                {
                    throw new InvalidOperationException(
                        "収支明細の金額が無効です。");
                }

                if (transaction.Expense > 0 &&
                    transaction.Income > 0)
                {
                    throw new InvalidOperationException(
                        "支出と収入が同時に設定されています。");
                }

                // 残高調整額のチェック
                if (decimal.Truncate(transaction.Adjustment) !=
                    transaction.Adjustment)
                {
                    throw new InvalidOperationException(
                        "残高調整額が無効です。");
                }

                // 金額のない明細を禁止
                if (transaction.Expense == 0 &&
                    transaction.Income == 0 &&
                    transaction.Adjustment == 0)
                {
                    throw new InvalidOperationException(
                        "金額が設定されていない明細が存在します。");
                }

                if (transaction.Adjustment != 0 &&
                    (transaction.Expense != 0 ||
                     transaction.Income != 0))
                {
                    throw new InvalidOperationException(
                        "残高調整明細の金額が無効です。");
                }

                if (transaction.Category == null ||
                    !colHouseholdCategory.Items.Contains(
                        transaction.Category))
                {
                    throw new InvalidOperationException(
                        "無効な分類が存在します。");
                }
            }
        }

        /// <summary>
        /// データを画面に反映
        /// </summary>
        private void ApplyHouseholdData()
        {
            isLoadingHousehold = true;

            try
            {
                lblHouseholdPeriod.Text =
                    $"{householdData.Year}年" +
                    $"{householdData.Month}月";

                dgvHouseholdTransactions.Rows.Clear();

                foreach (HouseholdTransaction transaction
                    in householdData.Transactions)
                {
                    int index =
                        dgvHouseholdTransactions.Rows.Add();

                    DataGridViewRow row =
                        dgvHouseholdTransactions.Rows[index];

                    row.Tag = transaction;

                    row.Height = AppTheme.TableRowHeight;

                    row.Cells["colHouseholdDate"].Value =
                        transaction.Date.ToString("M/d");

                    row.Cells["colHouseholdCategory"].Value =
                        transaction.Category;

                    row.Cells["colHouseholdDescription"].Value =
                        transaction.Description;

                    row.Cells["colHouseholdExpense"].Value =
                        transaction.Expense == 0
                            ? ""
                            : transaction.Expense.ToString("N0");

                    row.Cells["colHouseholdIncome"].Value =
                        transaction.Income == 0
                            ? ""
                            : transaction.Income.ToString("N0");

                    row.Cells["colHouseholdMemo"].Value =
                        transaction.Memo;

                    // 残高調整明細は通常の収支と区別する
                    if (transaction.Adjustment != 0)
                    {
                        row.ReadOnly = true;

                        row.Cells["colHouseholdDescription"].Value =
                            $"残高調整 ({transaction.Adjustment:+#,0;-#,0;0}円)";

                        row.DefaultCellStyle.ForeColor =
                        AppTheme.AccentColor;
                    }
                }

                dgvHouseholdTransactions.ClearSelection();
            }
            finally
            {
                isLoadingHousehold = false;
            }
        }

        /// <summary>
        /// 新規行の初期値
        /// </summary>
        private void HouseholdDefaultValuesNeeded(
            object? sender,
            DataGridViewRowEventArgs e)
        {
            DateTime today = DateTime.Today;

            if (today.Year == householdData.Year &&
                today.Month == householdData.Month)
            {
                e.Row.Cells["colHouseholdDate"].Value =
                    today.ToString("M/d");
            }

            e.Row.Cells["colHouseholdCategory"].Value =
                "未分類";

            e.Row.Height = AppTheme.TableRowHeight;
        }

        /// <summary>
        /// 日付の解析
        /// </summary>
        private bool TryParseHouseholdDate(
            string? text,
            out DateTime date)
        {
            date = default;

            if (string.IsNullOrWhiteSpace(text))
            {
                return false;
            }

            text = text.Trim();

            // 年を省略した日付
            if (Regex.IsMatch(text, @"\A[0-9]{1,2}/[0-9]{1,2}\z"))
            {
                text = $"{householdData.Year}/{text}";
            }

            string[] formats =
            {
                "yyyy/M/d",
                "yyyy-M-d"
            };

            if (!DateTime.TryParseExact(
                text,
                formats,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out date))
            {
                return false;
            }

            return date.Year == householdData.Year &&
                   date.Month == householdData.Month;
        }

        /// <summary>
        /// 金額の解析
        /// </summary>
        private bool TryParseHouseholdAmount(
            string? text,
            out decimal amount)
        {
            amount = 0;

            // 空欄は0円として扱う
            if (string.IsNullOrWhiteSpace(text))
            {
                return true;
            }

            text = text.Trim();

            if (!Regex.IsMatch(
                text,
                @"\A(?:[0-9]+|[0-9]{1,3}(?:,[0-9]{3})+)\z"))
            {
                return false;
            }

            if (!long.TryParse(
                text.Replace(",", ""),
                out long parsedAmount))
            {
                return false;
            }

            amount = parsedAmount;

            return true;
        }

        /// <summary>
        /// セル入力チェック
        /// </summary>
        private void HouseholdCellValidating(
            object? sender,
            DataGridViewCellValidatingEventArgs e)
        {
            if (isLoadingHousehold ||
                !isHouseholdLoadSuccessful ||
                e.RowIndex < 0 ||
                e.ColumnIndex < 0)
            {
                return;
            }

            DataGridViewRow row =
                dgvHouseholdTransactions.Rows[e.RowIndex];

            if (row.ReadOnly)
            {
                return;
            }

            string columnName =
                dgvHouseholdTransactions
                    .Columns[e.ColumnIndex].Name;

            string? text =
                Convert.ToString(e.FormattedValue);

            // 日付チェック
            if (columnName == "colHouseholdDate")
            {
                if (!string.IsNullOrWhiteSpace(text) &&
                    !TryParseHouseholdDate(text, out _))
                {
                    e.Cancel = true;

                    MessageBox.Show(
                        $"{householdData.Year}年" +
                        $"{householdData.Month}月の" +
                        "有効な日付を入力してください。\n\n" +
                        "入力例：11/26 または 2026/11/26",
                        "日付入力エラー",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }

                return;
            }

            // 金額列以外はチェック不要
            if (columnName != "colHouseholdExpense" &&
                columnName != "colHouseholdIncome")
            {
                return;
            }

            if (!TryParseHouseholdAmount(text, out decimal amount))
            {
                e.Cancel = true;

                MessageBox.Show(
                    "金額には0以上の整数を入力してください。\n\n" +
                    "入力例：1000 または 1,000",
                    "金額入力エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // 支出と収入の同時入力を禁止
            string otherColumn =
                columnName == "colHouseholdExpense"
                    ? "colHouseholdIncome"
                    : "colHouseholdExpense";

            string? otherText =
                Convert.ToString(row.Cells[otherColumn].Value);

            if (amount > 0 &&
                TryParseHouseholdAmount(
                    otherText, out decimal otherAmount) &&
                otherAmount > 0)
            {
                e.Cancel = true;

                MessageBox.Show(
                    "同じ明細に支出と収入を" +
                    "同時に入力することはできません。",
                    "金額入力エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// 編集終了時の表示整形
        /// </summary>
        private void HouseholdCellEndEdit(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (isLoadingHousehold ||
                !isHouseholdLoadSuccessful ||
                e.RowIndex < 0 ||
                e.ColumnIndex < 0)
            {
                return;
            }

            DataGridViewCell cell =
                dgvHouseholdTransactions
                    .Rows[e.RowIndex].Cells[e.ColumnIndex];

            string columnName =
                dgvHouseholdTransactions
                    .Columns[e.ColumnIndex].Name;

            string? text = Convert.ToString(cell.Value);

            if (columnName == "colHouseholdDate")
            {
                if (TryParseHouseholdDate(text, out DateTime date))
                {
                    cell.Value = date.ToString("M/d");
                }
            }
            else if (columnName == "colHouseholdExpense" ||
                     columnName == "colHouseholdIncome")
            {
                if (TryParseHouseholdAmount(text, out decimal amount))
                {
                    cell.Value = amount == 0
                        ? ""
                        : amount.ToString("N0");
                }
            }

            UpdateHouseholdSummary();
        }

        /// <summary>
        /// セル変更時の再計算
        /// </summary>
        private void HouseholdCellValueChanged(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (isLoadingHousehold ||
                !isHouseholdLoadSuccessful)
            {
                return;
            }

            UpdateHouseholdSummary();
        }

        /// <summary>
        /// 分類プルダウンを1クリックで展開
        /// </summary>
        private void HouseholdCellClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            if (dgvHouseholdTransactions
                .Columns[e.ColumnIndex].Name !=
                "colHouseholdCategory")
            {
                return;
            }

            DataGridViewCell cell =
                dgvHouseholdTransactions
                    .Rows[e.RowIndex].Cells[e.ColumnIndex];

            if (cell.ReadOnly)
            {
                return;
            }

            if (dgvHouseholdTransactions.BeginEdit(true) &&
                dgvHouseholdTransactions.EditingControl
                    is ComboBox comboBox)
            {
                comboBox.DroppedDown = true;
            }
        }

        /// <summary>
        /// 分類変更を即時確定
        /// </summary>
        private void HouseholdCurrentCellDirtyStateChanged(
            object? sender,
            EventArgs e)
        {
            if (dgvHouseholdTransactions.IsCurrentCellDirty &&
                dgvHouseholdTransactions.CurrentCell
                    is DataGridViewComboBoxCell)
            {
                dgvHouseholdTransactions.CommitEdit(
                    DataGridViewDataErrorContexts.Commit);
            }
        }

        /// <summary>
        /// 選択中の収支明細を削除
        /// </summary>
        private void HouseholdDeleteButtonClick(
            object? sender,
            EventArgs e)
        {
            if (!isHouseholdLoadSuccessful)
            {
                return;
            }

            DataGridViewRow? row =
                dgvHouseholdTransactions.CurrentRow;

            // 削除対象が存在しない場合
            if (row == null || row.IsNewRow)
            {
                MessageBox.Show(
                    "削除する収支明細を選択してください。",
                    "明細削除",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            // 残高調整明細の削除を禁止
            if (row.Tag is HouseholdTransaction transaction &&
                transaction.Adjustment != 0)
            {
                MessageBox.Show(
                    "残高調整明細は直接削除できません。",
                    "削除中止",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // 編集内容を確定
            if (!dgvHouseholdTransactions.EndEdit())
            {
                return;
            }

            string description =
                Convert.ToString(
                    row.Cells["colHouseholdDescription"].Value)
                ?? "";

            if (string.IsNullOrWhiteSpace(description))
            {
                description = "内容未設定の明細";
            }

            DialogResult result = MessageBox.Show(
                $"「{description}」を削除しますか？\n\n" +
                "削除した明細は元に戻せません。",
                "明細削除",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (result != DialogResult.Yes)
            {
                return;
            }

            // 選択行を削除
            dgvHouseholdTransactions.Rows.Remove(row);

            // サマリーを再計算
            UpdateHouseholdSummary();
        }

        /// <summary>
        /// 行削除時の確認
        /// </summary>
        private void HouseholdUserDeletingRow(
            object? sender,
            DataGridViewRowCancelEventArgs e)
        {
            if (isLoadingHousehold)
            {
                return;
            }

            // 削除対象行が取得できない場合は削除を中止
            if (e.Row == null)
            {
                e.Cancel = true;
                return;
            }

            if (e.Row.Tag is HouseholdTransaction transaction &&
                transaction.Adjustment != 0)
            {
                e.Cancel = true;

                MessageBox.Show(
                    "残高調整明細は直接削除できません。",
                    "削除中止",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DialogResult result = MessageBox.Show(
                "選択した収支明細を削除しますか？",
                "削除確認",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (result != DialogResult.Yes)
            {
                e.Cancel = true;
            }
        }

        /// <summary>
        /// 行削除後の再計算
        /// </summary>
        private void HouseholdRowsRemoved(
            object? sender,
            DataGridViewRowsRemovedEventArgs e)
        {
            if (!isLoadingHousehold &&
                isHouseholdLoadSuccessful)
            {
                UpdateHouseholdSummary();
            }
        }

        /// <summary>
        /// 財布残高・月間支出の再計算
        /// </summary>
        /// <summary>
        /// 現在の収支明細から集計値を取得
        /// </summary>
        private (decimal WalletBalance, decimal TotalExpense)
            CalculateHouseholdTotals()
        {
            decimal totalExpense = 0;
            decimal totalIncome = 0;
            decimal totalAdjustment = 0;

            foreach (DataGridViewRow row
                in dgvHouseholdTransactions.Rows)
            {
                if (row.IsNewRow)
                {
                    continue;
                }

                // 残高調整明細
                if (row.Tag is HouseholdTransaction transaction &&
                    transaction.Adjustment != 0)
                {
                    totalAdjustment += transaction.Adjustment;
                    continue;
                }

                string? expenseText =
                    Convert.ToString(
                        row.Cells["colHouseholdExpense"].Value);

                string? incomeText =
                    Convert.ToString(
                        row.Cells["colHouseholdIncome"].Value);

                if (TryParseHouseholdAmount(
                    expenseText, out decimal expense))
                {
                    totalExpense += expense;
                }

                if (TryParseHouseholdAmount(
                    incomeText, out decimal income))
                {
                    totalIncome += income;
                }
            }

            decimal walletBalance =
                householdData.OpeningBalance +
                totalIncome -
                totalExpense +
                totalAdjustment;

            return (walletBalance, totalExpense);
        }

        /// <summary>
        /// 財布残高・月間支出の再計算
        /// </summary>
        private void UpdateHouseholdSummary()
        {
            if (isLoadingHousehold ||
                !isHouseholdLoadSuccessful)
            {
                return;
            }

            var totals = CalculateHouseholdTotals();

            lblWalletBalance.Text =
                FormatHouseholdCurrency(totals.WalletBalance);

            lblMonthlyExpense.Text =
                FormatHouseholdCurrency(totals.TotalExpense);

            lblWalletBalance.ForeColor =
                totals.WalletBalance < 0
                   ? AppTheme.ExpenseColor
                   : AppTheme.TextColor;
        }

        /// <summary>
        /// 財布残高の調整
        /// </summary>
        private void HouseholdWalletAdjustmentClick(
            object? sender,
            EventArgs e)
        {
            if (!isHouseholdLoadSuccessful)
            {
                return;
            }

            if (!dgvHouseholdTransactions.EndEdit())
            {
                return;
            }

            DateTime today = DateTime.Today;

            // 管理対象月の確認
            if (today.Year != householdData.Year ||
                today.Month != householdData.Month)
            {
                MessageBox.Show(
                    "管理対象月が現在の年月と一致していません。",
                    "残高調整",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            decimal currentBalance =
                CalculateHouseholdTotals().WalletBalance;

            // 残高入力ダイアログ
            using Form dialog = new Form
            {
                Text = "財布残高の調整",
                ClientSize = new Size(440, 350),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false,
                BackColor = AppTheme.BackgroundColor,
                ForeColor = AppTheme.TextColor,
                Font = new Font(AppTheme.MainFontName, 10F)
            };

            // 日本語タイトル
            Label lblTitle = new Label
            {
                Text = "財布残高の調整",
                Location = new Point(28, 20),
                Size = new Size(384, 34),
                Font = new Font(
                    AppTheme.TitleFontName,
                    16F,
                    FontStyle.Bold),
                ForeColor = AppTheme.TextColor
            };

            // 英語サブタイトル
            Label lblSubtitle = new Label
            {
                Text = "WALLET BALANCE ADJUSTMENT",
                Location = new Point(28, 56),
                Size = new Size(384, 20),
                Font = new Font(
                    AppTheme.EnglishFontName, 9F),
                ForeColor = AppTheme.AccentColor
            };

            // 区切り線
            Panel panelLine = new Panel
            {
                Location = new Point(24, 86),
                Size = new Size(392, 1),
                BackColor = AppTheme.AccentColor
            };

            // 現在残高カード
            Panel panelCurrent = new Panel
            {
                Location = new Point(24, 106),
                Size = new Size(392, 84),
                BackColor = AppTheme.PanelColor
            };

            Label lblCurrentTitle = new Label
            {
                Text = "現在の管理残高",
                Location = new Point(14, 10),
                Size = new Size(364, 24),
                ForeColor = AppTheme.TextColor
            };

            Label lblCurrent = new Label
            {
                Text = FormatHouseholdCurrency(currentBalance),
                Location = new Point(14, 36),
                Size = new Size(364, 38),
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font(
                    AppTheme.NumericFontName,
                    20F,
                    FontStyle.Bold),
                ForeColor = currentBalance < 0
                    ? AppTheme.ExpenseColor
                    : AppTheme.TextColor
            };

            panelCurrent.Controls.Add(lblCurrentTitle);
            panelCurrent.Controls.Add(lblCurrent);

            // 実際の財布残高
            Label lblActual = new Label
            {
                Text = "実際の財布残高",
                Location = new Point(28, 206),
                Size = new Size(384, 24)
            };

            TextBox txtActual = new TextBox
            {
                Location = new Point(24, 232),
                Size = new Size(392, 36),
                Text = Math.Max(0, currentBalance).ToString("N0"),
                TextAlign = HorizontalAlignment.Right,
                BackColor = AppTheme.PanelColor,
                ForeColor = AppTheme.TextColor,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font(
                    AppTheme.NumericFontName, 16F)
            };

            // キャンセルボタン
            Button btnCancel = new Button
            {
                Text = "キャンセル",
                Location = new Point(164, 282),
                Size = new Size(120, 44),
                DialogResult = DialogResult.Cancel
            };

            // 調整ボタン
            Button btnOK = new Button
            {
                Text = "調整",
                Location = new Point(296, 282),
                Size = new Size(120, 44)
            };

            AppTheme.ApplyButtonStyle(btnCancel);
            AppTheme.ApplyButtonStyle(btnOK);

            btnCancel.FlatAppearance.BorderColor =
                Color.FromArgb(48, 53, 60);

            decimal actualBalance = 0;

            btnOK.Click += (s, args) =>
            {
                if (string.IsNullOrWhiteSpace(txtActual.Text) ||
                    !TryParseHouseholdAmount(
                        txtActual.Text, out actualBalance))
                {
                    MessageBox.Show(
                        dialog,
                        "0以上の整数を入力してください。",
                        "入力エラー",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                dialog.DialogResult = DialogResult.OK;
                dialog.Close();
            };

            dialog.Controls.AddRange(new Control[]
{
    lblTitle,
    lblSubtitle,
    panelLine,
    panelCurrent,
    lblActual,
    txtActual,
    btnOK,
    btnCancel
});

            dialog.AcceptButton = btnOK;
            dialog.CancelButton = btnCancel;

            dialog.Shown += (s, args) =>
            {
                txtActual.Focus();
                txtActual.SelectAll();
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            decimal adjustment = actualBalance - currentBalance;

            if (adjustment == 0)
            {
                MessageBox.Show(
                    "財布残高は一致しています。\n調整は不要です。",
                    "残高調整",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            DialogResult result = MessageBox.Show(
                $"現在の残高：{FormatHouseholdCurrency(currentBalance)}\n" +
                $"実際の残高：{FormatHouseholdCurrency(actualBalance)}\n" +
                $"調整額：{adjustment:+#,0;-#,0;0}円\n\n" +
                "財布残高を調整しますか？",
                "残高調整確認",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (result != DialogResult.Yes)
            {
                return;
            }

            HouseholdTransaction transaction = new()
            {
                Date = today,
                Category = "未分類",
                Description = "残高調整",
                Adjustment = adjustment,
                Memo = "実残高との差額調整"
            };

            isLoadingHousehold = true;

            try
            {
                int index = dgvHouseholdTransactions.Rows.Add();

                DataGridViewRow row =
                    dgvHouseholdTransactions.Rows[index];

                row.Tag = transaction;
                row.Height = AppTheme.TableRowHeight;

                row.Cells["colHouseholdDate"].Value =
                    today.ToString("M/d");

                row.Cells["colHouseholdCategory"].Value =
                    transaction.Category;

                row.Cells["colHouseholdDescription"].Value =
                    $"残高調整 ({adjustment:+#,0;-#,0;0}円)";

                row.Cells["colHouseholdMemo"].Value =
                    transaction.Memo;

                row.ReadOnly = true;

                row.DefaultCellStyle.ForeColor =
                AppTheme.AccentColor;

                dgvHouseholdTransactions.ClearSelection();
            }
            finally
            {
                isLoadingHousehold = false;
            }

            UpdateHouseholdSummary();
        }

        /// <summary>
        /// 画面の収支明細から保存用データを生成
        /// </summary>
        private HouseholdData CreateHouseholdSaveData()
        {
            HouseholdData data = new()
            {
                Year = householdData.Year,
                Month = householdData.Month,
                OpeningBalance = householdData.OpeningBalance
            };

            foreach (DataGridViewRow row
                in dgvHouseholdTransactions.Rows)
            {
                if (row.IsNewRow)
                {
                    continue;
                }

                // 残高調整明細は元のデータを維持
                if (row.Tag is HouseholdTransaction adjustment &&
                    adjustment.Adjustment != 0)
                {
                    data.Transactions.Add(adjustment);
                    continue;
                }

                string dateText =
                    Convert.ToString(
                        row.Cells["colHouseholdDate"].Value)
                    ?? "";

                string category =
                    Convert.ToString(
                        row.Cells["colHouseholdCategory"].Value)
                    ?? "";

                string description =
                    Convert.ToString(
                        row.Cells["colHouseholdDescription"].Value)
                    ?? "";

                string expenseText =
                    Convert.ToString(
                        row.Cells["colHouseholdExpense"].Value)
                    ?? "";

                string incomeText =
                    Convert.ToString(
                        row.Cells["colHouseholdIncome"].Value)
                    ?? "";

                string memo =
                    Convert.ToString(
                        row.Cells["colHouseholdMemo"].Value)
                    ?? "";

                // 初期値だけが設定された空行は保存しない
                if (string.IsNullOrWhiteSpace(description) &&
                    string.IsNullOrWhiteSpace(expenseText) &&
                    string.IsNullOrWhiteSpace(incomeText) &&
                    string.IsNullOrWhiteSpace(memo) &&
                    (string.IsNullOrWhiteSpace(category) ||
                     category == "未分類"))
                {
                    continue;
                }

                int rowNumber = row.Index + 1;

                // 日付チェック
                if (!TryParseHouseholdDate(
                    dateText, out DateTime date))
                {
                    throw new InvalidOperationException(
                        $"{rowNumber}行目の日付を確認してください。");
                }

                // 分類の初期値
                if (string.IsNullOrWhiteSpace(category))
                {
                    category = "未分類";
                }

                // 分類チェック
                if (!colHouseholdCategory.Items.Contains(category))
                {
                    throw new InvalidOperationException(
                        $"{rowNumber}行目の分類を確認してください。");
                }

                // 支出金額チェック
                if (!TryParseHouseholdAmount(
                    expenseText, out decimal expense))
                {
                    throw new InvalidOperationException(
                        $"{rowNumber}行目の支出金額を確認してください。");
                }

                // 収入金額チェック
                if (!TryParseHouseholdAmount(
                    incomeText, out decimal income))
                {
                    throw new InvalidOperationException(
                        $"{rowNumber}行目の収入金額を確認してください。");
                }

                // 支出・収入の同時入力を禁止
                if (expense > 0 && income > 0)
                {
                    throw new InvalidOperationException(
                        $"{rowNumber}行目に支出と収入が" +
                        "同時に設定されています。");
                }

                // 金額のない明細を禁止
                if (expense == 0 && income == 0)
                {
                    throw new InvalidOperationException(
                        $"{rowNumber}行目の支出または収入を" +
                        "入力してください。");
                }

                // 既存明細のIDを維持する
                Guid id =
                    row.Tag is HouseholdTransaction existing
                        ? existing.Id
                        : Guid.NewGuid();

                HouseholdTransaction transaction = new()
                {
                    Id = id,
                    Date = date,
                    Category = category,
                    Description = description,
                    Expense = expense,
                    Income = income,
                    Adjustment = 0,
                    Memo = memo
                };

                row.Tag = transaction;

                data.Transactions.Add(transaction);
            }

            // 保存データ全体の整合性チェック
            ValidateLoadedData(data);

            return data;
        }

        /// <summary>
        /// 家計簿データの保存前チェック
        /// </summary>
        public bool ValidateHouseholdForSave()
        {
            if (!isHouseholdLoadSuccessful)
            {
                MessageBox.Show(
                    "家計簿データの読み込みが正常に" +
                    "完了していないため、保存できません。",
                    "保存中止",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            try
            {
                if (!dgvHouseholdTransactions.EndEdit())
                {
                    MessageBox.Show(
                        "収支明細の入力内容を確認してください。",
                        "保存中止",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return false;
                }

                CreateHouseholdSaveData();

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "家計簿データの保存前チェックに" +
                    "失敗しました。\n\n" +
                    ex.Message,
                    "保存中止",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }
        }

        /// <summary>
        /// 家計簿データの保存
        /// </summary>
        public bool SaveHousehold()
        {
            if (!isHouseholdLoadSuccessful)
            {
                return false;
            }

            try
            {
                if (!dgvHouseholdTransactions.EndEdit())
                {
                    MessageBox.Show(
                        "収支明細の入力内容を確認してください。",
                        "保存中止",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return false;
                }

                HouseholdData data =
                    CreateHouseholdSaveData();

                HouseholdStorage.Save(data);

                // 保存成功後に内部データを更新
                householdData = data;

                UpdateHouseholdSummary();

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "家計簿データの保存に失敗しました。\n\n" +
                    ex.Message,
                    "保存エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        /// <summary>
        /// 家計簿履歴・支出分析画面を表示
        /// </summary>
        private void HouseholdHistoryButtonClick(
    object? sender,
    EventArgs e)
        {
            // 読み込みに失敗している場合は分析を禁止
            if (!isHouseholdLoadSuccessful)
            {
                MessageBox.Show(
                    "家計簿データが正常に読み込まれていないため、" +
                    "支出分析を実行できません。",
                    "分析中止",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                // 編集中のセルを確定
                if (!dgvHouseholdTransactions.EndEdit())
                {
                    return;
                }

                // 未保存の明細を含む現在のデータを取得
                HouseholdData currentData =
                    CreateHouseholdSaveData();

                // 現在のデータと整合性チェック処理を渡す
                using HouseholdHistoryForm historyForm =
                    new HouseholdHistoryForm(
                        currentData,
                        ValidateLoadedData);

                historyForm.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "履歴・支出分析画面を開けませんでした。\n\n" +
                    ex.Message,
                    "分析エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// 管理対象月を確認し、必要に応じて月次繰越を行う
        /// </summary>
        public void CheckMonthlyRollover()
        {
            // 読み込みに失敗している場合は処理しない
            if (!isHouseholdLoadSuccessful)
            {
                return;
            }

            DateTime today = DateTime.Today;

            DateTime currentPeriod = new DateTime(
                householdData.Year,
                householdData.Month,
                1);

            DateTime targetPeriod = new DateTime(
                today.Year,
                today.Month,
                1);

            // 同じ年月の場合は処理不要
            if (currentPeriod == targetPeriod)
            {
                return;
            }

            // 過去の年月への繰越を禁止
            if (currentPeriod > targetPeriod)
            {
                MessageBox.Show(
                    "管理対象月が現在の年月より先になっています。\n\n" +
                    "パソコンの日付設定を確認してください。",
                    "管理年月の確認",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                // 編集中のセルを確定
                if (!dgvHouseholdTransactions.EndEdit())
                {
                    return;
                }

                // 現在の明細から保存用データを作成
                HouseholdData currentData =
                    CreateHouseholdSaveData();

                // 現在の財布残高を取得
                var totals = CalculateHouseholdTotals();

                decimal closingBalance =
                    totals.WalletBalance;

                // 繰越確認
                DialogResult result = MessageBox.Show(
                    "管理対象月が変わりました。\n\n" +
                    $"現在：{currentPeriod:yyyy年M月}\n" +
                    $"繰越先：{targetPeriod:yyyy年M月}\n\n" +
                    $"繰越残高：{FormatHouseholdCurrency(closingBalance)}\n\n" +
                    "現在の収支明細を履歴として保存し、\n" +
                    "財布残高を新しい月へ引き継ぎます。\n\n" +
                    "未保存の収支明細も保存対象となります。\n\n" +
                    "月次繰越を実行しますか？",
                    "月次繰越確認",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2);

                if (result != DialogResult.Yes)
                {
                    return;
                }

                // 新しい月の家計簿データを作成
                HouseholdData nextData = new()
                {
                    Year = targetPeriod.Year,
                    Month = targetPeriod.Month,
                    OpeningBalance = closingBalance
                };

                // 新しいデータの整合性チェック
                ValidateLoadedData(nextData);

                // 履歴保存と新しい月の保存
                HouseholdStorage.Rollover(
                    currentData,
                    nextData);

                // 保存成功後に内部データを更新
                householdData = nextData;

                // 画面を更新
                ApplyHouseholdData();

                // 財布残高・月間支出を再計算
                UpdateHouseholdSummary();

                MessageBox.Show(
                    $"{targetPeriod:yyyy年M月}への" +
                    "繰越が完了しました。\n\n" +
                    $"財布残高：{FormatHouseholdCurrency(closingBalance)}",
                    "月次繰越完了",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "家計簿の月次繰越処理中にエラーが発生しました。\n\n" +
                    ex.Message,
                    "月次繰越エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 金額の表示形式
        /// </summary>
        private string FormatHouseholdCurrency(decimal amount)
        {
            return amount < 0
                ? $"-¥{Math.Abs(amount):N0}"
                : $"¥{amount:N0}";
        }

        // デザイナーから登録済みのイベント
        private void dgvHouseholdTransactions_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
        }
    }
}