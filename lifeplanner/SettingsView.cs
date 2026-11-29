using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace lifeplanner
{
    public partial class SettingsView : UserControl
    {
        // アプリケーション共通の支払方法マスタを参照
        private readonly List<PaymentMethodData> paymentMethods =
            PaymentMethodManager.PaymentMethods;

        public SettingsView()
        {
            InitializeComponent();

            // 設定画面の共通デザインを適用
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
                InitializeSettingsAppearance();

            // 支払方法の追加ボタン
            btnAddPaymentMethod.Click += AddPaymentMethod;

            // 支払方法の編集ボタン
            btnEditPaymentMethod.Click += EditPaymentMethod;

            // 支払方法の削除ボタン
            btnDeletePaymentMethod.Click += DeletePaymentMethod;

            // 現在の保存先を表示
            txtSavePath.Text = LifePlanStorage.SaveDirectory;
            // 保存先変更ボタン
            btnChangeSavePath.Click += (s, e) => ChangeSavePath();
            // 初期保存先に戻すボタン
            btnResetSavePath.Click += (s, e) => ResetSavePath();

            // 出力形式
            cmbExportFormat.Items.Add("Excel (.xlsx)");
            cmbExportFormat.SelectedIndex = 0;

            // 初期状態は現在の生活計画
            rdoCurrentPlan.Checked = true;
            cmbHistoryPlans.Enabled = false;

            // 選択状態に応じて履歴一覧を有効・無効にする
            rdoCurrentPlan.CheckedChanged += (s, e) =>
            {
                cmbHistoryPlans.Enabled = !rdoCurrentPlan.Checked;
            };

            rdoHistoryPlan.CheckedChanged += (s, e) =>
            {
                cmbHistoryPlans.Enabled = rdoHistoryPlan.Checked;
            };
            // 過去の生活計画一覧を読み込む
            LoadHistoryPlans();
            // 設定画面が表示されるたびに履歴一覧を更新
            this.VisibleChanged += (s, e) =>
            {
                if (this.Visible)
                {
                    LoadHistoryPlans();
                }
            };
            // エクスポートボタン
            btnExport.Click += (s, e) => ExportLifePlan();

            // 支払方法マスタを読み込む
            LoadPaymentMethods();
        }

        // 支払方法マスタの読み込み成功状態

        // STEP24-9: 設定画面の共通デザイン
        private void InitializeSettingsAppearance()
        {
            SuspendLayout();

            try
            {
                BackColor = AppTheme.BackgroundColor;
                ForeColor = AppTheme.TextColor;
                Padding = new Padding(AppTheme.PagePadding);

                // ========================================
                // ヘッダー
                // ========================================

                Panel header = new Panel
                {
                    Dock = DockStyle.Top,
                    Height = 96,
                    BackColor = AppTheme.BackgroundColor
                };

                lblTitle.Text = "設定";
                lblTitle.Font = new Font(
                    AppTheme.TitleFontName,
                    AppTheme.TitleFontSize,
                    FontStyle.Bold);

                lblTitle.ForeColor = AppTheme.TextColor;
                lblTitle.Location = new Point(8, 0);

                header.Controls.Add(lblTitle);

                Label subtitle = new Label
                {
                    AutoSize = true,
                    Text = "SETTINGS",
                    Font = new Font(
                        AppTheme.EnglishFontName,
                        AppTheme.SubtitleFontSize),
                    ForeColor = AppTheme.AccentColor,
                    Location = new Point(10, 43)
                };

                header.Controls.Add(subtitle);

                header.Controls.Add(new Panel
                {
                    Dock = DockStyle.Bottom,
                    Height = AppTheme.BorderWidth,
                    BackColor = AppTheme.AccentColor
                });

                // ========================================
                // 左右2列のレイアウト
                // ========================================

                TableLayoutPanel layout = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 2,
                    RowCount = 1,
                    BackColor = AppTheme.BackgroundColor,
                    Padding = new Padding(
                        0, AppTheme.PanelSpacing, 0, 0)
                };

                layout.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, 50F));

                layout.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, 50F));

                layout.RowStyles.Add(
                    new RowStyle(SizeType.Percent, 100F));

                Panel leftPanel = new Panel
                {
                    Dock = DockStyle.Fill,
                    AutoScroll = true,
                    Margin = new Padding(
                        0, 0, AppTheme.PanelSpacing, 0),
                    BackColor = AppTheme.BackgroundColor
                };

                Panel rightPanel = new Panel
                {
                    Dock = DockStyle.Fill,
                    AutoScroll = true,
                    Margin = new Padding(0),
                    BackColor = AppTheme.BackgroundColor
                };

                // ========================================
                // データ管理
                // ========================================

                Panel dataPanel = CreateSettingsSection(
                    "データ管理",
                    "DATA STORAGE",
                    210);

                Panel dataBody = new Panel
                {
                    Dock = DockStyle.Fill,
                    BackColor = AppTheme.PanelColor
                };

                lblSavePathTitle.Font = new Font(
                    AppTheme.MainFontName,
                    AppTheme.NormalFontSize);

                lblSavePathTitle.ForeColor = AppTheme.SubTextColor;
                lblSavePathTitle.Location = new Point(16, 16);

                txtSavePath.Font = new Font(
                    AppTheme.MainFontName,
                    AppTheme.NormalFontSize);

                txtSavePath.BackColor = AppTheme.AlternateRowColor;
                txtSavePath.ForeColor = AppTheme.TextColor;
                txtSavePath.BorderStyle = BorderStyle.FixedSingle;

                txtSavePath.SetBounds(16, 44, 300, 30);

                txtSavePath.Anchor =
                    AnchorStyles.Top |
                    AnchorStyles.Left |
                    AnchorStyles.Right;

                AppTheme.ApplyButtonStyle(btnResetSavePath);
                AppTheme.ApplyButtonStyle(btnChangeSavePath);

                btnResetSavePath.SetBounds(
                    16, 90, 170, AppTheme.ButtonHeight);

                btnChangeSavePath.SetBounds(
                    198, 90, 140, AppTheme.ButtonHeight);

                dataBody.Controls.Add(lblSavePathTitle);
                dataBody.Controls.Add(txtSavePath);
                dataBody.Controls.Add(btnResetSavePath);
                dataBody.Controls.Add(btnChangeSavePath);

                dataBody.Resize += (s, e) =>
                {
                    txtSavePath.Width =
                        Math.Max(0, dataBody.ClientSize.Width - 32);
                };

                dataPanel.Controls.Add(dataBody);
                dataBody.BringToFront();

                // ========================================
                // データのエクスポート
                // ========================================

                Panel exportPanel = CreateSettingsSection(
                    "データのエクスポート",
                    "DATA EXPORT",
                    350);

                Panel exportBody = new Panel
                {
                    Dock = DockStyle.Fill,
                    BackColor = AppTheme.PanelColor
                };

                rdoCurrentPlan.Text = "現在のメイン口座管理";
                rdoHistoryPlan.Text = "過去のメイン口座管理";

                foreach (RadioButton radio in new[]
                {
            rdoCurrentPlan,
            rdoHistoryPlan
        })
                {
                    radio.Font = new Font(
                        AppTheme.MainFontName,
                        AppTheme.NormalFontSize);

                    radio.ForeColor = AppTheme.TextColor;
                    radio.BackColor = AppTheme.PanelColor;
                    radio.UseVisualStyleBackColor = false;
                }

                rdoCurrentPlan.Location = new Point(16, 16);
                rdoHistoryPlan.Location = new Point(16, 48);

                AppTheme.ApplyComboBoxStyle(cmbHistoryPlans);
                AppTheme.ApplyComboBoxStyle(cmbExportFormat);

                cmbHistoryPlans.SetBounds(16, 84, 300, 34);

                cmbHistoryPlans.Anchor =
                    AnchorStyles.Top |
                    AnchorStyles.Left |
                    AnchorStyles.Right;

                lblExportFormat.Font = new Font(
                    AppTheme.MainFontName,
                    AppTheme.NormalFontSize);

                lblExportFormat.ForeColor = AppTheme.SubTextColor;
                lblExportFormat.Location = new Point(16, 134);

                cmbExportFormat.SetBounds(16, 162, 180, 34);

                AppTheme.ApplyButtonStyle(btnExport);

                btnExport.SetBounds(
                    16, 218, 170, AppTheme.ButtonHeight);

                exportBody.Controls.Add(rdoCurrentPlan);
                exportBody.Controls.Add(rdoHistoryPlan);
                exportBody.Controls.Add(cmbHistoryPlans);
                exportBody.Controls.Add(lblExportFormat);
                exportBody.Controls.Add(cmbExportFormat);
                exportBody.Controls.Add(btnExport);

                exportBody.Resize += (s, e) =>
                {
                    cmbHistoryPlans.Width =
                        Math.Max(0, exportBody.ClientSize.Width - 32);
                };

                exportPanel.Controls.Add(exportBody);
                exportBody.BringToFront();

                // ========================================
                // 支払方法管理
                // ========================================

                Panel paymentPanel = CreateSettingsSection(
                    "支払方法管理",
                    "PAYMENT METHOD MANAGEMENT",
                    560);

                Panel paymentBody = new Panel
                {
                    Dock = DockStyle.Fill,
                    BackColor = AppTheme.PanelColor,
                    Padding = new Padding(16)
                };

                dgvPaymentMethods.ColumnHeadersHeightSizeMode =
                    DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

                AppTheme.ApplyGridStyle(dgvPaymentMethods);

                dgvPaymentMethods.Dock = DockStyle.Fill;

                dgvPaymentMethods.AutoSizeRowsMode =
                    DataGridViewAutoSizeRowsMode.None;

                dgvPaymentMethods.RowHeadersVisible = false;

                Panel paymentButtons = new Panel
                {
                    Dock = DockStyle.Bottom,
                    Height = AppTheme.ButtonHeight + 16,
                    BackColor = AppTheme.PanelColor
                };

                AppTheme.ApplyButtonStyle(btnAddPaymentMethod);
                AppTheme.ApplyButtonStyle(btnEditPaymentMethod);
                AppTheme.ApplyButtonStyle(btnDeletePaymentMethod, true);

                btnAddPaymentMethod.Anchor =
                    AnchorStyles.Top | AnchorStyles.Left;

                btnEditPaymentMethod.Anchor =
                    AnchorStyles.Top | AnchorStyles.Left;

                btnDeletePaymentMethod.Anchor =
                    AnchorStyles.Top | AnchorStyles.Left;

                btnAddPaymentMethod.SetBounds(
                    0, 16, 90, AppTheme.ButtonHeight);

                btnEditPaymentMethod.SetBounds(
                    102, 16, 90, AppTheme.ButtonHeight);

                btnDeletePaymentMethod.SetBounds(
                    204, 16, 90, AppTheme.ButtonHeight);

                paymentButtons.Controls.Add(btnAddPaymentMethod);
                paymentButtons.Controls.Add(btnEditPaymentMethod);
                paymentButtons.Controls.Add(btnDeletePaymentMethod);

                paymentBody.Controls.Add(dgvPaymentMethods);
                paymentBody.Controls.Add(paymentButtons);

                paymentPanel.Controls.Add(paymentBody);
                paymentBody.BringToFront();

                // ========================================
                // 画面全体の組み立て
                // ========================================

                Panel spacer = new Panel
                {
                    Dock = DockStyle.Top,
                    Height = AppTheme.ControlSpacing,
                    BackColor = AppTheme.BackgroundColor
                };

                leftPanel.Controls.Add(exportPanel);
                leftPanel.Controls.Add(spacer);
                leftPanel.Controls.Add(dataPanel);

                rightPanel.Controls.Add(paymentPanel);

                layout.Controls.Add(leftPanel, 0, 0);
                layout.Controls.Add(rightPanel, 1, 0);

                // 旧グループボックスを非表示にする
                grpDataManagement.Visible = false;
                grpExport.Visible = false;
                grpPaymentMethods.Visible = false;

                Controls.Add(layout);
                Controls.Add(header);

                layout.BringToFront();
            }
            finally
            {
                ResumeLayout(true);
            }
        }

        // 設定画面のセクションを生成する
        private Panel CreateSettingsSection(
            string title,
            string englishTitle,
            int height)
        {
            Panel section = new Panel
            {
                Dock = DockStyle.Top,
                Height = height,
                BackColor = AppTheme.BackgroundColor
            };

            Panel sectionHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 54,
                BackColor = AppTheme.BackgroundColor
            };

            Label titleLabel = new Label
            {
                AutoSize = true,
                Text = title,
                Font = new Font(
                    AppTheme.MainFontName,
                    AppTheme.SectionFontSize,
                    FontStyle.Bold),
                ForeColor = AppTheme.TextColor,
                Location = new Point(8, 0)
            };

            Label subtitleLabel = new Label
            {
                AutoSize = true,
                Text = englishTitle,
                Font = new Font(
                    AppTheme.EnglishFontName,
                    AppTheme.SubtitleFontSize),
                ForeColor = AppTheme.SubTextColor,
                Location = new Point(10, 27)
            };

            sectionHeader.Controls.Add(titleLabel);
            sectionHeader.Controls.Add(subtitleLabel);

            section.Controls.Add(sectionHeader);

            return section;
        }

        private bool paymentMethodsLoaded = false;

        // 支払方法マスタを読み込む
        private void LoadPaymentMethods()
        {
            paymentMethodsLoaded = false;

            try
            {
                // JSONファイルから読み込む
                List<PaymentMethodData> loadedMethods =
                    PaymentMethodStorage.Load();

                // 支払方法マスタを更新
                paymentMethods.Clear();
                paymentMethods.AddRange(loadedMethods);

                // 一覧表示を更新
                RefreshPaymentMethods();

                paymentMethodsLoaded = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "支払方法マスタの読み込みに失敗しました。\n\n" +
                    ex.Message,
                    "読み込みエラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // 支払方法マスタを保存する
        public bool SavePaymentMethods()
        {
            // 読み込みに失敗している場合は保存しない
            if (!paymentMethodsLoaded)
            {
                MessageBox.Show(
                    "支払方法マスタの読み込みに失敗しているため、\n" +
                    "データを保存できません。",
                    "保存エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }

            try
            {
                // 支払方法マスタをJSONファイルに保存
                PaymentMethodStorage.Save(paymentMethods);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "支払方法マスタの保存に失敗しました。\n\n" +
                    ex.Message,
                    "保存エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        // 支払方法を新規登録する
        private void AddPaymentMethod(
            object? sender,
            EventArgs e)
        {
            using var form = new PaymentMethodEditForm();

            // 登録フォームを表示
            if (form.ShowDialog(this) != DialogResult.OK)
                return;

            string name = form.PaymentMethodName;

            // 支払方法名の重複チェック
            foreach (PaymentMethodData method in paymentMethods)
            {
                if (string.Equals(
                    method.Name,
                    name,
                    StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show(
                        "同じ名前の支払方法が既に登録されています。",
                        "支払方法の登録確認",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }
            }

            // 支払方法データを作成
            PaymentMethodData newMethod = new PaymentMethodData
            {
                Name = name,
                IsActive = form.IsActive
            };

            // 支払方法マスタに追加
            paymentMethods.Add(newMethod);

            // 一覧を更新
            RefreshPaymentMethods();

            // 支払方法マスタの変更を通知
            PaymentMethodManager.NotifyChanged();
        }

        // 支払方法を編集する
        private void EditPaymentMethod(
            object? sender,
            EventArgs e)
        {
            // 編集対象が選択されているか確認
            if (dgvPaymentMethods.SelectedRows.Count != 1)
            {
                MessageBox.Show(
                    "編集する支払方法を選択してください。",
                    "支払方法の編集",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            // 選択された行から識別用IDを取得
            DataGridViewRow row =
                dgvPaymentMethods.SelectedRows[0];

            if (row.Tag is not Guid id)
                return;

            // 編集対象の支払方法を取得
            PaymentMethodData? selectedMethod =
                paymentMethods.Find(method => method.Id == id);

            if (selectedMethod == null)
                return;

            // 登録済みの内容を編集フォームに渡す
            using var form = new PaymentMethodEditForm(
                selectedMethod.Name,
                selectedMethod.IsActive);

            // 編集フォームを表示
            if (form.ShowDialog(this) != DialogResult.OK)
                return;

            string name = form.PaymentMethodName;

            // 自分自身を除いて名称の重複を確認
            foreach (PaymentMethodData method in paymentMethods)
            {
                if (method.Id == selectedMethod.Id)
                    continue;

                if (string.Equals(
                    method.Name,
                    name,
                    StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show(
                        "同じ名前の支払方法が既に登録されています。",
                        "支払方法の編集確認",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }
            }

            // 支払方法の登録内容を更新
            selectedMethod.Name = name;
            selectedMethod.IsActive = form.IsActive;

            // 一覧を更新
            RefreshPaymentMethods();

            // 支払方法マスタの変更を通知
            PaymentMethodManager.NotifyChanged();
        }

        // 支払方法を削除する
        private void DeletePaymentMethod(
            object? sender,
            EventArgs e)
        {
            // 削除対象が選択されているか確認
            if (dgvPaymentMethods.SelectedRows.Count != 1)
            {
                MessageBox.Show(
                    "削除する支払方法を選択してください。",
                    "支払方法の削除",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            // 選択された行から識別用IDを取得
            DataGridViewRow row =
                dgvPaymentMethods.SelectedRows[0];

            if (row.Tag is not Guid id)
                return;

            // 削除対象の支払方法を取得
            PaymentMethodData? selectedMethod =
                paymentMethods.Find(method => method.Id == id);

            if (selectedMethod == null)
                return;

            // 支払方法が使用中か確認
            if (PaymentMethodManager.IsPaymentMethodInUse(id))
            {
                MessageBox.Show(
                    "この支払方法はサブスク管理で使用されているため、\n" +
                    "削除できません。\n\n" +
                    "今後使用しない場合は、削除ではなく無効化してください。",
                    "支払方法の削除確認",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // 削除確認
            DialogResult result = MessageBox.Show(
                $"「{selectedMethod.Name}」を削除しますか？\n\n" +
                "使用しなくなった支払方法を記録として残す場合は、\n" +
                "削除ではなく無効化してください。",
                "支払方法の削除確認",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (result != DialogResult.Yes)
                return;

            // 支払方法マスタから削除
            paymentMethods.Remove(selectedMethod);

            // 一覧を更新
            RefreshPaymentMethods();

            // 支払方法マスタの変更を通知
            PaymentMethodManager.NotifyChanged();
        }

        // 支払方法一覧を更新する
        private void RefreshPaymentMethods()
        {
            // 現在の表示をクリア
            dgvPaymentMethods.Rows.Clear();

            // 支払方法マスタから一覧を作成
            foreach (PaymentMethodData method in paymentMethods)
            {
                int rowIndex = dgvPaymentMethods.Rows.Add();

                DataGridViewRow row =
                    dgvPaymentMethods.Rows[rowIndex];

                // 支払方法名
                row.Cells["colPaymentMethodName"].Value =
                    method.Name;

                // 有効状態
                row.Cells["colPaymentMethodIsActive"].Value =
                    method.IsActive;

                // 支払方法の識別用IDを保持
                row.Tag = method.Id;
            }

            // 選択状態を解除
            dgvPaymentMethods.ClearSelection();
        }

        private void LoadHistoryPlans()
        {
            // 現在選択している履歴を保持
            string? selectedHistory = cmbHistoryPlans.SelectedItem?.ToString();

            cmbHistoryPlans.Items.Clear();

            string historyPath = Path.Combine(
                txtSavePath.Text,
                "History");

            if (!Directory.Exists(historyPath))
            {
                return;
            }

            string[] files = Directory.GetFiles(historyPath, "*.json");

            Array.Sort(files);
            Array.Reverse(files);

            foreach (string file in files)
            {
                string fileName = Path.GetFileNameWithoutExtension(file);
                string displayName = fileName.Replace("_", " ～ ");

                cmbHistoryPlans.Items.Add(displayName);
            }

            // 以前の選択が残っていれば復元する
            if (selectedHistory != null &&
                cmbHistoryPlans.Items.Contains(selectedHistory))
            {
                cmbHistoryPlans.SelectedItem = selectedHistory;
            }
            else if (cmbHistoryPlans.Items.Count > 0)
            {
                cmbHistoryPlans.SelectedIndex = 0;
            }
        }
        private void ExportLifePlan()
        {
            string jsonFilePath;
            string exportFileName;

            // 出力対象に応じてJSONファイルを選択
            if (rdoCurrentPlan.Checked)
            {
                // 現在の生活計画
                jsonFilePath = Path.Combine(
                    txtSavePath.Text,
                    "lifeplan.json");

                exportFileName = "生活計画_現在.xlsx";
            }
            else
            {
                // 過去の生活計画
                if (cmbHistoryPlans.SelectedItem == null)
                {
                    MessageBox.Show(
                        "出力する履歴を選択してください。",
                        "確認",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                string selectedPeriod =
                    cmbHistoryPlans.SelectedItem.ToString()!;

                string fileName =
                    selectedPeriod.Replace(" ～ ", "_") + ".json";

                jsonFilePath = Path.Combine(
                    txtSavePath.Text,
                    "History",
                    fileName);

                exportFileName =
                    "生活計画_" +
                    selectedPeriod.Replace(" ～ ", "_") +
                    ".xlsx";
            }

            // JSONファイルの存在確認
            if (!File.Exists(jsonFilePath))
            {
                MessageBox.Show(
                    "生活計画の保存データが見つかりません。\n" +
                    "現在の生活計画を出力する場合は、先に保存してください。",
                    "確認",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 保存済みJSONを読み込む
                string json = File.ReadAllText(jsonFilePath);

                LifePlanData? data =
                    System.Text.Json.JsonSerializer.Deserialize<LifePlanData>(json);

                if (data == null)
                {
                    throw new Exception(
                        "生活計画データを読み込めませんでした。");
                }

                // Excelの保存先を選択
                using SaveFileDialog dialog = new SaveFileDialog();

                dialog.Filter = "Excelファイル (*.xlsx)|*.xlsx";
                dialog.FileName = exportFileName;
                dialog.DefaultExt = "xlsx";
                dialog.AddExtension = true;

                if (dialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                // Excel出力
                LifePlanExcelExporter.Export(data, dialog.FileName);

                MessageBox.Show(
                    "Excelファイルを出力しました。",
                    "完了",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Excel出力に失敗しました。\n\n" + ex.Message,
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // 初期保存先に戻す
        private void ResetSavePath()
        {
            ChangeSaveDirectory(
                LifePlanStorage.DefaultSaveDirectory);
        }

        private void ChangeSavePath()
        {
            using FolderBrowserDialog dialog = new FolderBrowserDialog();

            dialog.Description = "管理データの保存先を選択してください";
            dialog.SelectedPath = LifePlanStorage.SaveDirectory;
            dialog.ShowNewFolderButton = true;

            if (dialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            ChangeSaveDirectory(dialog.SelectedPath);
        }

        // 保存先変更の共通処理
        private void ChangeSaveDirectory(string directory)
        {
            string oldDirectory = Path.GetFullPath(
                LifePlanStorage.SaveDirectory);

            string newDirectory = Path.GetFullPath(
                directory);

            // 同じフォルダーなら変更しない
            if (string.Equals(
                oldDirectory.TrimEnd(Path.DirectorySeparatorChar),
                newDirectory.TrimEnd(Path.DirectorySeparatorChar),
                StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("現在と同じ保存先です。");
                return;
            }

            // コピー元とコピー先の包含関係を確認
            // 末尾に区切り文字がない場合のみ追加する
            string oldPrefix = Path.EndsInDirectorySeparator(oldDirectory)
                ? oldDirectory
                : oldDirectory + Path.DirectorySeparatorChar;

            string newPrefix = Path.EndsInDirectorySeparator(newDirectory)
                ? newDirectory
                : newDirectory + Path.DirectorySeparatorChar;

            if (newDirectory.StartsWith(
                    oldPrefix, StringComparison.OrdinalIgnoreCase) ||
                oldDirectory.StartsWith(
                    newPrefix, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    "現在の保存先と親子関係にあるフォルダーは指定できません。",
                    "保存先の確認",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // 保存先変更の確認ダイアログを表示する
            DialogResult result = MessageBox.Show(
                "現在の保存済みデータを、新しい保存先にコピーします。\n\n" +
                "コピー対象：\n" +
                "・生活計画データ\n" +
                "・家計簿データ\n" +
                "・生活計画履歴データ\n" +
                "・家計簿履歴データ\n" +
                "・支払方法マスタ\n" +
                "・サブスクリプションデータ\n\n" +
                "元のデータは削除しません。\n" +
                "未保存の編集内容はコピー対象外です。\n\n" +
                "保存先を変更しますか？",
                "保存先の変更",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                // コピー先に既存データがある場合は中止
                string newLifePlanFile =
                    Path.Combine(newDirectory, "lifeplan.json");

                string newHistoryDirectory =
                    Path.Combine(newDirectory, "History");

                string newPaymentMethodFile =
                    Path.Combine(newDirectory, "paymentmethods.json");

                string newSubscriptionFile =
     Path.Combine(newDirectory, "subscriptions.json");

                string newHouseholdFile =
                    Path.Combine(newDirectory, "household.json");

                string newHouseholdHistoryDirectory =
    Path.Combine(newDirectory, "HouseholdHistory");

                if (File.Exists(newLifePlanFile) ||
                 Directory.Exists(newHistoryDirectory) ||
                 File.Exists(newPaymentMethodFile) ||
                 File.Exists(newSubscriptionFile) ||
                 File.Exists(newHouseholdFile) ||
                 Directory.Exists(newHouseholdFile) ||
                 Directory.Exists(newHouseholdHistoryDirectory) ||
                 File.Exists(newHouseholdHistoryDirectory))
                {
                    MessageBox.Show(
                        "変更先には既に管理データが存在します。\n\n" +
                        "確認対象：\n" +
                        "・生活計画データ\n" +
                        "・家計簿データ\n" +
                        "・生活計画履歴フォルダー\n" +
                        "・家計簿履歴フォルダー\n" +
                        "・支払方法マスタ\n" +
                        "・サブスクリプションデータ\n\n" +
                        "上書きを防ぐため、保存先の変更を中止しました。",
                        "保存先の変更",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                Directory.CreateDirectory(newDirectory);

                // 生活計画データをコピー
                string oldLifePlanFile =
                    Path.Combine(oldDirectory, "lifeplan.json");

                if (File.Exists(oldLifePlanFile))
                {
                    File.Copy(
                        oldLifePlanFile,
                        newLifePlanFile,
                        overwrite: false);
                }

                // 支払方法マスタをコピー
                string oldPaymentMethodFile =
                    Path.Combine(oldDirectory, "paymentmethods.json");

                if (File.Exists(oldPaymentMethodFile))
                {
                    File.Copy(
                        oldPaymentMethodFile,
                        newPaymentMethodFile,
                        overwrite: false);
                }

                // サブスクリプションデータをコピー
                string oldSubscriptionFile =
                    Path.Combine(oldDirectory, "subscriptions.json");

                if (File.Exists(oldSubscriptionFile))
                {
                    File.Copy(
                        oldSubscriptionFile,
                        newSubscriptionFile,
                        overwrite: false);
                }

                // 家計簿データをコピー
                string oldHouseholdFile =
                    Path.Combine(oldDirectory, "household.json");

                if (File.Exists(oldHouseholdFile))
                {
                    File.Copy(
                        oldHouseholdFile,
                        newHouseholdFile,
                        overwrite: false);
                }

                // 履歴データをコピー
                string oldHistoryDirectory =
                    Path.Combine(oldDirectory, "History");

                if (Directory.Exists(oldHistoryDirectory))
                {
                    Directory.CreateDirectory(newHistoryDirectory);

                    foreach (string file in Directory.GetFiles(
                        oldHistoryDirectory, "*", SearchOption.AllDirectories))
                    {
                        string relativePath =
                            Path.GetRelativePath(oldHistoryDirectory, file);

                        string destination =
                            Path.Combine(newHistoryDirectory, relativePath);

                        string? destinationDirectory =
                            Path.GetDirectoryName(destination);

                        if (destinationDirectory != null)
                        {
                            Directory.CreateDirectory(destinationDirectory);
                        }

                        File.Copy(file, destination, overwrite: false);
                    }
                }
                // 家計簿履歴データをコピー
                string oldHouseholdHistoryDirectory =
                    Path.Combine(oldDirectory, "HouseholdHistory");

                if (Directory.Exists(oldHouseholdHistoryDirectory))
                {
                    Directory.CreateDirectory(
                        newHouseholdHistoryDirectory);

                    foreach (string file in Directory.GetFiles(
                        oldHouseholdHistoryDirectory,
                        "*",
                        SearchOption.AllDirectories))
                    {
                        string relativePath =
                            Path.GetRelativePath(
                                oldHouseholdHistoryDirectory,
                                file);

                        string destination =
                            Path.Combine(
                                newHouseholdHistoryDirectory,
                                relativePath);

                        string? destinationDirectory =
                            Path.GetDirectoryName(destination);

                        if (destinationDirectory != null)
                        {
                            Directory.CreateDirectory(
                                destinationDirectory);
                        }

                        File.Copy(
                            file,
                            destination,
                            overwrite: false);
                    }
                }

                // 新しい保存先を設定ファイルに記録
                AppSettingsStorage.SaveDirectory(newDirectory);

                // アプリが使用する保存先を切り替える
                LifePlanStorage.SetSaveDirectory(newDirectory);

                // 設定画面の表示を更新
                txtSavePath.Text = newDirectory;

                MessageBox.Show(
                    "保存先を変更しました。\n\n" +
                    "新しい保存先：\n" + newDirectory + "\n\n" +
                    "元のデータはそのまま残しています。",
                    "変更完了",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "保存先の変更に失敗しました。\n\n" + ex.Message,
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
