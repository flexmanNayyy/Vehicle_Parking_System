using Microsoft.Data.SqlClient;

namespace MyParking
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text == null || txtRePassword.Text == null || txtUserName.Text == null)
            {
                MessageBox.Show("Require all to fill");
            }
            else
            {
                string userName = txtUserName.Text.Trim();
                string password = txtPassword.Text.Trim();
                string rePassword = txtRePassword.Text.Trim();

                if (password == rePassword)
                {
                    if (radioBtnTC.Checked)
                    {
                        string connectionString = "Server=localhost;Database=ParkingDB;Trusted_Connection=True;Integrated Security=True;TrustServerCertificate=True";
                        string query = @"INSERT INTO Users ( Username, Password) VALUES ( @u, @p) ";
                        SqlConnection connection = new SqlConnection(connectionString);
                        SqlCommand cmd = new SqlCommand(query, connection);
                        cmd.Parameters.AddWithValue("@u", userName);
                        cmd.Parameters.AddWithValue("@p", password);
                        connection.Open();
                        cmd.ExecuteNonQuery();

                        string getIdQuery = @"SELECT UserId FROM Users WHERE Username = @u";
                        SqlCommand command = new SqlCommand(getIdQuery, connection);
                        command.Parameters.AddWithValue("@u", userName);
                        int userId = (int)command.ExecuteScalar();

                        MessageBox.Show("Register Successful");

                        HomeUsersForm homeUsersForm = new HomeUsersForm(userId, userName);
                        homeUsersForm.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Please Agree the Terms and Conditions");
                    }
                }
                else
                {
                    MessageBox.Show("Passwords do not match");
                }
            }
        }

        private void btnLogIn_Click(object sender, EventArgs e)
        {
            LogInForm logInForm = new LogInForm();
            logInForm.Show();
            this.Hide();
        }
    }
}
