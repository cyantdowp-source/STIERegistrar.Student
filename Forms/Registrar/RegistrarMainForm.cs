using STIERegistrar.Helpers;

namespace STIERegistrar.Forms
{
    public partial class RegistrarMainForm : Form
    {
        public RegistrarMainForm()
        {
            InitializeComponent();
            StyleSidebar();
        }

        private void RegistrarMainForm_Load(object sender, EventArgs e)
        {
            lblUserName.Text = Session.UserName;
            lblUserRole.Text = Session.Role + " account";

            btnAdministration.Visible = Session.IsAdmin;
            lblWorkspaceTitle.Text = Session.IsAdmin ? "System administration" : "Registrar workspace";
            Text = "STI E-Registrar - " + lblWorkspaceTitle.Text;

            if (Session.IsAdmin) ShowAdministration();
            else ShowDashboard();
        }

        private void LoadPage(UserControl page, Button activeButton)
        {
            pnlContent.Controls.Clear();
            page.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(page);
            HighlightButton(activeButton);
        }

        public void ShowDashboard() { LoadPage(new RegistrarDashboardControl(), btnDashboard); }
        public void ShowRequests() { LoadPage(new RequestsControl(), btnRequests); }
        public void ShowReports() { LoadPage(new ReportsControl(), btnReports); }

        public void ShowAdministration()
        {
            if (!Session.IsAdmin)
            {
                UiHelper.ShowError("Only the admin can open this page.");
                return;
            }
            LoadPage(new AdministrationControl(), btnAdministration);
        }

        private void StyleSidebar()
        {
            foreach (Button b in new[] { btnDashboard, btnRequests, btnReports, btnAdministration, btnSignOut })
            {
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.Cursor = Cursors.Hand;
                b.TextAlign = ContentAlignment.MiddleLeft;
                b.Padding = new Padding(14, 0, 0, 0);
                b.Font = new Font("Segoe UI", 10f);
                b.ForeColor = Color.White;
                b.BackColor = UiHelper.Navy;
            }
        }

        private void HighlightButton(Button active)
        {
            foreach (Button b in new[] { btnDashboard, btnRequests, btnReports, btnAdministration })
            {
                bool on = b == active;
                b.BackColor = on ? UiHelper.Yellow : UiHelper.Navy;
                b.ForeColor = on ? UiHelper.TextDark : Color.White;
                b.Font = new Font("Segoe UI", 10f, on ? FontStyle.Bold : FontStyle.Regular);
            }
        }

        private void btnDashboard_Click(object sender, EventArgs e) { ShowDashboard(); }
        private void btnRequests_Click(object sender, EventArgs e) { ShowRequests(); }
        private void btnReports_Click(object sender, EventArgs e) { ShowReports(); }
        private void btnAdministration_Click(object sender, EventArgs e) { ShowAdministration(); }

        private void btnSignOut_Click(object sender, EventArgs e)
        {
            if (!UiHelper.Confirm("Sign out now?")) return;
            Session.Logout();
            Close();
        }
    }
}