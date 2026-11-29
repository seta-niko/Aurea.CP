namespace lifeplanner
{
    partial class SettingsView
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
            lblTitle = new Label();
            grpDataManagement = new GroupBox();
            btnResetSavePath = new Button();
            lblSavePathTitle = new Label();
            txtSavePath = new TextBox();
            btnChangeSavePath = new Button();
            grpExport = new GroupBox();
            btnExport = new Button();
            rdoCurrentPlan = new RadioButton();
            cmbExportFormat = new ComboBox();
            rdoHistoryPlan = new RadioButton();
            lblExportFormat = new Label();
            cmbHistoryPlans = new ComboBox();
            grpPaymentMethods = new GroupBox();
            dgvPaymentMethods = new DataGridView();
            colPaymentMethodName = new DataGridViewTextBoxColumn();
            colPaymentMethodIsActive = new DataGridViewCheckBoxColumn();
            btnAddPaymentMethod = new Button();
            btnEditPaymentMethod = new Button();
            btnDeletePaymentMethod = new Button();
            grpDataManagement.SuspendLayout();
            grpExport.SuspendLayout();
            grpPaymentMethods.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPaymentMethods).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Yu Gothic UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 128);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(62, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "設定";
            // 
            // grpDataManagement
            // 
            grpDataManagement.Controls.Add(btnResetSavePath);
            grpDataManagement.Controls.Add(lblSavePathTitle);
            grpDataManagement.Controls.Add(txtSavePath);
            grpDataManagement.Controls.Add(btnChangeSavePath);
            grpDataManagement.Location = new Point(31, 67);
            grpDataManagement.Name = "grpDataManagement";
            grpDataManagement.Size = new Size(460, 120);
            grpDataManagement.TabIndex = 1;
            grpDataManagement.TabStop = false;
            grpDataManagement.Text = "データ管理";
            // 
            // btnResetSavePath
            // 
            btnResetSavePath.Location = new Point(196, 75);
            btnResetSavePath.Name = "btnResetSavePath";
            btnResetSavePath.Size = new Size(130, 25);
            btnResetSavePath.TabIndex = 5;
            btnResetSavePath.Text = "初期保存先に戻す";
            btnResetSavePath.UseVisualStyleBackColor = true;
            // 
            // lblSavePathTitle
            // 
            lblSavePathTitle.AutoSize = true;
            lblSavePathTitle.Location = new Point(25, 19);
            lblSavePathTitle.Name = "lblSavePathTitle";
            lblSavePathTitle.Size = new Size(77, 15);
            lblSavePathTitle.TabIndex = 2;
            lblSavePathTitle.Text = "現在の保存先";
            // 
            // txtSavePath
            // 
            txtSavePath.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSavePath.Location = new Point(25, 46);
            txtSavePath.Name = "txtSavePath";
            txtSavePath.ReadOnly = true;
            txtSavePath.Size = new Size(410, 23);
            txtSavePath.TabIndex = 3;
            // 
            // btnChangeSavePath
            // 
            btnChangeSavePath.Location = new Point(344, 75);
            btnChangeSavePath.Name = "btnChangeSavePath";
            btnChangeSavePath.Size = new Size(91, 25);
            btnChangeSavePath.TabIndex = 4;
            btnChangeSavePath.Text = "保存先の変更";
            btnChangeSavePath.UseVisualStyleBackColor = true;
            // 
            // grpExport
            // 
            grpExport.Controls.Add(btnExport);
            grpExport.Controls.Add(rdoCurrentPlan);
            grpExport.Controls.Add(cmbExportFormat);
            grpExport.Controls.Add(rdoHistoryPlan);
            grpExport.Controls.Add(lblExportFormat);
            grpExport.Controls.Add(cmbHistoryPlans);
            grpExport.Location = new Point(31, 204);
            grpExport.Name = "grpExport";
            grpExport.Size = new Size(460, 284);
            grpExport.TabIndex = 5;
            grpExport.TabStop = false;
            grpExport.Text = "データのエクスポート";
            // 
            // btnExport
            // 
            btnExport.Location = new Point(344, 231);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(75, 23);
            btnExport.TabIndex = 11;
            btnExport.Text = "エクスポート";
            btnExport.UseVisualStyleBackColor = true;
            // 
            // rdoCurrentPlan
            // 
            rdoCurrentPlan.AutoSize = true;
            rdoCurrentPlan.Checked = true;
            rdoCurrentPlan.Location = new Point(16, 22);
            rdoCurrentPlan.Name = "rdoCurrentPlan";
            rdoCurrentPlan.Size = new Size(107, 19);
            rdoCurrentPlan.TabIndex = 6;
            rdoCurrentPlan.TabStop = true;
            rdoCurrentPlan.Text = "現在の生活計画";
            rdoCurrentPlan.UseVisualStyleBackColor = true;
            // 
            // cmbExportFormat
            // 
            cmbExportFormat.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbExportFormat.FormattingEnabled = true;
            cmbExportFormat.Location = new Point(25, 175);
            cmbExportFormat.Name = "cmbExportFormat";
            cmbExportFormat.Size = new Size(121, 23);
            cmbExportFormat.TabIndex = 10;
            // 
            // rdoHistoryPlan
            // 
            rdoHistoryPlan.AutoSize = true;
            rdoHistoryPlan.Location = new Point(16, 47);
            rdoHistoryPlan.Name = "rdoHistoryPlan";
            rdoHistoryPlan.Size = new Size(107, 19);
            rdoHistoryPlan.TabIndex = 7;
            rdoHistoryPlan.TabStop = true;
            rdoHistoryPlan.Text = "過去の生活計画";
            rdoHistoryPlan.UseVisualStyleBackColor = true;
            // 
            // lblExportFormat
            // 
            lblExportFormat.AutoSize = true;
            lblExportFormat.Location = new Point(16, 141);
            lblExportFormat.Name = "lblExportFormat";
            lblExportFormat.Size = new Size(55, 15);
            lblExportFormat.TabIndex = 9;
            lblExportFormat.Text = "出力形式";
            // 
            // cmbHistoryPlans
            // 
            cmbHistoryPlans.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHistoryPlans.Enabled = false;
            cmbHistoryPlans.FormattingEnabled = true;
            cmbHistoryPlans.Location = new Point(25, 91);
            cmbHistoryPlans.Name = "cmbHistoryPlans";
            cmbHistoryPlans.Size = new Size(250, 23);
            cmbHistoryPlans.TabIndex = 8;
            // 
            // grpPaymentMethods
            // 
            grpPaymentMethods.Controls.Add(btnDeletePaymentMethod);
            grpPaymentMethods.Controls.Add(btnEditPaymentMethod);
            grpPaymentMethods.Controls.Add(btnAddPaymentMethod);
            grpPaymentMethods.Controls.Add(dgvPaymentMethods);
            grpPaymentMethods.Location = new Point(520, 70);
            grpPaymentMethods.Name = "grpPaymentMethods";
            grpPaymentMethods.Size = new Size(460, 420);
            grpPaymentMethods.TabIndex = 6;
            grpPaymentMethods.TabStop = false;
            grpPaymentMethods.Text = "支払方法管理";
            // 
            // dgvPaymentMethods
            // 
            dgvPaymentMethods.AllowUserToAddRows = false;
            dgvPaymentMethods.AllowUserToDeleteRows = false;
            dgvPaymentMethods.AllowUserToResizeRows = false;
            dgvPaymentMethods.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvPaymentMethods.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPaymentMethods.BackgroundColor = Color.White;
            dgvPaymentMethods.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPaymentMethods.Columns.AddRange(new DataGridViewColumn[] { colPaymentMethodName, colPaymentMethodIsActive });
            dgvPaymentMethods.Location = new Point(15, 30);
            dgvPaymentMethods.MultiSelect = false;
            dgvPaymentMethods.Name = "dgvPaymentMethods";
            dgvPaymentMethods.ReadOnly = true;
            dgvPaymentMethods.RowHeadersVisible = false;
            dgvPaymentMethods.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPaymentMethods.Size = new Size(430, 325);
            dgvPaymentMethods.TabIndex = 0;
            // 
            // colPaymentMethodName
            // 
            colPaymentMethodName.FillWeight = 80F;
            colPaymentMethodName.HeaderText = "支払方法名";
            colPaymentMethodName.Name = "colPaymentMethodName";
            colPaymentMethodName.ReadOnly = true;
            colPaymentMethodName.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colPaymentMethodIsActive
            // 
            colPaymentMethodIsActive.FillWeight = 20F;
            colPaymentMethodIsActive.HeaderText = "有効";
            colPaymentMethodIsActive.Name = "colPaymentMethodIsActive";
            colPaymentMethodIsActive.ReadOnly = true;
            // 
            // btnAddPaymentMethod
            // 
            btnAddPaymentMethod.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAddPaymentMethod.Location = new Point(15, 370);
            btnAddPaymentMethod.Name = "btnAddPaymentMethod";
            btnAddPaymentMethod.Size = new Size(90, 30);
            btnAddPaymentMethod.TabIndex = 1;
            btnAddPaymentMethod.Text = "追加";
            btnAddPaymentMethod.UseVisualStyleBackColor = true;
            // 
            // btnEditPaymentMethod
            // 
            btnEditPaymentMethod.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnEditPaymentMethod.Location = new Point(115, 370);
            btnEditPaymentMethod.Name = "btnEditPaymentMethod";
            btnEditPaymentMethod.Size = new Size(90, 30);
            btnEditPaymentMethod.TabIndex = 2;
            btnEditPaymentMethod.Text = "編集";
            btnEditPaymentMethod.UseVisualStyleBackColor = true;
            // 
            // btnDeletePaymentMethod
            // 
            btnDeletePaymentMethod.Location = new Point(215, 370);
            btnDeletePaymentMethod.Name = "btnDeletePaymentMethod";
            btnDeletePaymentMethod.Size = new Size(90, 30);
            btnDeletePaymentMethod.TabIndex = 3;
            btnDeletePaymentMethod.Text = "削除";
            btnDeletePaymentMethod.UseVisualStyleBackColor = true;
            // 
            // SettingsView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(grpPaymentMethods);
            Controls.Add(grpExport);
            Controls.Add(grpDataManagement);
            Controls.Add(lblTitle);
            Name = "SettingsView";
            Size = new Size(1084, 761);
            grpDataManagement.ResumeLayout(false);
            grpDataManagement.PerformLayout();
            grpExport.ResumeLayout(false);
            grpExport.PerformLayout();
            grpPaymentMethods.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPaymentMethods).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private GroupBox grpDataManagement;
        private Label lblSavePathTitle;
        private TextBox txtSavePath;
        private Button btnChangeSavePath;
        private GroupBox grpExport;
        private RadioButton rdoCurrentPlan;
        private RadioButton rdoHistoryPlan;
        private Button btnExport;
        private ComboBox cmbExportFormat;
        private Label lblExportFormat;
        private ComboBox cmbHistoryPlans;
        private Button btnResetSavePath;
        private GroupBox grpPaymentMethods;
        private DataGridView dgvPaymentMethods;
        private DataGridViewTextBoxColumn colPaymentMethodName;
        private DataGridViewCheckBoxColumn colPaymentMethodIsActive;
        private Button btnDeletePaymentMethod;
        private Button btnEditPaymentMethod;
        private Button btnAddPaymentMethod;
    }
}
