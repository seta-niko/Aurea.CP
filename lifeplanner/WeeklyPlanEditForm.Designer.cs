namespace lifeplanner
{
    partial class WeeklyPlanEditForm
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
            blStartBalance = new Label();
            lblWeeklyTarget = new Label();
            lblBudgetTitle = new Label();
            lblBudgetValue = new Label();
            nudStartBalance = new NumericUpDown();
            nudWeeklyTarget = new NumericUpDown();
            btnOK = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)nudStartBalance).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudWeeklyTarget).BeginInit();
            SuspendLayout();
            // 
            // blStartBalance
            // 
            blStartBalance.AutoSize = true;
            blStartBalance.Location = new Point(54, 23);
            blStartBalance.Name = "blStartBalance";
            blStartBalance.Size = new Size(55, 15);
            blStartBalance.TabIndex = 0;
            blStartBalance.Text = "週初残高";
            // 
            // lblWeeklyTarget
            // 
            lblWeeklyTarget.AutoSize = true;
            lblWeeklyTarget.Location = new Point(54, 95);
            lblWeeklyTarget.Name = "lblWeeklyTarget";
            lblWeeklyTarget.Size = new Size(79, 15);
            lblWeeklyTarget.TabIndex = 1;
            lblWeeklyTarget.Text = "週次目標残高";
            // 
            // lblBudgetTitle
            // 
            lblBudgetTitle.AutoSize = true;
            lblBudgetTitle.Location = new Point(54, 171);
            lblBudgetTitle.Name = "lblBudgetTitle";
            lblBudgetTitle.Size = new Size(55, 15);
            lblBudgetTitle.TabIndex = 2;
            lblBudgetTitle.Text = "週間予算";
            // 
            // lblBudgetValue
            // 
            lblBudgetValue.AutoSize = true;
            lblBudgetValue.Location = new Point(203, 171);
            lblBudgetValue.Name = "lblBudgetValue";
            lblBudgetValue.Size = new Size(19, 15);
            lblBudgetValue.TabIndex = 3;
            lblBudgetValue.Text = "\\0";
            // 
            // nudStartBalance
            // 
            nudStartBalance.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            nudStartBalance.Location = new Point(32, 55);
            nudStartBalance.Maximum = new decimal(new int[] { 999999999, 0, 0, 0 });
            nudStartBalance.Name = "nudStartBalance";
            nudStartBalance.Size = new Size(300, 23);
            nudStartBalance.TabIndex = 4;
            nudStartBalance.TextAlign = HorizontalAlignment.Right;
            nudStartBalance.ThousandsSeparator = true;
            // 
            // nudWeeklyTarget
            // 
            nudWeeklyTarget.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            nudWeeklyTarget.Location = new Point(32, 119);
            nudWeeklyTarget.Maximum = new decimal(new int[] { 999999999, 0, 0, 0 });
            nudWeeklyTarget.Name = "nudWeeklyTarget";
            nudWeeklyTarget.Size = new Size(300, 23);
            nudWeeklyTarget.TabIndex = 5;
            nudWeeklyTarget.TextAlign = HorizontalAlignment.Right;
            nudWeeklyTarget.ThousandsSeparator = true;
            // 
            // btnOK
            // 
            btnOK.DialogResult = DialogResult.OK;
            btnOK.Location = new Point(132, 200);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(90, 30);
            btnOK.TabIndex = 6;
            btnOK.Text = "OK";
            btnOK.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(228, 200);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(90, 30);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "キャンセル";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // WeeklyPlanEditForm
            // 
            AcceptButton = btnOK;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnCancel;
            ClientSize = new Size(344, 241);
            Controls.Add(btnCancel);
            Controls.Add(btnOK);
            Controls.Add(nudWeeklyTarget);
            Controls.Add(nudStartBalance);
            Controls.Add(lblBudgetValue);
            Controls.Add(lblBudgetTitle);
            Controls.Add(lblWeeklyTarget);
            Controls.Add(blStartBalance);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "WeeklyPlanEditForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "週次計画の編集";
            ((System.ComponentModel.ISupportInitialize)nudStartBalance).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudWeeklyTarget).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label blStartBalance;
        private Label lblWeeklyTarget;
        private Label lblBudgetTitle;
        private Label lblBudgetValue;
        private NumericUpDown nudStartBalance;
        private NumericUpDown nudWeeklyTarget;
        private Button btnOK;
        private Button btnCancel;
    }
}