namespace STIERegistrar.Forms
{
    partial class StudentEditForm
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblNumber = new System.Windows.Forms.Label();
            this.txtStudentNumber = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblProgram = new System.Windows.Forms.Label();
            this.cboProgram = new System.Windows.Forms.ComboBox();
            this.lblYear = new System.Windows.Forms.Label();
            this.nudYearLevel = new System.Windows.Forms.NumericUpDown();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudYearLevel)).BeginInit();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(20, 40, 75);
            this.lblTitle.Location = new System.Drawing.Point(24, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Add student";
            //
            // lblNumber
            //
            this.lblNumber.AutoSize = true;
            this.lblNumber.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblNumber.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblNumber.Location = new System.Drawing.Point(26, 66);
            this.lblNumber.Name = "lblNumber";
            this.lblNumber.Text = "Student number (example: 02000394483)";
            //
            // txtStudentNumber
            //
            this.txtStudentNumber.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtStudentNumber.Location = new System.Drawing.Point(26, 86);
            this.txtStudentNumber.MaxLength = 11;
            this.txtStudentNumber.Name = "txtStudentNumber";
            this.txtStudentNumber.Size = new System.Drawing.Size(380, 25);
            this.txtStudentNumber.TabIndex = 0;
            //
            // lblName
            //
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblName.Location = new System.Drawing.Point(26, 126);
            this.lblName.Name = "lblName";
            this.lblName.Text = "Full name";
            //
            // txtFullName
            //
            this.txtFullName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtFullName.Location = new System.Drawing.Point(26, 146);
            this.txtFullName.MaxLength = 100;
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(380, 25);
            this.txtFullName.TabIndex = 1;
            //
            // lblProgram
            //
            this.lblProgram.AutoSize = true;
            this.lblProgram.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblProgram.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblProgram.Location = new System.Drawing.Point(26, 186);
            this.lblProgram.Name = "lblProgram";
            this.lblProgram.Text = "Program";
            //
            // cboProgram
            //
            this.cboProgram.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            this.cboProgram.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboProgram.Items.AddRange(new object[] { "BSIT", "BSBA", "BSCS", "BSHM", "BSTM", "BSCpE" });
            this.cboProgram.Location = new System.Drawing.Point(26, 206);
            this.cboProgram.MaxLength = 20;
            this.cboProgram.Name = "cboProgram";
            this.cboProgram.Size = new System.Drawing.Size(250, 25);
            this.cboProgram.TabIndex = 2;
            //
            // lblYear
            //
            this.lblYear.AutoSize = true;
            this.lblYear.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblYear.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblYear.Location = new System.Drawing.Point(300, 186);
            this.lblYear.Name = "lblYear";
            this.lblYear.Text = "Year level";
            //
            // nudYearLevel
            //
            this.nudYearLevel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nudYearLevel.Location = new System.Drawing.Point(300, 206);
            this.nudYearLevel.Maximum = new decimal(new int[] { 6, 0, 0, 0 });
            this.nudYearLevel.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudYearLevel.Name = "nudYearLevel";
            this.nudYearLevel.Size = new System.Drawing.Size(106, 25);
            this.nudYearLevel.TabIndex = 3;
            this.nudYearLevel.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // lblEmail
            //
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblEmail.Location = new System.Drawing.Point(26, 246);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Text = "Email";
            //
            // txtEmail
            //
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtEmail.Location = new System.Drawing.Point(26, 266);
            this.txtEmail.MaxLength = 100;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(380, 25);
            this.txtEmail.TabIndex = 4;
            //
            // btnSave
            //
            this.btnSave.Location = new System.Drawing.Point(176, 324);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(110, 38);
            this.btnSave.TabIndex = 5;
            this.btnSave.Text = "Save";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // btnCancel
            //
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(296, 324);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(110, 38);
            this.btnCancel.TabIndex = 6;
            this.btnCancel.Text = "Cancel";
            //
            // StudentEditForm
            //
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(432, 382);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.nudYearLevel);
            this.Controls.Add(this.lblYear);
            this.Controls.Add(this.cboProgram);
            this.Controls.Add(this.lblProgram);
            this.Controls.Add(this.txtFullName);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtStudentNumber);
            this.Controls.Add(this.lblNumber);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "StudentEditForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "STI E-Registrar - Student";
            ((System.ComponentModel.ISupportInitialize)(this.nudYearLevel)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblNumber;
        private System.Windows.Forms.TextBox txtStudentNumber;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblProgram;
        private System.Windows.Forms.ComboBox cboProgram;
        private System.Windows.Forms.Label lblYear;
        private System.Windows.Forms.NumericUpDown nudYearLevel;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}