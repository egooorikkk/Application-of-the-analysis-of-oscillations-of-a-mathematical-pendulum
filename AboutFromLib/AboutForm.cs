using System;
using System.Windows.Forms;
using System.Drawing;

namespace PendulumAnalyzer
{
    public partial class AboutForm : Form
    {
        public AboutForm()
        {
            InitializeComponent();
            LoadPendulumImage();
        }

        private void LoadPendulumImage()
        {
            try
            {
                pictureBoxPendulum.Image = Image.FromFile(@"D:\RPVSkurs\Pendulo_simples.jpg");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки изображения: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}