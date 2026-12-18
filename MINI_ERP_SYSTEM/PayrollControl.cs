using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MINI_ERP_SYSTEM
{
    public partial class PayrollControl : UserControl
    {
        public PayrollControl()
        {
            InitializeComponent();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtEmpId.Clear();
            txtBasic.Clear();
            txtOvertime.Clear();
            txtDeduction.Clear();
            cmbMonth.SelectedIndex = -1;
            cmbPayStatus.SelectedIndex = -1;
        }
    }
}
