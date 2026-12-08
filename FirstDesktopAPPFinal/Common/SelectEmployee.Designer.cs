namespace FirstDesktopAPPFinal.Common
{
    partial class SelectEmployee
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
            employeeCombobox = new ComboBox();
            button1 = new Button();
            panel1 = new Panel();
            button7 = new Button();
            button2 = new Button();
            panel2 = new Panel();
            button6 = new Button();
            employeesearchtextbox = new TextBox();
            button5 = new Button();
            button4 = new Button();
            button3 = new Button();
            EmployeesProjects = new DataGridView();
            panel3 = new Panel();
            button10 = new Button();
            button9 = new Button();
            button8 = new Button();
            dataGridView1 = new DataGridView();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)EmployeesProjects).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // employeeCombobox
            // 
            employeeCombobox.FormattingEnabled = true;
            employeeCombobox.Location = new Point(308, 171);
            employeeCombobox.Name = "employeeCombobox";
            employeeCombobox.Size = new Size(212, 28);
            employeeCombobox.TabIndex = 0;
            employeeCombobox.Text = "Select Employee";
            employeeCombobox.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // button1
            // 
            button1.Location = new Point(359, 229);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 1;
            button1.Text = "Login";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(button7);
            panel1.Controls.Add(button2);
            panel1.Location = new Point(2, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(189, 448);
            panel1.TabIndex = 2;
            // 
            // button7
            // 
            button7.Location = new Point(0, 225);
            button7.Name = "button7";
            button7.Size = new Size(189, 29);
            button7.TabIndex = 1;
            button7.Text = "Progress";
            button7.UseVisualStyleBackColor = true;
            button7.Click += button7_Click;
            // 
            // button2
            // 
            button2.Location = new Point(0, 171);
            button2.Name = "button2";
            button2.Size = new Size(189, 29);
            button2.TabIndex = 0;
            button2.Text = "Projects";
            button2.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            panel2.Controls.Add(button6);
            panel2.Controls.Add(employeesearchtextbox);
            panel2.Controls.Add(button5);
            panel2.Controls.Add(button4);
            panel2.Controls.Add(button3);
            panel2.Controls.Add(EmployeesProjects);
            panel2.Location = new Point(194, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(605, 448);
            panel2.TabIndex = 3;
            panel2.Paint += panel2_Paint;
            // 
            // button6
            // 
            button6.Location = new Point(483, 136);
            button6.Name = "button6";
            button6.Size = new Size(94, 29);
            button6.TabIndex = 5;
            button6.Text = "Search";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // employeesearchtextbox
            // 
            employeesearchtextbox.Location = new Point(45, 138);
            employeesearchtextbox.Name = "employeesearchtextbox";
            employeesearchtextbox.Size = new Size(427, 27);
            employeesearchtextbox.TabIndex = 4;
            // 
            // button5
            // 
            button5.Location = new Point(430, 195);
            button5.Name = "button5";
            button5.Size = new Size(94, 29);
            button5.TabIndex = 3;
            button5.Text = "Refresh";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button4
            // 
            button4.Location = new Point(236, 196);
            button4.Name = "button4";
            button4.Size = new Size(149, 29);
            button4.TabIndex = 2;
            button4.Text = "Completed Projects";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.Location = new Point(61, 196);
            button3.Name = "button3";
            button3.Size = new Size(128, 29);
            button3.TabIndex = 1;
            button3.Text = "Pending Projects";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // EmployeesProjects
            // 
            EmployeesProjects.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            EmployeesProjects.Location = new Point(27, 243);
            EmployeesProjects.Name = "EmployeesProjects";
            EmployeesProjects.RowHeadersWidth = 51;
            EmployeesProjects.Size = new Size(550, 195);
            EmployeesProjects.TabIndex = 0;
            EmployeesProjects.CellContentClick += dataGridView1_CellContentClick;
            // 
            // panel3
            // 
            panel3.Controls.Add(button10);
            panel3.Controls.Add(button9);
            panel3.Controls.Add(button8);
            panel3.Controls.Add(dataGridView1);
            panel3.Location = new Point(191, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(605, 448);
            panel3.TabIndex = 6;
            panel3.Visible = false;
            // 
            // button10
            // 
            button10.Location = new Point(433, 194);
            button10.Name = "button10";
            button10.Size = new Size(94, 29);
            button10.TabIndex = 3;
            button10.Text = "button10";
            button10.UseVisualStyleBackColor = true;
            // 
            // button9
            // 
            button9.Location = new Point(249, 195);
            button9.Name = "button9";
            button9.Size = new Size(124, 29);
            button9.TabIndex = 2;
            button9.Text = "MarkAs Pending";
            button9.UseVisualStyleBackColor = true;
            // 
            // button8
            // 
            button8.Location = new Point(57, 194);
            button8.Name = "button8";
            button8.Size = new Size(135, 29);
            button8.TabIndex = 1;
            button8.Text = "MarkAs Complete";
            button8.UseVisualStyleBackColor = true;
            button8.Click += button8_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(30, 243);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(550, 188);
            dataGridView1.TabIndex = 0;
            // 
            // SelectEmployee
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(button1);
            Controls.Add(employeeCombobox);
            Name = "SelectEmployee";
            Text = "SelectEmployee";
            Load += SelectEmployee_Load;
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)EmployeesProjects).EndInit();
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ComboBox employeeCombobox;
        private Button button1;
        private Panel panel1;
        private Button button2;
        private Panel panel2;
        private DataGridView EmployeesProjects;
        private Button button5;
        private Button button4;
        private Button button3;
        private Button button6;
        private TextBox employeesearchtextbox;
        private Panel panel3;
        private Button button7;
        private DataGridView dataGridView1;
        private Button button10;
        private Button button9;
        private Button button8;
    }
}