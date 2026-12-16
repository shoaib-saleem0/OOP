namespace FirstDesktopAPPFinal.Common
{
    partial class AdminMenu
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
            adminLabel = new Label();
            projectsButton = new Button();
            employeeButton = new Button();
            button1 = new Button();
            panel1 = new Panel();
            label4 = new Label();
            button3 = new Button();
            panel2 = new Panel();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // adminLabel
            // 
            adminLabel.AutoSize = true;
            adminLabel.BackColor = Color.Transparent;
            adminLabel.Font = new Font("Berlin Sans FB Demi", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            adminLabel.ForeColor = Color.MediumSlateBlue;
            adminLabel.Location = new Point(426, 158);
            adminLabel.Name = "adminLabel";
            adminLabel.Size = new Size(157, 27);
            adminLabel.TabIndex = 0;
            adminLabel.Text = "ADMIN MENU";
            // 
            // projectsButton
            // 
            projectsButton.BackColor = Color.Indigo;
            projectsButton.FlatStyle = FlatStyle.Popup;
            projectsButton.Font = new Font("Arial", 9F, FontStyle.Bold);
            projectsButton.ForeColor = Color.MediumSlateBlue;
            projectsButton.Location = new Point(280, 254);
            projectsButton.Name = "projectsButton";
            projectsButton.Size = new Size(180, 85);
            projectsButton.TabIndex = 1;
            projectsButton.Text = "PROJECTS";
            projectsButton.UseVisualStyleBackColor = false;
            projectsButton.Click += projectsButton_Click;
            // 
            // employeeButton
            // 
            employeeButton.BackColor = Color.Indigo;
            employeeButton.FlatStyle = FlatStyle.Popup;
            employeeButton.Font = new Font("Arial", 9F, FontStyle.Bold);
            employeeButton.ForeColor = Color.MediumSlateBlue;
            employeeButton.Location = new Point(551, 254);
            employeeButton.Name = "employeeButton";
            employeeButton.Size = new Size(180, 85);
            employeeButton.TabIndex = 3;
            employeeButton.Text = "EMPLOYEES";
            employeeButton.UseVisualStyleBackColor = false;
            employeeButton.Click += employeeButton_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.Transparent;
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = Color.White;
            button1.Location = new Point(0, 364);
            button1.Name = "button1";
            button1.Size = new Size(201, 29);
            button1.TabIndex = 5;
            button1.Text = "Go Back";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaptionText;
            panel1.BackgroundImage = Properties.Resources._418889;
            panel1.Controls.Add(label4);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(button1);
            panel1.Location = new Point(7, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(201, 426);
            panel1.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Location = new Point(116, 396);
            label4.Name = "label4";
            label4.Size = new Size(80, 20);
            label4.TabIndex = 5;
            label4.Text = "Version 1.0";
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(43, 23, 69);
            button3.BackgroundImageLayout = ImageLayout.None;
            button3.FlatStyle = FlatStyle.Flat;
            button3.ForeColor = Color.MediumSlateBlue;
            button3.Location = new Point(0, 177);
            button3.Name = "button3";
            button3.Size = new Size(201, 46);
            button3.TabIndex = 4;
            button3.Text = "Admin Menu";
            button3.UseVisualStyleBackColor = false;
            // 
            // panel2
            // 
            panel2.BackgroundImage = Properties.Resources._418889;
            panel2.Controls.Add(label1);
            panel2.Controls.Add(pictureBox1);
            panel2.Location = new Point(7, 7);
            panel2.Name = "panel2";
            panel2.Size = new Size(788, 98);
            panel2.TabIndex = 8;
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
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.ForeColor = SystemColors.ActiveBorder;
            label2.Location = new Point(404, 189);
            label2.Name = "label2";
            label2.Size = new Size(200, 20);
            label2.TabIndex = 9;
            label2.Text = "Select an Option to Continue";
            // 
            // AdminMenu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources._316569;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(employeeButton);
            Controls.Add(projectsButton);
            Controls.Add(adminLabel);
            FormBorderStyle = FormBorderStyle.None;
            Name = "AdminMenu";
            Text = "AdminMenu";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label adminLabel;
        private Button projectsButton;
        private Button employeeButton;
        private Button button1;
        private Panel panel1;
        private Label label4;
        private Button button3;
        private Panel panel2;
        private Label label1;
        private PictureBox pictureBox1;
        private Label label2;
    }
}