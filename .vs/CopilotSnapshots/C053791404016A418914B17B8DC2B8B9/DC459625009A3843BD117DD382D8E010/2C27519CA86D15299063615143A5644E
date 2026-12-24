using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LoginRegisterDatabase
{
    public partial class Login : Form
    {

        public Login()
        {
            InitializeComponent();
        }

        private void loginBtn_Click(object sender, EventArgs e)
        {
            string email = emailBox.Text.Trim();
            string password = passwordBox.Text;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both your email and password.");
                return;
            }

            using (SQLiteConnection conn = DatabaseHelper.GetConnection())
            {
                try
                {
                    conn.Open();
                    string query = "SELECT id, name, level FROM Students WHERE email = @email AND pass = @pass";
                //  using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(sql, conn))
                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                    //  DataTable dt = new DataTable();
                    //  adapter.Fill(dt);
                    //  dataGridView1.DataSource = dt;
                        cmd.Parameters.AddWithValue("@email", email);
                        cmd.Parameters.AddWithValue("@pass", password);

                        using (SQLiteDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string studentName = reader["name"].ToString();
                                int studentLevel = Convert.ToInt32(reader["level"]);

                                MessageBox.Show($"Welcome, {studentName}! (Level: {studentLevel})");

                            }
                            else
                            {
                                MessageBox.Show("Invalid email or password.");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database Error: " + ex.Message);
                }
            }
        }

        private void lblClick_Click(object sender, EventArgs e)
        {
            Register registerForm = new Register();
            registerForm.Show();
            this.Hide();
        }
    }
}