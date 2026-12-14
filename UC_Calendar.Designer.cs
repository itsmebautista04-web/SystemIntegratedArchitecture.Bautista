namespace EDP_FINAL_PROJECT
{
    partial class UC_Calendar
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
            panel1 = new Panel();
            flpUpcomingEvents = new FlowLayoutPanel();
            lblUpcomingEvents = new Label();
            pnlAddEventDrawer = new Panel();
            btnCancel = new Button();
            btnSaveEvent = new Button();
            lblCategory = new Label();
            cbCategory = new ComboBox();
            dtpEndDate = new DateTimePicker();
            lblEndDate = new Label();
            dtpStartDate = new DateTimePicker();
            lblStartDate = new Label();
            txtEventTitle = new TextBox();
            lblEventTitle = new Label();
            lblAddEvent = new Label();
            btnXEventDrawer = new Button();
            lblNewEvent = new Label();
            pnlCalendar.SuspendLayout();
            tblSuntoMon.SuspendLayout();
            panel1.SuspendLayout();
            pnlAddEventDrawer.SuspendLayout();
            SuspendLayout();
            // 
            // pnlCalendar
            // 
            pnlCalendar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlCalendar.BackColor = Color.White;
            pnlCalendar.Controls.Add(tblSuntoMon);
            pnlCalendar.Controls.Add(tblCalendar);
            pnlCalendar.Controls.Add(btnAddEvent);
            pnlCalendar.Controls.Add(btnNextMonth);
            pnlCalendar.Controls.Add(lblMonthYear);
            pnlCalendar.Controls.Add(btnPrevMonth);
            pnlCalendar.Controls.Add(lblEvtCalen);
            pnlCalendar.Location = new Point(21, 27);
            pnlCalendar.Name = "pnlCalendar";
            pnlCalendar.Size = new Size(706, 478);
            pnlCalendar.TabIndex = 1;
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
            tblCalendar.Location = new Point(0, 143);
            tblCalendar.Name = "tblCalendar";
            tblCalendar.RowCount = 6;
            tblCalendar.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6666679F));
            tblCalendar.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6666679F));
            tblCalendar.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6666679F));
            tblCalendar.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6666679F));
            tblCalendar.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6666679F));
            tblCalendar.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6666679F));
            tblCalendar.Size = new Size(706, 335);
            tblCalendar.TabIndex = 5;
            // 
            // btnAddEvent
            // 
            btnAddEvent.Location = new Point(520, 50);
            btnAddEvent.Name = "btnAddEvent";
            btnAddEvent.Size = new Size(160, 28);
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
            lblEvtCalen.Location = new Point(15, 16);
            lblEvtCalen.Name = "lblEvtCalen";
            lblEvtCalen.Size = new Size(130, 23);
            lblEvtCalen.TabIndex = 0;
            lblEvtCalen.Text = "Event Calendar";
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(flpUpcomingEvents);
            panel1.Controls.Add(lblUpcomingEvents);
            panel1.Location = new Point(745, 29);
            panel1.Name = "panel1";
            panel1.Size = new Size(233, 476);
            panel1.TabIndex = 2;
            // 
            // flpUpcomingEvents
            // 
            flpUpcomingEvents.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flpUpcomingEvents.AutoScroll = true;
            flpUpcomingEvents.FlowDirection = FlowDirection.TopDown;
            flpUpcomingEvents.Location = new Point(14, 52);
            flpUpcomingEvents.Name = "flpUpcomingEvents";
            flpUpcomingEvents.Size = new Size(207, 404);
            flpUpcomingEvents.TabIndex = 1;
            flpUpcomingEvents.WrapContents = false;
            flpUpcomingEvents.Paint += flowLayoutPanel1_Paint;
            // 
            // lblUpcomingEvents
            // 
            lblUpcomingEvents.AutoSize = true;
            lblUpcomingEvents.Location = new Point(13, 18);
            lblUpcomingEvents.Name = "lblUpcomingEvents";
            lblUpcomingEvents.Size = new Size(124, 20);
            lblUpcomingEvents.TabIndex = 0;
            lblUpcomingEvents.Text = "Upcoming Events";
            // 
            // pnlAddEventDrawer
            // 
            pnlAddEventDrawer.Controls.Add(btnCancel);
            pnlAddEventDrawer.Controls.Add(btnSaveEvent);
            pnlAddEventDrawer.Controls.Add(lblCategory);
            pnlAddEventDrawer.Controls.Add(cbCategory);
            pnlAddEventDrawer.Controls.Add(dtpEndDate);
            pnlAddEventDrawer.Controls.Add(lblEndDate);
            pnlAddEventDrawer.Controls.Add(dtpStartDate);
            pnlAddEventDrawer.Controls.Add(lblStartDate);
            pnlAddEventDrawer.Controls.Add(txtEventTitle);
            pnlAddEventDrawer.Controls.Add(lblEventTitle);
            pnlAddEventDrawer.Controls.Add(lblAddEvent);
            pnlAddEventDrawer.Controls.Add(btnXEventDrawer);
            pnlAddEventDrawer.Controls.Add(lblNewEvent);
            pnlAddEventDrawer.Dock = DockStyle.Right;
            pnlAddEventDrawer.Location = new Point(681, 0);
            pnlAddEventDrawer.Name = "pnlAddEventDrawer";
            pnlAddEventDrawer.Size = new Size(313, 552);
            pnlAddEventDrawer.TabIndex = 3;
            pnlAddEventDrawer.Visible = false;
            pnlAddEventDrawer.Paint += pnlAddEventDrawer_Paint;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(176, 491);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(109, 29);
            btnCancel.TabIndex = 13;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSaveEvent
            // 
            btnSaveEvent.Location = new Point(25, 491);
            btnSaveEvent.Name = "btnSaveEvent";
            btnSaveEvent.Size = new Size(117, 29);
            btnSaveEvent.TabIndex = 12;
            btnSaveEvent.Text = "Save Event ";
            btnSaveEvent.UseVisualStyleBackColor = true;
            btnSaveEvent.Click += btnSaveEvent_Click;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblCategory.Location = new Point(14, 359);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(89, 23);
            lblCategory.TabIndex = 10;
            lblCategory.Text = "Category ";
            // 
            // cbCategory
            // 
            cbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cbCategory.FormattingEnabled = true;
            cbCategory.Location = new Point(25, 391);
            cbCategory.Name = "cbCategory";
            cbCategory.Size = new Size(272, 28);
            cbCategory.TabIndex = 9;
            // 
            // dtpEndDate
            // 
            dtpEndDate.Location = new Point(25, 318);
            dtpEndDate.Name = "dtpEndDate";
            dtpEndDate.Size = new Size(272, 27);
            dtpEndDate.TabIndex = 8;
            // 
            // lblEndDate
            // 
            lblEndDate.AutoSize = true;
            lblEndDate.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblEndDate.Location = new Point(14, 282);
            lblEndDate.Name = "lblEndDate";
            lblEndDate.Size = new Size(83, 23);
            lblEndDate.TabIndex = 7;
            lblEndDate.Text = "End Date";
            // 
            // dtpStartDate
            // 
            dtpStartDate.Location = new Point(25, 242);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(272, 27);
            dtpStartDate.TabIndex = 6;
            // 
            // lblStartDate
            // 
            lblStartDate.AutoSize = true;
            lblStartDate.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblStartDate.Location = new Point(14, 206);
            lblStartDate.Name = "lblStartDate";
            lblStartDate.Size = new Size(93, 23);
            lblStartDate.TabIndex = 5;
            lblStartDate.Text = "Start Date";
            lblStartDate.Click += lblStartDate_Click;
            // 
            // txtEventTitle
            // 
            txtEventTitle.Location = new Point(25, 163);
            txtEventTitle.Name = "txtEventTitle";
            txtEventTitle.Size = new Size(272, 27);
            txtEventTitle.TabIndex = 4;
            // 
            // lblEventTitle
            // 
            lblEventTitle.AutoSize = true;
            lblEventTitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblEventTitle.Location = new Point(14, 127);
            lblEventTitle.Name = "lblEventTitle";
            lblEventTitle.Size = new Size(95, 23);
            lblEventTitle.TabIndex = 3;
            lblEventTitle.Text = "Event Title";
            lblEventTitle.Click += label1_Click;
            // 
            // lblAddEvent
            // 
            lblAddEvent.AutoSize = true;
            lblAddEvent.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblAddEvent.Location = new Point(14, 67);
            lblAddEvent.Name = "lblAddEvent";
            lblAddEvent.Size = new Size(98, 23);
            lblAddEvent.TabIndex = 2;
            lblAddEvent.Text = "Add Event ";
            // 
            // btnXEventDrawer
            // 
            btnXEventDrawer.Location = new Point(244, 12);
            btnXEventDrawer.Name = "btnXEventDrawer";
            btnXEventDrawer.Size = new Size(53, 29);
            btnXEventDrawer.TabIndex = 1;
            btnXEventDrawer.Text = "x";
            btnXEventDrawer.UseVisualStyleBackColor = true;
            btnXEventDrawer.Click += button1_Click;
            // 
            // lblNewEvent
            // 
            lblNewEvent.AutoSize = true;
            lblNewEvent.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblNewEvent.Location = new Point(14, 16);
            lblNewEvent.Name = "lblNewEvent";
            lblNewEvent.Size = new Size(95, 23);
            lblNewEvent.TabIndex = 0;
            lblNewEvent.Text = "New Event";
            // 
            // UC_Calendar
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(199, 232, 179);
            Controls.Add(pnlAddEventDrawer);
            Controls.Add(panel1);
            Controls.Add(pnlCalendar);
            Name = "UC_Calendar";
            Size = new Size(994, 552);
            pnlCalendar.ResumeLayout(false);
            pnlCalendar.PerformLayout();
            tblSuntoMon.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            pnlAddEventDrawer.ResumeLayout(false);
            pnlAddEventDrawer.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCalendar;
        private TableLayoutPanel tblSuntoMon;
        private Label lblSat;
        private Label lblFri;
        private Label lblThurs;
        private Label lblWed;
        private Label lblTues;
        private Label lblMon;
        private Label lblSun;
        private TableLayoutPanel tblCalendar;
        private Button btnAddEvent;
        private Button btnNextMonth;
        private Label lblMonthYear;
        private Button btnPrevMonth;
        private Label lblEvtCalen;
        private Panel panel1;
        private FlowLayoutPanel flpUpcomingEvents;
        private Label lblUpcomingEvents;
        private Panel pnlAddEventDrawer;
        private Button btnXEventDrawer;
        private Label lblNewEvent;
        private Label lblEventTitle;
        private Label lblAddEvent;
        private DateTimePicker dtpEndDate;
        private Label lblEndDate;
        private DateTimePicker dtpStartDate;
        private Label lblStartDate;
        private TextBox txtEventTitle;
        private Label lblCategory;
        private ComboBox cbCategory;
        private Button btnCancel;
        private Button btnSaveEvent;
    }
}
