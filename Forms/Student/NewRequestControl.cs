using STIERegistrar.Helpers;
using STIERegistrar.Models;
using STIERegistrar.Services;

namespace STIERegistrar.Forms
{
    /// <summary>
    /// New request page: pick a document, copies, purpose and rush,
    /// see the total, and submit. After submitting we open the Track page.
    /// </summary>
    public partial class NewRequestControl : UserControl
    {
        private readonly StudentMainForm _main;
        private readonly DocumentService _documents = new DocumentService();
        private readonly RequestService _requests = new RequestService();

        public NewRequestControl(StudentMainForm main)
        {
            _main = main;
            InitializeComponent();
            ResponsiveHelper.Apply(this);   // page resizes with the window

            UiHelper.StyleButton(btnSubmit, true);
            UiHelper.StyleButton(btnCancel, false);
        }

        private async void NewRequestControl_Load(object sender, EventArgs e)
        {
            chkRush.Text = "Rush processing (about 2 business days)";
            lblRushHint.Text = "Standard processing takes about 5 business days. Rush adds ₱"
                               + RequestService.RushFee.ToString("N2") + ".";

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

                cboDocument.DisplayMember = "Name";
                cboDocument.DataSource = docs;
            }
            catch (Exception ex)
            {
                UiHelper.ShowError("Could not load the document list.\n" + ex.Message);
                btnSubmit.Enabled = false;
            }
        }

        // ---------- Summary ----------
        /// <summary>Called whenever the document, copies or rush choice changes.</summary>
        private void OptionsChanged(object sender, EventArgs e)
        {
            UpdateSummary();
        }

        private void UpdateSummary()
        {
            Document doc = cboDocument.SelectedItem as Document;
            int copies = (int)nudCopies.Value;
            bool rush = chkRush.Checked;

            lblSumCopies.Text = copies.ToString();

            if (doc == null)
            {
                lblDocInfo.Text = "";
                lblSumDoc.Text = "-";
                lblSumFee.Text = "₱0.00";
                lblSumRush.Text = "₱0.00";
                lblSumTotal.Text = "₱0.00";
                lblSumEst.Text = "";
                return;
            }

            decimal rushFee = rush ? RequestService.RushFee : 0m;
            decimal total = Request.ComputeTotal(doc.Fee, copies, rush, rushFee);

            lblDocInfo.Text = doc.Description;
            lblSumDoc.Text = doc.Name;
            lblSumFee.Text = "₱" + doc.Fee.ToString("N2");
            lblSumRush.Text = "₱" + rushFee.ToString("N2");
            lblSumTotal.Text = "₱" + total.ToString("N2");

            var preview = new Request { IsRush = rush, CreatedAt = DateTime.UtcNow };
            lblSumEst.Text = "Estimated ready: " + StudentDashboardControl.EstimatedReady(preview);
        }

        // ---------- Submit / cancel ----------
        private async void btnSubmit_Click(object sender, EventArgs e)
        {
            Document doc = cboDocument.SelectedItem as Document;
            if (doc == null)
            {
                UiHelper.ShowError("Please choose a document.");
                return;
            }

            string error = Validator.Required(txtPurpose.Text, "Purpose");
            if (error != null)
            {
                UiHelper.ShowError(error);
                txtPurpose.Focus();
                return;
            }

            int copies = (int)nudCopies.Value;
            bool rush = chkRush.Checked;
            decimal total = Request.ComputeTotal(doc.Fee, copies, rush, rush ? RequestService.RushFee : 0m);

            if (!UiHelper.Confirm("Submit a request for " + copies + " x " + doc.Name
                                  + "?\nTotal: ₱" + total.ToString("N2")))
                return;

            btnSubmit.Enabled = false;   // stop double clicks
            btnCancel.Enabled = false;
            try
            {
                Request created = await _requests.CreateAsync(
                    Session.CurrentStudent, doc, copies, txtPurpose.Text, rush);

                UiHelper.ShowInfo("Request submitted.\nYour tracking number is " + created.TrackingNumber + ".");
                _main.ShowTrack(created.TrackingNumber);   // this page is replaced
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
