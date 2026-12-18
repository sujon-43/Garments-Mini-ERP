using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MINI_ERP_SYSTEM
{
    public partial class AddDepartmentForm : Form
    {
        public AddDepartmentForm()
        {
            InitializeComponent();
        }

        private void pnlButtonArea_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnCancelDepartment_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
