using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MINI_ERP_SYSTEM
{
    public partial class AddEmployeeForm : Form
    {
        string EmployeeId, EmployeeName, Email, Phone, Gender, Department, Designation, Status;
        DateTime JoiningDate;
        decimal Salary;
        int DepartmentID;

        public void LoadDepartments()
        {
            using (SqlConnection conn = new SqlConnection(@"Data Source=localhost\SQLEXPRESS;Initial Catalog=GarmentsERP;Integrated Security=True;TrustServerCertificate=True;"))
            {
                conn.Open();

                string query = "SELECT DepartmentID, DepartmentName FROM Departments";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();

                da.Fill(dt);

                cmbDepartment.DataSource = dt;
                cmbDepartment.DisplayMember = "DepartmentName";
                cmbDepartment.ValueMember = "DepartmentID";
            }
        }
        public AddEmployeeForm()
        {
            InitializeComponent();
            LoadDepartments();
        }
        private void txtname_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       
        private void Connect()
        {
            //SqlConnection conn = new SqlConnection(@"Data Source=localhost\SQLEXPRESS;Initial Catalog=GarmentsERP;Integrated Security=True;TrustServerCertificate=True;");
            SqlConnection conn = new SqlConnection(
                @"Data Source=192.168.0.191,1433;
      Initial Catalog=GarmentsERP;
      User ID=erpuser;
      Password=1234;
      TrustServerCertificate=True;");
            conn.Open();
            string query = "INSERT INTO Employees (EmployeeId,EmployeeName, Email, Phone,Gender,Department,DepartmentID,JoiningDate,Salary,Designation,Status) VALUES ('" + EmployeeId + "','" + EmployeeName + "', '" + Email + "', '" + Phone + "','" + Gender + "','" + Department + "','" + DepartmentID + "','" + JoiningDate + "','" + Salary + "','" + Designation + "','" + Status + "')";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.ExecuteNonQuery();
         
            conn.Close();
            MessageBox.Show("Employee Added Successfully");

        }
       
            private void btnSave_Click(object sender, EventArgs e)
        {
            lblEmpIDError.Text = "";
            lblEmpNameError.Text = "";
            lblEmailError.Text = "";
            lblPhoneError.Text = "";
            lblGenderError.Text = "";
            lblDepartmentError.Text = "";
            lblSalaryError.Text = "";
            lblDesignationError.Text = "";
            lblStatusError.Text = "";

            if (txtEmpID.Text == "")
                lblEmpIDError.Text = "Please enter Employee ID";
            else
                EmployeeId = txtEmpID.Text;

            if (txtname.Text == "")
                lblEmpNameError.Text = "Please enter Employee Name";
            else
                EmployeeName = txtname.Text;

            if (txtEmail.Text == "")
                lblEmailError.Text = "Please enter Email";
            else
                Email = txtEmail.Text;

            if (txtPhone.Text == "")
                lblPhoneError.Text = "Please enter Phone";
            else
                Phone = txtPhone.Text;

            if (cmbGender.Text == "")
                lblGenderError.Text = "Please select Gender";
            else
                Gender = cmbGender.Text;

            if (cmbDepartment.Text == "")
                lblDepartmentError.Text = "Please select Department";
            else
            {
                Department = cmbDepartment.Text;
                DepartmentID = Convert.ToInt32(cmbDepartment.SelectedValue);
            }

            JoiningDate = dtpJoiningDate.Value.Date;

            if (numSalary.Value <= 0)
                lblSalaryError.Text = "Please enter valid Salary";
            else
                Salary = numSalary.Value;

            if (cmbDesignation.Text == "")
                lblDesignationError.Text = "Please select Designation";
            else
                Designation = cmbDesignation.Text;

            if (cmbStatus.Text == "")
                lblStatusError.Text = "Please select Status";
            else
                Status = cmbStatus.Text;

            if (lblEmpIDError.Text == "" &&
                lblEmpNameError.Text == "" &&
                lblEmailError.Text == "" &&
                lblPhoneError.Text == "" &&
                lblGenderError.Text == "" &&
                lblDepartmentError.Text == "" &&
                lblSalaryError.Text == "" &&
                lblDesignationError.Text == "" &&
                lblStatusError.Text == "")
            {
               

                Connect();
            }
        }
    }



    }

