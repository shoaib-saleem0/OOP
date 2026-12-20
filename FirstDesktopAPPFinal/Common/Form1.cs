using FirstDesktopAPPFinal.Common;

namespace FirstDesktopAPPFinal
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void viewToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoadAdminMenu();
        }
        private void LoadAdminMenu()
        {
            Admin_Login _adminlogin = new Admin_Login();
            _adminlogin.Dock = DockStyle.Fill;
            _adminlogin.TopLevel = false;
            this.Controls.Clear();
            this.Controls.Add(_adminlogin);
            _adminlogin.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            EmployeeScreen select = new EmployeeScreen();
            select.Show();
        }
    }
}
