namespace Simple_Calculator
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            this.firstBox = new TextBox();
            secondBox = new TextBox();
            resultBox = new TextBox();
            calculateBtn = new Button();
            addBtn = new RadioButton();
            operationGroup = new GroupBox();
            subtractBtn = new RadioButton();
            divideBtn = new RadioButton();
            multiplyBtn = new RadioButton();
            operationGroup.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Albert Sans", 22F);
            label1.Location = new Point(220, 22);
            label1.Name = "label1";
            label1.Size = new Size(322, 53);
            label1.TabIndex = 1;
            label1.Text = "Simple Calculator";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Albert Sans", 14F);
            label2.Location = new Point(126, 127);
            label2.Name = "label2";
            label2.Size = new Size(160, 34);
            label2.TabIndex = 2;
            label2.Text = "First Number";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Albert Sans", 14F);
            label3.Location = new Point(126, 185);
            label3.Name = "label3";
            label3.Size = new Size(196, 34);
            label3.TabIndex = 3;
            label3.Text = "Second Number";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Albert Sans", 14F);
            label4.Location = new Point(126, 308);
            label4.Name = "label4";
            label4.Size = new Size(200, 34);
            label4.TabIndex = 4;
            label4.Text = "Operation Result";
            // 
            // firstBox
            // 
            this.firstBox.Font = new Font("Albert Sans", 14F);
            this.firstBox.Location = new Point(341, 124);
            this.firstBox.Name = "firstBox";
            this.firstBox.Size = new Size(259, 35);
            this.firstBox.TabIndex = 5;
            // 
            // secondBox
            // 
            secondBox.Font = new Font("Albert Sans", 14F);
            secondBox.Location = new Point(341, 182);
            secondBox.Name = "secondBox";
            secondBox.Size = new Size(259, 35);
            secondBox.TabIndex = 6;
            // 
            // resultBox
            // 
            resultBox.BackColor = SystemColors.ControlLightLight;
            resultBox.Font = new Font("Albert Sans", 14F);
            resultBox.Location = new Point(341, 305);
            resultBox.Name = "resultBox";
            resultBox.ReadOnly = true;
            resultBox.Size = new Size(259, 35);
            resultBox.TabIndex = 7;
            // 
            // calculateBtn
            // 
            calculateBtn.Font = new Font("Albert Sans", 10F);
            calculateBtn.Location = new Point(452, 364);
            calculateBtn.Name = "calculateBtn";
            calculateBtn.Size = new Size(148, 34);
            calculateBtn.TabIndex = 8;
            calculateBtn.Text = "Calculate";
            calculateBtn.UseVisualStyleBackColor = true;
            calculateBtn.Click += calculateBtn_Click;
            // 
            // addBtn
            // 
            addBtn.AutoSize = true;
            addBtn.Location = new Point(53, 26);
            addBtn.Name = "addBtn";
            addBtn.Size = new Size(58, 24);
            addBtn.TabIndex = 9;
            addBtn.TabStop = true;
            addBtn.Text = "Add";
            addBtn.UseVisualStyleBackColor = true;
            // 
            // operationGroup
            // 
            operationGroup.Controls.Add(multiplyBtn);
            operationGroup.Controls.Add(divideBtn);
            operationGroup.Controls.Add(subtractBtn);
            operationGroup.Controls.Add(addBtn);
            operationGroup.Location = new Point(126, 237);
            operationGroup.Name = "operationGroup";
            operationGroup.Size = new Size(474, 62);
            operationGroup.TabIndex = 10;
            operationGroup.TabStop = false;
            operationGroup.Text = "Operation";
            // 
            // subtractBtn
            // 
            subtractBtn.AutoSize = true;
            subtractBtn.Location = new Point(139, 26);
            subtractBtn.Name = "subtractBtn";
            subtractBtn.Size = new Size(85, 24);
            subtractBtn.TabIndex = 10;
            subtractBtn.TabStop = true;
            subtractBtn.Text = "Subtract";
            subtractBtn.UseVisualStyleBackColor = true;
            // 
            // divideBtn
            // 
            divideBtn.AutoSize = true;
            divideBtn.Location = new Point(242, 26);
            divideBtn.Name = "divideBtn";
            divideBtn.Size = new Size(73, 24);
            divideBtn.TabIndex = 11;
            divideBtn.TabStop = true;
            divideBtn.Text = "Divide";
            divideBtn.UseVisualStyleBackColor = true;
            // 
            // multiplyBtn
            // 
            multiplyBtn.AutoSize = true;
            multiplyBtn.Location = new Point(346, 26);
            multiplyBtn.Name = "multiplyBtn";
            multiplyBtn.Size = new Size(84, 24);
            multiplyBtn.TabIndex = 12;
            multiplyBtn.TabStop = true;
            multiplyBtn.Text = "Multiply";
            multiplyBtn.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(800, 450);
            Controls.Add(calculateBtn);
            Controls.Add(resultBox);
            Controls.Add(secondBox);
            Controls.Add(this.firstBox);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(operationGroup);
            Name = "Form1";
            Text = "Form1";
            operationGroup.ResumeLayout(false);
            operationGroup.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox firstBox;
        private TextBox secondBox;
        private TextBox resultBox;
        private Button calculateBtn;
        private RadioButton addBtn;
        private GroupBox operationGroup;
        private RadioButton multiplyBtn;
        private RadioButton divideBtn;
        private RadioButton subtractBtn;
    }
}
