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
    public partial class LoginForm : Form
    {

        string conString = Properties.Settings.Default.conString;
        SqlConnection con;

        public LoginForm()
        {
            InitializeComponent();
            con = new SqlConnection(conString);
        }


        private void btLogin_Click(object sender, EventArgs e)
        {

            try
            {
                if (tbName.Text.Trim() == "")
                {
                    MessageBox.Show("Please enter username.");
                    tbName.Focus();
                    return;
                }

                if (tbPassword.Text.Trim() == "")
                {
                    MessageBox.Show("Please enter password.");
                    tbPassword.Focus();
                    return;
                }

                string query = "SELECT COUNT(*) FROM Users WHERE Username = @Username AND Password = @Password";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Username", tbName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Password", tbPassword.Text);

                    con.Open();

                    int count = (int)cmd.ExecuteScalar();

                    con.Close();

                    if (count > 0)
                    {
                        MessageBox.Show("Login Successful!");

                         DashboardForm dashboard = new DashboardForm();
                         dashboard.Show();

                         this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Invalid username or password.");
                        tbPassword.Clear();
                        tbPassword.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                if (con.State == ConnectionState.Open)
                    con.Close();

                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btClear_Click(object sender, EventArgs e)
        {
            tbName.Clear();
            tbPassword.Clear();

            tbName.Focus();
        }
    }
}
