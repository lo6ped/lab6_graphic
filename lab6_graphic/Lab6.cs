using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.IO;

namespace Lab6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            this.Text = "LAB6_Maksimenko";
            this.ClientSize = new Size(900, 600);
            this.DoubleBuffered = true;
            this.BackColor = Color.Black;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int W = this.ClientSize.Width;
            int H = this.ClientSize.Height;

            Rectangle waterRect = new Rectangle(0, 0, W, H);
            using (LinearGradientBrush waterBrush = new LinearGradientBrush(
                waterRect,
                Color.FromArgb(120, 200, 255),
                Color.FromArgb(0, 20, 70),
                LinearGradientMode.Vertical))
            {
                g.FillRectangle(waterBrush, waterRect);
            }

            using (SolidBrush sandBrush = new SolidBrush(Color.FromArgb(255, 194, 178, 128)))
            {
                g.FillRectangle(sandBrush, 0, H - 40, W, 40);
                g.FillEllipse(sandBrush, -50, H - 70, 300, 80);
                g.FillEllipse(sandBrush, 200, H - 60, 400, 70);
                g.FillEllipse(sandBrush, 550, H - 70, 400, 80);
            }

            int glowCenterX = W / 2;
            int glowCenterY = H - 120; 

            for (int i = 4; i >= 1; i--)
            {
                int alpha = 15 * i;
                int radius = 25 * i;
                using (SolidBrush glowBrush = new SolidBrush(Color.FromArgb(alpha, 180, 255, 120)))
                {
                    g.FillEllipse(glowBrush, glowCenterX - radius, glowCenterY - radius / 2, radius * 2, radius);
                }
            }


            using (SolidBrush reefDark = new SolidBrush(Color.FromArgb(50, 60, 70)))
            using (SolidBrush reefLight = new SolidBrush(Color.FromArgb(70, 80, 90)))
            {
                g.FillEllipse(reefDark, W / 2 - 200, H - 60, 180, 50);
                g.FillEllipse(reefLight, W / 2 - 180, H - 75, 140, 40);
                g.FillEllipse(reefDark, W / 2 - 160, H - 85, 100, 30);

                g.FillEllipse(reefDark, W / 2 + 170, H - 70, 220, 60);
                g.FillEllipse(reefLight, W / 2 + 190, H - 85, 180, 50);
                g.FillEllipse(reefDark, W / 2 + 220, H - 100, 120, 40);
            }

            using (Pen coralPen = new Pen(Color.FromArgb(255, 120, 140), 6))
            {
                g.DrawLine(coralPen, W / 2 - 330, H - 30, W / 2 - 330, H - 150);
                g.DrawLine(coralPen, W / 2 - 330, H - 90, W / 2 - 360, H - 140);
                g.DrawLine(coralPen, W / 2 - 330, H - 110, W / 2 - 300, H - 160);
                g.DrawLine(coralPen, W / 2 - 330, H - 130, W / 2 - 355, H - 180);
            }
            using (SolidBrush coralBrush = new SolidBrush(Color.FromArgb(255, 150, 170)))
            {
                g.FillEllipse(coralBrush, W / 2 - 342, H - 160, 24, 24);
                g.FillEllipse(coralBrush, W / 2 - 372, H - 150, 20, 20);
                g.FillEllipse(coralBrush, W / 2 - 310, H - 170, 20, 20);
                g.FillEllipse(coralBrush, W / 2 - 365, H - 190, 18, 18);
            }

            using (Pen coralPenRight = new Pen(Color.FromArgb(200, 100, 255), 5))
            {
                g.DrawLine(coralPenRight, W / 2 + 330, H - 30, W / 2 + 330, H - 140);
                g.DrawLine(coralPenRight, W / 2 + 330, H - 80, W / 2 + 300, H - 120);
                g.DrawLine(coralPenRight, W / 2 + 330, H - 100, W / 2 + 360, H - 150);
                g.DrawLine(coralPenRight, W / 2 + 330, H - 120, W / 2 + 310, H - 160);
            }
            using (SolidBrush coralBrushRight = new SolidBrush(Color.FromArgb(220, 130, 255)))
            {
                g.FillEllipse(coralBrushRight, W / 2 + 318, H - 150, 22, 22);
                g.FillEllipse(coralBrushRight, W / 2 + 290, H - 130, 18, 18);
                g.FillEllipse(coralBrushRight, W / 2 + 350, H - 160, 20, 20);
                g.FillEllipse(coralBrushRight, W / 2 + 300, H - 170, 16, 16);
            }

            int boatW = 300;
            int boatH = 110;
            int boatX = W / 2 - boatW / 2;
            int boatY = H / 2 - boatH / 2;

            using (SolidBrush hullBrush = new SolidBrush(Color.FromArgb(190, 200, 210)))
            using (Pen hullPen = new Pen(Color.FromArgb(60, 70, 80), 3))
            {
                g.FillEllipse(hullBrush, boatX, boatY, boatW, boatH);
                g.DrawEllipse(hullPen, boatX, boatY, boatW, boatH);
            }

            using (Pen shaftPen = new Pen(Color.FromArgb(100, 110, 120), 4))
            {
                g.DrawLine(shaftPen, boatX, boatY + boatH / 2, boatX - 15, boatY + boatH / 2);
            }

            int propCenterX = boatX - 25; 
            int propCenterY = boatY + boatH / 2;
            int propRadius = 20; 

            using (SolidBrush propBgBrush = new SolidBrush(Color.FromArgb(150, 160, 170)))
            using (Pen propRingPen = new Pen(Color.FromArgb(60, 70, 80), 2))
            {
                g.FillEllipse(propBgBrush, propCenterX - propRadius, propCenterY - propRadius, propRadius * 2, propRadius * 2);
                g.DrawEllipse(propRingPen, propCenterX - propRadius, propCenterY - propRadius, propRadius * 2, propRadius * 2);
            }

            using (Pen bladePen = new Pen(Color.FromArgb(60, 70, 80), 2))
            {
                g.DrawLine(bladePen, propCenterX, propCenterY - propRadius + 2, propCenterX, propCenterY + propRadius - 2);
                g.DrawLine(bladePen, propCenterX - propRadius + 2, propCenterY, propCenterX + propRadius - 2, propCenterY);
                g.DrawLine(bladePen, propCenterX - 10, propCenterY - 10, propCenterX + 10, propCenterY + 10);
                g.DrawLine(bladePen, propCenterX - 10, propCenterY + 10, propCenterX + 10, propCenterY - 10);
            }

            using (SolidBrush hubBrush = new SolidBrush(Color.FromArgb(100, 110, 120)))
            {
                g.FillEllipse(hubBrush, propCenterX - 3, propCenterY - 3, 6, 6);
            }

            using (Pen stripePen = new Pen(Color.FromArgb(120, 130, 140), 4))
            {
                g.DrawArc(stripePen, boatX + 10, boatY + 20, boatW - 20, boatH - 40, 10, 160);
            }
            using (SolidBrush windowBrush = new SolidBrush(Color.FromArgb(150, 220, 255)))
            using (Pen windowPen = new Pen(Color.FromArgb(40, 80, 120), 2))
            {
                g.FillEllipse(windowBrush, boatX + 70, boatY + 30, 40, 40);
                g.DrawEllipse(windowPen, boatX + 70, boatY + 30, 40, 40);
                g.FillEllipse(windowBrush, boatX + 140, boatY + 30, 40, 40);
                g.DrawEllipse(windowPen, boatX + 140, boatY + 30, 40, 40);
            }
            Point[] glass = {
                new Point(boatX + boatW - 70, boatY + 15),
                new Point(boatX + boatW - 20, boatY + 35),
                new Point(boatX + boatW - 25, boatY + 70),
                new Point(boatX + boatW - 70, boatY + 70)
            };
            using (SolidBrush glassBrush = new SolidBrush(Color.FromArgb(180, 230, 255, 255)))
            using (Pen glassPen = new Pen(Color.FromArgb(40, 80, 120), 2))
            {
                g.FillPolygon(glassBrush, glass);
                g.DrawPolygon(glassPen, glass);
            }
            using (SolidBrush hatchBrush = new SolidBrush(Color.FromArgb(150, 160, 170)))
            using (Pen hatchPen = new Pen(Color.FromArgb(60, 70, 80), 2))
            {
                g.FillRectangle(hatchBrush, boatX + 120, boatY - 18, 60, 22);
                g.DrawRectangle(hatchPen, boatX + 120, boatY - 18, 60, 22);
            }
            using (Pen handlePen = new Pen(Color.FromArgb(60, 70, 80), 2))
            {
                g.DrawLine(handlePen, boatX + 150, boatY - 18, boatX + 150, boatY - 28);
            }

            using (Pen movePen = new Pen(Color.FromArgb(160, 255, 255, 255), 3))
            {
                movePen.StartCap = LineCap.Round;
                movePen.EndCap = LineCap.Round;

                g.DrawLine(movePen, boatX + 60, boatY + boatH + 15, boatX + 60, boatY + boatH + 70);
                g.DrawLine(movePen, boatX + 140, boatY + boatH + 15, boatX + 140, boatY + boatH + 90);
                g.DrawLine(movePen, boatX + 220, boatY + boatH + 15, boatX + 220, boatY + boatH + 60);
            }

            using (Pen bubblePen = new Pen(Color.FromArgb(200, 220, 245, 255), 2))
            {
                g.DrawEllipse(bubblePen, boatX + 30, boatY + boatH + 30, 10, 10);
                g.DrawEllipse(bubblePen, boatX + 200, boatY + boatH + 40, 8, 8);
                g.DrawEllipse(bubblePen, boatX + 250, boatY + boatH + 20, 12, 12);
                g.DrawEllipse(bubblePen, boatX + 100, boatY + boatH + 100, 7, 7);
            }

            DrawFish(g, W / 2 - 250, H / 2 + 50, 1.0f, Color.FromArgb(255, 180, 60));

            DrawFish(g, W / 2 + 150, H / 2 + 100, 1.2f, Color.FromArgb(255, 100, 120));

            DrawFish(g, W / 2 + 250, H / 2 - 30, 0.8f, Color.FromArgb(120, 220, 180));

            string imagePath = @"C:\Users\Windows 11\source\repos\lab6_graphic\lab6_graphic\86ae0b2400c92d333751c8d9a9ae68e4.png";

            if (File.Exists(imagePath))
            {
                using (Image myImage = Image.FromFile(imagePath))
                {
                    g.DrawImage(myImage, W - 120, 10, 100, 100);
                }
            }
            else
            {
                using (SolidBrush errorBrush = new SolidBrush(Color.Red))
                using (Font errorFont = new Font("Arial", 10))
                {
                    g.DrawString("Нет картинки!", errorFont, errorBrush, W - 120, 10);
                }
            }
        }

        private void DrawFish(Graphics g, int x, int y, float scale, Color color)
        {
            int bodyW = (int)(50 * scale);
            int bodyH = (int)(24 * scale);

            using (SolidBrush bodyBrush = new SolidBrush(color))
            using (Pen outline = new Pen(Color.FromArgb(80, 80, 80), 1))
            {
                g.FillEllipse(bodyBrush, x, y, bodyW, bodyH);
                g.DrawEllipse(outline, x, y, bodyW, bodyH);
            }

            Point[] tail = {
                new Point(x, y + bodyH / 2),
                new Point(x - (int)(18 * scale), y - (int)(10 * scale)),
                new Point(x - (int)(18 * scale), y + bodyH + (int)(10 * scale))
            };
            using (SolidBrush tailBrush = new SolidBrush(color))
            {
                g.FillPolygon(tailBrush, tail);
            }

            int eyeSize = (int)(5 * scale);
            using (SolidBrush eyeBrush = new SolidBrush(Color.Black))
            {
                g.FillEllipse(eyeBrush, x + bodyW - (int)(12 * scale), y + bodyH / 3, eyeSize, eyeSize);
            }
        }
    }
}