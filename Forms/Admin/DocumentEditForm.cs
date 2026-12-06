using STIERegistrar.Helpers;
using STIERegistrar.Models;
using STIERegistrar.Services;

namespace STIERegistrar.Forms
{
    /// <summary>Add or edit a document in the catalog. Pass null to add.</summary>
    public partial class DocumentEditForm : Form
    {
        private readonly DocumentService _documents = new DocumentService();
        private readonly Document _existing;

        public DocumentEditForm(Document existing)
        {
            _existing = existing;
            InitializeComponent();

            UiHelper.StyleButton(btnSave, true);
            UiHelper.StyleButton(btnCancel, false);

            if (existing == null)
            {
                lblTitle.Text = "Add document";
            }
            else
            {
                lblTitle.Text = "Edit document";
                txtName.Text = existing.Name;
                nudBaseFee.Value = existing.BaseFee;
                nudRushFee.Value = existing.RushFee;
                chkAvailable.Checked = existing.IsAvailable;
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            var doc = _existing ?? new Document();
            doc.Name = txtName.Text.Trim();
            doc.BaseFee = nudBaseFee.Value;
            doc.RushFee = nudRushFee.Value;
            doc.IsAvailable = chkAvailable.Checked;

            btnSave.Enabled = false;
            try
            {
                string error = _existing == null
                    ? await _documents.AddAsync(doc)
                    : await _documents.UpdateAsync(doc);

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
                UiHelper.ShowError("Could not save the document.\n" + ex.Message);
            }
            finally
            {
                btnSave.Enabled = true;
            }
        }
    }
}