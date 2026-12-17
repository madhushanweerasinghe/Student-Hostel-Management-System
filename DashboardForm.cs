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
    public partial class DashboardForm : Form
    {
        string conString = Properties.Settings.Default.conString;
        SqlConnection con;
        public DashboardForm()
        {
            InitializeComponent();
            con = new SqlConnection(conString);

            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            StudentForm form = new StudentForm();
            form.ShowDialog();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            RoomForm form = new RoomForm();
            form.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            AllocationForm form = new AllocationForm();
            form.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            PaymentForm form = new PaymentForm();
            form.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            ComplaintForm form = new ComplaintForm();
            form.ShowDialog();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            ReportForm form = new ReportForm();
            form.ShowDialog();
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            LoadTotalStudents();
            LoadTotalRooms();
            LoadAvailableRooms();
            LoadAllocatedStudents();
            LoadTotalPayments();
            LoadPendingComplaints();
        }

        private void LoadTotalStudents()
        {
            try
            {
                using (SqlConnection con =
                    new SqlConnection(conString))
                {
                    string query =
                        "SELECT COUNT(*) FROM Students";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    con.Open();

                    int totalStudents =
                        Convert.ToInt32(cmd.ExecuteScalar());

                    lblTotalStudents.Text =
                        totalStudents.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading students: " +
                    ex.Message);
            }
        }

        private void LoadTotalRooms()
        {
            try
            {
                using (SqlConnection con =
                    new SqlConnection(conString))
                {
                    string query =
                        "SELECT COUNT(*) FROM Rooms";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    con.Open();

                    int totalRooms =
                        Convert.ToInt32(cmd.ExecuteScalar());

                    lblTotalRooms.Text =
                        totalRooms.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading rooms: " +
                    ex.Message);
            }
        }


        private void LoadAvailableRooms()
        {
            try
            {
                using (SqlConnection con =
                    new SqlConnection(conString))
                {
                    string query = @"
                SELECT COUNT(*)
                FROM Rooms
                WHERE AvailableBeds > 0
                AND Status = 'Available'";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    con.Open();

                    int availableRooms =
                        Convert.ToInt32(cmd.ExecuteScalar());

                    lblAvailableRooms.Text =
                        availableRooms.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading available rooms: " +
                    ex.Message);
            }
        }


        private void LoadAllocatedStudents()
        {
            try
            {
                using (SqlConnection con =
                    new SqlConnection(conString))
                {
                    string query =
                        "SELECT COUNT(*) FROM Allocations";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    con.Open();

                    int allocatedStudents =
                        Convert.ToInt32(cmd.ExecuteScalar());

                    lblAllocatedStudents.Text =
                        allocatedStudents.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading allocations: " +
                    ex.Message);
            }
        }


        private void LoadTotalPayments()
        {
            try
            {
                using (SqlConnection con =
                    new SqlConnection(conString))
                {
                    string query =
                        "SELECT ISNULL(SUM(Amount), 0) FROM Payments";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    con.Open();

                    decimal totalPayments =
                        Convert.ToDecimal(
                            cmd.ExecuteScalar());

                    lblTotalPayments.Text =
                        "Rs. " + totalPayments.ToString("N2");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading payments: " +
                    ex.Message);
            }
        }


        private void LoadPendingComplaints()
        {
            try
            {
                using (SqlConnection con =
                    new SqlConnection(conString))
                {
                    string query = @"
                SELECT COUNT(*)
                FROM Complaints
                WHERE Status = 'Pending'";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    con.Open();

                    int pendingComplaints =
                        Convert.ToInt32(
                            cmd.ExecuteScalar());

                    lblPendingComplaints.Text =
                        pendingComplaints.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading complaints: " +
                    ex.Message);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
        "Are you sure you want to exit?",
        "Exit",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
        "Are you sure you want to logout?",
        "Logout",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                LoginForm login =
                    new LoginForm();

                login.Show();

                this.Hide();
            }
        }
    }
}
