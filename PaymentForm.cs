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
    public partial class PaymentForm : Form
    {

        string conString = Properties.Settings.Default.conString;
        SqlConnection con;
        public PaymentForm()
        {
            InitializeComponent();
            con = new SqlConnection();
        }

        private void PaymentForm_Load(object sender, EventArgs e)
        {
            LoadStudents();
            LoadPayments();
        }

        private void LoadStudents()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conString))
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

        private void LoadPayments()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conString))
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

                    dgvPayments.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading payments: " + ex.Message);
            }
        }

        private void ClearFields()
        {
            txtPaymentID.Clear();

            cmbStudent.SelectedIndex = -1;

            txtAmount.Clear();

            dtpPaymentDate.Value =
                DateTime.Now;

            errorProvider1.Clear();
        }

        private bool ValidatePayment()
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

            // Amount
            if (txtAmount.Text.Trim() == "")
            {
                errorProvider1.SetError(
                    txtAmount,
                    "Payment amount is required.");

                isValid = false;
            }
            else if (!decimal.TryParse(
                txtAmount.Text.Trim(),
                out decimal amount))
            {
                errorProvider1.SetError(
                    txtAmount,
                    "Amount must be a valid number.");

                isValid = false;
            }
            else if (amount <= 0)
            {
                errorProvider1.SetError(
                    txtAmount,
                    "Amount must be greater than 0.");

                isValid = false;
            }

            // Payment Date
            if (dtpPaymentDate.Value.Date >
                DateTime.Now.Date)
            {
                errorProvider1.SetError(
                    dtpPaymentDate,
                    "Payment date cannot be in the future.");

                isValid = false;
            }

            return isValid;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidatePayment())
            {
                return;
            }

            try
            {
                string studentID =
                    cmbStudent.SelectedValue.ToString();

                decimal amount =
                    decimal.Parse(txtAmount.Text.Trim());

                using (SqlConnection con =
                    new SqlConnection(conString))
                {
                    string query = @"
                INSERT INTO Payments
                (StudentID, Amount, PaymentDate)
                VALUES
                (@StudentID, @Amount, @PaymentDate)";

                    using (SqlCommand cmd =
                        new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue(
                            "@StudentID",
                            studentID);

                        cmd.Parameters.AddWithValue(
                            "@Amount",
                            amount);

                        cmd.Parameters.AddWithValue(
                            "@PaymentDate",
                            dtpPaymentDate.Value.Date);

                        con.Open();

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Payment added successfully!");

                LoadPayments();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error adding payment: " + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void dgvPayments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row =
                    dgvPayments.Rows[e.RowIndex];

                txtPaymentID.Text =
                    row.Cells["PaymentID"]
                       .Value?.ToString();

                cmbStudent.SelectedValue =
                    row.Cells["StudentID"]
                       .Value?.ToString();

                txtAmount.Text =
                    row.Cells["Amount"]
                       .Value?.ToString();

                dtpPaymentDate.Value =
                    Convert.ToDateTime(
                        row.Cells["PaymentDate"]
                           .Value);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtPaymentID.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Please select a payment first.");

                return;
            }

            if (!ValidatePayment())
            {
                return;
            }

            try
            {
                int paymentID =
                    Convert.ToInt32(
                        txtPaymentID.Text);

                string studentID =
                    cmbStudent.SelectedValue.ToString();

                decimal amount =
                    decimal.Parse(
                        txtAmount.Text.Trim());

                using (SqlConnection con =
                    new SqlConnection(conString))
                {
                    string query = @"
                UPDATE Payments
                SET StudentID = @StudentID,
                    Amount = @Amount,
                    PaymentDate = @PaymentDate
                WHERE PaymentID = @PaymentID";

                    using (SqlCommand cmd =
                        new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue(
                            "@PaymentID",
                            paymentID);

                        cmd.Parameters.AddWithValue(
                            "@StudentID",
                            studentID);

                        cmd.Parameters.AddWithValue(
                            "@Amount",
                            amount);

                        cmd.Parameters.AddWithValue(
                            "@PaymentDate",
                            dtpPaymentDate.Value.Date);

                        con.Open();

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Payment updated successfully!");

                LoadPayments();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error updating payment: " +
                    ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtPaymentID.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Please select a payment first.");

                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this payment?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.No)
            {
                return;
            }

            try
            {
                int paymentID =
                    Convert.ToInt32(
                        txtPaymentID.Text);

                using (SqlConnection con =
                    new SqlConnection(conString))
                {
                    string query =
                        "DELETE FROM Payments " +
                        "WHERE PaymentID = @PaymentID";

                    using (SqlCommand cmd =
                        new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue(
                            "@PaymentID",
                            paymentID);

                        con.Open();

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Payment deleted successfully!");

                LoadPayments();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error deleting payment: " +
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
                    p.PaymentID,
                    p.StudentID,
                    s.StudentName,
                    p.Amount,
                    p.PaymentDate
                FROM Payments p
                INNER JOIN Students s
                    ON p.StudentID = s.StudentID
                WHERE p.StudentID LIKE @Search
                   OR s.StudentName LIKE @Search";

                    SqlDataAdapter da =
                        new SqlDataAdapter(query, con);

                    da.SelectCommand.Parameters.AddWithValue(
                        "@Search",
                        "%" + txtSearch.Text.Trim() + "%");

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvPayments.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error searching payments: " +
                    ex.Message);
            }
        }
    }
}
