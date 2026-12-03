namespace STIERegistrar.Forms
{
    partial class ReportsControl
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.lblTag = new System.Windows.Forms.Label();
            this.lblHeading = new System.Windows.Forms.Label();
            this.lblSub = new System.Windows.Forms.Label();
            this.btnExportCsv = new System.Windows.Forms.Button();
            this.btnExportPdf = new System.Windows.Forms.Button();
            this.pnlFilters = new System.Windows.Forms.Panel();
            this.lblFDate = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.lblFStatus = new System.Windows.Forms.Label();
            this.cboStatus = new System.Windows.Forms.ComboBox();
            this.lblFStudent = new System.Windows.Forms.Label();
            this.cboStudent = new System.Windows.Forms.ComboBox();
            this.lblFDoc = new System.Windows.Forms.Label();
            this.cboDocumentType = new System.Windows.Forms.ComboBox();
            this.btnApply = new System.Windows.Forms.Button();
            this.pnlCard1 = new System.Windows.Forms.Panel();
            this.lblTotalRequestsKey = new System.Windows.Forms.Label();
            this.lblTotalRequests = new System.Windows.Forms.Label();
            this.lblTotalRequestsSub = new System.Windows.Forms.Label();
            this.pnlCard2 = new System.Windows.Forms.Panel();
            this.lblTotalFeesKey = new System.Windows.Forms.Label();
            this.lblTotalFees = new System.Windows.Forms.Label();
            this.lblTotalFeesSub = new System.Windows.Forms.Label();
            this.pnlCard3 = new System.Windows.Forms.Panel();
            this.lblMostKey = new System.Windows.Forms.Label();
            this.lblMostRequested = new System.Windows.Forms.Label();
            this.lblMostSub = new System.Windows.Forms.Label();
            this.pnlChart = new System.Windows.Forms.Panel();
            this.lblChartTitle = new System.Windows.Forms.Label();
            this.lblChartSub = new System.Windows.Forms.Label();
            this.chartRequests = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.pnlStatus = new System.Windows.Forms.Panel();
            this.lblStatusTitle = new System.Windows.Forms.Label();
            this.lblStatusSub = new System.Windows.Forms.Label();
            this.lblExportNote = new System.Windows.Forms.Label();
            this.lblPendingName = new System.Windows.Forms.Label();
            this.lblPendingCount = new System.Windows.Forms.Label();
            this.barPending = new System.Windows.Forms.ProgressBar();
            this.lblApprovedName = new System.Windows.Forms.Label();
            this.lblApprovedCount = new System.Windows.Forms.Label();
            this.barApproved = new System.Windows.Forms.ProgressBar();
            this.lblProcessingName = new System.Windows.Forms.Label();
            this.lblProcessingCount = new System.Windows.Forms.Label();
            this.barProcessing = new System.Windows.Forms.ProgressBar();
            this.lblReadyName = new System.Windows.Forms.Label();
            this.lblReadyCount = new System.Windows.Forms.Label();
            this.barReady = new System.Windows.Forms.ProgressBar();
            this.lblReleasedName = new System.Windows.Forms.Label();
            this.lblReleasedCount = new System.Windows.Forms.Label();
            this.barReleased = new System.Windows.Forms.ProgressBar();
            this.lblRejectedName = new System.Windows.Forms.Label();
            this.lblRejectedCount = new System.Windows.Forms.Label();
            this.barRejected = new System.Windows.Forms.ProgressBar();
            this.dlgSave = new System.Windows.Forms.SaveFileDialog();
            this.pnlFilters.SuspendLayout();
            this.pnlCard1.SuspendLayout();
            this.pnlCard2.SuspendLayout();
            this.pnlCard3.SuspendLayout();
            this.pnlChart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartRequests)).BeginInit();
            this.pnlStatus.SuspendLayout();
            this.SuspendLayout();
            //
            // lblTag
            //
            this.lblTag.AutoSize = true;
            this.lblTag.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblTag.ForeColor = System.Drawing.Color.FromArgb(26, 92, 219);
            this.lblTag.Location = new System.Drawing.Point(32, 20);
            this.lblTag.Name = "lblTag";
            this.lblTag.Text = "REGISTRAR / REPORTS";
            //
            // lblHeading
            //
            this.lblHeading.AutoSize = true;
            this.lblHeading.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblHeading.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblHeading.Location = new System.Drawing.Point(28, 36);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Text = "A clearer view of campus demand.";
            //
            // lblSub
            //
            this.lblSub.AutoSize = true;
            this.lblSub.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSub.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblSub.Location = new System.Drawing.Point(32, 82);
            this.lblSub.Name = "lblSub";
            this.lblSub.Text = "Monitor request volume, collections, and document trends.";
            //
            // btnExportCsv
            //
            this.btnExportCsv.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnExportCsv.Location = new System.Drawing.Point(716, 36);
            this.btnExportCsv.Name = "btnExportCsv";
            this.btnExportCsv.Size = new System.Drawing.Size(105, 40);
            this.btnExportCsv.TabIndex = 0;
            this.btnExportCsv.Text = "Export CSV";
            this.btnExportCsv.Click += new System.EventHandler(this.btnExportCsv_Click);
            //
            // btnExportPdf
            //
            this.btnExportPdf.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnExportPdf.Location = new System.Drawing.Point(835, 36);
            this.btnExportPdf.Name = "btnExportPdf";
            this.btnExportPdf.Size = new System.Drawing.Size(105, 40);
            this.btnExportPdf.TabIndex = 1;
            this.btnExportPdf.Text = "Export PDF";
            this.btnExportPdf.Click += new System.EventHandler(this.btnExportPdf_Click);
            //
            // pnlFilters
            //
            this.pnlFilters.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.pnlFilters.BackColor = System.Drawing.Color.White;
            this.pnlFilters.Controls.Add(this.btnApply);
            this.pnlFilters.Controls.Add(this.cboDocumentType);
            this.pnlFilters.Controls.Add(this.lblFDoc);
            this.pnlFilters.Controls.Add(this.cboStudent);
            this.pnlFilters.Controls.Add(this.lblFStudent);
            this.pnlFilters.Controls.Add(this.cboStatus);
            this.pnlFilters.Controls.Add(this.lblFStatus);
            this.pnlFilters.Controls.Add(this.dtpTo);
            this.pnlFilters.Controls.Add(this.dtpFrom);
            this.pnlFilters.Controls.Add(this.lblFDate);
            this.pnlFilters.Location = new System.Drawing.Point(30, 112);
            this.pnlFilters.Name = "pnlFilters";
            this.pnlFilters.Size = new System.Drawing.Size(910, 76);
            //
            // lblFDate
            //
            this.lblFDate.AutoSize = true;
            this.lblFDate.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblFDate.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblFDate.Location = new System.Drawing.Point(16, 8);
            this.lblFDate.Name = "lblFDate";
            this.lblFDate.Text = "Date range (from - to)";
            //
            // dtpFrom
            //
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Location = new System.Drawing.Point(16, 30);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(98, 23);
            this.dtpFrom.TabIndex = 2;
            //
            // dtpTo
            //
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Location = new System.Drawing.Point(120, 30);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(98, 23);
            this.dtpTo.TabIndex = 3;
            //
            // lblFStatus
            //
            this.lblFStatus.AutoSize = true;
            this.lblFStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblFStatus.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblFStatus.Location = new System.Drawing.Point(236, 8);
            this.lblFStatus.Name = "lblFStatus";
            this.lblFStatus.Text = "Status";
            //
            // cboStatus
            //
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.Location = new System.Drawing.Point(236, 30);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(130, 23);
            this.cboStatus.TabIndex = 4;
            //
            // lblFStudent
            //
            this.lblFStudent.AutoSize = true;
            this.lblFStudent.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblFStudent.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblFStudent.Location = new System.Drawing.Point(380, 8);
            this.lblFStudent.Name = "lblFStudent";
            this.lblFStudent.Text = "Student";
            //
            // cboStudent
            //
            this.cboStudent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStudent.Location = new System.Drawing.Point(380, 30);
            this.cboStudent.Name = "cboStudent";
            this.cboStudent.Size = new System.Drawing.Size(210, 23);
            this.cboStudent.TabIndex = 5;
            //
            // lblFDoc
            //
            this.lblFDoc.AutoSize = true;
            this.lblFDoc.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblFDoc.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblFDoc.Location = new System.Drawing.Point(604, 8);
            this.lblFDoc.Name = "lblFDoc";
            this.lblFDoc.Text = "Document type";
            //
            // cboDocumentType
            //
            this.cboDocumentType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDocumentType.Location = new System.Drawing.Point(604, 30);
            this.cboDocumentType.Name = "cboDocumentType";
            this.cboDocumentType.Size = new System.Drawing.Size(170, 23);
            this.cboDocumentType.TabIndex = 6;
            //
            // btnApply
            //
            this.btnApply.Location = new System.Drawing.Point(790, 26);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(104, 32);
            this.btnApply.TabIndex = 7;
            this.btnApply.Text = "Apply";
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            //
            // pnlCard1
            //
            this.pnlCard1.BackColor = System.Drawing.Color.White;
            this.pnlCard1.Controls.Add(this.lblTotalRequestsSub);
            this.pnlCard1.Controls.Add(this.lblTotalRequests);
            this.pnlCard1.Controls.Add(this.lblTotalRequestsKey);
            this.pnlCard1.Location = new System.Drawing.Point(30, 204);
            this.pnlCard1.Name = "pnlCard1";
            this.pnlCard1.Size = new System.Drawing.Size(290, 96);
            //
            // lblTotalRequestsKey
            //
            this.lblTotalRequestsKey.AutoSize = true;
            this.lblTotalRequestsKey.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblTotalRequestsKey.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblTotalRequestsKey.Location = new System.Drawing.Point(18, 12);
            this.lblTotalRequestsKey.Name = "lblTotalRequestsKey";
            this.lblTotalRequestsKey.Text = "Total requests";
            //
            // lblTotalRequests
            //
            this.lblTotalRequests.AutoSize = true;
            this.lblTotalRequests.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTotalRequests.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblTotalRequests.Location = new System.Drawing.Point(14, 28);
            this.lblTotalRequests.Name = "lblTotalRequests";
            this.lblTotalRequests.Text = "0";
            //
            // lblTotalRequestsSub
            //
            this.lblTotalRequestsSub.AutoSize = true;
            this.lblTotalRequestsSub.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblTotalRequestsSub.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblTotalRequestsSub.Location = new System.Drawing.Point(18, 72);
            this.lblTotalRequestsSub.Name = "lblTotalRequestsSub";
            this.lblTotalRequestsSub.Text = "All statuses included";
            //
            // pnlCard2
            //
            this.pnlCard2.BackColor = System.Drawing.Color.White;
            this.pnlCard2.Controls.Add(this.lblTotalFeesSub);
            this.pnlCard2.Controls.Add(this.lblTotalFees);
            this.pnlCard2.Controls.Add(this.lblTotalFeesKey);
            this.pnlCard2.Location = new System.Drawing.Point(340, 204);
            this.pnlCard2.Name = "pnlCard2";
            this.pnlCard2.Size = new System.Drawing.Size(290, 96);
            //
            // lblTotalFeesKey
            //
            this.lblTotalFeesKey.AutoSize = true;
            this.lblTotalFeesKey.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblTotalFeesKey.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblTotalFeesKey.Location = new System.Drawing.Point(18, 12);
            this.lblTotalFeesKey.Name = "lblTotalFeesKey";
            this.lblTotalFeesKey.Text = "Total fees collected";
            //
            // lblTotalFees
            //
            this.lblTotalFees.AutoSize = true;
            this.lblTotalFees.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTotalFees.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblTotalFees.Location = new System.Drawing.Point(14, 28);
            this.lblTotalFees.Name = "lblTotalFees";
            this.lblTotalFees.Text = "₱0.00";
            //
            // lblTotalFeesSub
            //
            this.lblTotalFeesSub.AutoSize = true;
            this.lblTotalFeesSub.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblTotalFeesSub.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblTotalFeesSub.Location = new System.Drawing.Point(18, 72);
            this.lblTotalFeesSub.Name = "lblTotalFeesSub";
            this.lblTotalFeesSub.Text = "Verified payments only";
            //
            // pnlCard3
            //
            this.pnlCard3.BackColor = System.Drawing.Color.White;
            this.pnlCard3.Controls.Add(this.lblMostSub);
            this.pnlCard3.Controls.Add(this.lblMostRequested);
            this.pnlCard3.Controls.Add(this.lblMostKey);
            this.pnlCard3.Location = new System.Drawing.Point(650, 204);
            this.pnlCard3.Name = "pnlCard3";
            this.pnlCard3.Size = new System.Drawing.Size(290, 96);
            //
            // lblMostKey
            //
            this.lblMostKey.AutoSize = true;
            this.lblMostKey.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblMostKey.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblMostKey.Location = new System.Drawing.Point(18, 12);
            this.lblMostKey.Name = "lblMostKey";
            this.lblMostKey.Text = "Most requested document";
            //
            // lblMostRequested
            //
            this.lblMostRequested.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblMostRequested.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblMostRequested.Location = new System.Drawing.Point(16, 34);
            this.lblMostRequested.Name = "lblMostRequested";
            this.lblMostRequested.Size = new System.Drawing.Size(266, 30);
            this.lblMostRequested.Text = "-";
            //
            // lblMostSub
            //
            this.lblMostSub.AutoSize = true;
            this.lblMostSub.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblMostSub.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblMostSub.Location = new System.Drawing.Point(18, 72);
            this.lblMostSub.Name = "lblMostSub";
            this.lblMostSub.Text = "";
            //
            // pnlChart
            //
            this.pnlChart.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.pnlChart.BackColor = System.Drawing.Color.White;
            this.pnlChart.Controls.Add(this.chartRequests);
            this.pnlChart.Controls.Add(this.lblChartSub);
            this.pnlChart.Controls.Add(this.lblChartTitle);
            this.pnlChart.Location = new System.Drawing.Point(30, 316);
            this.pnlChart.Name = "pnlChart";
            this.pnlChart.Size = new System.Drawing.Size(600, 366);
            //
            // lblChartTitle
            //
            this.lblChartTitle.AutoSize = true;
            this.lblChartTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblChartTitle.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblChartTitle.Location = new System.Drawing.Point(18, 14);
            this.lblChartTitle.Name = "lblChartTitle";
            this.lblChartTitle.Text = "Requests per document type";
            //
            // lblChartSub
            //
            this.lblChartSub.AutoSize = true;
            this.lblChartSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblChartSub.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblChartSub.Location = new System.Drawing.Point(20, 42);
            this.lblChartSub.Name = "lblChartSub";
            this.lblChartSub.Text = "";
            //
            // chartRequests
            //
            this.chartRequests.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            chartArea1.Name = "ChartArea1";
            this.chartRequests.ChartAreas.Add(chartArea1);
            this.chartRequests.Location = new System.Drawing.Point(12, 66);
            this.chartRequests.Name = "chartRequests";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
            series1.Name = "Requests";
            this.chartRequests.Series.Add(series1);
            this.chartRequests.Size = new System.Drawing.Size(576, 290);
            this.chartRequests.TabIndex = 8;
            //
            // pnlStatus
            //
            this.pnlStatus.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.pnlStatus.BackColor = System.Drawing.Color.White;
            this.pnlStatus.Controls.Add(this.barPending);
            this.pnlStatus.Controls.Add(this.lblPendingCount);
            this.pnlStatus.Controls.Add(this.lblPendingName);
            this.pnlStatus.Controls.Add(this.barApproved);
            this.pnlStatus.Controls.Add(this.lblApprovedCount);
            this.pnlStatus.Controls.Add(this.lblApprovedName);
            this.pnlStatus.Controls.Add(this.barProcessing);
            this.pnlStatus.Controls.Add(this.lblProcessingCount);
            this.pnlStatus.Controls.Add(this.lblProcessingName);
            this.pnlStatus.Controls.Add(this.barReady);
            this.pnlStatus.Controls.Add(this.lblReadyCount);
            this.pnlStatus.Controls.Add(this.lblReadyName);
            this.pnlStatus.Controls.Add(this.barReleased);
            this.pnlStatus.Controls.Add(this.lblReleasedCount);
            this.pnlStatus.Controls.Add(this.lblReleasedName);
            this.pnlStatus.Controls.Add(this.barRejected);
            this.pnlStatus.Controls.Add(this.lblRejectedCount);
            this.pnlStatus.Controls.Add(this.lblRejectedName);
            this.pnlStatus.Controls.Add(this.lblExportNote);
            this.pnlStatus.Controls.Add(this.lblStatusSub);
            this.pnlStatus.Controls.Add(this.lblStatusTitle);
            this.pnlStatus.Location = new System.Drawing.Point(636, 316);
            this.pnlStatus.Name = "pnlStatus";
            this.pnlStatus.Size = new System.Drawing.Size(304, 366);
            //
            // lblStatusTitle
            //
            this.lblStatusTitle.AutoSize = true;
            this.lblStatusTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblStatusTitle.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblStatusTitle.Location = new System.Drawing.Point(18, 14);
            this.lblStatusTitle.Name = "lblStatusTitle";
            this.lblStatusTitle.Text = "Status breakdown";
            //
            // lblStatusSub
            //
            this.lblStatusSub.AutoSize = true;
            this.lblStatusSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblStatusSub.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblStatusSub.Location = new System.Drawing.Point(20, 42);
            this.lblStatusSub.Name = "lblStatusSub";
            this.lblStatusSub.Text = "Across the selected date range";
            //
            // lblExportNote
            //
            this.lblExportNote.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.lblExportNote.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblExportNote.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblExportNote.Location = new System.Drawing.Point(18, 336);
            this.lblExportNote.Name = "lblExportNote";
            this.lblExportNote.Size = new System.Drawing.Size(270, 18);
            this.lblExportNote.Text = "CSV and PDF include active filters.";
            //
            // lblPendingName
            //
            this.lblPendingName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPendingName.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblPendingName.Location = new System.Drawing.Point(18, 92);
            this.lblPendingName.Name = "lblPendingName";
            this.lblPendingName.Size = new System.Drawing.Size(180, 18);
            this.lblPendingName.Text = "Pending";
            //
            // lblPendingCount
            //
            this.lblPendingCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPendingCount.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblPendingCount.Location = new System.Drawing.Point(230, 92);
            this.lblPendingCount.Name = "lblPendingCount";
            this.lblPendingCount.Size = new System.Drawing.Size(56, 18);
            this.lblPendingCount.Text = "0";
            this.lblPendingCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // barPending
            //
            this.barPending.Location = new System.Drawing.Point(18, 112);
            this.barPending.Name = "barPending";
            this.barPending.Size = new System.Drawing.Size(268, 8);
            this.barPending.Style = System.Windows.Forms.ProgressBarStyle.Continuous;

            //
            // lblApprovedName
            //
            this.lblApprovedName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblApprovedName.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblApprovedName.Location = new System.Drawing.Point(18, 130);
            this.lblApprovedName.Name = "lblApprovedName";
            this.lblApprovedName.Size = new System.Drawing.Size(180, 18);
            this.lblApprovedName.Text = "Approved";
            //
            // lblApprovedCount
            //
            this.lblApprovedCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblApprovedCount.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblApprovedCount.Location = new System.Drawing.Point(230, 130);
            this.lblApprovedCount.Name = "lblApprovedCount";
            this.lblApprovedCount.Size = new System.Drawing.Size(56, 18);
            this.lblApprovedCount.Text = "0";
            this.lblApprovedCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // barApproved
            //
            this.barApproved.Location = new System.Drawing.Point(18, 150);
            this.barApproved.Name = "barApproved";
            this.barApproved.Size = new System.Drawing.Size(268, 8);
            this.barApproved.Style = System.Windows.Forms.ProgressBarStyle.Continuous;

            //
            // lblProcessingName
            //
            this.lblProcessingName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblProcessingName.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblProcessingName.Location = new System.Drawing.Point(18, 168);
            this.lblProcessingName.Name = "lblProcessingName";
            this.lblProcessingName.Size = new System.Drawing.Size(180, 18);
            this.lblProcessingName.Text = "Processing";
            //
            // lblProcessingCount
            //
            this.lblProcessingCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblProcessingCount.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblProcessingCount.Location = new System.Drawing.Point(230, 168);
            this.lblProcessingCount.Name = "lblProcessingCount";
            this.lblProcessingCount.Size = new System.Drawing.Size(56, 18);
            this.lblProcessingCount.Text = "0";
            this.lblProcessingCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // barProcessing
            //
            this.barProcessing.Location = new System.Drawing.Point(18, 188);
            this.barProcessing.Name = "barProcessing";
            this.barProcessing.Size = new System.Drawing.Size(268, 8);
            this.barProcessing.Style = System.Windows.Forms.ProgressBarStyle.Continuous;

            //
            // lblReadyName
            //
            this.lblReadyName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblReadyName.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblReadyName.Location = new System.Drawing.Point(18, 206);
            this.lblReadyName.Name = "lblReadyName";
            this.lblReadyName.Size = new System.Drawing.Size(180, 18);
            this.lblReadyName.Text = "Ready for Pick-up";
            //
            // lblReadyCount
            //
            this.lblReadyCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblReadyCount.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblReadyCount.Location = new System.Drawing.Point(230, 206);
            this.lblReadyCount.Name = "lblReadyCount";
            this.lblReadyCount.Size = new System.Drawing.Size(56, 18);
            this.lblReadyCount.Text = "0";
            this.lblReadyCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // barReady
            //
            this.barReady.Location = new System.Drawing.Point(18, 226);
            this.barReady.Name = "barReady";
            this.barReady.Size = new System.Drawing.Size(268, 8);
            this.barReady.Style = System.Windows.Forms.ProgressBarStyle.Continuous;

            //
            // lblReleasedName
            //
            this.lblReleasedName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblReleasedName.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblReleasedName.Location = new System.Drawing.Point(18, 244);
            this.lblReleasedName.Name = "lblReleasedName";
            this.lblReleasedName.Size = new System.Drawing.Size(180, 18);
            this.lblReleasedName.Text = "Released";
            //
            // lblReleasedCount
            //
            this.lblReleasedCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblReleasedCount.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblReleasedCount.Location = new System.Drawing.Point(230, 244);
            this.lblReleasedCount.Name = "lblReleasedCount";
            this.lblReleasedCount.Size = new System.Drawing.Size(56, 18);
            this.lblReleasedCount.Text = "0";
            this.lblReleasedCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // barReleased
            //
            this.barReleased.Location = new System.Drawing.Point(18, 264);
            this.barReleased.Name = "barReleased";
            this.barReleased.Size = new System.Drawing.Size(268, 8);
            this.barReleased.Style = System.Windows.Forms.ProgressBarStyle.Continuous;

            //
            // lblRejectedName
            //
            this.lblRejectedName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRejectedName.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblRejectedName.Location = new System.Drawing.Point(18, 282);
            this.lblRejectedName.Name = "lblRejectedName";
            this.lblRejectedName.Size = new System.Drawing.Size(180, 18);
            this.lblRejectedName.Text = "Rejected";
            //
            // lblRejectedCount
            //
            this.lblRejectedCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRejectedCount.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblRejectedCount.Location = new System.Drawing.Point(230, 282);
            this.lblRejectedCount.Name = "lblRejectedCount";
            this.lblRejectedCount.Size = new System.Drawing.Size(56, 18);
            this.lblRejectedCount.Text = "0";
            this.lblRejectedCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // barRejected
            //
            this.barRejected.Location = new System.Drawing.Point(18, 302);
            this.barRejected.Name = "barRejected";
            this.barRejected.Size = new System.Drawing.Size(268, 8);
            this.barRejected.Style = System.Windows.Forms.ProgressBarStyle.Continuous;

            //
            // dlgSave
            //
            this.dlgSave.OverwritePrompt = true;
            //
            // ReportsControl
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(242, 245, 250);
            this.Controls.Add(this.pnlStatus);
            this.Controls.Add(this.pnlChart);
            this.Controls.Add(this.pnlCard3);
            this.Controls.Add(this.pnlCard2);
            this.Controls.Add(this.pnlCard1);
            this.Controls.Add(this.pnlFilters);
            this.Controls.Add(this.btnExportPdf);
            this.Controls.Add(this.btnExportCsv);
            this.Controls.Add(this.lblSub);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.lblTag);
            this.Name = "ReportsControl";
            this.Size = new System.Drawing.Size(970, 692);
            this.Load += new System.EventHandler(this.ReportsControl_Load);
            this.pnlFilters.ResumeLayout(false);
            this.pnlFilters.PerformLayout();
            this.pnlCard1.ResumeLayout(false);
            this.pnlCard1.PerformLayout();
            this.pnlCard2.ResumeLayout(false);
            this.pnlCard2.PerformLayout();
            this.pnlCard3.ResumeLayout(false);
            this.pnlCard3.PerformLayout();
            this.pnlChart.ResumeLayout(false);
            this.pnlChart.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartRequests)).EndInit();
            this.pnlStatus.ResumeLayout(false);
            this.pnlStatus.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTag;
        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Button btnExportCsv;
        private System.Windows.Forms.Button btnExportPdf;
        private System.Windows.Forms.Panel pnlFilters;
        private System.Windows.Forms.Label lblFDate;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Label lblFStatus;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.Label lblFStudent;
        private System.Windows.Forms.ComboBox cboStudent;
        private System.Windows.Forms.Label lblFDoc;
        private System.Windows.Forms.ComboBox cboDocumentType;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.Panel pnlCard1;
        private System.Windows.Forms.Label lblTotalRequestsKey;
        private System.Windows.Forms.Label lblTotalRequests;
        private System.Windows.Forms.Label lblTotalRequestsSub;
        private System.Windows.Forms.Panel pnlCard2;
        private System.Windows.Forms.Label lblTotalFeesKey;
        private System.Windows.Forms.Label lblTotalFees;
        private System.Windows.Forms.Label lblTotalFeesSub;
        private System.Windows.Forms.Panel pnlCard3;
        private System.Windows.Forms.Label lblMostKey;
        private System.Windows.Forms.Label lblMostRequested;
        private System.Windows.Forms.Label lblMostSub;
        private System.Windows.Forms.Panel pnlChart;
        private System.Windows.Forms.Label lblChartTitle;
        private System.Windows.Forms.Label lblChartSub;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartRequests;
        private System.Windows.Forms.Panel pnlStatus;
        private System.Windows.Forms.Label lblStatusTitle;
        private System.Windows.Forms.Label lblStatusSub;
        private System.Windows.Forms.Label lblExportNote;
        private System.Windows.Forms.Label lblPendingName;
        private System.Windows.Forms.Label lblPendingCount;
        private System.Windows.Forms.ProgressBar barPending;
        private System.Windows.Forms.Label lblApprovedName;
        private System.Windows.Forms.Label lblApprovedCount;
        private System.Windows.Forms.ProgressBar barApproved;
        private System.Windows.Forms.Label lblProcessingName;
        private System.Windows.Forms.Label lblProcessingCount;
        private System.Windows.Forms.ProgressBar barProcessing;
        private System.Windows.Forms.Label lblReadyName;
        private System.Windows.Forms.Label lblReadyCount;
        private System.Windows.Forms.ProgressBar barReady;
        private System.Windows.Forms.Label lblReleasedName;
        private System.Windows.Forms.Label lblReleasedCount;
        private System.Windows.Forms.ProgressBar barReleased;
        private System.Windows.Forms.Label lblRejectedName;
        private System.Windows.Forms.Label lblRejectedCount;
        private System.Windows.Forms.ProgressBar barRejected;
        private System.Windows.Forms.SaveFileDialog dlgSave;
    }
}
