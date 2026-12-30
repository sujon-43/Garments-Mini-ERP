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
//using System;
//using System.Data;
//using System.Drawing;
//using System.Windows.Forms;

//namespace MINI_ERP_SYSTEM
//{
//    public partial class PayrollControl : UserControl
//    {
//        public PayrollControl()
//        {
//            InitializeComponent();

//            // Connect the events (no need to change the designer)
//            btnSave.Click += btnSave_Click;
//            btnGenerate.Click += btnGenerate_Click;
//            txtEmpId.Leave += txtEmpId_Leave;
//            cmbMonth.SelectedIndexChanged += cmbMonth_SelectedIndexChanged;
//            dgvPayroll.CellClick += dgvPayroll_CellClick;

//            LoadPayroll();
//        }

//        // ---------- Month and Year ----------
//        private int GetMonth()
//        {
//            if (cmbMonth.SelectedIndex == -1)
//                return DateTime.Today.Month;
//            return cmbMonth.SelectedIndex + 1;
//        }

//        private int GetYear()
//        {
//            // Example: selecting December in January means last year
//            if (GetMonth() > DateTime.Today.Month)
//                return DateTime.Today.Year - 1;
//            return DateTime.Today.Year;
//        }

//        private string GetMonthName()
//        {
//            return cmbMonth.Items[GetMonth() - 1].ToString();
//        }

//        // ---------- Grid and cards ----------
//        private void LoadPayroll()
//        {
//            string where = " WHERE P.PayMonth='" + GetMonthName() + "' AND P.PayYear=" + GetYear();

//            DataTable dt = DB.GetData("SELECT P.EmployeeID, E.EmployeeName, P.BasicSalary, P.OvertimeHours, P.NetPay, P.Status "
//                + "FROM Payroll P INNER JOIN Employees E ON P.EmployeeID = E.EmployeeID" + where);

//            dgvPayroll.Rows.Clear();
//            decimal total = 0;
//            int paid = 0, pending = 0;
//            foreach (DataRow row in dt.Rows)
//            {
//                dgvPayroll.Rows.Add(
//                    row["EmployeeID"],
//                    row["EmployeeName"],
//                    row["BasicSalary"],
//                    row["OvertimeHours"],
//                    row["NetPay"],
//                    row["Status"]);

//                total += Convert.ToDecimal(row["NetPay"]);
//                if (row["Status"].ToString() == "Paid")
//                    paid++;
//                else
//                    pending++;
//            }

//            lblTotal.Text = total.ToString("0.00");
//            lblPaid.Text = paid.ToString();
//            lblPending.Text = pending.ToString();
//        }

//        // ---------- Calculation ----------
//        private decimal GetOvertimeHours(string empId)
//        {
//            double dutyHours = 9;   // 8 working hours + 1 hour lunch break
//            double overtime = 0;

//            DataTable dt = DB.GetData("SELECT CheckIn, CheckOut FROM Attendance WHERE EmployeeID='" + empId
//                + "' AND Status='Present' AND CheckOut IS NOT NULL AND MONTH(AttendanceDate)=" + GetMonth()
//                + " AND YEAR(AttendanceDate)=" + GetYear());

//            foreach (DataRow row in dt.Rows)
//            {
//                double hours = ((TimeSpan)row["CheckOut"] - (TimeSpan)row["CheckIn"]).TotalHours;
//                if (hours > dutyHours)
//                    overtime += hours - dutyHours;
//            }
//            return Math.Round((decimal)overtime, 2);
//        }

//        private decimal GetDeduction(string empId, decimal basic)
//        {
//            DataTable dt = DB.GetData("SELECT COUNT(*) FROM Attendance WHERE EmployeeID='" + empId
//                + "' AND Status='Absent' AND MONTH(AttendanceDate)=" + GetMonth()
//                + " AND YEAR(AttendanceDate)=" + GetYear());

//            int absentDays = Convert.ToInt32(dt.Rows[0][0]);
//            return Math.Round(basic / 30 * absentDays, 2);   // one day salary for each absent
//        }

//        private decimal GetNetPay(decimal basic, decimal overtimeHours, decimal deduction)
//        {
//            // Overtime rate = (basic / 208) x 2
//            decimal overtimePay = basic / 208 * 2 * overtimeHours;
//            return Math.Round(basic + overtimePay - deduction, 2);
//        }

//        private DataTable FindPayroll(string empId)
//        {
//            return DB.GetData("SELECT * FROM Payroll WHERE EmployeeID='" + empId
//                + "' AND PayMonth='" + GetMonthName() + "' AND PayYear=" + GetYear());
//        }

//        // Fill Basic, Overtime and Deduction boxes
//        private void ShowSalary()
//        {
//            txtBasic.Text = txtOvertime.Text = txtDeduction.Text = "";
//            if (txtEmpId.Text == "" || cmbMonth.SelectedIndex == -1)
//                return;

//            // A paid salary should not change, so show the saved values
//            DataTable saved = FindPayroll(txtEmpId.Text);
//            if (saved.Rows.Count > 0 && saved.Rows[0]["Status"].ToString() == "Paid")
//            {
//                txtBasic.Text = saved.Rows[0]["BasicSalary"].ToString();
//                txtOvertime.Text = saved.Rows[0]["OvertimeHours"].ToString();
//                txtDeduction.Text = saved.Rows[0]["Deduction"].ToString();
//                return;
//            }

//            DataTable emp = DB.GetData("SELECT Salary FROM Employees WHERE EmployeeID='" + txtEmpId.Text + "'");
//            if (emp.Rows.Count == 0)
//            {
//                MessageBox.Show("Employee not found");
//                return;
//            }

//            decimal basic = Convert.ToDecimal(emp.Rows[0]["Salary"]);
//            txtBasic.Text = basic.ToString();
//            txtOvertime.Text = GetOvertimeHours(txtEmpId.Text).ToString();
//            txtDeduction.Text = GetDeduction(txtEmpId.Text, basic).ToString();
//        }

//        private void InsertPayroll(string empId, decimal basic, decimal overtime, decimal deduction, string status)
//        {
//            DB.RunQuery("INSERT INTO Payroll (EmployeeID,PayMonth,PayYear,BasicSalary,OvertimeHours,Deduction,NetPay,Status) VALUES ('"
//                + empId + "','" + GetMonthName() + "'," + GetYear() + "," + basic + "," + overtime + "," + deduction + ","
//                + GetNetPay(basic, overtime, deduction) + ",'" + status + "')");
//        }

//        // ---------- Buttons and events ----------
//        private void btnSave_Click(object sender, EventArgs e)
//        {
//            if (txtEmpId.Text == "" || cmbMonth.SelectedIndex == -1 || cmbPayStatus.SelectedIndex == -1)
//            {
//                MessageBox.Show("Please enter Employee ID, Month and Payment status");
//                return;
//            }

//            DataTable saved = FindPayroll(txtEmpId.Text);
//            if (saved.Rows.Count > 0 && saved.Rows[0]["Status"].ToString() == "Paid")
//            {
//                MessageBox.Show("This salary is already paid");
//                return;
//            }

//            ShowSalary();
//            if (txtBasic.Text == "")
//                return;

//            decimal basic = Convert.ToDecimal(txtBasic.Text);
//            decimal overtime = Convert.ToDecimal(txtOvertime.Text);
//            decimal deduction = Convert.ToDecimal(txtDeduction.Text);
//            decimal netPay = GetNetPay(basic, overtime, deduction);

//            if (saved.Rows.Count == 0)
//                InsertPayroll(txtEmpId.Text, basic, overtime, deduction, cmbPayStatus.Text);
//            else
//                DB.RunQuery("UPDATE Payroll SET BasicSalary=" + basic + ", OvertimeHours=" + overtime + ", Deduction=" + deduction
//                    + ", NetPay=" + netPay + ", Status='" + cmbPayStatus.Text + "' WHERE PayrollID=" + saved.Rows[0]["PayrollID"]);

//            MessageBox.Show("Payroll saved. Net Pay = " + netPay);
//            LoadPayroll();
//        }

//        // Make payroll of the selected month for all active employees
//        private void btnGenerate_Click(object sender, EventArgs e)
//        {
//            if (cmbMonth.SelectedIndex == -1)
//            {
//                MessageBox.Show("Please select Month");
//                return;
//            }

//            DateTime lastDay = new DateTime(GetYear(), GetMonth(), DateTime.DaysInMonth(GetYear(), GetMonth()));
//            DataTable employees = DB.GetData("SELECT EmployeeID, Salary FROM Employees WHERE Status='Active' AND JoiningDate<='"
//                + lastDay.ToString("yyyy-MM-dd") + "'");

//            int count = 0;
//            foreach (DataRow row in employees.Rows)
//            {
//                string empId = row["EmployeeID"].ToString();
//                if (FindPayroll(empId).Rows.Count > 0)
//                    continue;   // already generated

//                decimal basic = Convert.ToDecimal(row["Salary"]);
//                InsertPayroll(empId, basic, GetOvertimeHours(empId), GetDeduction(empId, basic), "Pending");
//                count++;
//            }

//            MessageBox.Show("Payroll generated for " + count + " employees");
//            LoadPayroll();
//        }

//        private void dgvPayroll_CellClick(object sender, DataGridViewCellEventArgs e)
//        {
//            if (e.RowIndex < 0)
//                return;

//            string empId = dgvPayroll.Rows[e.RowIndex].Cells[0].Value.ToString();
//            string status = dgvPayroll.Rows[e.RowIndex].Cells[5].Value.ToString();

//            cmbMonth.SelectedIndex = GetMonth() - 1;
//            txtEmpId.Text = empId;
//            cmbPayStatus.Text = status;
//            ShowSalary();
//        }

//        private void txtEmpId_Leave(object sender, EventArgs e)
//        {
//            ShowSalary();
//        }

//        private void cmbMonth_SelectedIndexChanged(object sender, EventArgs e)
//        {
//            LoadPayroll();
//            ShowSalary();
//        }

//        private void btnClear_Click(object sender, EventArgs e)
//        {
//            txtEmpId.Clear();
//            txtBasic.Clear();
//            txtOvertime.Clear();
//            txtDeduction.Clear();
//            cmbMonth.SelectedIndex = -1;
//            cmbPayStatus.SelectedIndex = -1;
//        }
//    }
//}
