namespace STIERegistrar.Forms
{
    partial class AdministrationControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.lblTag = new System.Windows.Forms.Label();
            this.lblHeading = new System.Windows.Forms.Label();
            this.lblSub = new System.Windows.Forms.Label();
            this.pnlStudents = new System.Windows.Forms.Panel();
            this.lblStudentsTitle = new System.Windows.Forms.Label();
            this.lblStudentsCount = new System.Windows.Forms.Label();
            this.btnAddStudent = new System.Windows.Forms.Button();
            this.txtSearchStudent = new System.Windows.Forms.TextBox();
            this.dgvStudents = new System.Windows.Forms.DataGridView();
            this.colSNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSProgram = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSView = new System.Windows.Forms.DataGridViewButtonColumn();
            this.colSEdit = new System.Windows.Forms.DataGridViewButtonColumn();
            this.colSDelete = new System.Windows.Forms.DataGridViewButtonColumn();
            this.pnlUsers = new System.Windows.Forms.Panel();
            this.lblUsersTitle = new System.Windows.Forms.Label();
            this.lblUsersSub = new System.Windows.Forms.Label();
            this.btnAddUser = new System.Windows.Forms.Button();
            this.cboRoleFilter = new System.Windows.Forms.ComboBox();
            this.dgvUsers = new System.Windows.Forms.DataGridView();
            this.colUName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colULogin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colURole = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUView = new System.Windows.Forms.DataGridViewButtonColumn();
            this.colUEdit = new System.Windows.Forms.DataGridViewButtonColumn();
            this.colUDelete = new System.Windows.Forms.DataGridViewButtonColumn();
            this.pnlDocuments = new System.Windows.Forms.Panel();
            this.lblDocsTitle = new System.Windows.Forms.Label();
            this.lblDocsSub = new System.Windows.Forms.Label();
            this.btnAddDocument = new System.Windows.Forms.Button();
            this.dgvDocuments = new System.Windows.Forms.DataGridView();
            this.colDName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDBase = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDRush = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDAvailable = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDView = new System.Windows.Forms.DataGridViewButtonColumn();
            this.colDEdit = new System.Windows.Forms.DataGridViewButtonColumn();
            this.colDDelete = new System.Windows.Forms.DataGridViewButtonColumn();
            this.lblFeeNote = new System.Windows.Forms.Label();
            this.pnlSecurity = new System.Windows.Forms.Panel();
            this.lblSecTitle = new System.Windows.Forms.Label();
            this.lblBCrypt = new System.Windows.Forms.Label();
            this.lblMongo = new System.Windows.Forms.Label();
            this.lblSecHead = new System.Windows.Forms.Label();
            this.lblSecText = new System.Windows.Forms.Label();
            this.lblRoles = new System.Windows.Forms.Label();
            this.lblRolesText = new System.Windows.Forms.Label();
            this.pnlStudents.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).BeginInit();
            this.pnlUsers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.pnlDocuments.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDocuments)).BeginInit();
            this.pnlSecurity.SuspendLayout();
            this.SuspendLayout();
            //
            // lblTag
            //
            this.lblTag.AutoSize = true;
            this.lblTag.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblTag.ForeColor = System.Drawing.Color.FromArgb(26, 92, 219);
            this.lblTag.Location = new System.Drawing.Point(32, 20);
            this.lblTag.Name = "lblTag";
            this.lblTag.Text = "ADMIN / MASTER DATA";
            //
            // lblHeading
            //
            this.lblHeading.AutoSize = true;
            this.lblHeading.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblHeading.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblHeading.Location = new System.Drawing.Point(28, 36);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Text = "An organized system starts here.";
            //
            // lblSub
            //
            this.lblSub.AutoSize = true;
            this.lblSub.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSub.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblSub.Location = new System.Drawing.Point(32, 82);
            this.lblSub.Name = "lblSub";
            this.lblSub.Text = "Manage student records, document fees, user accounts, and access.";
            //
            // pnlStudents
            //
            this.pnlStudents.BackColor = System.Drawing.Color.White;
            this.pnlStudents.Controls.Add(this.dgvStudents);
            this.pnlStudents.Controls.Add(this.txtSearchStudent);
            this.pnlStudents.Controls.Add(this.btnAddStudent);
            this.pnlStudents.Controls.Add(this.lblStudentsCount);
            this.pnlStudents.Controls.Add(this.lblStudentsTitle);
            this.pnlStudents.Location = new System.Drawing.Point(30, 112);
            this.pnlStudents.Name = "pnlStudents";
            this.pnlStudents.Size = new System.Drawing.Size(440, 300);
            //
            // lblStudentsTitle
            //
            this.lblStudentsTitle.AutoSize = true;
            this.lblStudentsTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblStudentsTitle.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblStudentsTitle.Location = new System.Drawing.Point(16, 12);
            this.lblStudentsTitle.Name = "lblStudentsTitle";
            this.lblStudentsTitle.Text = "Students";
            //
            // lblStudentsCount
            //
            this.lblStudentsCount.AutoSize = true;
            this.lblStudentsCount.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblStudentsCount.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblStudentsCount.Location = new System.Drawing.Point(18, 40);
            this.lblStudentsCount.Name = "lblStudentsCount";
            this.lblStudentsCount.Text = "0 records";
            //
            // btnAddStudent
            //
            this.btnAddStudent.Location = new System.Drawing.Point(300, 14);
            this.btnAddStudent.Name = "btnAddStudent";
            this.btnAddStudent.Size = new System.Drawing.Size(124, 38);
            this.btnAddStudent.TabIndex = 0;
            this.btnAddStudent.Text = "+  Add student";
            this.btnAddStudent.Click += new System.EventHandler(this.btnAddStudent_Click);
            //
            // txtSearchStudent
            //
            this.txtSearchStudent.BackColor = System.Drawing.Color.FromArgb(242, 245, 250);
            this.txtSearchStudent.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearchStudent.Location = new System.Drawing.Point(16, 66);
            this.txtSearchStudent.Name = "txtSearchStudent";
            this.txtSearchStudent.PlaceholderText = "Search student number, name, or program";
            this.txtSearchStudent.Size = new System.Drawing.Size(408, 23);
            this.txtSearchStudent.TabIndex = 1;
            this.txtSearchStudent.TextChanged += new System.EventHandler(this.txtSearchStudent_TextChanged);
            //
            // dgvStudents
            //
            this.dgvStudents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvStudents.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colSNumber, this.colSName, this.colSProgram, this.colSView, this.colSEdit, this.colSDelete });
            this.dgvStudents.Location = new System.Drawing.Point(16, 98);
            this.dgvStudents.Name = "dgvStudents";
            this.dgvStudents.Size = new System.Drawing.Size(408, 186);
            this.dgvStudents.TabIndex = 2;
            this.dgvStudents.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvStudents_CellContentClick);
            //
            // colSNumber
            //
            this.colSNumber.FillWeight = 90F;
            this.colSNumber.HeaderText = "NUMBER";
            this.colSNumber.Name = "colSNumber";
            //
            // colSName
            //
            this.colSName.FillWeight = 110F;
            this.colSName.HeaderText = "NAME";
            this.colSName.Name = "colSName";
            //
            // colSProgram
            //
            this.colSProgram.FillWeight = 80F;
            this.colSProgram.HeaderText = "PROGRAM";
            this.colSProgram.Name = "colSProgram";
            //
            // colSView
            //
            this.colSView.FillWeight = 50F;
            this.colSView.HeaderText = "";
            this.colSView.Name = "colSView";
            this.colSView.Text = "View";
            this.colSView.UseColumnTextForButtonValue = true;
            //
            // colSEdit
            //
            this.colSEdit.FillWeight = 50F;
            this.colSEdit.HeaderText = "";
            this.colSEdit.Name = "colSEdit";
            this.colSEdit.Text = "Edit";
            this.colSEdit.UseColumnTextForButtonValue = true;
            //
            // colSDelete
            //
            this.colSDelete.FillWeight = 60F;
            this.colSDelete.HeaderText = "";
            this.colSDelete.Name = "colSDelete";
            this.colSDelete.Text = "Delete";
            this.colSDelete.UseColumnTextForButtonValue = true;
            //
            // pnlUsers
            //
            this.pnlUsers.BackColor = System.Drawing.Color.White;
            this.pnlUsers.Controls.Add(this.dgvUsers);
            this.pnlUsers.Controls.Add(this.cboRoleFilter);
            this.pnlUsers.Controls.Add(this.btnAddUser);
            this.pnlUsers.Controls.Add(this.lblUsersSub);
            this.pnlUsers.Controls.Add(this.lblUsersTitle);
            this.pnlUsers.Location = new System.Drawing.Point(486, 112);
            this.pnlUsers.Name = "pnlUsers";
            this.pnlUsers.Size = new System.Drawing.Size(454, 300);
            //
            // lblUsersTitle
            //
            this.lblUsersTitle.AutoSize = true;
            this.lblUsersTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblUsersTitle.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblUsersTitle.Location = new System.Drawing.Point(16, 12);
            this.lblUsersTitle.Name = "lblUsersTitle";
            this.lblUsersTitle.Text = "Users & roles";
            //
            // lblUsersSub
            //
            this.lblUsersSub.AutoSize = true;
            this.lblUsersSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblUsersSub.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblUsersSub.Location = new System.Drawing.Point(18, 40);
            this.lblUsersSub.Name = "lblUsersSub";
            this.lblUsersSub.Text = "Role-based account access";
            //
            // btnAddUser
            //
            this.btnAddUser.Location = new System.Drawing.Point(324, 14);
            this.btnAddUser.Name = "btnAddUser";
            this.btnAddUser.Size = new System.Drawing.Size(114, 38);
            this.btnAddUser.TabIndex = 3;
            this.btnAddUser.Text = "+  Add user";
            this.btnAddUser.Click += new System.EventHandler(this.btnAddUser_Click);
            //
            // cboRoleFilter
            //
            this.cboRoleFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRoleFilter.Location = new System.Drawing.Point(16, 66);
            this.cboRoleFilter.Name = "cboRoleFilter";
            this.cboRoleFilter.Size = new System.Drawing.Size(422, 23);
            this.cboRoleFilter.TabIndex = 4;
            this.cboRoleFilter.SelectedIndexChanged += new System.EventHandler(this.cboRoleFilter_SelectedIndexChanged);
            //
            // dgvUsers
            //
            this.dgvUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvUsers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colUName, this.colULogin, this.colURole, this.colUView, this.colUEdit, this.colUDelete });
            this.dgvUsers.Location = new System.Drawing.Point(16, 98);
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.Size = new System.Drawing.Size(422, 186);
            this.dgvUsers.TabIndex = 5;
            this.dgvUsers.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUsers_CellContentClick);
            //
            // colUName
            //
            this.colUName.FillWeight = 100F;
            this.colUName.HeaderText = "NAME";
            this.colUName.Name = "colUName";
            //
            // colULogin
            //
            this.colULogin.FillWeight = 120F;
            this.colULogin.HeaderText = "LOGIN";
            this.colULogin.Name = "colULogin";
            //
            // colURole
            //
            this.colURole.FillWeight = 70F;
            this.colURole.HeaderText = "ROLE";
            this.colURole.Name = "colURole";
            //
            // colUView
            //
            this.colUView.FillWeight = 50F;
            this.colUView.HeaderText = "";
            this.colUView.Name = "colUView";
            this.colUView.Text = "View";
            this.colUView.UseColumnTextForButtonValue = true;
            //
            // colUEdit
            //
            this.colUEdit.FillWeight = 50F;
            this.colUEdit.HeaderText = "";
            this.colUEdit.Name = "colUEdit";
            this.colUEdit.Text = "Edit";
            this.colUEdit.UseColumnTextForButtonValue = true;
            //
            // colUDelete
            //
            this.colUDelete.FillWeight = 60F;
            this.colUDelete.HeaderText = "";
            this.colUDelete.Name = "colUDelete";
            this.colUDelete.Text = "Delete";
            this.colUDelete.UseColumnTextForButtonValue = true;
            //
            // pnlDocuments
            //
            this.pnlDocuments.BackColor = System.Drawing.Color.White;
            this.pnlDocuments.Controls.Add(this.lblFeeNote);
            this.pnlDocuments.Controls.Add(this.dgvDocuments);
            this.pnlDocuments.Controls.Add(this.btnAddDocument);
            this.pnlDocuments.Controls.Add(this.lblDocsSub);
            this.pnlDocuments.Controls.Add(this.lblDocsTitle);
            this.pnlDocuments.Location = new System.Drawing.Point(30, 428);
            this.pnlDocuments.Name = "pnlDocuments";
            this.pnlDocuments.Size = new System.Drawing.Size(610, 260);
            //
            // lblDocsTitle
            //
            this.lblDocsTitle.AutoSize = true;
            this.lblDocsTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblDocsTitle.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblDocsTitle.Location = new System.Drawing.Point(16, 12);
            this.lblDocsTitle.Name = "lblDocsTitle";
            this.lblDocsTitle.Text = "Document catalog";
            //
            // lblDocsSub
            //
            this.lblDocsSub.AutoSize = true;
            this.lblDocsSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblDocsSub.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblDocsSub.Location = new System.Drawing.Point(18, 40);
            this.lblDocsSub.Name = "lblDocsSub";
            this.lblDocsSub.Text = "Set availability, base fees, and rush pricing.";
            //
            // btnAddDocument
            //
            this.btnAddDocument.Location = new System.Drawing.Point(456, 14);
            this.btnAddDocument.Name = "btnAddDocument";
            this.btnAddDocument.Size = new System.Drawing.Size(140, 38);
            this.btnAddDocument.TabIndex = 6;
            this.btnAddDocument.Text = "+  Add document";
            this.btnAddDocument.Click += new System.EventHandler(this.btnAddDocument_Click);
            //
            // dgvDocuments
            //
            this.dgvDocuments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvDocuments.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colDName, this.colDBase, this.colDRush, this.colDAvailable,
                this.colDView, this.colDEdit, this.colDDelete });
            this.dgvDocuments.Location = new System.Drawing.Point(16, 68);
            this.dgvDocuments.Name = "dgvDocuments";
            this.dgvDocuments.Size = new System.Drawing.Size(580, 154);
            this.dgvDocuments.TabIndex = 7;
            this.dgvDocuments.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDocuments_CellContentClick);
            //
            // colDName
            //
            this.colDName.FillWeight = 150F;
            this.colDName.HeaderText = "DOCUMENT";
            this.colDName.Name = "colDName";
            //
            // colDBase
            //
            this.colDBase.FillWeight = 70F;
            this.colDBase.HeaderText = "BASE FEE";
            this.colDBase.Name = "colDBase";
            //
            // colDRush
            //
            this.colDRush.FillWeight = 70F;
            this.colDRush.HeaderText = "RUSH FEE";
            this.colDRush.Name = "colDRush";
            //
            // colDAvailable
            //
            this.colDAvailable.FillWeight = 70F;
            this.colDAvailable.HeaderText = "AVAILABLE";
            this.colDAvailable.Name = "colDAvailable";
            //
            // colDView
            //
            this.colDView.FillWeight = 45F;
            this.colDView.HeaderText = "";
            this.colDView.Name = "colDView";
            this.colDView.Text = "View";
            this.colDView.UseColumnTextForButtonValue = true;
            //
            // colDEdit
            //
            this.colDEdit.FillWeight = 45F;
            this.colDEdit.HeaderText = "";
            this.colDEdit.Name = "colDEdit";
            this.colDEdit.Text = "Edit";
            this.colDEdit.UseColumnTextForButtonValue = true;
            //
            // colDDelete
            //
            this.colDDelete.FillWeight = 55F;
            this.colDDelete.HeaderText = "";
            this.colDDelete.Name = "colDDelete";
            this.colDDelete.Text = "Delete";
            this.colDDelete.UseColumnTextForButtonValue = true;
            //
            // lblFeeNote
            //
            this.lblFeeNote.AutoSize = true;
            this.lblFeeNote.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblFeeNote.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblFeeNote.Location = new System.Drawing.Point(18, 232);
            this.lblFeeNote.Name = "lblFeeNote";
            this.lblFeeNote.Text = "Fee changes apply to new requests only.";
            //
            // pnlSecurity
            //
            this.pnlSecurity.BackColor = System.Drawing.Color.FromArgb(15, 52, 120);
            this.pnlSecurity.Controls.Add(this.lblRolesText);
            this.pnlSecurity.Controls.Add(this.lblRoles);
            this.pnlSecurity.Controls.Add(this.lblSecText);
            this.pnlSecurity.Controls.Add(this.lblSecHead);
            this.pnlSecurity.Controls.Add(this.lblMongo);
            this.pnlSecurity.Controls.Add(this.lblBCrypt);
            this.pnlSecurity.Controls.Add(this.lblSecTitle);
            this.pnlSecurity.Location = new System.Drawing.Point(656, 428);
            this.pnlSecurity.Name = "pnlSecurity";
            this.pnlSecurity.Size = new System.Drawing.Size(284, 260);
            //
            // lblSecTitle
            //
            this.lblSecTitle.AutoSize = true;
            this.lblSecTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblSecTitle.ForeColor = System.Drawing.Color.White;
            this.lblSecTitle.Location = new System.Drawing.Point(18, 14);
            this.lblSecTitle.Name = "lblSecTitle";
            this.lblSecTitle.Text = "Security, by default.";
            //
            // lblBCrypt
            //
            this.lblBCrypt.BackColor = System.Drawing.Color.FromArgb(255, 213, 74);
            this.lblBCrypt.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblBCrypt.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblBCrypt.Location = new System.Drawing.Point(18, 52);
            this.lblBCrypt.Name = "lblBCrypt";
            this.lblBCrypt.Size = new System.Drawing.Size(66, 22);
            this.lblBCrypt.Text = "BCrypt";
            this.lblBCrypt.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblMongo
            //
            this.lblMongo.BackColor = System.Drawing.Color.FromArgb(255, 213, 74);
            this.lblMongo.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblMongo.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblMongo.Location = new System.Drawing.Point(92, 52);
            this.lblMongo.Name = "lblMongo";
            this.lblMongo.Size = new System.Drawing.Size(74, 22);
            this.lblMongo.Text = "MongoDB";
            this.lblMongo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblSecHead
            //
            this.lblSecHead.AutoSize = true;
            this.lblSecHead.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSecHead.ForeColor = System.Drawing.Color.White;
            this.lblSecHead.Location = new System.Drawing.Point(18, 92);
            this.lblSecHead.Name = "lblSecHead";
            this.lblSecHead.Text = "Hashed. Never plain text.";
            //
            // lblSecText
            //
            this.lblSecText.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSecText.ForeColor = System.Drawing.Color.White;
            this.lblSecText.Location = new System.Drawing.Point(18, 118);
            this.lblSecText.Name = "lblSecText";
            this.lblSecText.Size = new System.Drawing.Size(248, 50);
            this.lblSecText.Text = "Store only BCrypt password hashes in MongoDB. Each password uses a unique salt.";
            //
            // lblRoles
            //
            this.lblRoles.AutoSize = true;
            this.lblRoles.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblRoles.ForeColor = System.Drawing.Color.FromArgb(255, 213, 74);
            this.lblRoles.Location = new System.Drawing.Point(18, 182);
            this.lblRoles.Name = "lblRoles";
            this.lblRoles.Text = "Student · Registrar · Admin";
            //
            // lblRolesText
            //
            this.lblRolesText.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblRolesText.ForeColor = System.Drawing.Color.White;
            this.lblRolesText.Location = new System.Drawing.Point(18, 206);
            this.lblRolesText.Name = "lblRolesText";
            this.lblRolesText.Size = new System.Drawing.Size(248, 44);
            this.lblRolesText.Text = "Limit access by role. Password resets replace the hash, not expose passwords.";
            //
            // AdministrationControl
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(242, 245, 250);
            this.Controls.Add(this.pnlSecurity);
            this.Controls.Add(this.pnlDocuments);
            this.Controls.Add(this.pnlUsers);
            this.Controls.Add(this.pnlStudents);
            this.Controls.Add(this.lblSub);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.lblTag);
            this.Name = "AdministrationControl";
            this.Size = new System.Drawing.Size(970, 704);
            this.Load += new System.EventHandler(this.AdministrationControl_Load);
            this.pnlStudents.ResumeLayout(false);
            this.pnlStudents.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).EndInit();
            this.pnlUsers.ResumeLayout(false);
            this.pnlUsers.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.pnlDocuments.ResumeLayout(false);
            this.pnlDocuments.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDocuments)).EndInit();
            this.pnlSecurity.ResumeLayout(false);
            this.pnlSecurity.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTag;
        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Panel pnlStudents;
        private System.Windows.Forms.Label lblStudentsTitle;
        private System.Windows.Forms.Label lblStudentsCount;
        private System.Windows.Forms.Button btnAddStudent;
        private System.Windows.Forms.TextBox txtSearchStudent;
        private System.Windows.Forms.DataGridView dgvStudents;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSNumber;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSProgram;
        private System.Windows.Forms.DataGridViewButtonColumn colSView;
        private System.Windows.Forms.DataGridViewButtonColumn colSEdit;
        private System.Windows.Forms.DataGridViewButtonColumn colSDelete;
        private System.Windows.Forms.Panel pnlUsers;
        private System.Windows.Forms.Label lblUsersTitle;
        private System.Windows.Forms.Label lblUsersSub;
        private System.Windows.Forms.Button btnAddUser;
        private System.Windows.Forms.ComboBox cboRoleFilter;
        private System.Windows.Forms.DataGridView dgvUsers;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colULogin;
        private System.Windows.Forms.DataGridViewTextBoxColumn colURole;
        private System.Windows.Forms.DataGridViewButtonColumn colUView;
        private System.Windows.Forms.DataGridViewButtonColumn colUEdit;
        private System.Windows.Forms.DataGridViewButtonColumn colUDelete;
        private System.Windows.Forms.Panel pnlDocuments;
        private System.Windows.Forms.Label lblDocsTitle;
        private System.Windows.Forms.Label lblDocsSub;
        private System.Windows.Forms.Button btnAddDocument;
        private System.Windows.Forms.DataGridView dgvDocuments;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDBase;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDRush;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDAvailable;
        private System.Windows.Forms.DataGridViewButtonColumn colDView;
        private System.Windows.Forms.DataGridViewButtonColumn colDEdit;
        private System.Windows.Forms.DataGridViewButtonColumn colDDelete;
        private System.Windows.Forms.Label lblFeeNote;
        private System.Windows.Forms.Panel pnlSecurity;
        private System.Windows.Forms.Label lblSecTitle;
        private System.Windows.Forms.Label lblBCrypt;
        private System.Windows.Forms.Label lblMongo;
        private System.Windows.Forms.Label lblSecHead;
        private System.Windows.Forms.Label lblSecText;
        private System.Windows.Forms.Label lblRoles;
        private System.Windows.Forms.Label lblRolesText;
    }
}