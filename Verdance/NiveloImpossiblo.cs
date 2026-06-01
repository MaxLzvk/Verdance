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
    public partial class NiveloImpossiblo : Form
    {
        // Champs pour le joueur 1d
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

        // Champs pour le joueur 2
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

        public NiveloImpossiblo()
        {
            InitializeComponent();

            // Sauvegarder image originelle
            imageRight = (Image)Player1.Image.Clone();
            imageLeft = (Image)imageRight.Clone();
            imageLeft.RotateFlip(RotateFlipType.RotateNoneFlipX);
            Player1.Image = imageRight;

            imageRight2 = (Image)Player2.Image.Clone();
            imageLeft2 = (Image)imageRight2.Clone();
            imageLeft2.RotateFlip(RotateFlipType.RotateNoneFlipX);
            Player2.Image = imageRight2;

            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;
            this.KeyUp += Form1_KeyUp;

            // Add mouse event handlers for practice mode
            this.MouseDown += NiveloImpossiblo_MouseDown;
            this.MouseMove += NiveloImpossiblo_MouseMove;
            this.MouseUp += NiveloImpossiblo_MouseUp;
            Player1.MouseDown += NiveloImpossiblo_MouseDown;
            Player1.MouseMove += NiveloImpossiblo_MouseMove;
            Player1.MouseUp += NiveloImpossiblo_MouseUp;
            Player2.MouseDown += NiveloImpossiblo_MouseDown;
            Player2.MouseMove += NiveloImpossiblo_MouseMove;
            Player2.MouseUp += NiveloImpossiblo_MouseUp;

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

            // Mouvement joueur 1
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

            verticalSpeed += gravity;
            Player1.Top += verticalSpeed;
            onGround = false;

            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Panel platform)
                {

                    if (platform.BackColor == Color.Olive || platform.Tag?.ToString() == "noCollision") //truc jaune geometry dash
                        continue;

                    if (Player1.Bounds.IntersectsWith(platform.Bounds))
                    {
                        if (platform.BackColor == Color.Red)
                        {
                            Player1.Location = new Point(12, 377);
                            verticalSpeed = 0;
                            return;
                        }

                        jumpStrength = (platform.BackColor == Color.LightGreen) ? 20 : 14;

                        if (Player1.Bottom >= platform.Top && Player1.Top < platform.Top)
                        {
                            Player1.Top = platform.Top - Player1.Height;
                            verticalSpeed = 0;
                            onGround = true;
                            break;
                        }
                        else if (Player1.Top <= platform.Bottom && Player1.Bottom > platform.Bottom)
                        {
                            Player1.Top = platform.Bottom;
                            verticalSpeed = 0;
                        }
                    }
                }
            }

            if (isJumping && onGround)
            {
                verticalSpeed = -jumpStrength;
                isJumping = false;
            }

            // Joueur 2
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
                if (ctrl is Panel platform)
                {
                    if (platform.BackColor == Color.Olive || platform.Tag?.ToString() == "noCollision")
                        continue;

                    if (Player2.Bounds.IntersectsWith(platform.Bounds))
                    {
                        if (platform.BackColor == Color.Red)
                        {
                            Player2.Location = new Point(12, 377);
                            verticalSpeed2 = 0;
                            return;
                        }

                        jumpStrength2 = (platform.BackColor == Color.LightGreen) ? 20 : 14;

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

        // Remplacement de la méthode IsCollidingWithPanel pour une détection de collision plus précise sur les côtés
        private bool IsCollidingWithPanel(Control player)
        {
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Panel platform)
                {
                    if (platform.BackColor == Color.Olive || platform.Tag?.ToString() == "noCollision")
                        continue;

                    // On ignore la collision si le joueur est déjà "posé" sur la plateforme (pour éviter le pixel d'air)
                    Rectangle playerRect = player.Bounds;
                    Rectangle platformRect = platform.Bounds;

                    // Collision latérale stricte (on ignore le cas où le joueur est juste au-dessus ou en-dessous)
                    bool verticalOverlap = playerRect.Bottom > platformRect.Top + 2 && playerRect.Top < platformRect.Bottom - 2;
                    bool leftCollision = playerRect.Right > platformRect.Left && playerRect.Left < platformRect.Left && verticalOverlap;
                    bool rightCollision = playerRect.Left < platformRect.Right && playerRect.Right > platformRect.Right && verticalOverlap;

                    if (leftCollision || rightCollision)
                        return true;
                }
            }
            return false;
        }

        // olive
        private bool IsInsideOlivePanel(Control player)
        {
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Panel panel && panel.BackColor == Color.Olive)
                {
                    if (player.Bounds.IntersectsWith(panel.Bounds))
                        return true;
                }
            }
            return false;
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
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

            // olivelskidjfk;l
            if (e.KeyCode == Keys.W)
            {
                if (onGround)
                    isJumping = true;
                else if (IsInsideOlivePanel(Player1)) // NEW!!!
                    verticalSpeed = -jumpStrength;
            }

            // Joueur 2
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

            if (e.KeyCode == Keys.Up)
            {
                if (onGround2)
                    isJumping2 = true;
                else if (IsInsideOlivePanel(Player2)) // nouveau truc jaune
                    verticalSpeed2 = -jumpStrength2;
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
                    this.Text = "Nivelo Impossiblo - PRACTICE MODE (Press P to exit)";
                    gameTimer.Stop();
                }
                else
                {
                    this.Text = "Nivelo Impossiblo";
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
                win Win = new win();
                Win.Closed += (s, args) => this.Close();
                Win.Show();
            }
        }

        private void NiveloImpossiblo_MouseDown(object sender, MouseEventArgs e)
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

        private void NiveloImpossiblo_MouseMove(object sender, MouseEventArgs e)
        {
            if (!practiceMode || draggedPlayer == null) return;

            // Convert mouse position to form coordinates if from PictureBox
            Point mousePos = (sender is PictureBox pb) ? pb.PointToScreen(e.Location) : this.PointToScreen(e.Location);
            mousePos = this.PointToClient(mousePos);

            // Move the dragged player
            draggedPlayer.Left = mousePos.X - dragOffset.X;
            draggedPlayer.Top = mousePos.Y - dragOffset.Y;
        }

        private void NiveloImpossiblo_MouseUp(object sender, MouseEventArgs e)
        {
            if (!practiceMode) return;
            draggedPlayer = null;
        }
    }
}
