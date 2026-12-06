using STIERegistrar.Helpers;
using STIERegistrar.Models;
using STIERegistrar.Services;

namespace STIERegistrar.Forms
{
    /// <summary>Admin master data: students, users and roles, and the document catalog (CRUD).</summary>
    public partial class AdministrationControl : UserControl
    {
        private readonly StudentService _students = new StudentService();
        private readonly UserService _users = new UserService();
        private readonly DocumentService _documents = new DocumentService();

        private const string AllRoles = "All roles";

        public AdministrationControl()
        {
            InitializeComponent();
            ResponsiveHelper.Apply(this);   // page resizes with the window

            foreach (Button b in new[] { btnAddStudent, btnAddUser, btnAddDocument })
                UiHelper.StyleButton(b, true);
            foreach (DataGridView g in new[] { dgvStudents, dgvUsers, dgvDocuments })
                UiHelper.StyleGrid(g);
        }

        private async void AdministrationControl_Load(object sender, EventArgs e)
        {
            cboRoleFilter.Items.AddRange(new object[] { AllRoles, "Student", "Registrar", "Admin" });
            cboRoleFilter.SelectedIndex = 0;   // this also loads the users list

            await LoadStudentsAsync();
            await LoadDocumentsAsync();
        }

        // =====================================================
        //  STUDENTS
        // =====================================================
        private async Task LoadStudentsAsync()
        {
            try
            {
                var list = await _students.GetAllAsync(txtSearchStudent.Text);
                dgvStudents.Rows.Clear();
                foreach (Student s in list)
                {
                    int i = dgvStudents.Rows.Add(s.StudentNumber, s.FullName, s.Program + " · Year " + s.YearLevel);
                    dgvStudents.Rows[i].Tag = s;
                }
                dgvStudents.ClearSelection();
                lblStudentsCount.Text = (await _students.CountAsync()).ToString("N0") + " records";
            }
            catch (Exception ex)
            {
                UiHelper.ShowError("Could not load students.\n" + ex.Message);
            }
        }

        private async void txtSearchStudent_TextChanged(object sender, EventArgs e)
        {
            await LoadStudentsAsync();
        }

        private async void btnAddStudent_Click(object sender, EventArgs e)
        {
            using (var f = new StudentEditForm(null)) f.ShowDialog(this);
            await LoadStudentsAsync();
        }

        private async void dgvStudents_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var s = dgvStudents.Rows[e.RowIndex].Tag as Student;
            if (s == null) return;

            string col = dgvStudents.Columns[e.ColumnIndex].Name;
            if (col == "colSView")
            {
                UiHelper.ShowInfo("Student number: " + s.StudentNumber + "\nName: " + s.FullName
                    + "\nProgram: " + s.Program + "\nYear level: " + s.YearLevel
                    + "\nEmail: " + s.Email
                    + "\nAdded: " + s.CreatedAt.ToLocalTime().ToString("dd MMM yyyy"));
            }
            else if (col == "colSEdit")
            {
                using (var f = new StudentEditForm(s)) f.ShowDialog(this);
                await LoadStudentsAsync();
            }
            else if (col == "colSDelete")
            {
                if (!UiHelper.Confirm("Delete student " + s.FullName + "?")) return;
                try
                {
                    string error = await _students.DeleteAsync(s.Id);
                    if (error != null) UiHelper.ShowError(error);
                    await LoadStudentsAsync();
                }
                catch (Exception ex)
                {
                    UiHelper.ShowError("Could not delete the student.\n" + ex.Message);
                }
            }
        }

        // =====================================================
        //  USERS
        // =====================================================
        private async Task LoadUsersAsync()
        {
            try
            {
                string role = cboRoleFilter.Text == AllRoles ? null : cboRoleFilter.Text;
                var list = await _users.GetAllAsync(role);

                dgvUsers.Rows.Clear();
                foreach (User u in list)
                {
                    // Students log in with their number. Staff with their email.
                    string login = u.Role == "Student" ? u.StudentNumber : u.Email;
                    string roleText = u.Role + (u.IsActive ? "" : " (off)");
                    int i = dgvUsers.Rows.Add(u.FullName, login, roleText);
                    dgvUsers.Rows[i].Tag = u;
                }
                dgvUsers.ClearSelection();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError("Could not load users.\n" + ex.Message);
            }
        }

        private async void cboRoleFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            await LoadUsersAsync();
        }

        private async void btnAddUser_Click(object sender, EventArgs e)
        {
            using (var f = new UserEditForm(null)) f.ShowDialog(this);
            await LoadUsersAsync();
        }

        private async void dgvUsers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var u = dgvUsers.Rows[e.RowIndex].Tag as User;
            if (u == null) return;

            string col = dgvUsers.Columns[e.ColumnIndex].Name;
            if (col == "colUView")
            {
                // The password hash is never shown.
                UiHelper.ShowInfo("Name: " + u.FullName + "\nRole: " + u.Role
                    + "\nEmail: " + (u.Email ?? "-") + "\nStudent number: " + (u.StudentNumber ?? "-")
                    + "\nActive: " + (u.IsActive ? "Yes" : "No")
                    + "\nCreated: " + u.CreatedAt.ToLocalTime().ToString("dd MMM yyyy"));
            }
            else if (col == "colUEdit")
            {
                using (var f = new UserEditForm(u)) f.ShowDialog(this);
                await LoadUsersAsync();
            }
            else if (col == "colUDelete")
            {
                if (!UiHelper.Confirm("Delete user " + u.FullName + "?")) return;
                try
                {
                    string error = await _users.DeleteAsync(u.Id);
                    if (error != null) UiHelper.ShowError(error);
                    await LoadUsersAsync();
                }
                catch (Exception ex)
                {
                    UiHelper.ShowError("Could not delete the user.\n" + ex.Message);
                }
            }
        }

        // =====================================================
        //  DOCUMENTS
        // =====================================================
        private async Task LoadDocumentsAsync()
        {
            try
            {
                var list = await _documents.GetAllAsync();
                dgvDocuments.Rows.Clear();
                foreach (Document d in list)
                {
                    int i = dgvDocuments.Rows.Add(d.Name, "₱" + d.BaseFee.ToString("N0"),
                        "₱" + d.RushFee.ToString("N0"), d.IsAvailable ? "Yes" : "No");
                    dgvDocuments.Rows[i].Tag = d;
                }
                dgvDocuments.ClearSelection();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError("Could not load documents.\n" + ex.Message);
            }
        }

        private async void btnAddDocument_Click(object sender, EventArgs e)
        {
            using (var f = new DocumentEditForm(null)) f.ShowDialog(this);
            await LoadDocumentsAsync();
        }

        private async void dgvDocuments_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var d = dgvDocuments.Rows[e.RowIndex].Tag as Document;
            if (d == null) return;

            string col = dgvDocuments.Columns[e.ColumnIndex].Name;
            if (col == "colDView")
            {
                UiHelper.ShowInfo(d.Name + "\nBase fee: ₱" + d.BaseFee.ToString("N2")
                    + "\nRush fee: ₱" + d.RushFee.ToString("N2")
                    + "\nAvailable: " + (d.IsAvailable ? "Yes" : "No"));
            }
            else if (col == "colDEdit")
            {
                using (var f = new DocumentEditForm(d)) f.ShowDialog(this);
                await LoadDocumentsAsync();
            }
            else if (col == "colDDelete")
            {
                if (!UiHelper.Confirm("Delete document " + d.Name + "?")) return;
                try
                {
                    string error = await _documents.DeleteAsync(d.Id);
                    if (error != null) UiHelper.ShowError(error);
                    await LoadDocumentsAsync();
                }
                catch (Exception ex)
                {
                    UiHelper.ShowError("Could not delete the document.\n" + ex.Message);
                }
            }
        }
    }
}