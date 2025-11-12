using System;
using System.Windows.Forms;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Collections.Generic;

namespace PendulumAnalyzer
{
    public partial class MainForm : Form
    {
        private Pendulum pendulum;
        private PendulumViewManager viewManager;
        private DataExporter dataExporter;
        private InputValidator inputValidator;
        private ParameterManager parameterManager;

        private string currentTheme = "Светлая";
        private string currentFont = "Segoe UI";

        public MainForm()
        {
            var settings = SettingsForm.LoadSettings();
            currentTheme = settings.Theme;
            currentFont = settings.Font;

            InitializeComponent();
            InitializeFormLogic();
        }

        private void InitializeFormLogic()
        {
            this.BackColor = currentTheme == "Светлая" ? Color.FromArgb(240, 240, 245) : Color.FromArgb(30, 30, 30);
            this.Font = new Font(currentFont, 10);

            pendulum = new Pendulum();

            HelpProvider helpProvider = new HelpProvider();
            string helpPath = Path.Combine(Application.StartupPath, "PendulumHelp.chm");
            helpProvider.HelpNamespace = helpPath;

            menuStrip1.BackColor = currentTheme == "Светлая" ? Color.White : Color.FromArgb(50, 50, 50);
            menuStrip1.ForeColor = currentTheme == "Светлая" ? Color.Black : Color.White;
            menuStrip1.Font = new Font(currentFont, 10);

            inputPanel.BackColor = currentTheme == "Светлая" ? Color.White : Color.FromArgb(50, 50, 50);
            buttonPanel.BackColor = currentTheme == "Светлая" ? Color.White : Color.FromArgb(50, 50, 50);

            lblLength.ForeColor = currentTheme == "Светлая" ? Color.FromArgb(50, 50, 50) : Color.FromArgb(200, 200, 200);
            lblMass.ForeColor = currentTheme == "Светлая" ? Color.FromArgb(50, 50, 50) : Color.FromArgb(200, 200, 200);
            lblAngle.ForeColor = currentTheme == "Светлая" ? Color.FromArgb(50, 50, 50) : Color.FromArgb(200, 200, 200);
            lblGravity.ForeColor = currentTheme == "Светлая" ? Color.FromArgb(50, 50, 50) : Color.FromArgb(200, 200, 200);
            lblDamping.ForeColor = currentTheme == "Светлая" ? Color.FromArgb(50, 50, 50) : Color.FromArgb(200, 200, 200);
            lblTimeStep.ForeColor = currentTheme == "Светлая" ? Color.FromArgb(50, 50, 50) : Color.FromArgb(200, 200, 200);
            lblDuration.ForeColor = currentTheme == "Светлая" ? Color.FromArgb(50, 50, 50) : Color.FromArgb(200, 200, 200);

            txtLength.BackColor = currentTheme == "Светлая" ? Color.White : Color.FromArgb(70, 70, 70);
            txtLength.ForeColor = currentTheme == "Светлая" ? Color.Black : Color.White;
            txtMass.BackColor = currentTheme == "Светлая" ? Color.White : Color.FromArgb(70, 70, 70);
            txtMass.ForeColor = currentTheme == "Светлая" ? Color.Black : Color.White;
            txtAngle.BackColor = currentTheme == "Светлая" ? Color.White : Color.FromArgb(70, 70, 70);
            txtAngle.ForeColor = currentTheme == "Светлая" ? Color.Black : Color.White;
            txtGravity.BackColor = currentTheme == "Светлая" ? Color.White : Color.FromArgb(70, 70, 70);
            txtGravity.ForeColor = currentTheme == "Светлая" ? Color.Black : Color.White;
            txtDamping.BackColor = currentTheme == "Светлая" ? Color.White : Color.FromArgb(70, 70, 70);
            txtDamping.ForeColor = currentTheme == "Светлая" ? Color.Black : Color.White;
            txtTimeStep.BackColor = currentTheme == "Светлая" ? Color.White : Color.FromArgb(70, 70, 70);
            txtTimeStep.ForeColor = currentTheme == "Светлая" ? Color.Black : Color.White;
            txtDuration.BackColor = currentTheme == "Светлая" ? Color.White : Color.FromArgb(70, 70, 70);
            txtDuration.ForeColor = currentTheme == "Светлая" ? Color.Black : Color.White;

            trackLength.BackColor = currentTheme == "Светлая" ? Color.White : Color.FromArgb(50, 50, 50);
            trackMass.BackColor = currentTheme == "Светлая" ? Color.White : Color.FromArgb(50, 50, 50);
            trackAngle.BackColor = currentTheme == "Светлая" ? Color.White : Color.FromArgb(50, 50, 50);
            trackGravity.BackColor = currentTheme == "Светлая" ? Color.White : Color.FromArgb(50, 50, 50);
            trackDamping.BackColor = currentTheme == "Светлая" ? Color.White : Color.FromArgb(50, 50, 50);

            btnCalculate.BackColor = Color.FromArgb(0, 120, 215);
            btnCalculate.ForeColor = Color.White;
            btnCalculate.Font = new Font(currentFont, 10, FontStyle.Bold);
            btnShowData.BackColor = Color.FromArgb(0, 120, 215);
            btnShowData.ForeColor = Color.White;
            btnShowData.Font = new Font(currentFont, 10, FontStyle.Bold);
            btnStartAnimation.BackColor = Color.FromArgb(0, 120, 215);
            btnStartAnimation.ForeColor = Color.White;
            btnStartAnimation.Font = new Font(currentFont, 10, FontStyle.Bold);

            helpProvider.SetHelpNavigator(txtLength, HelpNavigator.Topic);
            helpProvider.SetHelpKeyword(txtLength, "inputs.html");
            helpProvider.SetHelpNavigator(txtMass, HelpNavigator.Topic);
            helpProvider.SetHelpKeyword(txtMass, "inputs.html");
            helpProvider.SetHelpNavigator(txtAngle, HelpNavigator.Topic);
            helpProvider.SetHelpKeyword(txtAngle, "inputs.html");
            helpProvider.SetHelpNavigator(txtGravity, HelpNavigator.Topic);
            helpProvider.SetHelpKeyword(txtGravity, "inputs.html");
            helpProvider.SetHelpNavigator(txtDamping, HelpNavigator.Topic);
            helpProvider.SetHelpKeyword(txtDamping, "inputs.html");
            helpProvider.SetHelpNavigator(txtTimeStep, HelpNavigator.Topic);
            helpProvider.SetHelpKeyword(txtTimeStep, "inputs.html");
            helpProvider.SetHelpNavigator(txtDuration, HelpNavigator.Topic);
            helpProvider.SetHelpKeyword(txtDuration, "inputs.html");
            helpProvider.SetHelpNavigator(btnCalculate, HelpNavigator.Topic);
            helpProvider.SetHelpKeyword(btnCalculate, "buttons.html");
            helpProvider.SetHelpNavigator(btnShowData, HelpNavigator.Topic);
            helpProvider.SetHelpKeyword(btnShowData, "buttons.html");
            helpProvider.SetHelpNavigator(btnStartAnimation, HelpNavigator.Topic);
            helpProvider.SetHelpKeyword(btnStartAnimation, "buttons.html");

            viewManager = new PendulumViewManager(this, pendulum, btnStartAnimation, currentTheme, currentFont);
            dataExporter = new DataExporter();
            inputValidator = new InputValidator(txtLength, txtMass, txtAngle, txtGravity, txtDamping, txtTimeStep, txtDuration, currentTheme);
            parameterManager = new ParameterManager();

            this.Controls.Add(viewManager.DisplayPanel);

            // Привязка обработчиков событий
            trackLength.ValueChanged += TrackLength_ValueChanged;
            txtLength.TextChanged += TxtLength_TextChanged;
            trackMass.ValueChanged += TrackMass_ValueChanged;
            txtMass.TextChanged += TxtMass_TextChanged;
            trackAngle.ValueChanged += TrackAngle_ValueChanged;
            txtAngle.TextChanged += TxtAngle_TextChanged;
            trackGravity.ValueChanged += TrackGravity_ValueChanged;
            txtGravity.TextChanged += TxtGravity_TextChanged;
            trackDamping.ValueChanged += TrackDamping_ValueChanged;
            txtDamping.TextChanged += TxtDamping_TextChanged;
            newCalculationToolStripMenuItem.Click += (s, e) => parameterManager.ResetParameters(this, pendulum);
            saveToIniToolStripMenuItem.Click += (s, e) => parameterManager.SaveToIni(pendulum);
            loadFromIniToolStripMenuItem.Click += (s, e) => parameterManager.LoadFromIni(pendulum, this);
            exportToExcelToolStripMenuItem.Click += (s, e) => dataExporter.ExportToExcel(viewManager.DataGridView);
            saveToTxtToolStripMenuItem.Click += (s, e) => dataExporter.ExportToTxt(viewManager.DataGridView, pendulum);
            exportGraphToolStripMenuItem.Click += (s, e) => dataExporter.ExportGraph(viewManager.GraphBox);
            exitToolStripMenuItem.Click += (s, e) => this.Close();
            tableToolStripMenuItem.Click += (s, e) => viewManager.UpdateView(true);
            graphToolStripMenuItem.Click += (s, e) => viewManager.UpdateView(false);
            animationToolStripMenuItem.Click += (s, e) => viewManager.ShowAnimation();
            settingsToolStripMenuItem.Click += (s, e) =>
            {
                using (SettingsForm settingsForm = new SettingsForm(currentTheme, currentFont))
                {
                    if (settingsForm.ShowDialog() == DialogResult.OK)
                    {
                        currentTheme = settingsForm.SelectedTheme;
                        currentFont = settingsForm.SelectedFont;
                        MessageBox.Show("Для применения настроек приложение будет перезапущено.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Application.Restart();
                    }
                }
            };
            openHelpToolStripMenuItem.Click += (s, e) => Help.ShowHelp(this, helpProvider.HelpNamespace, HelpNavigator.TableOfContents);
            aboutToolStripMenuItem.Click += (s, e) => new AboutForm().ShowDialog();
            btnCalculate.Click += BtnCalculate_Click;
            btnShowData.Click += BtnShowData_Click;
            btnStartAnimation.Click += BtnStartAnimation_Click;
        }

        private void TrackLength_ValueChanged(object sender, EventArgs e)
        {
            txtLength.Text = (trackLength.Value / 100.0).ToString(CultureInfo.InvariantCulture);
            if (viewManager.AnimationBox.Visible) viewManager.AnimationBox.Invalidate();
        }

        private void TxtLength_TextChanged(object sender, EventArgs e)
        {
            if (double.TryParse(txtLength.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out double value) && value >= trackLength.Minimum / 100.0 && value <= trackLength.Maximum / 100.0)
                trackLength.Value = (int)(value * 100);
        }

        private void TrackMass_ValueChanged(object sender, EventArgs e)
        {
            txtMass.Text = (trackMass.Value / 100.0).ToString(CultureInfo.InvariantCulture);
        }

        private void TxtMass_TextChanged(object sender, EventArgs e)
        {
            if (double.TryParse(txtMass.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out double value) && value >= trackMass.Minimum / 100.0 && value <= trackMass.Maximum / 100.0)
                trackMass.Value = (int)(value * 100);
        }

        private void TrackAngle_ValueChanged(object sender, EventArgs e)
        {
            txtAngle.Text = (trackAngle.Value / 1000.0).ToString(CultureInfo.InvariantCulture);
            if (viewManager.AnimationBox.Visible) viewManager.AnimationBox.Invalidate();
        }

        private void TxtAngle_TextChanged(object sender, EventArgs e)
        {
            if (double.TryParse(txtAngle.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out double value) && value >= trackAngle.Minimum / 1000.0 && value <= trackAngle.Maximum / 1000.0)
                trackAngle.Value = (int)(value * 1000);
        }

        private void TrackGravity_ValueChanged(object sender, EventArgs e)
        {
            txtGravity.Text = (trackGravity.Value / 100.0).ToString(CultureInfo.InvariantCulture);
            if (viewManager.AnimationBox.Visible) viewManager.AnimationBox.Invalidate();
        }

        private void TxtGravity_TextChanged(object sender, EventArgs e)
        {
            if (double.TryParse(txtGravity.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out double value) && value >= trackGravity.Minimum / 100.0 && value <= trackGravity.Maximum / 100.0)
                trackGravity.Value = (int)(value * 100);
        }

        private void TrackDamping_ValueChanged(object sender, EventArgs e)
        {
            txtDamping.Text = (trackDamping.Value / 100.0).ToString(CultureInfo.InvariantCulture);
            if (viewManager.AnimationBox.Visible) viewManager.AnimationBox.Invalidate();
        }

        private void TxtDamping_TextChanged(object sender, EventArgs e)
        {
            if (double.TryParse(txtDamping.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out double value) && value >= trackDamping.Minimum / 100.0 && value <= trackDamping.Maximum / 100.0)
                trackDamping.Value = (int)(value * 100);
        }

        private void BtnCalculate_Click(object sender, EventArgs e)
        {
            if (!inputValidator.ValidateInputs(this)) return;

            pendulum.Length = double.Parse(txtLength.Text, CultureInfo.InvariantCulture);
            pendulum.Mass = double.Parse(txtMass.Text, CultureInfo.InvariantCulture);
            pendulum.InitialAngle = double.Parse(txtAngle.Text, CultureInfo.InvariantCulture);
            pendulum.Gravity = double.Parse(txtGravity.Text, CultureInfo.InvariantCulture);
            pendulum.DampingCoefficient = double.Parse(txtDamping.Text, CultureInfo.InvariantCulture);
            MessageBox.Show($"Период: {pendulum.CalculatePeriod():F2} с\nЭнергия: {pendulum.CalculateEnergy():F2} Дж", "Результат", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnShowData_Click(object sender, EventArgs e)
        {
            if (!inputValidator.ValidateInputs(this)) return;

            double timeStep = double.Parse(txtTimeStep.Text, CultureInfo.InvariantCulture);
            double duration = double.Parse(txtDuration.Text, CultureInfo.InvariantCulture);
            pendulum.Length = double.Parse(txtLength.Text, CultureInfo.InvariantCulture);
            pendulum.Mass = double.Parse(txtMass.Text, CultureInfo.InvariantCulture);
            pendulum.InitialAngle = double.Parse(txtAngle.Text, CultureInfo.InvariantCulture);
            pendulum.Gravity = double.Parse(txtGravity.Text, CultureInfo.InvariantCulture);
            pendulum.DampingCoefficient = double.Parse(txtDamping.Text, CultureInfo.InvariantCulture);
            viewManager.UpdateTable(pendulum, timeStep, duration);
            viewManager.UpdateGraph(pendulum, timeStep, duration);
            viewManager.UpdateView(true);
        }

        private void BtnStartAnimation_Click(object sender, EventArgs e)
        {
            viewManager.StartStopAnimation(inputValidator, pendulum, txtLength, txtMass, txtAngle, txtGravity, txtDamping);
        }
    }
}