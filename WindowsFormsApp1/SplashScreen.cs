using System;
using System.Drawing;
using System.Windows.Forms;

namespace PendulumAnalyzer
{
    public partial class SplashScreen : Form
    {
        private Timer animationTimer;
        private double time = 0; // Переменная времени для анимации

        public SplashScreen()
        {
            InitializeSplashScreen();
        }

        private void InitializeSplashScreen()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.Size = new Size(800, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(44, 62, 80);

            Label titleLabel = new Label
            {
                Text = "Разработка приложения анализа колебаний математического маятника",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(236, 240, 241),
                AutoSize = true,
                Location = new Point(50, 20)
            };
            this.Controls.Add(titleLabel);

            Label versionLabel = new Label
            {
                Text = "Version 1.0.0",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(236, 240, 241),
                AutoSize = true,
                Location = new Point(710, 360)
            };
            this.Controls.Add(versionLabel);

            ProgressBar loadingBar = new ProgressBar
            {
                Size = new Size(400, 20),
                Location = new Point(200, 330),
                Maximum = 100,
                Value = 0
            };
            this.Controls.Add(loadingBar);

            PictureBox pendulumBox = new PictureBox
            {
                Size = new Size(200, 200),
                Location = new Point(300, 80),
                BackColor = Color.Transparent
            };
            pendulumBox.Paint += PendulumBox_Paint;
            this.Controls.Add(pendulumBox);

            Timer progressTimer = new Timer
            {
                Interval = 30
            };
            int progress = 0;
            progressTimer.Tick += (s, e) =>
            {
                progress += 1;
                loadingBar.Value = Math.Min(progress, 100);
                if (progress >= 100)
                {
                    progressTimer.Stop();
                    animationTimer.Stop();
                    this.Hide();
                    MainForm mainForm = new MainForm();
                    mainForm.FormClosed += (s2, e2) => Application.Exit();
                    mainForm.Show();
                }
            };
            progressTimer.Start();

            animationTimer = new Timer
            {
                Interval = 30
            };
            animationTimer.Tick += (s, e) =>
            {
                time += 0.1; // Увеличиваем время для плавной анимации
                pendulumBox.Invalidate();
            };
            animationTimer.Start();
        }

        private void PendulumBox_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Амплитуда (максимальный угол) и частота колебаний
            double amplitude = Math.PI / 6; // 30 градусов
            double frequency = 1.0; // Частота колебаний (можно настроить)
            double angle = amplitude * Math.Sin(frequency * time);

            Point pivot = new Point(100, 10);
            Point bob = new Point(
                (int)(100 + 90 * Math.Sin(angle)),
                (int)(10 + 90 * Math.Cos(angle))
            );
            g.DrawLine(new Pen(Color.FromArgb(236, 240, 241), 2), pivot, bob);

            g.FillEllipse(Brushes.CornflowerBlue, bob.X - 10, bob.Y - 10, 20, 20);
        }
    }
}