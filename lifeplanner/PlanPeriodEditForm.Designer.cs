namespace lifeplanner
{
    partial class PlanPeriodEditForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dtpEndDate = new DateTimePicker();
            lblStartDate = new Label();
            dtpStartDate = new DateTimePicker();
            lblEndDate = new Label();
            lblWeekMode = new Label();
            rdoStartDate = new RadioButton();
            rdoWeekday = new RadioButton();
            lblWeekday = new Label();
            cmbWeekday = new ComboBox();
            lblTotalDays = new Label();
            lblWeekCount = new Label();
            btnOK = new Button();
            btnCancel = new Button();
            btnNextPeriod = new Button();
            SuspendLayout();
            // 
            // dtpEndDate
            // 
            dtpEndDate.CustomFormat = "yyyy/MM/dd";
            dtpEndDate.Format = DateTimePickerFormat.Custom;
            dtpEndDate.Location = new Point(30, 103);
            dtpEndDate.Name = "dtpEndDate";
            dtpEndDate.Size = new Size(300, 23);
            dtpEndDate.TabIndex = 3;
            // 
            // lblStartDate
            // 
            lblStartDate.AutoSize = true;
            lblStartDate.Location = new Point(29, 22);
            lblStartDate.Name = "lblStartDate";
            lblStartDate.Size = new Size(43, 15);
            lblStartDate.TabIndex = 0;
            lblStartDate.Text = "開始日";
            // 
            // dtpStartDate
            // 
            dtpStartDate.CustomFormat = "yyyy/MM/dd";
            dtpStartDate.Format = DateTimePickerFormat.Custom;
            dtpStartDate.Location = new Point(30, 43);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(300, 23);
            dtpStartDate.TabIndex = 1;
            // 
            // lblEndDate
            // 
            lblEndDate.AutoSize = true;
            lblEndDate.Location = new Point(30, 85);
            lblEndDate.Name = "lblEndDate";
            lblEndDate.Size = new Size(43, 15);
            lblEndDate.TabIndex = 2;
            lblEndDate.Text = "終了日";
            // 
            // lblWeekMode
            // 
            lblWeekMode.AutoSize = true;
            lblWeekMode.Location = new Point(31, 147);
            lblWeekMode.Name = "lblWeekMode";
            lblWeekMode.Size = new Size(63, 15);
            lblWeekMode.TabIndex = 4;
            lblWeekMode.Text = "週間区切り";
            // 
            // rdoStartDate
            // 
            rdoStartDate.AutoSize = true;
            rdoStartDate.Checked = true;
            rdoStartDate.Location = new Point(34, 164);
            rdoStartDate.Name = "rdoStartDate";
            rdoStartDate.Size = new Size(146, 19);
            rdoStartDate.TabIndex = 5;
            rdoStartDate.TabStop = true;
            rdoStartDate.Text = "計画開始日を基準とする";
            rdoStartDate.UseVisualStyleBackColor = true;
            // 
            // rdoWeekday
            // 
            rdoWeekday.AutoSize = true;
            rdoWeekday.Location = new Point(35, 184);
            rdoWeekday.Name = "rdoWeekday";
            rdoWeekday.Size = new Size(134, 19);
            rdoWeekday.TabIndex = 6;
            rdoWeekday.TabStop = true;
            rdoWeekday.Text = "指定曜日を基準とする";
            rdoWeekday.UseVisualStyleBackColor = true;
            // 
            // lblWeekday
            // 
            lblWeekday.AutoSize = true;
            lblWeekday.Location = new Point(51, 205);
            lblWeekday.Name = "lblWeekday";
            lblWeekday.Size = new Size(55, 15);
            lblWeekday.TabIndex = 7;
            lblWeekday.Text = "開始曜日";
            // 
            // cmbWeekday
            // 
            cmbWeekday.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbWeekday.Enabled = false;
            cmbWeekday.FormattingEnabled = true;
            cmbWeekday.Items.AddRange(new object[] { "月曜日", "火曜日", "水曜日", "木曜日", "金曜日", "土曜日", "日曜日" });
            cmbWeekday.Location = new Point(106, 204);
            cmbWeekday.Name = "cmbWeekday";
            cmbWeekday.Size = new Size(150, 23);
            cmbWeekday.TabIndex = 8;
            // 
            // lblTotalDays
            // 
            lblTotalDays.AutoSize = true;
            lblTotalDays.Location = new Point(48, 253);
            lblTotalDays.Name = "lblTotalDays";
            lblTotalDays.Size = new Size(85, 15);
            lblTotalDays.TabIndex = 9;
            lblTotalDays.Text = "管理日数：0日";
            // 
            // lblWeekCount
            // 
            lblWeekCount.AutoSize = true;
            lblWeekCount.Location = new Point(50, 272);
            lblWeekCount.Name = "lblWeekCount";
            lblWeekCount.Size = new Size(79, 15);
            lblWeekCount.TabIndex = 10;
            lblWeekCount.Text = "週間タブ数：0";
            // 
            // btnOK
            // 
            btnOK.DialogResult = DialogResult.OK;
            btnOK.Location = new Point(151, 326);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(90, 30);
            btnOK.TabIndex = 11;
            btnOK.Text = "OK";
            btnOK.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(262, 326);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(90, 30);
            btnCancel.TabIndex = 12;
            btnCancel.Text = "キャンセル";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnNextPeriod
            // 
            btnNextPeriod.Location = new Point(21, 321);
            btnNextPeriod.Name = "btnNextPeriod";
            btnNextPeriod.Size = new Size(112, 40);
            btnNextPeriod.TabIndex = 13;
            btnNextPeriod.Text = "次期計画を作成";
            btnNextPeriod.UseVisualStyleBackColor = true;
            btnNextPeriod.Click += btnNextPeriod_Click;
            // 
            // PlanPeriodEditForm
            // 
            AcceptButton = btnOK;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnCancel;
            ClientSize = new Size(364, 390);
            Controls.Add(btnNextPeriod);
            Controls.Add(btnCancel);
            Controls.Add(btnOK);
            Controls.Add(lblWeekCount);
            Controls.Add(lblTotalDays);
            Controls.Add(cmbWeekday);
            Controls.Add(lblWeekday);
            Controls.Add(rdoWeekday);
            Controls.Add(rdoStartDate);
            Controls.Add(lblWeekMode);
            Controls.Add(dtpEndDate);
            Controls.Add(lblEndDate);
            Controls.Add(dtpStartDate);
            Controls.Add(lblStartDate);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "PlanPeriodEditForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "生活計画期間の設定";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblStartDate;
        private DateTimePicker dtpStartDate;
        private Label lblEndDate;
        private DateTimePicker dtpEndDate;
        private Label lblWeekMode;
        private RadioButton rdoStartDate;
        private RadioButton rdoWeekday;
        private Label lblWeekday;
        private ComboBox cmbWeekday;
        private Label lblTotalDays;
        private Label lblWeekCount;
        private Button btnOK;
        private Button btnCancel;
        private Button btnNextPeriod;
    }
}