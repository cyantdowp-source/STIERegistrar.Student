using STIERegistrar.Helpers;
using STIERegistrar.Models;
using STIERegistrar.Services;

namespace STIERegistrar.Forms
{
    /// <summary>
    /// Track a request page: search by tracking number, see all your requests,
    /// and see the full details and progress of the one you pick.
    /// </summary>
    public partial class TrackRequestControl : UserControl
    {
        private const string AllStatuses = "All statuses";

        private readonly StudentMainForm _main;
        private readonly string _initialTracking;   // set when we arrive from the dashboard
        private readonly RequestService _requests = new RequestService();
        private List<Request> _all = new List<Request>();
        private bool _filling;                      // true while the grid is being rebuilt

        public TrackRequestControl(StudentMainForm main, string trackingNumber = null)
        {
            _main = main;
            _initialTracking = trackingNumber;
            InitializeComponent();
            ResponsiveHelper.Apply(this);   // page resizes with the window

            // ResponsiveHelper keeps children on the left, but the stepper must grow with the panel.
            stepper.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            UiHelper.StyleButton(btnSearch, false);
            btnSearch.BackColor = UiHelper.Yellow;
            btnSearch.ForeColor = UiHelper.TextDark;
            UiHelper.StyleGrid(dgvRequests);

            _filling = true;
            cboFilter.Items.Add(AllStatuses);
            cboFilter.Items.AddRange(RequestStatus.All);
            cboFilter.SelectedIndex = 0;
            _filling = false;

            pnlDetail.Visible = false;
        }

        private async void TrackRequestControl_Load(object sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        // ---------- Load data ----------
        private async Task LoadDataAsync()
        {
            try
            {
                if (Session.CurrentStudent == null)
                {
                    UiHelper.ShowError("No student record is linked to this account. Ask the admin.");
                    return;
                }

                _all = await _requests.GetByStudentAsync(Session.CurrentStudent.Id);
                FillGrid();

                // Came from the dashboard with a tracking number: open that request.
                if (!string.IsNullOrWhiteSpace(_initialTracking))
                {
                    txtSearch.Text = _initialTracking.Trim().ToUpper();
                    if (!SelectByTracking(_initialTracking))
                        UiHelper.ShowError("No request with that tracking number was found on your account.");
                }
            }
            catch (Exception ex)
            {
                UiHelper.ShowError("Could not load your requests.\n" + ex.Message);
            }
        }

        /// <summary>Rebuilds the grid from _all, using the status filter.</summary>
        private void FillGrid()
        {
            string filter = cboFilter.SelectedItem as string;
            bool all = string.IsNullOrEmpty(filter) || filter == AllStatuses;

            _filling = true;
            dgvRequests.Rows.Clear();
            foreach (Request r in _all.Where(x => all || x.Status == filter))
            {
                int row = dgvRequests.Rows.Add(
                    r.TrackingNumber,
                    r.DocumentName,
                    r.Copies,
                    r.CreatedAt.ToLocalTime().ToString("dd MMM yyyy"),
                    r.Status,
                    "₱" + r.TotalAmount.ToString("N2"));
                dgvRequests.Rows[row].Tag = r;
                ColorStatusCell(dgvRequests.Rows[row].Cells["colStatus"], r.Status);
            }
            _filling = false;

            bool any = dgvRequests.Rows.Count > 0;
            dgvRequests.Visible = any;
            lblEmpty.Visible = !any;
            lblEmpty.Text = _all.Count == 0
                ? "You have no requests yet. Use New request to start one."
                : "No requests match this filter.";

            if (any)
            {
                dgvRequests.ClearSelection();
                dgvRequests.Rows[0].Selected = true;
                ShowDetail(dgvRequests.Rows[0].Tag as Request);
            }
            else
            {
                ShowDetail(null);
            }
        }

        private void ColorStatusCell(DataGridViewCell cell, string status)
        {
            if (status == RequestStatus.ReadyForPickup)
                cell.Style.BackColor = UiHelper.YellowSoft;
            else if (status == RequestStatus.Rejected)
                cell.Style.ForeColor = Color.Firebrick;
        }

        /// <summary>Selects the grid row with this tracking number. Returns false if it is not there.</summary>
        private bool SelectByTracking(string trackingNumber)
        {
            string tracking = (trackingNumber ?? "").Trim().ToUpper();
            if (!_all.Any(r => r.TrackingNumber == tracking)) return false;

            if (!TrySelectRow(tracking))
            {
                // The status filter is hiding it, so show everything and try again.
                _filling = true;
                cboFilter.SelectedIndex = 0;
                _filling = false;
                FillGrid();
                return TrySelectRow(tracking);
            }
            return true;
        }

        private bool TrySelectRow(string tracking)
        {
            foreach (DataGridViewRow row in dgvRequests.Rows)
            {
                var r = row.Tag as Request;
                if (r != null && r.TrackingNumber == tracking)
                {
                    dgvRequests.ClearSelection();
                    row.Selected = true;
                    dgvRequests.FirstDisplayedScrollingRowIndex = row.Index;
                    ShowDetail(r);
                    return true;
                }
            }
            return false;
        }

        // ---------- Details panel ----------
        private void ShowDetail(Request r)
        {
            if (r == null)
            {
                pnlDetail.Visible = false;
                return;
            }

            pnlDetail.Visible = true;
            lblDetTracking.Text = r.TrackingNumber;
            lblDetRush.Visible = r.IsRush;
            lblDetRush.Left = lblDetTracking.Right + 12;
            lblDetDocument.Text = r.DocumentName;
            stepper.SetStatus(r.Status);

            lblDetCopies.Text = r.Copies.ToString();
            lblDetDate.Text = r.CreatedAt.ToLocalTime().ToString("dd MMM yyyy");
            lblDetDelivery.Text = string.IsNullOrWhiteSpace(r.Delivery) ? "Pick-up at Registrar's Office" : r.Delivery;
            lblDetEst.Text = EstimateText(r);
            lblDetTotal.Text = "₱" + r.TotalAmount.ToString("N2");
            lblDetPurpose.Text = r.Purpose;
        }

        private static string EstimateText(Request r)
        {
            if (r.Status == RequestStatus.Released) return "Released";
            if (r.Status == RequestStatus.Rejected) return "—";
            if (r.Status == RequestStatus.ReadyForPickup) return "Ready now";
            return StudentDashboardControl.EstimatedReady(r);
        }

        // ---------- Events ----------
        private void dgvRequests_SelectionChanged(object sender, EventArgs e)
        {
            if (_filling || dgvRequests.SelectedRows.Count == 0) return;
            ShowDetail(dgvRequests.SelectedRows[0].Tag as Request);
        }

        private void cboFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_filling) return;
            FillGrid();
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnSearch_Click(sender, EventArgs.Empty);
            }
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            string error = Validator.Required(txtSearch.Text, "Tracking number");
            if (error != null) { UiHelper.ShowError(error); return; }

            if (!TrackingNumberHelper.IsValidFormat(txtSearch.Text))
            {
                UiHelper.ShowError("Tracking number looks like OSDR-2026-01842.");
                return;
            }

            if (Session.CurrentStudent == null)
            {
                UiHelper.ShowError("No student record is linked to this account. Ask the admin.");
                return;
            }

            btnSearch.Enabled = false;   // stop double clicks
            try
            {
                // Only this student's requests are searched.
                Request found = await _requests.GetByTrackingNumberAsync(
                    Session.CurrentStudent.Id, txtSearch.Text);
                if (found == null)
                {
                    UiHelper.ShowError("No request with that tracking number was found on your account.");
                    return;
                }

                // Reload if the list on screen does not have it yet.
                if (!_all.Any(r => r.Id == found.Id))
                    _all = await _requests.GetByStudentAsync(Session.CurrentStudent.Id);

                txtSearch.Text = found.TrackingNumber;
                SelectByTracking(found.TrackingNumber);
            }
            catch (Exception ex)
            {
                UiHelper.ShowError("Could not look up that request.\n" + ex.Message);
            }
            finally
            {
                btnSearch.Enabled = true;
            }
        }
    }
}
