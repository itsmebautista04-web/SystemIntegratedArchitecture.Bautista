namespace EDP_FINAL_PROJECT
{
    partial class UC_Announcement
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlCard = new Panel();
            flpAnnouncements = new FlowLayoutPanel();
            btnAddNewAnnouncement = new Button();
            label1 = new Label();
            pnlPostDrawer = new Panel();
            btnCancel = new Button();
            btnPostAnn = new Button();
            lblAuthor = new Label();
            txtMessage = new TextBox();
            lblMessage = new Label();
            txtTitle = new TextBox();
            Title = new Label();
            lblpostann = new Label();
            btnCloseNewAnn = new Button();
            label2 = new Label();
            pnlCard.SuspendLayout();
            pnlPostDrawer.SuspendLayout();
            SuspendLayout();
            // 
            // pnlCard
            // 
            pnlCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlCard.BackColor = Color.White;
            pnlCard.Controls.Add(flpAnnouncements);
            pnlCard.Controls.Add(btnAddNewAnnouncement);
            pnlCard.Controls.Add(label1);
            pnlCard.Location = new Point(27, 26);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(939, 499);
            pnlCard.TabIndex = 0;
            pnlCard.Paint += pnlCard_Paint;
            // 
            // flpAnnouncements
            // 
            flpAnnouncements.AutoScroll = true;
            flpAnnouncements.FlowDirection = FlowDirection.TopDown;
            flpAnnouncements.Location = new Point(24, 83);
            flpAnnouncements.Name = "flpAnnouncements";
            flpAnnouncements.Size = new Size(897, 398);
            flpAnnouncements.TabIndex = 2;
            flpAnnouncements.WrapContents = false;
            flpAnnouncements.Paint += flpAnnouncements_Paint;
            // 
            // btnAddNewAnnouncement
            // 
            btnAddNewAnnouncement.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddNewAnnouncement.Location = new Point(703, 17);
            btnAddNewAnnouncement.Name = "btnAddNewAnnouncement";
            btnAddNewAnnouncement.Size = new Size(218, 29);
            btnAddNewAnnouncement.TabIndex = 1;
            btnAddNewAnnouncement.Text = "+ New Announcement ";
            btnAddNewAnnouncement.UseVisualStyleBackColor = true;
            btnAddNewAnnouncement.Click += btnAddNewAnnouncement_Click_1;
            // 
            // label1
            // 
            label1.AutoEllipsis = true;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label1.Location = new Point(11, 17);
            label1.Name = "label1";
            label1.Size = new Size(201, 23);
            label1.TabIndex = 0;
            label1.Text = "Posted Announcements ";
            label1.Click += label1_Click;
            // 
            // pnlPostDrawer
            // 
            pnlPostDrawer.BackColor = Color.FromArgb(199, 232, 179);
            pnlPostDrawer.Controls.Add(btnCancel);
            pnlPostDrawer.Controls.Add(btnPostAnn);
            pnlPostDrawer.Controls.Add(lblAuthor);
            pnlPostDrawer.Controls.Add(txtMessage);
            pnlPostDrawer.Controls.Add(lblMessage);
            pnlPostDrawer.Controls.Add(txtTitle);
            pnlPostDrawer.Controls.Add(Title);
            pnlPostDrawer.Controls.Add(lblpostann);
            pnlPostDrawer.Controls.Add(btnCloseNewAnn);
            pnlPostDrawer.Controls.Add(label2);
            pnlPostDrawer.Location = new Point(658, 0);
            pnlPostDrawer.Name = "pnlPostDrawer";
            pnlPostDrawer.Size = new Size(336, 552);
            pnlPostDrawer.TabIndex = 1;
            pnlPostDrawer.Visible = false;
            pnlPostDrawer.Paint += pnlPostDrawer_Paint;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(206, 503);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(107, 29);
            btnCancel.TabIndex = 9;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnPostAnn
            // 
            btnPostAnn.Location = new Point(31, 503);
            btnPostAnn.Name = "btnPostAnn";
            btnPostAnn.Size = new Size(153, 29);
            btnPostAnn.TabIndex = 8;
            btnPostAnn.Text = "Post Announcement ";
            btnPostAnn.UseVisualStyleBackColor = true;
            btnPostAnn.Click += btnPostAnn_Click;
            // 
            // lblAuthor
            // 
            lblAuthor.AutoSize = true;
            lblAuthor.Location = new Point(16, 452);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Size = new Size(211, 20);
            lblAuthor.TabIndex = 7;
            lblAuthor.Text = "Posted By Super Admin Today ";
            lblAuthor.Click += lblAuthor_Click;
            // 
            // txtMessage
            // 
            txtMessage.BorderStyle = BorderStyle.FixedSingle;
            txtMessage.Location = new Point(16, 258);
            txtMessage.Multiline = true;
            txtMessage.Name = "txtMessage";
            txtMessage.ScrollBars = ScrollBars.Vertical;
            txtMessage.Size = new Size(294, 180);
            txtMessage.TabIndex = 6;
            // 
            // lblMessage
            // 
            lblMessage.AutoSize = true;
            lblMessage.Location = new Point(16, 225);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(67, 20);
            lblMessage.TabIndex = 5;
            lblMessage.Text = "Message";
            // 
            // txtTitle
            // 
            txtTitle.BorderStyle = BorderStyle.FixedSingle;
            txtTitle.Location = new Point(16, 174);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(294, 27);
            txtTitle.TabIndex = 4;
            // 
            // Title
            // 
            Title.AutoSize = true;
            Title.Location = new Point(16, 131);
            Title.Name = "Title";
            Title.Size = new Size(38, 20);
            Title.TabIndex = 3;
            Title.Text = "Title";
            // 
            // lblpostann
            // 
            lblpostann.AutoSize = true;
            lblpostann.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblpostann.Location = new Point(16, 75);
            lblpostann.Name = "lblpostann";
            lblpostann.Size = new Size(174, 23);
            lblpostann.TabIndex = 2;
            lblpostann.Text = "Post Announcement ";
            // 
            // btnCloseNewAnn
            // 
            btnCloseNewAnn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCloseNewAnn.Location = new Point(281, 8);
            btnCloseNewAnn.Name = "btnCloseNewAnn";
            btnCloseNewAnn.Size = new Size(52, 29);
            btnCloseNewAnn.TabIndex = 1;
            btnCloseNewAnn.Text = "x";
            btnCloseNewAnn.UseVisualStyleBackColor = true;
            btnCloseNewAnn.Click += btnCloseNewAnn_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label2.Location = new Point(16, 17);
            label2.Name = "label2";
            label2.Size = new Size(172, 23);
            label2.TabIndex = 0;
            label2.Text = "New Announcement";
            // 
            // UC_Announcement
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(199, 232, 179);
            Controls.Add(pnlPostDrawer);
            Controls.Add(pnlCard);
            Name = "UC_Announcement";
            Size = new Size(994, 552);
            Load += UC_Announcement_Load;
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            pnlPostDrawer.ResumeLayout(false);
            pnlPostDrawer.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCard;
        private Button btnAddNewAnnouncement;
        private Label label1;
        private FlowLayoutPanel flpAnnouncements;
        private Panel pnlPostDrawer;
        private Label label2;
        private Button btnCloseNewAnn;
        private Label lblpostann;
        private TextBox txtTitle;
        private Label Title;
        private TextBox txtMessage;
        private Label lblMessage;
        private Label lblAuthor;
        private Button btnPostAnn;
        private Button btnCancel;
    }
}
