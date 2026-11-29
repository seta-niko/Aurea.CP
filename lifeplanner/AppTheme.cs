using System.Drawing;
using System.Windows.Forms;

namespace lifeplanner
{
    /// <summary>
    /// アプリケーション共通デザイン設定
    /// </summary>
    public static class AppTheme
    {
        // ========================================
        // 共通カラー
        // ========================================

        // メイン背景
        public static readonly Color BackgroundColor =
            Color.FromArgb(18, 20, 23);

        // カード・パネル背景
        public static readonly Color PanelColor =
            Color.FromArgb(30, 34, 40);

        // 罫線・区切り線
        public static readonly Color BorderColor =
            Color.FromArgb(48, 53, 60);

        // メイン文字
        public static readonly Color TextColor =
            Color.FromArgb(241, 245, 249);

        // 補助文字
        public static readonly Color SubTextColor =
            Color.FromArgb(148, 163, 184);

        // アクセント（ゴールド）
        public static readonly Color AccentColor =
            Color.FromArgb(212, 175, 55);


        // ========================================
        // 金額・状態表示カラー
        // ========================================

        // 収入（ミントグリーン）
        public static readonly Color IncomeColor =
            Color.FromArgb(52, 211, 153);

        // 支出・負の残高（コーラルピンク）
        public static readonly Color ExpenseColor =
            Color.FromArgb(251, 113, 133);

        // 削除・重大な警告
        public static readonly Color DangerColor =
            Color.FromArgb(220, 100, 100);

        // 注意・確認
        public static readonly Color WarningColor =
            Color.FromArgb(251, 191, 36);


        // ========================================
        // 操作・選択状態カラー
        // ========================================

        // テーブル交互行
        public static readonly Color AlternateRowColor =
            Color.FromArgb(24, 27, 31);

        // 選択状態
        public static readonly Color SelectionColor =
            Color.FromArgb(55, 65, 81);

        // マウスホバー
        public static readonly Color HoverColor =
            Color.FromArgb(42, 47, 54);

        // 無効状態の文字
        public static readonly Color DisabledTextColor =
            Color.FromArgb(100, 116, 139);


        // ========================================
        // 共通フォント名
        // ========================================

        public const string MainFontName =
            "Meiryo UI";

        public const string TitleFontName =
            MainFontName;

        public const string NumericFontName =
           "Segoe UI Semibold";

        public const string EnglishFontName =
            "Segoe UI";


        // ========================================
        // 共通フォントサイズ
        // ========================================

        public const float TitleFontSize = 24F;

        public const float SubtitleFontSize = 9F;

        public const float SectionFontSize = 14F;

        public const float CardTitleFontSize = 12F;

        public const float NormalFontSize = 10F;

        public const float AmountFontSize = 26F;

        public const float TableFontSize = 10F;

        public const float ButtonFontSize = 11F;

        public const float SmallFontSize = 9F;


        // ========================================
        // 共通レイアウトサイズ
        // ========================================

        // 画面外周余白
        public const int PagePadding = 24;

        // パネル間余白
        public const int PanelSpacing = 16;

        // コントロール間余白
        public const int ControlSpacing = 12;

        // テーブル行高
        public const int TableRowHeight = 36;

        // テーブルヘッダー高
        public const int TableHeaderHeight = 40;

        // 標準ボタン高
        public const int ButtonHeight = 44;

        // 大型ボタン高
        public const int LargeButtonHeight = 56;

        // 罫線幅
        public const int BorderWidth = 1;
        // ========================================
        // 共通ボタンスタイル
        // ========================================

        /// <summary>
        /// ボタンに共通デザインを適用
        /// </summary>
        public static void ApplyButtonStyle(
            Button button,
            bool isDanger = false)
        {
            Color borderColor = isDanger
                ? DangerColor
                : AccentColor;

            button.Font = new Font(
                MainFontName,
                ButtonFontSize,
                FontStyle.Regular);

            button.BackColor = PanelColor;

            button.ForeColor = isDanger
                ? DangerColor
                : TextColor;

            button.FlatStyle = FlatStyle.Flat;

            button.FlatAppearance.BorderSize = BorderWidth;
            button.FlatAppearance.BorderColor = borderColor;
            button.FlatAppearance.MouseOverBackColor = HoverColor;
            button.FlatAppearance.MouseDownBackColor = SelectionColor;

            button.UseVisualStyleBackColor = false;
            button.Cursor = Cursors.Hand;
        }


        // ========================================
        // 共通テーブルスタイル
        // ========================================

        /// <summary>
        /// DataGridViewに共通デザインを適用
        /// </summary>
        public static void ApplyGridStyle(DataGridView grid)
        {
            grid.BackgroundColor = BackgroundColor;
            grid.GridColor = BorderColor;

            grid.BorderStyle = BorderStyle.None;

            grid.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            grid.EnableHeadersVisualStyles = false;

            grid.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.None;


            // ヘッダー

            grid.ColumnHeadersDefaultCellStyle.Font =
                new Font(
                    MainFontName,
                    TableFontSize,
                    FontStyle.Bold);

            grid.ColumnHeadersDefaultCellStyle.BackColor =
                PanelColor;

            grid.ColumnHeadersDefaultCellStyle.ForeColor =
                AccentColor;

            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                PanelColor;

            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                AccentColor;

            grid.ColumnHeadersHeight = TableHeaderHeight;


            // 通常行

            grid.DefaultCellStyle.Font =
                new Font(
                    MainFontName,
                    TableFontSize,
                    FontStyle.Regular);

            grid.DefaultCellStyle.BackColor =
                AlternateRowColor;

            grid.DefaultCellStyle.ForeColor =
                TextColor;

            grid.DefaultCellStyle.SelectionBackColor =
                SelectionColor;

            grid.DefaultCellStyle.SelectionForeColor =
                TextColor;


            // 交互行

            grid.AlternatingRowsDefaultCellStyle.BackColor =
                PanelColor;


            // 行の高さ

            grid.RowTemplate.Height = TableRowHeight;

            foreach (DataGridViewRow row in grid.Rows)
            {
                row.Height = TableRowHeight;
            }
        }

        // ========================================
        // 共通ComboBoxスタイル
        // ========================================

        /// <summary>
        /// ComboBoxに共通デザインを適用
        /// </summary>
        public static void ApplyComboBoxStyle(ComboBox comboBox)
        {
            comboBox.Font = new Font(
                MainFontName,
                ButtonFontSize);

            comboBox.BackColor = PanelColor;
            comboBox.ForeColor = TextColor;

            comboBox.FlatStyle = FlatStyle.Flat;

            comboBox.DrawMode = DrawMode.OwnerDrawFixed;

            comboBox.ItemHeight = 30;

            // イベントの重複登録を防止
            comboBox.DrawItem -= DrawComboBoxItem;
            comboBox.DrawItem += DrawComboBoxItem;
        }


        /// <summary>
        /// ComboBoxの項目を共通カラーで描画
        /// </summary>
        private static void DrawComboBoxItem(
            object? sender,
            DrawItemEventArgs e)
        {
            if (sender is not ComboBox comboBox)
            {
                return;
            }

            bool isSelected =
                (e.State & DrawItemState.Selected) != 0;

            bool isEditArea =
                (e.State & DrawItemState.ComboBoxEdit) != 0;

            Color backgroundColor =
                isSelected && !isEditArea
                    ? SelectionColor
                    : PanelColor;

            Color foregroundColor =
                isSelected && !isEditArea
                    ? AccentColor
                    : TextColor;

            using SolidBrush backgroundBrush =
                new SolidBrush(backgroundColor);

            e.Graphics.FillRectangle(
                backgroundBrush,
                e.Bounds);

            if (e.Index < 0 ||
                e.Index >= comboBox.Items.Count)
            {
                return;
            }

            string text = comboBox.GetItemText(
    comboBox.Items[e.Index]) ?? "";

            Rectangle textBounds = new Rectangle(
                e.Bounds.X + 6,
                e.Bounds.Y,
                Math.Max(0, e.Bounds.Width - 12),
                e.Bounds.Height);

            TextRenderer.DrawText(
                e.Graphics,
                text,
                comboBox.Font,
                textBounds,
                foregroundColor,
                TextFormatFlags.Left |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine |
                TextFormatFlags.EndEllipsis |
                TextFormatFlags.NoPrefix);
        }

        // ========================================
        // 共通ダイアログスタイル
        // ========================================

        /// <summary>
        /// ダイアログの基本デザインを適用
        /// </summary>
        public static void ApplyDialogStyle(Form form)
        {
            form.BackColor = BackgroundColor;
            form.ForeColor = TextColor;
        }

        /// <summary>
        /// 金額入力欄の共通デザイン
        /// </summary>
        public static void ApplyNumericInputStyle(
            NumericUpDown input)
        {
            input.BackColor = PanelColor;
            input.ForeColor = TextColor;

            input.Font = new Font(
                NumericFontName,
                16F,
                FontStyle.Regular);

            input.BorderStyle = BorderStyle.FixedSingle;
        }

        /// <summary>
        /// ダイアログの項目ラベル
        /// </summary>
        public static void ApplyDialogLabelStyle(Label label)
        {
            label.Font = new Font(
                MainFontName,
                NormalFontSize,
                FontStyle.Regular);

            label.ForeColor = TextColor;
        }

        /// <summary>
        /// キャンセルボタンの共通デザイン
        /// </summary>
        public static void ApplyCancelButtonStyle(Button button)
        {
            ApplyButtonStyle(button);

            button.FlatAppearance.BorderColor =
                BorderColor;
        }

        /// <summary>
        /// ダイアログのタイトル領域を生成
        /// </summary>
        public static void AddDialogHeader(
            Form form,
            string title,
            string subtitle)
        {
            Label titleLabel = new Label
            {
                Text = title,
                Font = new Font(
                    TitleFontName,
                    18F,
                    FontStyle.Bold),
                ForeColor = TextColor,
                AutoSize = true,
                Location = new Point(24, 20)
            };

            Label subtitleLabel = new Label
            {
                Text = subtitle,
                Font = new Font(
                    EnglishFontName,
                    SubtitleFontSize),
                ForeColor = AccentColor,
                AutoSize = true,
                Location = new Point(26, 56)
            };

            Panel separator = new Panel
            {
                BackColor = AccentColor,
                Location = new Point(24, 84),
                Size = new Size(
                    form.ClientSize.Width - 48,
                    BorderWidth),
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Left |
                         AnchorStyles.Right
            };

            form.Controls.Add(titleLabel);
            form.Controls.Add(subtitleLabel);
            form.Controls.Add(separator);
        }
    }
}