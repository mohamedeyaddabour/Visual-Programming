using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentRegistrationSystem
{
    public partial class Login_Form : Form
    {
        public static readonly string username = "Mohamed";
        public static readonly string password = "mohamed";

        private int attemptsRemaining = 3;

        public Login_Form()
        {
            InitializeComponent();
        }

        private void usernameBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void passwordBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (usernameBox.Text == username && passwordBox.Text == password)
            {
                Hide();

                Main_Form mainForm = new Main_Form();
                mainForm.ShowDialog();
                

                Close();
                return;
            }

            attemptsRemaining--;

            if (attemptsRemaining == 0)
            {
                MessageBox.Show("You have used all 3 attempts. The application will close.", "Login failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
                return;
            }

            stausLabel.Text = $"Status: Invalid credentials. Attempts remaining: {attemptsRemaining}";
            passwordBox.Clear();
            passwordBox.Focus();
        }

        private void stausLabel_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void usernameLabel_Click(object sender, EventArgs e)
        {

        }

        private void passwordLabel_Click(object sender, EventArgs e)
        {

        }
    }
}
