using OOP_Project.MANAGER;
using OOP_Project.PROJECTS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FirstDesktopAPPFinal.Common
{
    public partial class New_Project : Form
    {
        MANAGER_LOGIC _managerlogic = new MANAGER_LOGIC();
        public New_Project()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void New_Project_Load(object sender, EventArgs e)
        {

        }

        private void createButton_Click(object sender, EventArgs e)
        {
            _managerlogic.saveproject(createProject());
            this.Close();
        }
        private Projects_Model createProject()
        {
            string title = titleTextbox.Text;
            string task = taskTextbox.Text;
            int deadline = int.Parse(deadlineTextbox.Text);
            string priority = priorityCombobox.Text;
            string status = statusCombobox.Text;
            string employee = employeeTextbox.Text;
            string note = noteTextbox.Text;
            Projects_Model model = new Projects_Model(title, task, deadline, priority, status, employee, note);
            return model;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }
}
