
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Graphic_Drawing
{
    public partial class Form1 : Form
    {
        // Animation variables
        private System.Windows.Forms.Timer animationTimer;

        private int carX = 30;
        private int carSpeed = 5;

        // Drawing states
        private bool sceneDrawn = false;
        private bool carCreated = false;

        public Form1()
        {
            InitializeComponent();

            this.Text = "Graphics Drawing Project";
            this.ClientSize = new Size(900, 600);
            this.DoubleBuffered = true;

            // Initialize Timer
            animationTimer = new System.Windows.Forms.Timer();
            animationTimer.Interval = 30;
            animationTimer.Tick += AnimationTimer_Tick;

            // Connect buttons
            drawBtn.Click += drawBtn_Click;
            carBtn.Click += carBtn_Click;
            clearBtn.Click += clearBtn_Click;
        }

        // =====================================
        // BUTTON 1: DRAW SCENARIO
        // =====================================

        private void drawBtn_Click(object sender, EventArgs e)
        {
            animationTimer.Stop();

            sceneDrawn = true;
            carCreated = false;

            carX = 30;

            Invalidate();
        }

        // =====================================
        // BUTTON 2: CREATE AND MOVE CAR
        // =====================================

        private void carBtn_Click(object sender, EventArgs e)
        {
            if (!sceneDrawn)
            {
                MessageBox.Show(
                    "Please draw the scenario first!",
                    "Graphics Drawing",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }

            carCreated = true;
            carX = 30;

            animationTimer.Start();

            Invalidate();
        }

        // =====================================
        // BUTTON 3: CLEAR SCREEN
        // =====================================

        private void clearBtn_Click(object sender, EventArgs e)
        {
            animationTimer.Stop();

            sceneDrawn = false;
            carCreated = false;

            carX = 30;

            Invalidate();
        }

        // =====================================
        // TIMER: MOVE THE CAR
        // =====================================

        private void AnimationTimer_Tick(object sender, EventArgs e)
        {
            // Move the car in the current direction
            carX += carSpeed;

            // Reached the right edge
            if (carX + 110 >= this.ClientSize.Width)
            {
                carSpeed = -5;
            }

            // Reached the left edge
            if (carX <= 0)
            {
                carSpeed = 5;
            }

            Invalidate();
        }

        // =====================================
        // MAIN DRAWING METHOD
        // =====================================

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;

            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Clear previous drawing
            g.Clear(this.BackColor);

            // Draw landscape
            if (sceneDrawn)
            {
                DrawBackground(g);
                DrawSun(g);
                DrawTree(g);
                DrawHouse(g);
                DrawRoad(g);
            }

            // Draw car only when created
            if (carCreated)
            {
                DrawCar(g);
            }
        }

        // =====================================
        // 1. BACKGROUND
        // =====================================

        private void DrawBackground(Graphics g)
        {
            g.Clear(Color.LightSkyBlue);

            using (SolidBrush grass =
                new SolidBrush(Color.LightGreen))
            {
                g.FillRectangle(
                    grass,
                    0,
                    350,
                    this.ClientSize.Width,
                    250
                );
            }
        }

        // =====================================
        // 2. SUN
        // =====================================

        private void DrawSun(Graphics g)
        {
            using (SolidBrush sun =
                new SolidBrush(Color.Gold))
            {
                g.FillEllipse(sun, 730, 40, 100, 100);
            }

            using (Pen sunPen = new Pen(Color.Orange, 4))
            {
                g.DrawEllipse(sunPen, 730, 40, 100, 100);
            }
        }

        // =====================================
        // 3. TREE
        // =====================================

        private void DrawTree(Graphics g)
        {
            // Tree trunk
            using (SolidBrush trunk =
                new SolidBrush(Color.SaddleBrown))
            {
                g.FillRectangle(trunk, 130, 240, 45, 130);
            }

            // Tree leaves
            using (SolidBrush leaves =
                new SolidBrush(Color.ForestGreen))
            {
                g.FillEllipse(leaves, 85, 170, 140, 110);
                g.FillEllipse(leaves, 65, 215, 110, 100);
                g.FillEllipse(leaves, 150, 215, 100, 100);
            }
        }

        // =====================================
        // 4. HOUSE
        // =====================================

        private void DrawHouse(Graphics g)
        {
            // Main building
            using (SolidBrush wall =
                new SolidBrush(Color.Bisque))
            {
                g.FillRectangle(wall, 390, 210, 240, 160);
            }

            // Roof
            Point[] roofPoints =
            {
                new Point(360, 215),
                new Point(510, 100),
                new Point(660, 215)
            };

            using (SolidBrush roof =
                new SolidBrush(Color.Firebrick))
            {
                g.FillPolygon(roof, roofPoints);
            }

            // Door
            using (SolidBrush door =
                new SolidBrush(Color.SaddleBrown))
            {
                g.FillRectangle(door, 480, 275, 60, 95);
            }

            // Door handle
            using (SolidBrush handle =
                new SolidBrush(Color.Gold))
            {
                g.FillEllipse(handle, 525, 320, 8, 8);
            }

            // Windows
            using (SolidBrush window =
                new SolidBrush(Color.LightBlue))
            {
                g.FillRectangle(window, 415, 245, 45, 45);
                g.FillRectangle(window, 560, 245, 45, 45);
            }

            // Window frames
            using (Pen frame = new Pen(Color.White, 4))
            {
                g.DrawRectangle(frame, 415, 245, 45, 45);
                g.DrawRectangle(frame, 560, 245, 45, 45);

                g.DrawLine(frame, 437, 245, 437, 290);
                g.DrawLine(frame, 415, 267, 460, 267);

                g.DrawLine(frame, 582, 245, 582, 290);
                g.DrawLine(frame, 560, 267, 605, 267);
            }
        }

        // =====================================
        // 5. ROAD
        // =====================================

        private void DrawRoad(Graphics g)
        {
            using (SolidBrush road =
                new SolidBrush(Color.DimGray))
            {
                g.FillRectangle(
                    road,
                    0,
                    430,
                    this.ClientSize.Width,
                    120
                );
            }

            using (Pen lines = new Pen(Color.White, 5))
            {
                lines.DashPattern = new float[] { 15, 15 };

                g.DrawLine(
                    lines,
                    0,
                    490,
                    this.ClientSize.Width,
                    490
                );
            }
        }

        // =====================================
        // 6. MOVING CAR
        // =====================================

        private void DrawCar(Graphics g)
        {

            GraphicsState state = g.Save();

            if (carSpeed < 0)
            {
                g.TranslateTransform(carX + 110, 0);
                g.ScaleTransform(-1, 1);
                g.TranslateTransform(-carX, 0);
            }

            // Car body
            using (SolidBrush body =
                new SolidBrush(Color.Crimson))
            {
                g.FillRectangle(body, carX, 455, 110, 35);

                Point[] top =
                {
                    new Point(carX + 20, 455),
                    new Point(carX + 40, 430),
                    new Point(carX + 85, 430),
                    new Point(carX + 100, 455)
                };

                g.FillPolygon(body, top);
            }

            // Windows
            using (SolidBrush glass =
                new SolidBrush(Color.LightBlue))
            {
                Point[] window =
                {
                    new Point(carX + 43, 435),
                    new Point(carX + 80, 435),
                    new Point(carX + 92, 453),
                    new Point(carX + 30, 453)
                };

                g.FillPolygon(glass, window);
            }

            // Wheels
            using (SolidBrush wheels =
                new SolidBrush(Color.Black))
            {
                g.FillEllipse(wheels, carX + 15, 475, 28, 28);
                g.FillEllipse(wheels, carX + 75, 475, 28, 28);
            }

            // Wheel centers
            using (SolidBrush centers =
                new SolidBrush(Color.Silver))
            {
                g.FillEllipse(centers, carX + 23, 483, 12, 12);
                g.FillEllipse(centers, carX + 83, 483, 12, 12);
            }
        }

        // =====================================
        // FORM CLOSING
        // =====================================

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            animationTimer.Stop();
            animationTimer.Dispose();

            base.OnFormClosed(e);
        }
    }
}
