namespace lifeplanner
{
    partial class HouseholdHistoryForm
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
            tlpHistoryMain = new TableLayoutPanel();
            pnlHistoryHeader = new Panel();
            cmbHistoryPeriod = new ComboBox();
            lblHistoryPeriodTitle = new Label();
            lblHistorySubtitle = new Label();
            lblHistoryTitle = new Label();
            pnlHistorySummary = new Panel();
            tlpHistorySummary = new TableLayoutPanel();
            pnlOpeningBalance = new Panel();
            pnlTotalIncome = new Panel();
            pnlTotalExpense = new Panel();
            pnlTotalAdjustment = new Panel();
            pnlClosingBalance = new Panel();
            pnlHistoryAnalysis = new Panel();
            pnlHistoryDetails = new Panel();
            pnlHistoryFooter = new Panel();
            tlpHistoryMain.SuspendLayout();
            pnlHistoryHeader.SuspendLayout();
            pnlHistorySummary.SuspendLayout();
            tlpHistorySummary.SuspendLayout();
            SuspendLayout();
            // 
            // tlpHistoryMain
            // 
            tlpHistoryMain.ColumnCount = 1;
            tlpHistoryMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpHistoryMain.Controls.Add(pnlHistoryHeader, 0, 0);
            tlpHistoryMain.Controls.Add(pnlHistorySummary, 0, 1);
            tlpHistoryMain.Controls.Add(pnlHistoryAnalysis, 0, 2);
            tlpHistoryMain.Controls.Add(pnlHistoryDetails, 0, 3);
            tlpHistoryMain.Controls.Add(pnlHistoryFooter, 0, 4);
            tlpHistoryMain.Dock = DockStyle.Fill;
            tlpHistoryMain.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            tlpHistoryMain.Location = new Point(0, 0);
            tlpHistoryMain.Margin = new Padding(0);
            tlpHistoryMain.Name = "tlpHistoryMain";
            tlpHistoryMain.Padding = new Padding(20);
            tlpHistoryMain.RowCount = 5;
            tlpHistoryMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 90F));
            tlpHistoryMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 110F));
            tlpHistoryMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 280F));
            tlpHistoryMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpHistoryMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tlpHistoryMain.Size = new Size(1184, 919);
            tlpHistoryMain.TabIndex = 0;
            // 
            // pnlHistoryHeader
            // 
            pnlHistoryHeader.Controls.Add(cmbHistoryPeriod);
            pnlHistoryHeader.Controls.Add(lblHistoryPeriodTitle);
            pnlHistoryHeader.Controls.Add(lblHistorySubtitle);
            pnlHistoryHeader.Controls.Add(lblHistoryTitle);
            pnlHistoryHeader.Dock = DockStyle.Fill;
            pnlHistoryHeader.Location = new Point(20, 20);
            pnlHistoryHeader.Margin = new Padding(0, 0, 0, 10);
            pnlHistoryHeader.Name = "pnlHistoryHeader";
            pnlHistoryHeader.Size = new Size(1144, 80);
            pnlHistoryHeader.TabIndex = 0;
            // 
            // cmbHistoryPeriod
            // 
            cmbHistoryPeriod.BackColor = Color.FromArgb(30, 34, 40);
            cmbHistoryPeriod.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHistoryPeriod.FlatStyle = FlatStyle.Flat;
            cmbHistoryPeriod.Font = new Font("Yu Gothic UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 128);
            cmbHistoryPeriod.ForeColor = Color.FromArgb(241, 245, 249);
            cmbHistoryPeriod.FormattingEnabled = true;
            cmbHistoryPeriod.Location = new Point(85, 56);
            cmbHistoryPeriod.Name = "cmbHistoryPeriod";
            cmbHistoryPeriod.Size = new Size(220, 28);
            cmbHistoryPeriod.TabIndex = 3;
            // 
            // lblHistoryPeriodTitle
            // 
            lblHistoryPeriodTitle.AutoSize = true;
            lblHistoryPeriodTitle.Location = new Point(0, 62);
            lblHistoryPeriodTitle.Name = "lblHistoryPeriodTitle";
            lblHistoryPeriodTitle.Size = new Size(60, 17);
            lblHistoryPeriodTitle.TabIndex = 2;
            lblHistoryPeriodTitle.Text = "対象年月";
            // 
            // lblHistorySubtitle
            // 
            lblHistorySubtitle.AutoSize = true;
            lblHistorySubtitle.ForeColor = Color.FromArgb(212, 175, 55);
            lblHistorySubtitle.Location = new Point(2, 38);
            lblHistorySubtitle.Name = "lblHistorySubtitle";
            lblHistorySubtitle.Size = new Size(210, 17);
            lblHistorySubtitle.TabIndex = 1;
            lblHistorySubtitle.Text = "HOUSEHOLD HISTORY & ANALYTICS";
            // 
            // lblHistoryTitle
            // 
            lblHistoryTitle.AutoSize = true;
            lblHistoryTitle.Font = new Font("Yu Gothic UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 128);
            lblHistoryTitle.Location = new Point(0, 0);
            lblHistoryTitle.Name = "lblHistoryTitle";
            lblHistoryTitle.Size = new Size(293, 40);
            lblHistoryTitle.TabIndex = 0;
            lblHistoryTitle.Text = "家計簿履歴・支出分析";
            // 
            // pnlHistorySummary
            // 
            pnlHistorySummary.Controls.Add(tlpHistorySummary);
            pnlHistorySummary.Dock = DockStyle.Fill;
            pnlHistorySummary.Location = new Point(20, 110);
            pnlHistorySummary.Margin = new Padding(0, 0, 0, 10);
            pnlHistorySummary.Name = "pnlHistorySummary";
            pnlHistorySummary.Size = new Size(1144, 100);
            pnlHistorySummary.TabIndex = 1;
            // 
            // tlpHistorySummary
            // 
            tlpHistorySummary.ColumnCount = 5;
            tlpHistorySummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tlpHistorySummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tlpHistorySummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tlpHistorySummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tlpHistorySummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tlpHistorySummary.Controls.Add(pnlOpeningBalance, 0, 0);
            tlpHistorySummary.Controls.Add(pnlTotalIncome, 1, 0);
            tlpHistorySummary.Controls.Add(pnlTotalExpense, 2, 0);
            tlpHistorySummary.Controls.Add(pnlTotalAdjustment, 3, 0);
            tlpHistorySummary.Controls.Add(pnlClosingBalance, 4, 0);
            tlpHistorySummary.Dock = DockStyle.Fill;
            tlpHistorySummary.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            tlpHistorySummary.Location = new Point(0, 0);
            tlpHistorySummary.Name = "tlpHistorySummary";
            tlpHistorySummary.RowCount = 1;
            tlpHistorySummary.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpHistorySummary.Size = new Size(1144, 100);
            tlpHistorySummary.TabIndex = 0;
            // 
            // pnlOpeningBalance
            // 
            pnlOpeningBalance.BackColor = Color.FromArgb(30, 34, 40);
            pnlOpeningBalance.Dock = DockStyle.Fill;
            pnlOpeningBalance.Location = new Point(4, 0);
            pnlOpeningBalance.Margin = new Padding(4, 0, 4, 0);
            pnlOpeningBalance.Name = "pnlOpeningBalance";
            pnlOpeningBalance.Size = new Size(220, 100);
            pnlOpeningBalance.TabIndex = 0;
            // 
            // pnlTotalIncome
            // 
            pnlTotalIncome.BackColor = Color.FromArgb(30, 34, 40);
            pnlTotalIncome.Dock = DockStyle.Fill;
            pnlTotalIncome.Location = new Point(232, 0);
            pnlTotalIncome.Margin = new Padding(4, 0, 4, 0);
            pnlTotalIncome.Name = "pnlTotalIncome";
            pnlTotalIncome.Size = new Size(220, 100);
            pnlTotalIncome.TabIndex = 1;
            // 
            // pnlTotalExpense
            // 
            pnlTotalExpense.BackColor = Color.FromArgb(30, 34, 40);
            pnlTotalExpense.Dock = DockStyle.Fill;
            pnlTotalExpense.Location = new Point(460, 0);
            pnlTotalExpense.Margin = new Padding(4, 0, 4, 0);
            pnlTotalExpense.Name = "pnlTotalExpense";
            pnlTotalExpense.Size = new Size(220, 100);
            pnlTotalExpense.TabIndex = 2;
            // 
            // pnlTotalAdjustment
            // 
            pnlTotalAdjustment.BackColor = Color.FromArgb(30, 34, 40);
            pnlTotalAdjustment.Dock = DockStyle.Fill;
            pnlTotalAdjustment.Location = new Point(688, 0);
            pnlTotalAdjustment.Margin = new Padding(4, 0, 4, 0);
            pnlTotalAdjustment.Name = "pnlTotalAdjustment";
            pnlTotalAdjustment.Size = new Size(220, 100);
            pnlTotalAdjustment.TabIndex = 3;
            // 
            // pnlClosingBalance
            // 
            pnlClosingBalance.BackColor = Color.FromArgb(30, 34, 40);
            pnlClosingBalance.Dock = DockStyle.Fill;
            pnlClosingBalance.Location = new Point(916, 0);
            pnlClosingBalance.Margin = new Padding(4, 0, 4, 0);
            pnlClosingBalance.Name = "pnlClosingBalance";
            pnlClosingBalance.Size = new Size(224, 100);
            pnlClosingBalance.TabIndex = 4;
            // 
            // pnlHistoryAnalysis
            // 
            pnlHistoryAnalysis.AutoSize = true;
            pnlHistoryAnalysis.Dock = DockStyle.Fill;
            pnlHistoryAnalysis.Location = new Point(20, 220);
            pnlHistoryAnalysis.Margin = new Padding(0, 0, 0, 10);
            pnlHistoryAnalysis.Name = "pnlHistoryAnalysis";
            pnlHistoryAnalysis.Size = new Size(1144, 270);
            pnlHistoryAnalysis.TabIndex = 2;
            // 
            // pnlHistoryDetails
            // 
            pnlHistoryDetails.Dock = DockStyle.Fill;
            pnlHistoryDetails.Location = new Point(20, 500);
            pnlHistoryDetails.Margin = new Padding(0, 0, 0, 10);
            pnlHistoryDetails.Name = "pnlHistoryDetails";
            pnlHistoryDetails.Size = new Size(1144, 339);
            pnlHistoryDetails.TabIndex = 3;
            // 
            // pnlHistoryFooter
            // 
            pnlHistoryFooter.Dock = DockStyle.Fill;
            pnlHistoryFooter.Location = new Point(20, 849);
            pnlHistoryFooter.Margin = new Padding(0, 0, 0, 10);
            pnlHistoryFooter.Name = "pnlHistoryFooter";
            pnlHistoryFooter.Size = new Size(1144, 40);
            pnlHistoryFooter.TabIndex = 4;
            // 
            // HouseholdHistoryForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(18, 20, 23);
            ClientSize = new Size(1184, 919);
            Controls.Add(tlpHistoryMain);
            Font = new Font("Yu Gothic UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 128);
            ForeColor = Color.FromArgb(241, 245, 249);
            MinimizeBox = false;
            MinimumSize = new Size(1000, 845);
            Name = "HouseholdHistoryForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "家計簿履歴・支出分析";
            tlpHistoryMain.ResumeLayout(false);
            tlpHistoryMain.PerformLayout();
            pnlHistoryHeader.ResumeLayout(false);
            pnlHistoryHeader.PerformLayout();
            pnlHistorySummary.ResumeLayout(false);
            tlpHistorySummary.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpHistoryMain;
        private Panel pnlHistoryHeader;
        private Panel pnlHistorySummary;
        private Panel pnlHistoryAnalysis;
        private ComboBox cmbHistoryPeriod;
        private Label lblHistoryPeriodTitle;
        private Label lblHistorySubtitle;
        private Label lblHistoryTitle;
        private Panel pnlHistoryDetails;
        private Panel pnlHistoryFooter;
        private TableLayoutPanel tlpHistorySummary;
        private Panel pnlOpeningBalance;
        private Panel pnlTotalIncome;
        private Panel pnlTotalExpense;
        private Panel pnlTotalAdjustment;
        private Panel pnlClosingBalance;
    }
}