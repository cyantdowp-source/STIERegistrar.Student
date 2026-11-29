namespace STIERegistrar.Forms
{
    partial class NewRequestControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.lblPortalTag = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSub = new System.Windows.Forms.Label();
            this.pnlForm = new System.Windows.Forms.Panel();
            this.lblDocLabel = new System.Windows.Forms.Label();
            this.cboDocument = new System.Windows.Forms.ComboBox();
            this.lblDocInfo = new System.Windows.Forms.Label();
            this.lblCopiesLabel = new System.Windows.Forms.Label();
            this.nudCopies = new System.Windows.Forms.NumericUpDown();
            this.lblCopiesHint = new System.Windows.Forms.Label();
            this.lblPurposeLabel = new System.Windows.Forms.Label();
            this.txtPurpose = new System.Windows.Forms.TextBox();
            this.lblDeliveryLabel = new System.Windows.Forms.Label();
            this.txtDelivery = new System.Windows.Forms.TextBox();
            this.chkRush = new System.Windows.Forms.CheckBox();
            this.lblRushHint = new System.Windows.Forms.Label();
            this.pnlFormLine = new System.Windows.Forms.Panel();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.pnlSummary = new System.Windows.Forms.Panel();
            this.lblSumTitle = new System.Windows.Forms.Label();
            this.lblSumStudent = new System.Windows.Forms.Label();
            this.pnlSumLine1 = new System.Windows.Forms.Panel();
            this.lblSumDocTitle = new System.Windows.Forms.Label();
            this.lblSumDoc = new System.Windows.Forms.Label();
            this.lblSumFeeTitle = new System.Windows.Forms.Label();
            this.lblSumFee = new System.Windows.Forms.Label();
            this.lblSumCopiesTitle = new System.Windows.Forms.Label();
            this.lblSumCopies = new System.Windows.Forms.Label();
            this.lblSumRushTitle = new System.Windows.Forms.Label();
            this.lblSumRush = new System.Windows.Forms.Label();
            this.pnlSumLine2 = new System.Windows.Forms.Panel();
            this.lblSumTotalTitle = new System.Windows.Forms.Label();
            this.lblSumTotal = new System.Windows.Forms.Label();
            this.lblSumEst = new System.Windows.Forms.Label();
            this.lblSumNote = new System.Windows.Forms.Label();
            this.pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCopies)).BeginInit();
            this.pnlSummary.SuspendLayout();
            this.SuspendLayout();
            //
            // lblPortalTag
            //
            this.lblPortalTag.AutoSize = true;
            this.lblPortalTag.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblPortalTag.ForeColor = System.Drawing.Color.FromArgb(26, 92, 219);
            this.lblPortalTag.Location = new System.Drawing.Point(32, 24);
            this.lblPortalTag.Name = "lblPortalTag";
            this.lblPortalTag.Text = "NEW REQUEST";
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblTitle.Location = new System.Drawing.Point(28, 42);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Request a document";
            //
            // lblSub
            //
            this.lblSub.AutoSize = true;
            this.lblSub.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSub.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblSub.Location = new System.Drawing.Point(32, 92);
            this.lblSub.Name = "lblSub";
            this.lblSub.Text = "Choose a document, tell us why you need it, and we will give you a tracking number.";
            //
            // pnlForm
            //
            this.pnlForm.BackColor = System.Drawing.Color.White;
            this.pnlForm.Controls.Add(this.btnCancel);
            this.pnlForm.Controls.Add(this.btnSubmit);
            this.pnlForm.Controls.Add(this.pnlFormLine);
            this.pnlForm.Controls.Add(this.lblRushHint);
            this.pnlForm.Controls.Add(this.chkRush);
            this.pnlForm.Controls.Add(this.txtDelivery);
            this.pnlForm.Controls.Add(this.lblDeliveryLabel);
            this.pnlForm.Controls.Add(this.txtPurpose);
            this.pnlForm.Controls.Add(this.lblPurposeLabel);
            this.pnlForm.Controls.Add(this.lblCopiesHint);
            this.pnlForm.Controls.Add(this.nudCopies);
            this.pnlForm.Controls.Add(this.lblCopiesLabel);
            this.pnlForm.Controls.Add(this.lblDocInfo);
            this.pnlForm.Controls.Add(this.cboDocument);
            this.pnlForm.Controls.Add(this.lblDocLabel);
            this.pnlForm.Location = new System.Drawing.Point(30, 130);
            this.pnlForm.Name = "pnlForm";
            this.pnlForm.Size = new System.Drawing.Size(600, 480);
            //
            // lblDocLabel
            //
            this.lblDocLabel.AutoSize = true;
            this.lblDocLabel.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblDocLabel.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblDocLabel.Location = new System.Drawing.Point(20, 20);
            this.lblDocLabel.Name = "lblDocLabel";
            this.lblDocLabel.Text = "DOCUMENT";
            //
            // cboDocument
            //
            this.cboDocument.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDocument.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboDocument.FormattingEnabled = true;
            this.cboDocument.Location = new System.Drawing.Point(20, 40);
            this.cboDocument.Name = "cboDocument";
            this.cboDocument.Size = new System.Drawing.Size(560, 31);
            this.cboDocument.TabIndex = 0;
            this.cboDocument.SelectedIndexChanged += new System.EventHandler(this.OptionsChanged);
            //
            // lblDocInfo
            //
            this.lblDocInfo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblDocInfo.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblDocInfo.Location = new System.Drawing.Point(22, 78);
            this.lblDocInfo.Name = "lblDocInfo";
            this.lblDocInfo.Size = new System.Drawing.Size(556, 34);
            this.lblDocInfo.Text = "";
            //
            // lblCopiesLabel
            //
            this.lblCopiesLabel.AutoSize = true;
            this.lblCopiesLabel.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblCopiesLabel.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblCopiesLabel.Location = new System.Drawing.Point(20, 126);
            this.lblCopiesLabel.Name = "lblCopiesLabel";
            this.lblCopiesLabel.Text = "COPIES";
            //
            // nudCopies
            //
            this.nudCopies.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.nudCopies.Location = new System.Drawing.Point(20, 146);
            this.nudCopies.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            this.nudCopies.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudCopies.Name = "nudCopies";
            this.nudCopies.Size = new System.Drawing.Size(110, 27);
            this.nudCopies.TabIndex = 1;
            this.nudCopies.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudCopies.ValueChanged += new System.EventHandler(this.OptionsChanged);
            //
            // lblCopiesHint
            //
            this.lblCopiesHint.AutoSize = true;
            this.lblCopiesHint.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblCopiesHint.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblCopiesHint.Location = new System.Drawing.Point(142, 151);
            this.lblCopiesHint.Name = "lblCopiesHint";
            this.lblCopiesHint.Text = "Up to 10 copies per request.";
            //
            // lblPurposeLabel
            //
            this.lblPurposeLabel.AutoSize = true;
            this.lblPurposeLabel.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblPurposeLabel.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblPurposeLabel.Location = new System.Drawing.Point(20, 198);
            this.lblPurposeLabel.Name = "lblPurposeLabel";
            this.lblPurposeLabel.Text = "PURPOSE";
            //
            // txtPurpose
            //
            this.txtPurpose.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtPurpose.Location = new System.Drawing.Point(20, 218);
            this.txtPurpose.MaxLength = 120;
            this.txtPurpose.Name = "txtPurpose";
            this.txtPurpose.PlaceholderText = "e.g. Scholarship application, job requirement";
            this.txtPurpose.Size = new System.Drawing.Size(560, 27);
            this.txtPurpose.TabIndex = 2;
            //
            // lblDeliveryLabel
            //
            this.lblDeliveryLabel.AutoSize = true;
            this.lblDeliveryLabel.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblDeliveryLabel.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblDeliveryLabel.Location = new System.Drawing.Point(20, 270);
            this.lblDeliveryLabel.Name = "lblDeliveryLabel";
            this.lblDeliveryLabel.Text = "DELIVERY";
            //
            // txtDelivery
            //
            this.txtDelivery.BackColor = System.Drawing.Color.FromArgb(242, 245, 250);
            this.txtDelivery.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtDelivery.Location = new System.Drawing.Point(20, 290);
            this.txtDelivery.Name = "txtDelivery";
            this.txtDelivery.ReadOnly = true;
            this.txtDelivery.Size = new System.Drawing.Size(560, 27);
            this.txtDelivery.TabIndex = 3;
            this.txtDelivery.TabStop = false;
            this.txtDelivery.Text = "Pick-up at Registrar's Office";
            //
            // chkRush
            //
            this.chkRush.AutoSize = true;
            this.chkRush.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkRush.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.chkRush.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.chkRush.Location = new System.Drawing.Point(20, 340);
            this.chkRush.Name = "chkRush";
            this.chkRush.TabIndex = 4;
            this.chkRush.Text = "Rush processing";
            this.chkRush.UseVisualStyleBackColor = true;
            this.chkRush.CheckedChanged += new System.EventHandler(this.OptionsChanged);
            //
            // lblRushHint
            //
            this.lblRushHint.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblRushHint.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblRushHint.Location = new System.Drawing.Point(40, 366);
            this.lblRushHint.Name = "lblRushHint";
            this.lblRushHint.Size = new System.Drawing.Size(540, 20);
            this.lblRushHint.Text = "";
            //
            // pnlFormLine
            //
            this.pnlFormLine.BackColor = System.Drawing.Color.FromArgb(221, 227, 238);
            this.pnlFormLine.Location = new System.Drawing.Point(20, 404);
            this.pnlFormLine.Name = "pnlFormLine";
            this.pnlFormLine.Size = new System.Drawing.Size(560, 1);
            //
            // btnSubmit
            //
            this.btnSubmit.Location = new System.Drawing.Point(20, 420);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(170, 42);
            this.btnSubmit.TabIndex = 5;
            this.btnSubmit.Text = "Submit request";
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            //
            // btnCancel
            //
            this.btnCancel.Location = new System.Drawing.Point(200, 420);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(110, 42);
            this.btnCancel.TabIndex = 6;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            //
            // pnlSummary
            //
            this.pnlSummary.BackColor = System.Drawing.Color.FromArgb(15, 52, 120);
            this.pnlSummary.Controls.Add(this.lblSumNote);
            this.pnlSummary.Controls.Add(this.lblSumEst);
            this.pnlSummary.Controls.Add(this.lblSumTotal);
            this.pnlSummary.Controls.Add(this.lblSumTotalTitle);
            this.pnlSummary.Controls.Add(this.pnlSumLine2);
            this.pnlSummary.Controls.Add(this.lblSumRush);
            this.pnlSummary.Controls.Add(this.lblSumRushTitle);
            this.pnlSummary.Controls.Add(this.lblSumCopies);
            this.pnlSummary.Controls.Add(this.lblSumCopiesTitle);
            this.pnlSummary.Controls.Add(this.lblSumFee);
            this.pnlSummary.Controls.Add(this.lblSumFeeTitle);
            this.pnlSummary.Controls.Add(this.lblSumDoc);
            this.pnlSummary.Controls.Add(this.lblSumDocTitle);
            this.pnlSummary.Controls.Add(this.pnlSumLine1);
            this.pnlSummary.Controls.Add(this.lblSumStudent);
            this.pnlSummary.Controls.Add(this.lblSumTitle);
            this.pnlSummary.Location = new System.Drawing.Point(650, 130);
            this.pnlSummary.Name = "pnlSummary";
            this.pnlSummary.Size = new System.Drawing.Size(290, 480);
            //
            // lblSumTitle
            //
            this.lblSumTitle.AutoSize = true;
            this.lblSumTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblSumTitle.ForeColor = System.Drawing.Color.White;
            this.lblSumTitle.Location = new System.Drawing.Point(20, 18);
            this.lblSumTitle.Name = "lblSumTitle";
            this.lblSumTitle.Text = "Request summary";
            //
            // lblSumStudent
            //
            this.lblSumStudent.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSumStudent.ForeColor = System.Drawing.Color.FromArgb(200, 210, 230);
            this.lblSumStudent.Location = new System.Drawing.Point(22, 50);
            this.lblSumStudent.Name = "lblSumStudent";
            this.lblSumStudent.Size = new System.Drawing.Size(250, 34);
            this.lblSumStudent.Text = "";
            //
            // pnlSumLine1
            //
            this.pnlSumLine1.BackColor = System.Drawing.Color.FromArgb(34, 73, 140);
            this.pnlSumLine1.Location = new System.Drawing.Point(22, 92);
            this.pnlSumLine1.Name = "pnlSumLine1";
            this.pnlSumLine1.Size = new System.Drawing.Size(246, 1);
            //
            // lblSumDocTitle
            //
            this.lblSumDocTitle.AutoSize = true;
            this.lblSumDocTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSumDocTitle.ForeColor = System.Drawing.Color.FromArgb(200, 210, 230);
            this.lblSumDocTitle.Location = new System.Drawing.Point(22, 106);
            this.lblSumDocTitle.Name = "lblSumDocTitle";
            this.lblSumDocTitle.Text = "Document";
            //
            // lblSumDoc
            //
            this.lblSumDoc.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSumDoc.ForeColor = System.Drawing.Color.White;
            this.lblSumDoc.Location = new System.Drawing.Point(22, 126);
            this.lblSumDoc.Name = "lblSumDoc";
            this.lblSumDoc.Size = new System.Drawing.Size(246, 40);
            this.lblSumDoc.Text = "-";
            //
            // lblSumFeeTitle
            //
            this.lblSumFeeTitle.AutoSize = true;
            this.lblSumFeeTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSumFeeTitle.ForeColor = System.Drawing.Color.FromArgb(200, 210, 230);
            this.lblSumFeeTitle.Location = new System.Drawing.Point(22, 176);
            this.lblSumFeeTitle.Name = "lblSumFeeTitle";
            this.lblSumFeeTitle.Text = "Fee per copy";
            //
            // lblSumFee
            //
            this.lblSumFee.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSumFee.ForeColor = System.Drawing.Color.White;
            this.lblSumFee.Location = new System.Drawing.Point(140, 174);
            this.lblSumFee.Name = "lblSumFee";
            this.lblSumFee.Size = new System.Drawing.Size(128, 20);
            this.lblSumFee.Text = "₱0.00";
            this.lblSumFee.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblSumCopiesTitle
            //
            this.lblSumCopiesTitle.AutoSize = true;
            this.lblSumCopiesTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSumCopiesTitle.ForeColor = System.Drawing.Color.FromArgb(200, 210, 230);
            this.lblSumCopiesTitle.Location = new System.Drawing.Point(22, 202);
            this.lblSumCopiesTitle.Name = "lblSumCopiesTitle";
            this.lblSumCopiesTitle.Text = "Copies";
            //
            // lblSumCopies
            //
            this.lblSumCopies.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSumCopies.ForeColor = System.Drawing.Color.White;
            this.lblSumCopies.Location = new System.Drawing.Point(140, 200);
            this.lblSumCopies.Name = "lblSumCopies";
            this.lblSumCopies.Size = new System.Drawing.Size(128, 20);
            this.lblSumCopies.Text = "1";
            this.lblSumCopies.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblSumRushTitle
            //
            this.lblSumRushTitle.AutoSize = true;
            this.lblSumRushTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSumRushTitle.ForeColor = System.Drawing.Color.FromArgb(200, 210, 230);
            this.lblSumRushTitle.Location = new System.Drawing.Point(22, 228);
            this.lblSumRushTitle.Name = "lblSumRushTitle";
            this.lblSumRushTitle.Text = "Rush fee";
            //
            // lblSumRush
            //
            this.lblSumRush.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSumRush.ForeColor = System.Drawing.Color.White;
            this.lblSumRush.Location = new System.Drawing.Point(140, 226);
            this.lblSumRush.Name = "lblSumRush";
            this.lblSumRush.Size = new System.Drawing.Size(128, 20);
            this.lblSumRush.Text = "₱0.00";
            this.lblSumRush.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // pnlSumLine2
            //
            this.pnlSumLine2.BackColor = System.Drawing.Color.FromArgb(34, 73, 140);
            this.pnlSumLine2.Location = new System.Drawing.Point(22, 260);
            this.pnlSumLine2.Name = "pnlSumLine2";
            this.pnlSumLine2.Size = new System.Drawing.Size(246, 1);
            //
            // lblSumTotalTitle
            //
            this.lblSumTotalTitle.AutoSize = true;
            this.lblSumTotalTitle.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblSumTotalTitle.ForeColor = System.Drawing.Color.FromArgb(200, 210, 230);
            this.lblSumTotalTitle.Location = new System.Drawing.Point(22, 274);
            this.lblSumTotalTitle.Name = "lblSumTotalTitle";
            this.lblSumTotalTitle.Text = "TOTAL";
            //
            // lblSumTotal
            //
            this.lblSumTotal.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblSumTotal.ForeColor = System.Drawing.Color.FromArgb(255, 213, 74);
            this.lblSumTotal.Location = new System.Drawing.Point(20, 290);
            this.lblSumTotal.Name = "lblSumTotal";
            this.lblSumTotal.Size = new System.Drawing.Size(250, 44);
            this.lblSumTotal.Text = "₱0.00";
            //
            // lblSumEst
            //
            this.lblSumEst.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSumEst.ForeColor = System.Drawing.Color.White;
            this.lblSumEst.Location = new System.Drawing.Point(22, 348);
            this.lblSumEst.Name = "lblSumEst";
            this.lblSumEst.Size = new System.Drawing.Size(246, 20);
            this.lblSumEst.Text = "";
            //
            // lblSumNote
            //
            this.lblSumNote.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblSumNote.ForeColor = System.Drawing.Color.FromArgb(200, 210, 230);
            this.lblSumNote.Location = new System.Drawing.Point(22, 384);
            this.lblSumNote.Name = "lblSumNote";
            this.lblSumNote.Size = new System.Drawing.Size(246, 56);
            this.lblSumNote.Text = "Your request starts as Pending. You can follow every step under Track a request.";
            //
            // NewRequestControl
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(242, 245, 250);
            this.Controls.Add(this.pnlSummary);
            this.Controls.Add(this.pnlForm);
            this.Controls.Add(this.lblSub);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblPortalTag);
            this.Name = "NewRequestControl";
            this.Size = new System.Drawing.Size(970, 692);
            this.Load += new System.EventHandler(this.NewRequestControl_Load);
            this.pnlForm.ResumeLayout(false);
            this.pnlForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCopies)).EndInit();
            this.pnlSummary.ResumeLayout(false);
            this.pnlSummary.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblPortalTag;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Panel pnlForm;
        private System.Windows.Forms.Label lblDocLabel;
        private System.Windows.Forms.ComboBox cboDocument;
        private System.Windows.Forms.Label lblDocInfo;
        private System.Windows.Forms.Label lblCopiesLabel;
        private System.Windows.Forms.NumericUpDown nudCopies;
        private System.Windows.Forms.Label lblCopiesHint;
        private System.Windows.Forms.Label lblPurposeLabel;
        private System.Windows.Forms.TextBox txtPurpose;
        private System.Windows.Forms.Label lblDeliveryLabel;
        private System.Windows.Forms.TextBox txtDelivery;
        private System.Windows.Forms.CheckBox chkRush;
        private System.Windows.Forms.Label lblRushHint;
        private System.Windows.Forms.Panel pnlFormLine;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Panel pnlSummary;
        private System.Windows.Forms.Label lblSumTitle;
        private System.Windows.Forms.Label lblSumStudent;
        private System.Windows.Forms.Panel pnlSumLine1;
        private System.Windows.Forms.Label lblSumDocTitle;
        private System.Windows.Forms.Label lblSumDoc;
        private System.Windows.Forms.Label lblSumFeeTitle;
        private System.Windows.Forms.Label lblSumFee;
        private System.Windows.Forms.Label lblSumCopiesTitle;
        private System.Windows.Forms.Label lblSumCopies;
        private System.Windows.Forms.Label lblSumRushTitle;
        private System.Windows.Forms.Label lblSumRush;
        private System.Windows.Forms.Panel pnlSumLine2;
        private System.Windows.Forms.Label lblSumTotalTitle;
        private System.Windows.Forms.Label lblSumTotal;
        private System.Windows.Forms.Label lblSumEst;
        private System.Windows.Forms.Label lblSumNote;
    }
}
