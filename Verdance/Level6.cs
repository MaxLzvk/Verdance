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
    public partial class Level6 : Form
    {
        //champs pour le joueur 1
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

        //champs pour le joueur 2
        bool moveLeft2 = false;
        bool moveRight2 = false;
        bool isJumping2 = false;
        bool onGround2 = false;
        int verticalSpeed2 = 0;
        int jumpStrength2 = 14;

        bool facingRight2 = true;
        Image imageRight2;
        Image imageLeft2;

        // Practice mode fields
        bool practiceMode = false;
        Control draggedPlayer = null;
        Point dragOffset;


        public Level6()
        {
            InitializeComponent();

            // sauvgarder image originel (on assume qu'il est a droite)
            imageRight = (Image)Player1.Image.Clone();

            // on change la position de l'image du joueur quand il est a gauche
            imageLeft = (Image)imageRight.Clone();
            imageLeft.RotateFlip(RotateFlipType.RotateNoneFlipX);

            Player1.Image = imageRight;

            // Setup images de Player2
            imageRight2 = (Image)Player2.Image.Clone();
            imageLeft2 = (Image)imageRight2.Clone();
            imageLeft2.RotateFlip(RotateFlipType.RotateNoneFlipX);
            Player2.Image = imageRight2;

            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;
            this.KeyUp += Form1_KeyUp;

            // Add mouse event handlers for practice mode
            this.MouseDown += Level6_MouseDown;
            this.MouseMove += Level6_MouseMove;
            this.MouseUp += Level6_MouseUp;
            Player1.MouseDown += Level6_MouseDown;
            Player1.MouseMove += Level6_MouseMove;
            Player1.MouseUp += Level6_MouseUp;
            Player2.MouseDown += Level6_MouseDown;
            Player2.MouseMove += Level6_MouseMove;
            Player2.MouseUp += Level6_MouseUp;

            gameTimer.Interval = 20;
            gameTimer.Tick += GameTimer_Tick;
            gameTimer.Start();
        }


        private void GameTimer_Tick(object sender, EventArgs e)
        {
            // Skip physics when in practice mode
            if (practiceMode)
            {
                return;
            }

            // movement horizontal avec collision
            if (moveLeft)
            {
                Player1.Left -= playerSpeed;
                if (IsCollidingWithPanel(Player1))
                {
                    // Move back pixel by pixel to find exact edge
                    Player1.Left += playerSpeed;
                    while (!IsCollidingWithPanel(Player1) && playerSpeed > 0)
                    {
                        Player1.Left -= 1;
                        if (IsCollidingWithPanel(Player1))
                        {
                            Player1.Left += 1;
                            break;
                        }
                    }
                }
            }

            if (moveRight)
            {
                Player1.Left += playerSpeed;
                if (IsCollidingWithPanel(Player1))
                {
                    // Move back pixel by pixel to find exact edge
                    Player1.Left -= playerSpeed;
                    while (!IsCollidingWithPanel(Player1) && playerSpeed > 0)
                    {
                        Player1.Left += 1;
                        if (IsCollidingWithPanel(Player1))
                        {
                            Player1.Left -= 1;
                            break;
                        }
                    }
                }
            }

            // Gravityyyyyy
            verticalSpeed += gravity;
            Player1.Top += verticalSpeed;

            onGround = false; // reset chaque frame

            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Panel && ctrl.Tag?.ToString() != "noCollision")
                {
                    Panel platform = (Panel)ctrl;

                    if (Player1.Bounds.IntersectsWith(platform.Bounds))
                    {
                        if (platform.BackColor == Color.Red)
                        {
                            Player1.Location = new Point(12, 365); // Reset Player1 si il touche red
                            verticalSpeed2 = 0;
                            return;
                        }
                        if (platform.BackColor == Color.LightGreen)
                        {
                            jumpStrength = 20;
                        }
                        else
                        {
                            jumpStrength = 14;
                        }
                        // quand on tombe sur le sol
                        if (Player1.Bottom >= platform.Top && Player1.Top < platform.Top)
                        {
                            Player1.Top = platform.Top - Player1.Height;
                            verticalSpeed = 0;
                            onGround = true;
                            break;
                        }
                        // la tete si il touche le bas du platform
                        else if (Player1.Top <= platform.Bottom && Player1.Bottom > platform.Bottom)
                        {
                            Player1.Top = platform.Bottom;
                            verticalSpeed = 0;
                        }
                    }
                }
            }

            // sauter
            if (isJumping && onGround)
            {
                verticalSpeed = -jumpStrength;
                isJumping = false;
            }

            // --- JOUEUR 2 ---
            if (moveLeft2)
            {
                Player2.Left -= playerSpeed;
                if (IsCollidingWithPanel(Player2))
                {
                    // Move back pixel by pixel to find exact edge
                    Player2.Left += playerSpeed;
                    while (!IsCollidingWithPanel(Player2) && playerSpeed > 0)
                    {
                        Player2.Left -= 1;
                        if (IsCollidingWithPanel(Player2))
                        {
                            Player2.Left += 1;
                            break;
                        }
                    }
                }
            }

            if (moveRight2)
            {
                Player2.Left += playerSpeed;
                if (IsCollidingWithPanel(Player2))
                {
                    // Move back pixel by pixel to find exact edge
                    Player2.Left -= playerSpeed;
                    while (!IsCollidingWithPanel(Player2) && playerSpeed > 0)
                    {
                        Player2.Left += 1;
                        if (IsCollidingWithPanel(Player2))
                        {
                            Player2.Left -= 1;
                            break;
                        }
                    }
                }
            }

            verticalSpeed2 += gravity;
            Player2.Top += verticalSpeed2;

            onGround2 = false;

            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Panel && ctrl.Tag?.ToString() != "noCollision")
                {
                    Panel platform = (Panel)ctrl;

                    if (Player2.Bounds.IntersectsWith(platform.Bounds))
                    {
                        if (platform.BackColor == Color.Red)
                        {
                            Player2.Location = new Point(922, 365); // Reset Player2 si il touche red
                            verticalSpeed2 = 0;
                            return;
                        }
                        if (platform.BackColor == Color.LightGreen) 
                        {
                            jumpStrength2 = 20;
                        }
                        else
                        {
                            jumpStrength2 = 14;
                        }
                        if (platform.BackColor == Color.Yellow)
                        {
                            
                            
                            

                        }
                        
                        if (Player2.Bottom >= platform.Top && Player2.Top < platform.Top)
                        {
                            Player2.Top = platform.Top - Player2.Height;
                            verticalSpeed2 = 0;
                            onGround2 = true;
                            break;
                        }
                        else if (Player2.Top <= platform.Bottom && Player2.Bottom > platform.Bottom)
                        {
                            Player2.Top = platform.Bottom;
                            verticalSpeed2 = 0;
                        }
                    }
                }
            }

            if (isJumping2 && onGround2)
            {
                verticalSpeed2 = -jumpStrength2;
                isJumping2 = false;
            }

            ExitDoor();
        }

        private bool IsCollidingWithPanel(Control player)
        {
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Panel && ctrl.Tag?.ToString() != "noCollision")
                {
                    if (player.Bounds.IntersectsWith(ctrl.Bounds))
                        return true;
                }
            }
            return false;
        }




        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            // Joueur 1 qui joue avec "W, A et D"
            if (e.KeyCode == Keys.A)
            {
                moveLeft = true;
                if (facingRight) { Player1.Image = imageLeft; facingRight = false; }
            }
            if (e.KeyCode == Keys.D)
            {
                moveRight = true;
                if (!facingRight) { Player1.Image = imageRight; facingRight = true; }
            }
            if (e.KeyCode == Keys.W && onGround)
            {
                isJumping = true;
            }

            // Joueur 2 qui joue avec les fleches
            if (e.KeyCode == Keys.Left)
            {
                moveLeft2 = true;
                if (facingRight2) { Player2.Image = imageLeft2; facingRight2 = false; }
            }
            if (e.KeyCode == Keys.Right)
            {
                moveRight2 = true;
                if (!facingRight2) { Player2.Image = imageRight2; facingRight2 = true; }
            }
            if (e.KeyCode == Keys.Up && onGround2)
            {
                isJumping2 = true;
            }
            if (e.KeyCode == Keys.R)
            {
                Player1.Location = new Point(12, 365);
                Player2.Location = new Point(922, 365);
            }

            // Toggle practice mode with P key
            if (e.KeyCode == Keys.P)
            {
                practiceMode = !practiceMode;
                if (practiceMode)
                {
                    this.Text = "Level 6 - PRACTICE MODE (Press P to exit)";
                    gameTimer.Stop();
                }
                else
                {
                    this.Text = "Level 6";
                    gameTimer.Start();
                    draggedPlayer = null;
                }
            }
        }


        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.A) moveLeft = false;
            if (e.KeyCode == Keys.D) moveRight = false;

            if (e.KeyCode == Keys.Left) moveLeft2 = false;
            if (e.KeyCode == Keys.Right) moveRight2 = false;

        }

        private void ExitDoor()
        {
            if (Exit != null &&
                Player1.Bounds.IntersectsWith(Exit.Bounds) &&
                Player2.Bounds.IntersectsWith(Exit.Bounds))
            {
                Exit.Location = new Point(10000, 10000);
                Hide();
                Level7 form7 = new Level7();
                form7.Closed += (s, args) => this.Close();
                form7.Show();
            }
        }

        private void Level6_MouseDown(object sender, MouseEventArgs e)
        {
            if (!practiceMode) return;

            // If clicked directly on a player PictureBox
            if (sender == Player1)
            {
                draggedPlayer = Player1;
                dragOffset = e.Location;
            }
            else if (sender == Player2)
            {
                draggedPlayer = Player2;
                dragOffset = e.Location;
            }
            // If clicked on the form, check if over a player
            else if (Player1.Bounds.Contains(e.Location))
            {
                draggedPlayer = Player1;
                dragOffset = new Point(e.X - Player1.Left, e.Y - Player1.Top);
            }
            else if (Player2.Bounds.Contains(e.Location))
            {
                draggedPlayer = Player2;
                dragOffset = new Point(e.X - Player2.Left, e.Y - Player2.Top);
            }
        }

        private void Level6_MouseMove(object sender, MouseEventArgs e)
        {
            if (!practiceMode || draggedPlayer == null) return;

            // Convert mouse position to form coordinates if from PictureBox
            Point mousePos = (sender is PictureBox pb) ? pb.PointToScreen(e.Location) : this.PointToScreen(e.Location);
            mousePos = this.PointToClient(mousePos);

            // Move the dragged player
            draggedPlayer.Left = mousePos.X - dragOffset.X;
            draggedPlayer.Top = mousePos.Y - dragOffset.Y;
        }

        private void Level6_MouseUp(object sender, MouseEventArgs e)
        {
            if (!practiceMode) return;
            draggedPlayer = null;
        }
    }
}