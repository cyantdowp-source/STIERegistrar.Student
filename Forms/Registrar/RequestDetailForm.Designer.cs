namespace STIERegistrar.Forms
{
    partial class RequestDetailForm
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
            this.lblBreadcrumb = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblRushBadge = new System.Windows.Forms.Label();
            this.lblStatusBadge = new System.Windows.Forms.Label();
            this.lblRequestedBy = new System.Windows.Forms.Label();
            this.btnDelete = new System.Windows.Forms.Button();
            this.pnlFlow = new System.Windows.Forms.Panel();
            this.lblFlowTitle = new System.Windows.Forms.Label();
            this.lblFlow = new System.Windows.Forms.Label();
            this.lblOrRejected = new System.Windows.Forms.Label();
            this.pnlDetails = new System.Windows.Forms.Panel();
            this.lblDetailsTitle = new System.Windows.Forms.Label();
            this.lblStudentKey = new System.Windows.Forms.Label();
            this.lblStudentVal = new System.Windows.Forms.Label();
            this.lblProgramKey = new System.Windows.Forms.Label();
            this.lblProgramVal = new System.Windows.Forms.Label();
            this.lblPurposeKey = new System.Windows.Forms.Label();
            this.lblPurposeVal = new System.Windows.Forms.Label();
            this.lblDocumentKey = new System.Windows.Forms.Label();
            this.lblDocumentVal = new System.Windows.Forms.Label();
            this.lblDeliveryKey = new System.Windows.Forms.Label();
            this.lblDeliveryVal = new System.Windows.Forms.Label();
            this.pnlPayment = new System.Windows.Forms.Panel();
            this.lblPayTitle = new System.Windows.Forms.Label();
            this.lblPaid = new System.Windows.Forms.Label();
            this.lblDocFeeKey = new System.Windows.Forms.Label();
            this.lblDocFee = new System.Windows.Forms.Label();
            this.lblRushFeeKey = new System.Windows.Forms.Label();
            this.lblRushFee = new System.Windows.Forms.Label();
            this.lblTotalKey = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblMethodRef = new System.Windows.Forms.Label();
            this.lnkViewReceipt = new System.Windows.Forms.LinkLabel();
            this.pnlHistory = new System.Windows.Forms.Panel();
            this.lblHistoryTitle = new System.Windows.Forms.Label();
            this.lblHistorySub = new System.Windows.Forms.Label();
            this.dgvStatusHistory = new System.Windows.Forms.DataGridView();
            this.colHStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHWho = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHRemarks = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlMove = new System.Windows.Forms.Panel();
            this.lblMoveTitle = new System.Windows.Forms.Label();
            this.lblNextKey = new System.Windows.Forms.Label();
            this.cboNextStatus = new System.Windows.Forms.ComboBox();
            this.lblRemarksKey = new System.Windows.Forms.Label();
            this.cboRejectReason = new System.Windows.Forms.ComboBox();
            this.txtOtherReason = new System.Windows.Forms.TextBox();
            this.btnUpdateStatus = new System.Windows.Forms.Button();
            this.lblPopupNote = new System.Windows.Forms.Label();
            this.btnReject = new System.Windows.Forms.Button();
            this.pnlFlow.SuspendLayout();
            this.pnlDetails.SuspendLayout();
            this.pnlPayment.SuspendLayout();
            this.pnlHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStatusHistory)).BeginInit();
            this.pnlMove.SuspendLayout();
            this.SuspendLayout();
            //
            // lblBreadcrumb
            //
            this.lblBreadcrumb.AutoSize = true;
            this.lblBreadcrumb.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblBreadcrumb.ForeColor = System.Drawing.Color.FromArgb(26, 92, 219);
            this.lblBreadcrumb.Location = new System.Drawing.Point(26, 16);
            this.lblBreadcrumb.Name = "lblBreadcrumb";
            this.lblBreadcrumb.Text = "REQUESTS /";
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblTitle.Location = new System.Drawing.Point(22, 32);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Request";
            //
            // lblRushBadge
            //
            this.lblRushBadge.AutoSize = true;
            this.lblRushBadge.BackColor = System.Drawing.Color.FromArgb(255, 244, 199);
            this.lblRushBadge.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblRushBadge.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblRushBadge.Location = new System.Drawing.Point(330, 46);
            this.lblRushBadge.Name = "lblRushBadge";
            this.lblRushBadge.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.lblRushBadge.Text = "RUSH";
            this.lblRushBadge.Visible = false;
            //
            // lblStatusBadge
            //
            this.lblStatusBadge.AutoSize = true;
            this.lblStatusBadge.BackColor = System.Drawing.Color.FromArgb(232, 239, 252);
            this.lblStatusBadge.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblStatusBadge.ForeColor = System.Drawing.Color.FromArgb(15, 52, 120);
            this.lblStatusBadge.Location = new System.Drawing.Point(430, 46);
            this.lblStatusBadge.Name = "lblStatusBadge";
            this.lblStatusBadge.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.lblStatusBadge.Text = "Status";
            //
            // lblRequestedBy
            //
            this.lblRequestedBy.AutoSize = true;
            this.lblRequestedBy.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRequestedBy.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblRequestedBy.Location = new System.Drawing.Point(26, 82);
            this.lblRequestedBy.Name = "lblRequestedBy";
            //
            // btnDelete
            //
            this.btnDelete.Location = new System.Drawing.Point(828, 30);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(90, 36);
            this.btnDelete.TabIndex = 1;
            this.btnDelete.Text = "Delete";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            //
            // pnlFlow
            //
            this.pnlFlow.BackColor = System.Drawing.Color.FromArgb(15, 52, 120);
            this.pnlFlow.Controls.Add(this.lblOrRejected);
            this.pnlFlow.Controls.Add(this.lblFlow);
            this.pnlFlow.Controls.Add(this.lblFlowTitle);
            this.pnlFlow.Location = new System.Drawing.Point(24, 112);
            this.pnlFlow.Name = "pnlFlow";
            this.pnlFlow.Size = new System.Drawing.Size(894, 70);
            //
            // lblFlowTitle
            //
            this.lblFlowTitle.AutoSize = true;
            this.lblFlowTitle.Font = new System.Drawing.Font("Segoe UI", 7F);
            this.lblFlowTitle.ForeColor = System.Drawing.Color.White;
            this.lblFlowTitle.Location = new System.Drawing.Point(18, 10);
            this.lblFlowTitle.Name = "lblFlowTitle";
            this.lblFlowTitle.Text = "REQUEST STATUS";
            //
            // lblFlow
            //
            this.lblFlow.AutoSize = true;
            this.lblFlow.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblFlow.ForeColor = System.Drawing.Color.White;
            this.lblFlow.Location = new System.Drawing.Point(18, 32);
            this.lblFlow.Name = "lblFlow";
            this.lblFlow.Text = "Pending  →  Approved  →  Processing  →  Ready for Pick-up  →  Released";
            //
            // lblOrRejected
            //
            this.lblOrRejected.AutoSize = true;
            this.lblOrRejected.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblOrRejected.ForeColor = System.Drawing.Color.FromArgb(255, 213, 74);
            this.lblOrRejected.Location = new System.Drawing.Point(800, 36);
            this.lblOrRejected.Name = "lblOrRejected";
            this.lblOrRejected.Text = "or Rejected";
            //
            // pnlDetails
            //
            this.pnlDetails.BackColor = System.Drawing.Color.White;
            this.pnlDetails.Controls.Add(this.lblDeliveryVal);
            this.pnlDetails.Controls.Add(this.lblDeliveryKey);
            this.pnlDetails.Controls.Add(this.lblDocumentVal);
            this.pnlDetails.Controls.Add(this.lblDocumentKey);
            this.pnlDetails.Controls.Add(this.lblPurposeVal);
            this.pnlDetails.Controls.Add(this.lblPurposeKey);
            this.pnlDetails.Controls.Add(this.lblProgramVal);
            this.pnlDetails.Controls.Add(this.lblProgramKey);
            this.pnlDetails.Controls.Add(this.lblStudentVal);
            this.pnlDetails.Controls.Add(this.lblStudentKey);
            this.pnlDetails.Controls.Add(this.lblDetailsTitle);
            this.pnlDetails.Location = new System.Drawing.Point(24, 196);
            this.pnlDetails.Name = "pnlDetails";
            this.pnlDetails.Size = new System.Drawing.Size(540, 180);
            //
            // lblDetailsTitle
            //
            this.lblDetailsTitle.AutoSize = true;
            this.lblDetailsTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblDetailsTitle.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblDetailsTitle.Location = new System.Drawing.Point(18, 14);
            this.lblDetailsTitle.Name = "lblDetailsTitle";
            this.lblDetailsTitle.Text = "Request details";
            //
            // lblStudentKey
            //
            this.lblStudentKey.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStudentKey.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblStudentKey.Location = new System.Drawing.Point(18, 52);
            this.lblStudentKey.Name = "lblStudentKey";
            this.lblStudentKey.Size = new System.Drawing.Size(90, 20);
            this.lblStudentKey.Text = "Student";
            //
            // lblStudentVal
            //
            this.lblStudentVal.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStudentVal.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblStudentVal.Location = new System.Drawing.Point(120, 52);
            this.lblStudentVal.Name = "lblStudentVal";
            this.lblStudentVal.Size = new System.Drawing.Size(405, 20);
            //
            // lblProgramKey
            //
            this.lblProgramKey.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblProgramKey.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblProgramKey.Location = new System.Drawing.Point(18, 78);
            this.lblProgramKey.Name = "lblProgramKey";
            this.lblProgramKey.Size = new System.Drawing.Size(90, 20);
            this.lblProgramKey.Text = "Program";
            //
            // lblProgramVal
            //
            this.lblProgramVal.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblProgramVal.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblProgramVal.Location = new System.Drawing.Point(120, 78);
            this.lblProgramVal.Name = "lblProgramVal";
            this.lblProgramVal.Size = new System.Drawing.Size(405, 20);
            //
            // lblPurposeKey
            //
            this.lblPurposeKey.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPurposeKey.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblPurposeKey.Location = new System.Drawing.Point(18, 104);
            this.lblPurposeKey.Name = "lblPurposeKey";
            this.lblPurposeKey.Size = new System.Drawing.Size(90, 20);
            this.lblPurposeKey.Text = "Purpose";
            //
            // lblPurposeVal
            //
            this.lblPurposeVal.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPurposeVal.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblPurposeVal.Location = new System.Drawing.Point(120, 104);
            this.lblPurposeVal.Name = "lblPurposeVal";
            this.lblPurposeVal.Size = new System.Drawing.Size(405, 20);
            //
            // lblDocumentKey
            //
            this.lblDocumentKey.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDocumentKey.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblDocumentKey.Location = new System.Drawing.Point(18, 130);
            this.lblDocumentKey.Name = "lblDocumentKey";
            this.lblDocumentKey.Size = new System.Drawing.Size(90, 20);
            this.lblDocumentKey.Text = "Document";
            //
            // lblDocumentVal
            //
            this.lblDocumentVal.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDocumentVal.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblDocumentVal.Location = new System.Drawing.Point(120, 130);
            this.lblDocumentVal.Name = "lblDocumentVal";
            this.lblDocumentVal.Size = new System.Drawing.Size(405, 20);
            //
            // lblDeliveryKey
            //
            this.lblDeliveryKey.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDeliveryKey.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblDeliveryKey.Location = new System.Drawing.Point(18, 156);
            this.lblDeliveryKey.Name = "lblDeliveryKey";
            this.lblDeliveryKey.Size = new System.Drawing.Size(90, 20);
            this.lblDeliveryKey.Text = "Delivery";
            //
            // lblDeliveryVal
            //
            this.lblDeliveryVal.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDeliveryVal.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblDeliveryVal.Location = new System.Drawing.Point(120, 156);
            this.lblDeliveryVal.Name = "lblDeliveryVal";
            this.lblDeliveryVal.Size = new System.Drawing.Size(405, 20);
            //
            // pnlPayment
            //
            this.pnlPayment.BackColor = System.Drawing.Color.White;
            this.pnlPayment.Controls.Add(this.lnkViewReceipt);
            this.pnlPayment.Controls.Add(this.lblMethodRef);
            this.pnlPayment.Controls.Add(this.lblTotal);
            this.pnlPayment.Controls.Add(this.lblTotalKey);
            this.pnlPayment.Controls.Add(this.lblRushFee);
            this.pnlPayment.Controls.Add(this.lblRushFeeKey);
            this.pnlPayment.Controls.Add(this.lblDocFee);
            this.pnlPayment.Controls.Add(this.lblDocFeeKey);
            this.pnlPayment.Controls.Add(this.lblPaid);
            this.pnlPayment.Controls.Add(this.lblPayTitle);
            this.pnlPayment.Location = new System.Drawing.Point(580, 196);
            this.pnlPayment.Name = "pnlPayment";
            this.pnlPayment.Size = new System.Drawing.Size(338, 180);
            //
            // lblPayTitle
            //
            this.lblPayTitle.AutoSize = true;
            this.lblPayTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblPayTitle.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblPayTitle.Location = new System.Drawing.Point(18, 14);
            this.lblPayTitle.Name = "lblPayTitle";
            this.lblPayTitle.Text = "Payment";
            //
            // lblPaid
            //
            this.lblPaid.BackColor = System.Drawing.Color.FromArgb(232, 239, 252);
            this.lblPaid.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblPaid.ForeColor = System.Drawing.Color.FromArgb(15, 52, 120);
            this.lblPaid.Location = new System.Drawing.Point(244, 16);
            this.lblPaid.Name = "lblPaid";
            this.lblPaid.Size = new System.Drawing.Size(76, 22);
            this.lblPaid.Text = "PENDING";
            this.lblPaid.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblDocFeeKey
            //
            this.lblDocFeeKey.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDocFeeKey.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblDocFeeKey.Location = new System.Drawing.Point(18, 52);
            this.lblDocFeeKey.Name = "lblDocFeeKey";
            this.lblDocFeeKey.Size = new System.Drawing.Size(140, 20);
            this.lblDocFeeKey.Text = "Document fees";
            //
            // lblDocFee
            //
            this.lblDocFee.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDocFee.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblDocFee.Location = new System.Drawing.Point(200, 52);
            this.lblDocFee.Name = "lblDocFee";
            this.lblDocFee.Size = new System.Drawing.Size(120, 20);
            this.lblDocFee.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblRushFeeKey
            //
            this.lblRushFeeKey.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRushFeeKey.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblRushFeeKey.Location = new System.Drawing.Point(18, 78);
            this.lblRushFeeKey.Name = "lblRushFeeKey";
            this.lblRushFeeKey.Size = new System.Drawing.Size(140, 20);
            this.lblRushFeeKey.Text = "Rush fee";
            //
            // lblRushFee
            //
            this.lblRushFee.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRushFee.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblRushFee.Location = new System.Drawing.Point(200, 78);
            this.lblRushFee.Name = "lblRushFee";
            this.lblRushFee.Size = new System.Drawing.Size(120, 20);
            this.lblRushFee.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblTotalKey
            //
            this.lblTotalKey.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTotalKey.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblTotalKey.Location = new System.Drawing.Point(18, 116);
            this.lblTotalKey.Name = "lblTotalKey";
            this.lblTotalKey.Size = new System.Drawing.Size(120, 22);
            this.lblTotalKey.Text = "Total amount";
            //
            // lblTotal
            //
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(26, 92, 219);
            this.lblTotal.Location = new System.Drawing.Point(150, 108);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(170, 34);
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblMethodRef
            //
            this.lblMethodRef.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblMethodRef.ForeColor = System.Drawing.Color.FromArgb(26, 92, 219);
            this.lblMethodRef.Location = new System.Drawing.Point(18, 150);
            this.lblMethodRef.Name = "lblMethodRef";
            this.lblMethodRef.Size = new System.Drawing.Size(210, 20);
            //
            // lnkViewReceipt
            //
            this.lnkViewReceipt.AutoSize = true;
            this.lnkViewReceipt.Location = new System.Drawing.Point(240, 150);
            this.lnkViewReceipt.Name = "lnkViewReceipt";
            this.lnkViewReceipt.TabStop = true;
            this.lnkViewReceipt.Text = "View receipt";
            this.lnkViewReceipt.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkViewReceipt_LinkClicked);
            //
            // pnlHistory
            //
            this.pnlHistory.BackColor = System.Drawing.Color.White;
            this.pnlHistory.Controls.Add(this.dgvStatusHistory);
            this.pnlHistory.Controls.Add(this.lblHistorySub);
            this.pnlHistory.Controls.Add(this.lblHistoryTitle);
            this.pnlHistory.Location = new System.Drawing.Point(24, 390);
            this.pnlHistory.Name = "pnlHistory";
            this.pnlHistory.Size = new System.Drawing.Size(540, 304);
            //
            // lblHistoryTitle
            //
            this.lblHistoryTitle.AutoSize = true;
            this.lblHistoryTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblHistoryTitle.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblHistoryTitle.Location = new System.Drawing.Point(18, 14);
            this.lblHistoryTitle.Name = "lblHistoryTitle";
            this.lblHistoryTitle.Text = "Status history";
            //
            // lblHistorySub
            //
            this.lblHistorySub.AutoSize = true;
            this.lblHistorySub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblHistorySub.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblHistorySub.Location = new System.Drawing.Point(20, 42);
            this.lblHistorySub.Name = "lblHistorySub";
            this.lblHistorySub.Text = "Every change records who, what, and when.";
            //
            // dgvStatusHistory
            //
            this.dgvStatusHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvStatusHistory.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colHStatus, this.colHWho, this.colHDate, this.colHRemarks });
            this.dgvStatusHistory.Location = new System.Drawing.Point(16, 68);
            this.dgvStatusHistory.Name = "dgvStatusHistory";
            this.dgvStatusHistory.Size = new System.Drawing.Size(508, 190);
            this.dgvStatusHistory.TabIndex = 2;
            //
            // colHStatus
            //
            this.colHStatus.FillWeight = 70F;
            this.colHStatus.HeaderText = "STATUS";
            this.colHStatus.Name = "colHStatus";
            //
            // colHWho
            //
            this.colHWho.HeaderText = "WHO";
            this.colHWho.Name = "colHWho";
            //
            // colHDate
            //
            this.colHDate.HeaderText = "WHEN";
            this.colHDate.Name = "colHDate";
            //
            // colHRemarks
            //
            this.colHRemarks.FillWeight = 70F;
            this.colHRemarks.HeaderText = "REMARKS";
            this.colHRemarks.Name = "colHRemarks";
            //
            // pnlMove
            //
            this.pnlMove.BackColor = System.Drawing.Color.White;
            this.pnlMove.Controls.Add(this.btnReject);
            this.pnlMove.Controls.Add(this.lblPopupNote);
            this.pnlMove.Controls.Add(this.btnUpdateStatus);
            this.pnlMove.Controls.Add(this.txtOtherReason);
            this.pnlMove.Controls.Add(this.cboRejectReason);
            this.pnlMove.Controls.Add(this.lblRemarksKey);
            this.pnlMove.Controls.Add(this.cboNextStatus);
            this.pnlMove.Controls.Add(this.lblNextKey);
            this.pnlMove.Controls.Add(this.lblMoveTitle);
            this.pnlMove.Location = new System.Drawing.Point(580, 390);
            this.pnlMove.Name = "pnlMove";
            this.pnlMove.Size = new System.Drawing.Size(338, 304);
            //
            // lblMoveTitle
            //
            this.lblMoveTitle.AutoSize = true;
            this.lblMoveTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblMoveTitle.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblMoveTitle.Location = new System.Drawing.Point(18, 14);
            this.lblMoveTitle.Name = "lblMoveTitle";
            this.lblMoveTitle.Text = "Move this request forward";
            //
            // lblNextKey
            //
            this.lblNextKey.AutoSize = true;
            this.lblNextKey.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblNextKey.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblNextKey.Location = new System.Drawing.Point(18, 48);
            this.lblNextKey.Name = "lblNextKey";
            this.lblNextKey.Text = "Next status";
            //
            // cboNextStatus
            //
            this.cboNextStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNextStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboNextStatus.Location = new System.Drawing.Point(18, 68);
            this.cboNextStatus.Name = "cboNextStatus";
            this.cboNextStatus.Size = new System.Drawing.Size(302, 25);
            this.cboNextStatus.TabIndex = 3;
            //
            // lblRemarksKey
            //
            this.lblRemarksKey.AutoSize = true;
            this.lblRemarksKey.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblRemarksKey.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblRemarksKey.Location = new System.Drawing.Point(18, 102);
            this.lblRemarksKey.Name = "lblRemarksKey";
            this.lblRemarksKey.Text = "Reason for rejecting (choose from the list)";
            //
            // cboRejectReason
            //
            this.cboRejectReason.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRejectReason.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboRejectReason.FormattingEnabled = true;
            this.cboRejectReason.Location = new System.Drawing.Point(18, 122);
            this.cboRejectReason.Name = "cboRejectReason";
            this.cboRejectReason.DropDownWidth = 330;
            this.cboRejectReason.Size = new System.Drawing.Size(302, 25);
            this.cboRejectReason.TabIndex = 4;
            this.cboRejectReason.SelectedIndexChanged += new System.EventHandler(this.cboRejectReason_SelectedIndexChanged);
            //
            // txtOtherReason
            //
            this.txtOtherReason.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtOtherReason.Location = new System.Drawing.Point(18, 154);
            this.txtOtherReason.MaxLength = 120;
            this.txtOtherReason.Name = "txtOtherReason";
            this.txtOtherReason.PlaceholderText = "Type the reason for rejecting";
            this.txtOtherReason.Size = new System.Drawing.Size(302, 25);
            this.txtOtherReason.TabIndex = 5;
            this.txtOtherReason.Visible = false;
            //
            // btnUpdateStatus
            //
            this.btnUpdateStatus.Location = new System.Drawing.Point(18, 158);
            this.btnUpdateStatus.Name = "btnUpdateStatus";
            this.btnUpdateStatus.Size = new System.Drawing.Size(302, 40);
            this.btnUpdateStatus.TabIndex = 5;
            this.btnUpdateStatus.Text = "Update status && notify student";
            this.btnUpdateStatus.Click += new System.EventHandler(this.btnUpdateStatus_Click);
            //
            // lblPopupNote
            //
            this.lblPopupNote.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblPopupNote.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblPopupNote.Location = new System.Drawing.Point(18, 204);
            this.lblPopupNote.Name = "lblPopupNote";
            this.lblPopupNote.Size = new System.Drawing.Size(302, 34);
            this.lblPopupNote.Text = "A pop-up alerts the student when the status becomes \"Ready for Pick-up\".";
            //
            // btnReject
            //
            this.btnReject.Location = new System.Drawing.Point(18, 238);
            this.btnReject.Name = "btnReject";
            this.btnReject.Size = new System.Drawing.Size(120, 26);
            this.btnReject.TabIndex = 6;
            this.btnReject.Text = "Reject request";
            this.btnReject.Click += new System.EventHandler(this.btnReject_Click);
            //
            // RequestDetailForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(242, 245, 250);
            this.ClientSize = new System.Drawing.Size(944, 718);
            this.Controls.Add(this.pnlMove);
            this.Controls.Add(this.pnlHistory);
            this.Controls.Add(this.pnlPayment);
            this.Controls.Add(this.pnlDetails);
            this.Controls.Add(this.pnlFlow);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.lblRequestedBy);
            this.Controls.Add(this.lblStatusBadge);
            this.Controls.Add(this.lblRushBadge);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblBreadcrumb);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "RequestDetailForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "STI E-Registrar - Request details";
            this.Load += new System.EventHandler(this.RequestDetailForm_Load);
            this.pnlFlow.ResumeLayout(false);
            this.pnlFlow.PerformLayout();
            this.pnlDetails.ResumeLayout(false);
            this.pnlDetails.PerformLayout();
            this.pnlPayment.ResumeLayout(false);
            this.pnlPayment.PerformLayout();
            this.pnlHistory.ResumeLayout(false);
            this.pnlHistory.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStatusHistory)).EndInit();
            this.pnlMove.ResumeLayout(false);
            this.pnlMove.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblBreadcrumb;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblRushBadge;
        private System.Windows.Forms.Label lblStatusBadge;
        private System.Windows.Forms.Label lblRequestedBy;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Panel pnlFlow;
        private System.Windows.Forms.Label lblFlowTitle;
        private System.Windows.Forms.Label lblFlow;
        private System.Windows.Forms.Label lblOrRejected;
        private System.Windows.Forms.Panel pnlDetails;
        private System.Windows.Forms.Label lblDetailsTitle;
        private System.Windows.Forms.Label lblStudentKey;
        private System.Windows.Forms.Label lblStudentVal;
        private System.Windows.Forms.Label lblProgramKey;
        private System.Windows.Forms.Label lblProgramVal;
        private System.Windows.Forms.Label lblPurposeKey;
        private System.Windows.Forms.Label lblPurposeVal;
        private System.Windows.Forms.Label lblDocumentKey;
        private System.Windows.Forms.Label lblDocumentVal;
        private System.Windows.Forms.Label lblDeliveryKey;
        private System.Windows.Forms.Label lblDeliveryVal;
        private System.Windows.Forms.Panel pnlPayment;
        private System.Windows.Forms.Label lblPayTitle;
        private System.Windows.Forms.Label lblPaid;
        private System.Windows.Forms.Label lblDocFeeKey;
        private System.Windows.Forms.Label lblDocFee;
        private System.Windows.Forms.Label lblRushFeeKey;
        private System.Windows.Forms.Label lblRushFee;
        private System.Windows.Forms.Label lblTotalKey;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblMethodRef;
        private System.Windows.Forms.LinkLabel lnkViewReceipt;
        private System.Windows.Forms.Panel pnlHistory;
        private System.Windows.Forms.Label lblHistoryTitle;
        private System.Windows.Forms.Label lblHistorySub;
        private System.Windows.Forms.DataGridView dgvStatusHistory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHWho;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHRemarks;
        private System.Windows.Forms.Panel pnlMove;
        private System.Windows.Forms.Label lblMoveTitle;
        private System.Windows.Forms.Label lblNextKey;
        private System.Windows.Forms.ComboBox cboNextStatus;
        private System.Windows.Forms.Label lblRemarksKey;
        private System.Windows.Forms.ComboBox cboRejectReason;
        private System.Windows.Forms.TextBox txtOtherReason;
        private System.Windows.Forms.Button btnUpdateStatus;
        private System.Windows.Forms.Label lblPopupNote;
        private System.Windows.Forms.Button btnReject;
    }
}