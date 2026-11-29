namespace lifeplanner
{
    partial class HouseholdView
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
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            panelHeader = new Panel();
            panelHeaderLine = new Panel();
            lblHouseholdPeriod = new Label();
            lblHouseholdSubtitle = new Label();
            lblHouseholdTitle = new Label();
            panelSummary = new Panel();
            tlpSummary = new TableLayoutPanel();
            panelWalletCard = new Panel();
            lblWalletBalance = new Label();
            lblWalletSubtitle = new Label();
            lblWalletTitle = new Label();
            panelExpenseCard = new Panel();
            lblMonthlyExpense = new Label();
            lblExpenseSubtitle = new Label();
            lblExpenseTitle = new Label();
            panelTransactions = new Panel();
            dgvHouseholdTransactions = new DataGridView();
            colHouseholdDate = new DataGridViewTextBoxColumn();
            colHouseholdCategory = new DataGridViewComboBoxColumn();
            colHouseholdDescription = new DataGridViewTextBoxColumn();
            colHouseholdExpense = new DataGridViewTextBoxColumn();
            colHouseholdIncome = new DataGridViewTextBoxColumn();
            colHouseholdMemo = new DataGridViewTextBoxColumn();
            panelTransactionsHeader = new Panel();
            lblTransactionsSubtitle = new Label();
            lblTransactionsTitle = new Label();
            panelFooter = new Panel();
            btnHouseholdDelete = new Button();
            btnHouseholdHistory = new Button();
            btnWalletAdjustment = new Button();
            panelHeader.SuspendLayout();
            panelSummary.SuspendLayout();
            tlpSummary.SuspendLayout();
            panelWalletCard.SuspendLayout();
            panelExpenseCard.SuspendLayout();
            panelTransactions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHouseholdTransactions).BeginInit();
            panelTransactionsHeader.SuspendLayout();
            panelFooter.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.Controls.Add(panelHeaderLine);
            panelHeader.Controls.Add(lblHouseholdPeriod);
            panelHeader.Controls.Add(lblHouseholdSubtitle);
            panelHeader.Controls.Add(lblHouseholdTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(24, 24);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1036, 96);
            panelHeader.TabIndex = 0;
            // 
            // panelHeaderLine
            // 
            panelHeaderLine.BackColor = Color.FromArgb(212, 175, 110);
            panelHeaderLine.Dock = DockStyle.Bottom;
            panelHeaderLine.Location = new Point(0, 95);
            panelHeaderLine.Name = "panelHeaderLine";
            panelHeaderLine.Size = new Size(1036, 1);
            panelHeaderLine.TabIndex = 3;
            // 
            // lblHouseholdPeriod
            // 
            lblHouseholdPeriod.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblHouseholdPeriod.BackColor = Color.Transparent;
            lblHouseholdPeriod.Font = new Font("Yu Gothic UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 128);
            lblHouseholdPeriod.ForeColor = Color.FromArgb(212, 175, 110);
            lblHouseholdPeriod.Location = new Point(811, 9);
            lblHouseholdPeriod.Name = "lblHouseholdPeriod";
            lblHouseholdPeriod.Size = new Size(200, 40);
            lblHouseholdPeriod.TabIndex = 2;
            lblHouseholdPeriod.Text = "2026年11月";
            lblHouseholdPeriod.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblHouseholdSubtitle
            // 
            lblHouseholdSubtitle.AutoSize = true;
            lblHouseholdSubtitle.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHouseholdSubtitle.ForeColor = Color.FromArgb(212, 175, 110);
            lblHouseholdSubtitle.Location = new Point(4, 52);
            lblHouseholdSubtitle.Name = "lblHouseholdSubtitle";
            lblHouseholdSubtitle.Size = new Size(134, 17);
            lblHouseholdSubtitle.TabIndex = 1;
            lblHouseholdSubtitle.Text = "HOUSEHOLD LEDGER";
            // 
            // lblHouseholdTitle
            // 
            lblHouseholdTitle.AutoSize = true;
            lblHouseholdTitle.BackColor = Color.Transparent;
            lblHouseholdTitle.Font = new Font("Yu Gothic UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 128);
            lblHouseholdTitle.Location = new Point(0, 4);
            lblHouseholdTitle.Name = "lblHouseholdTitle";
            lblHouseholdTitle.Size = new Size(116, 45);
            lblHouseholdTitle.TabIndex = 0;
            lblHouseholdTitle.Text = "家計簿";
            // 
            // panelSummary
            // 
            panelSummary.Controls.Add(tlpSummary);
            panelSummary.Dock = DockStyle.Top;
            panelSummary.Location = new Point(24, 120);
            panelSummary.Name = "panelSummary";
            panelSummary.Padding = new Padding(0, 16, 0, 16);
            panelSummary.Size = new Size(1036, 156);
            panelSummary.TabIndex = 1;
            // 
            // tlpSummary
            // 
            tlpSummary.ColumnCount = 2;
            tlpSummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpSummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpSummary.Controls.Add(panelWalletCard, 0, 0);
            tlpSummary.Controls.Add(panelExpenseCard, 1, 0);
            tlpSummary.Dock = DockStyle.Fill;
            tlpSummary.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            tlpSummary.Location = new Point(0, 16);
            tlpSummary.Margin = new Padding(0);
            tlpSummary.Name = "tlpSummary";
            tlpSummary.RowCount = 1;
            tlpSummary.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpSummary.Size = new Size(1036, 124);
            tlpSummary.TabIndex = 0;
            // 
            // panelWalletCard
            // 
            panelWalletCard.BackColor = Color.FromArgb(30, 34, 40);
            panelWalletCard.Controls.Add(lblWalletBalance);
            panelWalletCard.Controls.Add(lblWalletSubtitle);
            panelWalletCard.Controls.Add(lblWalletTitle);
            panelWalletCard.Dock = DockStyle.Fill;
            panelWalletCard.Location = new Point(0, 0);
            panelWalletCard.Margin = new Padding(0, 0, 8, 0);
            panelWalletCard.Name = "panelWalletCard";
            panelWalletCard.Padding = new Padding(16, 12, 16, 12);
            panelWalletCard.Size = new Size(510, 124);
            panelWalletCard.TabIndex = 0;
            // 
            // lblWalletBalance
            // 
            lblWalletBalance.AutoSize = true;
            lblWalletBalance.BackColor = Color.Transparent;
            lblWalletBalance.Font = new Font("Segoe UI Semibold", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWalletBalance.Location = new Point(12, 55);
            lblWalletBalance.Name = "lblWalletBalance";
            lblWalletBalance.Size = new Size(151, 50);
            lblWalletBalance.TabIndex = 2;
            lblWalletBalance.Text = "¥12,500";
            // 
            // lblWalletSubtitle
            // 
            lblWalletSubtitle.AutoSize = true;
            lblWalletSubtitle.BackColor = Color.Transparent;
            lblWalletSubtitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblWalletSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
            lblWalletSubtitle.Location = new Point(16, 32);
            lblWalletSubtitle.Name = "lblWalletSubtitle";
            lblWalletSubtitle.Size = new Size(106, 15);
            lblWalletSubtitle.TabIndex = 1;
            lblWalletSubtitle.Text = "WALLET BALANCE";
            // 
            // lblWalletTitle
            // 
            lblWalletTitle.AutoSize = true;
            lblWalletTitle.BackColor = Color.Transparent;
            lblWalletTitle.Font = new Font("Yu Gothic UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 128);
            lblWalletTitle.Location = new Point(16, 8);
            lblWalletTitle.Name = "lblWalletTitle";
            lblWalletTitle.Size = new Size(74, 21);
            lblWalletTitle.TabIndex = 0;
            lblWalletTitle.Text = "財布残高";
            // 
            // panelExpenseCard
            // 
            panelExpenseCard.BackColor = Color.FromArgb(30, 34, 40);
            panelExpenseCard.Controls.Add(lblMonthlyExpense);
            panelExpenseCard.Controls.Add(lblExpenseSubtitle);
            panelExpenseCard.Controls.Add(lblExpenseTitle);
            panelExpenseCard.Dock = DockStyle.Fill;
            panelExpenseCard.Location = new Point(526, 0);
            panelExpenseCard.Margin = new Padding(8, 0, 0, 0);
            panelExpenseCard.Name = "panelExpenseCard";
            panelExpenseCard.Padding = new Padding(16, 12, 16, 12);
            panelExpenseCard.Size = new Size(510, 124);
            panelExpenseCard.TabIndex = 1;
            // 
            // lblMonthlyExpense
            // 
            lblMonthlyExpense.AutoSize = true;
            lblMonthlyExpense.BackColor = Color.Transparent;
            lblMonthlyExpense.Font = new Font("Segoe UI Semibold", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMonthlyExpense.Location = new Point(19, 55);
            lblMonthlyExpense.Name = "lblMonthlyExpense";
            lblMonthlyExpense.Size = new Size(157, 50);
            lblMonthlyExpense.TabIndex = 3;
            lblMonthlyExpense.Text = "¥48,500";
            // 
            // lblExpenseSubtitle
            // 
            lblExpenseSubtitle.AutoSize = true;
            lblExpenseSubtitle.BackColor = Color.Transparent;
            lblExpenseSubtitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblExpenseSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
            lblExpenseSubtitle.Location = new Point(19, 32);
            lblExpenseSubtitle.Name = "lblExpenseSubtitle";
            lblExpenseSubtitle.Size = new Size(120, 15);
            lblExpenseSubtitle.TabIndex = 2;
            lblExpenseSubtitle.Text = "MONTHLY EXPENSES";
            // 
            // lblExpenseTitle
            // 
            lblExpenseTitle.AutoSize = true;
            lblExpenseTitle.BackColor = Color.Transparent;
            lblExpenseTitle.Font = new Font("Yu Gothic UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 128);
            lblExpenseTitle.Location = new Point(19, 8);
            lblExpenseTitle.Name = "lblExpenseTitle";
            lblExpenseTitle.Size = new Size(74, 21);
            lblExpenseTitle.TabIndex = 1;
            lblExpenseTitle.Text = "月間支出";
            // 
            // panelTransactions
            // 
            panelTransactions.Controls.Add(dgvHouseholdTransactions);
            panelTransactions.Controls.Add(panelTransactionsHeader);
            panelTransactions.Dock = DockStyle.Fill;
            panelTransactions.Location = new Point(24, 120);
            panelTransactions.Name = "panelTransactions";
            panelTransactions.Size = new Size(1036, 617);
            panelTransactions.TabIndex = 2;
            // 
            // dgvHouseholdTransactions
            // 
            dgvHouseholdTransactions.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(30, 34, 40);
            dgvHouseholdTransactions.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvHouseholdTransactions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHouseholdTransactions.BackgroundColor = Color.FromArgb(18, 20, 23);
            dgvHouseholdTransactions.BorderStyle = BorderStyle.None;
            dgvHouseholdTransactions.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvHouseholdTransactions.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(30, 34, 40);
            dataGridViewCellStyle2.Font = new Font("Yu Gothic UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 128);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(212, 175, 110);
            dataGridViewCellStyle2.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(30, 34, 40);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(212, 175, 110);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvHouseholdTransactions.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvHouseholdTransactions.ColumnHeadersHeight = 40;
            dgvHouseholdTransactions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvHouseholdTransactions.Columns.AddRange(new DataGridViewColumn[] { colHouseholdDate, colHouseholdCategory, colHouseholdDescription, colHouseholdExpense, colHouseholdIncome, colHouseholdMemo });
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(23, 26, 30);
            dataGridViewCellStyle5.Font = new Font("Yu Gothic UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 128);
            dataGridViewCellStyle5.ForeColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle5.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(55, 65, 81);
            dataGridViewCellStyle5.SelectionForeColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.False;
            dgvHouseholdTransactions.DefaultCellStyle = dataGridViewCellStyle5;
            dgvHouseholdTransactions.Dock = DockStyle.Fill;
            dgvHouseholdTransactions.EnableHeadersVisualStyles = false;
            dgvHouseholdTransactions.GridColor = Color.FromArgb(48, 53, 60);
            dgvHouseholdTransactions.Location = new Point(0, 0);
            dgvHouseholdTransactions.MultiSelect = false;
            dgvHouseholdTransactions.Name = "dgvHouseholdTransactions";
            dgvHouseholdTransactions.RowHeadersVisible = false;
            dgvHouseholdTransactions.RowTemplate.Height = 36;
            dgvHouseholdTransactions.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvHouseholdTransactions.Size = new Size(1036, 617);
            dgvHouseholdTransactions.TabIndex = 1;
            dgvHouseholdTransactions.CellContentClick += dgvHouseholdTransactions_CellContentClick;
            // 
            // colHouseholdDate
            // 
            colHouseholdDate.FillWeight = 12F;
            colHouseholdDate.HeaderText = "日付";
            colHouseholdDate.MinimumWidth = 80;
            colHouseholdDate.Name = "colHouseholdDate";
            colHouseholdDate.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colHouseholdCategory
            // 
            colHouseholdCategory.DisplayStyleForCurrentCellOnly = true;
            colHouseholdCategory.FillWeight = 15F;
            colHouseholdCategory.FlatStyle = FlatStyle.Flat;
            colHouseholdCategory.HeaderText = "分類";
            colHouseholdCategory.Items.AddRange(new object[] { "未分類", "食費", "日用品", "交通費", "趣味・娯楽", "衣服・美容", "医療・健康", "電子マネー", "その他" });
            colHouseholdCategory.MinimumWidth = 100;
            colHouseholdCategory.Name = "colHouseholdCategory";
            colHouseholdCategory.Resizable = DataGridViewTriState.True;
            // 
            // colHouseholdDescription
            // 
            colHouseholdDescription.FillWeight = 28F;
            colHouseholdDescription.HeaderText = "内容";
            colHouseholdDescription.MinimumWidth = 120;
            colHouseholdDescription.Name = "colHouseholdDescription";
            colHouseholdDescription.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colHouseholdExpense
            // 
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(248, 113, 113);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(248, 113, 113);
            colHouseholdExpense.DefaultCellStyle = dataGridViewCellStyle3;
            colHouseholdExpense.FillWeight = 12F;
            colHouseholdExpense.HeaderText = "支出";
            colHouseholdExpense.MinimumWidth = 90;
            colHouseholdExpense.Name = "colHouseholdExpense";
            colHouseholdExpense.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colHouseholdIncome
            // 
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(74, 222, 128);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(74, 222, 128);
            colHouseholdIncome.DefaultCellStyle = dataGridViewCellStyle4;
            colHouseholdIncome.FillWeight = 12F;
            colHouseholdIncome.HeaderText = "収入";
            colHouseholdIncome.MinimumWidth = 90;
            colHouseholdIncome.Name = "colHouseholdIncome";
            colHouseholdIncome.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colHouseholdMemo
            // 
            colHouseholdMemo.FillWeight = 21F;
            colHouseholdMemo.HeaderText = "メモ";
            colHouseholdMemo.MinimumWidth = 100;
            colHouseholdMemo.Name = "colHouseholdMemo";
            colHouseholdMemo.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // panelTransactionsHeader
            // 
            panelTransactionsHeader.Controls.Add(lblTransactionsSubtitle);
            panelTransactionsHeader.Controls.Add(lblTransactionsTitle);
            panelTransactionsHeader.Dock = DockStyle.Top;
            panelTransactionsHeader.Location = new Point(0, 0);
            panelTransactionsHeader.Name = "panelTransactionsHeader";
            panelTransactionsHeader.Size = new Size(1036, 56);
            panelTransactionsHeader.TabIndex = 0;
            // 
            // lblTransactionsSubtitle
            // 
            lblTransactionsSubtitle.AutoSize = true;
            lblTransactionsSubtitle.BackColor = Color.Transparent;
            lblTransactionsSubtitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTransactionsSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
            lblTransactionsSubtitle.Location = new Point(4, 28);
            lblTransactionsSubtitle.Name = "lblTransactionsSubtitle";
            lblTransactionsSubtitle.Size = new Size(94, 15);
            lblTransactionsSubtitle.TabIndex = 1;
            lblTransactionsSubtitle.Text = "TRANSACTIONS";
            // 
            // lblTransactionsTitle
            // 
            lblTransactionsTitle.AutoSize = true;
            lblTransactionsTitle.BackColor = Color.Transparent;
            lblTransactionsTitle.Font = new Font("Yu Gothic UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 128);
            lblTransactionsTitle.Location = new Point(0, 0);
            lblTransactionsTitle.Name = "lblTransactionsTitle";
            lblTransactionsTitle.Size = new Size(88, 25);
            lblTransactionsTitle.TabIndex = 0;
            lblTransactionsTitle.Text = "収支明細";
            // 
            // panelFooter
            // 
            panelFooter.Controls.Add(btnHouseholdDelete);
            panelFooter.Controls.Add(btnHouseholdHistory);
            panelFooter.Controls.Add(btnWalletAdjustment);
            panelFooter.Dock = DockStyle.Bottom;
            panelFooter.Location = new Point(24, 681);
            panelFooter.Name = "panelFooter";
            panelFooter.Size = new Size(1036, 56);
            panelFooter.TabIndex = 3;
            // 
            // btnHouseholdDelete
            // 
            btnHouseholdDelete.BackColor = Color.FromArgb(30, 34, 40);
            btnHouseholdDelete.Cursor = Cursors.Hand;
            btnHouseholdDelete.FlatAppearance.BorderColor = Color.FromArgb(248, 113, 113);
            btnHouseholdDelete.FlatStyle = FlatStyle.Flat;
            btnHouseholdDelete.ForeColor = Color.FromArgb(248, 113, 113);
            btnHouseholdDelete.Location = new Point(156, 0);
            btnHouseholdDelete.Name = "btnHouseholdDelete";
            btnHouseholdDelete.Size = new Size(140, 56);
            btnHouseholdDelete.TabIndex = 3;
            btnHouseholdDelete.Text = "明細削除";
            btnHouseholdDelete.UseVisualStyleBackColor = false;
            // 
            // btnHouseholdHistory
            // 
            btnHouseholdHistory.BackColor = Color.FromArgb(30, 34, 40);
            btnHouseholdHistory.Cursor = Cursors.Hand;
            btnHouseholdHistory.Dock = DockStyle.Right;
            btnHouseholdHistory.FlatAppearance.BorderColor = Color.FromArgb(212, 175, 110);
            btnHouseholdHistory.FlatStyle = FlatStyle.Flat;
            btnHouseholdHistory.Location = new Point(856, 0);
            btnHouseholdHistory.Name = "btnHouseholdHistory";
            btnHouseholdHistory.Size = new Size(180, 56);
            btnHouseholdHistory.TabIndex = 2;
            btnHouseholdHistory.Text = "履歴・支出分析";
            btnHouseholdHistory.UseVisualStyleBackColor = false;
            // 
            // btnWalletAdjustment
            // 
            btnWalletAdjustment.BackColor = Color.FromArgb(30, 34, 40);
            btnWalletAdjustment.Cursor = Cursors.Hand;
            btnWalletAdjustment.Dock = DockStyle.Left;
            btnWalletAdjustment.FlatAppearance.BorderColor = Color.FromArgb(212, 175, 110);
            btnWalletAdjustment.FlatStyle = FlatStyle.Flat;
            btnWalletAdjustment.Location = new Point(0, 0);
            btnWalletAdjustment.Name = "btnWalletAdjustment";
            btnWalletAdjustment.Size = new Size(140, 56);
            btnWalletAdjustment.TabIndex = 0;
            btnWalletAdjustment.Text = "残高調整";
            btnWalletAdjustment.UseVisualStyleBackColor = false;
            // 
            // HouseholdView
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(18, 20, 23);
            Controls.Add(panelTransactions);
            Controls.Add(panelFooter);
            Controls.Add(panelSummary);
            Controls.Add(panelHeader);
            Font = new Font("Yu Gothic UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 128);
            ForeColor = Color.FromArgb(241, 245, 249);
            Name = "HouseholdView";
            Padding = new Padding(24);
            Size = new Size(1084, 761);
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelSummary.ResumeLayout(false);
            tlpSummary.ResumeLayout(false);
            panelWalletCard.ResumeLayout(false);
            panelWalletCard.PerformLayout();
            panelExpenseCard.ResumeLayout(false);
            panelExpenseCard.PerformLayout();
            panelTransactions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHouseholdTransactions).EndInit();
            panelTransactionsHeader.ResumeLayout(false);
            panelTransactionsHeader.PerformLayout();
            panelFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Panel panelSummary;
        private Panel panelTransactions;
        private Panel panelFooter;
        private Panel panelHeaderLine;
        private Label lblHouseholdPeriod;
        private Label lblHouseholdSubtitle;
        private Label lblHouseholdTitle;
        private TableLayoutPanel tlpSummary;
        private Panel panelWalletCard;
        private Panel panelExpenseCard;
        private Label lblWalletBalance;
        private Label lblWalletSubtitle;
        private Label lblWalletTitle;
        private Label lblExpenseTitle;
        private Label lblMonthlyExpense;
        private Label lblExpenseSubtitle;
        private Panel panelTransactionsHeader;
        private Label lblTransactionsTitle;
        private Label lblTransactionsSubtitle;
        private DataGridView dgvHouseholdTransactions;
        private DataGridViewTextBoxColumn colHouseholdDate;
        private DataGridViewComboBoxColumn colHouseholdCategory;
        private DataGridViewTextBoxColumn colHouseholdDescription;
        private DataGridViewTextBoxColumn colHouseholdExpense;
        private DataGridViewTextBoxColumn colHouseholdIncome;
        private DataGridViewTextBoxColumn colHouseholdMemo;
        private Button btnWalletAdjustment;
        private Button btnHouseholdHistory;
        private Button btnHouseholdDelete;
    }
}
