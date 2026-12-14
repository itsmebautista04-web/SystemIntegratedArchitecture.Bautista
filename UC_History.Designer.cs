namespace EDP_FINAL_PROJECT
{
    partial class UC_History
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
            pnlHistory = new Panel();
            dvgHistory = new DataGridView();
            colDateTime = new DataGridViewTextBoxColumn();
            coluser = new DataGridViewTextBoxColumn();
            colRole = new DataGridViewTextBoxColumn();
            colAction = new DataGridViewTextBoxColumn();
            lblHistory = new Label();
            pnlHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dvgHistory).BeginInit();
            SuspendLayout();
            // 
            // pnlHistory
            // 
            pnlHistory.BackColor = Color.White;
            pnlHistory.Controls.Add(dvgHistory);
            pnlHistory.Controls.Add(lblHistory);
            pnlHistory.Location = new Point(13, 13);
            pnlHistory.Name = "pnlHistory";
            pnlHistory.Size = new Size(963, 520);
            pnlHistory.TabIndex = 0;
            pnlHistory.Paint += pnlHistory_Paint;
            // 
            // dvgHistory
            // 
            dvgHistory.AllowUserToAddRows = false;
            dvgHistory.AllowUserToDeleteRows = false;
            dvgHistory.AllowUserToResizeColumns = false;
            dvgHistory.AllowUserToResizeRows = false;
            dvgHistory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dvgHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dvgHistory.BackgroundColor = Color.White;
            dvgHistory.CausesValidation = false;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(12, 64, 34);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(100, 199, 232, 179);
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dvgHistory.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dvgHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dvgHistory.Columns.AddRange(new DataGridViewColumn[] { colDateTime, coluser, colRole, colAction });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(199, 232, 179);
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dvgHistory.DefaultCellStyle = dataGridViewCellStyle2;
            dvgHistory.EnableHeadersVisualStyles = false;
            dvgHistory.Location = new Point(22, 58);
            dvgHistory.MultiSelect = false;
            dvgHistory.Name = "dvgHistory";
            dvgHistory.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(100, 199, 232, 179);
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dvgHistory.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dvgHistory.RowHeadersVisible = false;
            dvgHistory.RowHeadersWidth = 51;
            dvgHistory.Size = new Size(917, 440);
            dvgHistory.TabIndex = 1;
            dvgHistory.CellContentClick += dvgHistory_CellContentClick;
            // 
            // colDateTime
            // 
            colDateTime.HeaderText = "Date/Time";
            colDateTime.MinimumWidth = 6;
            colDateTime.Name = "colDateTime";
            colDateTime.ReadOnly = true;
            // 
            // coluser
            // 
            coluser.HeaderText = "User";
            coluser.MinimumWidth = 6;
            coluser.Name = "coluser";
            coluser.ReadOnly = true;
            // 
            // colRole
            // 
            colRole.HeaderText = "Role";
            colRole.MinimumWidth = 6;
            colRole.Name = "colRole";
            colRole.ReadOnly = true;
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
            lblHistory.Location = new Point(20, 26);
            lblHistory.Name = "lblHistory";
            lblHistory.Size = new Size(56, 20);
            lblHistory.TabIndex = 0;
            lblHistory.Text = "History";
            // 
            // UC_History
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(199, 232, 179);
            Controls.Add(pnlHistory);
            Name = "UC_History";
            Size = new Size(994, 552);
            pnlHistory.ResumeLayout(false);
            pnlHistory.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dvgHistory).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHistory;
        private Label lblHistory;
        private DataGridView dvgHistory;
        private DataGridViewTextBoxColumn colDateTime;
        private DataGridViewTextBoxColumn coluser;
        private DataGridViewTextBoxColumn colRole;
        private DataGridViewTextBoxColumn colAction;
    }
}
