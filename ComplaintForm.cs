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

namespace StudentHostelManagementSystem
{
    public partial class ComplaintForm : Form
    {

        string conString = Properties.Settings.Default.conString;
        SqlConnection con;

        public ComplaintForm()
        {
            InitializeComponent();
            con = new SqlConnection(conString);
        }

        private void ComplaintForm_Load(object sender, EventArgs e)
        {
            cmbStatus.Items.Add("Pending");
            cmbStatus.Items.Add("In Progress");
            cmbStatus.Items.Add("Resolved");

            LoadStudents();
            LoadComplaints();

            cmbStatus.SelectedIndex = 0;
        }

        private bool ValidateComplaint()
        {
            bool isValid = true;

            errorProvider1.Clear();

            // Student
            if (cmbStudent.SelectedIndex == -1 ||
                cmbStudent.SelectedValue == null)
            {
                errorProvider1.SetError(
                    cmbStudent,
                    "Please select a student.");

                isValid = false;
            }

            // Complaint
            if (txtComplaint.Text.Trim() == "")
            {
                errorProvider1.SetError(
                    txtComplaint,
                    "Complaint is required.");

                isValid = false;
            }
            else if (txtComplaint.Text.Trim().Length < 5)
            {
                errorProvider1.SetError(
                    txtComplaint,
                    "Complaint must contain at least 5 characters.");

                isValid = false;
            }

            // Date
            if (dtpComplaintDate.Value.Date >
                DateTime.Now.Date)
            {
                errorProvider1.SetError(
                    dtpComplaintDate,
                    "Complaint date cannot be in the future.");

                isValid = false;
            }

            // Status
            if (cmbStatus.SelectedIndex == -1)
            {
                errorProvider1.SetError(
                    cmbStatus,
                    "Please select a status.");

                isValid = false;
            }

            return isValid;
        }


        private void LoadStudents()
        {
            try
            {
                using (SqlConnection con =
                    new SqlConnection(conString))
                {
                    string query =
                        "SELECT StudentID, StudentName FROM Students";

                    SqlDataAdapter da =
                        new SqlDataAdapter(query, con);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    cmbStudent.DataSource = dt;
                    cmbStudent.DisplayMember = "StudentName";
                    cmbStudent.ValueMember = "StudentID";

                    cmbStudent.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading students: " + ex.Message);
            }
        }

        private void LoadComplaints()
        {
            try
            {
                using (SqlConnection con =
                    new SqlConnection(conString))
                {
                    string query = @"
                SELECT
                    c.ComplaintID,
                    c.StudentID,
                    s.StudentName,
                    c.ComplaintText,
                    c.ComplaintDate,
                    c.Status
                FROM Complaints c
                INNER JOIN Students s
                    ON c.StudentID = s.StudentID";

                    SqlDataAdapter da =
                        new SqlDataAdapter(query, con);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvComplaints.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading complaints: " +
                    ex.Message);
            }
        }

        private void ClearFields()
        {
            txtComplaintID.Clear();

            cmbStudent.SelectedIndex = -1;

            txtComplaint.Clear();

            dtpComplaintDate.Value =
                DateTime.Now;

            cmbStatus.SelectedIndex = 0;

            errorProvider1.Clear();
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateComplaint())
            {
                return;
            }

            try
            {
                string studentID =
                    cmbStudent.SelectedValue.ToString();

                string complaintText =
                    txtComplaint.Text.Trim();

                string status =
                    cmbStatus.Text;

                using (SqlConnection con =
                    new SqlConnection(conString))
                {
                    string query = @"
                INSERT INTO Complaints
                (
                    StudentID,
                    ComplaintText,
                    ComplaintDate,
                    Status
                )
                VALUES
                (
                    @StudentID,
                    @ComplaintText,
                    @ComplaintDate,
                    @Status
                )";

                    using (SqlCommand cmd =
                        new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue(
                            "@StudentID",
                            studentID);

                        cmd.Parameters.AddWithValue(
                            "@ComplaintText",
                            complaintText);

                        cmd.Parameters.AddWithValue(
                            "@ComplaintDate",
                            dtpComplaintDate.Value.Date);

                        cmd.Parameters.AddWithValue(
                            "@Status",
                            status);

                        con.Open();

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Complaint added successfully!");

                LoadComplaints();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error adding complaint: " +
                    ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void dgvComplaints_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row =
                    dgvComplaints.Rows[e.RowIndex];

                txtComplaintID.Text =
                    row.Cells["ComplaintID"]
                       .Value?.ToString();

                cmbStudent.SelectedValue =
                    row.Cells["StudentID"]
                       .Value?.ToString();

                txtComplaint.Text =
                    row.Cells["ComplaintText"]
                       .Value?.ToString();

                dtpComplaintDate.Value =
                    Convert.ToDateTime(
                        row.Cells["ComplaintDate"]
                           .Value);

                cmbStatus.Text =
                    row.Cells["Status"]
                       .Value?.ToString();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtComplaintID.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Please select a complaint first.");

                return;
            }

            if (!ValidateComplaint())
            {
                return;
            }

            try
            {
                int complaintID =
                    Convert.ToInt32(
                        txtComplaintID.Text);

                string studentID =
                    cmbStudent.SelectedValue.ToString();

                string complaintText =
                    txtComplaint.Text.Trim();

                string status =
                    cmbStatus.Text;

                using (SqlConnection con =
                    new SqlConnection(conString))
                {
                    string query = @"
                UPDATE Complaints
                SET StudentID = @StudentID,
                    ComplaintText = @ComplaintText,
                    ComplaintDate = @ComplaintDate,
                    Status = @Status
                WHERE ComplaintID = @ComplaintID";

                    using (SqlCommand cmd =
                        new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue(
                            "@ComplaintID",
                            complaintID);

                        cmd.Parameters.AddWithValue(
                            "@StudentID",
                            studentID);

                        cmd.Parameters.AddWithValue(
                            "@ComplaintText",
                            complaintText);

                        cmd.Parameters.AddWithValue(
                            "@ComplaintDate",
                            dtpComplaintDate.Value.Date);

                        cmd.Parameters.AddWithValue(
                            "@Status",
                            status);

                        con.Open();

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Complaint updated successfully!");

                LoadComplaints();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error updating complaint: " +
                    ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtComplaintID.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Please select a complaint first.");

                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this complaint?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.No)
            {
                return;
            }

            try
            {
                int complaintID =
                    Convert.ToInt32(
                        txtComplaintID.Text);

                using (SqlConnection con =
                    new SqlConnection(conString))
                {
                    string query =
                        "DELETE FROM Complaints " +
                        "WHERE ComplaintID = @ComplaintID";

                    using (SqlCommand cmd =
                        new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue(
                            "@ComplaintID",
                            complaintID);

                        con.Open();

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Complaint deleted successfully!");

                LoadComplaints();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error deleting complaint: " +
                    ex.Message);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con =
                    new SqlConnection(conString))
                {
                    string query = @"
                SELECT
                    c.ComplaintID,
                    c.StudentID,
                    s.StudentName,
                    c.ComplaintText,
                    c.ComplaintDate,
                    c.Status
                FROM Complaints c
                INNER JOIN Students s
                    ON c.StudentID = s.StudentID
                WHERE c.StudentID LIKE @Search
                   OR s.StudentName LIKE @Search
                   OR c.ComplaintText LIKE @Search
                   OR c.Status LIKE @Search";

                    SqlDataAdapter da =
                        new SqlDataAdapter(query, con);

                    da.SelectCommand.Parameters.AddWithValue(
                        "@Search",
                        "%" + txtSearch.Text.Trim() + "%");

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvComplaints.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error searching complaints: " +
                    ex.Message);
            }
        }
    }
}
