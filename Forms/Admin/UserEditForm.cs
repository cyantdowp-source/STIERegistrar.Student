using STIERegistrar.Helpers;
using STIERegistrar.Models;
using STIERegistrar.Services;

namespace STIERegistrar.Forms
{
    /// <summary>
    /// Add or edit a user. Pass null to add.
    /// In edit mode, leave Password empty to keep it.
    /// A new password replaces the hash. The old one is never shown.
    /// </summary>
    public partial class UserEditForm : Form
    {
        private readonly UserService _users = new UserService();
        private readonly User _existing;

        public UserEditForm(User existing)
        {
            _existing = existing;
            InitializeComponent();

            UiHelper.StyleButton(btnSave, true);
            UiHelper.StyleButton(btnCancel, false);

            if (existing == null)
            {
                lblTitle.Text = "Add user";
                cboRole.SelectedIndex = 1;   // Registrar
            }
            else
            {
                lblTitle.Text = "Edit user";
                txtFullName.Text = existing.FullName;
                cboRole.Text = existing.Role;
                txtEmail.Text = existing.Email;
                txtStudentNumber.Text = existing.StudentNumber;
                chkActive.Checked = existing.IsActive;
                lblPassword.Text = "New password (leave empty to keep the current one)";
            }
            UpdateRoleFields();
        }

        private void cboRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateRoleFields();
        }

        /// <summary>Students need a student number. Staff need an email.</summary>
        private void UpdateRoleFields()
        {
            bool isStudent = cboRole.Text == "Student";
            txtStudentNumber.Enabled = isStudent;
            lblNumber.Enabled = isStudent;
            if (!isStudent) txtStudentNumber.Clear();
            lblEmail.Text = isStudent ? "Email (optional)" : "Email (staff log in with this)";
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            var user = _existing ?? new User();
            user.FullName = txtFullName.Text.Trim();
            user.Role = cboRole.Text;
            user.Email = txtEmail.Text.Trim();
            user.StudentNumber = txtStudentNumber.Text.Trim();
            user.IsActive = chkActive.Checked;
            if (user.Role != "Student") user.StudentId = null;

            btnSave.Enabled = false;
            try
            {
                string error = _existing == null
                    ? await _users.AddAsync(user, txtPassword.Text)
                    : await _users.UpdateAsync(user, txtPassword.Text);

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
                UiHelper.ShowError("Could not save the user.\n" + ex.Message);
            }
            finally
            {
                btnSave.Enabled = true;
            }
        }
    }
}