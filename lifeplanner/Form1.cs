namespace lifeplanner
{
    public partial class Form1 : Form
    {
        // 設定画面を先に生成し、共通マスタを読み込む
        private SettingsView settingsView = new SettingsView();

        // 各機能の画面を生成する
        private LifePlanView lifePlanView = new LifePlanView();
        private SubscriptionView subscriptionView = new SubscriptionView();
        private HouseholdView householdView = new HouseholdView();

        // ========================================
        // ナビゲーション管理
        // ========================================

        private const string AppDisplayName = "Aurea.CP";

        private const int NavigationPadding = 12;

        private const int NavigationButtonSpacing = 8;

        // 選択中のメニューボタン
        private Button? selectedNavigationButton;

        // 選択中メニューの識別ライン
        private readonly Panel navigationIndicator = new Panel();

        // ロゴ下部の区切り線
        private readonly Panel navigationSeparator = new Panel();

        // タイトルロゴ画像
        private readonly PictureBox appLogo = new PictureBox();

        public Form1()
        {
            InitializeComponent();

            // アプリケーションアイコンの設定
            using (var iconStream =
                typeof(Form1).Assembly.GetManifestResourceStream(
                    "lifeplanner.Resources.AureaIcon.ico"))
            {
                if (iconStream != null)
                {
                    using (Icon sourceIcon = new Icon(iconStream))
                    {
                        this.Icon = (Icon)sourceIcon.Clone();
                    }
                }
            }

            InitializeNavigationTheme();

            btnLifePlan.Click += (s, e) => ShowView(lifePlanView);
            btnHousehold.Click += (s, e) =>
            {
                ShowView(householdView);
                householdView.CheckMonthlyRollover();
            };

            btnSubscription.Click += (s, e) => ShowView(subscriptionView);
            btnSettings.Click += (s, e) => ShowView(settingsView);

            // 共通保存ボタン
            btnSave.Click += BtnSave_Click;

            // アプリケーション終了時の保存確認
            this.FormClosing += Form1_FormClosing;

            ShowView(lifePlanView);
            // アプリ起動時の家計簿管理年月チェック
            this.Shown += (s, e) =>
            {
                householdView.CheckMonthlyRollover();
            };
        }

        // ========================================
        // ナビゲーションの初期化
        // ========================================

        private void InitializeNavigationTheme()
        {
            panelMenu.SuspendLayout();

            try
            {
                // アプリケーション名称
                Text = "資金計画・収支管理アプリケーション";
                btnLifePlan.Text = "メイン口座管理";

                // メイン背景
                BackColor = AppTheme.BackgroundColor;

                panelMain.BackColor =
                    AppTheme.BackgroundColor;

                // ナビゲーション背景
                panelMenu.BackColor =
                    AppTheme.PanelColor;

                // ========================================
                // タイトルロゴ表示
                // ========================================

                // 既存の文字ロゴ（画像取得失敗時の予備表示）
                lblAppName.AutoSize = false;

                lblAppName.Text = AppDisplayName;

                lblAppName.Font = new Font(
                    AppTheme.MainFontName,
                    20F,
                    FontStyle.Regular);

                lblAppName.ForeColor =
                    AppTheme.AccentColor;

                lblAppName.BackColor =
                    AppTheme.PanelColor;

                lblAppName.TextAlign =
                    ContentAlignment.MiddleCenter;

                lblAppName.SetBounds(
                    NavigationPadding,
                    12,
                    panelMenu.ClientSize.Width -
                        NavigationPadding * 2,
                    88);

                lblAppName.Anchor =
                    AnchorStyles.Top |
                    AnchorStyles.Left |
                    AnchorStyles.Right;

                // 埋め込みリソースからロゴ画像を取得
                using (var logoStream =
                    typeof(Form1).Assembly.GetManifestResourceStream(
                        "lifeplanner.Resources.AureaLogo.jpg"))
                {
                    if (logoStream != null)
                    {
                        using (Image sourceImage =
                            Image.FromStream(logoStream))
                        {
                            appLogo.Image = new Bitmap(sourceImage);
                        }

                        // ロゴ画像の表示設定
                        appLogo.SizeMode = PictureBoxSizeMode.Zoom;

                        appLogo.BackColor =
                            AppTheme.PanelColor;

                        appLogo.Bounds =
                            lblAppName.Bounds;

                        appLogo.Anchor =
                            AnchorStyles.Top |
                            AnchorStyles.Left |
                            AnchorStyles.Right;

                        panelMenu.Controls.Add(appLogo);

                        appLogo.BringToFront();

                        // 文字ロゴを非表示
                        lblAppName.Visible = false;
                    }
                }
                // ロゴ下部の区切り線
                navigationSeparator.BackColor =
                    AppTheme.AccentColor;

                navigationSeparator.SetBounds(
                    NavigationPadding,
                    108,
                    panelMenu.ClientSize.Width -
                        NavigationPadding * 2,
                    AppTheme.BorderWidth);

                navigationSeparator.Anchor =
                    AnchorStyles.Top |
                    AnchorStyles.Left |
                    AnchorStyles.Right;

                panelMenu.Controls.Add(
                    navigationSeparator);

                // メニューボタン
                Button[] navigationButtons =
                {
                    btnLifePlan,
                    btnHousehold,
                    btnSubscription,
                    btnSettings
                };

                int buttonY = 128;

                foreach (Button button in navigationButtons)
                {
                    ApplyNavigationButtonStyle(button);

                    button.SetBounds(
                        NavigationPadding,
                        buttonY,
                        panelMenu.ClientSize.Width -
                            NavigationPadding * 2,
                        AppTheme.ButtonHeight);

                    buttonY +=
                        AppTheme.ButtonHeight +
                        NavigationButtonSpacing;
                }

                // 選択中メニューの識別ライン
                navigationIndicator.BackColor =
                    AppTheme.AccentColor;

                navigationIndicator.Visible = false;

                panelMenu.Controls.Add(
                    navigationIndicator);

                navigationIndicator.BringToFront();

                // 共通保存ボタン
                AppTheme.ApplyButtonStyle(btnSave);

                btnSave.SetBounds(
                    NavigationPadding,
                    panelMenu.ClientSize.Height -
                        NavigationPadding -
                        AppTheme.LargeButtonHeight,
                    panelMenu.ClientSize.Width -
                        NavigationPadding * 2,
                    AppTheme.LargeButtonHeight);

                btnSave.Anchor =
                    AnchorStyles.Bottom |
                    AnchorStyles.Left |
                    AnchorStyles.Right;
            }
            finally
            {
                panelMenu.ResumeLayout(true);
            }
        }

        // ========================================
        // メニューボタンの共通スタイル
        // ========================================

        private void ApplyNavigationButtonStyle(
            Button button)
        {
            button.Font = new Font(
                AppTheme.MainFontName,
                AppTheme.ButtonFontSize,
                FontStyle.Regular);

            button.BackColor =
                AppTheme.PanelColor;

            button.ForeColor =
                AppTheme.TextColor;

            button.FlatStyle = FlatStyle.Flat;

            button.FlatAppearance.BorderSize = 0;

            button.FlatAppearance.MouseOverBackColor =
                AppTheme.HoverColor;

            button.FlatAppearance.MouseDownBackColor =
                AppTheme.SelectionColor;

            button.UseVisualStyleBackColor = false;

            button.TextAlign =
                ContentAlignment.MiddleLeft;

            button.Padding =
                new Padding(16, 0, 0, 0);

            button.Cursor = Cursors.Hand;

            button.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Left |
                AnchorStyles.Right;
        }

        // ========================================
        // 選択中メニューの表示更新
        // ========================================

        private void UpdateNavigationSelection(
            UserControl view)
        {
            // 以前の選択状態を解除
            if (selectedNavigationButton != null)
            {
                selectedNavigationButton.BackColor =
                    AppTheme.PanelColor;

                selectedNavigationButton.ForeColor =
                    AppTheme.TextColor;

                selectedNavigationButton.FlatAppearance
                    .MouseOverBackColor =
                        AppTheme.HoverColor;
            }

            // 表示中の画面に対応するボタンを取得
            selectedNavigationButton =
                view == lifePlanView
                    ? btnLifePlan
                : view == householdView
                    ? btnHousehold
                : view == subscriptionView
                    ? btnSubscription
                : view == settingsView
                    ? btnSettings
                : null;

            if (selectedNavigationButton == null)
            {
                navigationIndicator.Visible = false;
                return;
            }

            // 選択中の配色
            selectedNavigationButton.BackColor =
                AppTheme.SelectionColor;

            selectedNavigationButton.ForeColor =
                AppTheme.AccentColor;

            selectedNavigationButton.FlatAppearance
                .MouseOverBackColor =
                    AppTheme.SelectionColor;

            // ゴールドの識別ライン
            navigationIndicator.SetBounds(
                selectedNavigationButton.Left,
                selectedNavigationButton.Top,
                3,
                selectedNavigationButton.Height);

            navigationIndicator.Visible = true;

            navigationIndicator.BringToFront();
        }


        // 共通保存ボタンのクリック処理
        // ========================================
        // 共通保存ボタンのクリック処理
        // ========================================

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            SaveAllData(true);
        }

        // ========================================
        // 全データの共通保存処理
        // ========================================

        private bool SaveAllData(bool showConfirmation)
        {
            // サブスクリプションの保存前チェック
            if (!subscriptionView.ValidateSubscriptionsForSave())
            {
                return false;
            }

            // 家計簿の保存前チェック
            if (!householdView.ValidateHouseholdForSave())
            {
                return false;
            }

            // 通常保存時のみ保存確認を表示
            if (showConfirmation)
            {
                DialogResult result = MessageBox.Show(
                    "現在の編集内容を保存し、保存済みデータを更新します。\n\n" +
                    "保存対象：\n" +
                    "・メイン口座管理\n" +
                    "・家計簿\n" +
                    "・支払方法マスタ\n" +
                    "・サブスクリプション\n\n" +
                    "よろしいですか？",
                    "保存確認",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2);

                if (result != DialogResult.Yes)
                {
                    return false;
                }
            }

            // メイン口座管理データを保存
            bool lifePlanSaved =
                lifePlanView.SaveLifePlan();

            // 家計簿データを保存
            bool householdSaved =
                householdView.SaveHousehold();

            // 支払方法マスタを保存
            bool paymentMethodsSaved =
                settingsView.SavePaymentMethods();

            // サブスクリプションの保存結果
            bool subscriptionsSaved = false;

            // 支払方法マスタの保存成功時のみ保存
            if (paymentMethodsSaved)
            {
                subscriptionsSaved =
                    subscriptionView.SaveSubscriptions();
            }
            else
            {
                MessageBox.Show(
                    "支払方法マスタの保存に失敗したため、\n" +
                    "サブスクリプションデータの保存を中止しました。",
                    "保存中止",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            // すべての保存結果を確認
            if (lifePlanSaved &&
                householdSaved &&
                paymentMethodsSaved &&
                subscriptionsSaved)
            {
                MessageBox.Show(
                    "すべてのデータを保存しました。",
                    "保存完了",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return true;
            }

            MessageBox.Show(
                "一部またはすべてのデータの保存に失敗しました。",
                "保存結果",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return false;
        }

        // ========================================
        // アプリケーション終了時の保存確認
        // ========================================

        private void Form1_FormClosing(
            object? sender,
            FormClosingEventArgs e)
        {
            // Windowsのシャットダウン時などは対象外
            if (e.CloseReason != CloseReason.UserClosing)
            {
                return;
            }

            DialogResult result = MessageBox.Show(
                "アプリケーションを終了します。\n\n" +
                "未保存の編集内容がある場合は失われます。\n" +
                "終了前にデータを保存しますか？\n\n" +
                "はい：保存して終了\n" +
                "いいえ：保存せず終了\n" +
                "キャンセル：編集を継続",
                "終了確認",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button3);

            // 終了を取り消す
            if (result == DialogResult.Cancel)
            {
                e.Cancel = true;
                return;
            }

            // 保存せず終了
            if (result == DialogResult.No)
            {
                return;
            }

            // 保存して終了
            if (result == DialogResult.Yes)
            {
                // 終了確認済みのため、
                // 通常の保存確認ダイアログは表示しない
                bool saved = SaveAllData(false);

                // 保存失敗時は終了を取り消す
                if (!saved)
                {
                    e.Cancel = true;
                }
            }
        }

        private void ShowView(UserControl view)
        {
            panelMain.Controls.Clear();

            view.Dock = DockStyle.Fill;

            panelMain.Controls.Add(view);

            // ナビゲーションの選択状態を更新
            UpdateNavigationSelection(view);
        }
    }
}
