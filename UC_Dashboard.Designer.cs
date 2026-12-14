namespace EDP_FINAL_PROJECT
{
    partial class UC_Dashboard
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            pnlCalendar = new Panel();
            tblSuntoMon = new TableLayoutPanel();
            lblSat = new Label();
            lblFri = new Label();
            lblThurs = new Label();
            lblWed = new Label();
            lblTues = new Label();
            lblMon = new Label();
            lblSun = new Label();
            tblCalendar = new TableLayoutPanel();
            btnAddEvent = new Button();
            btnNextMonth = new Button();
            lblMonthYear = new Label();
            btnPrevMonth = new Button();
            lblEvtCalen = new Label();
            pnlDashAnn = new Panel();
            flpDashAnnouncements = new FlowLayoutPanel();
            lblAnn = new Label();
            pnlHistory = new Panel();
            dvgHistory = new DataGridView();
            clmDateTime = new DataGridViewTextBoxColumn();
            colUser = new DataGridViewTextBoxColumn();
            colRol = new DataGridViewTextBoxColumn();
            colAction = new DataGridViewTextBoxColumn();
            lblHistory = new Label();
            pnlCalendar.SuspendLayout();
            tblSuntoMon.SuspendLayout();
            pnlDashAnn.SuspendLayout();
            pnlHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dvgHistory).BeginInit();
            SuspendLayout();
            // 
            // pnlCalendar
            // 
            pnlCalendar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlCalendar.BackColor = Color.White;
            pnlCalendar.Controls.Add(tblSuntoMon);
            pnlCalendar.Controls.Add(tblCalendar);
            pnlCalendar.Controls.Add(btnAddEvent);
            pnlCalendar.Controls.Add(btnNextMonth);
            pnlCalendar.Controls.Add(lblMonthYear);
            pnlCalendar.Controls.Add(btnPrevMonth);
            pnlCalendar.Controls.Add(lblEvtCalen);
            pnlCalendar.Location = new Point(24, 20);
            pnlCalendar.Name = "pnlCalendar";
            pnlCalendar.Size = new Size(706, 384);
            pnlCalendar.TabIndex = 0;
            pnlCalendar.Paint += pnlCalendar_Paint;
            // 
            // tblSuntoMon
            // 
            tblSuntoMon.ColumnCount = 7;
            tblSuntoMon.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857141F));
            tblSuntoMon.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857141F));
            tblSuntoMon.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857141F));
            tblSuntoMon.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857141F));
            tblSuntoMon.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857141F));
            tblSuntoMon.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857141F));
            tblSuntoMon.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857141F));
            tblSuntoMon.Controls.Add(lblSat, 6, 0);
            tblSuntoMon.Controls.Add(lblFri, 5, 0);
            tblSuntoMon.Controls.Add(lblThurs, 4, 0);
            tblSuntoMon.Controls.Add(lblWed, 3, 0);
            tblSuntoMon.Controls.Add(lblTues, 2, 0);
            tblSuntoMon.Controls.Add(lblMon, 1, 0);
            tblSuntoMon.Controls.Add(lblSun, 0, 0);
            tblSuntoMon.Location = new Point(0, 84);
            tblSuntoMon.Name = "tblSuntoMon";
            tblSuntoMon.RowCount = 1;
            tblSuntoMon.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblSuntoMon.Size = new Size(703, 53);
            tblSuntoMon.TabIndex = 6;
            // 
            // lblSat
            // 
            lblSat.Dock = DockStyle.Fill;
            lblSat.Location = new Point(603, 0);
            lblSat.Name = "lblSat";
            lblSat.Size = new Size(97, 53);
            lblSat.TabIndex = 10;
            lblSat.Text = "Sat";
            lblSat.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblFri
            // 
            lblFri.Dock = DockStyle.Fill;
            lblFri.Location = new Point(503, 0);
            lblFri.Name = "lblFri";
            lblFri.Size = new Size(94, 53);
            lblFri.TabIndex = 9;
            lblFri.Text = "Fri";
            lblFri.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblThurs
            // 
            lblThurs.Dock = DockStyle.Fill;
            lblThurs.Location = new Point(403, 0);
            lblThurs.Name = "lblThurs";
            lblThurs.Size = new Size(94, 53);
            lblThurs.TabIndex = 8;
            lblThurs.Text = "Thurs";
            lblThurs.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblWed
            // 
            lblWed.Dock = DockStyle.Fill;
            lblWed.Location = new Point(303, 0);
            lblWed.Name = "lblWed";
            lblWed.Size = new Size(94, 53);
            lblWed.TabIndex = 8;
            lblWed.Text = "Wed";
            lblWed.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTues
            // 
            lblTues.Dock = DockStyle.Fill;
            lblTues.Location = new Point(203, 0);
            lblTues.Name = "lblTues";
            lblTues.Size = new Size(94, 53);
            lblTues.TabIndex = 8;
            lblTues.Text = "Tues";
            lblTues.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblMon
            // 
            lblMon.Dock = DockStyle.Fill;
            lblMon.Location = new Point(103, 0);
            lblMon.Name = "lblMon";
            lblMon.Size = new Size(94, 53);
            lblMon.TabIndex = 8;
            lblMon.Text = "Mon";
            lblMon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSun
            // 
            lblSun.Dock = DockStyle.Fill;
            lblSun.Location = new Point(3, 0);
            lblSun.Name = "lblSun";
            lblSun.Size = new Size(94, 53);
            lblSun.TabIndex = 7;
            lblSun.Text = "Sun";
            lblSun.TextAlign = ContentAlignment.MiddleCenter;
            lblSun.Click += lblSun_Click;
            // 
            // tblCalendar
            // 
            tblCalendar.ColumnCount = 7;
            tblCalendar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857113F));
            tblCalendar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857151F));
            tblCalendar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857151F));
            tblCalendar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857151F));
            tblCalendar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857151F));
            tblCalendar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857151F));
            tblCalendar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857151F));
            tblCalendar.Dock = DockStyle.Bottom;
            tblCalendar.Location = new Point(0, 140);
            tblCalendar.Name = "tblCalendar";
            tblCalendar.RowCount = 6;
            tblCalendar.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6666679F));
            tblCalendar.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6666679F));
            tblCalendar.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6666679F));
            tblCalendar.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6666679F));
            tblCalendar.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6666679F));
            tblCalendar.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6666679F));
            tblCalendar.Size = new Size(706, 244);
            tblCalendar.TabIndex = 5;
            tblCalendar.Paint += tblCalendar_Paint;
            // 
            // btnAddEvent
            // 
            btnAddEvent.Location = new Point(520, 50);
            btnAddEvent.Name = "btnAddEvent";
            btnAddEvent.Size = new Size(129, 28);
            btnAddEvent.TabIndex = 4;
            btnAddEvent.Text = "Add Event";
            btnAddEvent.UseVisualStyleBackColor = true;
            btnAddEvent.Click += btnAddEvent_Click;
            // 
            // btnNextMonth
            // 
            btnNextMonth.Location = new Point(218, 42);
            btnNextMonth.Name = "btnNextMonth";
            btnNextMonth.Size = new Size(38, 28);
            btnNextMonth.TabIndex = 3;
            btnNextMonth.Text = ">";
            btnNextMonth.UseVisualStyleBackColor = true;
            btnNextMonth.Click += btnNextMonth_Click;
            // 
            // lblMonthYear
            // 
            lblMonthYear.AutoSize = true;
            lblMonthYear.Location = new Point(80, 50);
            lblMonthYear.Name = "lblMonthYear";
            lblMonthYear.Size = new Size(114, 20);
            lblMonthYear.TabIndex = 2;
            lblMonthYear.Text = "December 2026";
            lblMonthYear.Click += lblMonthYear_Click;
            // 
            // btnPrevMonth
            // 
            btnPrevMonth.Location = new Point(15, 42);
            btnPrevMonth.Name = "btnPrevMonth";
            btnPrevMonth.Size = new Size(38, 28);
            btnPrevMonth.TabIndex = 1;
            btnPrevMonth.Text = "<";
            btnPrevMonth.UseVisualStyleBackColor = true;
            btnPrevMonth.Click += btnPrevMonth_Click;
            // 
            // lblEvtCalen
            // 
            lblEvtCalen.AutoSize = true;
            lblEvtCalen.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblEvtCalen.Location = new Point(15, 19);
            lblEvtCalen.Name = "lblEvtCalen";
            lblEvtCalen.Size = new Size(130, 23);
            lblEvtCalen.TabIndex = 0;
            lblEvtCalen.Text = "Event Calendar";
            // 
            // pnlDashAnn
            // 
            pnlDashAnn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlDashAnn.BackColor = Color.White;
            pnlDashAnn.Controls.Add(flpDashAnnouncements);
            pnlDashAnn.Controls.Add(lblAnn);
            pnlDashAnn.Location = new Point(748, 20);
            pnlDashAnn.Name = "pnlDashAnn";
            pnlDashAnn.Size = new Size(224, 384);
            pnlDashAnn.TabIndex = 1;
            pnlDashAnn.Paint += panel1_Paint;
            // 
            // flpDashAnnouncements
            // 
            flpDashAnnouncements.AutoScroll = true;
            flpDashAnnouncements.Location = new Point(10, 42);
            flpDashAnnouncements.Name = "flpDashAnnouncements";
            flpDashAnnouncements.Size = new Size(200, 308);
            flpDashAnnouncements.TabIndex = 0;
            flpDashAnnouncements.Paint += flpDashAnnouncements_Paint;
            // 
            // lblAnn
            // 
            lblAnn.AutoSize = true;
            lblAnn.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblAnn.Location = new Point(10, 13);
            lblAnn.Name = "lblAnn";
            lblAnn.Size = new Size(136, 23);
            lblAnn.TabIndex = 0;
            lblAnn.Text = "Announcement ";
            // 
            // pnlHistory
            // 
            pnlHistory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlHistory.BackColor = Color.White;
            pnlHistory.Controls.Add(dvgHistory);
            pnlHistory.Controls.Add(lblHistory);
            pnlHistory.Location = new Point(23, 410);
            pnlHistory.Name = "pnlHistory";
            pnlHistory.Size = new Size(949, 127);
            pnlHistory.TabIndex = 2;
            pnlHistory.Paint += pnlHistory_Paint;
            // 
            // dvgHistory
            // 
            dvgHistory.AllowUserToAddRows = false;
            dvgHistory.AllowUserToDeleteRows = false;
            dvgHistory.AllowUserToResizeColumns = false;
            dvgHistory.AllowUserToResizeRows = false;
            dvgHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dvgHistory.BackgroundColor = Color.White;
            dvgHistory.CausesValidation = false;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(12, 64, 34);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(100, 12, 64, 34);
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dvgHistory.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dvgHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dvgHistory.Columns.AddRange(new DataGridViewColumn[] { clmDateTime, colUser, colRol, colAction });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(199, 232, 179);
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dvgHistory.DefaultCellStyle = dataGridViewCellStyle2;
            dvgHistory.EnableHeadersVisualStyles = false;
            dvgHistory.Location = new Point(9, 35);
            dvgHistory.Name = "dvgHistory";
            dvgHistory.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(100, 199, 232, 179);
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dvgHistory.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dvgHistory.RowHeadersVisible = false;
            dvgHistory.RowHeadersWidth = 51;
            dvgHistory.Size = new Size(928, 84);
            dvgHistory.TabIndex = 1;
            dvgHistory.CellContentClick += dvgHistory_CellContentClick;
            // 
            // clmDateTime
            // 
            clmDateTime.HeaderText = "Date / Time";
            clmDateTime.MinimumWidth = 6;
            clmDateTime.Name = "clmDateTime";
            clmDateTime.ReadOnly = true;
            // 
            // colUser
            // 
            colUser.HeaderText = "User";
            colUser.MinimumWidth = 6;
            colUser.Name = "colUser";
            colUser.ReadOnly = true;
            // 
            // colRol
            // 
            colRol.HeaderText = "Role";
            colRol.MinimumWidth = 6;
            colRol.Name = "colRol";
            colRol.ReadOnly = true;
            // 
            // colAction
            // 
            colAction.HeaderText = "Action";
            colAction.MinimumWidth = 6;
            colAction.Name = "colAction";
            colAction.ReadOnly = true;
            // 
            // lblHistory
            // 
            lblHistory.AutoSize = true;
            lblHistory.Location = new Point(9, 12);
            lblHistory.Name = "lblHistory";
            lblHistory.Size = new Size(56, 20);
            lblHistory.TabIndex = 0;
            lblHistory.Text = "History";
            lblHistory.Click += lblHistory_Click;
            // 
            // UC_Dashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(199, 232, 179);
            Controls.Add(pnlHistory);
            Controls.Add(pnlDashAnn);
            Controls.Add(pnlCalendar);
            Name = "UC_Dashboard";
            Size = new Size(994, 552);
            Load += Dashboard_Load;
            pnlCalendar.ResumeLayout(false);
            pnlCalendar.PerformLayout();
            tblSuntoMon.ResumeLayout(false);
            pnlDashAnn.ResumeLayout(false);
            pnlDashAnn.PerformLayout();
            pnlHistory.ResumeLayout(false);
            pnlHistory.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dvgHistory).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCalendar;
        private Label lblEvtCalen;
        private Button btnNextMonth;
        private Label lblMonthYear;
        private Button btnPrevMonth;
        private Button btnAddEvent;
        private TableLayoutPanel tblCalendar;
        private TableLayoutPanel tblSuntoMon;
        private Label lblSun;
        private Label lblSat;
        private Label lblFri;
        private Label lblThurs;
        private Label lblWed;
        private Label lblTues;
        private Label lblMon;
        private Panel pnlDashAnn;
        private Label lblAnn;
        private Panel pnlHistory;
        private DataGridView dvgHistory;
        private Label lblHistory;
        private FlowLayoutPanel flpDashAnnouncements;
        private DataGridViewTextBoxColumn clmDateTime;
        private DataGridViewTextBoxColumn colUser;
        private DataGridViewTextBoxColumn colRol;
        private DataGridViewTextBoxColumn colAction;
    }
}
