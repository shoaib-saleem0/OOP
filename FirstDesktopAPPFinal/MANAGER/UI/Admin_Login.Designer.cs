namespace FirstDesktopAPPFinal
{
    partial class Admin_Login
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
            label1 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            usernameLabel = new Label();
            passwordLabel = new Label();
            loginButton = new Button();
            panel1 = new Panel();
            label2 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI Black", 17F, FontStyle.Bold);
            label1.ForeColor = Color.Indigo;
            label1.Location = new Point(96, 64);
            label1.Name = "label1";
            label1.Size = new Size(201, 40);
            label1.TabIndex = 0;
            label1.Text = "Admin Login";
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.MediumSlateBlue;
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Location = new Point(127, 157);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(195, 27);
            textBox1.TabIndex = 1;
            // 
            // textBox2
            // 
            textBox2.BackColor = Color.MediumSlateBlue;
            textBox2.BorderStyle = BorderStyle.FixedSingle;
            textBox2.Location = new Point(127, 219);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(195, 27);
            textBox2.TabIndex = 2;
            textBox2.UseSystemPasswordChar = true;
            // 
            // usernameLabel
            // 
            usernameLabel.AutoSize = true;
            usernameLabel.BackColor = Color.Transparent;
            usernameLabel.ForeColor = Color.Indigo;
            usernameLabel.Location = new Point(44, 160);
            usernameLabel.Name = "usernameLabel";
            usernameLabel.Size = new Size(75, 20);
            usernameLabel.TabIndex = 3;
            usernameLabel.Text = "Username";
            // 
            // passwordLabel
            // 
            passwordLabel.AutoSize = true;
            passwordLabel.BackColor = Color.Transparent;
            passwordLabel.ForeColor = Color.Indigo;
            passwordLabel.Location = new Point(48, 219);
            passwordLabel.Name = "passwordLabel";
            passwordLabel.Size = new Size(70, 20);
            passwordLabel.TabIndex = 4;
            passwordLabel.Text = "Password";
            // 
            // loginButton
            // 
            loginButton.BackColor = Color.Indigo;
            loginButton.FlatStyle = FlatStyle.Flat;
            loginButton.ForeColor = Color.MediumSlateBlue;
            loginButton.Location = new Point(151, 307);
            loginButton.Name = "loginButton";
            loginButton.Size = new Size(94, 29);
            loginButton.TabIndex = 5;
            loginButton.Text = "LOGIN";
            loginButton.UseVisualStyleBackColor = false;
            loginButton.Click += loginButton_Click;
            // 
            // panel1
            // 
            panel1.BackgroundImage = Properties.Resources._316569;
            panel1.Controls.Add(label2);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(loginButton);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(passwordLabel);
            panel1.Controls.Add(textBox2);
            panel1.Controls.Add(usernameLabel);
            panel1.Location = new Point(198, 25);
            panel1.Name = "panel1";
            panel1.Size = new Size(377, 379);
            panel1.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 7F);
            label2.ForeColor = Color.MediumSlateBlue;
            label2.Location = new Point(118, 108);
            label2.Name = "label2";
            label2.Size = new Size(151, 15);
            label2.TabIndex = 6;
            label2.Text = "(Enter Credentials to Login)";
            // 
            // Admin_Login
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources._418889;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Admin_Login";
            Text = "Admin_Login";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private TextBox textBox1;
        private TextBox textBox2;
        private Label usernameLabel;
        private Label passwordLabel;
        private Button loginButton;
        private Panel panel1;
        private Label label2;
    }
}