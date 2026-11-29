namespace STIERegistrar.Forms
{
    partial class TrackRequestControl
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
            this.pnlSearch = new System.Windows.Forms.Panel();
            this.lblSearchTitle = new System.Windows.Forms.Label();
            this.lblSearchSub = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.lblAllRequests = new System.Windows.Forms.Label();
            this.cboFilter = new System.Windows.Forms.ComboBox();
            this.dgvRequests = new System.Windows.Forms.DataGridView();
            this.colTracking = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDocument = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCopies = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblEmpty = new System.Windows.Forms.Label();
            this.pnlDetail = new System.Windows.Forms.Panel();
            this.lblDetTracking = new System.Windows.Forms.Label();
            this.lblDetRush = new System.Windows.Forms.Label();
            this.lblDetDocument = new System.Windows.Forms.Label();
            this.stepper = new STIERegistrar.Forms.StatusStepper();
            this.pnlDetLine = new System.Windows.Forms.Panel();
            this.lblDetCopiesTitle = new System.Windows.Forms.Label();
            this.lblDetCopies = new System.Windows.Forms.Label();
            this.lblDetDateTitle = new System.Windows.Forms.Label();
            this.lblDetDate = new System.Windows.Forms.Label();
            this.lblDetDeliveryTitle = new System.Windows.Forms.Label();
            this.lblDetDelivery = new System.Windows.Forms.Label();
            this.lblDetEstTitle = new System.Windows.Forms.Label();
            this.lblDetEst = new System.Windows.Forms.Label();
            this.lblDetTotalTitle = new System.Windows.Forms.Label();
            this.lblDetTotal = new System.Windows.Forms.Label();
            this.lblDetPurposeTitle = new System.Windows.Forms.Label();
            this.lblDetPurpose = new System.Windows.Forms.Label();
            this.pnlSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequests)).BeginInit();
            this.pnlDetail.SuspendLayout();
            this.SuspendLayout();
            //
            // lblPortalTag
            //
            this.lblPortalTag.AutoSize = true;
            this.lblPortalTag.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblPortalTag.ForeColor = System.Drawing.Color.FromArgb(26, 92, 219);
            this.lblPortalTag.Location = new System.Drawing.Point(32, 24);
            this.lblPortalTag.Name = "lblPortalTag";
            this.lblPortalTag.Text = "TRACK A REQUEST";
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblTitle.Location = new System.Drawing.Point(28, 42);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Where is my document?";
            //
            // lblSub
            //
            this.lblSub.AutoSize = true;
            this.lblSub.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSub.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblSub.Location = new System.Drawing.Point(32, 92);
            this.lblSub.Name = "lblSub";
            this.lblSub.Text = "Search by tracking number, or pick a request from the list below.";
            //
            // pnlSearch
            //
            this.pnlSearch.BackColor = System.Drawing.Color.FromArgb(15, 52, 120);
            this.pnlSearch.Controls.Add(this.btnSearch);
            this.pnlSearch.Controls.Add(this.txtSearch);
            this.pnlSearch.Controls.Add(this.lblSearchSub);
            this.pnlSearch.Controls.Add(this.lblSearchTitle);
            this.pnlSearch.Location = new System.Drawing.Point(30, 130);
            this.pnlSearch.Name = "pnlSearch";
            this.pnlSearch.Size = new System.Drawing.Size(910, 90);
            //
            // lblSearchTitle
            //
            this.lblSearchTitle.AutoSize = true;
            this.lblSearchTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblSearchTitle.ForeColor = System.Drawing.Color.White;
            this.lblSearchTitle.Location = new System.Drawing.Point(20, 18);
            this.lblSearchTitle.Name = "lblSearchTitle";
            this.lblSearchTitle.Text = "Find a request";
            //
            // lblSearchSub
            //
            this.lblSearchSub.AutoSize = true;
            this.lblSearchSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSearchSub.ForeColor = System.Drawing.Color.White;
            this.lblSearchSub.Location = new System.Drawing.Point(22, 50);
            this.lblSearchSub.Name = "lblSearchSub";
            this.lblSearchSub.Text = "Type the full tracking number, for example OSDR-2026-00001.";
            //
            // txtSearch
            //
            this.txtSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtSearch.Location = new System.Drawing.Point(520, 26);
            this.txtSearch.MaxLength = 20;
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "OSDR-2026-00001";
            this.txtSearch.Size = new System.Drawing.Size(270, 27);
            this.txtSearch.TabIndex = 0;
            this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown);
            //
            // btnSearch
            //
            this.btnSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnSearch.Location = new System.Drawing.Point(800, 24);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(90, 34);
            this.btnSearch.TabIndex = 1;
            this.btnSearch.Text = "Track";
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            //
            // lblAllRequests
            //
            this.lblAllRequests.AutoSize = true;
            this.lblAllRequests.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblAllRequests.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblAllRequests.Location = new System.Drawing.Point(30, 236);
            this.lblAllRequests.Name = "lblAllRequests";
            this.lblAllRequests.Text = "All requests";
            //
            // cboFilter
            //
            this.cboFilter.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.cboFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFilter.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboFilter.FormattingEnabled = true;
            this.cboFilter.Location = new System.Drawing.Point(800, 236);
            this.cboFilter.Name = "cboFilter";
            this.cboFilter.Size = new System.Drawing.Size(140, 25);
            this.cboFilter.TabIndex = 2;
            this.cboFilter.SelectedIndexChanged += new System.EventHandler(this.cboFilter_SelectedIndexChanged);
            //
            // dgvRequests
            //
            this.dgvRequests.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvRequests.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvRequests.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colTracking, this.colDocument, this.colCopies, this.colDate, this.colStatus, this.colAmount });
            this.dgvRequests.Location = new System.Drawing.Point(30, 272);
            this.dgvRequests.Name = "dgvRequests";
            this.dgvRequests.Size = new System.Drawing.Size(910, 180);
            this.dgvRequests.TabIndex = 3;
            this.dgvRequests.SelectionChanged += new System.EventHandler(this.dgvRequests_SelectionChanged);
            //
            // colTracking
            //
            this.colTracking.HeaderText = "TRACKING NUMBER";
            this.colTracking.Name = "colTracking";
            //
            // colDocument
            //
            this.colDocument.HeaderText = "DOCUMENT";
            this.colDocument.Name = "colDocument";
            //
            // colCopies
            //
            this.colCopies.FillWeight = 50F;
            this.colCopies.HeaderText = "COPIES";
            this.colCopies.Name = "colCopies";
            //
            // colDate
            //
            this.colDate.HeaderText = "DATE REQUESTED";
            this.colDate.Name = "colDate";
            //
            // colStatus
            //
            this.colStatus.HeaderText = "STATUS";
            this.colStatus.Name = "colStatus";
            //
            // colAmount
            //
            this.colAmount.HeaderText = "AMOUNT";
            this.colAmount.Name = "colAmount";
            //
            // lblEmpty
            //
            this.lblEmpty.AutoSize = true;
            this.lblEmpty.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblEmpty.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblEmpty.Location = new System.Drawing.Point(32, 280);
            this.lblEmpty.Name = "lblEmpty";
            this.lblEmpty.Text = "No requests to show.";
            this.lblEmpty.Visible = false;
            //
            // pnlDetail
            //
            this.pnlDetail.BackColor = System.Drawing.Color.White;
            this.pnlDetail.Controls.Add(this.lblDetPurpose);
            this.pnlDetail.Controls.Add(this.lblDetPurposeTitle);
            this.pnlDetail.Controls.Add(this.lblDetTotal);
            this.pnlDetail.Controls.Add(this.lblDetTotalTitle);
            this.pnlDetail.Controls.Add(this.lblDetEst);
            this.pnlDetail.Controls.Add(this.lblDetEstTitle);
            this.pnlDetail.Controls.Add(this.lblDetDelivery);
            this.pnlDetail.Controls.Add(this.lblDetDeliveryTitle);
            this.pnlDetail.Controls.Add(this.lblDetDate);
            this.pnlDetail.Controls.Add(this.lblDetDateTitle);
            this.pnlDetail.Controls.Add(this.lblDetCopies);
            this.pnlDetail.Controls.Add(this.lblDetCopiesTitle);
            this.pnlDetail.Controls.Add(this.pnlDetLine);
            this.pnlDetail.Controls.Add(this.stepper);
            this.pnlDetail.Controls.Add(this.lblDetDocument);
            this.pnlDetail.Controls.Add(this.lblDetRush);
            this.pnlDetail.Controls.Add(this.lblDetTracking);
            this.pnlDetail.Location = new System.Drawing.Point(30, 468);
            this.pnlDetail.Name = "pnlDetail";
            this.pnlDetail.Size = new System.Drawing.Size(910, 230);
            //
            // lblDetTracking
            //
            this.lblDetTracking.AutoSize = true;
            this.lblDetTracking.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblDetTracking.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblDetTracking.Location = new System.Drawing.Point(18, 12);
            this.lblDetTracking.Name = "lblDetTracking";
            this.lblDetTracking.Text = "";
            //
            // lblDetRush
            //
            this.lblDetRush.AutoSize = true;
            this.lblDetRush.BackColor = System.Drawing.Color.FromArgb(255, 244, 199);
            this.lblDetRush.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblDetRush.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblDetRush.Location = new System.Drawing.Point(190, 14);
            this.lblDetRush.Name = "lblDetRush";
            this.lblDetRush.Padding = new System.Windows.Forms.Padding(6, 3, 6, 3);
            this.lblDetRush.Text = "RUSH";
            this.lblDetRush.Visible = false;
            //
            // lblDetDocument
            //
            this.lblDetDocument.AutoSize = true;
            this.lblDetDocument.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblDetDocument.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblDetDocument.Location = new System.Drawing.Point(20, 38);
            this.lblDetDocument.Name = "lblDetDocument";
            this.lblDetDocument.Text = "";
            //
            // stepper
            //
            this.stepper.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.stepper.Location = new System.Drawing.Point(10, 56);
            this.stepper.Name = "stepper";
            this.stepper.Size = new System.Drawing.Size(890, 80);
            //
            // pnlDetLine
            //
            this.pnlDetLine.BackColor = System.Drawing.Color.FromArgb(221, 227, 238);
            this.pnlDetLine.Location = new System.Drawing.Point(20, 142);
            this.pnlDetLine.Name = "pnlDetLine";
            this.pnlDetLine.Size = new System.Drawing.Size(870, 1);
            //
            // lblDetCopiesTitle
            //
            this.lblDetCopiesTitle.AutoSize = true;
            this.lblDetCopiesTitle.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblDetCopiesTitle.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblDetCopiesTitle.Location = new System.Drawing.Point(20, 154);
            this.lblDetCopiesTitle.Name = "lblDetCopiesTitle";
            this.lblDetCopiesTitle.Text = "COPIES";
            //
            // lblDetCopies
            //
            this.lblDetCopies.AutoSize = true;
            this.lblDetCopies.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDetCopies.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblDetCopies.Location = new System.Drawing.Point(20, 172);
            this.lblDetCopies.Name = "lblDetCopies";
            this.lblDetCopies.Text = "";
            //
            // lblDetDateTitle
            //
            this.lblDetDateTitle.AutoSize = true;
            this.lblDetDateTitle.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblDetDateTitle.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblDetDateTitle.Location = new System.Drawing.Point(130, 154);
            this.lblDetDateTitle.Name = "lblDetDateTitle";
            this.lblDetDateTitle.Text = "REQUESTED";
            //
            // lblDetDate
            //
            this.lblDetDate.AutoSize = true;
            this.lblDetDate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDetDate.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblDetDate.Location = new System.Drawing.Point(130, 172);
            this.lblDetDate.Name = "lblDetDate";
            this.lblDetDate.Text = "";
            //
            // lblDetDeliveryTitle
            //
            this.lblDetDeliveryTitle.AutoSize = true;
            this.lblDetDeliveryTitle.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblDetDeliveryTitle.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblDetDeliveryTitle.Location = new System.Drawing.Point(290, 154);
            this.lblDetDeliveryTitle.Name = "lblDetDeliveryTitle";
            this.lblDetDeliveryTitle.Text = "DELIVERY";
            //
            // lblDetDelivery
            //
            this.lblDetDelivery.AutoSize = true;
            this.lblDetDelivery.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDetDelivery.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblDetDelivery.Location = new System.Drawing.Point(290, 172);
            this.lblDetDelivery.Name = "lblDetDelivery";
            this.lblDetDelivery.Text = "";
            //
            // lblDetEstTitle
            //
            this.lblDetEstTitle.AutoSize = true;
            this.lblDetEstTitle.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblDetEstTitle.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblDetEstTitle.Location = new System.Drawing.Point(560, 154);
            this.lblDetEstTitle.Name = "lblDetEstTitle";
            this.lblDetEstTitle.Text = "ESTIMATED READY";
            //
            // lblDetEst
            //
            this.lblDetEst.AutoSize = true;
            this.lblDetEst.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDetEst.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblDetEst.Location = new System.Drawing.Point(560, 172);
            this.lblDetEst.Name = "lblDetEst";
            this.lblDetEst.Text = "";
            //
            // lblDetTotalTitle
            //
            this.lblDetTotalTitle.AutoSize = true;
            this.lblDetTotalTitle.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblDetTotalTitle.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblDetTotalTitle.Location = new System.Drawing.Point(770, 154);
            this.lblDetTotalTitle.Name = "lblDetTotalTitle";
            this.lblDetTotalTitle.Text = "TOTAL";
            //
            // lblDetTotal
            //
            this.lblDetTotal.AutoSize = true;
            this.lblDetTotal.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblDetTotal.ForeColor = System.Drawing.Color.FromArgb(26, 92, 219);
            this.lblDetTotal.Location = new System.Drawing.Point(768, 168);
            this.lblDetTotal.Name = "lblDetTotal";
            this.lblDetTotal.Text = "";
            //
            // lblDetPurposeTitle
            //
            this.lblDetPurposeTitle.AutoSize = true;
            this.lblDetPurposeTitle.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblDetPurposeTitle.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblDetPurposeTitle.Location = new System.Drawing.Point(20, 203);
            this.lblDetPurposeTitle.Name = "lblDetPurposeTitle";
            this.lblDetPurposeTitle.Text = "PURPOSE";
            //
            // lblDetPurpose
            //
            this.lblDetPurpose.AutoEllipsis = true;
            this.lblDetPurpose.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDetPurpose.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblDetPurpose.Location = new System.Drawing.Point(88, 200);
            this.lblDetPurpose.Name = "lblDetPurpose";
            this.lblDetPurpose.Size = new System.Drawing.Size(700, 20);
            this.lblDetPurpose.Text = "";
            //
            // TrackRequestControl
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(242, 245, 250);
            this.Controls.Add(this.pnlDetail);
            this.Controls.Add(this.lblEmpty);
            this.Controls.Add(this.dgvRequests);
            this.Controls.Add(this.cboFilter);
            this.Controls.Add(this.lblAllRequests);
            this.Controls.Add(this.pnlSearch);
            this.Controls.Add(this.lblSub);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblPortalTag);
            this.Name = "TrackRequestControl";
            this.Size = new System.Drawing.Size(970, 718);
            this.Load += new System.EventHandler(this.TrackRequestControl_Load);
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequests)).EndInit();
            this.pnlDetail.ResumeLayout(false);
            this.pnlDetail.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblPortalTag;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Panel pnlSearch;
        private System.Windows.Forms.Label lblSearchTitle;
        private System.Windows.Forms.Label lblSearchSub;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label lblAllRequests;
        private System.Windows.Forms.ComboBox cboFilter;
        private System.Windows.Forms.DataGridView dgvRequests;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTracking;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDocument;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCopies;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAmount;
        private System.Windows.Forms.Label lblEmpty;
        private System.Windows.Forms.Panel pnlDetail;
        private System.Windows.Forms.Label lblDetTracking;
        private System.Windows.Forms.Label lblDetRush;
        private System.Windows.Forms.Label lblDetDocument;
        private STIERegistrar.Forms.StatusStepper stepper;
        private System.Windows.Forms.Panel pnlDetLine;
        private System.Windows.Forms.Label lblDetCopiesTitle;
        private System.Windows.Forms.Label lblDetCopies;
        private System.Windows.Forms.Label lblDetDateTitle;
        private System.Windows.Forms.Label lblDetDate;
        private System.Windows.Forms.Label lblDetDeliveryTitle;
        private System.Windows.Forms.Label lblDetDelivery;
        private System.Windows.Forms.Label lblDetEstTitle;
        private System.Windows.Forms.Label lblDetEst;
        private System.Windows.Forms.Label lblDetTotalTitle;
        private System.Windows.Forms.Label lblDetTotal;
        private System.Windows.Forms.Label lblDetPurposeTitle;
        private System.Windows.Forms.Label lblDetPurpose;
    }
}
