namespace FirstDesktopAPPFinal.Common
{
    partial class AdminEmployees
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
            panel1 = new Panel();
            button2 = new Button();
            button1 = new Button();
            employeeMenu = new Button();
            EmployeeGridview = new DataGridView();
            refreshButton = new Button();
            deleteButton = new Button();
            button4 = new Button();
            employeeSearchBox = new TextBox();
            panel2 = new Panel();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)EmployeeGridview).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackgroundImage = Properties.Resources._418889;
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(employeeMenu);
            panel1.Location = new Point(4, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(201, 447);
            panel1.TabIndex = 1;
            // 
            // button2
            // 
            button2.BackColor = Color.Transparent;
            button2.FlatStyle = FlatStyle.Flat;
            button2.ForeColor = Color.MediumSlateBlue;
            button2.Location = new Point(0, 385);
            button2.Name = "button2";
            button2.Size = new Size(201, 29);
            button2.TabIndex = 4;
            button2.Text = "Go Back";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click_1;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(43, 23, 69);
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = Color.MediumSlateBlue;
            button1.Location = new Point(0, 255);
            button1.Name = "button1";
            button1.Size = new Size(201, 51);
            button1.TabIndex = 3;
            button1.Text = "Add Employee";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // employeeMenu
            // 
            employeeMenu.BackColor = Color.FromArgb(43, 23, 69);
            employeeMenu.FlatStyle = FlatStyle.Flat;
            employeeMenu.ForeColor = Color.MediumSlateBlue;
            employeeMenu.Location = new Point(0, 175);
            employeeMenu.Name = "employeeMenu";
            employeeMenu.Size = new Size(201, 53);
            employeeMenu.TabIndex = 0;
            employeeMenu.Text = "Employee Menu";
            employeeMenu.UseVisualStyleBackColor = false;
            // 
            // EmployeeGridview
            // 
            EmployeeGridview.BackgroundColor = Color.MediumSlateBlue;
            EmployeeGridview.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            EmployeeGridview.Location = new Point(222, 226);
            EmployeeGridview.Name = "EmployeeGridview";
            EmployeeGridview.RowHeadersWidth = 51;
            EmployeeGridview.Size = new Size(563, 207);
            EmployeeGridview.TabIndex = 2;
            EmployeeGridview.CellContentClick += dataGridView1_CellContentClick;
            // 
            // refreshButton
            // 
            refreshButton.BackColor = Color.Indigo;
            refreshButton.FlatStyle = FlatStyle.Popup;
            refreshButton.ForeColor = Color.MediumSlateBlue;
            refreshButton.Location = new Point(282, 186);
            refreshButton.Name = "refreshButton";
            refreshButton.Size = new Size(94, 29);
            refreshButton.TabIndex = 3;
            refreshButton.Text = "Refresh";
            refreshButton.UseVisualStyleBackColor = false;
            refreshButton.Click += refreshButton_Click;
            // 
            // deleteButton
            // 
            deleteButton.BackColor = Color.Indigo;
            deleteButton.FlatStyle = FlatStyle.Popup;
            deleteButton.ForeColor = Color.MediumSlateBlue;
            deleteButton.Location = new Point(464, 186);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(94, 29);
            deleteButton.TabIndex = 4;
            deleteButton.Text = "Delete";
            deleteButton.UseVisualStyleBackColor = false;
            deleteButton.Click += deleteButton_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.Indigo;
            button4.FlatStyle = FlatStyle.Popup;
            button4.ForeColor = Color.MediumSlateBlue;
            button4.Location = new Point(691, 135);
            button4.Name = "button4";
            button4.Size = new Size(94, 29);
            button4.TabIndex = 5;
            button4.Text = "Search";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // employeeSearchBox
            // 
            employeeSearchBox.BackColor = Color.MediumSlateBlue;
            employeeSearchBox.BorderStyle = BorderStyle.FixedSingle;
            employeeSearchBox.Location = new Point(222, 135);
            employeeSearchBox.Name = "employeeSearchBox";
            employeeSearchBox.Size = new Size(447, 27);
            employeeSearchBox.TabIndex = 6;
            // 
            // panel2
            // 
            panel2.BackgroundImage = Properties.Resources._418889;
            panel2.Controls.Add(label1);
            panel2.Controls.Add(pictureBox1);
            panel2.Location = new Point(4, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(791, 98);
            panel2.TabIndex = 9;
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
            // AdminEmployees
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources._316569;
            ClientSize = new Size(800, 450);
            Controls.Add(panel2);
            Controls.Add(employeeSearchBox);
            Controls.Add(button4);
            Controls.Add(deleteButton);
            Controls.Add(refreshButton);
            Controls.Add(EmployeeGridview);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "AdminEmployees";
            Text = "AdminEmployees";
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)EmployeeGridview).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Panel panel1;
        private Button employeeMenu;
        private DataGridView EmployeeGridview;
        private Button button1;
        private Button refreshButton;
        private Button deleteButton;
        private Button button4;
        private TextBox employeeSearchBox;
        private Panel panel2;
        private Label label1;
        private PictureBox pictureBox1;
        private Button button2;
    }
}