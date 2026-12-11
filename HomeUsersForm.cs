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
    public partial class HomeUsersForm : Form
    {
        private int userId;
        private string userName;
        private TimeSpan elapsedTime = TimeSpan.Zero;

        public HomeUsersForm(int userId, string userName)
        {
            InitializeComponent();
            this.userId = userId;
            this.userName = userName;
        }

        private void HomeUsersForm_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = $"Welcome {userName}";
        }

        private void btnStartParking_Click(object sender, EventArgs e)
        {
            string vehicleNo = txtVehicleNo.Text;
           
            int slot = int.Parse(txtSlotNo.Text);

            string connectionString = "Server=localhost;Database=ParkingDB;Trusted_Connection=True;Integrated Security=True;TrustServerCertificate=True";
            string sql = "INSERT INTO ParkingLog (VehicleNo, SlotNo, StartTime, UserId) VALUES (@v, @s, @st, @u)";

            SqlConnection conn = new SqlConnection(connectionString);
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@v", vehicleNo);
            cmd.Parameters.AddWithValue("@s", slot);
            cmd.Parameters.AddWithValue("@st", DateTime.Now);
            cmd.Parameters.AddWithValue("@u", userId);
            conn.Open();
            cmd.ExecuteNonQuery();

            elapsedTime = TimeSpan.Zero;
            
            timer1.Start();

            MessageBox.Show("Parking started for vehicle: " + vehicleNo);
        }

        private void btnEndParking_Click(object sender, EventArgs e)
        {
            timer1.Stop();

            string vehicleNo = txtVehicleNo.Text;
            decimal ratePerHour = 50;

            string connectionString = "Server=localhost;Database=ParkingDB;Trusted_Connection=True;Integrated Security=True;TrustServerCertificate=True";
            string sqlSelect = "SELECT TOP 1 LogId, StartTime FROM ParkingLog WHERE VehicleNo=@v AND EndTime IS NULL ORDER BY LogId DESC";

            SqlConnection conn = new SqlConnection(connectionString);
            SqlCommand cmd = new SqlCommand(sqlSelect, conn);
            conn.Open();
            cmd.Parameters.AddWithValue("@v", vehicleNo);
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                int logId = reader.GetInt32(0);
                DateTime startTime = reader.GetDateTime(1);
                reader.Close();

                DateTime endTime = DateTime.Now;
                TimeSpan duration = endTime - startTime;
                double totalHours = Math.Ceiling(elapsedTime.TotalHours);
                decimal fee = (decimal)totalHours * ratePerHour;

                // 2. Update ParkingLog
                string sqlUpdate = "UPDATE ParkingLog SET EndTime=@e, Fee=@f WHERE LogId=@id";
                SqlCommand cmdUpdate = new SqlCommand(sqlUpdate, conn);
                cmdUpdate.Parameters.AddWithValue("@e", endTime);
                cmdUpdate.Parameters.AddWithValue("@f", fee);
                cmdUpdate.Parameters.AddWithValue("@id", logId);
                cmdUpdate.ExecuteNonQuery();

                // 3. Insert Payment
                string sqlPay = "INSERT INTO Payments (LogId, Amount) VALUES (@id, @a)";
                SqlCommand cmdPay = new SqlCommand(sqlPay, conn);
                cmdPay.Parameters.AddWithValue("@id", logId);
                cmdPay.Parameters.AddWithValue("@a", fee);
                cmdPay.ExecuteNonQuery();

                MessageBox.Show($"Vehicle {vehicleNo} left. Fee: {fee}");
            }

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            elapsedTime = elapsedTime.Add(TimeSpan.FromSeconds(1));
            lblDuration.Text = "Duration: " + elapsedTime.ToString(@"hh\:mm\:ss");
        }
    }
}
