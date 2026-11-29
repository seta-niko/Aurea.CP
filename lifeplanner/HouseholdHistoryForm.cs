using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;

namespace lifeplanner
{
    public partial class HouseholdHistoryForm : Form
    {
        // ========================================
        // 共通配色
        // ========================================

        private static readonly Color BackgroundColor =
            AppTheme.BackgroundColor;

        private static readonly Color CardColor =
            AppTheme.PanelColor;

        private static readonly Color TextColor =
            AppTheme.TextColor;

        private static readonly Color SubTextColor =
            AppTheme.SubTextColor;

        private static readonly Color AccentColor =
            AppTheme.AccentColor;

        private static readonly Color ExpenseColor =
            AppTheme.ExpenseColor;

        private static readonly Color IncomeColor =
            AppTheme.IncomeColor;

        private static readonly Color BorderColor =
            AppTheme.BorderColor;


        // ========================================
        // 動的生成コントロール
        // ========================================

        private Label lblOpeningBalance = null!;
        private Label lblTotalIncome = null!;
        private Label lblTotalExpense = null!;
        private Label lblTotalAdjustment = null!;
        private Label lblClosingBalance = null!;

        private Label lblClosingBalanceTitle = null!;

        private DataGridView dgvCategorySummary = null!;
        private DataGridView dgvHistoryTransactions = null!;

        private Panel pnlChartCanvas = null!;

        private Button btnHistoryClose = null!;
        // 現在の家計簿データ
        private HouseholdData? currentHouseholdData;

        // データ整合性チェック処理
        private Action<HouseholdData>? validateHouseholdData;

        // 年月選択肢の初期化中フラグ
        private bool isInitializingPeriods = false;

        // 分類別集計結果
        private List<CategoryExpenseData> categoryExpenses = new();


        /// <summary>
        /// 年月選択用データ
        /// </summary>
        private sealed class HistoryPeriodItem
        {
            public DateTime Period { get; set; }

            public bool IsCurrent { get; set; }

            public override string ToString()
            {
                return IsCurrent
                    ? $"{Period:yyyy年M月}（現在）"
                    : $"{Period:yyyy年M月}";
            }
        }


        /// <summary>
        /// 分類別支出集計データ
        /// </summary>
        private sealed class CategoryExpenseData
        {
            public string Category { get; set; } = "";

            public decimal Expense { get; set; }

            public decimal Ratio { get; set; }
        }

        // ========================================
        // コンストラクター
        // ========================================

        public HouseholdHistoryForm()
        {
            InitializeComponent();

            // デザイナー上では動的生成を行わない
            if (LicenseManager.UsageMode ==
                LicenseUsageMode.Designtime)
            {
                return;
            }

            InitializeHistoryLayout();
        }

        /// <summary>
        /// 家計簿データを受け取って分析画面を生成
        /// </summary>
        public HouseholdHistoryForm(
            HouseholdData currentData,
            Action<HouseholdData> validateData)
            : this()
        {
            currentHouseholdData = currentData;

            validateHouseholdData = validateData;

            // 年月変更時のイベント
            cmbHistoryPeriod.SelectedIndexChanged +=
                HistoryPeriodChanged;

            // グラフ領域のサイズ変更時に再描画
            pnlChartCanvas.Resize +=
                (s, e) => pnlChartCanvas.Invalidate();

            // 横棒グラフの描画イベント
            pnlChartCanvas.Paint +=
                DrawCategoryChart;

            // フォーム表示時に年月一覧を取得
            Shown += (s, e) => InitializeHistoryPeriods();
        }

        private void InitializeHistoryLayout()
        {
            SuspendLayout();

            try
            {
                BackColor = BackgroundColor;
                ForeColor = TextColor;

                // 画面外周余白
                tlpHistoryMain.Padding =
                    new Padding(AppTheme.PagePadding);

                // ヘッダーの表示領域を確保
                tlpHistoryMain.RowStyles[0].Height = 120;

                // フッターの表示領域を確保
                tlpHistoryMain.RowStyles[4].Height =
                    AppTheme.LargeButtonHeight;

                pnlHistoryAnalysis.AutoSize = false;

                ApplyHistoryHeaderTheme();

                InitializeSummaryCards();
                InitializeAnalysisArea();
                InitializeDetailsArea();
                InitializeFooter();
            }
            finally
            {
                ResumeLayout(true);
            }
        }

        // ========================================
        // 画面全体の初期化
        // ========================================

        /// <summary>
        /// 履歴画面のヘッダーに共通デザインを適用
        /// </summary>
        private void ApplyHistoryHeaderTheme()
        {
            // 画面タイトル
            lblHistoryTitle.Font = new Font(
                AppTheme.TitleFontName,
                AppTheme.TitleFontSize,
                FontStyle.Bold);

            lblHistoryTitle.ForeColor = TextColor;


            // 英語副題
            lblHistorySubtitle.Font = new Font(
                AppTheme.EnglishFontName,
                AppTheme.SubtitleFontSize);

            lblHistorySubtitle.ForeColor = AccentColor;

            lblHistorySubtitle.Location =
                new Point(
                    2,
                    lblHistoryTitle.Bottom + 2);


            // 対象年月ラベル
            lblHistoryPeriodTitle.Font = new Font(
                AppTheme.MainFontName,
                AppTheme.NormalFontSize);

            lblHistoryPeriodTitle.ForeColor = SubTextColor;

            lblHistoryPeriodTitle.Location =
                new Point(
                    0,
                    lblHistorySubtitle.Bottom + 12);


            // 対象年月プルダウン
            AppTheme.ApplyComboBoxStyle(cmbHistoryPeriod);

            cmbHistoryPeriod.Location =
                new Point(
                    lblHistoryPeriodTitle.Right + 16,
                    lblHistoryPeriodTitle.Top - 4);

            cmbHistoryPeriod.Width = 240;
        }


        // ========================================
        // サマリーカード
        // ========================================

        private void InitializeSummaryCards()
        {
            lblOpeningBalance = CreateSummaryCard(
                pnlOpeningBalance,
                "期首残高",
                TextColor,
                out _);

            lblTotalIncome = CreateSummaryCard(
                pnlTotalIncome,
                "月間収入",
                IncomeColor,
                out _);

            lblTotalExpense = CreateSummaryCard(
                pnlTotalExpense,
                "月間支出",
                ExpenseColor,
                out _);

            lblTotalAdjustment = CreateSummaryCard(
                pnlTotalAdjustment,
                "残高調整",
                TextColor,
                out _);

            lblClosingBalance = CreateSummaryCard(
                pnlClosingBalance,
                "現在残高",
                TextColor,
                out lblClosingBalanceTitle);
        }


        private Label CreateSummaryCard(
    Panel panel,
    string title,
    Color amountColor,
    out Label titleLabel)
        {
            panel.BackColor = CardColor;

            titleLabel = new Label
            {
                Text = title,
                AutoSize = true,
                Location = new Point(12, 12),

                Font = new Font(
                    AppTheme.MainFontName,
                    AppTheme.CardTitleFontSize,
                    FontStyle.Bold),

                ForeColor = TextColor
            };

            Label amountLabel = new Label
            {
                Text = "¥0",
                AutoSize = false,

                Location = new Point(12, 38),

                Size = new Size(
                    Math.Max(1, panel.ClientSize.Width - 24),
                    45),

                Anchor = AnchorStyles.Top |
                         AnchorStyles.Left |
                         AnchorStyles.Right,

                Font = new Font(
                    AppTheme.NumericFontName,
                    AppTheme.AmountFontSize - 4F,
                    FontStyle.Bold),

                ForeColor = amountColor,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };

            panel.Controls.Add(titleLabel);
            panel.Controls.Add(amountLabel);

            return amountLabel;
        }


        // ========================================
        // 分類別集計・グラフ領域
        // ========================================

        private void InitializeAnalysisArea()
        {
            TableLayoutPanel layout = new()
            {
                Name = "tlpHistoryAnalysis",
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0),
                Padding = new Padding(0),
                GrowStyle = TableLayoutPanelGrowStyle.FixedSize
            };

            layout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 40F));

            layout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 60F));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));


            // 分類別集計パネル
            Panel categoryPanel = new()
            {
                Name = "pnlCategorySummary",
                Dock = DockStyle.Fill,
                BackColor = CardColor,
                Margin = new Padding(4)
            };

            dgvCategorySummary =
                CreateHistoryGrid("dgvCategorySummary");

            dgvCategorySummary.Columns.Add(
                CreateTextColumn(
                    "colCategoryName",
                    "分類",
                    45));

            dgvCategorySummary.Columns.Add(
                CreateTextColumn(
                    "colCategoryExpense",
                    "支出金額",
                    35,
                    true));

            dgvCategorySummary.Columns.Add(
                CreateTextColumn(
                    "colCategoryRatio",
                    "構成比",
                    20,
                    true));

            categoryPanel.Controls.Add(dgvCategorySummary);

            categoryPanel.Controls.Add(
                CreateSectionTitle("分類別支出"));


            // グラフパネル
            Panel chartPanel = new()
            {
                Name = "pnlCategoryChart",
                Dock = DockStyle.Fill,
                BackColor = CardColor,
                Margin = new Padding(4)
            };

            pnlChartCanvas = new Panel
            {
                Name = "pnlChartCanvas",
                Dock = DockStyle.Fill,
                BackColor = CardColor,

                Font = new Font(
        AppTheme.MainFontName,
        AppTheme.NormalFontSize),

                AutoScroll = true
            };

            chartPanel.Controls.Add(pnlChartCanvas);

            chartPanel.Controls.Add(
                CreateSectionTitle("分類別支出グラフ"));


            // 左右のパネルを配置
            layout.Controls.Add(categoryPanel, 0, 0);
            layout.Controls.Add(chartPanel, 1, 0);

            pnlHistoryAnalysis.Controls.Add(layout);
        }


        // ========================================
        // 収支明細領域
        // ========================================

        private void InitializeDetailsArea()
        {
            dgvHistoryTransactions =
                CreateHistoryGrid("dgvHistoryTransactions");

            dgvHistoryTransactions.Columns.Add(
                CreateTextColumn(
                    "colHistoryDate",
                    "日付",
                    10));

            dgvHistoryTransactions.Columns.Add(
                CreateTextColumn(
                    "colHistoryCategory",
                    "分類",
                    15));

            dgvHistoryTransactions.Columns.Add(
                CreateTextColumn(
                    "colHistoryDescription",
                    "内容",
                    25));

            dgvHistoryTransactions.Columns.Add(
                CreateTextColumn(
                    "colHistoryExpense",
                    "支出",
                    12,
                    true));

            dgvHistoryTransactions.Columns.Add(
                CreateTextColumn(
                    "colHistoryIncome",
                    "収入",
                    12,
                    true));

            dgvHistoryTransactions.Columns.Add(
                CreateTextColumn(
                    "colHistoryAdjustment",
                    "残高調整",
                    12,
                    true));

            dgvHistoryTransactions.Columns.Add(
                CreateTextColumn(
                    "colHistoryMemo",
                    "メモ",
                    24));

            pnlHistoryDetails.Controls.Add(
                dgvHistoryTransactions);

            pnlHistoryDetails.Controls.Add(
                CreateSectionTitle("収支明細"));
        }


        // ========================================
        // フッター領域
        // ========================================

        private void InitializeFooter()
        {
            btnHistoryClose = new Button
            {
                Name = "btnHistoryClose",
                Text = "閉じる",
                Dock = DockStyle.Right,
                Width = 140
            };

            // 共通ボタンスタイル
            AppTheme.ApplyButtonStyle(btnHistoryClose);

            btnHistoryClose.Click += (s, e) => Close();

            pnlHistoryFooter.Controls.Add(btnHistoryClose);

            // Escキーでも閉じられるようにする
            CancelButton = btnHistoryClose;
        }


        // ========================================
        // 共通：セクションタイトル生成
        // ========================================

        private Label CreateSectionTitle(string title)
        {
            return new Label
            {
                Text = title,
                Dock = DockStyle.Top,

                Height = AppTheme.TableHeaderHeight,

                Padding = new Padding(10, 0, 0, 0),

                Font = new Font(
                    AppTheme.MainFontName,
                    AppTheme.SectionFontSize,
                    FontStyle.Bold),

                ForeColor = TextColor,

                TextAlign = ContentAlignment.MiddleLeft
            };
        }


        // ========================================
        // 共通：DataGridView生成
        // ========================================

        private DataGridView CreateHistoryGrid(string name)
        {
            DataGridView grid = new()
            {
                Name = name,
                Dock = DockStyle.Fill,

                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,

                ReadOnly = true,
                RowHeadersVisible = false,
                MultiSelect = false,

                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,

                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,

                ColumnHeadersHeightSizeMode =
                    DataGridViewColumnHeadersHeightSizeMode
                    .DisableResizing
            };

            // 共通テーブルスタイル
            AppTheme.ApplyGridStyle(grid);

            return grid;
        }


        // ========================================
        // 共通：DataGridView列生成
        // ========================================

        private DataGridViewTextBoxColumn CreateTextColumn(
            string name,
            string header,
            float fillWeight,
            bool rightAlign = false)
        {
            DataGridViewTextBoxColumn column = new()
            {
                Name = name,
                HeaderText = header,
                FillWeight = fillWeight,
                ReadOnly = true,

                SortMode =
                    DataGridViewColumnSortMode.NotSortable
            };

            if (rightAlign)
            {
                column.DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;
            }

            return column;
        }
        /// <summary>
        /// 年月選択欄の初期化
        /// </summary>
        private void InitializeHistoryPeriods()
        {
            if (currentHouseholdData == null)
            {
                return;
            }

            isInitializingPeriods = true;

            try
            {
                cmbHistoryPeriod.Items.Clear();

                DateTime currentPeriod = new DateTime(
                    currentHouseholdData.Year,
                    currentHouseholdData.Month,
                    1);

                // 現在の管理対象月
                cmbHistoryPeriod.Items.Add(
                    new HistoryPeriodItem
                    {
                        Period = currentPeriod,
                        IsCurrent = true
                    });

                // 保存されている履歴
                try
                {
                    foreach (DateTime period
                        in HouseholdStorage.GetHistoryPeriods())
                    {
                        // 現在の管理月との重複を防止
                        if (period == currentPeriod)
                        {
                            continue;
                        }

                        cmbHistoryPeriod.Items.Add(
                            new HistoryPeriodItem
                            {
                                Period = period,
                                IsCurrent = false
                            });
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        this,
                        "履歴一覧の取得に失敗しました。\n\n" +
                        ex.Message +
                        "\n\n現在の家計簿データのみ表示します。",
                        "履歴読み込みエラー",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }

                cmbHistoryPeriod.SelectedIndex = 0;
            }
            finally
            {
                isInitializingPeriods = false;
            }

            DisplaySelectedPeriod();
        }


        /// <summary>
        /// 年月選択変更時の処理
        /// </summary>
        private void HistoryPeriodChanged(
            object? sender,
            EventArgs e)
        {
            if (isInitializingPeriods)
            {
                return;
            }

            DisplaySelectedPeriod();
        }


        /// <summary>
        /// 選択された年月のデータを表示
        /// </summary>
        private void DisplaySelectedPeriod()
        {
            if (cmbHistoryPeriod.SelectedItem
                is not HistoryPeriodItem item)
            {
                return;
            }

            try
            {
                HouseholdData data;

                if (item.IsCurrent)
                {
                    data = currentHouseholdData
                        ?? throw new InvalidOperationException(
                            "現在の家計簿データがありません。");
                }
                else
                {
                    data = HouseholdStorage.LoadHistory(
                        item.Period.Year,
                        item.Period.Month);
                }

                // 既存の家計簿データチェックを再利用
                validateHouseholdData?.Invoke(data);

                // 各領域へデータを反映
                DisplaySummary(data, item.IsCurrent);

                DisplayCategoryExpenses(data);

                DisplayTransactions(data);
            }
            catch (Exception ex)
            {
                // 以前の年月の表示が残らないようにする
                ClearHistoryDisplay();

                MessageBox.Show(
                    this,
                    "選択した年月のデータを表示できませんでした。\n\n" +
                    ex.Message,
                    "分析エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        /// <summary>
        /// 読み込み失敗時に表示内容をクリア
        /// </summary>
        private void ClearHistoryDisplay()
        {
            lblOpeningBalance.Text = "―";
            lblTotalIncome.Text = "―";
            lblTotalExpense.Text = "―";
            lblTotalAdjustment.Text = "―";
            lblClosingBalance.Text = "―";

            lblClosingBalanceTitle.Text = "残高";

            dgvCategorySummary.Rows.Clear();

            dgvHistoryTransactions.Rows.Clear();

            categoryExpenses.Clear();

            pnlChartCanvas.AutoScrollMinSize = Size.Empty;

            pnlChartCanvas.Invalidate();
        }

        /// <summary>
        /// 月別収支サマリーを表示
        /// </summary>
        private void DisplaySummary(
            HouseholdData data,
            bool isCurrent)
        {
            lblOpeningBalance.Text =
                FormatCurrency(data.OpeningBalance);

            lblTotalIncome.Text =
                FormatCurrency(data.TotalIncome);

            lblTotalExpense.Text =
                FormatCurrency(data.TotalExpense);

            lblTotalAdjustment.Text =
                FormatCurrency(data.TotalAdjustment);

            lblClosingBalance.Text =
                FormatCurrency(data.WalletBalance);

            // 現在月と履歴月で名称を切り替える
            lblClosingBalanceTitle.Text =
                isCurrent ? "現在残高" : "期末残高";

            lblOpeningBalance.ForeColor =
                data.OpeningBalance < 0
                    ? ExpenseColor
                    : TextColor;

            lblTotalAdjustment.ForeColor =
                data.TotalAdjustment < 0
                    ? ExpenseColor
                    : data.TotalAdjustment > 0
                        ? IncomeColor
                        : TextColor;

            lblClosingBalance.ForeColor =
                data.WalletBalance < 0
                    ? ExpenseColor
                    : TextColor;
        }


        /// <summary>
        /// 通貨表示形式
        /// </summary>
        private string FormatCurrency(decimal amount)
        {
            return amount < 0
                ? $"-¥{Math.Abs(amount):N0}"
                : $"¥{amount:N0}";
        }

        /// <summary>
        /// 分類別支出を集計して表示
        /// </summary>
        private void DisplayCategoryExpenses(
            HouseholdData data)
        {
            decimal totalExpense = data.TotalExpense;

            // 支出のある明細だけを分類別に集計
            categoryExpenses = data.Transactions
                .Where(transaction => transaction.Expense > 0)
                .GroupBy(transaction => transaction.Category)
                .Select(group =>
                {
                    decimal expense = group.Sum(
                        transaction => transaction.Expense);

                    return new CategoryExpenseData
                    {
                        Category = group.Key,

                        Expense = expense,

                        Ratio = totalExpense > 0
                            ? expense / totalExpense * 100m
                            : 0
                    };
                })
                .OrderByDescending(item => item.Expense)
                .ThenBy(item => item.Category)
                .ToList();

            dgvCategorySummary.Rows.Clear();

            foreach (CategoryExpenseData item
                in categoryExpenses)
            {
                dgvCategorySummary.Rows.Add(
                    item.Category,
                    FormatCurrency(item.Expense),
                    $"{item.Ratio:F1}%");
            }

            dgvCategorySummary.ClearSelection();

            // グラフのスクロール領域を設定
            pnlChartCanvas.AutoScrollPosition = Point.Empty;

            pnlChartCanvas.AutoScrollMinSize =
                categoryExpenses.Count == 0
                    ? Size.Empty
                    : new Size(
                        0,
                        categoryExpenses.Count * 46 + 20);

            // グラフを再描画
            pnlChartCanvas.Invalidate();
        }

        /// <summary>
        /// 分類別支出の横棒グラフを描画
        /// </summary>
        private void DrawCategoryChart(
            object? sender,
            PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;

            // 支出データがない場合
            if (categoryExpenses.Count == 0)
            {
                string message =
                    lblTotalExpense.Text == "―"
                        ? "データを表示できません"
                        : "支出データがありません";

                TextRenderer.DrawText(
                    graphics,
                    message,
                    pnlChartCanvas.Font,
                    pnlChartCanvas.ClientRectangle,
                    SubTextColor,
                    TextFormatFlags.HorizontalCenter |
                    TextFormatFlags.VerticalCenter);

                return;
            }

            const int leftMargin = 12;
            const int topMargin = 10;
            const int rowHeight = 46;
            const int barHeight = 12;

            int availableWidth =
                pnlChartCanvas.ClientSize.Width -
                leftMargin * 2;

            if (availableWidth <= 0)
            {
                return;
            }

            int scrollOffset =
                pnlChartCanvas.AutoScrollPosition.Y;

            using SolidBrush barBrush =
                new SolidBrush(AccentColor);

            using SolidBrush trackBrush =
                new SolidBrush(BorderColor);

            using Font chartFont =
    new Font(
        AppTheme.MainFontName,
        AppTheme.NormalFontSize);

            using Font amountFont =
                new Font(
                    AppTheme.NumericFontName,
                    AppTheme.NormalFontSize,
                    FontStyle.Bold);

            for (int i = 0;
                i < categoryExpenses.Count;
                i++)
            {
                CategoryExpenseData item =
                    categoryExpenses[i];

                int y =
                    topMargin +
                    i * rowHeight +
                    scrollOffset;

                string amountText =
                    $"{FormatCurrency(item.Expense)} " +
                    $"({item.Ratio:F1}%)";

                // 金額表示に必要な横幅
                int amountWidth =
                    TextRenderer.MeasureText(
                        amountText,
                        amountFont).Width;

                amountWidth = Math.Min(
                    amountWidth,
                    availableWidth);

                int categoryWidth = Math.Max(
                    0,
                    availableWidth - amountWidth - 8);

                // 分類名
                TextRenderer.DrawText(
                    graphics,
                    item.Category,
                    chartFont,
                    new Rectangle(
                        leftMargin,
                        y,
                        categoryWidth,
                        22),
                    TextColor,
                    TextFormatFlags.Left |
                    TextFormatFlags.VerticalCenter |
                    TextFormatFlags.SingleLine |
                    TextFormatFlags.EndEllipsis);

                // 金額と構成比
                TextRenderer.DrawText(
                    graphics,
                    amountText,
                    amountFont,
                    new Rectangle(
                        leftMargin +
                            availableWidth -
                            amountWidth,
                        y,
                        amountWidth,
                        22),
                    TextColor,
                    TextFormatFlags.Right |
                    TextFormatFlags.VerticalCenter |
                    TextFormatFlags.SingleLine |
                    TextFormatFlags.EndEllipsis);

                // グラフの背景
                graphics.FillRectangle(
                    trackBrush,
                    leftMargin,
                    y + 26,
                    availableWidth,
                    barHeight);

                // 構成比に応じた棒の長さ
                int barWidth = (int)Math.Round(
                    availableWidth *
                    (double)(item.Ratio / 100m));

                barWidth = Math.Clamp(
                    barWidth,
                    0,
                    availableWidth);

                if (barWidth > 0)
                {
                    graphics.FillRectangle(
                        barBrush,
                        leftMargin,
                        y + 26,
                        barWidth,
                        barHeight);
                }
            }
        }

        /// <summary>
        /// 選択された年月の収支明細を表示
        /// </summary>
        private void DisplayTransactions(
    HouseholdData data)
        {
            dgvHistoryTransactions.Rows.Clear();

            foreach (HouseholdTransaction transaction
                in data.Transactions)
            {
                int index =
                    dgvHistoryTransactions.Rows.Add(
                        transaction.Date.ToString("M/d"),

                        transaction.Category,

                        transaction.Description,

                        transaction.Expense == 0
                            ? ""
                            : transaction.Expense.ToString("N0"),

                        transaction.Income == 0
                            ? ""
                            : transaction.Income.ToString("N0"),

                        transaction.Adjustment == 0
                            ? ""
                            : transaction.Adjustment.ToString(
                                "+#,0;-#,0;0"),

                        transaction.Memo);

                DataGridViewRow row =
                    dgvHistoryTransactions.Rows[index];

                // 支出の文字色
                row.Cells["colHistoryExpense"]
                    .Style.ForeColor = ExpenseColor;

                row.Cells["colHistoryExpense"]
                    .Style.SelectionForeColor = ExpenseColor;


                // 収入の文字色
                row.Cells["colHistoryIncome"]
                    .Style.ForeColor = IncomeColor;

                row.Cells["colHistoryIncome"]
                    .Style.SelectionForeColor = IncomeColor;


                // 残高調整明細
                if (transaction.Adjustment != 0)
                {
                    row.DefaultCellStyle.ForeColor =
                        AccentColor;

                    row.DefaultCellStyle.SelectionForeColor =
                        AccentColor;

                    Color adjustmentColor =
                        transaction.Adjustment < 0
                            ? ExpenseColor
                            : IncomeColor;

                    row.Cells["colHistoryAdjustment"]
                        .Style.ForeColor = adjustmentColor;

                    row.Cells["colHistoryAdjustment"]
                        .Style.SelectionForeColor = adjustmentColor;
                }
            }

            dgvHistoryTransactions.ClearSelection();
        }

    }


}