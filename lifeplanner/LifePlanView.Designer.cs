namespace lifeplanner
{
    partial class LifePlanView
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
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            tlpLifePlan = new TableLayoutPanel();
            panelDashboard = new Panel();
            tlpDashboard = new TableLayoutPanel();
            lblBalanceTitle = new Label();
            lblPaymentTitle = new Label();
            lblAvailableTitle = new Label();
            lblTargetTitle = new Label();
            lblPaymentValue = new Label();
            lblAvailableValue = new Label();
            panelBalance = new Panel();
            btneditbalance = new Button();
            lblBalanceValue = new Label();
            panelTarget = new Panel();
            btnEditTarget = new Button();
            lblTargetValue = new Label();
            dgvPayments = new DataGridView();
            colPaymentDate = new DataGridViewTextBoxColumn();
            colPaymentName = new DataGridViewTextBoxColumn();
            colPaymentAmount = new DataGridViewTextBoxColumn();
            colPaymentActual = new DataGridViewTextBoxColumn();
            colPaymentStatus = new DataGridViewCheckBoxColumn();
            panelWeekly = new Panel();
            panelWeeklyTarget = new Panel();
            btnEditWeeklyTarget = new Button();
            lblWeeklyTargetValue = new Label();
            lblWeeklyTargetTitle = new Label();
            tabWeekly = new DarkTabControl();
            tabWeek1 = new TabPage();
            dgvWeek1 = new DataGridView();
            colDate = new DataGridViewTextBoxColumn();
            colDescription = new DataGridViewTextBoxColumn();
            colAmount = new DataGridViewTextBoxColumn();
            colBalance = new DataGridViewTextBoxColumn();
            tabWeek2 = new TabPage();
            toolTipDashboard = new ToolTip(components);
            panelPlanHeader = new Panel();
            lbTitle = new Label();
            lblPlanPeriod = new Label();
            btnEditPlanPeriod = new Button();
            tlpLifePlan.SuspendLayout();
            panelDashboard.SuspendLayout();
            tlpDashboard.SuspendLayout();
            panelBalance.SuspendLayout();
            panelTarget.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPayments).BeginInit();
            panelWeekly.SuspendLayout();
            panelWeeklyTarget.SuspendLayout();
            tabWeekly.SuspendLayout();
            tabWeek1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvWeek1).BeginInit();
            panelPlanHeader.SuspendLayout();
            SuspendLayout();
            // 
            // tlpLifePlan
            // 
            tlpLifePlan.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            tlpLifePlan.ColumnCount = 1;
            tlpLifePlan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpLifePlan.Controls.Add(panelDashboard, 0, 1);
            tlpLifePlan.Controls.Add(dgvPayments, 0, 3);
            tlpLifePlan.Controls.Add(panelWeekly, 0, 2);
            tlpLifePlan.Controls.Add(panelPlanHeader, 0, 0);
            tlpLifePlan.Dock = DockStyle.Fill;
            tlpLifePlan.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            tlpLifePlan.Location = new Point(0, 0);
            tlpLifePlan.Name = "tlpLifePlan";
            tlpLifePlan.Padding = new Padding(10);
            tlpLifePlan.RowCount = 4;
            tlpLifePlan.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tlpLifePlan.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            tlpLifePlan.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
            tlpLifePlan.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
            tlpLifePlan.Size = new Size(1084, 761);
            tlpLifePlan.TabIndex = 1;
            // 
            // panelDashboard
            // 
            panelDashboard.BackColor = Color.WhiteSmoke;
            panelDashboard.Controls.Add(tlpDashboard);
            panelDashboard.Dock = DockStyle.Fill;
            panelDashboard.Location = new Point(16, 67);
            panelDashboard.Margin = new Padding(5);
            panelDashboard.Name = "panelDashboard";
            panelDashboard.Size = new Size(1052, 90);
            panelDashboard.TabIndex = 2;
            // 
            // tlpDashboard
            // 
            tlpDashboard.BackColor = Color.White;
            tlpDashboard.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            tlpDashboard.ColumnCount = 4;
            tlpDashboard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpDashboard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpDashboard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpDashboard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpDashboard.Controls.Add(lblBalanceTitle, 0, 0);
            tlpDashboard.Controls.Add(lblPaymentTitle, 1, 0);
            tlpDashboard.Controls.Add(lblAvailableTitle, 2, 0);
            tlpDashboard.Controls.Add(lblTargetTitle, 3, 0);
            tlpDashboard.Controls.Add(lblPaymentValue, 1, 1);
            tlpDashboard.Controls.Add(lblAvailableValue, 2, 1);
            tlpDashboard.Controls.Add(panelBalance, 0, 1);
            tlpDashboard.Controls.Add(panelTarget, 3, 1);
            tlpDashboard.Dock = DockStyle.Fill;
            tlpDashboard.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            tlpDashboard.Location = new Point(0, 0);
            tlpDashboard.Name = "tlpDashboard";
            tlpDashboard.RowCount = 2;
            tlpDashboard.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tlpDashboard.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpDashboard.Size = new Size(1052, 90);
            tlpDashboard.TabIndex = 0;
            // 
            // lblBalanceTitle
            // 
            lblBalanceTitle.BackColor = Color.Gainsboro;
            lblBalanceTitle.Dock = DockStyle.Fill;
            lblBalanceTitle.Font = new Font("Yu Gothic UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 128);
            lblBalanceTitle.Location = new Point(1, 1);
            lblBalanceTitle.Margin = new Padding(0);
            lblBalanceTitle.Name = "lblBalanceTitle";
            lblBalanceTitle.Size = new Size(261, 30);
            lblBalanceTitle.TabIndex = 0;
            lblBalanceTitle.Text = "現在残高";
            lblBalanceTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPaymentTitle
            // 
            lblPaymentTitle.BackColor = Color.Gainsboro;
            lblPaymentTitle.Dock = DockStyle.Fill;
            lblPaymentTitle.Font = new Font("Yu Gothic UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 128);
            lblPaymentTitle.Location = new Point(263, 1);
            lblPaymentTitle.Margin = new Padding(0);
            lblPaymentTitle.Name = "lblPaymentTitle";
            lblPaymentTitle.Size = new Size(261, 30);
            lblPaymentTitle.TabIndex = 1;
            lblPaymentTitle.Text = "支払予定残額";
            lblPaymentTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblAvailableTitle
            // 
            lblAvailableTitle.BackColor = Color.Gainsboro;
            lblAvailableTitle.Dock = DockStyle.Fill;
            lblAvailableTitle.Font = new Font("Yu Gothic UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 128);
            lblAvailableTitle.Location = new Point(525, 1);
            lblAvailableTitle.Margin = new Padding(0);
            lblAvailableTitle.Name = "lblAvailableTitle";
            lblAvailableTitle.Size = new Size(261, 30);
            lblAvailableTitle.TabIndex = 2;
            lblAvailableTitle.Text = "生活可能資金";
            lblAvailableTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTargetTitle
            // 
            lblTargetTitle.BackColor = Color.Gainsboro;
            lblTargetTitle.Dock = DockStyle.Fill;
            lblTargetTitle.Font = new Font("Yu Gothic UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 128);
            lblTargetTitle.Location = new Point(788, 1);
            lblTargetTitle.Margin = new Padding(1, 0, 1, 0);
            lblTargetTitle.Name = "lblTargetTitle";
            lblTargetTitle.Size = new Size(262, 30);
            lblTargetTitle.TabIndex = 3;
            lblTargetTitle.Text = "目標残高";
            lblTargetTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPaymentValue
            // 
            lblPaymentValue.Dock = DockStyle.Fill;
            lblPaymentValue.Font = new Font("Yu Gothic UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 128);
            lblPaymentValue.Location = new Point(263, 32);
            lblPaymentValue.Margin = new Padding(0);
            lblPaymentValue.Name = "lblPaymentValue";
            lblPaymentValue.Size = new Size(261, 57);
            lblPaymentValue.TabIndex = 5;
            lblPaymentValue.Text = "\\0";
            lblPaymentValue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblAvailableValue
            // 
            lblAvailableValue.Dock = DockStyle.Fill;
            lblAvailableValue.Font = new Font("Yu Gothic UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 128);
            lblAvailableValue.Location = new Point(525, 32);
            lblAvailableValue.Margin = new Padding(0);
            lblAvailableValue.Name = "lblAvailableValue";
            lblAvailableValue.Size = new Size(261, 57);
            lblAvailableValue.TabIndex = 6;
            lblAvailableValue.Text = "\\0";
            lblAvailableValue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelBalance
            // 
            panelBalance.Controls.Add(btneditbalance);
            panelBalance.Controls.Add(lblBalanceValue);
            panelBalance.Dock = DockStyle.Fill;
            panelBalance.Location = new Point(1, 32);
            panelBalance.Margin = new Padding(0);
            panelBalance.Name = "panelBalance";
            panelBalance.Size = new Size(261, 57);
            panelBalance.TabIndex = 8;
            // 
            // btneditbalance
            // 
            btneditbalance.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btneditbalance.Cursor = Cursors.Hand;
            btneditbalance.FlatAppearance.BorderSize = 0;
            btneditbalance.FlatStyle = FlatStyle.Flat;
            btneditbalance.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 128);
            btneditbalance.ForeColor = SystemColors.GrayText;
            btneditbalance.Location = new Point(233, 30);
            btneditbalance.Name = "btneditbalance";
            btneditbalance.Size = new Size(28, 28);
            btneditbalance.TabIndex = 6;
            btneditbalance.Text = "✎";
            btneditbalance.UseVisualStyleBackColor = true;
            // 
            // lblBalanceValue
            // 
            lblBalanceValue.Dock = DockStyle.Fill;
            lblBalanceValue.Font = new Font("Yu Gothic UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 128);
            lblBalanceValue.Location = new Point(0, 0);
            lblBalanceValue.Margin = new Padding(0);
            lblBalanceValue.Name = "lblBalanceValue";
            lblBalanceValue.Size = new Size(261, 57);
            lblBalanceValue.TabIndex = 5;
            lblBalanceValue.Text = "¥0";
            lblBalanceValue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelTarget
            // 
            panelTarget.Controls.Add(btnEditTarget);
            panelTarget.Controls.Add(lblTargetValue);
            panelTarget.Dock = DockStyle.Fill;
            panelTarget.Location = new Point(787, 32);
            panelTarget.Margin = new Padding(0);
            panelTarget.Name = "panelTarget";
            panelTarget.Size = new Size(264, 57);
            panelTarget.TabIndex = 9;
            // 
            // btnEditTarget
            // 
            btnEditTarget.Cursor = Cursors.Hand;
            btnEditTarget.FlatAppearance.BorderSize = 0;
            btnEditTarget.FlatStyle = FlatStyle.Flat;
            btnEditTarget.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 128);
            btnEditTarget.ForeColor = SystemColors.GrayText;
            btnEditTarget.Location = new Point(236, 29);
            btnEditTarget.Name = "btnEditTarget";
            btnEditTarget.Size = new Size(28, 28);
            btnEditTarget.TabIndex = 9;
            btnEditTarget.Text = "✎";
            btnEditTarget.UseVisualStyleBackColor = true;
            // 
            // lblTargetValue
            // 
            lblTargetValue.Dock = DockStyle.Fill;
            lblTargetValue.Font = new Font("Yu Gothic UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 128);
            lblTargetValue.Location = new Point(0, 0);
            lblTargetValue.Margin = new Padding(0);
            lblTargetValue.Name = "lblTargetValue";
            lblTargetValue.Size = new Size(264, 57);
            lblTargetValue.TabIndex = 8;
            lblTargetValue.Text = "\\0";
            lblTargetValue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dgvPayments
            // 
            dgvPayments.AllowUserToResizeRows = false;
            dgvPayments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPayments.BackgroundColor = Color.White;
            dgvPayments.BorderStyle = BorderStyle.None;
            dgvPayments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPayments.Columns.AddRange(new DataGridViewColumn[] { colPaymentDate, colPaymentName, colPaymentAmount, colPaymentActual, colPaymentStatus });
            dgvPayments.Dock = DockStyle.Fill;
            dgvPayments.Location = new Point(14, 518);
            dgvPayments.Name = "dgvPayments";
            dgvPayments.RowHeadersVisible = false;
            dgvPayments.Size = new Size(1056, 229);
            dgvPayments.TabIndex = 4;
            // 
            // colPaymentDate
            // 
            colPaymentDate.HeaderText = "支払予定日";
            colPaymentDate.Name = "colPaymentDate";
            // 
            // colPaymentName
            // 
            colPaymentName.HeaderText = "支払内容";
            colPaymentName.Name = "colPaymentName";
            // 
            // colPaymentAmount
            // 
            colPaymentAmount.HeaderText = "予定金額";
            colPaymentAmount.Name = "colPaymentAmount";
            // 
            // colPaymentActual
            // 
            colPaymentActual.HeaderText = "確定金額";
            colPaymentActual.Name = "colPaymentActual";
            // 
            // colPaymentStatus
            // 
            colPaymentStatus.HeaderText = "支払済";
            colPaymentStatus.Name = "colPaymentStatus";
            // 
            // panelWeekly
            // 
            panelWeekly.Controls.Add(panelWeeklyTarget);
            panelWeekly.Controls.Add(tabWeekly);
            panelWeekly.Dock = DockStyle.Fill;
            panelWeekly.Location = new Point(14, 166);
            panelWeekly.Name = "panelWeekly";
            panelWeekly.Size = new Size(1056, 345);
            panelWeekly.TabIndex = 5;
            // 
            // panelWeeklyTarget
            // 
            panelWeeklyTarget.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            panelWeeklyTarget.Controls.Add(btnEditWeeklyTarget);
            panelWeeklyTarget.Controls.Add(lblWeeklyTargetValue);
            panelWeeklyTarget.Controls.Add(lblWeeklyTargetTitle);
            panelWeeklyTarget.Location = new Point(846, 0);
            panelWeeklyTarget.Margin = new Padding(0);
            panelWeeklyTarget.Name = "panelWeeklyTarget";
            panelWeeklyTarget.Size = new Size(200, 24);
            panelWeeklyTarget.TabIndex = 5;
            // 
            // btnEditWeeklyTarget
            // 
            btnEditWeeklyTarget.Cursor = Cursors.Hand;
            btnEditWeeklyTarget.FlatAppearance.BorderSize = 0;
            btnEditWeeklyTarget.FlatStyle = FlatStyle.Flat;
            btnEditWeeklyTarget.Location = new Point(172, 2);
            btnEditWeeklyTarget.Name = "btnEditWeeklyTarget";
            btnEditWeeklyTarget.Size = new Size(28, 24);
            btnEditWeeklyTarget.TabIndex = 2;
            btnEditWeeklyTarget.Text = "✎";
            btnEditWeeklyTarget.UseVisualStyleBackColor = true;
            // 
            // lblWeeklyTargetValue
            // 
            lblWeeklyTargetValue.Font = new Font("Yu Gothic UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 128);
            lblWeeklyTargetValue.Location = new Point(98, 0);
            lblWeeklyTargetValue.Name = "lblWeeklyTargetValue";
            lblWeeklyTargetValue.Size = new Size(80, 24);
            lblWeeklyTargetValue.TabIndex = 1;
            lblWeeklyTargetValue.Text = "¥0";
            lblWeeklyTargetValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblWeeklyTargetTitle
            // 
            lblWeeklyTargetTitle.Font = new Font("Yu Gothic UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 128);
            lblWeeklyTargetTitle.Location = new Point(0, 0);
            lblWeeklyTargetTitle.Name = "lblWeeklyTargetTitle";
            lblWeeklyTargetTitle.Size = new Size(90, 24);
            lblWeeklyTargetTitle.TabIndex = 0;
            lblWeeklyTargetTitle.Text = "週次目標残高";
            lblWeeklyTargetTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tabWeekly
            // 
            tabWeekly.Controls.Add(tabWeek1);
            tabWeekly.Controls.Add(tabWeek2);
            tabWeekly.Dock = DockStyle.Fill;
            tabWeekly.Font = new Font("Yu Gothic UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 128);
            tabWeekly.Location = new Point(0, 0);
            tabWeekly.Margin = new Padding(0);
            tabWeekly.Name = "tabWeekly";
            tabWeekly.SelectedIndex = 0;
            tabWeekly.Size = new Size(1056, 345);
            tabWeekly.TabIndex = 4;
            // 
            // tabWeek1
            // 
            tabWeek1.BackColor = Color.White;
            tabWeek1.Controls.Add(dgvWeek1);
            tabWeek1.Location = new Point(4, 26);
            tabWeek1.Name = "tabWeek1";
            tabWeek1.Padding = new Padding(3);
            tabWeek1.Size = new Size(1048, 315);
            tabWeek1.TabIndex = 0;
            tabWeek1.Text = "第1週";
            // 
            // dgvWeek1
            // 
            dgvWeek1.AllowUserToResizeRows = false;
            dgvWeek1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvWeek1.BackgroundColor = Color.White;
            dgvWeek1.BorderStyle = BorderStyle.None;
            dgvWeek1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvWeek1.Columns.AddRange(new DataGridViewColumn[] { colDate, colDescription, colAmount, colBalance });
            dgvWeek1.Dock = DockStyle.Fill;
            dgvWeek1.Location = new Point(3, 3);
            dgvWeek1.MultiSelect = false;
            dgvWeek1.Name = "dgvWeek1";
            dgvWeek1.RowHeadersWidth = 25;
            dgvWeek1.Size = new Size(1042, 309);
            dgvWeek1.TabIndex = 0;
            dgvWeek1.CellContentClick += dgvWeek1_CellContentClick;
            // 
            // colDate
            // 
            colDate.HeaderText = "日付";
            colDate.Name = "colDate";
            colDate.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colDescription
            // 
            colDescription.HeaderText = "内容";
            colDescription.Name = "colDescription";
            colDescription.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colAmount
            // 
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleRight;
            colAmount.DefaultCellStyle = dataGridViewCellStyle1;
            colAmount.HeaderText = "収支";
            colAmount.Name = "colAmount";
            colAmount.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colBalance
            // 
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleRight;
            colBalance.DefaultCellStyle = dataGridViewCellStyle2;
            colBalance.HeaderText = "使用可能残高";
            colBalance.Name = "colBalance";
            colBalance.ReadOnly = true;
            colBalance.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // tabWeek2
            // 
            tabWeek2.BackColor = Color.White;
            tabWeek2.Location = new Point(4, 26);
            tabWeek2.Name = "tabWeek2";
            tabWeek2.Padding = new Padding(3);
            tabWeek2.Size = new Size(1048, 315);
            tabWeek2.TabIndex = 1;
            tabWeek2.Text = "第2週";
            // 
            // panelPlanHeader
            // 
            panelPlanHeader.Controls.Add(btnEditPlanPeriod);
            panelPlanHeader.Controls.Add(lblPlanPeriod);
            panelPlanHeader.Controls.Add(lbTitle);
            panelPlanHeader.Dock = DockStyle.Fill;
            panelPlanHeader.Location = new Point(11, 11);
            panelPlanHeader.Margin = new Padding(0);
            panelPlanHeader.Name = "panelPlanHeader";
            panelPlanHeader.Size = new Size(1062, 50);
            panelPlanHeader.TabIndex = 6;
            // 
            // lbTitle
            // 
            lbTitle.AutoSize = true;
            lbTitle.BackColor = Color.Transparent;
            lbTitle.Font = new Font("Yu Gothic UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 128);
            lbTitle.Location = new Point(10, 10);
            lbTitle.Name = "lbTitle";
            lbTitle.Size = new Size(110, 32);
            lbTitle.TabIndex = 0;
            lbTitle.Text = "生活計画";
            // 
            // lblPlanPeriod
            // 
            lblPlanPeriod.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblPlanPeriod.Font = new Font("Yu Gothic UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 128);
            lblPlanPeriod.Location = new Point(679, 11);
            lblPlanPeriod.Name = "lblPlanPeriod";
            lblPlanPeriod.Size = new Size(260, 30);
            lblPlanPeriod.TabIndex = 1;
            lblPlanPeriod.Text = "計画期間未設定";
            lblPlanPeriod.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnEditPlanPeriod
            // 
            btnEditPlanPeriod.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEditPlanPeriod.FlatStyle = FlatStyle.Flat;
            btnEditPlanPeriod.Location = new Point(962, 11);
            btnEditPlanPeriod.Name = "btnEditPlanPeriod";
            btnEditPlanPeriod.Size = new Size(90, 30);
            btnEditPlanPeriod.TabIndex = 2;
            btnEditPlanPeriod.Text = "期間設定";
            btnEditPlanPeriod.UseVisualStyleBackColor = true;
            // 
            // LifePlanView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(tlpLifePlan);
            Name = "LifePlanView";
            Size = new Size(1084, 761);
            tlpLifePlan.ResumeLayout(false);
            panelDashboard.ResumeLayout(false);
            tlpDashboard.ResumeLayout(false);
            panelBalance.ResumeLayout(false);
            panelTarget.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPayments).EndInit();
            panelWeekly.ResumeLayout(false);
            panelWeeklyTarget.ResumeLayout(false);
            tabWeekly.ResumeLayout(false);
            tabWeek1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvWeek1).EndInit();
            panelPlanHeader.ResumeLayout(false);
            panelPlanHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private TableLayoutPanel tlpLifePlan;
        private Panel panelDashboard;
        private DataGridView dgvPayments;
        private DataGridViewTextBoxColumn colPaymentDate;
        private DataGridViewTextBoxColumn colPaymentName;
        private DataGridViewTextBoxColumn colPaymentAmount;
        private DataGridViewTextBoxColumn colPaymentActual;
        private DataGridViewCheckBoxColumn colPaymentStatus;
        private TableLayoutPanel tlpDashboard;
        private Label lblBalanceTitle;
        private Label lblPaymentTitle;
        private Label lblAvailableTitle;
        private Label lblTargetTitle;
        private Label lblPaymentValue;
        private Label lblAvailableValue;
        private Panel panelBalance;
        private Label lblBalanceValue;
        private Button btneditbalance;
        private Panel panelTarget;
        private Button btnEditTarget;
        private Label lblTargetValue;
        private ToolTip toolTipDashboard;
        private Panel panelWeekly;
        private DarkTabControl tabWeekly;
        private TabPage tabWeek1;
        private DataGridView dgvWeek1;
        private DataGridViewTextBoxColumn colDate;
        private DataGridViewTextBoxColumn colDescription;
        private DataGridViewTextBoxColumn colAmount;
        private DataGridViewTextBoxColumn colBalance;
        private TabPage tabWeek2;
        private Panel panelWeeklyTarget;
        private Label lblWeeklyTargetTitle;
        private Button btnEditWeeklyTarget;
        private Label lblWeeklyTargetValue;
        private Panel panelPlanHeader;
        private Label lblPlanPeriod;
        private Label lbTitle;
        private Button btnEditPlanPeriod;
    }
}
