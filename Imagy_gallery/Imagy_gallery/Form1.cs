using System;
using System.Windows.Forms;

namespace Imagy_gallery
{
    public partial class Form1 : Form
    {
        int i = 1;
        public Form1()
        {
            InitializeComponent();
        }
        public void changeImg(int num)
        {
            switch (num)
            {
                case 1: pictureBox1.Image = Properties.Resources.c1; break;
                case 2: pictureBox1.Image = Properties.Resources.c2; break;
                case 3: pictureBox1.Image = Properties.Resources.c3; break;
            }
        }

        private void buttonNext(object sender, EventArgs e)
        {
            i++;
            if (i > 4) i = 1;
            changeImg(i);
        }

        private void buttonBack(object sender, EventArgs e)
        {
            i--;
            if (i < 1) i =4;
            changeImg(i);
        }
    }
}
