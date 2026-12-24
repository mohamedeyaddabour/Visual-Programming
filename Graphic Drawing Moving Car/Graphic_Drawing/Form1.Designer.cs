namespace Graphic_Drawing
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
            drawBtn = new Button();
            clearBtn = new Button();
            carBtn = new Button();
            SuspendLayout();
            // 
            // drawBtn
            // 
            drawBtn.Location = new Point(22, 22);
            drawBtn.Name = "drawBtn";
            drawBtn.Size = new Size(94, 29);
            drawBtn.TabIndex = 0;
            drawBtn.Text = "Draw";
            drawBtn.UseVisualStyleBackColor = true;
            // 
            // clearBtn
            // 
            clearBtn.Location = new Point(22, 111);
            clearBtn.Name = "clearBtn";
            clearBtn.Size = new Size(94, 29);
            clearBtn.TabIndex = 1;
            clearBtn.Text = "Clear";
            clearBtn.UseVisualStyleBackColor = true;
            // 
            // carBtn
            // 
            carBtn.Location = new Point(22, 66);
            carBtn.Name = "carBtn";
            carBtn.Size = new Size(94, 29);
            carBtn.TabIndex = 1;
            carBtn.Text = "Insert Car";
            carBtn.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1378, 790);
            Controls.Add(carBtn);
            Controls.Add(clearBtn);
            Controls.Add(drawBtn);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button drawBtn;
        private Button clearBtn;
        private Button carBtn;
    }
}
