using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Verdance
{
    public partial class MainMenu : Form
    {
        public MainMenu()
        {
            InitializeComponent();
        }

        private void MainMenu_KeyPress(object sender, KeyPressEventArgs e)
        {
            tuto Tuto = new tuto();

            this.Hide();
            Tuto.ShowDialog();
        }
    }
}