using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Text.RegularExpressions;

namespace StudentHostelManagementSystem
{
    public partial class StudentForm : Form
    {

        string conString = Properties.Settings.Default.conString;
        SqlConnection con;
        public StudentForm()
        {
            InitializeComponent();
            con = new SqlConnection(conString);
        }

        private void StudentForm_Load(object sender, EventArgs e)
        {
            cmbGender.Items.Add("Male");
            cmbGender.Items.Add("Female");

            LoadStudents();
        }


        private void LoadStudents()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conString))
                {
                    string query = "SELECT StudentID, StudentName, NIC, Gender, Faculty, Department, Phone, Email FROM Students";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvStudents.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading students: " + ex.Message);
            }
        }

        private void ClearFields()
        {
            txtStudentID.Clear();
            txtStudentName.Clear();
            txtNIC.Clear();

            cmbGender.SelectedIndex = -1;

            txtFaculty.Clear();
            txtDepartment.Clear();
            txtPhone.Clear();
            txtEmail.Clear();

            txtStudentID.Focus();
        }


        private bool ValidateStudent()
        {
            bool isValid = true;

            errorProvider1.Clear();

            // Student ID
            if (txtStudentID.Text.Trim() == "")
            {
                errorProvider1.SetError(txtStudentID, "Student ID is required.");
                isValid = false;
            }

            // Student Name
            if (txtStudentName.Text.Trim() == "")
            {
                errorProvider1.SetError(txtStudentName, "Student name is required.");
                isValid = false;
            }
            else if (!Regex.IsMatch(txtStudentName.Text.Trim(), @"^[a-zA-Z\s]+$"))
            {
                errorProvider1.SetError(txtStudentName, "Name can contain letters and spaces only.");
                isValid = false;
            }

            // NIC
            if (txtNIC.Text.Trim() == "")
            {
                errorProvider1.SetError(txtNIC, "NIC is required.");
                isValid = false;
            }
            else if (!Regex.IsMatch(txtNIC.Text.Trim(), @"^(\d{9}[Vv]|\d{12})$"))
            {
                errorProvider1.SetError(txtNIC, "Enter a valid NIC.");
                isValid = false;
            }

            // Gender
            if (cmbGender.SelectedIndex == -1)
            {
                errorProvider1.SetError(cmbGender, "Please select gender.");
                isValid = false;
            }

            // Faculty
            if (txtFaculty.Text.Trim() == "")
            {
                errorProvider1.SetError(txtFaculty, "Faculty is required.");
                isValid = false;
            }

            // Department
            if (txtDepartment.Text.Trim() == "")
            {
                errorProvider1.SetError(txtDepartment, "Department is required.");
                isValid = false;
            }

            // Phone
            if (txtPhone.Text.Trim() == "")
            {
                errorProvider1.SetError(txtPhone, "Phone number is required.");
                isValid = false;
            }
            else if (!Regex.IsMatch(txtPhone.Text.Trim(), @"^0\d{9}$"))
            {
                errorProvider1.SetError(txtPhone, "Enter a valid 10-digit phone number.");
                isValid = false;
            }

            // Email
            if (txtEmail.Text.Trim() == "")
            {
                errorProvider1.SetError(txtEmail, "Email is required.");
                isValid = false;
            }
            else if (!Regex.IsMatch(txtEmail.Text.Trim(),
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                errorProvider1.SetError(txtEmail, "Enter a valid email address.");
                isValid = false;
            }

            return isValid;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

            if (!ValidateStudent())
            {
                return;
            }

            try
            {
                if (txtStudentID.Text.Trim() == "")
                {
                    MessageBox.Show("Enter Student ID.");
                    txtStudentID.Focus();
                    return;
                }

                if (txtStudentName.Text.Trim() == "")
                {
                    MessageBox.Show("Enter Student Name.");
                    txtStudentName.Focus();
                    return;
                }

                if (txtNIC.Text.Trim() == "")
                {
                    MessageBox.Show("Enter NIC.");
                    txtNIC.Focus();
                    return;
                }

                if (cmbGender.SelectedIndex == -1)
                {
                    MessageBox.Show("Select Gender.");
                    cmbGender.Focus();
                    return;
                }

                if (txtFaculty.Text.Trim() == "")
                {
                    MessageBox.Show("Enter Faculty.");
                    txtFaculty.Focus();
                    return;
                }

                if (txtDepartment.Text.Trim() == "")
                {
                    MessageBox.Show("Enter Department.");
                    txtDepartment.Focus();
                    return;
                }

                if (txtPhone.Text.Trim() == "")
                {
                    MessageBox.Show("Enter Phone Number.");
                    txtPhone.Focus();
                    return;
                }

                if (txtEmail.Text.Trim() == "")
                {
                    MessageBox.Show("Enter Email.");
                    txtEmail.Focus();
                    return;
                }

                using (SqlConnection con = new SqlConnection(conString))
                {
                    string query = @"INSERT INTO Students
                            (StudentID, StudentName, NIC, Gender, Faculty, Department, Phone, Email)
                            VALUES
                            (@StudentID, @StudentName, @NIC, @Gender, @Faculty, @Department, @Phone, @Email)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@StudentID", txtStudentID.Text.Trim());
                        cmd.Parameters.AddWithValue("@StudentName", txtStudentName.Text.Trim());
                        cmd.Parameters.AddWithValue("@NIC", txtNIC.Text.Trim());
                        cmd.Parameters.AddWithValue("@Gender", cmbGender.Text);
                        cmd.Parameters.AddWithValue("@Faculty", txtFaculty.Text.Trim());
                        cmd.Parameters.AddWithValue("@Department", txtDepartment.Text.Trim());
                        cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
                        cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());

                        con.Open();

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Student added successfully!");

                LoadStudents();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding student: " + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvStudents.Rows[e.RowIndex];

                txtStudentID.Text = row.Cells["StudentID"].Value?.ToString();
                txtStudentName.Text = row.Cells["StudentName"].Value?.ToString();
                txtNIC.Text = row.Cells["NIC"].Value?.ToString();
                cmbGender.Text = row.Cells["Gender"].Value?.ToString();
                txtFaculty.Text = row.Cells["Faculty"].Value?.ToString();
                txtDepartment.Text = row.Cells["Department"].Value?.ToString();
                txtPhone.Text = row.Cells["Phone"].Value?.ToString();
                txtEmail.Text = row.Cells["Email"].Value?.ToString();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!ValidateStudent())
            {
                return;
            }
            try
            {
                if (txtStudentID.Text.Trim() == "")
                {
                    MessageBox.Show("Select a student first.");
                    return;
                }

                using (SqlConnection con = new SqlConnection(conString))
                {
                    string query = @"UPDATE Students
                             SET StudentName = @StudentName,
                                 NIC = @NIC,
                                 Gender = @Gender,
                                 Faculty = @Faculty,
                                 Department = @Department,
                                 Phone = @Phone,
                                 Email = @Email
                             WHERE StudentID = @StudentID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@StudentID", txtStudentID.Text.Trim());
                        cmd.Parameters.AddWithValue("@StudentName", txtStudentName.Text.Trim());
                        cmd.Parameters.AddWithValue("@NIC", txtNIC.Text.Trim());
                        cmd.Parameters.AddWithValue("@Gender", cmbGender.Text);
                        cmd.Parameters.AddWithValue("@Faculty", txtFaculty.Text.Trim());
                        cmd.Parameters.AddWithValue("@Department", txtDepartment.Text.Trim());
                        cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
                        cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());

                        con.Open();

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Student updated successfully!");

                LoadStudents();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating student: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtStudentID.Text.Trim() == "")
                {
                    MessageBox.Show("Select a student first.");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this student?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.No)
                {
                    return;
                }

                using (SqlConnection con = new SqlConnection(conString))
                {
                    string query = "DELETE FROM Students WHERE StudentID = @StudentID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@StudentID", txtStudentID.Text.Trim());

                        con.Open();

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Student deleted successfully!");

                LoadStudents();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting student: " + ex.Message);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conString))
                {
                    string query = @"SELECT StudentID, StudentName, NIC, Gender,
                                    Faculty, Department, Phone, Email
                             FROM Students
                             WHERE StudentID LIKE @Search
                             OR StudentName LIKE @Search
                             OR NIC LIKE @Search";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);

                    da.SelectCommand.Parameters.AddWithValue(
                        "@Search",
                        "%" + txtSearch.Text.Trim() + "%");

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvStudents.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching students: " + ex.Message);
            }
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
