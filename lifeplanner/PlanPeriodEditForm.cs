using System;
using System.Drawing;
using System.Windows.Forms;

namespace lifeplanner
{
    public partial class PlanPeriodEditForm : Form
    {
        // 次期計画の作成が要求されたかどうか
        public bool CreateNextPeriodRequested { get; private set; } = false;

        // 設定内容を外部に渡す
        public DateTime StartDate => dtpStartDate.Value.Date;
        public DateTime EndDate => dtpEndDate.Value.Date;

        public bool UseWeekday => rdoWeekday.Checked;

        public DayOfWeek WeekStartDay =>
            (DayOfWeek)((cmbWeekday.SelectedIndex + 1) % 7);

        public PlanPeriodEditForm()
        {
            InitializeComponent();

            // 共通デザインの適用
            ApplyDialogTheme();

            // 初期値の設定
            dtpStartDate.Value = DateTime.Today;
            dtpEndDate.Value =
                DateTime.Today.AddMonths(1).AddDays(-1);

            cmbWeekday.SelectedIndex = 0;
            rdoStartDate.Checked = true;

            // 設定変更時に再計算
            dtpStartDate.ValueChanged +=
                (sender, e) => UpdatePeriod();

            dtpEndDate.ValueChanged +=
                (sender, e) => UpdatePeriod();

            rdoStartDate.CheckedChanged +=
                (sender, e) => UpdatePeriod();

            rdoWeekday.CheckedChanged +=
                (sender, e) => UpdatePeriod();

            cmbWeekday.SelectedIndexChanged +=
                (sender, e) => UpdatePeriod();

            UpdatePeriod();
        }

        // 保存済みの設定を読み込む
        public PlanPeriodEditForm(
            DateTime startDate,
            DateTime endDate,
            bool useWeekday,
            DayOfWeek weekStartDay) : this()
        {
            dtpStartDate.Value = startDate;
            dtpEndDate.Value = endDate;

            cmbWeekday.SelectedIndex =
                ((int)weekStartDay + 6) % 7;

            rdoWeekday.Checked = useWeekday;
            rdoStartDate.Checked = !useWeekday;

            UpdatePeriod();
        }

        private void ApplyDialogTheme()
        {
            SuspendLayout();

            // フォーム基本設定
            Text = "管理期間の設定";
            ClientSize = new Size(480, 560);
            BackColor = AppTheme.BackgroundColor;
            ForeColor = AppTheme.TextColor;

            Font = new Font(
                AppTheme.MainFontName, 10F);

            // 日本語タイトル
            Label lblTitle = new Label
            {
                Text = "管理期間の設定",
                Location = new Point(28, 20),
                Size = new Size(424, 34),
                Font = new Font(
                    AppTheme.TitleFontName,
                    16F,
                    FontStyle.Bold),
                ForeColor = AppTheme.TextColor
            };

            // 英語サブタイトル
            Label lblSubtitle = new Label
            {
                Text = "PLAN PERIOD SETTINGS",
                Location = new Point(28, 56),
                Size = new Size(424, 20),
                Font = new Font(
                    AppTheme.EnglishFontName, 9F),
                ForeColor = AppTheme.AccentColor
            };

            // 区切り線
            Panel panelLine = new Panel
            {
                Location = new Point(24, 86),
                Size = new Size(432, 1),
                BackColor = AppTheme.AccentColor
            };

            // 開始日
            lblStartDate.Location = new Point(28, 106);

            dtpStartDate.Location = new Point(24, 132);
            dtpStartDate.Size = new Size(432, 32);
            dtpStartDate.Font = new Font(
                AppTheme.NumericFontName, 13F);

            // 終了日
            lblEndDate.Location = new Point(28, 180);

            dtpEndDate.Location = new Point(24, 206);
            dtpEndDate.Size = new Size(432, 32);
            dtpEndDate.Font = new Font(
                AppTheme.NumericFontName, 13F);

            // 週間区切り設定
            lblWeekMode.Text = "週間区切り設定";
            lblWeekMode.Location = new Point(28, 252);
            lblWeekMode.Font = new Font(
                AppTheme.MainFontName,
                11F,
                FontStyle.Bold);

            rdoStartDate.Location = new Point(28, 282);
            rdoWeekday.Location = new Point(28, 312);

            rdoStartDate.ForeColor = AppTheme.TextColor;
            rdoWeekday.ForeColor = AppTheme.TextColor;

            // 開始曜日
            lblWeekday.Location = new Point(52, 349);

            cmbWeekday.Location = new Point(140, 344);
            cmbWeekday.Size = new Size(180, 30);
            cmbWeekday.BackColor = AppTheme.PanelColor;
            cmbWeekday.ForeColor = AppTheme.TextColor;
            cmbWeekday.FlatStyle = FlatStyle.Flat;

            // 集計カード
            Panel panelSummary = new Panel
            {
                Location = new Point(24, 390),
                Size = new Size(432, 84),
                BackColor = AppTheme.PanelColor
            };

            lblTotalDays.AutoSize = false;
            lblTotalDays.Location = new Point(16, 10);
            lblTotalDays.Size = new Size(400, 30);
            lblTotalDays.Font = new Font(
                AppTheme.MainFontName,
                12F,
                FontStyle.Bold);
            lblTotalDays.ForeColor = AppTheme.AccentColor;

            lblWeekCount.AutoSize = false;
            lblWeekCount.Location = new Point(16, 44);
            lblWeekCount.Size = new Size(400, 30);
            lblWeekCount.Font = new Font(
                AppTheme.MainFontName,
                12F,
                FontStyle.Bold);
            lblWeekCount.ForeColor = AppTheme.AccentColor;

            panelSummary.Controls.Add(lblTotalDays);
            panelSummary.Controls.Add(lblWeekCount);

            // 次期計画作成ボタン
            btnNextPeriod.Location = new Point(24, 492);
            btnNextPeriod.Size = new Size(156, 44);

            // キャンセルボタン
            btnCancel.Location = new Point(192, 492);
            btnCancel.Size = new Size(126, 44);

            // 確定ボタン
            btnOK.Text = "確定";
            btnOK.Location = new Point(330, 492);
            btnOK.Size = new Size(126, 44);

            AppTheme.ApplyButtonStyle(btnNextPeriod);
            AppTheme.ApplyButtonStyle(btnCancel);
            AppTheme.ApplyButtonStyle(btnOK);

            btnCancel.FlatAppearance.BorderColor =
                Color.FromArgb(48, 53, 60);

            Controls.AddRange(new Control[]
            {
        lblTitle,
        lblSubtitle,
        panelLine,
        panelSummary
            });

            ResumeLayout(true);
        }

        private void UpdatePeriod()
        {
            // 曜日選択の有効・無効
            cmbWeekday.Enabled = UseWeekday;

            // 日付の妥当性確認
            if (EndDate < StartDate)
            {
                lblTotalDays.Text = "終了日が開始日より前です";
                lblTotalDays.ForeColor = AppTheme.ExpenseColor;

                lblWeekCount.Text = "週間タブ数：0";

                btnOK.Enabled = false;
                return;
            }

            btnOK.Enabled = true;

            lblTotalDays.ForeColor = AppTheme.AccentColor;

            // 管理日数の計算
            int totalDays =
                (EndDate - StartDate).Days + 1;

            int weekCount;

            if (UseWeekday)
            {
                // 指定曜日を基準とする場合
                int offset =
                    ((int)StartDate.DayOfWeek
                    - (int)WeekStartDay + 7) % 7;

                weekCount =
                    (totalDays + offset + 6) / 7;
            }
            else
            {
                // 計画開始日を基準とする場合
                weekCount = (totalDays + 6) / 7;
            }

            lblTotalDays.Text =
                $"管理日数：{totalDays}日";

            lblWeekCount.Text =
                $"週間タブ数：{weekCount}";
        }

        private void btnNextPeriod_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "現在のメイン口座管理データを履歴として保存し、次期計画を作成します。\n\n" +
                "【引き継ぐ項目】\n" +
                "・現在残高\n" +
                "・週間区切り設定\n\n" +
                "【初期化する項目】\n" +
                "・目標残高\n" +
                "・週間計画、収支明細\n" +
                "・支払予定\n\n" +
                "次期計画を作成しますか？",
                "次期計画の作成",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (result != DialogResult.Yes)
            {
                return;
            }

        // 次期計画の作成を要求
        CreateNextPeriodRequested = true;

        // 期間設定画面を閉じる
        DialogResult = DialogResult.OK;
        Close();
    }
    }
}