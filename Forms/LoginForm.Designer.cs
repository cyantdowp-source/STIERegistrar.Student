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
            lblAccess = new Label();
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
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(480, 724);
            pnlLeft.TabIndex = 0;
            // 
            // lblFooter
            // 
            lblFooter.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblFooter.AutoSize = true;
            lblFooter.Font = new Font("Segoe UI", 8.5F);
            lblFooter.ForeColor = Color.White;
            lblFooter.Location = new Point(50, 684);
            lblFooter.Name = "lblFooter";
            lblFooter.Size = new Size(199, 15);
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
            pnlPath.Location = new Point(50, 524);
            pnlPath.Name = "pnlPath";
            pnlPath.Size = new Size(390, 135);
            pnlPath.TabIndex = 1;
            // 
            // lblPathNote
            // 
            lblPathNote.AutoSize = true;
            lblPathNote.Font = new Font("Segoe UI", 9F);
            lblPathNote.ForeColor = Color.White;
            lblPathNote.Location = new Point(18, 85);
            lblPathNote.Name = "lblPathNote";
            lblPathNote.Size = new Size(245, 15);
            lblPathNote.TabIndex = 0;
            lblPathNote.Text = "Get notified when your documents are ready.";
            // 
            // lblPathSteps
            // 
            lblPathSteps.AutoSize = true;
            lblPathSteps.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblPathSteps.ForeColor = Color.White;
            lblPathSteps.Location = new Point(18, 45);
            lblPathSteps.Name = "lblPathSteps";
            lblPathSteps.Size = new Size(281, 21);
            lblPathSteps.TabIndex = 1;
            lblPathSteps.Text = "Request  →  Payment  →  Processing";
            // 
            // lblPathTitle
            // 
            lblPathTitle.AutoSize = true;
            lblPathTitle.Font = new Font("Segoe UI", 7F, FontStyle.Bold);
            lblPathTitle.ForeColor = Color.FromArgb(255, 213, 74);
            lblPathTitle.Location = new Point(18, 18);
            lblPathTitle.Name = "lblPathTitle";
            lblPathTitle.Size = new Size(196, 12);
            lblPathTitle.TabIndex = 2;
            lblPathTitle.Text = "A CLEAR PATH, FROM START TO FINISH";
            // 
            // lblBrandText
            // 
            lblBrandText.Font = new Font("Segoe UI", 10.5F);
            lblBrandText.ForeColor = Color.White;
            lblBrandText.Location = new Point(50, 405);
            lblBrandText.Name = "lblBrandText";
            lblBrandText.Size = new Size(340, 50);
            lblBrandText.TabIndex = 2;
            lblBrandText.Text = "Request official records, pay securely, and follow every step — all in one place.";
            // 
            // lblBrandYellow
            // 
            lblBrandYellow.AutoSize = true;
            lblBrandYellow.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblBrandYellow.ForeColor = Color.FromArgb(255, 213, 74);
            lblBrandYellow.Location = new Point(50, 375);
            lblBrandYellow.Name = "lblBrandYellow";
            lblBrandYellow.Size = new Size(113, 20);
            lblBrandYellow.TabIndex = 3;
            lblBrandYellow.Text = "STI E-Registrar";
            // 
            // lblTagline
            // 
            lblTagline.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblTagline.ForeColor = Color.White;
            lblTagline.Location = new Point(44, 180);
            lblTagline.Name = "lblTagline";
            lblTagline.Size = new Size(420, 170);
            lblTagline.TabIndex = 4;
            lblTagline.Text = "Your documents.\r\nLess waiting.\r\nMore possibility.";
            // 
            // pnlAccent
            // 
            pnlAccent.BackColor = Color.FromArgb(255, 213, 74);
            pnlAccent.Location = new Point(50, 150);
            pnlAccent.Name = "pnlAccent";
            pnlAccent.Size = new Size(50, 4);
            pnlAccent.TabIndex = 5;
            // 
            // lblCampus
            // 
            lblCampus.AutoSize = true;
            lblCampus.Font = new Font("Segoe UI", 7.5F);
            lblCampus.ForeColor = Color.White;
            lblCampus.Location = new Point(50, 90);
            lblCampus.Name = "lblCampus";
            lblCampus.Size = new Size(201, 12);
            lblCampus.TabIndex = 6;
            lblCampus.Text = "CAMPUS SERVICES / DOCUMENT REQUESTS";
            // 
            // lblBrand
            // 
            lblBrand.AutoSize = true;
            lblBrand.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblBrand.ForeColor = Color.White;
            lblBrand.Location = new Point(48, 40);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(206, 37);
            lblBrand.TabIndex = 7;
            lblBrand.Text = "STI E-Registrar";
            // 
            // pnlRight
            // 
            pnlRight.BackColor = Color.White;
            pnlRight.Controls.Add(lblProtectedText);
            pnlRight.Controls.Add(lblProtected);
            pnlRight.Controls.Add(lblAccess);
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
            pnlRight.Location = new Point(480, 0);
            pnlRight.Name = "pnlRight";
            pnlRight.Size = new Size(520, 724);
            pnlRight.TabIndex = 1;
            // 
            // lblProtectedText
            // 
            lblProtectedText.Font = new Font("Segoe UI", 8F);
            lblProtectedText.ForeColor = Color.FromArgb(107, 122, 153);
            lblProtectedText.Location = new Point(80, 575);
            lblProtectedText.Name = "lblProtectedText";
            lblProtectedText.Size = new Size(440, 36);
            lblProtectedText.TabIndex = 0;
            lblProtectedText.Text = "Passwords are BCrypt-hashed and stored in MongoDB.\r\nPlain-text passwords are never stored.";
            // 
            // lblProtected
            // 
            lblProtected.AutoSize = true;
            lblProtected.Font = new Font("Segoe UI", 7F, FontStyle.Bold);
            lblProtected.ForeColor = Color.FromArgb(26, 92, 219);
            lblProtected.Location = new Point(80, 555);
            lblProtected.Name = "lblProtected";
            lblProtected.Size = new Size(115, 12);
            lblProtected.TabIndex = 1;
            lblProtected.Text = "PROTECTED BY DESIGN";
            // 
            // lblAccess
            // 
            lblAccess.AutoSize = true;
            lblAccess.Font = new Font("Segoe UI", 8F);
            lblAccess.ForeColor = Color.FromArgb(107, 122, 153);
            lblAccess.Location = new Point(80, 502);
            lblAccess.Name = "lblAccess";
            lblAccess.Size = new Size(125, 13);
            lblAccess.TabIndex = 2;
            lblAccess.Text = "Student accounts only.";
            // 
            // lblError
            // 
            lblError.Font = new Font("Segoe UI", 9F);
            lblError.ForeColor = Color.Firebrick;
            lblError.Location = new Point(80, 478);
            lblError.Name = "lblError";
            lblError.Size = new Size(440, 20);
            lblError.TabIndex = 3;
            // 
            // btnSignIn
            // 
            btnSignIn.Location = new Point(77, 427);
            btnSignIn.Name = "btnSignIn";
            btnSignIn.Size = new Size(440, 48);
            btnSignIn.TabIndex = 7;
            btnSignIn.Text = "Sign in";
            btnSignIn.Click += btnSignIn_Click;
            // 
            // lnkShowPassword
            // 
            lnkShowPassword.AutoSize = true;
            lnkShowPassword.Location = new Point(470, 411);
            lnkShowPassword.Name = "lnkShowPassword";
            lnkShowPassword.Size = new Size(36, 15);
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
            txtPassword.Location = new Point(80, 335);
            txtPassword.MaxLength = 100;
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(380, 27);
            txtPassword.TabIndex = 4;
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.KeyDown += txtPassword_KeyDown;
            // 
            // lblPassLabel
            // 
            lblPassLabel.AutoSize = true;
            lblPassLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPassLabel.ForeColor = Color.FromArgb(20, 40, 75);
            lblPassLabel.Location = new Point(80, 310);
            lblPassLabel.Name = "lblPassLabel";
            lblPassLabel.Size = new Size(59, 15);
            lblPassLabel.TabIndex = 8;
            lblPassLabel.Text = "Password";
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.FromArgb(242, 245, 250);
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Font = new Font("Segoe UI", 11F);
            txtUsername.Location = new Point(80, 260);
            txtUsername.MaxLength = 100;
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(440, 27);
            txtUsername.TabIndex = 3;
            // 
            // lblUserLabel
            // 
            lblUserLabel.AutoSize = true;
            lblUserLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUserLabel.ForeColor = Color.FromArgb(20, 40, 75);
            lblUserLabel.Location = new Point(80, 235);
            lblUserLabel.Name = "lblUserLabel";
            lblUserLabel.Size = new Size(189, 15);
            lblUserLabel.TabIndex = 9;
            lblUserLabel.Text = "Email address or student number";
            // 
            // lblChoose
            // 
            lblChoose.AutoSize = true;
            lblChoose.Font = new Font("Segoe UI", 9F);
            lblChoose.ForeColor = Color.FromArgb(107, 122, 153);
            lblChoose.Location = new Point(80, 188);
            lblChoose.Name = "lblChoose";
            lblChoose.Size = new Size(228, 15);
            lblChoose.TabIndex = 10;
            lblChoose.Text = "Use your student number or school email.";
            // 
            // lblSignIn
            // 
            lblSignIn.AutoSize = true;
            lblSignIn.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblSignIn.ForeColor = Color.FromArgb(20, 40, 75);
            lblSignIn.Location = new Point(74, 130);
            lblSignIn.Name = "lblSignIn";
            lblSignIn.Size = new Size(313, 37);
            lblSignIn.TabIndex = 11;
            lblSignIn.Text = "Sign in to your account";
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.FromArgb(26, 92, 219);
            lblWelcome.Location = new Point(80, 110);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(82, 12);
            lblWelcome.TabIndex = 12;
            lblWelcome.Text = "WELCOME BACK";
            // 
            // LoginForm
            // 
            AcceptButton = btnSignIn;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 724);
            Controls.Add(pnlRight);
            Controls.Add(pnlLeft);
            MinimumSize = new Size(1000, 720);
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
        private System.Windows.Forms.Label lblAccess;
        private System.Windows.Forms.Label lblProtected;
        private System.Windows.Forms.Label lblProtectedText;
    }
}
