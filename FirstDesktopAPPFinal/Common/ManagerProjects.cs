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
    public partial class ManagerProjects : Form
    {
        Projects_Repository _projectsmodel = new Projects_Repository();
        MANAGER_LOGIC _managerlogic = new MANAGER_LOGIC();
        public ManagerProjects()
        {
            InitializeComponent();
            loadData();
            load();
        }

        public void loadData()
        {
            ProjectsGrid.Rows.Clear();
            List<Projects_Model> list = _projectsmodel.ReadAllData();
            foreach (Projects_Model model in list)
            {
                ProjectsGrid.Rows.Add(model.GetTitle(), model.GetDeadline().ToString(), model.GetPriority(), model.GetStatus());
            }
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            int index = select();
            _managerlogic.deleteproject(index);
            loadData();
        }
        public int select()
        {
            int index = ProjectsGrid.CurrentCell.RowIndex;
            return index;

        }

        private void backButton_Click(object sender, EventArgs e)
        {
            Form1 adminmenu = new Form1();

        }

        private void refreshButton_Click(object sender, EventArgs e)
        {
            loadData();
        }

        private void newprojectButton_Click(object sender, EventArgs e)
        {
            New_Project newproject = new New_Project();
            newproject.Dock = DockStyle.Fill;
            newproject.Show();

        }

        private void domainUpDown1_SelectedItemChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            updatetaskPanel.Visible = true;
            updatetaskPanel.BringToFront();
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            List<Projects_Model> list = _projectsmodel.ReadAllData();
            UpdateTaskGrid.DataSource = null;
            UpdateTaskGrid.DataSource = list;
        }
        private void load()
        {
            List<Projects_Model> list = _projectsmodel.ReadAllData();
            foreach (Projects_Model model in list)
            {
                UpdateTaskGrid.Rows.Add(model.GetTitle(), model.GetTask(), model.GetDeadline().ToString(), model.GetPriority(), model.GetStatus());
            }

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void searchButton_Click(object sender, EventArgs e)
        {
            search();
        }
        private void search()
        {

            string title = searchTextbox.Text;
            Projects_Model model = _managerlogic.searchtask(title);
            ProjectsGrid.Rows.Clear();
            ProjectsGrid.Rows.Add(model.GetTitle(), model.GetTask(), model.GetDeadline().ToString(), model.GetPriority(), model.GetStatus());

        }

        private void updateButton_Click(object sender, EventArgs e)
        {
            string task = updateTextBox.Text;
            int index = UpdateTaskGrid.CurrentCell.RowIndex;
            _managerlogic.updatetask(index, task);
            load();
            updatetaskPanel.Visible = false;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            AdminMenu mainpage = new AdminMenu();

            mainpage.TopLevel = false;
            mainpage.Dock = DockStyle.Fill;
            mainpage.FormBorderStyle = FormBorderStyle.None;
            this.Controls.Clear();
            this.Controls.Add(mainpage);

            mainpage.Show();
        }
    }
}
