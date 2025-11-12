using System;
using System.Windows.Forms;
using System.Globalization;

namespace PendulumAnalyzer
{
    public class ParameterManager
    {
        public void ResetParameters(MainForm form, Pendulum pendulum)
        {
            foreach (Control control in form.Controls)
            {
                if (control is Panel panel)
                {
                    foreach (Control subControl in panel.Controls)
                    {
                        if (subControl is TextBox textBox)
                        {
                            if (textBox.Name == "txtLength") textBox.Text = "1.0";
                            else if (textBox.Name == "txtMass") textBox.Text = "1.0";
                            else if (textBox.Name == "txtAngle") textBox.Text = (Math.PI / 6).ToString(CultureInfo.InvariantCulture);
                            else if (textBox.Name == "txtGravity") textBox.Text = "9.81";
                            else if (textBox.Name == "txtDamping") textBox.Text = "0.1";
                            else if (textBox.Name == "txtTimeStep") textBox.Text = "0.1";
                            else if (textBox.Name == "txtDuration") textBox.Text = "10";
                        }
                    }
                }
            }
            pendulum.Length = 1.0;
            pendulum.Mass = 1.0;
            pendulum.InitialAngle = Math.PI / 6;
            pendulum.Gravity = 9.81;
            pendulum.DampingCoefficient = 0.1;
        }

        public void SaveToIni(Pendulum pendulum)
        {
            try
            {
                pendulum.SaveToIni("pendulum.ini");
                MessageBox.Show("Параметры сохранены в pendulum.ini", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void LoadFromIni(Pendulum pendulum, MainForm form)
        {
            try
            {
                pendulum.LoadFromIni("pendulum.ini");

                foreach (Control control in form.Controls)
                {
                    if (control is Panel panel)
                    {
                        foreach (Control subControl in panel.Controls)
                        {
                            if (subControl is TextBox textBox)
                            {
                                if (textBox.Name == "txtLength") textBox.Text = pendulum.Length.ToString(CultureInfo.InvariantCulture);
                                else if (textBox.Name == "txtMass") textBox.Text = pendulum.Mass.ToString(CultureInfo.InvariantCulture);
                                else if (textBox.Name == "txtAngle") textBox.Text = pendulum.InitialAngle.ToString(CultureInfo.InvariantCulture);
                                else if (textBox.Name == "txtGravity") textBox.Text = pendulum.Gravity.ToString(CultureInfo.InvariantCulture);
                                else if (textBox.Name == "txtDamping") textBox.Text = pendulum.DampingCoefficient.ToString(CultureInfo.InvariantCulture);
                            }
                        }
                    }
                }
                MessageBox.Show("Параметры загружены из pendulum.ini", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}