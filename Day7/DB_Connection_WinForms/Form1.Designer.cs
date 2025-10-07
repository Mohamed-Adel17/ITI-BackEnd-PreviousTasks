namespace DB_Connection_WinForms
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
            comboBox1 = new ComboBox();
            button1 = new Button();
            label1 = new Label();
            label2 = new Label();
            button3 = new Button();
            button2 = new Button();
            Fname = new TextBox();
            Salary = new TextBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            panel1 = new Panel();
            ID_txtbox = new TextBox();
            label6 = new Label();
            button4 = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(235, 67);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(249, 28);
            comboBox1.TabIndex = 0;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.AppWorkspace;
            button1.Font = new Font("Segoe UI", 14F);
            button1.Location = new Point(213, 147);
            button1.Name = "button1";
            button1.Size = new Size(125, 43);
            button1.TabIndex = 1;
            button1.Text = "List";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F);
            label1.Location = new Point(87, 61);
            label1.Name = "label1";
            label1.Size = new Size(129, 32);
            label1.TabIndex = 2;
            label1.Text = "Employees";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F);
            label2.ForeColor = SystemColors.Highlight;
            label2.Location = new Point(507, 277);
            label2.Name = "label2";
            label2.Size = new Size(0, 32);
            label2.TabIndex = 3;
            // 
            // button3
            // 
            button3.BackColor = SystemColors.GradientActiveCaption;
            button3.Font = new Font("Segoe UI", 14F);
            button3.Location = new Point(373, 123);
            button3.Name = "button3";
            button3.Size = new Size(125, 43);
            button3.TabIndex = 5;
            button3.Text = "+ Salary";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.BackColor = SystemColors.GradientActiveCaption;
            button2.Font = new Font("Segoe UI", 14F);
            button2.Location = new Point(373, 172);
            button2.Name = "button2";
            button2.Size = new Size(125, 43);
            button2.TabIndex = 6;
            button2.Text = "- Salary";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // Fname
            // 
            Fname.Location = new Point(174, 99);
            Fname.Name = "Fname";
            Fname.Size = new Size(125, 27);
            Fname.TabIndex = 7;
            // 
            // Salary
            // 
            Salary.Location = new Point(174, 140);
            Salary.Name = "Salary";
            Salary.Size = new Size(125, 27);
            Salary.TabIndex = 8;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(34, 93);
            label3.Name = "label3";
            label3.Size = new Size(106, 28);
            label3.TabIndex = 9;
            label3.Text = "First Name";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(34, 140);
            label4.Name = "label4";
            label4.Size = new Size(65, 28);
            label4.TabIndex = 10;
            label4.Text = "Salary";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.Location = new Point(74, 11);
            label5.Name = "label5";
            label5.Size = new Size(195, 28);
            label5.TabIndex = 11;
            label5.Text = "Insert New Employee";
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlLight;
            panel1.Controls.Add(ID_txtbox);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(button4);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(Fname);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(Salary);
            panel1.Controls.Add(label4);
            panel1.Location = new Point(631, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(335, 228);
            panel1.TabIndex = 12;
            // 
            // ID_txtbox
            // 
            ID_txtbox.Location = new Point(174, 55);
            ID_txtbox.Name = "ID_txtbox";
            ID_txtbox.Size = new Size(125, 27);
            ID_txtbox.TabIndex = 13;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F);
            label6.Location = new Point(34, 55);
            label6.Name = "label6";
            label6.Size = new Size(31, 28);
            label6.TabIndex = 14;
            label6.Text = "ID";
            // 
            // button4
            // 
            button4.BackColor = SystemColors.AppWorkspace;
            button4.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button4.Location = new Point(122, 181);
            button4.Name = "button4";
            button4.Size = new Size(81, 34);
            button4.TabIndex = 12;
            button4.Text = "Insert";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(978, 423);
            Controls.Add(panel1);
            Controls.Add(button2);
            Controls.Add(button3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button1);
            Controls.Add(comboBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboBox1;
        private Button button1;
        private Label label1;
        private Label label2;
        private Button button3;
        private Button button2;
        private TextBox Fname;
        private TextBox Salary;
        private Label label3;
        private Label label4;
        private Label label5;
        private Panel panel1;
        private Button button4;
        private TextBox ID_txtbox;
        private Label label6;
    }
}
