namespace StudentRegistrationSystem
{
    partial class Main_Form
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
            this.studentBtn = new System.Windows.Forms.Button();
            this.scoresBtn = new System.Windows.Forms.Button();
            this.classesBtn = new System.Windows.Forms.Button();
            this.exitBtn = new System.Windows.Forms.Button();
            this.usernameLabel = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // studentBtn
            // 
            this.studentBtn.BackColor = System.Drawing.SystemColors.Highlight;
            this.studentBtn.Font = new System.Drawing.Font("Microsoft Tai Le", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.studentBtn.ForeColor = System.Drawing.SystemColors.Control;
            this.studentBtn.Location = new System.Drawing.Point(91, 303);
            this.studentBtn.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.studentBtn.Name = "studentBtn";
            this.studentBtn.Size = new System.Drawing.Size(253, 55);
            this.studentBtn.TabIndex = 0;
            this.studentBtn.Text = "Student";
            this.studentBtn.UseVisualStyleBackColor = false;
            this.studentBtn.Click += new System.EventHandler(this.studentBtn_Click);
            // 
            // scoresBtn
            // 
            this.scoresBtn.BackColor = System.Drawing.SystemColors.Control;
            this.scoresBtn.Font = new System.Drawing.Font("Microsoft Tai Le", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.scoresBtn.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.scoresBtn.Location = new System.Drawing.Point(385, 303);
            this.scoresBtn.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.scoresBtn.Name = "scoresBtn";
            this.scoresBtn.Size = new System.Drawing.Size(253, 55);
            this.scoresBtn.TabIndex = 1;
            this.scoresBtn.Text = "Scores";
            this.scoresBtn.UseVisualStyleBackColor = false;
            this.scoresBtn.Click += new System.EventHandler(this.scoresBtn_Click);
            // 
            // classesBtn
            // 
            this.classesBtn.BackColor = System.Drawing.SystemColors.Control;
            this.classesBtn.Font = new System.Drawing.Font("Microsoft Tai Le", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.classesBtn.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.classesBtn.Location = new System.Drawing.Point(677, 303);
            this.classesBtn.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.classesBtn.Name = "classesBtn";
            this.classesBtn.Size = new System.Drawing.Size(253, 55);
            this.classesBtn.TabIndex = 2;
            this.classesBtn.Text = "Classes";
            this.classesBtn.UseVisualStyleBackColor = false;
            this.classesBtn.Click += new System.EventHandler(this.classesBtn_Click);
            // 
            // exitBtn
            // 
            this.exitBtn.BackColor = System.Drawing.SystemColors.Control;
            this.exitBtn.Font = new System.Drawing.Font("Microsoft Tai Le", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.exitBtn.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.exitBtn.Location = new System.Drawing.Point(91, 366);
            this.exitBtn.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.exitBtn.Name = "exitBtn";
            this.exitBtn.Size = new System.Drawing.Size(840, 55);
            this.exitBtn.TabIndex = 3;
            this.exitBtn.Text = "Exit";
            this.exitBtn.UseVisualStyleBackColor = false;
            this.exitBtn.Click += new System.EventHandler(this.exitBtn_Click);
            // 
            // usernameLabel
            // 
            this.usernameLabel.AutoSize = true;
            this.usernameLabel.Font = new System.Drawing.Font("Microsoft YaHei", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.usernameLabel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.usernameLabel.Location = new System.Drawing.Point(96, 217);
            this.usernameLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.usernameLabel.Name = "usernameLabel";
            this.usernameLabel.Size = new System.Drawing.Size(142, 35);
            this.usernameLabel.TabIndex = 4;
            this.usernameLabel.Text = "Welcome:";
            this.usernameLabel.Click += new System.EventHandler(this.usernameLabel_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(419, 80);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(163, 35);
            this.label2.TabIndex = 5;
            this.label2.Text = "Main Menu";
            // 
            // Main_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1067, 554);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.usernameLabel);
            this.Controls.Add(this.exitBtn);
            this.Controls.Add(this.classesBtn);
            this.Controls.Add(this.scoresBtn);
            this.Controls.Add(this.studentBtn);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Main_Form";
            this.Text = "Main_Form";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button studentBtn;
        private System.Windows.Forms.Button scoresBtn;
        private System.Windows.Forms.Button classesBtn;
        private System.Windows.Forms.Button exitBtn;
        private System.Windows.Forms.Label usernameLabel;
        private System.Windows.Forms.Label label2;
    }
}