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
using System.Drawing.Printing;

namespace StudentHostelManagementSystem
{
    public partial class ReportForm : Form
    {

        string conString = Properties.Settings.Default.conString;
        SqlConnection con;


        public ReportForm()
        {
            InitializeComponent();
            con = new SqlConnection(conString);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ReportForm_Load(object sender, EventArgs e)
        {
            cmbReportType.Items.Add("Students");
            cmbReportType.Items.Add("Rooms");
            cmbReportType.Items.Add("Allocations");
            cmbReportType.Items.Add("Payments");
            cmbReportType.Items.Add("Complaints");

            cmbReportType.SelectedIndex = -1;
        }

        private void LoadStudentReport()
        {
            try
            {
                using (SqlConnection con =
                    new SqlConnection(conString))
                {
                    string query = @"
                SELECT
                    StudentID,
                    StudentName,
                    NIC,
                    Gender,
                    Faculty,
                    Department,
                    Phone,
                    Email
                FROM Students";

                    SqlDataAdapter da =
                        new SqlDataAdapter(query, con);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvReport.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading student report: " +
                    ex.Message);
            }
        }

        private void LoadRoomReport()
        {
            try
            {
                using (SqlConnection con =
                    new SqlConnection(conString))
                {
                    string query = @"
                SELECT
                    RoomID,
                    RoomNumber,
                    Block,
                    Floor,
                    Capacity,
                    AvailableBeds,
                    Status
                FROM Rooms";

                    SqlDataAdapter da =
                        new SqlDataAdapter(query, con);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvReport.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading room report: " +
                    ex.Message);
            }
        }


        private void LoadAllocationReport()
        {
            try
            {
                using (SqlConnection con =
                    new SqlConnection(conString))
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

                    SqlDataAdapter da =
                        new SqlDataAdapter(query, con);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvReport.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading allocation report: " +
                    ex.Message);
            }
        }

        private void LoadPaymentReport()
        {
            try
            {
                using (SqlConnection con =
                    new SqlConnection(conString))
                {
                    string query = @"
                SELECT
                    p.PaymentID,
                    p.StudentID,
                    s.StudentName,
                    p.Amount,
                    p.PaymentDate
                FROM Payments p
                INNER JOIN Students s
                    ON p.StudentID = s.StudentID";

                    SqlDataAdapter da =
                        new SqlDataAdapter(query, con);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvReport.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading payment report: " +
                    ex.Message);
            }
        }

        private void LoadComplaintReport()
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

                    dgvReport.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading complaint report: " +
                    ex.Message);
            }
        }
















        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (cmbReportType.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please select a report type.");

                return;
            }

            string reportType =
                cmbReportType.SelectedItem.ToString();

            switch (reportType)
            {
                case "Students":
                    LoadStudentReport();
                    break;

                case "Rooms":
                    LoadRoomReport();
                    break;

                case "Allocations":
                    LoadAllocationReport();
                    break;

                case "Payments":
                    LoadPaymentReport();
                    break;

                case "Complaints":
                    LoadComplaintReport();
                    break;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            cmbReportType.SelectedIndex = -1;

            dgvReport.DataSource = null;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private int currentRow = 0;



        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            Font titleFont =
        new Font("Arial", 16, FontStyle.Bold);

            Font headerFont =
                new Font("Arial", 9, FontStyle.Bold);

            Font bodyFont =
                new Font("Arial", 8);

            float y = 50;

            // Report title
            string title = "Student Hostel Management Report";

            e.Graphics.DrawString(
                title,
                titleFont,
                Brushes.Black,
                250,
                y);

            y += 40;

            // Selected report type
            string reportType =
                cmbReportType.Text;

            e.Graphics.DrawString(
                "Report Type: " + reportType,
                bodyFont,
                Brushes.Black,
                50,
                y);

            y += 30;

            // Print column headers
            float x = 50;

            foreach (DataGridViewColumn column
                     in dgvReport.Columns)
            {
                if (column.Visible)
                {
                    e.Graphics.DrawString(
                        column.HeaderText,
                        headerFont,
                        Brushes.Black,
                        x,
                        y);

                    x += 100;
                }
            }

            y += 25;

            // Print rows
            while (currentRow < dgvReport.Rows.Count)
            {
                DataGridViewRow row =
                    dgvReport.Rows[currentRow];

                if (row.IsNewRow)
                {
                    currentRow++;
                    continue;
                }

                x = 50;

                foreach (DataGridViewCell cell
                         in row.Cells)
                {
                    string value =
                        cell.Value?.ToString() ?? "";

                    e.Graphics.DrawString(
                        value,
                        bodyFont,
                        Brushes.Black,
                        x,
                        y);

                    x += 100;
                }

                y += 25;

                currentRow++;

                // Check if page is full
                if (y > e.MarginBounds.Bottom)
                {
                    e.HasMorePages = true;
                    return;
                }
            }

            currentRow = 0;
            e.HasMorePages = false;
        }

        private void btnPrintPreview_Click(object sender, EventArgs e)
        {
            if (dgvReport.Rows.Count == 0)
            {
                MessageBox.Show(
                    "Please generate a report first.");

                return;
            }

            currentRow = 0;

            PrintPreviewDialog preview =
                new PrintPreviewDialog();

            preview.Document =
                printDocument1;

            preview.WindowState =
                FormWindowState.Maximized;

            preview.ShowDialog();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (dgvReport.Rows.Count == 0)
            {
                MessageBox.Show(
                    "Please generate a report first.");

                return;
            }

            currentRow = 0;

            PrintDialog printDialog =
                new PrintDialog();

            printDialog.Document =
                printDocument1;

            if (printDialog.ShowDialog() ==
                DialogResult.OK)
            {
                printDocument1.Print();
            }
        }
    }
}
