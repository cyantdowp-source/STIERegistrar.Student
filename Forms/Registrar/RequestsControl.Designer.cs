namespace STIERegistrar.Forms
{
    partial class RequestsControl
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
            this.lblTag = new System.Windows.Forms.Label();
            this.lblHeading = new System.Windows.Forms.Label();
            this.lblSub = new System.Windows.Forms.Label();
            this.btnAddRequest = new System.Windows.Forms.Button();
            this.pnlCard1 = new System.Windows.Forms.Panel();
            this.lblPendingCount = new System.Windows.Forms.Label();
            this.lblPendingText = new System.Windows.Forms.Label();
            this.pnlCard2 = new System.Windows.Forms.Panel();
            this.lblProcessingCount = new System.Windows.Forms.Label();
            this.lblProcessingText = new System.Windows.Forms.Label();
            this.pnlCard3 = new System.Windows.Forms.Panel();
            this.lblReadyCount = new System.Windows.Forms.Label();
            this.lblReadyText = new System.Windows.Forms.Label();
            this.pnlCard4 = new System.Windows.Forms.Panel();
            this.lblRushCount = new System.Windows.Forms.Label();
            this.lblRushText = new System.Windows.Forms.Label();
            this.lblPriority = new System.Windows.Forms.Label();
            this.pnlFilters = new System.Windows.Forms.Panel();
            this.lblFStatus = new System.Windows.Forms.Label();
            this.cboStatus = new System.Windows.Forms.ComboBox();
            this.lblFDate = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.lblFSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblFDoc = new System.Windows.Forms.Label();
            this.cboDocumentType = new System.Windows.Forms.ComboBox();
            this.btnApplyFilters = new System.Windows.Forms.Button();
            this.pnlQueue = new System.Windows.Forms.Panel();
            this.lblQueueTitle = new System.Windows.Forms.Label();
            this.lblRushFirst = new System.Windows.Forms.Label();
            this.dgvRequests = new System.Windows.Forms.DataGridView();
            this.colTracking = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStudent = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDocument = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPriority = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colView = new System.Windows.Forms.DataGridViewButtonColumn();
            this.colEdit = new System.Windows.Forms.DataGridViewButtonColumn();
            this.colDelete = new System.Windows.Forms.DataGridViewButtonColumn();
            this.lblPageInfo = new System.Windows.Forms.Label();
            this.btnPrevious = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.pnlCard1.SuspendLayout();
            this.pnlCard2.SuspendLayout();
            this.pnlCard3.SuspendLayout();
            this.pnlCard4.SuspendLayout();
            this.pnlFilters.SuspendLayout();
            this.pnlQueue.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequests)).BeginInit();
            this.SuspendLayout();
            //
            // lblTag
            //
            this.lblTag.AutoSize = true;
            this.lblTag.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblTag.ForeColor = System.Drawing.Color.FromArgb(26, 92, 219);
            this.lblTag.Location = new System.Drawing.Point(32, 20);
            this.lblTag.Name = "lblTag";
            this.lblTag.Text = "REGISTRAR / REQUESTS";
            //
            // lblHeading
            //
            this.lblHeading.AutoSize = true;
            this.lblHeading.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblHeading.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblHeading.Location = new System.Drawing.Point(28, 36);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Text = "Every request, moving forward.";
            //
            // lblSub
            //
            this.lblSub.AutoSize = true;
            this.lblSub.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSub.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblSub.Location = new System.Drawing.Point(32, 82);
            this.lblSub.Name = "lblSub";
            this.lblSub.Text = "Review payments, prioritize rush requests, and keep students informed.";
            //
            // btnAddRequest
            //
            this.btnAddRequest.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnAddRequest.Location = new System.Drawing.Point(800, 36);
            this.btnAddRequest.Name = "btnAddRequest";
            this.btnAddRequest.Size = new System.Drawing.Size(140, 40);
            this.btnAddRequest.TabIndex = 0;
            this.btnAddRequest.Text = "+  Add request";
            this.btnAddRequest.Click += new System.EventHandler(this.btnAddRequest_Click);
            //
            // pnlCard1
            //
            this.pnlCard1.BackColor = System.Drawing.Color.White;
            this.pnlCard1.Controls.Add(this.lblPendingText);
            this.pnlCard1.Controls.Add(this.lblPendingCount);
            this.pnlCard1.Location = new System.Drawing.Point(30, 112);
            this.pnlCard1.Name = "pnlCard1";
            this.pnlCard1.Size = new System.Drawing.Size(210, 74);
            //
            // lblPendingCount
            //
            this.lblPendingCount.AutoSize = true;
            this.lblPendingCount.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblPendingCount.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblPendingCount.Location = new System.Drawing.Point(14, 6);
            this.lblPendingCount.Name = "lblPendingCount";
            this.lblPendingCount.Text = "0";
            //
            // lblPendingText
            //
            this.lblPendingText.AutoSize = true;
            this.lblPendingText.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblPendingText.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblPendingText.Location = new System.Drawing.Point(18, 48);
            this.lblPendingText.Name = "lblPendingText";
            this.lblPendingText.Text = "Pending review";
            //
            // pnlCard2
            //
            this.pnlCard2.BackColor = System.Drawing.Color.White;
            this.pnlCard2.Controls.Add(this.lblProcessingText);
            this.pnlCard2.Controls.Add(this.lblProcessingCount);
            this.pnlCard2.Location = new System.Drawing.Point(255, 112);
            this.pnlCard2.Name = "pnlCard2";
            this.pnlCard2.Size = new System.Drawing.Size(210, 74);
            //
            // lblProcessingCount
            //
            this.lblProcessingCount.AutoSize = true;
            this.lblProcessingCount.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblProcessingCount.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblProcessingCount.Location = new System.Drawing.Point(14, 6);
            this.lblProcessingCount.Name = "lblProcessingCount";
            this.lblProcessingCount.Text = "0";
            //
            // lblProcessingText
            //
            this.lblProcessingText.AutoSize = true;
            this.lblProcessingText.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblProcessingText.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblProcessingText.Location = new System.Drawing.Point(18, 48);
            this.lblProcessingText.Name = "lblProcessingText";
            this.lblProcessingText.Text = "Processing";
            //
            // pnlCard3
            //
            this.pnlCard3.BackColor = System.Drawing.Color.White;
            this.pnlCard3.Controls.Add(this.lblReadyText);
            this.pnlCard3.Controls.Add(this.lblReadyCount);
            this.pnlCard3.Location = new System.Drawing.Point(480, 112);
            this.pnlCard3.Name = "pnlCard3";
            this.pnlCard3.Size = new System.Drawing.Size(210, 74);
            //
            // lblReadyCount
            //
            this.lblReadyCount.AutoSize = true;
            this.lblReadyCount.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblReadyCount.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblReadyCount.Location = new System.Drawing.Point(14, 6);
            this.lblReadyCount.Name = "lblReadyCount";
            this.lblReadyCount.Text = "0";
            //
            // lblReadyText
            //
            this.lblReadyText.AutoSize = true;
            this.lblReadyText.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblReadyText.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblReadyText.Location = new System.Drawing.Point(18, 48);
            this.lblReadyText.Name = "lblReadyText";
            this.lblReadyText.Text = "Ready for Pick-up";
            //
            // pnlCard4
            //
            this.pnlCard4.BackColor = System.Drawing.Color.White;
            this.pnlCard4.Controls.Add(this.lblPriority);
            this.pnlCard4.Controls.Add(this.lblRushText);
            this.pnlCard4.Controls.Add(this.lblRushCount);
            this.pnlCard4.Location = new System.Drawing.Point(705, 112);
            this.pnlCard4.Name = "pnlCard4";
            this.pnlCard4.Size = new System.Drawing.Size(235, 74);
            //
            // lblRushCount
            //
            this.lblRushCount.AutoSize = true;
            this.lblRushCount.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblRushCount.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblRushCount.Location = new System.Drawing.Point(14, 6);
            this.lblRushCount.Name = "lblRushCount";
            this.lblRushCount.Text = "0";
            //
            // lblRushText
            //
            this.lblRushText.AutoSize = true;
            this.lblRushText.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblRushText.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblRushText.Location = new System.Drawing.Point(18, 48);
            this.lblRushText.Name = "lblRushText";
            this.lblRushText.Text = "Rush requests";
            //
            // lblPriority
            //
            this.lblPriority.BackColor = System.Drawing.Color.FromArgb(255, 244, 199);
            this.lblPriority.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblPriority.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblPriority.Location = new System.Drawing.Point(150, 10);
            this.lblPriority.Name = "lblPriority";
            this.lblPriority.Size = new System.Drawing.Size(72, 22);
            this.lblPriority.Text = "PRIORITY";
            this.lblPriority.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // pnlFilters
            //
            this.pnlFilters.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.pnlFilters.BackColor = System.Drawing.Color.White;
            this.pnlFilters.Controls.Add(this.btnApplyFilters);
            this.pnlFilters.Controls.Add(this.cboDocumentType);
            this.pnlFilters.Controls.Add(this.lblFDoc);
            this.pnlFilters.Controls.Add(this.txtSearch);
            this.pnlFilters.Controls.Add(this.lblFSearch);
            this.pnlFilters.Controls.Add(this.dtpTo);
            this.pnlFilters.Controls.Add(this.dtpFrom);
            this.pnlFilters.Controls.Add(this.lblFDate);
            this.pnlFilters.Controls.Add(this.cboStatus);
            this.pnlFilters.Controls.Add(this.lblFStatus);
            this.pnlFilters.Location = new System.Drawing.Point(30, 200);
            this.pnlFilters.Name = "pnlFilters";
            this.pnlFilters.Size = new System.Drawing.Size(910, 80);
            //
            // lblFStatus
            //
            this.lblFStatus.AutoSize = true;
            this.lblFStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblFStatus.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblFStatus.Location = new System.Drawing.Point(16, 10);
            this.lblFStatus.Name = "lblFStatus";
            this.lblFStatus.Text = "Status";
            //
            // cboStatus
            //
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.Location = new System.Drawing.Point(16, 32);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(140, 23);
            this.cboStatus.TabIndex = 1;
            //
            // lblFDate
            //
            this.lblFDate.AutoSize = true;
            this.lblFDate.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblFDate.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblFDate.Location = new System.Drawing.Point(170, 10);
            this.lblFDate.Name = "lblFDate";
            this.lblFDate.Text = "Date range (from - to)";
            //
            // dtpFrom
            //
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Location = new System.Drawing.Point(170, 32);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(100, 23);
            this.dtpFrom.TabIndex = 2;
            //
            // dtpTo
            //
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Location = new System.Drawing.Point(278, 32);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(100, 23);
            this.dtpTo.TabIndex = 3;
            //
            // lblFSearch
            //
            this.lblFSearch.AutoSize = true;
            this.lblFSearch.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblFSearch.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblFSearch.Location = new System.Drawing.Point(395, 10);
            this.lblFSearch.Name = "lblFSearch";
            this.lblFSearch.Text = "Student / tracking no.";
            //
            // txtSearch
            //
            this.txtSearch.Location = new System.Drawing.Point(395, 32);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "Search student or number";
            this.txtSearch.Size = new System.Drawing.Size(180, 23);
            this.txtSearch.TabIndex = 4;
            this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown);
            //
            // lblFDoc
            //
            this.lblFDoc.AutoSize = true;
            this.lblFDoc.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblFDoc.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblFDoc.Location = new System.Drawing.Point(590, 10);
            this.lblFDoc.Name = "lblFDoc";
            this.lblFDoc.Text = "Document type";
            //
            // cboDocumentType
            //
            this.cboDocumentType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDocumentType.Location = new System.Drawing.Point(590, 32);
            this.cboDocumentType.Name = "cboDocumentType";
            this.cboDocumentType.Size = new System.Drawing.Size(170, 23);
            this.cboDocumentType.TabIndex = 5;
            //
            // btnApplyFilters
            //
            this.btnApplyFilters.Location = new System.Drawing.Point(776, 28);
            this.btnApplyFilters.Name = "btnApplyFilters";
            this.btnApplyFilters.Size = new System.Drawing.Size(118, 32);
            this.btnApplyFilters.TabIndex = 6;
            this.btnApplyFilters.Text = "Apply filters";
            this.btnApplyFilters.Click += new System.EventHandler(this.btnApplyFilters_Click);
            //
            // pnlQueue
            //
            this.pnlQueue.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.pnlQueue.BackColor = System.Drawing.Color.White;
            this.pnlQueue.Controls.Add(this.btnNext);
            this.pnlQueue.Controls.Add(this.btnPrevious);
            this.pnlQueue.Controls.Add(this.lblPageInfo);
            this.pnlQueue.Controls.Add(this.dgvRequests);
            this.pnlQueue.Controls.Add(this.lblRushFirst);
            this.pnlQueue.Controls.Add(this.lblQueueTitle);
            this.pnlQueue.Location = new System.Drawing.Point(30, 296);
            this.pnlQueue.Name = "pnlQueue";
            this.pnlQueue.Size = new System.Drawing.Size(910, 384);
            //
            // lblQueueTitle
            //
            this.lblQueueTitle.AutoSize = true;
            this.lblQueueTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblQueueTitle.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblQueueTitle.Location = new System.Drawing.Point(18, 14);
            this.lblQueueTitle.Name = "lblQueueTitle";
            this.lblQueueTitle.Text = "Request queue";
            //
            // lblRushFirst
            //
            this.lblRushFirst.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.lblRushFirst.BackColor = System.Drawing.Color.FromArgb(255, 244, 199);
            this.lblRushFirst.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblRushFirst.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblRushFirst.Location = new System.Drawing.Point(740, 14);
            this.lblRushFirst.Name = "lblRushFirst";
            this.lblRushFirst.Size = new System.Drawing.Size(152, 24);
            this.lblRushFirst.Text = "Rush requests first";
            this.lblRushFirst.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // dgvRequests
            //
            this.dgvRequests.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvRequests.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvRequests.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colTracking, this.colStudent, this.colDocument, this.colDate,
                this.colPriority, this.colStatus, this.colView, this.colEdit, this.colDelete });
            this.dgvRequests.Location = new System.Drawing.Point(18, 48);
            this.dgvRequests.Name = "dgvRequests";
            this.dgvRequests.Size = new System.Drawing.Size(874, 284);
            this.dgvRequests.TabIndex = 7;
            this.dgvRequests.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRequests_CellContentClick);
            //
            // colTracking
            //
            this.colTracking.HeaderText = "TRACKING NO.";
            this.colTracking.Name = "colTracking";
            //
            // colStudent
            //
            this.colStudent.HeaderText = "STUDENT";
            this.colStudent.Name = "colStudent";
            //
            // colDocument
            //
            this.colDocument.HeaderText = "DOCUMENT";
            this.colDocument.Name = "colDocument";
            //
            // colDate
            //
            this.colDate.HeaderText = "DATE";
            this.colDate.Name = "colDate";
            //
            // colPriority
            //
            this.colPriority.HeaderText = "PRIORITY";
            this.colPriority.Name = "colPriority";
            //
            // colStatus
            //
            this.colStatus.HeaderText = "STATUS";
            this.colStatus.Name = "colStatus";
            //
            // colView
            //
            this.colView.FillWeight = 45F;
            this.colView.HeaderText = "";
            this.colView.Name = "colView";
            this.colView.Text = "View";
            this.colView.UseColumnTextForButtonValue = true;
            //
            // colEdit
            //
            this.colEdit.FillWeight = 45F;
            this.colEdit.HeaderText = "ACTIONS";
            this.colEdit.Name = "colEdit";
            this.colEdit.Text = "Edit";
            this.colEdit.UseColumnTextForButtonValue = true;
            //
            // colDelete
            //
            this.colDelete.FillWeight = 55F;
            this.colDelete.HeaderText = "";
            this.colDelete.Name = "colDelete";
            this.colDelete.Text = "Delete";
            this.colDelete.UseColumnTextForButtonValue = true;
            //
            // lblPageInfo
            //
            this.lblPageInfo.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.lblPageInfo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblPageInfo.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblPageInfo.Location = new System.Drawing.Point(18, 346);
            this.lblPageInfo.Name = "lblPageInfo";
            this.lblPageInfo.Size = new System.Drawing.Size(400, 22);
            this.lblPageInfo.Text = "Showing 0 of 0 requests";
            this.lblPageInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnPrevious
            //
            this.btnPrevious.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.btnPrevious.Location = new System.Drawing.Point(710, 342);
            this.btnPrevious.Name = "btnPrevious";
            this.btnPrevious.Size = new System.Drawing.Size(90, 30);
            this.btnPrevious.TabIndex = 8;
            this.btnPrevious.Text = "Previous";
            this.btnPrevious.Click += new System.EventHandler(this.btnPrevious_Click);
            //
            // btnNext
            //
            this.btnNext.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.btnNext.Location = new System.Drawing.Point(802, 342);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(90, 30);
            this.btnNext.TabIndex = 9;
            this.btnNext.Text = "Next";
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            //
            // RequestsControl
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(242, 245, 250);
            this.Controls.Add(this.pnlQueue);
            this.Controls.Add(this.pnlFilters);
            this.Controls.Add(this.pnlCard4);
            this.Controls.Add(this.pnlCard3);
            this.Controls.Add(this.pnlCard2);
            this.Controls.Add(this.pnlCard1);
            this.Controls.Add(this.btnAddRequest);
            this.Controls.Add(this.lblSub);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.lblTag);
            this.Name = "RequestsControl";
            this.Size = new System.Drawing.Size(970, 692);
            this.Load += new System.EventHandler(this.RequestsControl_Load);
            this.pnlCard1.ResumeLayout(false);
            this.pnlCard1.PerformLayout();
            this.pnlCard2.ResumeLayout(false);
            this.pnlCard2.PerformLayout();
            this.pnlCard3.ResumeLayout(false);
            this.pnlCard3.PerformLayout();
            this.pnlCard4.ResumeLayout(false);
            this.pnlCard4.PerformLayout();
            this.pnlFilters.ResumeLayout(false);
            this.pnlFilters.PerformLayout();
            this.pnlQueue.ResumeLayout(false);
            this.pnlQueue.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequests)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTag;
        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Button btnAddRequest;
        private System.Windows.Forms.Panel pnlCard1;
        private System.Windows.Forms.Label lblPendingCount;
        private System.Windows.Forms.Label lblPendingText;
        private System.Windows.Forms.Panel pnlCard2;
        private System.Windows.Forms.Label lblProcessingCount;
        private System.Windows.Forms.Label lblProcessingText;
        private System.Windows.Forms.Panel pnlCard3;
        private System.Windows.Forms.Label lblReadyCount;
        private System.Windows.Forms.Label lblReadyText;
        private System.Windows.Forms.Panel pnlCard4;
        private System.Windows.Forms.Label lblRushCount;
        private System.Windows.Forms.Label lblRushText;
        private System.Windows.Forms.Label lblPriority;
        private System.Windows.Forms.Panel pnlFilters;
        private System.Windows.Forms.Label lblFStatus;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.Label lblFDate;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Label lblFSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblFDoc;
        private System.Windows.Forms.ComboBox cboDocumentType;
        private System.Windows.Forms.Button btnApplyFilters;
        private System.Windows.Forms.Panel pnlQueue;
        private System.Windows.Forms.Label lblQueueTitle;
        private System.Windows.Forms.Label lblRushFirst;
        private System.Windows.Forms.DataGridView dgvRequests;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTracking;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStudent;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDocument;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPriority;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewButtonColumn colView;
        private System.Windows.Forms.DataGridViewButtonColumn colEdit;
        private System.Windows.Forms.DataGridViewButtonColumn colDelete;
        private System.Windows.Forms.Label lblPageInfo;
        private System.Windows.Forms.Button btnPrevious;
        private System.Windows.Forms.Button btnNext;
    }
}
