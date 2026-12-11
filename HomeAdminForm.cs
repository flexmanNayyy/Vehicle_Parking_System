using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyParking
{
    public partial class HomeAdminForm : Form
    {
        public HomeAdminForm()
        {
            InitializeComponent();
        }

        private void HomeAdminForm_Load(object sender, EventArgs e)
        {
            cmbFilter.Items.Add("Today");
            cmbFilter.Items.Add("This Week");
            cmbFilter.Items.Add("This Month");
            cmbFilter.Items.Add("All Time");
            cmbFilter.SelectedIndex = 3;

            LoadParkingLogs();
            LoadUsers();

        }

        private void btnShowIncome_Click(object sender, EventArgs e)
        {
            string filter = cmbFilter.SelectedItem.ToString();
            string sql = "SELECT SUM(Amount) FROM Payments WHERE 1=1 ";

            if (filter == "Today")
                sql += "AND CAST(PaymentDate AS DATE) = CAST(GETDATE() AS DATE)";
            else if (filter == "This Week")
                sql += "AND PaymentDate >= DATEADD(WEEK, DATEDIFF(WEEK, 0, GETDATE()), 0)";
            else if (filter == "This Month")
                sql += "AND MONTH(PaymentDate) = MONTH(GETDATE()) AND YEAR(PaymentDate) = YEAR(GETDATE())";

            string connectionString = "Server=localhost;Database=ParkingDB;Trusted_Connection=True;Integrated Security=True;TrustServerCertificate=True";
            SqlConnection conn = new SqlConnection(connectionString);   
            conn.Open();
            SqlCommand cmd = new SqlCommand(sql, conn);
            object result = cmd.ExecuteScalar();
            decimal total = (result != DBNull.Value) ? Convert.ToDecimal(result) : 0;

            lblIncome.Text = total.ToString();
        }

        private void LoadParkingLogs()
        {
            string connectionString = "Server=localhost;Database=ParkingDB;Trusted_Connection=True;Integrated Security=True;TrustServerCertificate=True";
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            string sql = "SELECT VehicleNo, SlotNo, StartTime, EndTime, Fee, UserId FROM ParkingLog";
            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvParkingLog.DataSource = dt;
            
        }

        private void LoadUsers()
        {
            string connectionString = "Server=localhost;Database=ParkingDB;Trusted_Connection=True;Integrated Security=True;TrustServerCertificate=True";
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            string sql = "SELECT UserId, Username, Role FROM Users";
            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvUsers.DataSource = dt;
        }

    }
}
