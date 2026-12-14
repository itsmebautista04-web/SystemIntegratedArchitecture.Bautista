using EDP_FINAL_PROJECT.Session;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using AppSession = EDP_FINAL_PROJECT.Session.Session;

namespace EDP_FINAL_PROJECT
{
    public partial class LogOut : Form
    {
        public LogOut()
        {
            InitializeComponent();
            btnConfirmLogout.DialogResult = DialogResult.OK;
            btnCancel.DialogResult = DialogResult.Cancel;
            this.AcceptButton = btnConfirmLogout;
            this.CancelButton = btnCancel;
        }

        private void label1_Click(object sender, EventArgs e) { }

        private void btnConfirmLogout_Click(object sender, EventArgs e)
        {
            AppSession.CurrentUser = null;
        }

        private void lblLogout_Click(object sender, EventArgs e)
        {

        }
    }
}
