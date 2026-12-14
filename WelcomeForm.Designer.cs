namespace EDP_FINAL_PROJECT
{
    partial class WelcomeForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WelcomeForm));
            PanelSideBar = new Panel();
            btnHistory = new Button();
            btnLogout = new Button();
            btnStudentAcc = new Button();
            btnAdminAcc = new Button();
            btnCalendar = new Button();
            btnAnnouncement = new Button();
            btnDashboard = new Button();
            label2 = new Label();
            label1 = new Label();
            PnlHeader = new Panel();
            lblWelcome = new Label();
            LblPageTitle = new Label();
            pnlContent = new Panel();
            PanelSideBar.SuspendLayout();
            PnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // PanelSideBar
            // 
            PanelSideBar.BackColor = Color.FromArgb(6, 55, 29);
            PanelSideBar.Controls.Add(btnHistory);
            PanelSideBar.Controls.Add(btnLogout);
            PanelSideBar.Controls.Add(btnStudentAcc);
            PanelSideBar.Controls.Add(btnAdminAcc);
            PanelSideBar.Controls.Add(btnCalendar);
            PanelSideBar.Controls.Add(btnAnnouncement);
            PanelSideBar.Controls.Add(btnDashboard);
            PanelSideBar.Controls.Add(label2);
            PanelSideBar.Controls.Add(label1);
            PanelSideBar.Dock = DockStyle.Left;
            PanelSideBar.Location = new Point(0, 0);
            PanelSideBar.Name = "PanelSideBar";
            PanelSideBar.Size = new Size(266, 677);
            PanelSideBar.TabIndex = 0;
            PanelSideBar.Paint += PanelSideBar_Paint;
            // 
            // btnHistory
            // 
            btnHistory.FlatAppearance.BorderSize = 0;
            btnHistory.FlatStyle = FlatStyle.Flat;
            btnHistory.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnHistory.ForeColor = Color.White;
            btnHistory.Location = new Point(27, 408);
            btnHistory.Name = "btnHistory";
            btnHistory.Size = new Size(203, 29);
            btnHistory.TabIndex = 9;
            btnHistory.Text = "History";
            btnHistory.TextAlign = ContentAlignment.MiddleLeft;
            btnHistory.UseVisualStyleBackColor = true;
            btnHistory.Click += btnHistory_Click;
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(27, 575);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(203, 29);
            btnLogout.TabIndex = 8;
            btnLogout.Text = "Logout";
            btnLogout.TextAlign = ContentAlignment.MiddleLeft;
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnStudentAcc
            // 
            btnStudentAcc.FlatAppearance.BorderSize = 0;
            btnStudentAcc.FlatStyle = FlatStyle.Flat;
            btnStudentAcc.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnStudentAcc.ForeColor = Color.White;
            btnStudentAcc.Location = new Point(27, 356);
            btnStudentAcc.Name = "btnStudentAcc";
            btnStudentAcc.Size = new Size(203, 29);
            btnStudentAcc.TabIndex = 7;
            btnStudentAcc.Text = "Students Account";
            btnStudentAcc.TextAlign = ContentAlignment.MiddleLeft;
            btnStudentAcc.UseVisualStyleBackColor = true;
            btnStudentAcc.Click += btnStudentAcc_Click;
            // 
            // btnAdminAcc
            // 
            btnAdminAcc.FlatAppearance.BorderSize = 0;
            btnAdminAcc.FlatStyle = FlatStyle.Flat;
            btnAdminAcc.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnAdminAcc.ForeColor = Color.White;
            btnAdminAcc.Location = new Point(27, 297);
            btnAdminAcc.Name = "btnAdminAcc";
            btnAdminAcc.Size = new Size(203, 29);
            btnAdminAcc.TabIndex = 6;
            btnAdminAcc.Text = "Admin Accounts";
            btnAdminAcc.TextAlign = ContentAlignment.MiddleLeft;
            btnAdminAcc.UseVisualStyleBackColor = true;
            btnAdminAcc.Click += button4_Click;
            // 
            // btnCalendar
            // 
            btnCalendar.FlatAppearance.BorderSize = 0;
            btnCalendar.FlatStyle = FlatStyle.Flat;
            btnCalendar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCalendar.ForeColor = Color.White;
            btnCalendar.Location = new Point(27, 242);
            btnCalendar.Name = "btnCalendar";
            btnCalendar.Size = new Size(203, 29);
            btnCalendar.TabIndex = 5;
            btnCalendar.Text = "Calendar";
            btnCalendar.TextAlign = ContentAlignment.MiddleLeft;
            btnCalendar.UseVisualStyleBackColor = true;
            btnCalendar.Click += btnCalendar_Click;
            // 
            // btnAnnouncement
            // 
            btnAnnouncement.FlatAppearance.BorderSize = 0;
            btnAnnouncement.FlatStyle = FlatStyle.Flat;
            btnAnnouncement.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAnnouncement.ForeColor = Color.White;
            btnAnnouncement.Location = new Point(27, 176);
            btnAnnouncement.Name = "btnAnnouncement";
            btnAnnouncement.Size = new Size(203, 51);
            btnAnnouncement.TabIndex = 4;
            btnAnnouncement.Text = "Announcement";
            btnAnnouncement.TextAlign = ContentAlignment.MiddleLeft;
            btnAnnouncement.UseVisualStyleBackColor = true;
            btnAnnouncement.Click += btnAnnouncement_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(27, 141);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(203, 29);
            btnDashboard.TabIndex = 3;
            btnDashboard.Text = "Dashboard";
            btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashboard.UseVisualStyleBackColor = true;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Coral;
            label2.Location = new Point(136, 23);
            label2.Name = "label2";
            label2.Size = new Size(76, 28);
            label2.TabIndex = 2;
            label2.Text = "TRACK";
            label2.Click += label2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(50, 23);
            label1.Name = "label1";
            label1.Size = new Size(94, 28);
            label1.TabIndex = 1;
            label1.Text = "CAMPUS";
            label1.Click += label1_Click;
            // 
            // PnlHeader
            // 
            PnlHeader.BackColor = Color.FromArgb(199, 232, 179);
            PnlHeader.Controls.Add(lblWelcome);
            PnlHeader.Controls.Add(LblPageTitle);
            PnlHeader.Dock = DockStyle.Top;
            PnlHeader.Location = new Point(266, 0);
            PnlHeader.Name = "PnlHeader";
            PnlHeader.Size = new Size(994, 125);
            PnlHeader.TabIndex = 1;
            // 
            // lblWelcome
            // 
            lblWelcome.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblWelcome.AutoSize = true;
            lblWelcome.Location = new Point(799, 46);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(164, 20);
            lblWelcome.TabIndex = 1;
            lblWelcome.Text = "Welcome, Super Admin";
            // 
            // LblPageTitle
            // 
            LblPageTitle.AutoSize = true;
            LblPageTitle.Location = new Point(17, 50);
            LblPageTitle.Name = "LblPageTitle";
            LblPageTitle.Size = new Size(172, 20);
            LblPageTitle.TabIndex = 0;
            LblPageTitle.Text = "Super Admin Dashboard";
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(199, 232, 179);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(266, 125);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(994, 552);
            pnlContent.TabIndex = 0;
            // 
            // WelcomeForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1260, 677);
            Controls.Add(pnlContent);
            Controls.Add(PnlHeader);
            Controls.Add(PanelSideBar);
            DoubleBuffered = true;
            Name = "WelcomeForm";
            Text = "WelcomeForm";
            Load += WelcomeForm_Load;
            PanelSideBar.ResumeLayout(false);
            PanelSideBar.PerformLayout();
            PnlHeader.ResumeLayout(false);
            PnlHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel PanelSideBar;
        private Label label1;
        private Panel PnlHeader;
        private Button btnDashboard;
        private Label label2;
        private Button btnCalendar;
        private Button btnAnnouncement;
        private Button btnAdminAcc;
        private Button btnStudentAcc;
        private Button btnLogout;
        private Label LblPageTitle;
        private Label lblWelcome;
        private Panel pnlContent;
        private Button btnHistory;
    }
}