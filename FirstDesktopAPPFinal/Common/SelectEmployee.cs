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
        EMPLOYEE_LOGIC _employeelogic = new EMPLOYEE_LOGIC();
        public SelectEmployee(string employeename)
        {
            EmployeeName = employeename;
            InitializeComponent();
            Employeeloaddaata();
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
        }

        private void button8_Click(object sender, EventArgs e)
        {
            List<Projects_Model> list = _employeelogic.EmployeesProjects(EmployeeName);
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = 
            string title = dataGridView1.SelectedRows[0].Cells["Title"].Value.ToString();
        }
    }
}
