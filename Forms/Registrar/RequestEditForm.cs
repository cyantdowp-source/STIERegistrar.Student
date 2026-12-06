using STIERegistrar.Helpers;
using STIERegistrar.Models;
using STIERegistrar.Services;

namespace STIERegistrar.Forms
{
    public partial class RequestEditForm : Form
    {
        private readonly RequestService _requests = new RequestService();
        private readonly StudentService _students = new StudentService();
        private readonly DocumentService _documents = new DocumentService();

        private bool _loading = true;

        public RequestEditForm()
        {
            InitializeComponent();

            UiHelper.StyleButton(btnSave, true);
            UiHelper.StyleButton(btnCancel, false);
            lblTitle.Text = "Add request";
        }

        private async void RequestEditForm_Load(object sender, EventArgs e)
        {
            try
            {
                cboStudent.DataSource = await _students.GetAllAsync();
                cboDocumentType.DataSource = await _documents.GetAllAsync(true);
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
                string error = await _requests.AddByRegistrarAsync(student, doc,
                    (int)nudCopies.Value, txtPurpose.Text, chkRush.Checked);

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