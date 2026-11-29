namespace lifeplanner
{
    partial class SubscriptionView
    {
        /// <summary> 
        /// 必要なデザイナー変数です。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 使用中のリソースをすべてクリーンアップします。
        /// </summary>
        /// <param name="disposing">マネージド リソースを破棄する場合は true を指定し、その他の場合は false を指定します。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region コンポーネント デザイナーで生成されたコード

        /// <summary> 
        /// デザイナー サポートに必要なメソッドです。このメソッドの内容を 
        /// コード エディターで変更しないでください。
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            lblTitle = new Label();
            panelSubDashboard = new Panel();
            lblSubActiveCount = new Label();
            lblSubAnnualTotal = new Label();
            lblSubMonthlyTotal = new Label();
            lblSubCountTitle = new Label();
            lblSubAnnualTitle = new Label();
            lblSubMonthlyTitle = new Label();
            panelSubSummary = new Panel();
            dgvSubSummary = new DataGridView();
            colSummaryMethod = new DataGridViewTextBoxColumn();
            colSummaryMonthly = new DataGridViewTextBoxColumn();
            colSummaryAnnual = new DataGridViewTextBoxColumn();
            colSummaryCount = new DataGridViewTextBoxColumn();
            lblSubSummaryTitle = new Label();
            panelSubList = new Panel();
            dgvSubscriptions = new DataGridView();
            colSubName = new DataGridViewTextBoxColumn();
            colSubAmount = new DataGridViewTextBoxColumn();
            colSubIsAnnual = new DataGridViewCheckBoxColumn();
            colSubMonthly = new DataGridViewTextBoxColumn();
            colSubPaymentMethod = new DataGridViewComboBoxColumn();
            colSubIsActive = new DataGridViewCheckBoxColumn();
            colSubMemo = new DataGridViewTextBoxColumn();
            lblSubListTitle = new Label();
            panelSubDashboard.SuspendLayout();
            panelSubSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSubSummary).BeginInit();
            panelSubList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSubscriptions).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Yu Gothic UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 128);
            lblTitle.Location = new Point(17, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(225, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "サブスクリプション管理";
            // 
            // panelSubDashboard
            // 
            panelSubDashboard.Controls.Add(lblSubActiveCount);
            panelSubDashboard.Controls.Add(lblSubAnnualTotal);
            panelSubDashboard.Controls.Add(lblSubMonthlyTotal);
            panelSubDashboard.Controls.Add(lblSubCountTitle);
            panelSubDashboard.Controls.Add(lblSubAnnualTitle);
            panelSubDashboard.Controls.Add(lblSubMonthlyTitle);
            panelSubDashboard.Controls.Add(lblTitle);
            panelSubDashboard.Dock = DockStyle.Top;
            panelSubDashboard.Location = new Point(0, 0);
            panelSubDashboard.Name = "panelSubDashboard";
            panelSubDashboard.Size = new Size(1084, 160);
            panelSubDashboard.TabIndex = 1;
            // 
            // lblSubActiveCount
            // 
            lblSubActiveCount.AutoSize = true;
            lblSubActiveCount.Font = new Font("Yu Gothic UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 128);
            lblSubActiveCount.ForeColor = Color.Black;
            lblSubActiveCount.Location = new Point(570, 100);
            lblSubActiveCount.Name = "lblSubActiveCount";
            lblSubActiveCount.Size = new Size(70, 45);
            lblSubActiveCount.TabIndex = 6;
            lblSubActiveCount.Text = "0件";
            // 
            // lblSubAnnualTotal
            // 
            lblSubAnnualTotal.AutoSize = true;
            lblSubAnnualTotal.Font = new Font("Yu Gothic UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 128);
            lblSubAnnualTotal.ForeColor = Color.Black;
            lblSubAnnualTotal.Location = new Point(300, 100);
            lblSubAnnualTotal.Name = "lblSubAnnualTotal";
            lblSubAnnualTotal.Size = new Size(70, 45);
            lblSubAnnualTotal.TabIndex = 5;
            lblSubAnnualTotal.Text = "0円";
            // 
            // lblSubMonthlyTotal
            // 
            lblSubMonthlyTotal.AutoSize = true;
            lblSubMonthlyTotal.Font = new Font("Yu Gothic UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 128);
            lblSubMonthlyTotal.ForeColor = Color.Black;
            lblSubMonthlyTotal.Location = new Point(30, 100);
            lblSubMonthlyTotal.Name = "lblSubMonthlyTotal";
            lblSubMonthlyTotal.Size = new Size(70, 45);
            lblSubMonthlyTotal.TabIndex = 4;
            lblSubMonthlyTotal.Text = "0円";
            lblSubMonthlyTotal.Click += lblSubMonthlyTotal_Click;
            // 
            // lblSubCountTitle
            // 
            lblSubCountTitle.AutoSize = true;
            lblSubCountTitle.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 128);
            lblSubCountTitle.ForeColor = Color.DimGray;
            lblSubCountTitle.Location = new Point(570, 70);
            lblSubCountTitle.Name = "lblSubCountTitle";
            lblSubCountTitle.Size = new Size(120, 21);
            lblSubCountTitle.TabIndex = 3;
            lblSubCountTitle.Text = "契約中サービス数";
            // 
            // lblSubAnnualTitle
            // 
            lblSubAnnualTitle.AutoSize = true;
            lblSubAnnualTitle.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 128);
            lblSubAnnualTitle.ForeColor = Color.DimGray;
            lblSubAnnualTitle.Location = new Point(300, 70);
            lblSubAnnualTitle.Name = "lblSubAnnualTitle";
            lblSubAnnualTitle.Size = new Size(106, 21);
            lblSubAnnualTitle.TabIndex = 2;
            lblSubAnnualTitle.Text = "年額換算合計";
            // 
            // lblSubMonthlyTitle
            // 
            lblSubMonthlyTitle.AutoSize = true;
            lblSubMonthlyTitle.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 128);
            lblSubMonthlyTitle.ForeColor = Color.DimGray;
            lblSubMonthlyTitle.Location = new Point(30, 70);
            lblSubMonthlyTitle.Name = "lblSubMonthlyTitle";
            lblSubMonthlyTitle.Size = new Size(106, 21);
            lblSubMonthlyTitle.TabIndex = 1;
            lblSubMonthlyTitle.Text = "月額換算合計";
            // 
            // panelSubSummary
            // 
            panelSubSummary.Controls.Add(dgvSubSummary);
            panelSubSummary.Controls.Add(lblSubSummaryTitle);
            panelSubSummary.Dock = DockStyle.Top;
            panelSubSummary.Location = new Point(0, 160);
            panelSubSummary.Name = "panelSubSummary";
            panelSubSummary.Size = new Size(1084, 220);
            panelSubSummary.TabIndex = 2;
            // 
            // dgvSubSummary
            // 
            dgvSubSummary.AllowUserToAddRows = false;
            dgvSubSummary.AllowUserToDeleteRows = false;
            dgvSubSummary.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvSubSummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSubSummary.BackgroundColor = Color.White;
            dgvSubSummary.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSubSummary.Columns.AddRange(new DataGridViewColumn[] { colSummaryMethod, colSummaryMonthly, colSummaryAnnual, colSummaryCount });
            dgvSubSummary.Location = new Point(17, 35);
            dgvSubSummary.MultiSelect = false;
            dgvSubSummary.Name = "dgvSubSummary";
            dgvSubSummary.ReadOnly = true;
            dgvSubSummary.RowHeadersVisible = false;
            dgvSubSummary.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSubSummary.Size = new Size(1050, 170);
            dgvSubSummary.TabIndex = 1;
            // 
            // colSummaryMethod
            // 
            colSummaryMethod.FillWeight = 40F;
            colSummaryMethod.HeaderText = "支払方法";
            colSummaryMethod.Name = "colSummaryMethod";
            colSummaryMethod.ReadOnly = true;
            colSummaryMethod.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colSummaryMonthly
            // 
            colSummaryMonthly.FillWeight = 25F;
            colSummaryMonthly.HeaderText = "月額換算";
            colSummaryMonthly.Name = "colSummaryMonthly";
            colSummaryMonthly.ReadOnly = true;
            colSummaryMonthly.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colSummaryAnnual
            // 
            colSummaryAnnual.FillWeight = 25F;
            colSummaryAnnual.HeaderText = "年額換算";
            colSummaryAnnual.Name = "colSummaryAnnual";
            colSummaryAnnual.ReadOnly = true;
            colSummaryAnnual.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colSummaryCount
            // 
            colSummaryCount.FillWeight = 10F;
            colSummaryCount.HeaderText = "契約数";
            colSummaryCount.Name = "colSummaryCount";
            colSummaryCount.ReadOnly = true;
            colSummaryCount.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // lblSubSummaryTitle
            // 
            lblSubSummaryTitle.AutoSize = true;
            lblSubSummaryTitle.Font = new Font("Yu Gothic UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 128);
            lblSubSummaryTitle.ForeColor = Color.Black;
            lblSubSummaryTitle.Location = new Point(17, 5);
            lblSubSummaryTitle.Name = "lblSubSummaryTitle";
            lblSubSummaryTitle.Size = new Size(122, 21);
            lblSubSummaryTitle.TabIndex = 0;
            lblSubSummaryTitle.Text = "支払方法別集計";
            // 
            // panelSubList
            // 
            panelSubList.Controls.Add(dgvSubscriptions);
            panelSubList.Controls.Add(lblSubListTitle);
            panelSubList.Dock = DockStyle.Fill;
            panelSubList.Location = new Point(0, 380);
            panelSubList.Name = "panelSubList";
            panelSubList.Size = new Size(1084, 381);
            panelSubList.TabIndex = 3;
            // 
            // dgvSubscriptions
            // 
            dgvSubscriptions.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvSubscriptions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSubscriptions.BackgroundColor = Color.White;
            dgvSubscriptions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSubscriptions.Columns.AddRange(new DataGridViewColumn[] { colSubName, colSubAmount, colSubIsAnnual, colSubMonthly, colSubPaymentMethod, colSubIsActive, colSubMemo });
            dgvSubscriptions.Location = new Point(17, 35);
            dgvSubscriptions.MultiSelect = false;
            dgvSubscriptions.Name = "dgvSubscriptions";
            dgvSubscriptions.Size = new Size(1050, 330);
            dgvSubscriptions.TabIndex = 1;
            // 
            // colSubName
            // 
            colSubName.FillWeight = 25F;
            colSubName.HeaderText = "サービス名";
            colSubName.Name = "colSubName";
            colSubName.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colSubAmount
            // 
            colSubAmount.FillWeight = 15F;
            colSubAmount.HeaderText = "契約金額";
            colSubAmount.Name = "colSubAmount";
            colSubAmount.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colSubIsAnnual
            // 
            colSubIsAnnual.FillWeight = 6F;
            colSubIsAnnual.HeaderText = "年額";
            colSubIsAnnual.Name = "colSubIsAnnual";
            // 
            // colSubMonthly
            // 
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle1.BackColor = Color.Gainsboro;
            colSubMonthly.DefaultCellStyle = dataGridViewCellStyle1;
            colSubMonthly.FillWeight = 15F;
            colSubMonthly.HeaderText = "月額換算";
            colSubMonthly.Name = "colSubMonthly";
            colSubMonthly.ReadOnly = true;
            colSubMonthly.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colSubPaymentMethod
            // 
            colSubPaymentMethod.FillWeight = 18F;
            colSubPaymentMethod.HeaderText = "支払方法";
            colSubPaymentMethod.Name = "colSubPaymentMethod";
            // 
            // colSubIsActive
            // 
            colSubIsActive.FillWeight = 8F;
            colSubIsActive.HeaderText = "契約中";
            colSubIsActive.Name = "colSubIsActive";
            // 
            // colSubMemo
            // 
            colSubMemo.FillWeight = 13F;
            colSubMemo.HeaderText = "備考";
            colSubMemo.Name = "colSubMemo";
            colSubMemo.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // lblSubListTitle
            // 
            lblSubListTitle.AutoSize = true;
            lblSubListTitle.Font = new Font("Yu Gothic UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 128);
            lblSubListTitle.ForeColor = Color.Black;
            lblSubListTitle.Location = new Point(17, 5);
            lblSubListTitle.Name = "lblSubListTitle";
            lblSubListTitle.Size = new Size(149, 21);
            lblSubListTitle.TabIndex = 0;
            lblSubListTitle.Text = "サブスクリプション一覧";
            // 
            // SubscriptionView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(panelSubList);
            Controls.Add(panelSubSummary);
            Controls.Add(panelSubDashboard);
            Name = "SubscriptionView";
            Size = new Size(1084, 761);
            panelSubDashboard.ResumeLayout(false);
            panelSubDashboard.PerformLayout();
            panelSubSummary.ResumeLayout(false);
            panelSubSummary.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSubSummary).EndInit();
            panelSubList.ResumeLayout(false);
            panelSubList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSubscriptions).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private Panel panelSubDashboard;
        private Panel panelSubSummary;
        private Panel panelSubList;
        private Label lblSubCountTitle;
        private Label lblSubAnnualTitle;
        private Label lblSubMonthlyTitle;
        private Label lblSubAnnualTotal;
        private Label lblSubMonthlyTotal;
        private Label lblSubActiveCount;
        private Label lblSubSummaryTitle;
        private DataGridView dgvSubSummary;
        private DataGridViewTextBoxColumn colSummaryMethod;
        private DataGridViewTextBoxColumn colSummaryMonthly;
        private DataGridViewTextBoxColumn colSummaryAnnual;
        private DataGridViewTextBoxColumn colSummaryCount;
        private DataGridView dgvSubscriptions;
        private Label lblSubListTitle;
        private DataGridViewTextBoxColumn colSubName;
        private DataGridViewTextBoxColumn colSubAmount;
        private DataGridViewCheckBoxColumn colSubIsAnnual;
        private DataGridViewTextBoxColumn colSubMonthly;
        private DataGridViewComboBoxColumn colSubPaymentMethod;
        private DataGridViewCheckBoxColumn colSubIsActive;
        private DataGridViewTextBoxColumn colSubMemo;
    }
}
