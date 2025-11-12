using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Globalization;

namespace PendulumAnalyzer
{
    // Класс для управления отображением данных маятника
    public class PendulumViewManager
    {
        // Приватные поля - элементы управления и данные
        private DataGridView dataGridView;  
        private PictureBox graphBox;        
        private PictureBox animationBox;   
        private Panel displayPanel;     
        private Timer animationTimer;    
        private double currentTime;       
        private bool showTable;           
        private Pendulum pendulum;     
        private string currentTheme;      
        private string currentFont;     
        private Button btnStartAnimation; 

        // Публичные свойства для доступа к элементам управления
        public DataGridView DataGridView => dataGridView;
        public PictureBox GraphBox => graphBox;
        public PictureBox AnimationBox => animationBox;
        public Panel DisplayPanel => displayPanel;

        // Конструктор класса
        public PendulumViewManager(Form form, Pendulum pendulum, Button btnStartAnimation,
                                 string currentTheme, string currentFont)
        {
            // Инициализация полей
            this.pendulum = pendulum;
            this.btnStartAnimation = btnStartAnimation;
            this.currentTheme = currentTheme;
            this.currentFont = currentFont;
            showTable = true;  

            InitializeComponents(form); 
        }

        // Инициализация компонентов интерфейса
        private void InitializeComponents(Form form)
        {
            // Создание основной панели
            displayPanel = new Panel
            {
                Size = new Size(780, 620),
                Location = new Point(390, 50),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = currentTheme == "Светлая" ? Color.White : Color.FromArgb(50, 50, 50)
            };

            // Настройка таблицы данных
            dataGridView = new DataGridView
            {
                Size = new Size(760, 600),
                Location = new Point(10, 10),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Visible = true,
                BackgroundColor = currentTheme == "Светлая" ? Color.White : Color.FromArgb(50, 50, 50),
                GridColor = currentTheme == "Светлая" ? Color.FromArgb(200, 200, 200) : Color.FromArgb(80, 80, 80),
                BorderStyle = BorderStyle.None,
                Font = new Font(currentFont, 9),
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = currentTheme == "Светлая" ? Color.White : Color.FromArgb(50, 50, 50),
                    ForeColor = currentTheme == "Светлая" ? Color.Black : Color.White
                },
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(0, 120, 215),
                    ForeColor = Color.White,
                    Font = new Font(currentFont, 9, FontStyle.Bold)
                }
            };

            // Добавление колонок в таблицу
            dataGridView.Columns.Add("Time", "Время (с)");
            dataGridView.Columns.Add("Angle", "Угол (рад)");
            dataGridView.Columns.Add("PotentialEnergy", "Потенц. энергия (Дж)");
            dataGridView.Columns.Add("KineticEnergy", "Кинет. энергия (Дж)");
            dataGridView.Columns.Add("TotalEnergy", "Общая энергия (Дж)");

            displayPanel.Controls.Add(dataGridView);  // Добавление таблицы на панель

            // Настройка области для графика
            graphBox = new PictureBox
            {
                Size = new Size(760, 600),
                Location = new Point(10, 10),
                BorderStyle = BorderStyle.None,
                Visible = false,  // Сначала скрыта
                BackColor = currentTheme == "Светлая" ? Color.White : Color.FromArgb(50, 50, 50)
            };
            graphBox.Paint += GraphBox_Paint;  // Подключение обработчика рисования
            displayPanel.Controls.Add(graphBox);

            // Настройка области для анимации
            animationBox = new PictureBox
            {
                Size = new Size(760, 600),
                Location = new Point(10, 10),
                BorderStyle = BorderStyle.None,
                Visible = false,  // Сначала скрыта
                BackColor = currentTheme == "Светлая" ? Color.White : Color.FromArgb(50, 50, 50)
            };
            animationBox.Paint += AnimationBox_Paint;  // Подключение обработчика анимации
            displayPanel.Controls.Add(animationBox);

            // Настройка таймера для анимации
            animationTimer = new Timer
            {
                Interval = 30  
            };
            animationTimer.Tick += (s, e) =>
            {
                currentTime += 0.03;  // Увеличение времени
                animationBox.Invalidate();  // Перерисовка анимации

                // Если анимация скрыта - остановка таймера
                if (!animationBox.Visible)
                {
                    animationTimer.Stop();
                    btnStartAnimation.Text = "Запустить анимацию";
                }
            };
        }

        // Метод для переключения между таблицей и графиком
        public void UpdateView(bool showTable)
        {
            this.showTable = showTable;
            dataGridView.Visible = showTable;
            graphBox.Visible = !showTable && !animationBox.Visible;
            animationBox.Visible = false;
        }

        // Метод для показа анимации
        public void ShowAnimation()
        {
            dataGridView.Visible = false;
            graphBox.Visible = false;
            animationBox.Visible = true;
        }

        // Метод для запуска/остановки анимации
        public void StartStopAnimation(InputValidator inputValidator, Pendulum pendulum,
                                     TextBox txtLength, TextBox txtMass, TextBox txtAngle,
                                     TextBox txtGravity, TextBox txtDamping)
        {
            // Проверка введенных данных
            if (!inputValidator.ValidateInputs(null)) return;

            // Обновление параметров маятника из текстовых полей
            pendulum.Length = double.Parse(txtLength.Text, CultureInfo.InvariantCulture);
            pendulum.Mass = double.Parse(txtMass.Text, CultureInfo.InvariantCulture);
            pendulum.InitialAngle = double.Parse(txtAngle.Text, CultureInfo.InvariantCulture);
            pendulum.Gravity = double.Parse(txtGravity.Text, CultureInfo.InvariantCulture);
            pendulum.DampingCoefficient = double.Parse(txtDamping.Text, CultureInfo.InvariantCulture);

            // Управление анимацией
            if (btnStartAnimation.Text == "Запустить анимацию")
            {
                currentTime = 0; 
                animationTimer.Start(); 
                btnStartAnimation.Text = "Остановить анимацию";
                ShowAnimation(); 
            }
            else
            {
                animationTimer.Stop(); 
                btnStartAnimation.Text = "Запустить анимацию";
                UpdateView(showTable); 
            }
        }

        // Метод для обновления данных в таблице
        public void UpdateTable(Pendulum pendulum, double timeStep, double duration)
        {
            dataGridView.Rows.Clear();  // Очистка таблицы

            // Получение данных от маятника
            var data = pendulum.GetOscillationData(timeStep, duration);

            // Заполнение таблицы
            foreach (var point in data)
            {
                dataGridView.Rows.Add(
                    point[0].ToString("F2"),  
                    point[1].ToString("F2"),  
                    point[2].ToString("F2"),  
                    point[3].ToString("F2"),  
                    point[4].ToString("F2")  
                );
            }
        }

        // Метод для обновления графика
        public void UpdateGraph(Pendulum pendulum, double timeStep, double duration)
        {
            // Сохранение данных для графика
            graphBox.Tag = pendulum.GetOscillationData(timeStep, duration);
            graphBox.Invalidate();  // Принудительная перерисовка
        }

        // Метод для рисования графика
        private void GraphBox_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias; 
            g.Clear(currentTheme == "Светлая" ? Color.White : Color.FromArgb(50, 50, 50));  

            if (graphBox.Tag is List<double[]> data && data.Count > 0)
            {
                // Поиск минимальных и максимальных значений
                double maxTime = double.MinValue;
                double minTime = double.MaxValue;
                double maxAngle = double.MinValue;
                double minAngle = double.MaxValue;

                foreach (var point in data)
                {
                    if (point[0] > maxTime) maxTime = point[0];
                    if (point[0] < minTime) minTime = point[0];
                    if (point[1] > maxAngle) maxAngle = point[1];
                    if (point[1] < minAngle) minAngle = point[1];
                }

                // Добавление отступов
                double timeRange = maxTime - minTime;
                double angleRange = maxAngle - minAngle;
                maxTime += timeRange * 0.1;
                minTime -= timeRange * 0.1;
                maxAngle += angleRange * 0.1;
                minAngle -= angleRange * 0.1;

                // Расчет масштаба
                float width = graphBox.Width - 80;
                float height = graphBox.Height - 80;
                float xScale = width / (float)(maxTime - minTime);
                float yScale = height / (float)(maxAngle - minAngle);

                // Рисование осей
                float xAxisY = height + 30 - (0 - (float)minAngle) * yScale;
                float yAxisX = 40 - (float)minTime * xScale;

                g.DrawLine(currentTheme == "Светлая" ? Pens.Black : Pens.White, 40, xAxisY, width + 40, xAxisY);  // Ось X
                g.DrawLine(currentTheme == "Светлая" ? Pens.Black : Pens.White, yAxisX, 30, yAxisX, height + 30);  // Ось Y

                // Подписи осей
                using (Font labelFont = new Font(currentFont, 10, FontStyle.Bold))
                {
                    g.DrawString("Время (с)", labelFont, currentTheme == "Светлая" ? Brushes.Black : Brushes.White, width + 10, xAxisY + 5);
                    g.DrawString("Угол (рад)", labelFont, currentTheme == "Светлая" ? Brushes.Black : Brushes.White, yAxisX - 30, 10);
                }

                // Создание точек для графика
                PointF[] points = new PointF[data.Count];
                for (int i = 0; i < data.Count; i++)
                {
                    points[i] = new PointF(
                        40 + (float)((data[i][0] - minTime) * xScale),
                        height + 30 - (float)((data[i][1] - minAngle) * yScale)
                    );
                }

                // Рисование графика
                using (Pen graphPen = new Pen(Color.FromArgb(0, 120, 215), 2))
                {
                    g.DrawLines(graphPen, points);
                }
            }
        }

        // Метод для рисования анимации маятника
        private void AnimationBox_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;  
            g.Clear(currentTheme == "Светлая" ? Color.White : Color.FromArgb(50, 50, 50));  

            // Расчет параметров колебаний
            double omega0 = Math.Sqrt(pendulum.Gravity / pendulum.Length);  // Собственная частота
            double gamma = pendulum.DampingCoefficient;  // Коэффициент затухания
            double omega = Math.Sqrt(Math.Max(0, omega0 * omega0 - gamma * gamma));  // Частота с затуханием
            double angle = pendulum.InitialAngle * Math.Exp(-gamma * currentTime) * Math.Cos(omega * currentTime);  // Текущий угол

            // Координаты маятника
            float scale = 300;  // Масштаб (длина нити в пикселях)
            PointF pivot = new PointF(animationBox.Width / 2, 80);  // Точка крепления
            PointF bob = new PointF(
                pivot.X + (float)(scale * Math.Sin(angle)),  // X координата шарика
                pivot.Y + (float)(scale * Math.Cos(angle))   // Y координата шарика
            );

            // Рисование нити маятника
            using (Pen linePen = new Pen(currentTheme == "Светлая" ? Color.FromArgb(50, 50, 50) : Color.FromArgb(200, 200, 200), 2))
            {
                g.DrawLine(linePen, pivot, bob);
            }

            // Рисование шарика
            using (Brush bobBrush = new SolidBrush(Color.FromArgb(0, 120, 215)))
            {
                g.FillEllipse(bobBrush, bob.X - 15, bob.Y - 15, 30, 30);
            }

            // Рисование точки крепления
            using (Brush pivotBrush = new SolidBrush(currentTheme == "Светлая" ? Color.Black : Color.White))
            {
                g.FillEllipse(pivotBrush, pivot.X - 5, pivot.Y - 5, 10, 10);
            }
        }
    }
}