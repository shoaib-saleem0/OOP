namespace FirstDesktopAPPFinal.Common
{
    partial class EmployeeScreen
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
            emplouyeeCombobox = new ComboBox();
            button1 = new Button();
            panel1 = new Panel();
            label2 = new Label();
            label1 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // emplouyeeCombobox
            // 
            emplouyeeCombobox.BackColor = Color.MediumSlateBlue;
            emplouyeeCombobox.FlatStyle = FlatStyle.Flat;
            emplouyeeCombobox.FormattingEnabled = true;
            emplouyeeCombobox.Location = new Point(33, 178);
            emplouyeeCombobox.Name = "emplouyeeCombobox";
            emplouyeeCombobox.Size = new Size(226, 28);
            emplouyeeCombobox.TabIndex = 0;
            // 
            // button1
            // 
            button1.BackColor = Color.Indigo;
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = Color.MediumSlateBlue;
            button1.Location = new Point(98, 258);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 1;
            button1.Text = "Login";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // panel1
            // 
            panel1.BackgroundImage = Properties.Resources._316569;
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(emplouyeeCombobox);
            panel1.Location = new Point(240, 58);
            panel1.Name = "panel1";
            panel1.Size = new Size(289, 352);
            panel1.TabIndex = 2;
            panel1.Paint += panel1_Paint;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 9F);
            label2.ForeColor = Color.LightSlateGray;
            label2.Location = new Point(82, 78);
            label2.Name = "label2";
            label2.Size = new Size(128, 40);
            label2.TabIndex = 3;
            label2.Text = "Choose Employee\r\nto login";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Arial Rounded MT Bold", 13.2000008F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.MediumSlateBlue;
            label1.Location = new Point(38, 48);
            label1.Name = "label1";
            label1.Size = new Size(217, 27);
            label1.TabIndex = 2;
            label1.Text = "EMPLOYEE LOGIN";
            // 
            // EmployeeScreen
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources._418889;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "EmployeeScreen";
            Text = "EmployeeScreen";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ComboBox emplouyeeCombobox;
        private Button button1;
        private Panel panel1;
        private Label label2;
        private Label label1;
    }
}