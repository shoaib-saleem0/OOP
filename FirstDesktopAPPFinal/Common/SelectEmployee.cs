using OOP_Project.EMPLOYEE;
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
    public partial class SelectEmployee : Form
    {
        string EmployeeName;
        string Title;
        EMPLOYEE_LOGIC _employeelogic = new EMPLOYEE_LOGIC();
        public SelectEmployee(string employeename)
        {
            EmployeeName = employeename;
            InitializeComponent();
            Employeeloaddaata();
            ProgressLoadData();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }


        private void SelectEmployee_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {



        }

        private void Employeeloaddaata()
        {
            List<Projects_Model> list = _employeelogic.EmployeesProjects(EmployeeName);
            EmployeesProjects.DataSource = null;
            EmployeesProjects.DataSource = list;
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            List<Projects_Model> list = _employeelogic.pendingprojects(EmployeeName);
            EmployeesProjects.DataSource = null;
            EmployeesProjects.DataSource = list;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            List<Projects_Model> list = _employeelogic.completedprojects(EmployeeName);
            EmployeesProjects.DataSource = null;
            EmployeesProjects.DataSource = list;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string task = employeesearchtextbox.Text;
            List<Projects_Model> list = _employeelogic.searchtask(EmployeeName, task);
            EmployeesProjects.DataSource = null;
            EmployeesProjects.DataSource = list;

        }

        private void button5_Click(object sender, EventArgs e)
        {
            Employeeloaddaata();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            panel3.Visible = true;
            panel3.BringToFront();
            EmployeesProjects.BringToFront();
        }

        private void button8_Click(object sender, EventArgs e)
        {




            _employeelogic.markascomplete(Title, EmployeeName);
        }
        private void ProgressLoadData()
        {
            List<Projects_Model> list = _employeelogic.EmployeesProjects(EmployeeName);
            ProgeressGridView.DataSource = null;
            ProgeressGridView.DataSource = list;
        }

        private void ProgeressGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string title = ProgeressGridView.Rows[e.RowIndex].Cells["Title"].Value.ToString();
                Title = title;
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            _employeelogic.markasPending(Title, EmployeeName);
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
