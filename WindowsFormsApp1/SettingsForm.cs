using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;

namespace PendulumAnalyzer
{
    public partial class SettingsForm : Form
    {
        public string SelectedTheme { get; private set; }
        public string SelectedFont { get; private set; }

        public SettingsForm(string currentTheme, string currentFont)
        {
            InitializeComponent();
            cbTheme.SelectedItem = currentTheme;
            cbFont.SelectedItem = currentFont;
        }

        private void SaveSettings()
        {
            try
            {
                string settingsPath = Path.Combine(Application.StartupPath, "settings.ini");
                using (StreamWriter writer = new StreamWriter(settingsPath))
                {
                    writer.WriteLine("[Settings]");
                    writer.WriteLine($"Theme={SelectedTheme}");
                    writer.WriteLine($"Font={SelectedFont}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении настроек: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static (string Theme, string Font) LoadSettings()
        {
            string theme = "Светлая";
            string font = "Segoe UI";
            string settingsPath = Path.Combine(Application.StartupPath, "settings.ini");

            if (File.Exists(settingsPath))
            {
                try
                {
                    using (StreamReader reader = new StreamReader(settingsPath))
                    {
                        string line;
                        while ((line = reader.ReadLine()) != null)
                        {
                            if (line.StartsWith("Theme="))
                                theme = line.Split('=')[1].Trim();
                            if (line.StartsWith("Font="))
                                font = line.Split('=')[1].Trim();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке настроек: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            return (theme, font);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SelectedTheme = cbTheme.SelectedItem.ToString();
            SelectedFont = cbFont.SelectedItem.ToString();
            SaveSettings();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        // New event handlers for hover effects
        private void btnSave_MouseEnter(object sender, EventArgs e)
        {
            btnSave.BackColor = Color.FromArgb(30, 150, 255);
        }

        private void btnSave_MouseLeave(object sender, EventArgs e)
        {
            btnSave.BackColor = Color.FromArgb(0, 120, 215);
        }

        private void btnCancel_MouseEnter(object sender, EventArgs e)
        {
            btnCancel.BackColor = Color.FromArgb(220, 220, 220);
        }

        private void btnCancel_MouseLeave(object sender, EventArgs e)
        {
            btnCancel.BackColor = Color.FromArgb(200, 200, 200);
        }
    }
}