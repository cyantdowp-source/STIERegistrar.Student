namespace STIERegistrar.Forms
{
    partial class RequestEditForm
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
            this.lblStudent = new System.Windows.Forms.Label();
            this.cboStudent = new System.Windows.Forms.ComboBox();
            this.lblDocument = new System.Windows.Forms.Label();
            this.cboDocumentType = new System.Windows.Forms.ComboBox();
            this.lblCopies = new System.Windows.Forms.Label();
            this.nudCopies = new System.Windows.Forms.NumericUpDown();
            this.lblPurpose = new System.Windows.Forms.Label();
            this.txtPurpose = new System.Windows.Forms.TextBox();
            this.chkRush = new System.Windows.Forms.CheckBox();
            this.lblTotalKey = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudCopies)).BeginInit();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblTitle.Location = new System.Drawing.Point(24, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Add request";
            //
            // lblStudent
            //
            this.lblStudent.AutoSize = true;
            this.lblStudent.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblStudent.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblStudent.Location = new System.Drawing.Point(26, 66);
            this.lblStudent.Name = "lblStudent";
            this.lblStudent.Text = "Student";
            //
            // cboStudent
            //
            this.cboStudent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStudent.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboStudent.Location = new System.Drawing.Point(26, 86);
            this.cboStudent.Name = "cboStudent";
            this.cboStudent.Size = new System.Drawing.Size(410, 25);
            this.cboStudent.TabIndex = 0;
            //
            // lblDocument
            //
            this.lblDocument.AutoSize = true;
            this.lblDocument.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblDocument.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblDocument.Location = new System.Drawing.Point(26, 126);
            this.lblDocument.Name = "lblDocument";
            this.lblDocument.Text = "Document type";
            //
            // cboDocumentType
            //
            this.cboDocumentType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDocumentType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboDocumentType.Location = new System.Drawing.Point(26, 146);
            this.cboDocumentType.Name = "cboDocumentType";
            this.cboDocumentType.Size = new System.Drawing.Size(290, 25);
            this.cboDocumentType.TabIndex = 1;
            this.cboDocumentType.SelectedIndexChanged += new System.EventHandler(this.InputChanged);
            //
            // lblCopies
            //
            this.lblCopies.AutoSize = true;
            this.lblCopies.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblCopies.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblCopies.Location = new System.Drawing.Point(334, 126);
            this.lblCopies.Name = "lblCopies";
            this.lblCopies.Text = "Copies";
            //
            // nudCopies
            //
            this.nudCopies.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nudCopies.Location = new System.Drawing.Point(334, 146);
            this.nudCopies.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            this.nudCopies.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudCopies.Name = "nudCopies";
            this.nudCopies.Size = new System.Drawing.Size(102, 25);
            this.nudCopies.TabIndex = 2;
            this.nudCopies.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudCopies.ValueChanged += new System.EventHandler(this.InputChanged);
            //
            // lblPurpose
            //
            this.lblPurpose.AutoSize = true;
            this.lblPurpose.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblPurpose.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblPurpose.Location = new System.Drawing.Point(26, 186);
            this.lblPurpose.Name = "lblPurpose";
            this.lblPurpose.Text = "Purpose of request";
            //
            // txtPurpose
            //
            this.txtPurpose.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPurpose.Location = new System.Drawing.Point(26, 206);
            this.txtPurpose.MaxLength = 150;
            this.txtPurpose.Name = "txtPurpose";
            this.txtPurpose.Size = new System.Drawing.Size(410, 25);
            this.txtPurpose.TabIndex = 3;
            //
            // chkRush
            //
            this.chkRush.AutoSize = true;
            this.chkRush.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkRush.Location = new System.Drawing.Point(26, 250);
            this.chkRush.Name = "chkRush";
            this.chkRush.TabIndex = 4;
            this.chkRush.Text = "Priority / Rush (extra fee)";
            this.chkRush.CheckedChanged += new System.EventHandler(this.InputChanged);
            //
            // lblTotalKey
            //
            this.lblTotalKey.AutoSize = true;
            this.lblTotalKey.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotalKey.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblTotalKey.Location = new System.Drawing.Point(26, 296);
            this.lblTotalKey.Name = "lblTotalKey";
            this.lblTotalKey.Text = "Total amount";
            //
            // lblTotal
            //
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(26, 92, 219);
            this.lblTotal.Location = new System.Drawing.Point(230, 288);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(206, 36);
            this.lblTotal.Text = "₱0.00";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // btnSave
            //
            this.btnSave.Location = new System.Drawing.Point(206, 344);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(110, 38);
            this.btnSave.TabIndex = 5;
            this.btnSave.Text = "Save";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // btnCancel
            //
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(326, 344);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(110, 38);
            this.btnCancel.TabIndex = 6;
            this.btnCancel.Text = "Cancel";
            //
            // RequestEditForm
            //
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(462, 402);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.lblTotalKey);
            this.Controls.Add(this.chkRush);
            this.Controls.Add(this.txtPurpose);
            this.Controls.Add(this.lblPurpose);
            this.Controls.Add(this.nudCopies);
            this.Controls.Add(this.lblCopies);
            this.Controls.Add(this.cboDocumentType);
            this.Controls.Add(this.lblDocument);
            this.Controls.Add(this.cboStudent);
            this.Controls.Add(this.lblStudent);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "RequestEditForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "STI E-Registrar - Request";
            this.Load += new System.EventHandler(this.RequestEditForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudCopies)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblStudent;
        private System.Windows.Forms.ComboBox cboStudent;
        private System.Windows.Forms.Label lblDocument;
        private System.Windows.Forms.ComboBox cboDocumentType;
        private System.Windows.Forms.Label lblCopies;
        private System.Windows.Forms.NumericUpDown nudCopies;
        private System.Windows.Forms.Label lblPurpose;
        private System.Windows.Forms.TextBox txtPurpose;
        private System.Windows.Forms.CheckBox chkRush;
        private System.Windows.Forms.Label lblTotalKey;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}
