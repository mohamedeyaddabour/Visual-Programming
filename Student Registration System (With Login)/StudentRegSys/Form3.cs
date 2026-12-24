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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();

            maleBtn.CheckedChanged += genderBtn_CheckedChanged;
            femaleBtn.CheckedChanged += genderBtn_CheckedChanged;
            csharpBox.CheckedChanged += skillBox_CheckedChanged;
            pythonBox.CheckedChanged += skillBox_CheckedChanged;
            cplusplusBox.CheckedChanged += skillBox_CheckedChanged;
            regBtn.Click += regBtn_Click;
            resetBtn.Click += resetBtn_Click;
            addBtn.Click += addBtn_Click;
            show_hide_btn.Click += show_hide_btn_Click;

            passwordBox.UseSystemPasswordChar = true;
            regDate.Value = DateTime.Today;
            nameBox.Text = $"{Login_Form.username}";
            passwordBox.Text = $"{Login_Form.password}";
            UpdateRegisterButton();
            UpdateSkillsLabel();
        }

        private void genderBtn_CheckedChanged(object sender, EventArgs e)
        {
            UpdateRegisterButton();
        }

        private void UpdateRegisterButton()
        {
            if (maleBtn.Checked)
            {
                regBtn.BackColor = Color.Green;
                regBtn.ForeColor = Color.White;
            }
            else if (femaleBtn.Checked)
            {
                regBtn.BackColor = Color.Red;
                regBtn.ForeColor = Color.White;
            }
            else
            {
                regBtn.BackColor = SystemColors.ButtonHighlight;
                regBtn.ForeColor = SystemColors.ControlText;
            }

            regBtn.UseVisualStyleBackColor = false;
        }

        private void skillBox_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSkillsLabel();
        }

        private void UpdateSkillsLabel()
        {
            string skills = "";

            if (csharpBox.Checked)
            {
                skills += "C# ";
            }

            if (pythonBox.Checked)
            {
                skills += "Python ";
            }

            if (cplusplusBox.Checked)
            {
                skills += "C++ ";
            }

            skillsLabel.Text = skills == "" ? "Skills: none" : "Skills: " + skills.Trim();
        }

        private void addBtn_Click(object sender, EventArgs e)
        {
            int addedItems = 0;

            if (csharpBox.Checked && !listBox.Items.Contains("C#"))
            {
                listBox.Items.Add("C#");
                addedItems++;
            }

            if (pythonBox.Checked && !listBox.Items.Contains("Python"))
            {
                listBox.Items.Add("Python");
                addedItems++;
            }

            if (cplusplusBox.Checked && !listBox.Items.Contains("C++"))
            {
                listBox.Items.Add("C++");
                addedItems++;
            }

            if (addedItems == 0)
            {
                MessageBox.Show("Select at least one skill or choose a skill that is not already in the list.",
                    "Skills", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            UpdateSkillsLabel();
        }

        private void regBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(nameBox.Text) ||
                string.IsNullOrWhiteSpace(passwordBox.Text) ||
                string.IsNullOrWhiteSpace(idBox.Text) ||
                string.IsNullOrWhiteSpace(codeBox.Text) ||
                string.IsNullOrWhiteSpace(adressBox.Text) ||
                phoneNumber.Text.Replace("(", "").Replace(")", "").Replace("-", "").Trim().Length < 10)
            {
                MessageBox.Show("Please fill in all fields.", "Registration", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!maleBtn.Checked && !femaleBtn.Checked)
            {
                MessageBox.Show("Please select a gender.", "Registration", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!firstyearBtn.Checked && !secondyearBtn.Checked &&
                !thirdyearBtn.Checked && !fourthyearBtn.Checked)
            {
                MessageBox.Show("Please select a year.", "Registration", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Registration completed successfully.", "Registration", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void resetBtn_Click(object sender, EventArgs e)
        {
            nameBox.Clear();
            passwordBox.Clear();
            idBox.Clear();
            codeBox.Clear();
            adressBox.Clear();
            phoneNumber.Clear();

            maleBtn.Checked = false;
            femaleBtn.Checked = false;
            firstyearBtn.Checked = false;
            secondyearBtn.Checked = false;
            thirdyearBtn.Checked = false;
            fourthyearBtn.Checked = false;
            csharpBox.Checked = false;
            pythonBox.Checked = false;
            cplusplusBox.Checked = false;
            listBox.Items.Clear();

            birthDate.Value = DateTime.Today;
            regDate.Value = DateTime.Today;
            UpdateRegisterButton();
            UpdateSkillsLabel();
        }

        private void show_hide_btn_Click(object sender, EventArgs e)
        {
            passwordBox.UseSystemPasswordChar = !passwordBox.UseSystemPasswordChar;
        }

        private void passwordBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void nameBox_TextChanged(object sender, EventArgs e)
        {
            nameBox.Text = $"{Login_Form.username}";
        }
    }
}
