namespace STIERegistrar.Forms
{
    partial class DocumentEditForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblBase = new System.Windows.Forms.Label();
            this.nudBaseFee = new System.Windows.Forms.NumericUpDown();
            this.lblRush = new System.Windows.Forms.Label();
            this.nudRushFee = new System.Windows.Forms.NumericUpDown();
            this.chkAvailable = new System.Windows.Forms.CheckBox();
            this.lblNote = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudBaseFee)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRushFee)).BeginInit();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblTitle.Location = new System.Drawing.Point(24, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Add document";
            //
            // lblName
            //
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblName.Location = new System.Drawing.Point(26, 66);
            this.lblName.Name = "lblName";
            this.lblName.Text = "Document name";
            //
            // txtName
            //
            this.txtName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtName.Location = new System.Drawing.Point(26, 86);
            this.txtName.MaxLength = 80;
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(380, 25);
            this.txtName.TabIndex = 0;
            //
            // lblBase
            //
            this.lblBase.AutoSize = true;
            this.lblBase.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblBase.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblBase.Location = new System.Drawing.Point(26, 126);
            this.lblBase.Name = "lblBase";
            this.lblBase.Text = "Base fee (₱)";
            //
            // nudBaseFee
            //
            this.nudBaseFee.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nudBaseFee.Location = new System.Drawing.Point(26, 146);
            this.nudBaseFee.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.nudBaseFee.Name = "nudBaseFee";
            this.nudBaseFee.Size = new System.Drawing.Size(180, 25);
            this.nudBaseFee.TabIndex = 1;
            //
            // lblRush
            //
            this.lblRush.AutoSize = true;
            this.lblRush.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblRush.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblRush.Location = new System.Drawing.Point(226, 126);
            this.lblRush.Name = "lblRush";
            this.lblRush.Text = "Rush fee (₱)";
            //
            // nudRushFee
            //
            this.nudRushFee.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nudRushFee.Location = new System.Drawing.Point(226, 146);
            this.nudRushFee.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.nudRushFee.Name = "nudRushFee";
            this.nudRushFee.Size = new System.Drawing.Size(180, 25);
            this.nudRushFee.TabIndex = 2;
            //
            // chkAvailable
            //
            this.chkAvailable.AutoSize = true;
            this.chkAvailable.Checked = true;
            this.chkAvailable.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAvailable.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkAvailable.Location = new System.Drawing.Point(26, 194);
            this.chkAvailable.Name = "chkAvailable";
            this.chkAvailable.TabIndex = 3;
            this.chkAvailable.Text = "Available for students to request";
            //
            // lblNote
            //
            this.lblNote.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblNote.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblNote.Location = new System.Drawing.Point(26, 226);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(380, 20);
            this.lblNote.Text = "Fee changes apply to new requests only.";
            //
            // btnSave
            //
            this.btnSave.Location = new System.Drawing.Point(176, 266);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(110, 38);
            this.btnSave.TabIndex = 4;
            this.btnSave.Text = "Save";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // btnCancel
            //
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(296, 266);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(110, 38);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Text = "Cancel";
            //
            // DocumentEditForm
            //
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(432, 326);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lblNote);
            this.Controls.Add(this.chkAvailable);
            this.Controls.Add(this.nudRushFee);
            this.Controls.Add(this.lblRush);
            this.Controls.Add(this.nudBaseFee);
            this.Controls.Add(this.lblBase);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "DocumentEditForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "STI E-Registrar - Document";
            ((System.ComponentModel.ISupportInitialize)(this.nudBaseFee)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRushFee)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblBase;
        private System.Windows.Forms.NumericUpDown nudBaseFee;
        private System.Windows.Forms.Label lblRush;
        private System.Windows.Forms.NumericUpDown nudRushFee;
        private System.Windows.Forms.CheckBox chkAvailable;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}