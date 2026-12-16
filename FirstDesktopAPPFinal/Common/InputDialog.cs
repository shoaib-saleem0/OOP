using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FirstDesktopAPPFinal.Common
{
    public partial class InputDialog : Form
    {

        public InputDialog()
        {
            InitializeComponent();
        }

        private void doneButton_Click(object sender, EventArgs e)
        {
            string text = comboBox1.Text;
            this.Hide();
        }
    }
}
