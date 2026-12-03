using STIERegistrar.Helpers;
using STIERegistrar.Models;
using STIERegistrar.Services;

namespace STIERegistrar.Forms
{
    /// <summary>
    /// Used for both Add and Edit. Pass null to add a new request,
    /// or an existing Request to edit it.
    /// </summary>
    public partial class RequestEditForm : Form
    {
        private readonly RequestService _requests = new RequestService();
        private readonly StudentService _students = new StudentService();
        private readonly DocumentService _documents = new DocumentService();

        private readonly Request _existing;   // null = add mode
        private bool _loading = true;         // stops events while we fill the boxes

        public RequestEditForm(Request existing)
        {
            _existing = existing;
            InitializeComponent();

            UiHelper.StyleButton(btnSave, true);
            UiHelper.StyleButton(btnCancel, false);
            lblTitle.Text = existing == null ? "Add request" : "Edit request " + existing.TrackingNumber;
        }

        private async void RequestEditForm_Load(object sender, EventArgs e)
        {
            try
            {
                var students = await _students.GetAllAsync();
                cboStudent.DataSource = students;

                // The registrar can see all documents (also the hidden ones) when editing old requests.
                var docs = await _documents.GetAllAsync(_existing == null);
                cboDocumentType.DataSource = docs;

                if (_existing != null)
                {
                    // Edit mode: the student cannot change.
                    cboStudent.SelectedItem = students.FirstOrDefault(s => s.Id == _existing.StudentId);
                    cboStudent.Enabled = false;
                    cboDocumentType.SelectedItem = docs.FirstOrDefault(d => d.Id == _existing.DocumentId);
                    nudCopies.Value = _existing.Copies;
                    txtPurpose.Text = _existing.Purpose;
                    chkRush.Checked = _existing.IsRush;
                }
            }
            catch (Exception ex)
            {
                UiHelper.ShowError("Could not load the form.\n" + ex.Message);
            }

            _loading = false;
            UpdateTotal();
        }

        private void InputChanged(object sender, EventArgs e)
        {
            if (!_loading) UpdateTotal();
        }

        private void UpdateTotal()
        {
            var doc = cboDocumentType.SelectedItem as Document;
            if (doc == null) { lblTotal.Text = "₱0.00"; return; }

            decimal total = Request.ComputeTotal(doc.BaseFee, (int)nudCopies.Value, chkRush.Checked, doc.RushFee);
            lblTotal.Text = "₱" + total.ToString("N2");
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            var student = cboStudent.SelectedItem as Student;
            var doc = cboDocumentType.SelectedItem as Document;

            btnSave.Enabled = false;
            try
            {
                string error;
                if (_existing == null)
                {
                    error = await _requests.AddByRegistrarAsync(student, doc,
                        (int)nudCopies.Value, txtPurpose.Text, chkRush.Checked);
                }
                else
                {
                    error = await _requests.UpdateDetailsAsync(_existing, doc,
                        (int)nudCopies.Value, txtPurpose.Text, chkRush.Checked);
                }

                if (error != null)
                {
                    UiHelper.ShowError(error);
                    return;
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError("Could not save the request.\n" + ex.Message);
            }
            finally
            {
                btnSave.Enabled = true;
            }
        }
    }
}
