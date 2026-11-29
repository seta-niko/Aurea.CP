namespace lifeplanner
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                // タイトルロゴ画像の解放
                appLogo.Image?.Dispose();

                if (components != null)
                {
                    components.Dispose();
                }
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelMenu = new Panel();
            btnHousehold = new Button();
            btnSave = new Button();
            lblAppName = new Label();
            btnSettings = new Button();
            btnSubscription = new Button();
            btnLifePlan = new Button();
            panelMain = new Panel();
            panelMenu.SuspendLayout();
            SuspendLayout();
            // 
            // panelMenu
            // 
            panelMenu.BackColor = Color.Gainsboro;
            panelMenu.Controls.Add(btnHousehold);
            panelMenu.Controls.Add(btnSave);
            panelMenu.Controls.Add(lblAppName);
            panelMenu.Controls.Add(btnSettings);
            panelMenu.Controls.Add(btnSubscription);
            panelMenu.Controls.Add(btnLifePlan);
            panelMenu.Dock = DockStyle.Left;
            panelMenu.Location = new Point(0, 0);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(180, 761);
            panelMenu.TabIndex = 0;
            // 
            // btnHousehold
            // 
            btnHousehold.BackColor = Color.White;
            btnHousehold.Cursor = Cursors.Hand;
            btnHousehold.FlatStyle = FlatStyle.Flat;
            btnHousehold.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 128);
            btnHousehold.Location = new Point(11, 113);
            btnHousehold.Name = "btnHousehold";
            btnHousehold.Size = new Size(160, 45);
            btnHousehold.TabIndex = 5;
            btnHousehold.Text = "家計簿";
            btnHousehold.TextAlign = ContentAlignment.MiddleLeft;
            btnHousehold.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnSave.Location = new Point(10, 446);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(160, 45);
            btnSave.TabIndex = 4;
            btnSave.Text = "保存";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // lblAppName
            // 
            lblAppName.AutoSize = true;
            lblAppName.Font = new Font("Noto Sans JP", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAppName.Location = new Point(10, 15);
            lblAppName.Name = "lblAppName";
            lblAppName.Size = new Size(131, 30);
            lblAppName.TabIndex = 3;
            lblAppName.Text = "LifePlanner";
            // 
            // btnSettings
            // 
            btnSettings.BackColor = Color.White;
            btnSettings.Cursor = Cursors.Hand;
            btnSettings.FlatStyle = FlatStyle.Flat;
            btnSettings.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 128);
            btnSettings.Location = new Point(12, 215);
            btnSettings.Name = "btnSettings";
            btnSettings.Size = new Size(160, 45);
            btnSettings.TabIndex = 2;
            btnSettings.Text = "設定";
            btnSettings.TextAlign = ContentAlignment.MiddleLeft;
            btnSettings.UseVisualStyleBackColor = false;
            // 
            // btnSubscription
            // 
            btnSubscription.BackColor = Color.White;
            btnSubscription.Cursor = Cursors.Hand;
            btnSubscription.FlatStyle = FlatStyle.Flat;
            btnSubscription.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 128);
            btnSubscription.Location = new Point(11, 164);
            btnSubscription.Name = "btnSubscription";
            btnSubscription.Size = new Size(160, 45);
            btnSubscription.TabIndex = 1;
            btnSubscription.Text = "サブスク管理";
            btnSubscription.TextAlign = ContentAlignment.MiddleLeft;
            btnSubscription.UseVisualStyleBackColor = false;
            // 
            // btnLifePlan
            // 
            btnLifePlan.BackColor = Color.White;
            btnLifePlan.Cursor = Cursors.Hand;
            btnLifePlan.FlatStyle = FlatStyle.Flat;
            btnLifePlan.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 128);
            btnLifePlan.Location = new Point(11, 62);
            btnLifePlan.Name = "btnLifePlan";
            btnLifePlan.Size = new Size(160, 45);
            btnLifePlan.TabIndex = 0;
            btnLifePlan.Text = "生活計画";
            btnLifePlan.TextAlign = ContentAlignment.MiddleLeft;
            btnLifePlan.UseVisualStyleBackColor = false;
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.White;
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(180, 0);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(1084, 761);
            panelMain.TabIndex = 1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1264, 761);
            Controls.Add(panelMain);
            Controls.Add(panelMenu);
            MinimumSize = new Size(1024, 700);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "生活計画";
            panelMenu.ResumeLayout(false);
            panelMenu.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelMenu;
        private Panel panelMain;
        private Button btnSettings;
        private Button btnSubscription;
        private Button btnLifePlan;
        private Label lblAppName;
        private Button btnSave;
        private Button btnHousehold;
    }
}
