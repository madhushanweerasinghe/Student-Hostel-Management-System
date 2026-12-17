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
    public partial class RoomForm : Form
    {

        string conString = Properties.Settings.Default.conString;
        SqlConnection con;

        public RoomForm()
        {
            InitializeComponent();
            con = new SqlConnection(conString);
        }


        private void LoadRooms()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conString))
                {
                    string query = @"SELECT RoomID, RoomNumber, Block, Floor,
                                    Capacity, AvailableBeds, Status
                             FROM Rooms";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvRooms.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading rooms: " + ex.Message);
            }
        }
        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {

        }

        private void RoomForm_Load(object sender, EventArgs e)
        {
            cmbStatus.Items.Add("Available");
            cmbStatus.Items.Add("Full");
            cmbStatus.Items.Add("Maintenance");

            LoadRooms();
        }
        private bool ValidateRoom()
        {
            bool isValid = true;

            errorProvider1.Clear();

            // Room Number
            if (txtRoomNumber.Text.Trim() == "")
            {
                errorProvider1.SetError(
                    txtRoomNumber,
                    "Room number is required.");

                isValid = false;
            }

            // Block
            if (txtBlock.Text.Trim() == "")
            {
                errorProvider1.SetError(
                    txtBlock,
                    "Block is required.");

                isValid = false;
            }

            // Floor
            if (txtFloor.Text.Trim() == "")
            {
                errorProvider1.SetError(
                    txtFloor,
                    "Floor is required.");

                isValid = false;
            }
            else if (!int.TryParse(txtFloor.Text.Trim(), out int floor))
            {
                errorProvider1.SetError(
                    txtFloor,
                    "Floor must be a number.");

                isValid = false;
            }
            else if (floor < 0)
            {
                errorProvider1.SetError(
                    txtFloor,
                    "Floor cannot be negative.");

                isValid = false;
            }

            // Capacity
            if (txtCapacity.Text.Trim() == "")
            {
                errorProvider1.SetError(
                    txtCapacity,
                    "Capacity is required.");

                isValid = false;
            }
            else if (!int.TryParse(txtCapacity.Text.Trim(), out int capacity))
            {
                errorProvider1.SetError(
                    txtCapacity,
                    "Capacity must be a number.");

                isValid = false;
            }
            else if (capacity <= 0)
            {
                errorProvider1.SetError(
                    txtCapacity,
                    "Capacity must be greater than 0.");

                isValid = false;
            }

            // Available Beds
            if (txtAvailableBeds.Text.Trim() == "")
            {
                errorProvider1.SetError(
                    txtAvailableBeds,
                    "Available beds are required.");

                isValid = false;
            }
            else if (!int.TryParse(
                txtAvailableBeds.Text.Trim(),
                out int availableBeds))
            {
                errorProvider1.SetError(
                    txtAvailableBeds,
                    "Available beds must be a number.");

                isValid = false;
            }
            else if (availableBeds < 0)
            {
                errorProvider1.SetError(
                    txtAvailableBeds,
                    "Available beds cannot be negative.");

                isValid = false;
            }

            // Capacity vs Available Beds
            if (int.TryParse(txtCapacity.Text.Trim(), out int cap) &&
                int.TryParse(txtAvailableBeds.Text.Trim(), out int beds))
            {
                if (beds > cap)
                {
                    errorProvider1.SetError(
                        txtAvailableBeds,
                        "Available beds cannot exceed capacity.");

                    isValid = false;
                }
            }

            // Status
            if (cmbStatus.SelectedIndex == -1)
            {
                errorProvider1.SetError(
                    cmbStatus,
                    "Please select room status.");

                isValid = false;
            }

            return isValid;
        }

        private void ClearFields()
        {
            txtRoomID.Clear();
            txtRoomNumber.Clear();
            txtBlock.Clear();
            txtFloor.Clear();
            txtCapacity.Clear();
            txtAvailableBeds.Clear();

            cmbStatus.SelectedIndex = -1;

            txtRoomNumber.Focus();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

            if (!ValidateRoom())
            {
                return;
            }

            try
            {
                if (txtRoomNumber.Text.Trim() == "")
                {
                    MessageBox.Show("Enter Room Number.");
                    txtRoomNumber.Focus();
                    return;
                }

                if (txtBlock.Text.Trim() == "")
                {
                    MessageBox.Show("Enter Block.");
                    txtBlock.Focus();
                    return;
                }

                if (txtFloor.Text.Trim() == "")
                {
                    MessageBox.Show("Enter Floor.");
                    txtFloor.Focus();
                    return;
                }

                if (txtCapacity.Text.Trim() == "")
                {
                    MessageBox.Show("Enter Capacity.");
                    txtCapacity.Focus();
                    return;
                }

                if (txtAvailableBeds.Text.Trim() == "")
                {
                    MessageBox.Show("Enter Available Beds.");
                    txtAvailableBeds.Focus();
                    return;
                }

                if (cmbStatus.SelectedIndex == -1)
                {
                    MessageBox.Show("Select Room Status.");
                    cmbStatus.Focus();
                    return;
                }

                int capacity;
                int availableBeds;

                if (!int.TryParse(txtCapacity.Text.Trim(), out capacity))
                {
                    MessageBox.Show("Capacity must be a number.");
                    txtCapacity.Focus();
                    return;
                }

                if (!int.TryParse(txtAvailableBeds.Text.Trim(), out availableBeds))
                {
                    MessageBox.Show("Available Beds must be a number.");
                    txtAvailableBeds.Focus();
                    return;
                }

                if (capacity <= 0)
                {
                    MessageBox.Show("Capacity must be greater than 0.");
                    txtCapacity.Focus();
                    return;
                }

                if (availableBeds < 0 || availableBeds > capacity)
                {
                    MessageBox.Show("Available beds must be between 0 and capacity.");
                    txtAvailableBeds.Focus();
                    return;
                }

                using (SqlConnection con = new SqlConnection(conString))
                {
                    string query = @"INSERT INTO Rooms
                            (RoomNumber, Block, Floor, Capacity, AvailableBeds, Status)
                            VALUES
                            (@RoomNumber, @Block, @Floor, @Capacity, @AvailableBeds, @Status)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@RoomNumber", txtRoomNumber.Text.Trim());
                        cmd.Parameters.AddWithValue("@Block", txtBlock.Text.Trim());
                        cmd.Parameters.AddWithValue("@Floor", txtFloor.Text.Trim());
                        cmd.Parameters.AddWithValue("@Capacity", capacity);
                        cmd.Parameters.AddWithValue("@AvailableBeds", availableBeds);
                        cmd.Parameters.AddWithValue("@Status", cmbStatus.Text);

                        con.Open();

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Room added successfully!");

                LoadRooms();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding room: " + ex.Message);
            }
        }

        private void dgvRooms_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvRooms.Rows[e.RowIndex];

                txtRoomID.Text = row.Cells["RoomID"].Value?.ToString();
                txtRoomNumber.Text = row.Cells["RoomNumber"].Value?.ToString();
                txtBlock.Text = row.Cells["Block"].Value?.ToString();
                txtFloor.Text = row.Cells["Floor"].Value?.ToString();
                txtCapacity.Text = row.Cells["Capacity"].Value?.ToString();
                txtAvailableBeds.Text = row.Cells["AvailableBeds"].Value?.ToString();
                cmbStatus.Text = row.Cells["Status"].Value?.ToString();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!ValidateRoom())
            {
                return;
            }
            try
            {
                if (txtRoomID.Text.Trim() == "")
                {
                    MessageBox.Show("Select a room first.");
                    return;
                }

                int capacity;
                int availableBeds;

                if (!int.TryParse(txtCapacity.Text.Trim(), out capacity))
                {
                    MessageBox.Show("Capacity must be a number.");
                    txtCapacity.Focus();
                    return;
                }

                if (!int.TryParse(txtAvailableBeds.Text.Trim(), out availableBeds))
                {
                    MessageBox.Show("Available Beds must be a number.");
                    txtAvailableBeds.Focus();
                    return;
                }

                if (availableBeds < 0 || availableBeds > capacity)
                {
                    MessageBox.Show("Available beds must be between 0 and capacity.");
                    txtAvailableBeds.Focus();
                    return;
                }

                using (SqlConnection con = new SqlConnection(conString))
                {
                    string query = @"UPDATE Rooms
                             SET RoomNumber = @RoomNumber,
                                 Block = @Block,
                                 Floor = @Floor,
                                 Capacity = @Capacity,
                                 AvailableBeds = @AvailableBeds,
                                 Status = @Status
                             WHERE RoomID = @RoomID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@RoomID", txtRoomID.Text.Trim());
                        cmd.Parameters.AddWithValue("@RoomNumber", txtRoomNumber.Text.Trim());
                        cmd.Parameters.AddWithValue("@Block", txtBlock.Text.Trim());
                        cmd.Parameters.AddWithValue("@Floor", txtFloor.Text.Trim());
                        cmd.Parameters.AddWithValue("@Capacity", capacity);
                        cmd.Parameters.AddWithValue("@AvailableBeds", availableBeds);
                        cmd.Parameters.AddWithValue("@Status", cmbStatus.Text);

                        con.Open();

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Room updated successfully!");

                LoadRooms();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating room: " + ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtRoomID.Text.Trim() == "")
                {
                    MessageBox.Show("Select a room first.");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this room?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.No)
                {
                    return;
                }

                using (SqlConnection con = new SqlConnection(conString))
                {
                    string query = "DELETE FROM Rooms WHERE RoomID = @RoomID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@RoomID", txtRoomID.Text.Trim());

                        con.Open();

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Room deleted successfully!");

                LoadRooms();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Room cannot be deleted.\n" +
                    "It may already be used in room allocations.\n\n" +
                    "Details: " + ex.Message);
            }
        }

        private void txtSearch_TextAlignChanged(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conString))
                {
                    string query = @"SELECT RoomID, RoomNumber, Block, Floor,
                                    Capacity, AvailableBeds, Status
                             FROM Rooms
                             WHERE RoomNumber LIKE @Search
                             OR Block LIKE @Search
                             OR Status LIKE @Search";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);

                    da.SelectCommand.Parameters.AddWithValue(
                        "@Search",
                        "%" + txtSearch.Text.Trim() + "%");

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvRooms.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching rooms: " + ex.Message);
            }
        }
    }
}
