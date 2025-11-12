using System;
using System.Windows.Forms;

namespace PendulumAnalyzer
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Показываем заставку
            SplashScreen splash = new SplashScreen();
            splash.Show();
            Application.DoEvents(); // Обрабатываем события, чтобы заставка отобразилась

            // Запускаем главную форму после заставки
            // Логика перехода уже встроена в SplashScreen.cs
            Application.Run();
        }
    }
}