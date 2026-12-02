using System;
using System.ComponentModel;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace WindowsFormsApp1
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            LoadStatistics();
            LoadTodaySchedule();
        }

        // ---------------- ExecuteScalar: single values ----------------
        private void LoadStatistics()
        {
            try
            {
                object patientsCount = DbHelper.Scalar("SELECT COUNT(*) FROM Patients");

                object todayCount = DbHelper.Scalar(
                    "SELECT COUNT(*) FROM Appointments WHERE AppDate = @Today AND Status <> 'Cancelled'",
                    DbHelper.Param("@Today", SqlDbType.Date, DateTime.Today));

                // SUM returns NULL when there are no rows -> handled by ToMoney()
                object revenue = DbHelper.Scalar("SELECT SUM(Amount) FROM Bills WHERE IsPaid = 1");
                object unpaid = DbHelper.Scalar("SELECT SUM(Amount) FROM Bills WHERE IsPaid = 0");

                label7.Text = Convert.ToInt32(patientsCount).ToString();
                label10.Text = Convert.ToInt32(todayCount).ToString();
                label12.Text = ToMoney(revenue).ToString("N0");
                label14.Text = ToMoney(unpaid).ToString("N0");
            }
            catch (SqlException ex)
            {
                DbHelper.ShowError(ex);
            }
        }

        private static decimal ToMoney(object value)
        {
            return (value == null || value == DBNull.Value) ? 0m : Convert.ToDecimal(value);
        }

        // ---------------- SqlDataReader: connected access ----------------
        private void LoadTodaySchedule()
        {
            dataGridView1.Rows.Clear();

            const string sql =
                @"SELECT a.AppDate, a.AppTime, p.Name, a.ProcedureName, a.Status
                  FROM Appointments a
                  INNER JOIN Patients p ON p.PatientID = a.PatientID
                  WHERE a.AppDate = @Today
                  ORDER BY a.AppTime";

            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add("@Today", SqlDbType.Date).Value = DateTime.Today;
                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DateTime day = reader.GetDateTime(0);
                            TimeSpan time = reader.GetTimeSpan(1);
                            string patient = reader.GetString(2);
                            string procedure = reader.GetString(3);
                            string status = reader.IsDBNull(4) ? "" : reader.GetString(4);

                            dataGridView1.Rows.Add(day.ToString("yyyy-MM-dd"), time.ToString(@"hh\:mm"),
                                                   patient, procedure, status);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                DbHelper.ShowError(ex);
            }
        }

        // Statistics button -> chart from database data
        private void button5_Click(object sender, EventArgs e)
        {
            new charts().Show();
        }

        // ---------------- Navigation ----------------
        private void label4_Click(object sender, EventArgs e)
        {
            new Appointments().Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            new patients().Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            new Billing().Show();
            this.Hide();
        }

        // Designer-wired handlers (kept so the designer file compiles)
        private void label1_Click(object sender, EventArgs e) { }
        private void button1_Click(object sender, EventArgs e) { }
        private void button2_Click(object sender, EventArgs e) { }
        private void button3_Click(object sender, EventArgs e) { }
        private void button4_Click(object sender, EventArgs e) { }
        private void label10_Click(object sender, EventArgs e) { }
        private void label14_Click(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e) { }
    }
}
