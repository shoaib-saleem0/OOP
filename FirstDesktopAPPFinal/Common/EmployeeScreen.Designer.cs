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
            SuspendLayout();
            // 
            // emplouyeeCombobox
            // 
            emplouyeeCombobox.FormattingEnabled = true;
            emplouyeeCombobox.Location = new Point(272, 167);
            emplouyeeCombobox.Name = "emplouyeeCombobox";
            emplouyeeCombobox.Size = new Size(226, 28);
            emplouyeeCombobox.TabIndex = 0;
            // 
            // button1
            // 
            button1.Location = new Point(335, 243);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 1;
            button1.Text = "Login";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // EmployeeScreen
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(emplouyeeCombobox);
            Name = "EmployeeScreen";
            Text = "EmployeeScreen";
            ResumeLayout(false);
        }

        #endregion

        private ComboBox emplouyeeCombobox;
        private Button button1;
    }
}