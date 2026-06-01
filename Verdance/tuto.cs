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
    public partial class tuto : Form
    {
        int tutorialStep = 0;
        List<PictureBox> tutorialImages;
        public tuto()
        {
            InitializeComponent();

            tutorialImages = new List<PictureBox> { pictureBox1, pictureBox2, pictureBox3 };


            foreach (var pic in tutorialImages)
                pic.Visible = false;

            if (tutorialImages.Count > 0)
                tutorialImages[0].Visible = true;
        }

        private void tuto_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (tutorialStep < tutorialImages.Count)
            {
                tutorialImages[tutorialStep].Visible = false;
            }

            tutorialStep++;

            if (tutorialStep < tutorialImages.Count)
            {
                tutorialImages[tutorialStep].Visible = true;
            }

            else
            {
                Hide();
                Level1 form1 = new Level1();
                form1.Closed += (s, args) => this.Close();
                form1.Show();
            }
        }
    }
}
