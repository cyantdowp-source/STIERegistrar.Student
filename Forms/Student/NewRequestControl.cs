using STIERegistrar.Helpers;
using STIERegistrar.Models;
using STIERegistrar.Services;

namespace STIERegistrar.Forms
{
    public partial class NewRequestControl : UserControl
    {
        private readonly StudentMainForm _main;
        private readonly DocumentService _documents = new DocumentService();
        private readonly RequestService _requests = new RequestService();

        private bool _busy = true;

        public NewRequestControl(StudentMainForm main)
        {
            _main = main;
            InitializeComponent();
            ResponsiveHelper.Apply(this);

            UiHelper.StyleButton(btnSubmit, true);
            UiHelper.StyleButton(btnCancel, false);

            UiHelper.StyleGrid(dgvDocuments);
            dgvDocuments.ReadOnly = false;
            dgvDocuments.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvDocuments.AllowUserToResizeColumns = false;
            dgvDocuments.RowTemplate.Height = 32;
            colDocName.ReadOnly = true;
            colFee.ReadOnly = true;
            colSubtotal.ReadOnly = true;
            colCopies.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colCopies.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        private async void NewRequestControl_Load(object sender, EventArgs e)
        {
            chkRush.Text = "Rush processing (about 2 business days)";

            Student student = Session.CurrentStudent;
            if (student == null)
            {
                UiHelper.ShowError("No student record is linked to this account. Ask the admin.");
                btnSubmit.Enabled = false;
                return;
            }

            lblSumStudent.Text = "Requesting as" + Environment.NewLine
                                 + student.FullName + " · " + student.StudentNumber;

            await LoadDocumentsAsync();
            _busy = false;
            UpdateSummary();
        }

        private async Task LoadDocumentsAsync()
        {
            try
            {
                List<Document> docs = await _documents.GetActiveAsync();
                if (docs.Count == 0)
                {
                    UiHelper.ShowError("No documents are available to request yet. Ask the registrar.");
                    btnSubmit.Enabled = false;
                    return;
                }

                dgvDocuments.Rows.Clear();
                foreach (Document d in docs)
                {
                    int i = dgvDocuments.Rows.Add(false, d.Name, "₱" + d.BaseFee.ToString("N2"), 1, "-");
                    dgvDocuments.Rows[i].Tag = d;
                    dgvDocuments.Rows[i].Cells[colDocName.Index].ToolTipText = d.Description;
                }
                dgvDocuments.ClearSelection();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError("Could not load the document list.\n" + ex.Message);
                btnSubmit.Enabled = false;
            }
        }

        private static bool IsPicked(DataGridViewRow row)
        {
            object value = row.Cells["colPick"].Value;
            return value is bool picked && picked;
        }

        private static int ReadCopies(DataGridViewRow row)
        {
            int copies;
            if (!int.TryParse(Convert.ToString(row.Cells["colCopies"].Value), out copies)) copies = 1;
            return Math.Max(1, Math.Min(RequestService.MaxCopies, copies));
        }

        private List<(Document Document, int Copies)> SelectedLines()
        {
            var lines = new List<(Document Document, int Copies)>();
            foreach (DataGridViewRow row in dgvDocuments.Rows)
            {
                var doc = row.Tag as Document;
                if (doc != null && IsPicked(row)) lines.Add((doc, ReadCopies(row)));
            }
            return lines;
        }

        private void dgvDocuments_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvDocuments.IsCurrentCellDirty && dgvDocuments.CurrentCell is DataGridViewCheckBoxCell)
                dgvDocuments.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void dgvDocuments_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (_busy || e.RowIndex < 0) return;

            if (e.ColumnIndex == colCopies.Index)
            {
                DataGridViewRow row = dgvDocuments.Rows[e.RowIndex];
                _busy = true;
                row.Cells[colCopies.Index].Value = ReadCopies(row);
                row.Cells[colPick.Index].Value = true;
                _busy = false;
            }

            UpdateSummary();
        }

        private void dgvDocuments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (e.ColumnIndex == colPick.Index || e.ColumnIndex == colCopies.Index) return;

            DataGridViewCell cell = dgvDocuments.Rows[e.RowIndex].Cells[colPick.Index];
            cell.Value = !(cell.Value is bool picked && picked);
        }

        private void OptionsChanged(object sender, EventArgs e)
        {
            if (!_busy) UpdateSummary();
        }

        private void UpdateSummary()
        {
            _busy = true;
            foreach (DataGridViewRow row in dgvDocuments.Rows)
            {
                var doc = row.Tag as Document;
                if (doc == null) continue;
                row.Cells[colSubtotal.Index].Value = IsPicked(row)
                    ? "₱" + (doc.BaseFee * ReadCopies(row)).ToString("N2")
                    : "-";
            }
            _busy = false;

            List<(Document Document, int Copies)> lines = SelectedLines();
            bool rush = chkRush.Checked;

            decimal subtotal = lines.Sum(l => l.Document.BaseFee * l.Copies);
            int copies = lines.Sum(l => l.Copies);
            decimal rushAmount = lines.Count > 0 ? lines.Max(l => l.Document.RushFee) : 0m;
            decimal rushFee = rush ? rushAmount : 0m;

            lblSumItems.Text = lines.Count == 0
                ? "No document selected yet."
                : string.Join(Environment.NewLine, lines.Select(l => l.Copies + " × " + l.Document.Name));
            lblSumFee.Text = "₱" + subtotal.ToString("N2");
            lblSumCopies.Text = copies.ToString();
            lblSumRush.Text = "₱" + rushFee.ToString("N2");
            lblSumTotal.Text = "₱" + (subtotal + rushFee).ToString("N2");

            lblRushHint.Text = lines.Count == 0
                ? "Standard processing takes about 5 business days. Rush adds one flat fee to the whole request."
                : "Standard processing takes about 5 business days. Rush adds one flat ₱"
                  + rushAmount.ToString("N2") + " to the whole request.";

            if (lines.Count == 0)
            {
                lblSumEst.Text = "";
            }
            else
            {
                var preview = new Request { IsRush = rush, CreatedAt = DateTime.UtcNow };
                lblSumEst.Text = "Estimated ready: " + StudentDashboardControl.EstimatedReady(preview);
            }
        }

        private async void btnSubmit_Click(object sender, EventArgs e)
        {
            dgvDocuments.EndEdit();

            List<(Document Document, int Copies)> lines = SelectedLines();
            if (lines.Count == 0)
            {
                UiHelper.ShowError("Please tick at least one document.");
                return;
            }

            string error = Validator.Required(txtPurpose.Text, "Purpose");
            if (error != null)
            {
                UiHelper.ShowError(error);
                txtPurpose.Focus();
                return;
            }

            bool rush = chkRush.Checked;
            decimal total = lines.Sum(l => l.Document.BaseFee * l.Copies)
                          + (rush ? lines.Max(l => l.Document.RushFee) : 0m);

            string what = lines.Count == 1 ? "1 document" : lines.Count + " documents";
            if (!UiHelper.Confirm("Submit a request for " + what + "?\nTotal: ₱" + total.ToString("N2")))
                return;

            btnSubmit.Enabled = false;
            btnCancel.Enabled = false;
            try
            {
                Request created = await _requests.CreateAsync(
                    Session.CurrentStudent, lines, txtPurpose.Text, rush);

                UiHelper.ShowInfo("Request submitted.\nYour tracking number is " + created.TrackingNumber + ".");
                _main.ShowTrack(created.TrackingNumber);
            }
            catch (Exception ex)
            {
                UiHelper.ShowError("Could not submit your request.\n" + ex.Message);
                btnSubmit.Enabled = true;
                btnCancel.Enabled = true;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            _main.ShowDashboard();
        }
    }
}