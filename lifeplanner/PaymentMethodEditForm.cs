using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace lifeplanner
{
    public partial class PaymentMethodEditForm : Form
    {
        private Label lblDialogTitle = new Label();
        // 入力された支払方法名
        public string PaymentMethodName =>
            txtPaymentMethodName.Text.Trim();

        // 入力された有効状態
        public bool IsActive =>
            chkIsActive.Checked;

        // 新規登録用コンストラクター
        public PaymentMethodEditForm()
        {
            InitializeComponent();
            ApplyDialogTheme();

            // OKボタンのクリック処理
            btnOK.Click += ConfirmPaymentMethod;
        }

        // 編集用コンストラクター
        public PaymentMethodEditForm(
            string name,
            bool isActive) : this()
        {
            // フォームのタイトルを変更
            Text = "支払方法の編集";
            lblDialogTitle.Text = Text;


            // 登録済みの支払方法名を表示
            txtPaymentMethodName.Text = name;

            // 登録済みの有効状態を反映
            chkIsActive.Checked = isActive;
        }

        private void ApplyDialogTheme()
        {
            SuspendLayout();

            ClientSize = new Size(440, 280);
            BackColor = AppTheme.BackgroundColor;
            ForeColor = AppTheme.TextColor;

            Font = new Font(
                AppTheme.MainFontName, 10F);

            // 日本語タイトル
            lblDialogTitle.Text = Text;
            lblDialogTitle.Location = new Point(28, 20);
            lblDialogTitle.Size = new Size(384, 34);
            lblDialogTitle.Font = new Font(
                AppTheme.TitleFontName,
                16F,
                FontStyle.Bold);
            lblDialogTitle.ForeColor = AppTheme.TextColor;

            // 英語サブタイトル
            Label lblSubtitle = new Label
            {
                Text = "PAYMENT METHOD EDIT",
                Location = new Point(28, 56),
                Size = new Size(384, 20),
                Font = new Font(
                    AppTheme.EnglishFontName, 9F),
                ForeColor = AppTheme.AccentColor
            };

            Panel panelLine = new Panel
            {
                Location = new Point(24, 86),
                Size = new Size(392, 1),
                BackColor = AppTheme.AccentColor
            };

            // 支払方法名
            lblPaymentMethodName.Text = "支払方法名";
            lblPaymentMethodName.Location = new Point(28, 106);

            txtPaymentMethodName.Location = new Point(24, 132);
            txtPaymentMethodName.Size = new Size(392, 32);
            txtPaymentMethodName.BackColor = AppTheme.PanelColor;
            txtPaymentMethodName.ForeColor = AppTheme.TextColor;
            txtPaymentMethodName.BorderStyle = BorderStyle.FixedSingle;
            txtPaymentMethodName.Font = new Font(
                AppTheme.MainFontName, 12F);

            // 有効チェックボックス
            chkIsActive.Location = new Point(28, 180);
            chkIsActive.ForeColor = AppTheme.TextColor;

            // キャンセルボタン
            btnCancel.Location = new Point(164, 212);
            btnCancel.Size = new Size(120, 44);

            // 確定ボタン
            btnOK.Text = "確定";
            btnOK.Location = new Point(296, 212);
            btnOK.Size = new Size(120, 44);

            AppTheme.ApplyButtonStyle(btnCancel);
            AppTheme.ApplyButtonStyle(btnOK);

            btnCancel.FlatAppearance.BorderColor =
                Color.FromArgb(48, 53, 60);

            Controls.AddRange(new Control[]
            {
        lblDialogTitle,
        lblSubtitle,
        panelLine
            });

            ResumeLayout(true);
        }

        // 支払方法の入力内容を確認する
        private void ConfirmPaymentMethod(
    object? sender,
    EventArgs e)
        {
            // 支払方法名の空欄チェック
            if (string.IsNullOrWhiteSpace(PaymentMethodName))
            {
                MessageBox.Show(
                    "支払方法名を入力してください。",
                    "入力内容の確認",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtPaymentMethodName.Focus();

                return;
            }

            // 入力内容を確定
            DialogResult = DialogResult.OK;

            Close();
        }
    }
    }
