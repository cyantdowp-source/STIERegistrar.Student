using STIERegistrar.Helpers;
using STIERegistrar.Models;
using STIERegistrar.Services;

namespace STIERegistrar.Forms
{
    /// <summary>Add or edit a student. Pass null to add.</summary>
    public partial class StudentEditForm : Form
    {
        private readonly StudentService _students = new StudentService();
        private readonly Student _existing;

        public StudentEditForm(Student existing)
        {
            _existing = existing;
            InitializeComponent();

            UiHelper.StyleButton(btnSave, true);
            UiHelper.StyleButton(btnCancel, false);

            if (existing == null)
            {
                lblTitle.Text = "Add student";
                cboProgram.SelectedIndex = 0;
            }
            else
            {
                lblTitle.Text = "Edit student";
                txtStudentNumber.Text = existing.StudentNumber;
                txtFullName.Text = existing.FullName;
                cboProgram.Text = existing.Program;
                nudYearLevel.Value = Math.Min(6, Math.Max(1, existing.YearLevel));
                txtEmail.Text = existing.Email;
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            // Copy the form values into a Student. The service validates them.
            var student = _existing ?? new Student();
            student.StudentNumber = txtStudentNumber.Text.Trim();
            student.FullName = txtFullName.Text.Trim();
            student.Program = cboProgram.Text.Trim().ToUpper();
            student.YearLevel = (int)nudYearLevel.Value;
            student.Email = txtEmail.Text.Trim().ToLower();

            btnSave.Enabled = false;
            try
            {
                string error = _existing == null
                    ? await _students.AddAsync(student)
                    : await _students.UpdateAsync(student);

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
                UiHelper.ShowError("Could not save the student.\n" + ex.Message);
            }
            finally
            {
                btnSave.Enabled = true;
            }
        }
    }
}