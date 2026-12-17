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

    public partial class AllocationForm : Form
    {


        string conString = Properties.Settings.Default.conString;
        SqlConnection con;

        public AllocationForm()
        {
            InitializeComponent();
            con = new SqlConnection(conString);
        }

        private void LoadStudents()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conString))
                {
                    string query = "SELECT StudentID, StudentName FROM Students";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);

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
                MessageBox.Show("Error loading students: " + ex.Message);
            }
        }

        private void LoadRooms()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conString))
                {
                    string query = @"SELECT RoomID, RoomNumber
                             FROM Rooms
                             WHERE AvailableBeds > 0
                             AND Status = 'Available'";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    cmbRoom.DataSource = dt;
                    cmbRoom.DisplayMember = "RoomNumber";
                    cmbRoom.ValueMember = "RoomID";
                    cmbRoom.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading rooms: " + ex.Message);
            }
        }

        private void LoadAllocations()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conString))
                {
                    string query = @"
                SELECT 
                    a.AllocationID,
                    a.StudentID,
                    s.StudentName,
                    a.RoomID,
                    r.RoomNumber,
                    a.AllocationDate
                FROM Allocations a
                INNER JOIN Students s
                    ON a.StudentID = s.StudentID
                INNER JOIN Rooms r
                    ON a.RoomID = r.RoomID";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvAllocations.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading allocations: " + ex.Message);
            }
        }


        private void AllocationForm_Load(object sender, EventArgs e)
        {
            LoadStudents();
            LoadRooms();
            LoadAllocations();
        }

        private bool ValidateVacate()
        {
            errorProvider1.Clear();

            if (txtAllocationID.Text.Trim() == "")
            {
                errorProvider1.SetError(
                    dgvAllocations,
                    "Please select an allocation first.");

                return false;
            }

            return true;
        }
        private void ClearFields()
        {
            txtAllocationID.Clear();

            cmbStudent.SelectedIndex = -1;
            cmbRoom.SelectedIndex = -1;

            dtpAllocationDate.Value = DateTime.Now;
        }

        private bool ValidateAllocation()
        {
            bool isValid = true;

            errorProvider1.Clear();

            // Student validation
            if (cmbStudent.SelectedIndex == -1 ||
                cmbStudent.SelectedValue == null)
            {
                errorProvider1.SetError(
                    cmbStudent,
                    "Please select a student.");

                isValid = false;
            }

            // Room validation
            if (cmbRoom.SelectedIndex == -1 ||
                cmbRoom.SelectedValue == null)
            {
                errorProvider1.SetError(
                    cmbRoom,
                    "Please select a room.");

                isValid = false;
            }

            // Date validation
            if (dtpAllocationDate.Value.Date > DateTime.Now.Date)
            {
                errorProvider1.SetError(
                    dtpAllocationDate,
                    "Allocation date cannot be a future date.");

                isValid = false;
            }

            return isValid;
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateAllocation())
            {
                return;
            }

            if (cmbStudent.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a student.");
                cmbStudent.Focus();
                return;
            }

            if (cmbRoom.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a room.");
                cmbRoom.Focus();
                return;
            }

            try
            {
                string studentID = cmbStudent.SelectedValue.ToString();
                int roomID = Convert.ToInt32(cmbRoom.SelectedValue);

                using (SqlConnection con = new SqlConnection(conString))
                {
                    con.Open();

                    // Check whether student is already allocated
                    string checkQuery =
                        "SELECT COUNT(*) FROM Allocations WHERE StudentID = @StudentID";

                    using (SqlCommand checkCmd =
                        new SqlCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue(
                            "@StudentID", studentID);

                        int existingAllocation =
                            (int)checkCmd.ExecuteScalar();

                        if (existingAllocation > 0)
                        {
                            MessageBox.Show(
                                "This student is already allocated to a room.");

                            return;
                        }
                    }

                    // Check available beds
                    string roomQuery =
                        "SELECT AvailableBeds FROM Rooms WHERE RoomID = @RoomID";

                    int availableBeds;

                    using (SqlCommand roomCmd =
                        new SqlCommand(roomQuery, con))
                    {
                        roomCmd.Parameters.AddWithValue(
                            "@RoomID", roomID);

                        availableBeds =
                            Convert.ToInt32(roomCmd.ExecuteScalar());
                    }

                    if (availableBeds <= 0)
                    {
                        MessageBox.Show("This room is full.");
                        return;
                    }

                    // Insert allocation
                    string insertQuery = @"
                INSERT INTO Allocations
                (StudentID, RoomID, AllocationDate)
                VALUES
                (@StudentID, @RoomID, @AllocationDate)";

                    using (SqlCommand insertCmd =
                        new SqlCommand(insertQuery, con))
                    {
                        insertCmd.Parameters.AddWithValue(
                            "@StudentID", studentID);

                        insertCmd.Parameters.AddWithValue(
                            "@RoomID", roomID);

                        insertCmd.Parameters.AddWithValue(
                            "@AllocationDate",
                            dtpAllocationDate.Value.Date);

                        insertCmd.ExecuteNonQuery();
                    }

                    // Reduce available beds
                    string updateRoomQuery = @"
                UPDATE Rooms
                SET AvailableBeds = AvailableBeds - 1
                WHERE RoomID = @RoomID";

                    using (SqlCommand updateCmd =
                        new SqlCommand(updateRoomQuery, con))
                    {
                        updateCmd.Parameters.AddWithValue(
                            "@RoomID", roomID);

                        updateCmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Student allocated successfully!");

                LoadAllocations();
                LoadRooms();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error allocating student: " + ex.Message);
            }
        }

        private void dgvAllocations_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex >= 0)
    {
                DataGridViewRow row =
                    dgvAllocations.Rows[e.RowIndex];

                txtAllocationID.Text =
                    row.Cells["AllocationID"].Value?.ToString();

                cmbStudent.SelectedValue =
                    row.Cells["StudentID"].Value?.ToString();

                cmbRoom.SelectedValue =
                    Convert.ToInt32(
                        row.Cells["RoomID"].Value);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {

            if (!ValidateVacate())
            {
                return;
            }

            if (txtAllocationID.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Please select an allocation first.");

                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to vacate this student?",
                "Confirm Vacate",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                return;
            }

            try
            {
                int allocationID =
                    Convert.ToInt32(txtAllocationID.Text);

                int roomID =
                    Convert.ToInt32(cmbRoom.SelectedValue);

                using (SqlConnection con =
                    new SqlConnection(conString))
                {
                    con.Open();

                    // Delete allocation
                    string deleteQuery =
                        "DELETE FROM Allocations " +
                        "WHERE AllocationID = @AllocationID";

                    using (SqlCommand deleteCmd =
                        new SqlCommand(deleteQuery, con))
                    {
                        deleteCmd.Parameters.AddWithValue(
                            "@AllocationID",
                            allocationID);

                        deleteCmd.ExecuteNonQuery();
                    }

                    // Increase available beds
                    string updateQuery = @"
                UPDATE Rooms
                SET AvailableBeds = AvailableBeds + 1
                WHERE RoomID = @RoomID";

                    using (SqlCommand updateCmd =
                        new SqlCommand(updateQuery, con))
                    {
                        updateCmd.Parameters.AddWithValue(
                            "@RoomID", roomID);

                        updateCmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Student vacated successfully!");

                LoadAllocations();
                LoadRooms();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error vacating student: " + ex.Message);
            }
        }
    }
}
