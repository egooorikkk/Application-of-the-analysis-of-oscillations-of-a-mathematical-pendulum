using System;
using System.Windows.Forms;
using System.Globalization;
using System.Drawing;

namespace PendulumAnalyzer
{
    public class InputValidator
    {
        private readonly TextBox txtLength;
        private readonly TextBox txtMass;
        private readonly TextBox txtAngle;
        private readonly TextBox txtGravity;
        private readonly TextBox txtDamping;
        private readonly TextBox txtTimeStep;
        private readonly TextBox txtDuration;
        private readonly string theme;

        public InputValidator(TextBox txtLength, TextBox txtMass, TextBox txtAngle, TextBox txtGravity, TextBox txtDamping, TextBox txtTimeStep, TextBox txtDuration, string theme)
        {
            this.txtLength = txtLength;
            this.txtMass = txtMass;
            this.txtAngle = txtAngle;
            this.txtGravity = txtGravity;
            this.txtDamping = txtDamping;
            this.txtTimeStep = txtTimeStep;
            this.txtDuration = txtDuration;
            this.theme = theme;
        }

        public bool ValidateInputs(MainForm form)
        {
            return ValidateTextBox(txtLength, "Длина нити должна быть положительным числом.", form) &&
                   ValidateTextBox(txtMass, "Масса груза должна быть положительным числом.", form) &&
                   ValidateTextBox(txtAngle, "Начальный угол должен быть числом в пределах [-π, π].", form, value => Math.Abs(value) <= Math.PI) &&
                   ValidateTextBox(txtGravity, "Гравитация должна быть положительным числом.", form) &&
                   ValidateTextBox(txtDamping, "Коэффициент затухания должен быть неотрицательным числом.", form, value => value >= 0) &&
                   ValidateTextBox(txtTimeStep, "Шаг времени должен быть положительным числом.", form) &&
                   ValidateTextBox(txtDuration, "Длительность должна быть положительным числом.", form);
        }

        private bool ValidateTextBox(TextBox textBox, string errorMessage, MainForm form, Func<double, bool> additionalValidation = null)
        {
            if (!double.TryParse(textBox.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out double value) || value <= 0 || (additionalValidation != null && !additionalValidation(value)))
            {
                textBox.BackColor = theme == "Светлая" ? Color.FromArgb(255, 200, 200) : Color.FromArgb(100, 50, 50);
                if (form != null)
                    MessageBox.Show(errorMessage, "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            textBox.BackColor = theme == "Светлая" ? Color.White : Color.FromArgb(70, 70, 70);
            return true;
        }
    }
}