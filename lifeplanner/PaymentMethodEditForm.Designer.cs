namespace lifeplanner
{
    partial class PaymentMethodEditForm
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
            lblPaymentMethodName = new Label();
            txtPaymentMethodName = new TextBox();
            chkIsActive = new CheckBox();
            btnOK = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblPaymentMethodName
            // 
            lblPaymentMethodName.AutoSize = true;
            lblPaymentMethodName.Font = new Font("Yu Gothic UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 128);
            lblPaymentMethodName.Location = new Point(20, 20);
            lblPaymentMethodName.Name = "lblPaymentMethodName";
            lblPaymentMethodName.Size = new Size(73, 17);
            lblPaymentMethodName.TabIndex = 0;
            lblPaymentMethodName.Text = "支払方法名\t";
            // 
            // txtPaymentMethodName
            // 
            txtPaymentMethodName.Font = new Font("Yu Gothic UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 128);
            txtPaymentMethodName.Location = new Point(20, 50);
            txtPaymentMethodName.MaxLength = 50;
            txtPaymentMethodName.Name = "txtPaymentMethodName";
            txtPaymentMethodName.Size = new Size(360, 25);
            txtPaymentMethodName.TabIndex = 0;
            // 
            // chkIsActive
            // 
            chkIsActive.AutoSize = true;
            chkIsActive.Checked = true;
            chkIsActive.CheckState = CheckState.Checked;
            chkIsActive.Font = new Font("Yu Gothic UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 128);
            chkIsActive.Location = new Point(20, 95);
            chkIsActive.Name = "chkIsActive";
            chkIsActive.Size = new Size(53, 21);
            chkIsActive.TabIndex = 1;
            chkIsActive.Text = "有効";
            chkIsActive.UseVisualStyleBackColor = true;
            // 
            // btnOK
            // 
            btnOK.Location = new Point(180, 150);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(90, 30);
            btnOK.TabIndex = 2;
            btnOK.Text = "OK";
            btnOK.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(280, 150);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 30);
            btnCancel.TabIndex = 3;
            btnCancel.Text = "キャンセル";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // PaymentMethodEditForm
            // 
            AcceptButton = btnOK;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnCancel;
            ClientSize = new Size(437, 231);
            Controls.Add(btnCancel);
            Controls.Add(btnOK);
            Controls.Add(chkIsActive);
            Controls.Add(txtPaymentMethodName);
            Controls.Add(lblPaymentMethodName);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "PaymentMethodEditForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "支払方法の登録";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPaymentMethodName;
        private TextBox txtPaymentMethodName;
        private CheckBox chkIsActive;
        private Button btnOK;
        private Button btnCancel;
    }
}