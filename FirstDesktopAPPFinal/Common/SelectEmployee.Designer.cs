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
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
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
            ProgeressGridView = new DataGridView();
            button10 = new Button();
            button9 = new Button();
            button8 = new Button();
            panel5 = new Panel();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)EmployeesProjects).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ProgeressGridView).BeginInit();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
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
            panel1.BackgroundImage = Properties.Resources._418889;
            panel1.Controls.Add(button7);
            panel1.Controls.Add(button2);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(191, 448);
            panel1.TabIndex = 2;
            // 
            // button7
            // 
            button7.BackColor = Color.Indigo;
            button7.FlatStyle = FlatStyle.Flat;
            button7.ForeColor = Color.MediumSlateBlue;
            button7.Location = new Point(2, 225);
            button7.Name = "button7";
            button7.Size = new Size(189, 29);
            button7.TabIndex = 1;
            button7.Text = "Progress";
            button7.UseVisualStyleBackColor = false;
            button7.Click += button7_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Indigo;
            button2.FlatStyle = FlatStyle.Flat;
            button2.ForeColor = Color.MediumSlateBlue;
            button2.Location = new Point(2, 171);
            button2.Name = "button2";
            button2.Size = new Size(189, 29);
            button2.TabIndex = 0;
            button2.Text = "Projects";
            button2.UseVisualStyleBackColor = false;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Indigo;
            panel2.BackgroundImage = Properties.Resources._316569;
            panel2.Controls.Add(button6);
            panel2.Controls.Add(employeesearchtextbox);
            panel2.Controls.Add(button5);
            panel2.Controls.Add(button4);
            panel2.Controls.Add(button3);
            panel2.Controls.Add(EmployeesProjects);
            panel2.Location = new Point(192, 106);
            panel2.Name = "panel2";
            panel2.Size = new Size(607, 342);
            panel2.TabIndex = 3;
            panel2.Paint += panel2_Paint;
            // 
            // button6
            // 
            button6.BackColor = Color.Indigo;
            button6.FlatStyle = FlatStyle.Popup;
            button6.ForeColor = Color.MediumSlateBlue;
            button6.Location = new Point(480, 34);
            button6.Name = "button6";
            button6.Size = new Size(94, 29);
            button6.TabIndex = 5;
            button6.Text = "Search";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // employeesearchtextbox
            // 
            employeesearchtextbox.BackColor = Color.Indigo;
            employeesearchtextbox.BorderStyle = BorderStyle.FixedSingle;
            employeesearchtextbox.Location = new Point(42, 34);
            employeesearchtextbox.Name = "employeesearchtextbox";
            employeesearchtextbox.Size = new Size(427, 27);
            employeesearchtextbox.TabIndex = 4;
            // 
            // button5
            // 
            button5.BackColor = Color.Indigo;
            button5.FlatStyle = FlatStyle.Popup;
            button5.ForeColor = Color.MediumSlateBlue;
            button5.Location = new Point(453, 96);
            button5.Name = "button5";
            button5.Size = new Size(94, 29);
            button5.TabIndex = 3;
            button5.Text = "Refresh";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.Indigo;
            button4.FlatStyle = FlatStyle.Popup;
            button4.ForeColor = Color.MediumSlateBlue;
            button4.Location = new Point(243, 96);
            button4.Name = "button4";
            button4.Size = new Size(149, 29);
            button4.TabIndex = 2;
            button4.Text = "Completed Projects";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.Indigo;
            button3.FlatStyle = FlatStyle.Popup;
            button3.ForeColor = Color.MediumSlateBlue;
            button3.Location = new Point(50, 95);
            button3.Name = "button3";
            button3.Size = new Size(128, 29);
            button3.TabIndex = 1;
            button3.Text = "Pending Projects";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // EmployeesProjects
            // 
            EmployeesProjects.BackgroundColor = Color.MediumSlateBlue;
            EmployeesProjects.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.Indigo;
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle5.ForeColor = Color.MediumSlateBlue;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.False;
            EmployeesProjects.DefaultCellStyle = dataGridViewCellStyle5;
            EmployeesProjects.GridColor = Color.MediumSlateBlue;
            EmployeesProjects.Location = new Point(24, 142);
            EmployeesProjects.Name = "EmployeesProjects";
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.Indigo;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = Color.MediumSlateBlue;
            dataGridViewCellStyle6.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.True;
            EmployeesProjects.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            EmployeesProjects.RowHeadersWidth = 51;
            EmployeesProjects.Size = new Size(550, 195);
            EmployeesProjects.TabIndex = 0;
            EmployeesProjects.CellContentClick += dataGridView1_CellContentClick;
            // 
            // panel3
            // 
            panel3.BackgroundImage = Properties.Resources._316569;
            panel3.Controls.Add(ProgeressGridView);
            panel3.Controls.Add(button10);
            panel3.Controls.Add(button9);
            panel3.Controls.Add(button8);
            panel3.Location = new Point(191, 103);
            panel3.Name = "panel3";
            panel3.Size = new Size(608, 345);
            panel3.TabIndex = 6;
            panel3.Visible = false;
            // 
            // ProgeressGridView
            // 
            ProgeressGridView.BackgroundColor = Color.MediumSlateBlue;
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = Color.Indigo;
            dataGridViewCellStyle7.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle7.ForeColor = Color.MediumSlateBlue;
            dataGridViewCellStyle7.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.True;
            ProgeressGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            ProgeressGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = Color.Indigo;
            dataGridViewCellStyle8.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle8.ForeColor = Color.MediumSlateBlue;
            dataGridViewCellStyle8.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.False;
            ProgeressGridView.DefaultCellStyle = dataGridViewCellStyle8;
            ProgeressGridView.GridColor = Color.Indigo;
            ProgeressGridView.Location = new Point(23, 107);
            ProgeressGridView.Name = "ProgeressGridView";
            ProgeressGridView.RowHeadersWidth = 51;
            ProgeressGridView.Size = new Size(550, 188);
            ProgeressGridView.TabIndex = 4;
            ProgeressGridView.CellClick += ProgeressGridView_CellClick;
            // 
            // button10
            // 
            button10.BackColor = Color.Indigo;
            button10.FlatStyle = FlatStyle.Popup;
            button10.ForeColor = Color.MediumSlateBlue;
            button10.Location = new Point(427, 51);
            button10.Name = "button10";
            button10.Size = new Size(120, 29);
            button10.TabIndex = 3;
            button10.Text = "UpdateStatus";
            button10.UseVisualStyleBackColor = false;
            // 
            // button9
            // 
            button9.BackColor = Color.Indigo;
            button9.FlatStyle = FlatStyle.Popup;
            button9.ForeColor = Color.MediumSlateBlue;
            button9.Location = new Point(243, 52);
            button9.Name = "button9";
            button9.Size = new Size(124, 29);
            button9.TabIndex = 2;
            button9.Text = "MarkAs Pending";
            button9.UseVisualStyleBackColor = false;
            button9.Click += button9_Click;
            // 
            // button8
            // 
            button8.BackColor = Color.Indigo;
            button8.FlatStyle = FlatStyle.Popup;
            button8.ForeColor = Color.MediumSlateBlue;
            button8.Location = new Point(51, 51);
            button8.Name = "button8";
            button8.Size = new Size(135, 29);
            button8.TabIndex = 1;
            button8.Text = "MarkAs Complete";
            button8.UseVisualStyleBackColor = false;
            button8.Click += button8_Click;
            // 
            // panel5
            // 
            panel5.BackgroundImage = Properties.Resources._418889;
            panel5.Controls.Add(label1);
            panel5.Controls.Add(pictureBox1);
            panel5.Location = new Point(0, 0);
            panel5.Name = "panel5";
            panel5.Size = new Size(798, 103);
            panel5.TabIndex = 10;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Cooper Black", 13.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(43, 23, 69);
            label1.Location = new Point(77, 10);
            label1.Name = "label1";
            label1.Size = new Size(194, 78);
            label1.TabIndex = 4;
            label1.Text = "PROJECT\r\nMANAGEMENT\r\nSYSTEM";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = Properties.Resources.project_management_icon_editable_stroke_linear_style_sign_for_use_web_design_logo_symbol_illustration_vector;
            pictureBox1.Location = new Point(-33, -41);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(166, 187);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // SelectEmployee
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel2);
            Controls.Add(panel3);
            Controls.Add(panel5);
            Controls.Add(panel1);
            Controls.Add(button1);
            Controls.Add(employeeCombobox);
            FormBorderStyle = FormBorderStyle.None;
            Name = "SelectEmployee";
            Text = "SelectEmployee";
            Load += SelectEmployee_Load;
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)EmployeesProjects).EndInit();
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)ProgeressGridView).EndInit();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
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
        private Button button10;
        private Button button9;
        private Button button8;
        private DataGridView ProgeressGridView;
        private Panel panel5;
        private Label label1;
        private PictureBox pictureBox1;
    }
}