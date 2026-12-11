using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace MyParking
{
    public partial class LogInForm : Form
    {
        public LogInForm()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            RegisterForm registerForm = new RegisterForm();
            registerForm.Show();
            this.Hide();
        }

        private void btnLogIn_Click(object sender, EventArgs e)
        {
            string userName = txtUserName.Text;
            string password = txtPassword.Text;
            if (userName == null || password == null)
            {
                MessageBox.Show("Please Fill all ");
            }
            else
            {
                if (userName == "admin" && password == "admin")
                {
                    HomeAdminForm homeAdminForm = new HomeAdminForm();
                    homeAdminForm.Show();
                    this.Hide();
                }
                else
                {
                    string connectionString = "Server=localhost;Database=ParkingDB;Trusted_Connection=True;Integrated Security=True;TrustServerCertificate=True";
                    string queryl = @"SELECT UserId FROM Users WHERE Username = @u AND Password = @p";
                    SqlConnection conn = new SqlConnection(connectionString);
                    SqlCommand cmd = new SqlCommand(queryl, conn);
                    cmd.Parameters.AddWithValue("@u", userName);
                    cmd.Parameters.AddWithValue("@p", password);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    reader.Read();
                    int userId = 1;
                    if (reader.HasRows)
                    {
                        userId = Convert.ToInt32(reader["UserId"]);
                        HomeUsersForm homeUsersForm = new HomeUsersForm(userId, userName);
                        homeUsersForm.Show();
                        this.Hide();
                    }
                }
            }
        }
    }
}
