using STIERegistrar.Helpers;
using STIERegistrar.Models;
using STIERegistrar.Services;
using System.Drawing.Imaging;

namespace STIERegistrar.Forms
{
    /// <summary>
    /// Reports page: totals, chart, status breakdown, and CSV / PDF export.
    /// Exports use the same filters that are shown on screen.
    /// </summary>
    public partial class ReportsControl : UserControl
    {
        private readonly ReportService _reports = new ReportService();
        private readonly RequestService _requests = new RequestService();
        private readonly StudentService _students = new StudentService();
        private readonly DocumentService _documents = new DocumentService();

        private const string AllStatuses = "All statuses";
        private const string AllStudents = "All students";
        private const string AllDocuments = "All document types";

        // Filter that is currently applied (used by the export buttons too).
        private RequestFilter _filter = new RequestFilter();

        // Same order as RequestStatus.All
        private Label[] _statusCounts;
        private ColorBar[] _statusBars;

        public ReportsControl()
        {
            InitializeComponent();
            ResponsiveHelper.Apply(this);   // page resizes with the window

            UiHelper.StyleButton(btnApply, true);
            UiHelper.StyleButton(btnExportPdf, true);
            UiHelper.StyleButton(btnExportCsv, false);
            btnExportCsv.BackColor = Color.White;

            _statusCounts = new[] { lblPendingCount, lblApprovedCount, lblProcessingCount,
                                    lblReadyCount, lblReleasedCount, lblRejectedCount };
            _statusBars = new[] { barPending, barApproved, barProcessing,
                                  barReady, barReleased, barRejected };

            Color[] colors =
            {
                UiHelper.Yellow, UiHelper.Blue, Color.FromArgb(90, 140, 235),
                Color.FromArgb(46, 160, 100), UiHelper.Navy, Color.Firebrick
            };
            for (int i = 0; i < _statusBars.Length; i++) _statusBars[i].BarColor = colors[i];

            dtpFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpTo.Value = DateTime.Today;
        }

        private async void ReportsControl_Load(object sender, EventArgs e)
        {
            cboStatus.Items.Add(AllStatuses);
            cboStatus.Items.AddRange(RequestStatus.All);
            cboStatus.SelectedIndex = 0;

            try
            {
                cboStudent.Items.Add(AllStudents);
                foreach (Student s in await _students.GetAllAsync()) cboStudent.Items.Add(s);
                cboStudent.SelectedIndex = 0;

                cboDocumentType.Items.Add(AllDocuments);
                foreach (Document d in await _documents.GetAllAsync()) cboDocumentType.Items.Add(d.Name);
                cboDocumentType.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                UiHelper.ShowError("Could not load the filters.\n" + ex.Message);
            }

            await ApplyAsync();
        }

        // ---------- Filters ----------
        private RequestFilter BuildFilter()
        {
            var student = cboStudent.SelectedItem as Student;
            return new RequestFilter
            {
                Status = cboStatus.Text == AllStatuses ? null : cboStatus.Text,
                From = dtpFrom.Value.Date,
                To = dtpTo.Value.Date,
                StudentId = student?.Id,
                DocumentName = cboDocumentType.Text == AllDocuments ? null : cboDocumentType.Text
            };
        }

        private async void btnApply_Click(object sender, EventArgs e)
        {
            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                UiHelper.ShowError("The 'from' date must be before the 'to' date.");
                return;
            }
            await ApplyAsync();
        }

        /// <summary>Reads the filters, then refreshes the cards, chart, and breakdown.</summary>
        private async Task ApplyAsync()
        {
            try
            {
                _filter = BuildFilter();

                var summary = await _reports.GetSummaryAsync(_filter);
                var docCounts = await _reports.GetDocumentCountsAsync(_filter);
                var statusCounts = await _reports.GetStatusCountsAsync(_filter);

                // Cards
                lblTotalRequests.Text = summary.TotalRequests.ToString("N0");
                lblTotalFees.Text = "₱" + summary.TotalFeesCollected.ToString("N2");
                lblMostRequested.Text = summary.MostRequestedDocument;
                lblMostSub.Text = summary.TotalRequests == 0 ? "" :
                    summary.MostRequestedCount + " requests · "
                    + (summary.MostRequestedCount * 100.0 / summary.TotalRequests).ToString("0.0") + "% of total";

                string range = _filter.From.Value.ToString("dd MMM") + " – " + _filter.To.Value.ToString("dd MMM yyyy");
                lblChartSub.Text = range + " · " + summary.TotalRequests + " total requests";

                // Chart
                ChartHelper.ShowDocumentCounts(chartRequests, docCounts);

                // Status breakdown
                int max = Math.Max(1, statusCounts.Max(s => s.Count));
                for (int i = 0; i < statusCounts.Count; i++)
                {
                    _statusCounts[i].Text = statusCounts[i].Count.ToString();
                    _statusBars[i].Maximum = max;
                    _statusBars[i].Value = statusCounts[i].Count;
                }
            }
            catch (Exception ex)
            {
                UiHelper.ShowError("Could not build the report.\n" + ex.Message);
            }
        }

        /// <summary>Text that describes the filters, used in the PDF header.</summary>
        private string FilterText()
        {
            return _filter.From.Value.ToString("dd MMM yyyy") + " to " + _filter.To.Value.ToString("dd MMM yyyy")
                + " | Status: " + (_filter.Status ?? "All")
                + " | Student: " + (cboStudent.SelectedItem is Student s ? s.FullName : "All")
                + " | Document: " + (_filter.DocumentName ?? "All");
        }

        // ---------- Export ----------
        private async void btnExportCsv_Click(object sender, EventArgs e)
        {
            dlgSave.Filter = "CSV file (*.csv)|*.csv";
            dlgSave.FileName = "STI-E-Registrar-Report-" + DateTime.Now.ToString("yyyyMMdd") + ".csv";
            if (dlgSave.ShowDialog() != DialogResult.OK) return;

            try
            {
                var list = await _requests.GetFilteredAsync(_filter);
                var summary = await _reports.GetSummaryAsync(_filter);
                ExportHelper.ExportCsv(dlgSave.FileName, list, summary);
                UiHelper.ShowInfo("CSV saved:\n" + dlgSave.FileName);
            }
            catch (IOException)
            {
                // Most common cause: the file is open in Excel.
                UiHelper.ShowError("Cannot write the file. Close it if it is open in another program.");
            }
            catch (Exception ex)
            {
                UiHelper.ShowError("Could not export the CSV.\n" + ex.Message);
            }
        }

        private async void btnExportPdf_Click(object sender, EventArgs e)
        {
            dlgSave.Filter = "PDF file (*.pdf)|*.pdf";
            dlgSave.FileName = "STI-E-Registrar-Report-" + DateTime.Now.ToString("yyyyMMdd") + ".pdf";
            if (dlgSave.ShowDialog() != DialogResult.OK) return;

            try
            {
                var list = await _requests.GetFilteredAsync(_filter);
                var summary = await _reports.GetSummaryAsync(_filter);
                var statusCounts = await _reports.GetStatusCountsAsync(_filter);
                ExportHelper.ExportPdf(dlgSave.FileName, list, summary, statusCounts, FilterText());
                UiHelper.ShowInfo("PDF saved:\n" + dlgSave.FileName);
            }
            catch (IOException)
            {
                UiHelper.ShowError("Cannot write the file. Close it if it is open in another program.");
            }
            catch (Exception ex)
            {
                UiHelper.ShowError("Could not export the PDF.\n" + ex.Message);
            }
        }
    }
}