namespace FirstDesktopAPPFinal.Common
{
    partial class ManagerProjects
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            ProjectsGrid = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            ProjectName = new DataGridViewTextBoxColumn();
            Deadline = new DataGridViewTextBoxColumn();
            Priority = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            deleteButton = new Button();
            sortButton = new Button();
            newprojectButton = new Button();
            refreshButton = new Button();
            panel1 = new Panel();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            updatetaskPanel = new Panel();
            UpdateTaskGrid = new DataGridView();
            title = new DataGridViewTextBoxColumn();
            task = new DataGridViewTextBoxColumn();
            deadline2 = new DataGridViewTextBoxColumn();
            priority2 = new DataGridViewTextBoxColumn();
            status2 = new DataGridViewTextBoxColumn();
            updateButton = new Button();
            taskLabel = new Label();
            updateTextBox = new TextBox();
            panel2 = new Panel();
            searchButton = new Button();
            searchTextbox = new TextBox();
            panel3 = new Panel();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)ProjectsGrid).BeginInit();
            panel1.SuspendLayout();
            updatetaskPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)UpdateTaskGrid).BeginInit();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // ProjectsGrid
            // 
            ProjectsGrid.AllowUserToAddRows = false;
            ProjectsGrid.BackgroundColor = Color.MediumSlateBlue;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.MediumSlateBlue;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            ProjectsGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            ProjectsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            ProjectsGrid.Columns.AddRange(new DataGridViewColumn[] { ID, ProjectName, Deadline, Priority, Status });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.MediumSlateBlue;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            ProjectsGrid.DefaultCellStyle = dataGridViewCellStyle2;
            ProjectsGrid.GridColor = Color.Indigo;
            ProjectsGrid.Location = new Point(0, 126);
            ProjectsGrid.MultiSelect = false;
            ProjectsGrid.Name = "ProjectsGrid";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.MediumSlateBlue;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            ProjectsGrid.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            ProjectsGrid.RowHeadersVisible = false;
            ProjectsGrid.RowHeadersWidth = 51;
            ProjectsGrid.Size = new Size(632, 204);
            ProjectsGrid.TabIndex = 0;
            ProjectsGrid.CellContentClick += dataGridView1_CellContentClick;
            // 
            // ID
            // 
            ID.HeaderText = "ID";
            ID.MinimumWidth = 6;
            ID.Name = "ID";
            ID.Width = 125;
            // 
            // ProjectName
            // 
            ProjectName.HeaderText = "Project Name";
            ProjectName.MinimumWidth = 6;
            ProjectName.Name = "ProjectName";
            ProjectName.Width = 125;
            // 
            // Deadline
            // 
            Deadline.HeaderText = "Deadline";
            Deadline.MinimumWidth = 6;
            Deadline.Name = "Deadline";
            Deadline.Width = 125;
            // 
            // Priority
            // 
            Priority.HeaderText = "Priority";
            Priority.MinimumWidth = 6;
            Priority.Name = "Priority";
            Priority.Width = 125;
            // 
            // Status
            // 
            Status.HeaderText = "Status";
            Status.MinimumWidth = 6;
            Status.Name = "Status";
            Status.Width = 125;
            // 
            // deleteButton
            // 
            deleteButton.BackColor = Color.Indigo;
            deleteButton.FlatStyle = FlatStyle.Popup;
            deleteButton.ForeColor = Color.MediumSlateBlue;
            deleteButton.Location = new Point(19, 80);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(94, 29);
            deleteButton.TabIndex = 1;
            deleteButton.Text = "Delete";
            deleteButton.UseVisualStyleBackColor = false;
            deleteButton.Click += deleteButton_Click;
            // 
            // sortButton
            // 
            sortButton.BackColor = Color.Indigo;
            sortButton.FlatStyle = FlatStyle.Popup;
            sortButton.ForeColor = Color.MediumSlateBlue;
            sortButton.Location = new Point(322, 80);
            sortButton.Name = "sortButton";
            sortButton.Size = new Size(151, 29);
            sortButton.TabIndex = 2;
            sortButton.Text = "Sort By Deadline";
            sortButton.UseVisualStyleBackColor = false;
            // 
            // newprojectButton
            // 
            newprojectButton.BackColor = Color.FromArgb(43, 23, 69);
            newprojectButton.FlatStyle = FlatStyle.Flat;
            newprojectButton.ForeColor = Color.MediumSlateBlue;
            newprojectButton.Location = new Point(9, 229);
            newprojectButton.Name = "newprojectButton";
            newprojectButton.Size = new Size(169, 47);
            newprojectButton.TabIndex = 3;
            newprojectButton.Text = "New Project";
            newprojectButton.UseVisualStyleBackColor = false;
            newprojectButton.Click += newprojectButton_Click;
            // 
            // refreshButton
            // 
            refreshButton.BackColor = Color.Indigo;
            refreshButton.FlatStyle = FlatStyle.Popup;
            refreshButton.ForeColor = Color.MediumSlateBlue;
            refreshButton.Location = new Point(172, 80);
            refreshButton.Name = "refreshButton";
            refreshButton.Size = new Size(94, 29);
            refreshButton.TabIndex = 5;
            refreshButton.Text = "Refresh";
            refreshButton.UseVisualStyleBackColor = false;
            refreshButton.Click += refreshButton_Click;
            // 
            // panel1
            // 
            panel1.BackgroundImage = Properties.Resources._418889;
            panel1.Controls.Add(button3);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(newprojectButton);
            panel1.Location = new Point(-8, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(179, 450);
            panel1.TabIndex = 6;
            // 
            // button3
            // 
            button3.BackColor = Color.Transparent;
            button3.FlatStyle = FlatStyle.Flat;
            button3.ForeColor = Color.MediumSlateBlue;
            button3.Location = new Point(9, 356);
            button3.Name = "button3";
            button3.Size = new Size(168, 29);
            button3.TabIndex = 10;
            button3.Text = "Go Back";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(43, 23, 69);
            button2.FlatStyle = FlatStyle.Flat;
            button2.ForeColor = Color.MediumSlateBlue;
            button2.Location = new Point(10, 164);
            button2.Name = "button2";
            button2.Size = new Size(167, 47);
            button2.TabIndex = 9;
            button2.Text = "Project Menu";
            button2.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.BackColor = Color.Indigo;
            button1.FlatStyle = FlatStyle.Popup;
            button1.ForeColor = Color.MediumSlateBlue;
            button1.Location = new Point(512, 80);
            button1.Name = "button1";
            button1.Size = new Size(102, 29);
            button1.TabIndex = 0;
            button1.Text = "Update Task";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // updatetaskPanel
            // 
            updatetaskPanel.BackColor = Color.Indigo;
            updatetaskPanel.BackgroundImage = Properties.Resources._316569;
            updatetaskPanel.Controls.Add(UpdateTaskGrid);
            updatetaskPanel.Controls.Add(updateButton);
            updatetaskPanel.Controls.Add(taskLabel);
            updatetaskPanel.Controls.Add(updateTextBox);
            updatetaskPanel.Location = new Point(169, 103);
            updatetaskPanel.Name = "updatetaskPanel";
            updatetaskPanel.Size = new Size(632, 344);
            updatetaskPanel.TabIndex = 7;
            updatetaskPanel.Visible = false;
            // 
            // UpdateTaskGrid
            // 
            UpdateTaskGrid.AllowUserToAddRows = false;
            UpdateTaskGrid.BackgroundColor = Color.MediumSlateBlue;
            UpdateTaskGrid.BorderStyle = BorderStyle.None;
            UpdateTaskGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.MediumSlateBlue;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            UpdateTaskGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            UpdateTaskGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            UpdateTaskGrid.Columns.AddRange(new DataGridViewColumn[] { title, task, deadline2, priority2, status2 });
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.MediumSlateBlue;
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle5.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.False;
            UpdateTaskGrid.DefaultCellStyle = dataGridViewCellStyle5;
            UpdateTaskGrid.GridColor = Color.Indigo;
            UpdateTaskGrid.Location = new Point(64, 23);
            UpdateTaskGrid.MultiSelect = false;
            UpdateTaskGrid.Name = "UpdateTaskGrid";
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.MediumSlateBlue;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.True;
            UpdateTaskGrid.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            UpdateTaskGrid.RowHeadersWidth = 51;
            dataGridViewCellStyle7.BackColor = Color.MediumSlateBlue;
            dataGridViewCellStyle7.ForeColor = Color.Black;
            dataGridViewCellStyle7.SelectionBackColor = Color.Blue;
            dataGridViewCellStyle7.SelectionForeColor = Color.Black;
            UpdateTaskGrid.RowsDefaultCellStyle = dataGridViewCellStyle7;
            UpdateTaskGrid.Size = new Size(526, 223);
            UpdateTaskGrid.TabIndex = 3;
            UpdateTaskGrid.CellContentClick += dataGridView1_CellContentClick_1;
            // 
            // title
            // 
            title.HeaderText = "Title";
            title.MinimumWidth = 6;
            title.Name = "title";
            title.Width = 125;
            // 
            // task
            // 
            task.HeaderText = "Task";
            task.MinimumWidth = 6;
            task.Name = "task";
            task.Width = 125;
            // 
            // deadline2
            // 
            deadline2.HeaderText = "Deadline";
            deadline2.MinimumWidth = 6;
            deadline2.Name = "deadline2";
            deadline2.Width = 125;
            // 
            // priority2
            // 
            priority2.HeaderText = "Priority";
            priority2.MinimumWidth = 6;
            priority2.Name = "priority2";
            priority2.Width = 125;
            // 
            // status2
            // 
            status2.HeaderText = "Status";
            status2.MinimumWidth = 6;
            status2.Name = "status2";
            status2.Width = 125;
            // 
            // updateButton
            // 
            updateButton.FlatStyle = FlatStyle.Flat;
            updateButton.ForeColor = Color.MediumSlateBlue;
            updateButton.Location = new Point(282, 296);
            updateButton.Name = "updateButton";
            updateButton.Size = new Size(94, 29);
            updateButton.TabIndex = 2;
            updateButton.Text = "Update";
            updateButton.UseVisualStyleBackColor = true;
            updateButton.Click += updateButton_Click;
            // 
            // taskLabel
            // 
            taskLabel.AutoSize = true;
            taskLabel.BackColor = Color.Transparent;
            taskLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            taskLabel.ForeColor = Color.Indigo;
            taskLabel.Location = new Point(77, 263);
            taskLabel.Name = "taskLabel";
            taskLabel.Size = new Size(95, 20);
            taskLabel.TabIndex = 1;
            taskLabel.Text = "Update Task";
            // 
            // updateTextBox
            // 
            updateTextBox.BackColor = Color.MediumSlateBlue;
            updateTextBox.BorderStyle = BorderStyle.None;
            updateTextBox.Location = new Point(176, 263);
            updateTextBox.Name = "updateTextBox";
            updateTextBox.Size = new Size(387, 20);
            updateTextBox.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.BackgroundImage = Properties.Resources._316569;
            panel2.Controls.Add(searchButton);
            panel2.Controls.Add(button1);
            panel2.Controls.Add(searchTextbox);
            panel2.Controls.Add(refreshButton);
            panel2.Controls.Add(sortButton);
            panel2.Controls.Add(ProjectsGrid);
            panel2.Controls.Add(deleteButton);
            panel2.Location = new Point(169, 103);
            panel2.Name = "panel2";
            panel2.Size = new Size(632, 347);
            panel2.TabIndex = 8;
            // 
            // searchButton
            // 
            searchButton.BackColor = Color.Indigo;
            searchButton.FlatStyle = FlatStyle.Popup;
            searchButton.ForeColor = Color.MediumSlateBlue;
            searchButton.Location = new Point(515, 33);
            searchButton.Name = "searchButton";
            searchButton.Size = new Size(94, 29);
            searchButton.TabIndex = 7;
            searchButton.Text = "Search";
            searchButton.UseVisualStyleBackColor = false;
            searchButton.Click += searchButton_Click;
            // 
            // searchTextbox
            // 
            searchTextbox.BackColor = Color.MediumSlateBlue;
            searchTextbox.BorderStyle = BorderStyle.FixedSingle;
            searchTextbox.Location = new Point(18, 33);
            searchTextbox.Name = "searchTextbox";
            searchTextbox.Size = new Size(481, 27);
            searchTextbox.TabIndex = 6;
            searchTextbox.TextChanged += textBox2_TextChanged;
            // 
            // panel3
            // 
            panel3.BackgroundImage = Properties.Resources._418889;
            panel3.Controls.Add(label1);
            panel3.Controls.Add(pictureBox1);
            panel3.Location = new Point(3, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(798, 103);
            panel3.TabIndex = 9;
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
            // ManagerProjects
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel2);
            Controls.Add(updatetaskPanel);
            Controls.Add(panel3);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "ManagerProjects";
            Text = "ManagerProjects";
            ((System.ComponentModel.ISupportInitialize)ProjectsGrid).EndInit();
            panel1.ResumeLayout(false);
            updatetaskPanel.ResumeLayout(false);
            updatetaskPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)UpdateTaskGrid).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView ProjectsGrid;
        private Button deleteButton;
        private Button sortButton;
        private Button newprojectButton;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn ProjectName;
        private DataGridViewTextBoxColumn Deadline;
        private DataGridViewTextBoxColumn Priority;
        private DataGridViewTextBoxColumn Status;
        private Button refreshButton;
        private Panel panel1;
        private Button button1;
        private Panel updatetaskPanel;
        private TextBox updateTextBox;
        private Button updateButton;
        private Label taskLabel;
        private Button button2;
        private Panel panel2;
        private DataGridView UpdateTaskGrid;
        private DataGridViewTextBoxColumn title;
        private DataGridViewTextBoxColumn task;
        private DataGridViewTextBoxColumn deadline2;
        private DataGridViewTextBoxColumn priority2;
        private DataGridViewTextBoxColumn status2;
        private Button searchButton;
        private TextBox searchTextbox;
        private Panel panel3;
        private Label label1;
        private PictureBox pictureBox1;
        private Button button3;
    }
}