namespace Student_Grade_Calculator
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblGrade = new Label();
            lblMidterm = new Label();
            lblProject = new Label();
            lblFinal = new Label();
            label1 = new Label();
            midtermBox = new TextBox();
            projectBox = new TextBox();
            assignmentBox = new TextBox();
            finalBox = new TextBox();
            midtermPerc = new TextBox();
            projectPerc = new TextBox();
            assignmentPerc = new TextBox();
            finalPerc = new TextBox();
            btnCalculate = new Button();
            lblResult = new Label();
            SuspendLayout();
            // 
            // lblGrade
            // 
            lblGrade.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblGrade.AutoSize = true;
            lblGrade.Font = new Font("Albert Sans", 22.1999989F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblGrade.Location = new Point(234, 27);
            lblGrade.Name = "lblGrade";
            lblGrade.Size = new Size(311, 53);
            lblGrade.TabIndex = 0;
            lblGrade.Text = "Grade Calculator";
            lblGrade.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblMidterm
            // 
            lblMidterm.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblMidterm.AutoSize = true;
            lblMidterm.Font = new Font("Albert Sans", 14F);
            lblMidterm.Location = new Point(100, 140);
            lblMidterm.Name = "lblMidterm";
            lblMidterm.Size = new Size(110, 34);
            lblMidterm.TabIndex = 1;
            lblMidterm.Text = "Midterm";
            lblMidterm.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblProject
            // 
            lblProject.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblProject.AutoSize = true;
            lblProject.Font = new Font("Albert Sans", 14F);
            lblProject.Location = new Point(100, 200);
            lblProject.Name = "lblProject";
            lblProject.Size = new Size(93, 34);
            lblProject.TabIndex = 2;
            lblProject.Text = "Project";
            lblProject.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblFinal
            // 
            lblFinal.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblFinal.AutoSize = true;
            lblFinal.Font = new Font("Albert Sans", 14F);
            lblFinal.Location = new Point(100, 316);
            lblFinal.Name = "lblFinal";
            lblFinal.Size = new Size(67, 34);
            lblFinal.TabIndex = 3;
            lblFinal.Text = "Final";
            lblFinal.TextAlign = ContentAlignment.TopCenter;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Albert Sans", 14F);
            label1.Location = new Point(100, 257);
            label1.Name = "label1";
            label1.Size = new Size(157, 34);
            label1.TabIndex = 4;
            label1.Text = "Assignments";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // midtermBox
            // 
            midtermBox.Font = new Font("Albert Sans", 14F);
            midtermBox.Location = new Point(275, 137);
            midtermBox.Name = "midtermBox";
            midtermBox.Size = new Size(268, 35);
            midtermBox.TabIndex = 5;
            // 
            // projectBox
            // 
            projectBox.Font = new Font("Albert Sans", 14F);
            projectBox.Location = new Point(275, 197);
            projectBox.Name = "projectBox";
            projectBox.Size = new Size(268, 35);
            projectBox.TabIndex = 6;
            // 
            // assignmentBox
            // 
            assignmentBox.Font = new Font("Albert Sans", 14F);
            assignmentBox.Location = new Point(275, 254);
            assignmentBox.Name = "assignmentBox";
            assignmentBox.Size = new Size(268, 35);
            assignmentBox.TabIndex = 7;
            // 
            // finalBox
            // 
            finalBox.Font = new Font("Albert Sans", 14F);
            finalBox.Location = new Point(275, 313);
            finalBox.Name = "finalBox";
            finalBox.Size = new Size(268, 35);
            finalBox.TabIndex = 8;
            // 
            // midtermPerc
            // 
            midtermPerc.Font = new Font("Albert Sans", 14F);
            midtermPerc.Location = new Point(549, 137);
            midtermPerc.Name = "midtermPerc";
            midtermPerc.Size = new Size(110, 35);
            midtermPerc.TabIndex = 9;
            // 
            // projectPerc
            // 
            projectPerc.Font = new Font("Albert Sans", 14F);
            projectPerc.Location = new Point(549, 197);
            projectPerc.Name = "projectPerc";
            projectPerc.Size = new Size(110, 35);
            projectPerc.TabIndex = 10;
            // 
            // assignmentPerc
            // 
            assignmentPerc.Font = new Font("Albert Sans", 14F);
            assignmentPerc.Location = new Point(549, 254);
            assignmentPerc.Name = "assignmentPerc";
            assignmentPerc.Size = new Size(110, 35);
            assignmentPerc.TabIndex = 11;
            // 
            // finalPerc
            // 
            finalPerc.Font = new Font("Albert Sans", 14F);
            finalPerc.Location = new Point(549, 313);
            finalPerc.Name = "finalPerc";
            finalPerc.Size = new Size(110, 35);
            finalPerc.TabIndex = 12;
            // 
            // btnCalculate
            // 
            btnCalculate.Font = new Font("Albert Sans", 12F);
            btnCalculate.Location = new Point(472, 385);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(187, 41);
            btnCalculate.TabIndex = 13;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Font = new Font("Albert Sans", 14F);
            lblResult.Location = new Point(100, 445);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(94, 34);
            lblResult.TabIndex = 14;
            lblResult.Text = "Result: ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(781, 516);
            Controls.Add(lblResult);
            Controls.Add(btnCalculate);
            Controls.Add(finalPerc);
            Controls.Add(assignmentPerc);
            Controls.Add(projectPerc);
            Controls.Add(midtermPerc);
            Controls.Add(finalBox);
            Controls.Add(assignmentBox);
            Controls.Add(projectBox);
            Controls.Add(midtermBox);
            Controls.Add(label1);
            Controls.Add(lblFinal);
            Controls.Add(lblProject);
            Controls.Add(lblMidterm);
            Controls.Add(lblGrade);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblGrade;
        private Label lblMidterm;
        private Label lblProject;
        private Label lblFinal;
        private Label label1;
        private TextBox midtermBox;
        private TextBox projectBox;
        private TextBox assignmentBox;
        private TextBox finalBox;
        private TextBox midtermPerc;
        private TextBox projectPerc;
        private TextBox assignmentPerc;
        private TextBox finalPerc;
        private Button btnCalculate;
        private Label lblResult;
    }
}
