namespace StudentRegistrationSystem
{
    partial class Form3
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.nameLabel = new System.Windows.Forms.Label();
            this.nameBox = new System.Windows.Forms.TextBox();
            this.adressBox = new System.Windows.Forms.TextBox();
            this.passwordLabel = new System.Windows.Forms.Label();
            this.idLabel = new System.Windows.Forms.Label();
            this.codeLabel = new System.Windows.Forms.Label();
            this.addressLabel = new System.Windows.Forms.Label();
            this.phoneLabel = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.phoneNumber = new System.Windows.Forms.MaskedTextBox();
            this.birthDate = new System.Windows.Forms.DateTimePicker();
            this.regDate = new System.Windows.Forms.DateTimePicker();
            this.regBtn = new System.Windows.Forms.Button();
            this.resetBtn = new System.Windows.Forms.Button();
            this.genderBox = new System.Windows.Forms.GroupBox();
            this.femaleBtn = new System.Windows.Forms.RadioButton();
            this.maleBtn = new System.Windows.Forms.RadioButton();
            this.yearBox = new System.Windows.Forms.GroupBox();
            this.fourthyearBtn = new System.Windows.Forms.RadioButton();
            this.thirdyearBtn = new System.Windows.Forms.RadioButton();
            this.secondyearBtn = new System.Windows.Forms.RadioButton();
            this.firstyearBtn = new System.Windows.Forms.RadioButton();
            this.csharpBox = new System.Windows.Forms.CheckBox();
            this.pythonBox = new System.Windows.Forms.CheckBox();
            this.cplusplusBox = new System.Windows.Forms.CheckBox();
            this.skillsLabel = new System.Windows.Forms.Label();
            this.addBtn = new System.Windows.Forms.Button();
            this.listBox = new System.Windows.Forms.ComboBox();
            this.passwordBox = new System.Windows.Forms.TextBox();
            this.idBox = new System.Windows.Forms.MaskedTextBox();
            this.codeBox = new System.Windows.Forms.MaskedTextBox();
            this.show_hide_btn = new System.Windows.Forms.Button();
            this.genderBox.SuspendLayout();
            this.yearBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // nameLabel
            // 
            this.nameLabel.AutoSize = true;
            this.nameLabel.Location = new System.Drawing.Point(52, 82);
            this.nameLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.nameLabel.Name = "nameLabel";
            this.nameLabel.Size = new System.Drawing.Size(44, 16);
            this.nameLabel.TabIndex = 0;
            this.nameLabel.Text = "Name";
            // 
            // nameBox
            // 
            this.nameBox.Location = new System.Drawing.Point(155, 79);
            this.nameBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.nameBox.Name = "nameBox";
            this.nameBox.ReadOnly = true;
            this.nameBox.Size = new System.Drawing.Size(345, 22);
            this.nameBox.TabIndex = 1;
            this.nameBox.TextChanged += new System.EventHandler(this.nameBox_TextChanged);
            // 
            // adressBox
            // 
            this.adressBox.Location = new System.Drawing.Point(155, 306);
            this.adressBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.adressBox.Multiline = true;
            this.adressBox.Name = "adressBox";
            this.adressBox.Size = new System.Drawing.Size(345, 157);
            this.adressBox.TabIndex = 5;
            // 
            // passwordLabel
            // 
            this.passwordLabel.AutoSize = true;
            this.passwordLabel.Location = new System.Drawing.Point(52, 135);
            this.passwordLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.passwordLabel.Name = "passwordLabel";
            this.passwordLabel.Size = new System.Drawing.Size(67, 16);
            this.passwordLabel.TabIndex = 6;
            this.passwordLabel.Text = "Password";
            // 
            // idLabel
            // 
            this.idLabel.AutoSize = true;
            this.idLabel.Location = new System.Drawing.Point(52, 193);
            this.idLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.idLabel.Name = "idLabel";
            this.idLabel.Size = new System.Drawing.Size(20, 16);
            this.idLabel.TabIndex = 7;
            this.idLabel.Text = "ID";
            // 
            // codeLabel
            // 
            this.codeLabel.AutoSize = true;
            this.codeLabel.Location = new System.Drawing.Point(52, 252);
            this.codeLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.codeLabel.Name = "codeLabel";
            this.codeLabel.Size = new System.Drawing.Size(40, 16);
            this.codeLabel.TabIndex = 8;
            this.codeLabel.Text = "Code";
            // 
            // addressLabel
            // 
            this.addressLabel.AutoSize = true;
            this.addressLabel.Location = new System.Drawing.Point(52, 310);
            this.addressLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.addressLabel.Name = "addressLabel";
            this.addressLabel.Size = new System.Drawing.Size(58, 16);
            this.addressLabel.TabIndex = 9;
            this.addressLabel.Text = "Address";
            // 
            // phoneLabel
            // 
            this.phoneLabel.AutoSize = true;
            this.phoneLabel.Location = new System.Drawing.Point(613, 82);
            this.phoneLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.phoneLabel.Name = "phoneLabel";
            this.phoneLabel.Size = new System.Drawing.Size(97, 16);
            this.phoneLabel.TabIndex = 10;
            this.phoneLabel.Text = "Phone Number";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(613, 135);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(65, 16);
            this.label7.TabIndex = 12;
            this.label7.Text = "Birth Date";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(613, 190);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(111, 16);
            this.label8.TabIndex = 14;
            this.label8.Text = "Registration Date";
            // 
            // phoneNumber
            // 
            this.phoneNumber.Location = new System.Drawing.Point(772, 79);
            this.phoneNumber.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.phoneNumber.Mask = "(999) 000-0000";
            this.phoneNumber.Name = "phoneNumber";
            this.phoneNumber.Size = new System.Drawing.Size(297, 22);
            this.phoneNumber.TabIndex = 16;
            // 
            // birthDate
            // 
            this.birthDate.Location = new System.Drawing.Point(772, 132);
            this.birthDate.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.birthDate.Name = "birthDate";
            this.birthDate.Size = new System.Drawing.Size(297, 22);
            this.birthDate.TabIndex = 19;
            // 
            // regDate
            // 
            this.regDate.Location = new System.Drawing.Point(772, 186);
            this.regDate.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.regDate.Name = "regDate";
            this.regDate.Size = new System.Drawing.Size(297, 22);
            this.regDate.TabIndex = 20;
            // 
            // regBtn
            // 
            this.regBtn.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.regBtn.Location = new System.Drawing.Point(617, 391);
            this.regBtn.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.regBtn.Name = "regBtn";
            this.regBtn.Size = new System.Drawing.Size(189, 73);
            this.regBtn.TabIndex = 21;
            this.regBtn.Text = "Register";
            this.regBtn.UseVisualStyleBackColor = false;
            // 
            // resetBtn
            // 
            this.resetBtn.Location = new System.Drawing.Point(881, 391);
            this.resetBtn.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.resetBtn.Name = "resetBtn";
            this.resetBtn.Size = new System.Drawing.Size(189, 73);
            this.resetBtn.TabIndex = 22;
            this.resetBtn.Text = "Reset";
            this.resetBtn.UseVisualStyleBackColor = true;
            // 
            // genderBox
            // 
            this.genderBox.Controls.Add(this.femaleBtn);
            this.genderBox.Controls.Add(this.maleBtn);
            this.genderBox.Location = new System.Drawing.Point(1149, 79);
            this.genderBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.genderBox.Name = "genderBox";
            this.genderBox.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.genderBox.Size = new System.Drawing.Size(320, 165);
            this.genderBox.TabIndex = 23;
            this.genderBox.TabStop = false;
            this.genderBox.Text = "Gender";
            // 
            // femaleBtn
            // 
            this.femaleBtn.AutoSize = true;
            this.femaleBtn.Location = new System.Drawing.Point(27, 80);
            this.femaleBtn.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.femaleBtn.Name = "femaleBtn";
            this.femaleBtn.Size = new System.Drawing.Size(74, 20);
            this.femaleBtn.TabIndex = 5;
            this.femaleBtn.TabStop = true;
            this.femaleBtn.Text = "Female";
            this.femaleBtn.UseVisualStyleBackColor = true;
            // 
            // maleBtn
            // 
            this.maleBtn.AutoSize = true;
            this.maleBtn.Location = new System.Drawing.Point(27, 52);
            this.maleBtn.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.maleBtn.Name = "maleBtn";
            this.maleBtn.Size = new System.Drawing.Size(58, 20);
            this.maleBtn.TabIndex = 4;
            this.maleBtn.TabStop = true;
            this.maleBtn.Text = "Male";
            this.maleBtn.UseVisualStyleBackColor = true;
            // 
            // yearBox
            // 
            this.yearBox.Controls.Add(this.fourthyearBtn);
            this.yearBox.Controls.Add(this.thirdyearBtn);
            this.yearBox.Controls.Add(this.secondyearBtn);
            this.yearBox.Controls.Add(this.firstyearBtn);
            this.yearBox.Location = new System.Drawing.Point(1149, 274);
            this.yearBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.yearBox.Name = "yearBox";
            this.yearBox.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.yearBox.Size = new System.Drawing.Size(320, 190);
            this.yearBox.TabIndex = 24;
            this.yearBox.TabStop = false;
            this.yearBox.Text = "Year";
            // 
            // fourthyearBtn
            // 
            this.fourthyearBtn.AutoSize = true;
            this.fourthyearBtn.Location = new System.Drawing.Point(27, 129);
            this.fourthyearBtn.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.fourthyearBtn.Name = "fourthyearBtn";
            this.fourthyearBtn.Size = new System.Drawing.Size(45, 20);
            this.fourthyearBtn.TabIndex = 3;
            this.fourthyearBtn.TabStop = true;
            this.fourthyearBtn.Text = "4th";
            this.fourthyearBtn.UseVisualStyleBackColor = true;
            // 
            // thirdyearBtn
            // 
            this.thirdyearBtn.AutoSize = true;
            this.thirdyearBtn.Location = new System.Drawing.Point(27, 101);
            this.thirdyearBtn.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.thirdyearBtn.Name = "thirdyearBtn";
            this.thirdyearBtn.Size = new System.Drawing.Size(47, 20);
            this.thirdyearBtn.TabIndex = 2;
            this.thirdyearBtn.TabStop = true;
            this.thirdyearBtn.Text = "3rd";
            this.thirdyearBtn.UseVisualStyleBackColor = true;
            // 
            // secondyearBtn
            // 
            this.secondyearBtn.AutoSize = true;
            this.secondyearBtn.Location = new System.Drawing.Point(27, 73);
            this.secondyearBtn.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.secondyearBtn.Name = "secondyearBtn";
            this.secondyearBtn.Size = new System.Drawing.Size(50, 20);
            this.secondyearBtn.TabIndex = 1;
            this.secondyearBtn.TabStop = true;
            this.secondyearBtn.Text = "2nd";
            this.secondyearBtn.UseVisualStyleBackColor = true;
            // 
            // firstyearBtn
            // 
            this.firstyearBtn.AutoSize = true;
            this.firstyearBtn.Location = new System.Drawing.Point(27, 44);
            this.firstyearBtn.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.firstyearBtn.Name = "firstyearBtn";
            this.firstyearBtn.Size = new System.Drawing.Size(45, 20);
            this.firstyearBtn.TabIndex = 0;
            this.firstyearBtn.TabStop = true;
            this.firstyearBtn.Text = "1st";
            this.firstyearBtn.UseVisualStyleBackColor = true;
            // 
            // csharpBox
            // 
            this.csharpBox.AutoSize = true;
            this.csharpBox.Location = new System.Drawing.Point(1533, 310);
            this.csharpBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.csharpBox.Name = "csharpBox";
            this.csharpBox.Size = new System.Drawing.Size(45, 20);
            this.csharpBox.TabIndex = 25;
            this.csharpBox.Text = "C#";
            this.csharpBox.UseVisualStyleBackColor = true;
            // 
            // pythonBox
            // 
            this.pythonBox.AutoSize = true;
            this.pythonBox.Location = new System.Drawing.Point(1533, 352);
            this.pythonBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pythonBox.Name = "pythonBox";
            this.pythonBox.Size = new System.Drawing.Size(70, 20);
            this.pythonBox.TabIndex = 26;
            this.pythonBox.Text = "Python";
            this.pythonBox.UseVisualStyleBackColor = true;
            // 
            // cplusplusBox
            // 
            this.cplusplusBox.AutoSize = true;
            this.cplusplusBox.Location = new System.Drawing.Point(1533, 393);
            this.cplusplusBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cplusplusBox.Name = "cplusplusBox";
            this.cplusplusBox.Size = new System.Drawing.Size(52, 20);
            this.cplusplusBox.TabIndex = 27;
            this.cplusplusBox.Text = "C++";
            this.cplusplusBox.UseVisualStyleBackColor = true;
            // 
            // skillsLabel
            // 
            this.skillsLabel.AutoSize = true;
            this.skillsLabel.Location = new System.Drawing.Point(1533, 447);
            this.skillsLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.skillsLabel.Name = "skillsLabel";
            this.skillsLabel.Size = new System.Drawing.Size(45, 16);
            this.skillsLabel.TabIndex = 28;
            this.skillsLabel.Text = "Skills: ";
            this.skillsLabel.UseMnemonic = false;
            // 
            // addBtn
            // 
            this.addBtn.Location = new System.Drawing.Point(1537, 177);
            this.addBtn.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.addBtn.Name = "addBtn";
            this.addBtn.Size = new System.Drawing.Size(183, 28);
            this.addBtn.TabIndex = 29;
            this.addBtn.Text = "Add Item";
            this.addBtn.UseVisualStyleBackColor = true;
            // 
            // listBox
            // 
            this.listBox.FormattingEnabled = true;
            this.listBox.Location = new System.Drawing.Point(1537, 126);
            this.listBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.listBox.Name = "listBox";
            this.listBox.Size = new System.Drawing.Size(181, 24);
            this.listBox.TabIndex = 30;
            // 
            // passwordBox
            // 
            this.passwordBox.Location = new System.Drawing.Point(155, 132);
            this.passwordBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.passwordBox.Name = "passwordBox";
            this.passwordBox.ReadOnly = true;
            this.passwordBox.Size = new System.Drawing.Size(217, 22);
            this.passwordBox.TabIndex = 2;
            this.passwordBox.TextChanged += new System.EventHandler(this.passwordBox_TextChanged);
            // 
            // idBox
            // 
            this.idBox.Location = new System.Drawing.Point(155, 190);
            this.idBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.idBox.Mask = "0000000000";
            this.idBox.Name = "idBox";
            this.idBox.Size = new System.Drawing.Size(345, 22);
            this.idBox.TabIndex = 31;
            this.idBox.ValidatingType = typeof(int);
            // 
            // codeBox
            // 
            this.codeBox.Location = new System.Drawing.Point(155, 249);
            this.codeBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.codeBox.Mask = "AAA000";
            this.codeBox.Name = "codeBox";
            this.codeBox.Size = new System.Drawing.Size(345, 22);
            this.codeBox.TabIndex = 32;
            this.codeBox.ValidatingType = typeof(int);
            // 
            // show_hide_btn
            // 
            this.show_hide_btn.Location = new System.Drawing.Point(380, 132);
            this.show_hide_btn.Margin = new System.Windows.Forms.Padding(4);
            this.show_hide_btn.Name = "show_hide_btn";
            this.show_hide_btn.Size = new System.Drawing.Size(120, 24);
            this.show_hide_btn.TabIndex = 33;
            this.show_hide_btn.Text = "Show / Hide";
            this.show_hide_btn.UseVisualStyleBackColor = true;
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1836, 554);
            this.Controls.Add(this.show_hide_btn);
            this.Controls.Add(this.codeBox);
            this.Controls.Add(this.idBox);
            this.Controls.Add(this.listBox);
            this.Controls.Add(this.addBtn);
            this.Controls.Add(this.skillsLabel);
            this.Controls.Add(this.cplusplusBox);
            this.Controls.Add(this.pythonBox);
            this.Controls.Add(this.csharpBox);
            this.Controls.Add(this.yearBox);
            this.Controls.Add(this.genderBox);
            this.Controls.Add(this.resetBtn);
            this.Controls.Add(this.regBtn);
            this.Controls.Add(this.regDate);
            this.Controls.Add(this.birthDate);
            this.Controls.Add(this.phoneNumber);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.phoneLabel);
            this.Controls.Add(this.addressLabel);
            this.Controls.Add(this.codeLabel);
            this.Controls.Add(this.idLabel);
            this.Controls.Add(this.passwordLabel);
            this.Controls.Add(this.adressBox);
            this.Controls.Add(this.passwordBox);
            this.Controls.Add(this.nameBox);
            this.Controls.Add(this.nameLabel);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Form3";
            this.Text = "Form3";
            this.genderBox.ResumeLayout(false);
            this.genderBox.PerformLayout();
            this.yearBox.ResumeLayout(false);
            this.yearBox.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label nameLabel;
        private System.Windows.Forms.TextBox nameBox;
        private System.Windows.Forms.TextBox adressBox;
        private System.Windows.Forms.Label passwordLabel;
        private System.Windows.Forms.Label idLabel;
        private System.Windows.Forms.Label codeLabel;
        private System.Windows.Forms.Label addressLabel;
        private System.Windows.Forms.Label phoneLabel;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.MaskedTextBox phoneNumber;
        private System.Windows.Forms.DateTimePicker birthDate;
        private System.Windows.Forms.DateTimePicker regDate;
        private System.Windows.Forms.Button regBtn;
        private System.Windows.Forms.Button resetBtn;
        private System.Windows.Forms.GroupBox genderBox;
        private System.Windows.Forms.GroupBox yearBox;
        private System.Windows.Forms.CheckBox csharpBox;
        private System.Windows.Forms.CheckBox pythonBox;
        private System.Windows.Forms.CheckBox cplusplusBox;
        private System.Windows.Forms.RadioButton femaleBtn;
        private System.Windows.Forms.RadioButton maleBtn;
        private System.Windows.Forms.RadioButton fourthyearBtn;
        private System.Windows.Forms.RadioButton thirdyearBtn;
        private System.Windows.Forms.RadioButton secondyearBtn;
        private System.Windows.Forms.RadioButton firstyearBtn;
        private System.Windows.Forms.Label skillsLabel;
        private System.Windows.Forms.Button addBtn;
        private System.Windows.Forms.ComboBox listBox;
        private System.Windows.Forms.TextBox passwordBox;
        private System.Windows.Forms.MaskedTextBox idBox;
        private System.Windows.Forms.MaskedTextBox codeBox;
        private System.Windows.Forms.Button show_hide_btn;
    }
}