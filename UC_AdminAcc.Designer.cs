namespace EDP_FINAL_PROJECT
{
    partial class UC_AdminAcc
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
            pnlAdminAcc = new Panel();
            flpAdminList = new FlowLayoutPanel();
            pnlHeaderAdAcc = new Panel();
            lblDate = new Label();
            lblRole = new Label();
            lblAcc = new Label();
            btnAddAdmin = new Button();
            lblAdminAcc = new Label();
            pnlAddAdminDrawer = new Panel();
            cbAdminRole = new ComboBox();
            lblAccRole = new Label();
            btnCancel = new Button();
            btnCreateAcc = new Button();
            btnx = new Button();
            txtAdminPassword = new TextBox();
            txtAdminUsername = new TextBox();
            txtAdminname = new TextBox();
            lblPassword = new Label();
            lblUserName = new Label();
            lblFullName = new Label();
            lblAddAdminAcc = new Label();
            lnlNewAcc = new Label();
            pnlAdminAcc.SuspendLayout();
            pnlHeaderAdAcc.SuspendLayout();
            pnlAddAdminDrawer.SuspendLayout();
            SuspendLayout();
            // 
            // pnlAdminAcc
            // 
            pnlAdminAcc.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlAdminAcc.BackColor = Color.White;
            pnlAdminAcc.Controls.Add(flpAdminList);
            pnlAdminAcc.Controls.Add(pnlHeaderAdAcc);
            pnlAdminAcc.Controls.Add(btnAddAdmin);
            pnlAdminAcc.Controls.Add(lblAdminAcc);
            pnlAdminAcc.Location = new Point(16, 15);
            pnlAdminAcc.Name = "pnlAdminAcc";
            pnlAdminAcc.Size = new Size(963, 520);
            pnlAdminAcc.TabIndex = 0;
            pnlAdminAcc.Paint += pnlAdminAcc_Paint;
            // 
            // flpAdminList
            // 
            flpAdminList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flpAdminList.AutoScroll = true;
            flpAdminList.FlowDirection = FlowDirection.TopDown;
            flpAdminList.Location = new Point(30, 119);
            flpAdminList.Name = "flpAdminList";
            flpAdminList.Size = new Size(903, 388);
            flpAdminList.TabIndex = 3;
            flpAdminList.WrapContents = false;
            // 
            // pnlHeaderAdAcc
            // 
            pnlHeaderAdAcc.BackColor = Color.DarkGreen;
            pnlHeaderAdAcc.Controls.Add(lblDate);
            pnlHeaderAdAcc.Controls.Add(lblRole);
            pnlHeaderAdAcc.Controls.Add(lblAcc);
            pnlHeaderAdAcc.Location = new Point(28, 66);
            pnlHeaderAdAcc.Name = "pnlHeaderAdAcc";
            pnlHeaderAdAcc.Size = new Size(905, 41);
            pnlHeaderAdAcc.TabIndex = 2;
            pnlHeaderAdAcc.Paint += pnlHeaderAdAcc_Paint;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.ForeColor = Color.White;
            lblDate.Location = new Point(688, 11);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(90, 20);
            lblDate.TabIndex = 2;
            lblDate.Text = "Date Added";
            lblDate.Click += label1_Click;
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.ForeColor = Color.White;
            lblRole.Location = new Point(410, 11);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(39, 20);
            lblRole.TabIndex = 1;
            lblRole.Text = "Role";
            lblRole.Click += lblRole_Click;
            // 
            // lblAcc
            // 
            lblAcc.AutoSize = true;
            lblAcc.ForeColor = Color.White;
            lblAcc.Location = new Point(26, 11);
            lblAcc.Name = "lblAcc";
            lblAcc.Size = new Size(67, 20);
            lblAcc.TabIndex = 0;
            lblAcc.Text = "Account ";
            lblAcc.Click += lblAcc_Click;
            // 
            // btnAddAdmin
            // 
            btnAddAdmin.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddAdmin.Location = new Point(825, 16);
            btnAddAdmin.Name = "btnAddAdmin";
            btnAddAdmin.Size = new Size(108, 29);
            btnAddAdmin.TabIndex = 1;
            btnAddAdmin.Text = "Add Admin ";
            btnAddAdmin.UseVisualStyleBackColor = true;
            btnAddAdmin.Click += btnAddAdmin_Click;
            // 
            // lblAdminAcc
            // 
            lblAdminAcc.AutoSize = true;
            lblAdminAcc.Location = new Point(19, 26);
            lblAdminAcc.Name = "lblAdminAcc";
            lblAdminAcc.Size = new Size(121, 20);
            lblAdminAcc.TabIndex = 0;
            lblAdminAcc.Text = "Admin Accounts ";
            lblAdminAcc.Click += lblAdminAcc_Click;
            // 
            // pnlAddAdminDrawer
            // 
            pnlAddAdminDrawer.Controls.Add(cbAdminRole);
            pnlAddAdminDrawer.Controls.Add(lblAccRole);
            pnlAddAdminDrawer.Controls.Add(btnCancel);
            pnlAddAdminDrawer.Controls.Add(btnCreateAcc);
            pnlAddAdminDrawer.Controls.Add(btnx);
            pnlAddAdminDrawer.Controls.Add(txtAdminPassword);
            pnlAddAdminDrawer.Controls.Add(txtAdminUsername);
            pnlAddAdminDrawer.Controls.Add(txtAdminname);
            pnlAddAdminDrawer.Controls.Add(lblPassword);
            pnlAddAdminDrawer.Controls.Add(lblUserName);
            pnlAddAdminDrawer.Controls.Add(lblFullName);
            pnlAddAdminDrawer.Controls.Add(lblAddAdminAcc);
            pnlAddAdminDrawer.Controls.Add(lnlNewAcc);
            pnlAddAdminDrawer.Dock = DockStyle.Right;
            pnlAddAdminDrawer.Location = new Point(691, 0);
            pnlAddAdminDrawer.Name = "pnlAddAdminDrawer";
            pnlAddAdminDrawer.Size = new Size(303, 552);
            pnlAddAdminDrawer.TabIndex = 1;
            pnlAddAdminDrawer.Visible = false;
            // 
            // cbAdminRole
            // 
            cbAdminRole.FormattingEnabled = true;
            cbAdminRole.Location = new Point(23, 433);
            cbAdminRole.Name = "cbAdminRole";
            cbAdminRole.Size = new Size(261, 28);
            cbAdminRole.TabIndex = 12;
            // 
            // lblAccRole
            // 
            lblAccRole.AutoSize = true;
            lblAccRole.Location = new Point(18, 397);
            lblAccRole.Name = "lblAccRole";
            lblAccRole.Size = new Size(39, 20);
            lblAccRole.TabIndex = 11;
            lblAccRole.Text = "Role";
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.Location = new Point(169, 494);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(116, 29);
            btnCancel.TabIndex = 10;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnCreateAcc
            // 
            btnCreateAcc.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCreateAcc.Location = new Point(18, 494);
            btnCreateAcc.Name = "btnCreateAcc";
            btnCreateAcc.Size = new Size(141, 29);
            btnCreateAcc.TabIndex = 9;
            btnCreateAcc.Text = "Create Account ";
            btnCreateAcc.UseVisualStyleBackColor = true;
            btnCreateAcc.Click += btnCreateAcc_Click_1;
            // 
            // btnx
            // 
            btnx.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnx.Location = new Point(255, 6);
            btnx.Name = "btnx";
            btnx.Size = new Size(45, 29);
            btnx.TabIndex = 8;
            btnx.Text = "x";
            btnx.UseVisualStyleBackColor = true;
            btnx.Click += btnx_Click;
            // 
            // txtAdminPassword
            // 
            txtAdminPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtAdminPassword.Location = new Point(18, 350);
            txtAdminPassword.Name = "txtAdminPassword";
            txtAdminPassword.Size = new Size(268, 27);
            txtAdminPassword.TabIndex = 7;
            // 
            // txtAdminUsername
            // 
            txtAdminUsername.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtAdminUsername.Location = new Point(17, 262);
            txtAdminUsername.Name = "txtAdminUsername";
            txtAdminUsername.Size = new Size(268, 27);
            txtAdminUsername.TabIndex = 6;
            // 
            // txtAdminname
            // 
            txtAdminname.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtAdminname.Location = new Point(18, 163);
            txtAdminname.Name = "txtAdminname";
            txtAdminname.Size = new Size(268, 27);
            txtAdminname.TabIndex = 5;
            txtAdminname.TextChanged += txtAdminname_TextChanged;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(12, 309);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(70, 20);
            lblPassword.TabIndex = 4;
            lblPassword.Text = "Password";
            // 
            // lblUserName
            // 
            lblUserName.AutoSize = true;
            lblUserName.Location = new Point(12, 220);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(75, 20);
            lblUserName.TabIndex = 3;
            lblUserName.Text = "Username";
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Location = new Point(12, 124);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(73, 20);
            lblFullName.TabIndex = 2;
            lblFullName.Text = "Full name";
            // 
            // lblAddAdminAcc
            // 
            lblAddAdminAcc.AutoSize = true;
            lblAddAdminAcc.Location = new Point(12, 71);
            lblAddAdminAcc.Name = "lblAddAdminAcc";
            lblAddAdminAcc.Size = new Size(147, 20);
            lblAddAdminAcc.TabIndex = 1;
            lblAddAdminAcc.Text = "Add Admin Account ";
            // 
            // lnlNewAcc
            // 
            lnlNewAcc.AutoSize = true;
            lnlNewAcc.Location = new Point(12, 15);
            lnlNewAcc.Name = "lnlNewAcc";
            lnlNewAcc.Size = new Size(101, 20);
            lnlNewAcc.TabIndex = 0;
            lnlNewAcc.Text = "New Account ";
            // 
            // UC_AdminAcc
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(199, 232, 179);
            Controls.Add(pnlAddAdminDrawer);
            Controls.Add(pnlAdminAcc);
            Name = "UC_AdminAcc";
            Size = new Size(994, 552);
            pnlAdminAcc.ResumeLayout(false);
            pnlAdminAcc.PerformLayout();
            pnlHeaderAdAcc.ResumeLayout(false);
            pnlHeaderAdAcc.PerformLayout();
            pnlAddAdminDrawer.ResumeLayout(false);
            pnlAddAdminDrawer.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlAdminAcc;
        private Button btnAddAdmin;
        private Label lblAdminAcc;
        private Panel pnlHeaderAdAcc;
        private Label lblAcc;
        private Label lblRole;
        private Label lblDate;
        private FlowLayoutPanel flpAdminList;
        private Panel pnlAddAdminDrawer;
        private Label lblFullName;
        private Label lblAddAdminAcc;
        private Label lnlNewAcc;
        private Button btnCancel;
        private Button btnCreateAcc;
        private Button btnx;
        private TextBox txtAdminPassword;
        private TextBox txtAdminUsername;
        private TextBox txtAdminname;
        private Label lblPassword;
        private Label lblUserName;
        private ComboBox cbAdminRole;
        private Label lblAccRole;
    }
}
