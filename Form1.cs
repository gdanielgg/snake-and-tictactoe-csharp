using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TheGame
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void YES_MouseClick(object sender, MouseEventArgs e)
        {
            SnakeGame f1 = new SnakeGame();
            f1.ShowDialog();
            this.Close();
        }

        private void button2_MouseClick(object sender, MouseEventArgs e)
        {
            XandO f2 = new XandO();
            f2.ShowDialog();
            this.Close();
        }
    }
}
