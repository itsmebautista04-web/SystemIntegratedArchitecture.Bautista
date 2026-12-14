namespace EDP_FINAL_PROJECT
{
    partial class LogOut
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
            lblLogout = new Label();
            lblMessage = new Label();
            btnConfirmLogout = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblLogout
            // 
            lblLogout.AutoSize = true;
            lblLogout.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblLogout.Location = new Point(161, 23);
            lblLogout.Name = "lblLogout";
            lblLogout.Size = new Size(73, 23);
            lblLogout.TabIndex = 0;
            lblLogout.Text = "Logout?";
            lblLogout.Click += lblLogout_Click;
            // 
            // lblMessage
            // 
            lblMessage.AutoSize = true;
            lblMessage.Location = new Point(52, 64);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(279, 40);
            lblMessage.TabIndex = 1;
            lblMessage.Text = "You will need to sign in again to manage\r\n announcements,events and accounts.";
            lblMessage.TextAlign = ContentAlignment.MiddleCenter;
            lblMessage.Click += label1_Click;
            // 
            // btnConfirmLogout
            // 
            btnConfirmLogout.Location = new Point(52, 129);
            btnConfirmLogout.Name = "btnConfirmLogout";
            btnConfirmLogout.Size = new Size(94, 29);
            btnConfirmLogout.TabIndex = 2;
            btnConfirmLogout.Text = "Logout";
            btnConfirmLogout.UseVisualStyleBackColor = true;
            btnConfirmLogout.Click += btnConfirmLogout_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(224, 129);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(94, 29);
            btnCancel.TabIndex = 3;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // LogOut
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(402, 183);
            Controls.Add(btnCancel);
            Controls.Add(btnConfirmLogout);
            Controls.Add(lblMessage);
            Controls.Add(lblLogout);
            Name = "LogOut";
            StartPosition = FormStartPosition.CenterParent;
            Text = "LogOut";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblLogout;
        private Label lblMessage;
        private Button btnConfirmLogout;
        private Button btnCancel;
    }
}