using MongoDB.Bson;
using STIERegistrar.Helpers;
using STIERegistrar.Models;
using STIERegistrar.Services;

namespace STIERegistrar.Forms
{
    /// <summary>
    /// One request in full: details, payment, status history,
    /// and the buttons to move it forward or reject it.
    /// </summary>
    public partial class RequestDetailForm : Form
    {
        private readonly RequestService _requests = new RequestService();
        private readonly PaymentService _payments = new PaymentService();
        private readonly StudentService _students = new StudentService();
        private readonly StatusHistoryService _history = new StatusHistoryService();

        private readonly ObjectId _requestId;
        private Request _request;
        private Payment _payment;
        private readonly ToolTip _tip = new ToolTip();

        private const string ReasonPrompt = "Select a reason...";

        private static readonly string[] RejectReasons =
        {
            "Incomplete or unclear request details",
            "Payment not received or not valid",
            "Required documents were not submitted",
            "Unsettled account or clearance",
            "Requested document is not available",
            "Duplicate of an existing request",
            "Does not match student records"
        };

        private const string OtherReason = "Other reason";
        private const int OtherShift = 34;
        private bool _otherShown;

        public RequestDetailForm(ObjectId requestId)
        {
            _requestId = requestId;
            InitializeComponent();

            UiHelper.StyleButton(btnDelete, false);
            btnDelete.BackColor = Color.White;
            btnDelete.ForeColor = UiHelper.TextMuted;
            UiHelper.StyleButton(btnUpdateStatus, true);
            btnReject.FlatStyle = FlatStyle.Flat;
            btnReject.FlatAppearance.BorderSize = 0;
            btnReject.ForeColor = UiHelper.Blue;
            btnReject.Cursor = Cursors.Hand;
            UiHelper.StyleGrid(dgvStatusHistory);

            cboRejectReason.Items.Add(ReasonPrompt);
            cboRejectReason.Items.AddRange(RejectReasons);
            cboRejectReason.Items.Add(OtherReason);
            cboRejectReason.SelectedIndex = 0;
        }

        private async void RequestDetailForm_Load(object sender, EventArgs e)
        {
            await LoadAsync();
        }

        // ---------- Load everything ----------
        private async Task LoadAsync()
        {
            try
            {
                _request = await _requests.GetByIdAsync(_requestId);
                if (_request == null)
                {
                    UiHelper.ShowError("This request no longer exists.");
                    Close();
                    return;
                }

                _payment = await _payments.GetByRequestAsync(_requestId);
                var student = await _students.GetByIdAsync(_request.StudentId);

                // Header
                lblBreadcrumb.Text = "REQUESTS / " + _request.TrackingNumber;
                lblTitle.Text = _request.DocumentName;
                lblRushBadge.Left = lblTitle.Right + 14;
                lblRushBadge.Text = "RUSH · +₱" + _request.RushFee.ToString("N0");
                lblRushBadge.Visible = _request.IsRush;
                lblStatusBadge.Text = _request.Status;
                lblStatusBadge.Left = lblRushBadge.Visible ? lblRushBadge.Right + 8 : lblTitle.Right + 14;
                lblRequestedBy.Text = "Requested by " + _request.StudentName + " · "
                    + _request.CreatedAt.ToLocalTime().ToString("dd MMM yyyy, h:mm tt");

                // Details
                lblStudentVal.Text = _request.StudentName + (student != null ? " · " + student.StudentNumber : "");
                lblProgramVal.Text = student != null ? student.Program + " · Year " + student.YearLevel : "-";
                lblPurposeVal.Text = _request.Purpose;
                string documents = _request.ItemsText + " · " + _request.Copies + (_request.Copies == 1 ? " copy" : " copies");
                lblDocumentVal.AutoEllipsis = true;
                lblDocumentVal.Text = documents;
                _tip.SetToolTip(lblDocumentVal, documents);
                lblDeliveryVal.Text = _request.Delivery;

                // Payment
                lblDocFee.Text = "₱" + (_request.TotalAmount - _request.RushFee).ToString("N2");
                lblRushFee.Text = "₱" + _request.RushFee.ToString("N2");
                lblTotal.Text = "₱" + _request.TotalAmount.ToString("N2");
                ShowPayment();

                await LoadHistoryAsync();
                SetupButtons();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError("Could not load the request.\n" + ex.Message);
            }
        }

        private void ShowPayment()
        {
            if (_payment == null)
            {
                lblPaid.Text = "NO PAYMENT";
                lblMethodRef.Text = "";
                lnkViewReceipt.Visible = false;
                return;
            }

            lblPaid.Text = _payment.PaymentStatus == "Verified" ? "PAID" : _payment.PaymentStatus.ToUpper();
            lblPaid.BackColor = _payment.PaymentStatus == "Verified" ? UiHelper.BlueSoft
                              : _payment.PaymentStatus == "Rejected" ? Color.MistyRose
                              : UiHelper.YellowSoft;
            lblMethodRef.Text = _payment.Method + " · " + _payment.ReferenceNumber;
            lnkViewReceipt.Visible = !string.IsNullOrEmpty(_payment.ReceiptFileName);
        }

        private async Task LoadHistoryAsync()
        {
            var rows = await _history.GetForRequestAsync(_requestId);   // newest first
            dgvStatusHistory.Rows.Clear();
            foreach (StatusHistory h in rows)
            {
                dgvStatusHistory.Rows.Add(
                    h.Status,
                    h.ChangedByName + " · " + h.ChangedByRole,
                    h.ChangedAt.ToLocalTime().ToString("dd MMM yyyy · h:mm tt"),
                    h.Remarks);
            }
            dgvStatusHistory.ClearSelection();
        }

        /// <summary>Shows the next allowed status, and turns buttons off if the request is closed.</summary>
        private void SetupButtons()
        {
            cboNextStatus.Items.Clear();
            string next = RequestStatus.GetNext(_request.Status);
            bool closed = _request.Status == RequestStatus.Released || _request.Status == RequestStatus.Rejected;

            if (next != null && !closed)
            {
                cboNextStatus.Items.Add(next);
                cboNextStatus.SelectedIndex = 0;
            }

            cboNextStatus.Enabled = !closed;
            btnUpdateStatus.Enabled = !closed;
            btnReject.Enabled = !closed;
            cboRejectReason.Enabled = !closed;
            txtOtherReason.Enabled = !closed;
        }

        // ---------- Move forward ----------
        private async void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            if (cboNextStatus.SelectedItem == null) return;
            string newStatus = cboNextStatus.SelectedItem.ToString();

            // Approve = the registrar confirms the payment. Make sure they saw the receipt.
            string question = "Change status to \"" + newStatus + "\"?";
            if (newStatus == RequestStatus.Approved)
                question += "\n\nThis also marks the payment as verified.";
            if (!UiHelper.Confirm(question)) return;

            await ChangeStatusAsync(newStatus, string.Empty);
        }

        private void cboRejectReason_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool other = cboRejectReason.SelectedItem != null
                         && cboRejectReason.SelectedItem.ToString() == OtherReason;

            if (other == _otherShown) return;
            _otherShown = other;

            int shift = other ? OtherShift : -OtherShift;
            btnUpdateStatus.Top += shift;
            lblPopupNote.Top += shift;
            btnReject.Top += shift;
            txtOtherReason.Visible = other;
            if (other) txtOtherReason.Focus();
        }

        private async void btnReject_Click(object sender, EventArgs e)
        {
            if (cboRejectReason.SelectedIndex <= 0)
            {
                UiHelper.ShowError("Please choose a reason for rejecting from the list first.");
                cboRejectReason.Focus();
                cboRejectReason.DroppedDown = true;
                return;
            }

            string reason = cboRejectReason.SelectedItem.ToString();
            if (reason == OtherReason)
            {
                string typed = txtOtherReason.Text.Trim();
                if (typed.Length == 0)
                {
                    UiHelper.ShowError("Please type the reason for rejecting.");
                    txtOtherReason.Focus();
                    return;
                }
                reason = "Other: " + typed;
            }

            if (!UiHelper.Confirm("Reject this request?\n\nReason: " + reason)) return;

            await ChangeStatusAsync(RequestStatus.Rejected, reason);
        }

        private async Task ChangeStatusAsync(string newStatus, string remarks)
        {
            try
            {
                string error = await _requests.ChangeStatusAsync(_request, newStatus, remarks);
                if (error != null)
                {
                    UiHelper.ShowError(error);
                    return;
                }

                cboRejectReason.SelectedIndex = 0;
                txtOtherReason.Clear();
                await LoadAsync();

                if (newStatus == RequestStatus.ReadyForPickup)
                    UiHelper.ShowInfo("Status updated. The student will see a pop-up alert.");
            }
            catch (Exception ex)
            {
                UiHelper.ShowError("Could not update the status.\n" + ex.Message);
            }
        }

        // ---------- Receipt, edit, delete ----------
        private void lnkViewReceipt_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (_payment == null) return;
            using (var f = new ReceiptViewerForm(_payment.ReceiptFileName)) f.ShowDialog(this);
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (!UiHelper.Confirm("Delete request " + _request.TrackingNumber + "?\nThis cannot be undone.")) return;
            try
            {
                await _requests.DeleteAsync(_request.Id);
                Close();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError("Could not delete the request.\n" + ex.Message);
            }
        }
    }
}