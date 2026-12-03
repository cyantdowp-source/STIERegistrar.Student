using STIERegistrar.Helpers;
using STIERegistrar.Models;
using STIERegistrar.Services;

namespace STIERegistrar.Forms
{
    /// <summary>
    /// Registrar request queue: filters (status, date, student/tracking, document),
    /// rush requests first, paging, and View / Edit / Delete.
    /// </summary>
    public partial class RequestsControl : UserControl
    {
        private const int PageSize = 10;

        private readonly RequestService _requests = new RequestService();
        private readonly DocumentService _documents = new DocumentService();

        private List<Request> _all = new List<Request>();   // after filtering
        private int _page = 1;

        private const string AllStatuses = "All statuses";
        private const string AllDocuments = "All documents";

        public RequestsControl()
        {
            InitializeComponent();
            ResponsiveHelper.Apply(this);   // page resizes with the window

            UiHelper.StyleButton(btnAddRequest, true);
            UiHelper.StyleButton(btnApplyFilters, true);
            UiHelper.StyleButton(btnPrevious, false);
            UiHelper.StyleButton(btnNext, false);
            UiHelper.StyleGrid(dgvRequests);

            // Date range: start of the month up to today.
            dtpFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpTo.Value = DateTime.Today;
        }

        private async void RequestsControl_Load(object sender, EventArgs e)
        {
            // Fill the filter drop-downs
            cboStatus.Items.Add(AllStatuses);
            cboStatus.Items.AddRange(RequestStatus.All);
            cboStatus.SelectedIndex = 0;

            try
            {
                cboDocumentType.Items.Add(AllDocuments);
                foreach (Document d in await _documents.GetAllAsync())
                    cboDocumentType.Items.Add(d.Name);
                cboDocumentType.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                UiHelper.ShowError("Could not load documents.\n" + ex.Message);
            }

            await LoadAsync();
        }

        // ---------- Filters ----------
        private RequestFilter BuildFilter()
        {
            return new RequestFilter
            {
                Status = cboStatus.Text == AllStatuses ? null : cboStatus.Text,
                From = dtpFrom.Value.Date,
                To = dtpTo.Value.Date,
                StudentOrTracking = txtSearch.Text,
                DocumentName = cboDocumentType.Text == AllDocuments ? null : cboDocumentType.Text
            };
        }

        private async void btnApplyFilters_Click(object sender, EventArgs e)
        {
            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                UiHelper.ShowError("The 'from' date must be before the 'to' date.");
                return;
            }
            _page = 1;
            await LoadAsync();
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnApplyFilters_Click(sender, EventArgs.Empty);
            }
        }

        // ---------- Load ----------
        public async Task LoadAsync()
        {
            try
            {
                // Rush requests come first (the service sorts them).
                _all = await _requests.GetFilteredAsync(BuildFilter());

                lblPendingCount.Text = (await _requests.CountByStatusAsync(RequestStatus.Pending)).ToString();
                lblProcessingCount.Text = (await _requests.CountByStatusAsync(RequestStatus.Processing)).ToString();
                lblReadyCount.Text = (await _requests.CountByStatusAsync(RequestStatus.ReadyForPickup)).ToString();
                lblRushCount.Text = (await _requests.CountRushAsync()).ToString();

                ShowPage();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError("Could not load requests.\n" + ex.Message);
            }
        }

        private int TotalPages()
        {
            return Math.Max(1, (int)Math.Ceiling(_all.Count / (double)PageSize));
        }

        /// <summary>Shows only the rows of the current page.</summary>
        private void ShowPage()
        {
            if (_page > TotalPages()) _page = TotalPages();

            var rows = _all.Skip((_page - 1) * PageSize).Take(PageSize).ToList();

            dgvRequests.Rows.Clear();
            foreach (Request r in rows)
            {
                int i = dgvRequests.Rows.Add(
                    r.TrackingNumber,
                    r.StudentName,
                    r.DocumentName,
                    r.CreatedAt.ToLocalTime().ToString("dd MMM yyyy"),
                    r.IsRush ? "Rush +₱" + r.RushFee.ToString("N0") : "Standard",
                    r.Status);
                dgvRequests.Rows[i].Tag = r;

                if (r.IsRush) dgvRequests.Rows[i].Cells["colPriority"].Style.ForeColor = UiHelper.Blue;
                if (r.Status == RequestStatus.ReadyForPickup)
                    dgvRequests.Rows[i].Cells["colStatus"].Style.BackColor = UiHelper.YellowSoft;
            }
            dgvRequests.ClearSelection();

            int from = _all.Count == 0 ? 0 : (_page - 1) * PageSize + 1;
            int to = (_page - 1) * PageSize + rows.Count;
            lblPageInfo.Text = "Showing " + from + "–" + to + " of " + _all.Count
                + " requests · Page " + _page + " of " + TotalPages();

            btnPrevious.Enabled = _page > 1;
            btnNext.Enabled = _page < TotalPages();
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (_page > 1) { _page--; ShowPage(); }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (_page < TotalPages()) { _page++; ShowPage(); }
        }

        // ---------- Row buttons ----------
        private async void dgvRequests_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var request = dgvRequests.Rows[e.RowIndex].Tag as Request;
            if (request == null) return;

            string column = dgvRequests.Columns[e.ColumnIndex].Name;

            if (column == "colView")
            {
                using (var f = new RequestDetailForm(request.Id)) f.ShowDialog(this);
                await LoadAsync();
            }
            else if (column == "colEdit")
            {
                using (var f = new RequestEditForm(request)) f.ShowDialog(this);
                await LoadAsync();
            }
            else if (column == "colDelete")
            {
                if (!UiHelper.Confirm("Delete request " + request.TrackingNumber + "?\nThis cannot be undone.")) return;
                try
                {
                    await _requests.DeleteAsync(request.Id);
                    await LoadAsync();
                }
                catch (Exception ex)
                {
                    UiHelper.ShowError("Could not delete the request.\n" + ex.Message);
                }
            }
        }

        private async void btnAddRequest_Click(object sender, EventArgs e)
        {
            using (var f = new RequestEditForm(null)) f.ShowDialog(this);
            await LoadAsync();
        }
    }
}
