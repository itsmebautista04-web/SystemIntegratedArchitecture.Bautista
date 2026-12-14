namespace EDP_FINAL_PROJECT
{
    partial class UC_StudentAcc
    {
        private System.ComponentModel.IContainer components = null;

       
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlStudentAccDrawer = new Panel();
            flpStudentList = new FlowLayoutPanel();
            PnlHeaderStudentAcc = new Panel();
            lblDateAdd = new Label();
            lblCreatedby = new Label();
            lblCourse = new Label();
            lblStudAcc = new Label();
            btnAddStudent = new Button();
            lblStudentAcc = new Label();
            pnlstudentDrawer = new Panel();
            btnCancel = new Button();
            btnCreateAcc = new Button();
            btnx = new Button();
            txtPassword = new TextBox();
            txtCourseYear = new TextBox();
            txtStudentId = new TextBox();
            txtFullname = new TextBox();
            lblPassword = new Label();
            lblCourseYear = new Label();
            lblStudentId = new Label();
            lblsStudentFullname = new Label();
            lblAddStudentAcc = new Label();
            lblNewAcc = new Label();
            label1 = new Label();
            pnlStudentAccDrawer.SuspendLayout();
            PnlHeaderStudentAcc.SuspendLayout();
            pnlstudentDrawer.SuspendLayout();
            SuspendLayout();
            // 
            // pnlStudentAccDrawer
            // 
            pnlStudentAccDrawer.BackColor = Color.White;
            pnlStudentAccDrawer.Controls.Add(label1);
            pnlStudentAccDrawer.Controls.Add(flpStudentList);
            pnlStudentAccDrawer.Controls.Add(PnlHeaderStudentAcc);
            pnlStudentAccDrawer.Controls.Add(btnAddStudent);
            pnlStudentAccDrawer.Controls.Add(lblStudentAcc);
            pnlStudentAccDrawer.Location = new Point(18, 14);
            pnlStudentAccDrawer.Name = "pnlStudentAccDrawer";
            pnlStudentAccDrawer.Size = new Size(963, 520);
            pnlStudentAccDrawer.TabIndex = 0;
            pnlStudentAccDrawer.Paint += pnlStudentAccDrawer_Paint;
            // 
            // flpStudentList
            // 
            flpStudentList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flpStudentList.AutoScroll = true;
            flpStudentList.FlowDirection = FlowDirection.TopDown;
            flpStudentList.Location = new Point(23, 108);
            flpStudentList.Name = "flpStudentList";
            flpStudentList.Size = new Size(903, 388);
            flpStudentList.TabIndex = 3;
            flpStudentList.WrapContents = false;
            flpStudentList.Paint += flowLayoutPanel1_Paint;
            // 
            // PnlHeaderStudentAcc
            // 
            PnlHeaderStudentAcc.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            PnlHeaderStudentAcc.BackColor = Color.DarkGreen;
            PnlHeaderStudentAcc.Controls.Add(lblDateAdd);
            PnlHeaderStudentAcc.Controls.Add(lblCreatedby);
            PnlHeaderStudentAcc.Controls.Add(lblCourse);
            PnlHeaderStudentAcc.Controls.Add(lblStudAcc);
            PnlHeaderStudentAcc.Location = new Point(21, 61);
            PnlHeaderStudentAcc.Name = "PnlHeaderStudentAcc";
            PnlHeaderStudentAcc.Size = new Size(905, 41);
            PnlHeaderStudentAcc.TabIndex = 2;
            PnlHeaderStudentAcc.Paint += PnlHeaderStudentAcc_Paint;
            // 
            // lblDateAdd
            // 
            lblDateAdd.AutoSize = true;
            lblDateAdd.ForeColor = Color.White;
            lblDateAdd.Location = new Point(726, 9);
            lblDateAdd.Name = "lblDateAdd";
            lblDateAdd.Size = new Size(90, 20);
            lblDateAdd.TabIndex = 4;
            lblDateAdd.Text = "Date Added";
            lblDateAdd.Click += lblDateAdd_Click;
            // 
            // lblCreatedby
            // 
            lblCreatedby.AutoSize = true;
            lblCreatedby.ForeColor = Color.White;
            lblCreatedby.Location = new Point(512, 9);
            lblCreatedby.Name = "lblCreatedby";
            lblCreatedby.Size = new Size(81, 20);
            lblCreatedby.TabIndex = 3;
            lblCreatedby.Text = "Created by";
            // 
            // lblCourse
            // 
            lblCourse.AutoSize = true;
            lblCourse.ForeColor = Color.White;
            lblCourse.Location = new Point(258, 9);
            lblCourse.Name = "lblCourse";
            lblCourse.Size = new Size(94, 20);
            lblCourse.TabIndex = 2;
            lblCourse.Text = "Course & Year ";
            // 
            // lblStudAcc
            // 
            lblStudAcc.AutoSize = true;
            lblStudAcc.ForeColor = Color.White;
            lblStudAcc.Location = new Point(13, 9);
            lblStudAcc.Name = "lblStudAcc";
            lblStudAcc.Size = new Size(124, 20);
            lblStudAcc.TabIndex = 1;
            lblStudAcc.Text = "Student Accounts";
            // 
            // btnAddStudent
            // 
            btnAddStudent.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddStudent.Location = new Point(829, 26);
            btnAddStudent.Name = "btnAddStudent";
            btnAddStudent.Size = new Size(105, 29);
            btnAddStudent.TabIndex = 1;
            btnAddStudent.Text = "Add Student";
            btnAddStudent.UseVisualStyleBackColor = true;
            btnAddStudent.Click += btnAddStudent_Click;
            // 
            // lblStudentAcc
            // 
            lblStudentAcc.AutoSize = true;
            lblStudentAcc.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblStudentAcc.ForeColor = Color.Black;
            lblStudentAcc.Location = new Point(18, 22);
            lblStudentAcc.Name = "lblStudentAcc";
            lblStudentAcc.Size = new Size(79, 23);
            lblStudentAcc.TabIndex = 0;
            lblStudentAcc.Text = "Student ";
            lblStudentAcc.Click += lblStudentAcc_Click;
            // 
            // pnlstudentDrawer
            // 
            pnlstudentDrawer.Controls.Add(btnCancel);
            pnlstudentDrawer.Controls.Add(btnCreateAcc);
            pnlstudentDrawer.Controls.Add(btnx);
            pnlstudentDrawer.Controls.Add(txtPassword);
            pnlstudentDrawer.Controls.Add(txtCourseYear);
            pnlstudentDrawer.Controls.Add(txtStudentId);
            pnlstudentDrawer.Controls.Add(txtFullname);
            pnlstudentDrawer.Controls.Add(lblPassword);
            pnlstudentDrawer.Controls.Add(lblCourseYear);
            pnlstudentDrawer.Controls.Add(lblStudentId);
            pnlstudentDrawer.Controls.Add(lblsStudentFullname);
            pnlstudentDrawer.Controls.Add(lblAddStudentAcc);
            pnlstudentDrawer.Controls.Add(lblNewAcc);
            pnlstudentDrawer.Dock = DockStyle.Right;
            pnlstudentDrawer.Location = new Point(691, 0);
            pnlstudentDrawer.Name = "pnlstudentDrawer";
            pnlstudentDrawer.Size = new Size(303, 552);
            pnlstudentDrawer.TabIndex = 1;
            pnlstudentDrawer.Paint += pnlstudentDrawer_Paint;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCancel.Location = new Point(176, 481);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(111, 29);
            btnCancel.TabIndex = 12;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnCreateAcc
            // 
            btnCreateAcc.Location = new Point(16, 481);
            btnCreateAcc.Name = "btnCreateAcc";
            btnCreateAcc.Size = new Size(134, 29);
            btnCreateAcc.TabIndex = 11;
            btnCreateAcc.Text = "Create Account";
            btnCreateAcc.UseVisualStyleBackColor = true;
            btnCreateAcc.Click += btnCreateAcc_Click;
            // 
            // btnx
            // 
            btnx.Location = new Point(243, 13);
            btnx.Name = "btnx";
            btnx.Size = new Size(47, 29);
            btnx.TabIndex = 10;
            btnx.Text = "x";
            btnx.UseVisualStyleBackColor = true;
            btnx.Click += btnx_Click_1;
            // 
            // txtPassword
            // 
            txtPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPassword.Location = new Point(16, 380);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(274, 27);
            txtPassword.TabIndex = 9;
            // 
            // txtCourseYear
            // 
            txtCourseYear.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtCourseYear.Location = new Point(16, 307);
            txtCourseYear.Name = "txtCourseYear";
            txtCourseYear.Size = new Size(274, 27);
            txtCourseYear.TabIndex = 8;
            txtCourseYear.TextChanged += txtCourseYear_Click;
            // 
            // txtStudentId
            // 
            txtStudentId.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtStudentId.Location = new Point(16, 232);
            txtStudentId.Name = "txtStudentId";
            txtStudentId.Size = new Size(274, 27);
            txtStudentId.TabIndex = 7;
            txtStudentId.TextChanged += txtStudentId_TextChanged;
            // 
            // txtFullname
            // 
            txtFullname.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtFullname.Location = new Point(16, 159);
            txtFullname.Name = "txtFullname";
            txtFullname.Size = new Size(274, 27);
            txtFullname.TabIndex = 6;
            txtFullname.TextChanged += txtFullname_TextChanged;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblPassword.Location = new Point(16, 357);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(85, 23);
            lblPassword.TabIndex = 5;
            lblPassword.Text = "Password";
            // 
            // lblCourseYear
            // 
            lblCourseYear.AutoSize = true;
            lblCourseYear.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblCourseYear.Location = new Point(13, 284);
            lblCourseYear.Name = "lblCourseYear";
            lblCourseYear.Size = new Size(107, 23);
            lblCourseYear.TabIndex = 4;
            lblCourseYear.Text = "Course & Year";
            lblCourseYear.Click += label1_Click;
            // 
            // lblStudentId
            // 
            lblStudentId.AutoSize = true;
            lblStudentId.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblStudentId.Location = new Point(16, 209);
            lblStudentId.Name = "lblStudentId";
            lblStudentId.Size = new Size(95, 23);
            lblStudentId.TabIndex = 3;
            lblStudentId.Text = "Student Id";
            // 
            // lblsStudentFullname
            // 
            lblsStudentFullname.AutoSize = true;
            lblsStudentFullname.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblsStudentFullname.Location = new Point(13, 136);
            lblsStudentFullname.Name = "lblsStudentFullname";
            lblsStudentFullname.Size = new Size(83, 23);
            lblsStudentFullname.TabIndex = 2;
            lblsStudentFullname.Text = "Fullname";
            // 
            // lblAddStudentAcc
            // 
            lblAddStudentAcc.AutoSize = true;
            lblAddStudentAcc.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblAddStudentAcc.Location = new Point(13, 75);
            lblAddStudentAcc.Name = "lblAddStudentAcc";
            lblAddStudentAcc.Size = new Size(188, 23);
            lblAddStudentAcc.TabIndex = 1;
            lblAddStudentAcc.Text = "Add Student Account ";
            // 
            // lblNewAcc
            // 
            lblNewAcc.AutoSize = true;
            lblNewAcc.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblNewAcc.Location = new Point(13, 17);
            lblNewAcc.Name = "lblNewAcc";
            lblNewAcc.Size = new Size(121, 23);
            lblNewAcc.TabIndex = 0;
            lblNewAcc.Text = "New Account ";
            lblNewAcc.Click += lblNewAcc_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label1.Location = new Point(86, 22);
            label1.Name = "label1";
            label1.Size = new Size(82, 23);
            label1.TabIndex = 4;
            label1.Text = "Accounts";
            label1.Click += label1_Click_1;
            // 
            // UC_StudentAcc
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(199, 232, 179);
            Controls.Add(pnlstudentDrawer);
            Controls.Add(pnlStudentAccDrawer);
            Name = "UC_StudentAcc";
            Size = new Size(994, 552);
            pnlStudentAccDrawer.ResumeLayout(false);
            pnlStudentAccDrawer.PerformLayout();
            PnlHeaderStudentAcc.ResumeLayout(false);
            PnlHeaderStudentAcc.PerformLayout();
            pnlstudentDrawer.ResumeLayout(false);
            pnlstudentDrawer.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlStudentAccDrawer;
        private Label lblStudentAcc;
        private Panel PnlHeaderStudentAcc;
        private Button btnAddStudent;
        private FlowLayoutPanel flpStudentList;
        private Label lblCourse;
        private Label lblStudAcc;
        private Label lblDateAdd;
        private Label lblCreatedby;
        private Panel pnlstudentDrawer;
        private Label lblNewAcc;
        private Label lblAddStudentAcc;
        private Label lblCourseYear;
        private Label lblStudentId;
        private Label lblsStudentFullname;
        private TextBox txtFullname;
        private Label lblPassword;
        private TextBox txtCourseYear;
        private TextBox txtStudentId;
        private TextBox txtPassword;
        private Button btnx;
        private Button btnCancel;
        private Button btnCreateAcc;
        private Label label1;
    }
}
