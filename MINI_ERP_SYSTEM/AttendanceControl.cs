using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MINI_ERP_SYSTEM
{
    public partial class AttendanceControl : UserControl
    {
        public AttendanceControl()
        {
            InitializeComponent();
        }

        private void pnlActiveEmployees_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtEmpId.Clear();
            txtEmpName.Clear();
            dtpDate.Value = DateTime.Now;
            dtpCheckIn.Value = DateTime.Now;
            dtpCheckOut.Value = DateTime.Now;
            cmbStatus.SelectedIndex = -1;

        }


    }
}
//using System;
//using System.Data;
//using System.Drawing;
//using System.Windows.Forms;

//namespace MINI_ERP_SYSTEM
//{
//    public partial class AttendanceControl : UserControl
//    {
//        public AttendanceControl()
//        {
//            InitializeComponent();

//            // Extra column for check-out time
//            dgvAttendance.Columns.Add("colCheckOut", "Check-out");

//            // Connect the events (no need to change the designer)
//            btnSave.Click += btnSave_Click;
//            btnMark.Click += btnMark_Click;
//            txtEmpId.Leave += txtEmpId_Leave;
//            dtpDate.ValueChanged += dtpDate_ValueChanged;
//            dgvAttendance.CellClick += dgvAttendance_CellClick;

//            LoadAttendance();
//            LoadCounts();
//        }

//        // Show attendance of the selected date
//        private void LoadAttendance()
//        {
//            string query = "SELECT A.EmployeeID, E.EmployeeName, E.Department, A.CheckIn, A.CheckOut, A.Status "
//                + "FROM Attendance A INNER JOIN Employees E ON A.EmployeeID = E.EmployeeID "
//                + "WHERE A.AttendanceDate='" + dtpDate.Value.ToString("yyyy-MM-dd") + "'";
//            DataTable dt = DB.GetData(query);

//            dgvAttendance.Rows.Clear();
//            foreach (DataRow row in dt.Rows)
//            {
//                dgvAttendance.Rows.Add(
//                    row["EmployeeID"],
//                    row["EmployeeName"],
//                    row["Department"],
//                    ShowTime(row["CheckIn"]),
//                    row["Status"],
//                    ShowTime(row["CheckOut"]));
//            }
//        }

//        private string ShowTime(object value)
//        {
//            if (value == DBNull.Value)
//                return "";
//            return ((TimeSpan)value).ToString(@"hh\:mm");
//        }

//        // Cards on the top (today)
//        private void LoadCounts()
//        {
//            lblPresent.Text = CountToday("Present");
//            lblAbsent.Text = CountToday("Absent");
//            lblLeave.Text = CountToday("Leave");
//        }

//        private string CountToday(string status)
//        {
//            string query = "SELECT COUNT(*) FROM Attendance WHERE Status='" + status
//                + "' AND AttendanceDate='" + DateTime.Today.ToString("yyyy-MM-dd") + "'";
//            return DB.GetData(query).Rows[0][0].ToString();
//        }

//        // Fill the name automatically from Employee ID
//        private void txtEmpId_Leave(object sender, EventArgs e)
//        {
//            txtEmpName.Text = "";
//            if (txtEmpId.Text == "")
//                return;

//            DataTable dt = DB.GetData("SELECT EmployeeName FROM Employees WHERE EmployeeID='" + txtEmpId.Text + "' AND Status='Active'");
//            if (dt.Rows.Count > 0)
//                txtEmpName.Text = dt.Rows[0]["EmployeeName"].ToString();
//            else
//                MessageBox.Show("No active employee found with this ID");
//        }

//        private void btnMark_Click(object sender, EventArgs e)
//        {
//            ClearFields();
//            cmbStatus.Text = "Present";
//            txtEmpId.Focus();
//        }

//        // Saves new attendance, or updates it if already saved for that date
//        private void btnSave_Click(object sender, EventArgs e)
//        {
//            if (txtEmpId.Text == "")
//            {
//                MessageBox.Show("Please enter Employee ID");
//                return;
//            }
//            DataTable emp = DB.GetData("SELECT EmployeeName FROM Employees WHERE EmployeeID='" + txtEmpId.Text + "' AND Status='Active'");
//            if (emp.Rows.Count == 0)
//            {
//                MessageBox.Show("No active employee found with this ID");
//                return;
//            }
//            if (cmbStatus.Text == "")
//            {
//                MessageBox.Show("Please select Status");
//                return;
//            }
//            if (dtpDate.Value.Date > DateTime.Today)
//            {
//                MessageBox.Show("You cannot mark attendance for a future date");
//                return;
//            }

//            string checkIn = "NULL";
//            string checkOut = "NULL";
//            if (cmbStatus.Text == "Present")
//            {
//                string inTime = dtpCheckIn.Value.ToString("HH:mm");
//                string outTime = dtpCheckOut.Value.ToString("HH:mm");
//                checkIn = "'" + inTime + "'";

//                // Same time means the employee has not checked out yet
//                if (outTime != inTime)
//                {
//                    if (string.Compare(outTime, inTime) < 0)
//                    {
//                        MessageBox.Show("Check-out time must be after check-in time");
//                        return;
//                    }
//                    checkOut = "'" + outTime + "'";
//                }
//            }

//            string date = dtpDate.Value.ToString("yyyy-MM-dd");
//            string where = " WHERE EmployeeID='" + txtEmpId.Text + "' AND AttendanceDate='" + date + "'";

//            if (DB.GetData("SELECT * FROM Attendance" + where).Rows.Count == 0)
//            {
//                DB.RunQuery("INSERT INTO Attendance (EmployeeID,AttendanceDate,CheckIn,CheckOut,Status) VALUES ('"
//                    + txtEmpId.Text + "','" + date + "'," + checkIn + "," + checkOut + ",'" + cmbStatus.Text + "')");
//                MessageBox.Show("Attendance saved");
//            }
//            else
//            {
//                DB.RunQuery("UPDATE Attendance SET CheckIn=" + checkIn + ", CheckOut=" + checkOut
//                    + ", Status='" + cmbStatus.Text + "'" + where);
//                MessageBox.Show("Attendance updated");
//            }

//            DateTime savedDate = dtpDate.Value;
//            ClearFields();
//            dtpDate.Value = savedDate;   // stay on the same date
//            LoadAttendance();
//            LoadCounts();
//        }

//        // Click a row to edit it (for example to add check-out time)
//        private void dgvAttendance_CellClick(object sender, DataGridViewCellEventArgs e)
//        {
//            if (e.RowIndex < 0)
//                return;

//            DataGridViewRow row = dgvAttendance.Rows[e.RowIndex];
//            txtEmpId.Text = row.Cells[0].Value.ToString();
//            txtEmpName.Text = row.Cells[1].Value.ToString();
//            cmbStatus.Text = row.Cells[4].Value.ToString();

//            string inTime = row.Cells[3].Value.ToString();
//            string outTime = row.Cells[5].Value.ToString();
//            if (inTime != "")
//                dtpCheckIn.Value = DateTime.Today + TimeSpan.Parse(inTime);
//            if (outTime != "")
//                dtpCheckOut.Value = DateTime.Today + TimeSpan.Parse(outTime);
//            else
//                dtpCheckOut.Value = DateTime.Now;
//        }

//        private void dtpDate_ValueChanged(object sender, EventArgs e)
//        {
//            LoadAttendance();
//        }

//        private void ClearFields()
//        {
//            txtEmpId.Clear();
//            txtEmpName.Clear();
//            dtpDate.Value = DateTime.Now;
//            dtpCheckIn.Value = DateTime.Now;
//            dtpCheckOut.Value = dtpCheckIn.Value;
//            cmbStatus.SelectedIndex = -1;
//        }

//        private void btnClear_Click(object sender, EventArgs e)
//        {
//            ClearFields();
//        }

//        // These are already used by the designer, so keep them
//        private void pnlActiveEmployees_Paint(object sender, PaintEventArgs e)
//        {

//        }

//        private void label3_Click(object sender, EventArgs e)
//        {

//        }

//        private void label6_Click(object sender, EventArgs e)
//        {

//        }
//    }
//}
