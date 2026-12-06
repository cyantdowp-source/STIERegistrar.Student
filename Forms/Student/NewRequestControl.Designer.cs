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
            this.lblDocHint = new System.Windows.Forms.Label();
            this.dgvDocuments = new System.Windows.Forms.DataGridView();
            this.colPick = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colDocName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFee = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCopies = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSubtotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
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
            this.lblSumItems = new System.Windows.Forms.Label();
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
            ((System.ComponentModel.ISupportInitialize)(this.dgvDocuments)).BeginInit();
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
            this.lblTitle.Text = "Request documents";
            //
            // lblSub
            //
            this.lblSub.AutoSize = true;
            this.lblSub.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSub.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblSub.Location = new System.Drawing.Point(32, 92);
            this.lblSub.Name = "lblSub";
            this.lblSub.Text = "Choose one or more documents, tell us why you need them, and we will give you a tracking number.";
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
            this.pnlForm.Controls.Add(this.dgvDocuments);
            this.pnlForm.Controls.Add(this.lblDocHint);
            this.pnlForm.Controls.Add(this.lblDocLabel);
            this.pnlForm.Location = new System.Drawing.Point(30, 130);
            this.pnlForm.Name = "pnlForm";
            this.pnlForm.Size = new System.Drawing.Size(600, 548);
            //
            // lblDocLabel
            //
            this.lblDocLabel.AutoSize = true;
            this.lblDocLabel.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblDocLabel.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblDocLabel.Location = new System.Drawing.Point(20, 20);
            this.lblDocLabel.Name = "lblDocLabel";
            this.lblDocLabel.Text = "DOCUMENTS";
            //
            // lblDocHint
            //
            this.lblDocHint.AutoSize = true;
            this.lblDocHint.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblDocHint.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblDocHint.Location = new System.Drawing.Point(100, 19);
            this.lblDocHint.Name = "lblDocHint";
            this.lblDocHint.Text = "Tick every document you need, then set the copies for each (up to 10).";
            //
            // dgvDocuments
            //
            this.dgvDocuments.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvDocuments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvDocuments.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colPick, this.colDocName, this.colFee, this.colCopies, this.colSubtotal });
            this.dgvDocuments.Location = new System.Drawing.Point(20, 44);
            this.dgvDocuments.Name = "dgvDocuments";
            this.dgvDocuments.Size = new System.Drawing.Size(560, 228);
            this.dgvDocuments.TabIndex = 0;
            this.dgvDocuments.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDocuments_CellClick);
            this.dgvDocuments.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDocuments_CellValueChanged);
            this.dgvDocuments.CurrentCellDirtyStateChanged += new System.EventHandler(this.dgvDocuments_CurrentCellDirtyStateChanged);
            //
            // colPick
            //
            this.colPick.FillWeight = 9F;
            this.colPick.HeaderText = "";
            this.colPick.Name = "colPick";
            //
            // colDocName
            //
            this.colDocName.FillWeight = 46F;
            this.colDocName.HeaderText = "DOCUMENT";
            this.colDocName.Name = "colDocName";
            //
            // colFee
            //
            this.colFee.FillWeight = 17F;
            this.colFee.HeaderText = "FEE";
            this.colFee.Name = "colFee";
            //
            // colCopies
            //
            this.colCopies.FillWeight = 13F;
            this.colCopies.HeaderText = "COPIES";
            this.colCopies.Name = "colCopies";
            //
            // colSubtotal
            //
            this.colSubtotal.FillWeight = 20F;
            this.colSubtotal.HeaderText = "SUBTOTAL";
            this.colSubtotal.Name = "colSubtotal";
            //
            // lblPurposeLabel
            //
            this.lblPurposeLabel.AutoSize = true;
            this.lblPurposeLabel.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblPurposeLabel.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblPurposeLabel.Location = new System.Drawing.Point(20, 290);
            this.lblPurposeLabel.Name = "lblPurposeLabel";
            this.lblPurposeLabel.Text = "PURPOSE";
            //
            // txtPurpose
            //
            this.txtPurpose.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtPurpose.Location = new System.Drawing.Point(20, 310);
            this.txtPurpose.MaxLength = 120;
            this.txtPurpose.Name = "txtPurpose";
            this.txtPurpose.PlaceholderText = "e.g. Scholarship application, job requirement";
            this.txtPurpose.Size = new System.Drawing.Size(560, 27);
            this.txtPurpose.TabIndex = 1;
            //
            // lblDeliveryLabel
            //
            this.lblDeliveryLabel.AutoSize = true;
            this.lblDeliveryLabel.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblDeliveryLabel.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblDeliveryLabel.Location = new System.Drawing.Point(20, 352);
            this.lblDeliveryLabel.Name = "lblDeliveryLabel";
            this.lblDeliveryLabel.Text = "DELIVERY";
            //
            // txtDelivery
            //
            this.txtDelivery.BackColor = System.Drawing.Color.FromArgb(242, 245, 250);
            this.txtDelivery.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtDelivery.Location = new System.Drawing.Point(20, 372);
            this.txtDelivery.Name = "txtDelivery";
            this.txtDelivery.ReadOnly = true;
            this.txtDelivery.Size = new System.Drawing.Size(560, 27);
            this.txtDelivery.TabIndex = 2;
            this.txtDelivery.TabStop = false;
            this.txtDelivery.Text = "Pick-up at Registrar's Office";
            //
            // chkRush
            //
            this.chkRush.AutoSize = true;
            this.chkRush.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkRush.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.chkRush.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.chkRush.Location = new System.Drawing.Point(20, 416);
            this.chkRush.Name = "chkRush";
            this.chkRush.TabIndex = 3;
            this.chkRush.Text = "Rush processing";
            this.chkRush.UseVisualStyleBackColor = true;
            this.chkRush.CheckedChanged += new System.EventHandler(this.OptionsChanged);
            //
            // lblRushHint
            //
            this.lblRushHint.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblRushHint.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblRushHint.Location = new System.Drawing.Point(40, 442);
            this.lblRushHint.Name = "lblRushHint";
            this.lblRushHint.Size = new System.Drawing.Size(540, 20);
            this.lblRushHint.Text = "";
            //
            // pnlFormLine
            //
            this.pnlFormLine.BackColor = System.Drawing.Color.FromArgb(221, 227, 238);
            this.pnlFormLine.Location = new System.Drawing.Point(20, 474);
            this.pnlFormLine.Name = "pnlFormLine";
            this.pnlFormLine.Size = new System.Drawing.Size(560, 1);
            //
            // btnSubmit
            //
            this.btnSubmit.Location = new System.Drawing.Point(20, 488);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(170, 42);
            this.btnSubmit.TabIndex = 4;
            this.btnSubmit.Text = "Submit request";
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            //
            // btnCancel
            //
            this.btnCancel.Location = new System.Drawing.Point(200, 488);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(110, 42);
            this.btnCancel.TabIndex = 5;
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
            this.pnlSummary.Controls.Add(this.lblSumItems);
            this.pnlSummary.Controls.Add(this.lblSumDocTitle);
            this.pnlSummary.Controls.Add(this.pnlSumLine1);
            this.pnlSummary.Controls.Add(this.lblSumStudent);
            this.pnlSummary.Controls.Add(this.lblSumTitle);
            this.pnlSummary.Location = new System.Drawing.Point(650, 130);
            this.pnlSummary.Name = "pnlSummary";
            this.pnlSummary.Size = new System.Drawing.Size(290, 548);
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
            this.lblSumDocTitle.Text = "Documents";
            //
            // lblSumItems
            //
            this.lblSumItems.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSumItems.ForeColor = System.Drawing.Color.White;
            this.lblSumItems.Location = new System.Drawing.Point(22, 126);
            this.lblSumItems.Name = "lblSumItems";
            this.lblSumItems.Size = new System.Drawing.Size(246, 112);
            this.lblSumItems.Text = "";
            //
            // lblSumFeeTitle
            //
            this.lblSumFeeTitle.AutoSize = true;
            this.lblSumFeeTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSumFeeTitle.ForeColor = System.Drawing.Color.FromArgb(200, 210, 230);
            this.lblSumFeeTitle.Location = new System.Drawing.Point(22, 248);
            this.lblSumFeeTitle.Name = "lblSumFeeTitle";
            this.lblSumFeeTitle.Text = "Documents subtotal";
            //
            // lblSumFee
            //
            this.lblSumFee.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSumFee.ForeColor = System.Drawing.Color.White;
            this.lblSumFee.Location = new System.Drawing.Point(140, 246);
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
            this.lblSumCopiesTitle.Location = new System.Drawing.Point(22, 274);
            this.lblSumCopiesTitle.Name = "lblSumCopiesTitle";
            this.lblSumCopiesTitle.Text = "Total copies";
            //
            // lblSumCopies
            //
            this.lblSumCopies.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSumCopies.ForeColor = System.Drawing.Color.White;
            this.lblSumCopies.Location = new System.Drawing.Point(140, 272);
            this.lblSumCopies.Name = "lblSumCopies";
            this.lblSumCopies.Size = new System.Drawing.Size(128, 20);
            this.lblSumCopies.Text = "0";
            this.lblSumCopies.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblSumRushTitle
            //
            this.lblSumRushTitle.AutoSize = true;
            this.lblSumRushTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSumRushTitle.ForeColor = System.Drawing.Color.FromArgb(200, 210, 230);
            this.lblSumRushTitle.Location = new System.Drawing.Point(22, 300);
            this.lblSumRushTitle.Name = "lblSumRushTitle";
            this.lblSumRushTitle.Text = "Rush fee";
            //
            // lblSumRush
            //
            this.lblSumRush.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSumRush.ForeColor = System.Drawing.Color.White;
            this.lblSumRush.Location = new System.Drawing.Point(140, 298);
            this.lblSumRush.Name = "lblSumRush";
            this.lblSumRush.Size = new System.Drawing.Size(128, 20);
            this.lblSumRush.Text = "₱0.00";
            this.lblSumRush.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // pnlSumLine2
            //
            this.pnlSumLine2.BackColor = System.Drawing.Color.FromArgb(34, 73, 140);
            this.pnlSumLine2.Location = new System.Drawing.Point(22, 332);
            this.pnlSumLine2.Name = "pnlSumLine2";
            this.pnlSumLine2.Size = new System.Drawing.Size(246, 1);
            //
            // lblSumTotalTitle
            //
            this.lblSumTotalTitle.AutoSize = true;
            this.lblSumTotalTitle.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblSumTotalTitle.ForeColor = System.Drawing.Color.FromArgb(200, 210, 230);
            this.lblSumTotalTitle.Location = new System.Drawing.Point(22, 346);
            this.lblSumTotalTitle.Name = "lblSumTotalTitle";
            this.lblSumTotalTitle.Text = "TOTAL";
            //
            // lblSumTotal
            //
            this.lblSumTotal.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblSumTotal.ForeColor = System.Drawing.Color.FromArgb(255, 213, 74);
            this.lblSumTotal.Location = new System.Drawing.Point(20, 362);
            this.lblSumTotal.Name = "lblSumTotal";
            this.lblSumTotal.Size = new System.Drawing.Size(250, 44);
            this.lblSumTotal.Text = "₱0.00";
            //
            // lblSumEst
            //
            this.lblSumEst.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSumEst.ForeColor = System.Drawing.Color.White;
            this.lblSumEst.Location = new System.Drawing.Point(22, 420);
            this.lblSumEst.Name = "lblSumEst";
            this.lblSumEst.Size = new System.Drawing.Size(246, 20);
            this.lblSumEst.Text = "";
            //
            // lblSumNote
            //
            this.lblSumNote.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblSumNote.ForeColor = System.Drawing.Color.FromArgb(200, 210, 230);
            this.lblSumNote.Location = new System.Drawing.Point(22, 456);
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
            this.Size = new System.Drawing.Size(970, 704);
            this.Load += new System.EventHandler(this.NewRequestControl_Load);
            this.pnlForm.ResumeLayout(false);
            this.pnlForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDocuments)).EndInit();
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
        private System.Windows.Forms.Label lblDocHint;
        private System.Windows.Forms.DataGridView dgvDocuments;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colPick;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDocName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFee;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCopies;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubtotal;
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
        private System.Windows.Forms.Label lblSumItems;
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