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
    public partial class Game : Form
    {
        int gravity = 1;
        int verticalSpeed = 0;
        int jumpStrength = 14;
        int playerSpeed = 8;

        bool moveLeft = false;
        bool moveRight = false;
        bool isJumping = false;
        bool onGround = false;
        bool facingRight = true;

        Image imageRight;
        Image imageLeft;
        public Game()
        {
            InitializeComponent();

            imageRight = (Image)Player1.Image.Clone();
            imageRight = (Image)Player2.Image.Clone();

            imageLeft = (Image)imageRight.Clone();
            imageLeft.RotateFlip(RotateFlipType.RotateNoneFlipX);

            Player1.Image = imageRight;
            Player2.Image = imageRight;

            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;
            this.KeyUp += Form1_KeyUp;

            gameTimer.Interval = 20;
            gameTimer.Tick += GameTimer_Tick;
            gameTimer.Start();
        }
    }
}
