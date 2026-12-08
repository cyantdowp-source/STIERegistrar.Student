namespace STIERegistrar.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlLeft = new Panel();
            lblFooter = new Label();
            pnlPath = new Panel();
            lblPathNote = new Label();
            lblPathSteps = new Label();
            lblPathTitle = new Label();
            lblBrandText = new Label();
            lblBrandYellow = new Label();
            lblTagline = new Label();
            pnlAccent = new Panel();
            lblCampus = new Label();
            lblBrand = new Label();
            pnlRight = new Panel();
            lblProtectedText = new Label();
            lblProtected = new Label();
            lblError = new Label();
            btnSignIn = new Button();
            lnkShowPassword = new LinkLabel();
            txtPassword = new TextBox();
            lblPassLabel = new Label();
            txtUsername = new TextBox();
            lblUserLabel = new Label();
            lblChoose = new Label();
            lblSignIn = new Label();
            lblWelcome = new Label();
            pnlLeft.SuspendLayout();
            pnlPath.SuspendLayout();
            pnlRight.SuspendLayout();
            SuspendLayout();
            // 
            // pnlLeft
            // 
            pnlLeft.BackColor = Color.FromArgb(15, 52, 120);
            pnlLeft.Controls.Add(lblFooter);
            pnlLeft.Controls.Add(pnlPath);
            pnlLeft.Controls.Add(lblBrandText);
            pnlLeft.Controls.Add(lblBrandYellow);
            pnlLeft.Controls.Add(lblTagline);
            pnlLeft.Controls.Add(pnlAccent);
            pnlLeft.Controls.Add(lblCampus);
            pnlLeft.Controls.Add(lblBrand);
            pnlLeft.Dock = DockStyle.Left;
            pnlLeft.Location = new Point(0, 0);
            pnlLeft.Margin = new Padding(3, 4, 3, 4);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(549, 965);
            pnlLeft.TabIndex = 0;
            // 
            // lblFooter
            // 
            lblFooter.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblFooter.AutoSize = true;
            lblFooter.Font = new Font("Segoe UI", 8.5F);
            lblFooter.ForeColor = Color.White;
            lblFooter.Location = new Point(57, 912);
            lblFooter.Name = "lblFooter";
            lblFooter.Size = new Size(246, 20);
            lblFooter.TabIndex = 0;
            lblFooter.Text = "Official records. Connected campus.";
            // 
            // pnlPath
            // 
            pnlPath.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            pnlPath.BackColor = Color.FromArgb(34, 73, 140);
            pnlPath.Controls.Add(lblPathNote);
            pnlPath.Controls.Add(lblPathSteps);
            pnlPath.Controls.Add(lblPathTitle);
            pnlPath.Location = new Point(57, 699);
            pnlPath.Margin = new Padding(3, 4, 3, 4);
            pnlPath.Name = "pnlPath";
            pnlPath.Size = new Size(446, 180);
            pnlPath.TabIndex = 1;
            // 
            // lblPathNote
            // 
            lblPathNote.AutoSize = true;
            lblPathNote.Font = new Font("Segoe UI", 9F);
            lblPathNote.ForeColor = Color.White;
            lblPathNote.Location = new Point(21, 113);
            lblPathNote.Name = "lblPathNote";
            lblPathNote.Size = new Size(306, 20);
            lblPathNote.TabIndex = 0;
            lblPathNote.Text = "Get notified when your documents are ready.";
            // 
            // lblPathSteps
            // 
            lblPathSteps.AutoSize = true;
            lblPathSteps.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblPathSteps.ForeColor = Color.White;
            lblPathSteps.Location = new Point(21, 60);
            lblPathSteps.Name = "lblPathSteps";
            lblPathSteps.Size = new Size(354, 28);
            lblPathSteps.TabIndex = 1;
            lblPathSteps.Text = "Request  →  Payment  →  Processing";
            // 
            // lblPathTitle
            // 
            lblPathTitle.AutoSize = true;
            lblPathTitle.Font = new Font("Segoe UI", 7F, FontStyle.Bold);
            lblPathTitle.ForeColor = Color.FromArgb(255, 213, 74);
            lblPathTitle.Location = new Point(21, 24);
            lblPathTitle.Name = "lblPathTitle";
            lblPathTitle.Size = new Size(225, 15);
            lblPathTitle.TabIndex = 2;
            lblPathTitle.Text = "A CLEAR PATH, FROM START TO FINISH";
            // 
            // lblBrandText
            // 
            lblBrandText.Font = new Font("Segoe UI", 10.5F);
            lblBrandText.ForeColor = Color.White;
            lblBrandText.Location = new Point(57, 540);
            lblBrandText.Name = "lblBrandText";
            lblBrandText.Size = new Size(389, 67);
            lblBrandText.TabIndex = 2;
            lblBrandText.Text = "Request official records, pay securely, and follow every step — all in one place.";
            // 
            // lblBrandYellow
            // 
            lblBrandYellow.AutoSize = true;
            lblBrandYellow.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblBrandYellow.ForeColor = Color.FromArgb(255, 213, 74);
            lblBrandYellow.Location = new Point(57, 500);
            lblBrandYellow.Name = "lblBrandYellow";
            lblBrandYellow.Size = new Size(143, 25);
            lblBrandYellow.TabIndex = 3;
            lblBrandYellow.Text = "STI E-Registrar";
            // 
            // lblTagline
            // 
            lblTagline.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblTagline.ForeColor = Color.White;
            lblTagline.Location = new Point(50, 240);
            lblTagline.Name = "lblTagline";
            lblTagline.Size = new Size(480, 227);
            lblTagline.TabIndex = 4;
            lblTagline.Text = "Your documents.\r\nLess waiting.\r\nMore possibility.";
            // 
            // pnlAccent
            // 
            pnlAccent.BackColor = Color.FromArgb(255, 213, 74);
            pnlAccent.Location = new Point(57, 200);
            pnlAccent.Margin = new Padding(3, 4, 3, 4);
            pnlAccent.Name = "pnlAccent";
            pnlAccent.Size = new Size(57, 5);
            pnlAccent.TabIndex = 5;
            // 
            // lblCampus
            // 
            lblCampus.AutoSize = true;
            lblCampus.Font = new Font("Segoe UI", 7.5F);
            lblCampus.ForeColor = Color.White;
            lblCampus.Location = new Point(57, 120);
            lblCampus.Name = "lblCampus";
            lblCampus.Size = new Size(269, 17);
            lblCampus.TabIndex = 6;
            lblCampus.Text = "CAMPUS SERVICES / DOCUMENT REQUESTS";
            // 
            // lblBrand
            // 
            lblBrand.AutoSize = true;
            lblBrand.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblBrand.ForeColor = Color.White;
            lblBrand.Location = new Point(55, 53);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(255, 46);
            lblBrand.TabIndex = 7;
            lblBrand.Text = "STI E-Registrar";
            // 
            // pnlRight
            // 
            pnlRight.BackColor = Color.White;
            pnlRight.Controls.Add(lblProtectedText);
            pnlRight.Controls.Add(lblProtected);
            pnlRight.Controls.Add(lblError);
            pnlRight.Controls.Add(btnSignIn);
            pnlRight.Controls.Add(lnkShowPassword);
            pnlRight.Controls.Add(txtPassword);
            pnlRight.Controls.Add(lblPassLabel);
            pnlRight.Controls.Add(txtUsername);
            pnlRight.Controls.Add(lblUserLabel);
            pnlRight.Controls.Add(lblChoose);
            pnlRight.Controls.Add(lblSignIn);
            pnlRight.Controls.Add(lblWelcome);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(549, 0);
            pnlRight.Margin = new Padding(3, 4, 3, 4);
            pnlRight.Name = "pnlRight";
            pnlRight.Size = new Size(594, 965);
            pnlRight.TabIndex = 1;
            // 
            // lblProtectedText
            // 
            lblProtectedText.Font = new Font("Segoe UI", 8F);
            lblProtectedText.ForeColor = Color.FromArgb(107, 122, 153);
            lblProtectedText.Location = new Point(91, 767);
            lblProtectedText.Name = "lblProtectedText";
            lblProtectedText.Size = new Size(503, 48);
            lblProtectedText.TabIndex = 0;
            lblProtectedText.Text = "Passwords are BCrypt-hashed and stored in MongoDB.\r\nPlain-text passwords are never stored.";
            // 
            // lblProtected
            // 
            lblProtected.AutoSize = true;
            lblProtected.Font = new Font("Segoe UI", 7F, FontStyle.Bold);
            lblProtected.ForeColor = Color.FromArgb(26, 92, 219);
            lblProtected.Location = new Point(91, 740);
            lblProtected.Name = "lblProtected";
            lblProtected.Size = new Size(138, 15);
            lblProtected.TabIndex = 1;
            lblProtected.Text = "PROTECTED BY DESIGN";
            // 
            // lblError
            // 
            lblError.Font = new Font("Segoe UI", 9F);
            lblError.ForeColor = Color.Firebrick;
            lblError.Location = new Point(91, 637);
            lblError.Name = "lblError";
            lblError.Size = new Size(503, 27);
            lblError.TabIndex = 3;
            // 
            // btnSignIn
            // 
            btnSignIn.Location = new Point(88, 569);
            btnSignIn.Margin = new Padding(3, 4, 3, 4);
            btnSignIn.Name = "btnSignIn";
            btnSignIn.Size = new Size(503, 64);
            btnSignIn.TabIndex = 7;
            btnSignIn.Text = "Sign in";
            btnSignIn.Click += btnSignIn_Click;
            // 
            // lnkShowPassword
            // 
            lnkShowPassword.AutoSize = true;
            lnkShowPassword.Location = new Point(537, 548);
            lnkShowPassword.Name = "lnkShowPassword";
            lnkShowPassword.Size = new Size(45, 20);
            lnkShowPassword.TabIndex = 5;
            lnkShowPassword.TabStop = true;
            lnkShowPassword.Text = "Show";
            lnkShowPassword.LinkClicked += lnkShowPassword_LinkClicked;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.FromArgb(242, 245, 250);
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 11F);
            txtPassword.Location = new Point(91, 447);
            txtPassword.Margin = new Padding(3, 4, 3, 4);
            txtPassword.MaxLength = 100;
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(434, 32);
            txtPassword.TabIndex = 4;
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.KeyDown += txtPassword_KeyDown;
            // 
            // lblPassLabel
            // 
            lblPassLabel.AutoSize = true;
            lblPassLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPassLabel.ForeColor = Color.FromArgb(20, 40, 75);
            lblPassLabel.Location = new Point(91, 413);
            lblPassLabel.Name = "lblPassLabel";
            lblPassLabel.Size = new Size(76, 20);
            lblPassLabel.TabIndex = 8;
            lblPassLabel.Text = "Password";
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.FromArgb(242, 245, 250);
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Font = new Font("Segoe UI", 11F);
            txtUsername.Location = new Point(91, 347);
            txtUsername.Margin = new Padding(3, 4, 3, 4);
            txtUsername.MaxLength = 100;
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(503, 32);
            txtUsername.TabIndex = 3;
            // 
            // lblUserLabel
            // 
            lblUserLabel.AutoSize = true;
            lblUserLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUserLabel.ForeColor = Color.FromArgb(20, 40, 75);
            lblUserLabel.Location = new Point(91, 313);
            lblUserLabel.Name = "lblUserLabel";
            lblUserLabel.Size = new Size(241, 20);
            lblUserLabel.TabIndex = 9;
            lblUserLabel.Text = "Email address or student number";
            // 
            // lblChoose
            // 
            lblChoose.AutoSize = true;
            lblChoose.Font = new Font("Segoe UI", 9F);
            lblChoose.ForeColor = Color.FromArgb(107, 122, 153);
            lblChoose.Location = new Point(91, 251);
            lblChoose.Name = "lblChoose";
            lblChoose.Size = new Size(283, 20);
            lblChoose.TabIndex = 10;
            lblChoose.Text = "Use your student number or school email.";
            // 
            // lblSignIn
            // 
            lblSignIn.AutoSize = true;
            lblSignIn.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblSignIn.ForeColor = Color.FromArgb(20, 40, 75);
            lblSignIn.Location = new Point(85, 173);
            lblSignIn.Name = "lblSignIn";
            lblSignIn.Size = new Size(392, 46);
            lblSignIn.TabIndex = 11;
            lblSignIn.Text = "Sign in to your account";
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.FromArgb(26, 92, 219);
            lblWelcome.Location = new Point(91, 147);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(109, 17);
            lblWelcome.TabIndex = 12;
            lblWelcome.Text = "WELCOME BACK";
            // 
            // LoginForm
            // 
            AcceptButton = btnSignIn;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1143, 965);
            Controls.Add(pnlRight);
            Controls.Add(pnlLeft);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1140, 944);
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "STI E-Registrar";
            Load += LoginForm_Load;
            pnlLeft.ResumeLayout(false);
            pnlLeft.PerformLayout();
            pnlPath.ResumeLayout(false);
            pnlPath.PerformLayout();
            pnlRight.ResumeLayout(false);
            pnlRight.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblCampus;
        private System.Windows.Forms.Panel pnlAccent;
        private System.Windows.Forms.Label lblTagline;
        private System.Windows.Forms.Label lblBrandYellow;
        private System.Windows.Forms.Label lblBrandText;
        private System.Windows.Forms.Panel pnlPath;
        private System.Windows.Forms.Label lblPathTitle;
        private System.Windows.Forms.Label lblPathSteps;
        private System.Windows.Forms.Label lblPathNote;
        private System.Windows.Forms.Label lblFooter;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblSignIn;
        private System.Windows.Forms.Label lblChoose;
        private System.Windows.Forms.Label lblUserLabel;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassLabel;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.LinkLabel lnkShowPassword;
        private System.Windows.Forms.Button btnSignIn;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Label lblProtected;
        private System.Windows.Forms.Label lblProtectedText;
    }
}
