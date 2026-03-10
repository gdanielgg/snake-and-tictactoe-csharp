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
    public partial class XandO : Form
    {
        public XandO()
        {
            InitializeComponent();
        }
        public int GameStart = 0;
        private void StartButton_Click(object sender, EventArgs e)
        {
            GameStart = 1;
            restartGame();
        }

        private void restartGame()
        {
        k = 0;
        topleft = 0;
        bottomleft = 0;
        topright = 0;
        bottomright = 0;
        bottommid = 0;
        topmid = 0;
        midright = 0;
        midleft = 0;
        midmid = 0;
        label1.Text = " ";
            TopLeft.BackgroundImage = Properties.Resources.none;
            TopMid.BackgroundImage = Properties.Resources.none;
            TopRight.BackgroundImage = Properties.Resources.none;
            MidLeft.BackgroundImage = Properties.Resources.none;
            MidMid.BackgroundImage = Properties.Resources.none;
            MidRight.BackgroundImage = Properties.Resources.none;
            BottomLeft.BackgroundImage = Properties.Resources.none;
            BottomMid.BackgroundImage = Properties.Resources.none;
            BottomRight.BackgroundImage = Properties.Resources.none;
        }

        private void checkWin()
        {
            if((topleft==topmid) && (topmid==topright) && (topmid==1 || topmid==2))
            {
                if (topmid == 1)
                {
                    label1.Text = "X won";
                }
                else if (topmid == 2)
                {
                    label1.Text = "O won";
                }
                GameStart = 0;
            }
            else if ((topleft == midleft) && (midleft == bottomleft) && (topleft == 1 || topleft == 2))
            {
                if (topleft == 1)
                {
                    label1.Text = "X won";
                }
                else if (topleft == 2)
                {
                    label1.Text = "O won";
                }
                GameStart = 0;
            }
            else if ((topleft == midmid) && (midmid == bottomright) && (topleft == 1 || topleft == 2))
            {
                if (topleft == 1)
                {
                    label1.Text = "X won";
                }
                else if (topleft == 2)
                {
                    label1.Text = "O won";
                }
                GameStart = 0;
            }
            else if ((topmid == midmid) && (midmid == bottommid) && (midmid == 1 || midmid == 2))
            {
                if (midmid == 1)
                {
                    label1.Text = "X won";
                }
                else if (midmid == 2)
                {
                    label1.Text = "O won";
                }
                GameStart = 0;
            }
            else if ((topright == midright) && (midright == bottomright) && (topright == 1 || topright == 2))
            {
                if (topright == 1)
                {
                    label1.Text = "X won";
                }
                else if (topright == 2)
                {
                    label1.Text = "O won";
                }
                GameStart = 0;
            }
            else if ((midleft == midmid) && (midmid == midright) && (midmid == 1 || midmid == 2))
            {
                if (midmid == 1)
                {
                    label1.Text = "X won";
                }
                else if (midmid == 2)
                {
                    label1.Text = "O won";
                }
                GameStart = 0;
            }
            else if ((bottomleft == bottommid) && (bottommid == bottomright) && (bottommid == 1 || bottommid == 2))
            {
                if (bottommid == 1)
                {
                    label1.Text = "X won";
                }
                else if (bottommid == 2)
                {
                    label1.Text = "O won";
                }
                GameStart = 0;
            }
            else if ((bottomleft == midmid) && (midmid == topright) && (midmid == 1 || midmid == 2))
            {
                if (midmid == 1)
                {
                    label1.Text = "X won";
                }
                else if (midmid == 2)
                {
                    label1.Text = "O won";
                }
                GameStart = 0;
            }
            else if (k == 9)
            {
                label1.Text = "No one won";
                GameStart = 0;
            }
        }

        private void GameOver()
        {
            StartButton.Enabled=true;
        }
        public int k = 0;
        public int topleft = 0;
        public int bottomleft = 0;
        public int topright = 0;
        public int bottomright = 0;
        public int bottommid = 0;
        public int topmid = 0;
        public int midright = 0;
        public int midleft = 0;
        public int midmid = 0;
        private void TopLeft_MouseClick(object sender, MouseEventArgs e)
        {
            if (topleft == 0 && GameStart == 1)
            {
                if (k % 2 == 0)
                {
                    TopLeft.BackgroundImage = Properties.Resources.XXX;
                    topleft = 1;
                }
                else
                {
                    TopLeft.BackgroundImage = Properties.Resources.OOO;
                    topleft = 2;
                }
                k++;
                checkWin();
            }
        }

        private void TopMid_MouseClick(object sender, MouseEventArgs e)
        {
            if (topmid == 0 && GameStart == 1)
            {
                if (k % 2 == 0)
                {
                    TopMid.BackgroundImage = Properties.Resources.XXX;
                    topmid = 1;
                }
                else
                {
                    TopMid.BackgroundImage = Properties.Resources.OOO;
                    topmid = 2;
                }
                k++;
                checkWin();
            }
        }

        private void TopRight_MouseClick(object sender, MouseEventArgs e)
        {
            if (topright == 0 && GameStart == 1)
            {
                if (k % 2 == 0)
                {
                    TopRight.BackgroundImage = Properties.Resources.XXX;
                    topright = 1;
                }
                else
                {
                    TopRight.BackgroundImage = Properties.Resources.OOO;
                    topright = 2;
                }
                k++;
                checkWin();
            }
        }

        private void MidLeft_MouseClick(object sender, MouseEventArgs e)
        {
            if (midleft == 0 && GameStart == 1)
            {
                if (k % 2 == 0)
                {
                    MidLeft.BackgroundImage = Properties.Resources.XXX;
                    midleft = 1;
                }
                else
                {
                    MidLeft.BackgroundImage = Properties.Resources.OOO;
                    midleft = 2;
                }
                k++;
                checkWin();
            }
        }

        private void MidMid_MouseClick(object sender, MouseEventArgs e)
        {
            if (midmid == 0 && GameStart == 1)
            {
                if (k % 2 == 0)
                {
                    MidMid.BackgroundImage = Properties.Resources.XXX;
                    midmid = 1;
                }
                else
                {
                    MidMid.BackgroundImage = Properties.Resources.OOO;
                    midmid = 2;
                }
                k++;
                checkWin();
            }
        }

        private void MidRight_MouseClick(object sender, MouseEventArgs e)
        {
            if (midright == 0 && GameStart == 1)
            {
                if (k % 2 == 0)
                {
                    MidRight.BackgroundImage = Properties.Resources.XXX;
                    midright = 1;
                }
                else
                {
                    MidRight.BackgroundImage = Properties.Resources.OOO;
                    midright = 2;
                }
                k++;
                checkWin();
            }
        }

        private void BottomLeft_MouseClick(object sender, MouseEventArgs e)
        {
            if (bottomleft == 0 && GameStart == 1)
            {
                if (k % 2 == 0)
                {
                    BottomLeft.BackgroundImage = Properties.Resources.XXX;
                    bottomleft = 1;
                }
                else
                {
                    BottomLeft.BackgroundImage = Properties.Resources.OOO;
                    bottomleft = 2;
                }
                k++;
                checkWin();
            }
        }

        private void BottomMid_MouseClick(object sender, MouseEventArgs e)
        {
            if (bottommid == 0 && GameStart == 1)
            {
                if (k % 2 == 0)
                {
                    BottomMid.BackgroundImage = Properties.Resources.XXX;
                    bottommid = 1;
                }
                else
                {
                    BottomMid.BackgroundImage = Properties.Resources.OOO;
                    bottommid = 2;
                }
                k++;
                checkWin();
            }
        }

        private void BottomRight_MouseClick(object sender, MouseEventArgs e)
        {
            if (bottomright == 0 && GameStart == 1)
            {
                if (k % 2 == 0)
                {
                    BottomRight.BackgroundImage = Properties.Resources.XXX;
                    bottomright = 1;
                }
                else
                {
                    BottomRight.BackgroundImage = Properties.Resources.OOO;
                    bottomright = 2;
                }
                k++;
                checkWin();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
