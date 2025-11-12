using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;

namespace PendulumAnalyzer
{
    public class Pendulum 
    {
        private double length;
        private double mass;
        private double initialAngle;
        private double gravity;
        private double dampingCoefficient;

        public double Length
        {
            get => length;
            set => length = value > 0 ? value : throw new ArgumentException("Длина должна быть положительной.");
        }

        public double Mass
        {
            get => mass;
            set => mass = value > 0 ? value : throw new ArgumentException("Масса должна быть положительной.");
        }

        public double InitialAngle
        {
            get => initialAngle;
            set => initialAngle = Math.Abs(value) <= Math.PI ? value : throw new ArgumentException("Угол должен быть в пределах [-π, π].");
        }

        public double Gravity
        {
            get => gravity;
            set => gravity = value > 0 ? value : throw new ArgumentException("Гравитация должна быть положительной.");
        }

        public double DampingCoefficient
        {
            get => dampingCoefficient;
            set => dampingCoefficient = value >= 0 ? value : throw new ArgumentException("Коэффициент затухания должен быть неотрицательным.");
        }

        public Pendulum()
        {
            Length = 1.0;
            Mass = 1.0;
            InitialAngle = Math.PI / 6;
            Gravity = 9.81;
            DampingCoefficient = 0.1; 
        }

        public double CalculatePeriod()
        {
            return 2 * Math.PI * Math.Sqrt(Length / Gravity);
        }

        public double CalculateEnergy()
        {
            double height = Length * (1 - Math.Cos(InitialAngle));
            return Mass * Gravity * height;
        }

        public void SaveToIni(string filePath)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(filePath, false))
                {
                    writer.WriteLine("[Pendulum]");
                    writer.WriteLine($"Length={Length:F6}");
                    writer.WriteLine($"Mass={Mass:F6}");
                    writer.WriteLine($"InitialAngle={InitialAngle:F6}");
                    writer.WriteLine($"Gravity={Gravity:F6}");
                    writer.WriteLine($"DampingCoefficient={DampingCoefficient:F6}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при сохранении Ini: {ex.Message}");
            }
        }

        public void LoadFromIni(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                    throw new FileNotFoundException("Файл Ini не найден.");

                string[] lines = File.ReadAllLines(filePath);
                foreach (string line in lines)
                {
                    if (line.StartsWith("Length=", StringComparison.OrdinalIgnoreCase))
                        Length = double.Parse(line.Substring("Length=".Length));
                    else if (line.StartsWith("Mass=", StringComparison.OrdinalIgnoreCase))
                        Mass = double.Parse(line.Substring("Mass=".Length));
                    else if (line.StartsWith("InitialAngle=", StringComparison.OrdinalIgnoreCase))
                        InitialAngle = double.Parse(line.Substring("InitialAngle=".Length));
                    else if (line.StartsWith("Gravity=", StringComparison.OrdinalIgnoreCase))
                        Gravity = double.Parse(line.Substring("Gravity=".Length));
                    else if (line.StartsWith("DampingCoefficient=", StringComparison.OrdinalIgnoreCase))
                        DampingCoefficient = double.Parse(line.Substring("DampingCoefficient=".Length));
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при загрузке Ini: {ex.Message}");
            }
        }

        public List<double[]> GetOscillationData(double timeStep, double duration)
        {
            List<double[]> data = new List<double[]>();
            double omega0 = Math.Sqrt(Gravity / Length); // Собственная частота без затухания
            double gamma = DampingCoefficient; // Коэффициент затухания
            double omega = Math.Sqrt(Math.Max(0, omega0 * omega0 - gamma * gamma)); // Частота с учётом затухания

            for (double t = 0; t <= duration; t += timeStep)
            {
                double angle = InitialAngle * Math.Exp(-gamma * t) * Math.Cos(omega * t);
                double angularVelocity = -InitialAngle * Math.Exp(-gamma * t) * (gamma * Math.Cos(omega * t) + omega * Math.Sin(omega * t));
                double kineticEnergy = 0.5 * Mass * Math.Pow(Length, 2) * Math.Pow(angularVelocity, 2);
                double potentialEnergy = Mass * Gravity * Length * (1 - Math.Cos(angle));
                double totalEnergy = kineticEnergy + potentialEnergy;
                data.Add(new double[] { t, angle, potentialEnergy, kineticEnergy, totalEnergy });
            }
            return data;
        }
    }
}