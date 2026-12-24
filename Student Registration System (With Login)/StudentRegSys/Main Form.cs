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
    public partial class Main_Form : Form
    {
        public Main_Form()
        {
            InitializeComponent();
            usernameLabel.Text = $"Welcome: {Login_Form.username}";
        }


        private void exitBtn_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void usernameLabel_Click(object sender, EventArgs e)
        {
            usernameLabel.Text = $"Welcome: {Login_Form.username}";
        }

        private void studentBtn_Click(object sender, EventArgs e)
        {
            Hide();
            Form3 studentRegisterForm = new Form3();
            studentRegisterForm.ShowDialog();
            
        }

        private void scoresBtn_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Scores haven't been implemented yet.");
        }

        private void classesBtn_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Classes haven't been implemented yet.");
        }
    }
}
