namespace Lab2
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
            txtA1 = new TextBox();
            txtB1 = new TextBox();
            txtA2 = new TextBox();
            txtB2 = new TextBox();
            btnAdd = new Button();
            btnSub = new Button();
            btnMul = new Button();
            lblResult = new Label();
            SuspendLayout();
            // 
            // txtA1
            // 
            txtA1.Location = new Point(41, 30);
            txtA1.Name = "txtA1";
            txtA1.Size = new Size(90, 27);
            txtA1.TabIndex = 0;
            // 
            // txtB1
            // 
            txtB1.Location = new Point(179, 30);
            txtB1.Name = "txtB1";
            txtB1.Size = new Size(90, 27);
            txtB1.TabIndex = 1;
            // 
            // txtA2
            // 
            txtA2.Location = new Point(41, 90);
            txtA2.Name = "txtA2";
            txtA2.Size = new Size(90, 27);
            txtA2.TabIndex = 2;
            // 
            // txtB2
            // 
            txtB2.Location = new Point(179, 90);
            txtB2.Name = "txtB2";
            txtB2.Size = new Size(90, 27);
            txtB2.TabIndex = 3;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(39, 162);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Додати";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnSub
            // 
            btnSub.Location = new Point(179, 162);
            btnSub.Name = "btnSub";
            btnSub.Size = new Size(94, 29);
            btnSub.TabIndex = 5;
            btnSub.Text = "Відняти";
            btnSub.UseVisualStyleBackColor = true;
            btnSub.Click += btnSub_Click;
            // 
            // btnMul
            // 
            btnMul.Location = new Point(336, 162);
            btnMul.Name = "btnMul";
            btnMul.Size = new Size(114, 29);
            btnMul.TabIndex = 6;
            btnMul.Text = "Помножити";
            btnMul.UseVisualStyleBackColor = true;
            btnMul.Click += btnMul_Click;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(509, 167);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(0, 20);
            lblResult.TabIndex = 7;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblResult);
            Controls.Add(btnMul);
            Controls.Add(btnSub);
            Controls.Add(btnAdd);
            Controls.Add(txtB2);
            Controls.Add(txtA2);
            Controls.Add(txtB1);
            Controls.Add(txtA1);
            Name = "Form1";
            Text = "Кобилко С.Д. Варіант №3";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtA1;
        private TextBox txtB1;
        private TextBox txtA2;
        private TextBox txtB2;
        private Button btnAdd;
        private Button btnSub;
        private Button btnMul;
        private Label lblResult;
    }
}
