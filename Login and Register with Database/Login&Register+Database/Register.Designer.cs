namespace LoginRegisterDatabase
{
    partial class Register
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
            textPassword = new TextBox();
            lblName = new Label();
            lblEmail = new Label();
            lblPassword = new Label();
            lblRegister = new Label();
            registerBtn = new Button();
            lblLogin = new Label();
            label1 = new Label();
            textEmail = new TextBox();
            textName = new TextBox();
            SuspendLayout();
            // 
            // textPassword
            // 
            textPassword.Location = new Point(138, 221);
            textPassword.Name = "textPassword";
            textPassword.PasswordChar = '*';
            textPassword.Size = new Size(206, 27);
            textPassword.TabIndex = 2;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(39, 148);
            lblName.Name = "lblName";
            lblName.Size = new Size(49, 20);
            lblName.TabIndex = 3;
            lblName.Text = "Name";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(39, 186);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(46, 20);
            lblEmail.TabIndex = 4;
            lblEmail.Text = "Email";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(39, 224);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(70, 20);
            lblPassword.TabIndex = 5;
            lblPassword.Text = "Password";
            // 
            // lblRegister
            // 
            lblRegister.AutoSize = true;
            lblRegister.Font = new Font("Malgun Gothic", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRegister.Location = new Point(384, 153);
            lblRegister.Name = "lblRegister";
            lblRegister.Size = new Size(382, 81);
            lblRegister.TabIndex = 6;
            lblRegister.Text = "Registration";
            // 
            // registerBtn
            // 
            registerBtn.Location = new Point(302, 341);
            registerBtn.Name = "registerBtn";
            registerBtn.Size = new Size(199, 29);
            registerBtn.TabIndex = 7;
            registerBtn.Text = "Register";
            registerBtn.UseVisualStyleBackColor = true;
            registerBtn.Click += registerBtn_Click;
            // 
            // lblLogin
            // 
            lblLogin.AutoSize = true;
            lblLogin.ForeColor = SystemColors.Highlight;
            lblLogin.Location = new Point(438, 375);
            lblLogin.Name = "lblLogin";
            lblLogin.Size = new Size(50, 20);
            lblLogin.TabIndex = 19;
            lblLogin.Text = "Log in";
            lblLogin.Click += lblLogin_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(317, 375);
            label1.Name = "label1";
            label1.Size = new Size(126, 20);
            label1.TabIndex = 18;
            label1.Text = "Have an account?";
            // 
            // textEmail
            // 
            textEmail.Location = new Point(138, 183);
            textEmail.Name = "textEmail";
            textEmail.Size = new Size(206, 27);
            textEmail.TabIndex = 20;
            // 
            // textName
            // 
            textName.Location = new Point(138, 145);
            textName.Name = "textName";
            textName.Size = new Size(206, 27);
            textName.TabIndex = 21;
            // 
            // Register
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(textName);
            Controls.Add(textEmail);
            Controls.Add(lblLogin);
            Controls.Add(label1);
            Controls.Add(registerBtn);
            Controls.Add(lblRegister);
            Controls.Add(lblPassword);
            Controls.Add(lblEmail);
            Controls.Add(lblName);
            Controls.Add(textPassword);
            Name = "Register";
            Text = "Register";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textPassword;
        private Label lblName;
        private Label lblEmail;
        private Label lblPassword;
        private Label lblRegister;
        private Button registerBtn;
        private Label lblLogin;
        private Label label1;
        private TextBox textBox4;
        private TextBox textBox5;
        private TextBox textEmail;
        private TextBox textName;
    }
}