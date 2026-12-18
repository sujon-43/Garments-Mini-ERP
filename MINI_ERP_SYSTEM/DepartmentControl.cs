using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MINI_ERP_SYSTEM
{
    public partial class DepartmentControl : UserControl
    {
        public DepartmentControl()
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
        }

        private void btnAddDepartment_Click(object sender, EventArgs e)
        {
            AddDepartmentForm adddept=new AddDepartmentForm();
            adddept.ShowDialog();
        }
    }
}
