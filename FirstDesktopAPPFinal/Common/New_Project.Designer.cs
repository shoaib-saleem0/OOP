namespace FirstDesktopAPPFinal.Common
{
    partial class New_Project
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(New_Project));
            createButton = new Button();
            titleTextbox = new TextBox();
            taskTextbox = new TextBox();
            employeeTextbox = new TextBox();
            deadlineTextbox = new TextBox();
            titleLabel = new Label();
            taskLabel = new Label();
            label3 = new Label();
            priority = new Label();
            statusLabel = new Label();
            employeeLabel = new Label();
            priorityCombobox = new ComboBox();
            statusCombobox = new ComboBox();
            noteLabel = new Label();
            noteTextbox = new TextBox();
            panel1 = new Panel();
            label2 = new Label();
            label1 = new Label();
            button2 = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // createButton
            // 
            createButton.BackColor = Color.Indigo;
            resources.ApplyResources(createButton, "createButton");
            createButton.ForeColor = Color.MediumSlateBlue;
            createButton.Name = "createButton";
            createButton.UseVisualStyleBackColor = false;
            createButton.Click += createButton_Click;
            // 
            // titleTextbox
            // 
            titleTextbox.BackColor = Color.MediumSlateBlue;
            titleTextbox.BorderStyle = BorderStyle.None;
            resources.ApplyResources(titleTextbox, "titleTextbox");
            titleTextbox.Name = "titleTextbox";
            // 
            // taskTextbox
            // 
            taskTextbox.BackColor = Color.MediumSlateBlue;
            taskTextbox.BorderStyle = BorderStyle.None;
            resources.ApplyResources(taskTextbox, "taskTextbox");
            taskTextbox.Name = "taskTextbox";
            // 
            // employeeTextbox
            // 
            employeeTextbox.BackColor = Color.MediumSlateBlue;
            employeeTextbox.BorderStyle = BorderStyle.None;
            resources.ApplyResources(employeeTextbox, "employeeTextbox");
            employeeTextbox.Name = "employeeTextbox";
            // 
            // deadlineTextbox
            // 
            deadlineTextbox.BackColor = Color.MediumSlateBlue;
            deadlineTextbox.BorderStyle = BorderStyle.None;
            resources.ApplyResources(deadlineTextbox, "deadlineTextbox");
            deadlineTextbox.Name = "deadlineTextbox";
            // 
            // titleLabel
            // 
            resources.ApplyResources(titleLabel, "titleLabel");
            titleLabel.BackColor = Color.Transparent;
            titleLabel.ForeColor = Color.Indigo;
            titleLabel.Name = "titleLabel";
            // 
            // taskLabel
            // 
            resources.ApplyResources(taskLabel, "taskLabel");
            taskLabel.BackColor = Color.Transparent;
            taskLabel.ForeColor = Color.Indigo;
            taskLabel.Name = "taskLabel";
            // 
            // label3
            // 
            resources.ApplyResources(label3, "label3");
            label3.BackColor = Color.Transparent;
            label3.ForeColor = Color.Indigo;
            label3.Name = "label3";
            // 
            // priority
            // 
            resources.ApplyResources(priority, "priority");
            priority.BackColor = Color.Transparent;
            priority.ForeColor = Color.Indigo;
            priority.Name = "priority";
            // 
            // statusLabel
            // 
            resources.ApplyResources(statusLabel, "statusLabel");
            statusLabel.BackColor = Color.Transparent;
            statusLabel.ForeColor = Color.Indigo;
            statusLabel.Name = "statusLabel";
            // 
            // employeeLabel
            // 
            resources.ApplyResources(employeeLabel, "employeeLabel");
            employeeLabel.BackColor = Color.Transparent;
            employeeLabel.ForeColor = Color.Indigo;
            employeeLabel.Name = "employeeLabel";
            // 
            // priorityCombobox
            // 
            priorityCombobox.BackColor = Color.MediumSlateBlue;
            resources.ApplyResources(priorityCombobox, "priorityCombobox");
            priorityCombobox.FormattingEnabled = true;
            priorityCombobox.Items.AddRange(new object[] { resources.GetString("priorityCombobox.Items"), resources.GetString("priorityCombobox.Items1"), resources.GetString("priorityCombobox.Items2") });
            priorityCombobox.Name = "priorityCombobox";
            priorityCombobox.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // statusCombobox
            // 
            statusCombobox.BackColor = Color.MediumSlateBlue;
            resources.ApplyResources(statusCombobox, "statusCombobox");
            statusCombobox.FormattingEnabled = true;
            statusCombobox.Items.AddRange(new object[] { resources.GetString("statusCombobox.Items"), resources.GetString("statusCombobox.Items1"), resources.GetString("statusCombobox.Items2") });
            statusCombobox.Name = "statusCombobox";
            statusCombobox.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // noteLabel
            // 
            resources.ApplyResources(noteLabel, "noteLabel");
            noteLabel.BackColor = Color.Transparent;
            noteLabel.ForeColor = Color.Indigo;
            noteLabel.Name = "noteLabel";
            // 
            // noteTextbox
            // 
            noteTextbox.BackColor = Color.MediumSlateBlue;
            noteTextbox.BorderStyle = BorderStyle.None;
            resources.ApplyResources(noteTextbox, "noteTextbox");
            noteTextbox.Name = "noteTextbox";
            // 
            // panel1
            // 
            panel1.BackgroundImage = Properties.Resources._316569;
            panel1.Controls.Add(button2);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(deadlineTextbox);
            panel1.Controls.Add(noteTextbox);
            panel1.Controls.Add(createButton);
            panel1.Controls.Add(noteLabel);
            panel1.Controls.Add(titleTextbox);
            panel1.Controls.Add(statusCombobox);
            panel1.Controls.Add(taskTextbox);
            panel1.Controls.Add(priorityCombobox);
            panel1.Controls.Add(employeeTextbox);
            panel1.Controls.Add(employeeLabel);
            panel1.Controls.Add(titleLabel);
            panel1.Controls.Add(statusLabel);
            panel1.Controls.Add(taskLabel);
            panel1.Controls.Add(priority);
            panel1.Controls.Add(label3);
            resources.ApplyResources(panel1, "panel1");
            panel1.Name = "panel1";
            // 
            // label2
            // 
            resources.ApplyResources(label2, "label2");
            label2.BackColor = Color.Transparent;
            label2.ForeColor = Color.BlueViolet;
            label2.Name = "label2";
            // 
            // label1
            // 
            resources.ApplyResources(label1, "label1");
            label1.BackColor = Color.Transparent;
            label1.ForeColor = Color.Indigo;
            label1.Name = "label1";
            // 
            // button2
            // 
            button2.BackColor = Color.Transparent;
            resources.ApplyResources(button2, "button2");
            button2.ForeColor = Color.MediumSlateBlue;
            button2.Name = "button2";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // New_Project
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources._418889;
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "New_Project";
            Load += New_Project_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button createButton;
        private TextBox titleTextbox;
        private TextBox taskTextbox;
        private TextBox employeeTextbox;
        private TextBox textBox5;
        private TextBox deadlineTextbox;
        private Label titleLabel;
        private Label taskLabel;
        private Label label3;
        private Label priority;
        private Label statusLabel;
        private Label employeeLabel;
        private ComboBox priorityCombobox;
        private ComboBox statusCombobox;
        private Label noteLabel;
        private TextBox noteTextbox;
        private Panel panel1;
        private Label label1;
        private Label label2;
        private Button button2;
    }
}