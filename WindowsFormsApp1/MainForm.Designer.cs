namespace PendulumAnalyzer
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.newCalculationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveToIniToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.loadFromIniToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.exportToExcelToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveToTxtToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exportGraphToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.viewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tableToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.graphToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.animationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.settingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openHelpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.inputPanel = new System.Windows.Forms.Panel();
            this.trackDamping = new System.Windows.Forms.TrackBar();
            this.txtDamping = new System.Windows.Forms.TextBox();
            this.lblDamping = new System.Windows.Forms.Label();
            this.trackGravity = new System.Windows.Forms.TrackBar();
            this.txtGravity = new System.Windows.Forms.TextBox();
            this.lblGravity = new System.Windows.Forms.Label();
            this.trackAngle = new System.Windows.Forms.TrackBar();
            this.txtAngle = new System.Windows.Forms.TextBox();
            this.lblAngle = new System.Windows.Forms.Label();
            this.trackMass = new System.Windows.Forms.TrackBar();
            this.txtMass = new System.Windows.Forms.TextBox();
            this.lblMass = new System.Windows.Forms.Label();
            this.trackLength = new System.Windows.Forms.TrackBar();
            this.txtLength = new System.Windows.Forms.TextBox();
            this.lblLength = new System.Windows.Forms.Label();
            this.txtTimeStep = new System.Windows.Forms.TextBox();
            this.lblTimeStep = new System.Windows.Forms.Label();
            this.txtDuration = new System.Windows.Forms.TextBox();
            this.lblDuration = new System.Windows.Forms.Label();
            this.buttonPanel = new System.Windows.Forms.Panel();
            this.btnStartAnimation = new System.Windows.Forms.Button();
            this.btnShowData = new System.Windows.Forms.Button();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            this.inputPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackDamping)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackGravity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackAngle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackMass)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackLength)).BeginInit();
            this.buttonPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.White;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.viewToolStripMenuItem,
            this.toolsToolStripMenuItem,
            this.helpToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(1200, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newCalculationToolStripMenuItem,
            this.saveToIniToolStripMenuItem,
            this.loadFromIniToolStripMenuItem,
            this.toolStripSeparator1,
            this.exportToExcelToolStripMenuItem,
            this.saveToTxtToolStripMenuItem,
            this.exportGraphToolStripMenuItem,
            this.toolStripSeparator2,
            this.exitToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(48, 20);
            this.fileToolStripMenuItem.Text = "Файл";
            // 
            // newCalculationToolStripMenuItem
            // 
            this.newCalculationToolStripMenuItem.Name = "newCalculationToolStripMenuItem";
            this.newCalculationToolStripMenuItem.Size = new System.Drawing.Size(168, 22);
            this.newCalculationToolStripMenuItem.Text = "Новый расчет";
            // 
            // saveToIniToolStripMenuItem
            // 
            this.saveToIniToolStripMenuItem.Name = "saveToIniToolStripMenuItem";
            this.saveToIniToolStripMenuItem.Size = new System.Drawing.Size(168, 22);
            this.saveToIniToolStripMenuItem.Text = "Сохранить в Ini";
            // 
            // loadFromIniToolStripMenuItem
            // 
            this.loadFromIniToolStripMenuItem.Name = "loadFromIniToolStripMenuItem";
            this.loadFromIniToolStripMenuItem.Size = new System.Drawing.Size(168, 22);
            this.loadFromIniToolStripMenuItem.Text = "Загрузить из Ini";
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(165, 6);
            // 
            // exportToExcelToolStripMenuItem
            // 
            this.exportToExcelToolStripMenuItem.Name = "exportToExcelToolStripMenuItem";
            this.exportToExcelToolStripMenuItem.Size = new System.Drawing.Size(168, 22);
            this.exportToExcelToolStripMenuItem.Text = "Экспорт в Excel";
            // 
            // saveToTxtToolStripMenuItem
            // 
            this.saveToTxtToolStripMenuItem.Name = "saveToTxtToolStripMenuItem";
            this.saveToTxtToolStripMenuItem.Size = new System.Drawing.Size(168, 22);
            this.saveToTxtToolStripMenuItem.Text = "Сохранить в TXT";
            // 
            // exportGraphToolStripMenuItem
            // 
            this.exportGraphToolStripMenuItem.Name = "exportGraphToolStripMenuItem";
            this.exportGraphToolStripMenuItem.Size = new System.Drawing.Size(168, 22);
            this.exportGraphToolStripMenuItem.Text = "Экспорт графика";
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(165, 6);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(168, 22);
            this.exitToolStripMenuItem.Text = "Выход";
            // 
            // viewToolStripMenuItem
            // 
            this.viewToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tableToolStripMenuItem,
            this.graphToolStripMenuItem,
            this.animationToolStripMenuItem});
            this.viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            this.viewToolStripMenuItem.Size = new System.Drawing.Size(39, 20);
            this.viewToolStripMenuItem.Text = "Вид";
            // 
            // tableToolStripMenuItem
            // 
            this.tableToolStripMenuItem.Name = "tableToolStripMenuItem";
            this.tableToolStripMenuItem.Size = new System.Drawing.Size(131, 22);
            this.tableToolStripMenuItem.Text = "Таблица";
            // 
            // graphToolStripMenuItem
            // 
            this.graphToolStripMenuItem.Name = "graphToolStripMenuItem";
            this.graphToolStripMenuItem.Size = new System.Drawing.Size(131, 22);
            this.graphToolStripMenuItem.Text = "График";
            // 
            // animationToolStripMenuItem
            // 
            this.animationToolStripMenuItem.Name = "animationToolStripMenuItem";
            this.animationToolStripMenuItem.Size = new System.Drawing.Size(131, 22);
            this.animationToolStripMenuItem.Text = "Анимация";
            // 
            // toolsToolStripMenuItem
            // 
            this.toolsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.settingsToolStripMenuItem});
            this.toolsToolStripMenuItem.Name = "toolsToolStripMenuItem";
            this.toolsToolStripMenuItem.Size = new System.Drawing.Size(95, 20);
            this.toolsToolStripMenuItem.Text = "Инструменты";
            // 
            // settingsToolStripMenuItem
            // 
            this.settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
            this.settingsToolStripMenuItem.Size = new System.Drawing.Size(134, 22);
            this.settingsToolStripMenuItem.Text = "Настройки";
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openHelpToolStripMenuItem,
            this.aboutToolStripMenuItem});
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(65, 20);
            this.helpToolStripMenuItem.Text = "Справка";
            // 
            // openHelpToolStripMenuItem
            // 
            this.openHelpToolStripMenuItem.Name = "openHelpToolStripMenuItem";
            this.openHelpToolStripMenuItem.Size = new System.Drawing.Size(168, 22);
            this.openHelpToolStripMenuItem.Text = "Открыть справку";
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size(168, 22);
            this.aboutToolStripMenuItem.Text = "О программе";
            // 
            // inputPanel
            // 
            this.inputPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.inputPanel.Controls.Add(this.trackDamping);
            this.inputPanel.Controls.Add(this.txtDamping);
            this.inputPanel.Controls.Add(this.lblDamping);
            this.inputPanel.Controls.Add(this.trackGravity);
            this.inputPanel.Controls.Add(this.txtGravity);
            this.inputPanel.Controls.Add(this.lblGravity);
            this.inputPanel.Controls.Add(this.trackAngle);
            this.inputPanel.Controls.Add(this.txtAngle);
            this.inputPanel.Controls.Add(this.lblAngle);
            this.inputPanel.Controls.Add(this.trackMass);
            this.inputPanel.Controls.Add(this.txtMass);
            this.inputPanel.Controls.Add(this.lblMass);
            this.inputPanel.Controls.Add(this.trackLength);
            this.inputPanel.Controls.Add(this.txtLength);
            this.inputPanel.Controls.Add(this.lblLength);
            this.inputPanel.Controls.Add(this.txtTimeStep);
            this.inputPanel.Controls.Add(this.lblTimeStep);
            this.inputPanel.Controls.Add(this.txtDuration);
            this.inputPanel.Controls.Add(this.lblDuration);
            this.inputPanel.Location = new System.Drawing.Point(15, 41);
            this.inputPanel.Margin = new System.Windows.Forms.Padding(2);
            this.inputPanel.Name = "inputPanel";
            this.inputPanel.Size = new System.Drawing.Size(292, 419);
            this.inputPanel.TabIndex = 1;
            // 
            // trackDamping
            // 
            this.trackDamping.Location = new System.Drawing.Point(183, 280);
            this.trackDamping.Margin = new System.Windows.Forms.Padding(2);
            this.trackDamping.Maximum = 100;
            this.trackDamping.Name = "trackDamping";
            this.trackDamping.Size = new System.Drawing.Size(90, 45);
            this.trackDamping.TabIndex = 17;
            this.trackDamping.TickFrequency = 10;
            // 
            // txtDamping
            // 
            this.txtDamping.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDamping.Location = new System.Drawing.Point(183, 257);
            this.txtDamping.Margin = new System.Windows.Forms.Padding(2);
            this.txtDamping.Name = "txtDamping";
            this.txtDamping.Size = new System.Drawing.Size(90, 20);
            this.txtDamping.TabIndex = 16;
            // 
            // lblDamping
            // 
            this.lblDamping.AutoSize = true;
            this.lblDamping.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDamping.Location = new System.Drawing.Point(11, 256);
            this.lblDamping.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDamping.Name = "lblDamping";
            this.lblDamping.Size = new System.Drawing.Size(128, 19);
            this.lblDamping.TabIndex = 15;
            this.lblDamping.Text = "Коэф. затухания:";
            // 
            // trackGravity
            // 
            this.trackGravity.Location = new System.Drawing.Point(183, 216);
            this.trackGravity.Margin = new System.Windows.Forms.Padding(2);
            this.trackGravity.Maximum = 2000;
            this.trackGravity.Minimum = 100;
            this.trackGravity.Name = "trackGravity";
            this.trackGravity.Size = new System.Drawing.Size(90, 45);
            this.trackGravity.TabIndex = 14;
            this.trackGravity.TickFrequency = 200;
            this.trackGravity.Value = 100;
            // 
            // txtGravity
            // 
            this.txtGravity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGravity.Location = new System.Drawing.Point(183, 192);
            this.txtGravity.Margin = new System.Windows.Forms.Padding(2);
            this.txtGravity.Name = "txtGravity";
            this.txtGravity.Size = new System.Drawing.Size(90, 20);
            this.txtGravity.TabIndex = 13;
            // 
            // lblGravity
            // 
            this.lblGravity.AutoSize = true;
            this.lblGravity.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblGravity.Location = new System.Drawing.Point(11, 195);
            this.lblGravity.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblGravity.Name = "lblGravity";
            this.lblGravity.Size = new System.Drawing.Size(137, 19);
            this.lblGravity.TabIndex = 12;
            this.lblGravity.Text = "Гравитация (м/с²):";
            // 
            // trackAngle
            // 
            this.trackAngle.Location = new System.Drawing.Point(183, 157);
            this.trackAngle.Margin = new System.Windows.Forms.Padding(2);
            this.trackAngle.Maximum = 628;
            this.trackAngle.Name = "trackAngle";
            this.trackAngle.Size = new System.Drawing.Size(90, 45);
            this.trackAngle.TabIndex = 11;
            this.trackAngle.TickFrequency = 100;
            // 
            // txtAngle
            // 
            this.txtAngle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAngle.Location = new System.Drawing.Point(183, 133);
            this.txtAngle.Margin = new System.Windows.Forms.Padding(2);
            this.txtAngle.Name = "txtAngle";
            this.txtAngle.Size = new System.Drawing.Size(90, 20);
            this.txtAngle.TabIndex = 10;
            // 
            // lblAngle
            // 
            this.lblAngle.AutoSize = true;
            this.lblAngle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAngle.Location = new System.Drawing.Point(11, 134);
            this.lblAngle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAngle.Name = "lblAngle";
            this.lblAngle.Size = new System.Drawing.Size(168, 19);
            this.lblAngle.TabIndex = 9;
            this.lblAngle.Text = "Начальный угол (рад):";
            // 
            // trackMass
            // 
            this.trackMass.Location = new System.Drawing.Point(183, 96);
            this.trackMass.Margin = new System.Windows.Forms.Padding(2);
            this.trackMass.Maximum = 1000;
            this.trackMass.Minimum = 1;
            this.trackMass.Name = "trackMass";
            this.trackMass.Size = new System.Drawing.Size(90, 45);
            this.trackMass.TabIndex = 8;
            this.trackMass.TickFrequency = 100;
            this.trackMass.Value = 1;
            // 
            // txtMass
            // 
            this.txtMass.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMass.Location = new System.Drawing.Point(183, 72);
            this.txtMass.Margin = new System.Windows.Forms.Padding(2);
            this.txtMass.Name = "txtMass";
            this.txtMass.Size = new System.Drawing.Size(90, 20);
            this.txtMass.TabIndex = 7;
            // 
            // lblMass
            // 
            this.lblMass.AutoSize = true;
            this.lblMass.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblMass.Location = new System.Drawing.Point(11, 73);
            this.lblMass.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMass.Name = "lblMass";
            this.lblMass.Size = new System.Drawing.Size(126, 19);
            this.lblMass.TabIndex = 6;
            this.lblMass.Text = "Масса груза (кг):";
            // 
            // trackLength
            // 
            this.trackLength.Location = new System.Drawing.Point(183, 37);
            this.trackLength.Margin = new System.Windows.Forms.Padding(2);
            this.trackLength.Maximum = 500;
            this.trackLength.Minimum = 1;
            this.trackLength.Name = "trackLength";
            this.trackLength.Size = new System.Drawing.Size(90, 45);
            this.trackLength.TabIndex = 5;
            this.trackLength.TickFrequency = 50;
            this.trackLength.Value = 1;
            // 
            // txtLength
            // 
            this.txtLength.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLength.Location = new System.Drawing.Point(183, 13);
            this.txtLength.Margin = new System.Windows.Forms.Padding(2);
            this.txtLength.Name = "txtLength";
            this.txtLength.Size = new System.Drawing.Size(90, 20);
            this.txtLength.TabIndex = 4;
            // 
            // lblLength
            // 
            this.lblLength.AutoSize = true;
            this.lblLength.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblLength.Location = new System.Drawing.Point(11, 12);
            this.lblLength.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblLength.Name = "lblLength";
            this.lblLength.Size = new System.Drawing.Size(120, 19);
            this.lblLength.TabIndex = 3;
            this.lblLength.Text = "Длина нити (м):";
            // 
            // txtTimeStep
            // 
            this.txtTimeStep.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTimeStep.Location = new System.Drawing.Point(183, 329);
            this.txtTimeStep.Margin = new System.Windows.Forms.Padding(2);
            this.txtTimeStep.Name = "txtTimeStep";
            this.txtTimeStep.Size = new System.Drawing.Size(90, 20);
            this.txtTimeStep.TabIndex = 2;
            this.txtTimeStep.Text = "0.1";
            // 
            // lblTimeStep
            // 
            this.lblTimeStep.AutoSize = true;
            this.lblTimeStep.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTimeStep.Location = new System.Drawing.Point(11, 327);
            this.lblTimeStep.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTimeStep.Name = "lblTimeStep";
            this.lblTimeStep.Size = new System.Drawing.Size(128, 19);
            this.lblTimeStep.TabIndex = 1;
            this.lblTimeStep.Text = "Шаг времени (с):";
            // 
            // txtDuration
            // 
            this.txtDuration.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDuration.Location = new System.Drawing.Point(183, 366);
            this.txtDuration.Margin = new System.Windows.Forms.Padding(2);
            this.txtDuration.Name = "txtDuration";
            this.txtDuration.Size = new System.Drawing.Size(90, 20);
            this.txtDuration.TabIndex = 0;
            this.txtDuration.Text = "10";
            // 
            // lblDuration
            // 
            this.lblDuration.AutoSize = true;
            this.lblDuration.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDuration.Location = new System.Drawing.Point(11, 367);
            this.lblDuration.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDuration.Name = "lblDuration";
            this.lblDuration.Size = new System.Drawing.Size(131, 19);
            this.lblDuration.TabIndex = 0;
            this.lblDuration.Text = "Длительность (с):";
            // 
            // buttonPanel
            // 
            this.buttonPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.buttonPanel.Controls.Add(this.btnStartAnimation);
            this.buttonPanel.Controls.Add(this.btnShowData);
            this.buttonPanel.Controls.Add(this.btnCalculate);
            this.buttonPanel.Location = new System.Drawing.Point(15, 464);
            this.buttonPanel.Margin = new System.Windows.Forms.Padding(2);
            this.buttonPanel.Name = "buttonPanel";
            this.buttonPanel.Size = new System.Drawing.Size(292, 165);
            this.buttonPanel.TabIndex = 2;
            // 
            // btnStartAnimation
            // 
            this.btnStartAnimation.Location = new System.Drawing.Point(85, 98);
            this.btnStartAnimation.Margin = new System.Windows.Forms.Padding(2);
            this.btnStartAnimation.Name = "btnStartAnimation";
            this.btnStartAnimation.Size = new System.Drawing.Size(120, 42);
            this.btnStartAnimation.TabIndex = 2;
            this.btnStartAnimation.Text = "Запустить анимацию";
            this.btnStartAnimation.UseVisualStyleBackColor = true;
            // 
            // btnShowData
            // 
            this.btnShowData.Location = new System.Drawing.Point(85, 59);
            this.btnShowData.Margin = new System.Windows.Forms.Padding(2);
            this.btnShowData.Name = "btnShowData";
            this.btnShowData.Size = new System.Drawing.Size(120, 35);
            this.btnShowData.TabIndex = 1;
            this.btnShowData.Text = "Показать данные";
            this.btnShowData.UseVisualStyleBackColor = true;
            // 
            // btnCalculate
            // 
            this.btnCalculate.Location = new System.Drawing.Point(85, 27);
            this.btnCalculate.Margin = new System.Windows.Forms.Padding(2);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(120, 28);
            this.btnCalculate.TabIndex = 0;
            this.btnCalculate.Text = "Рассчитать";
            this.btnCalculate.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 640);
            this.Controls.Add(this.buttonPanel);
            this.Controls.Add(this.inputPanel);
            this.Controls.Add(this.menuStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Анализатор Маятника";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.inputPanel.ResumeLayout(false);
            this.inputPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackDamping)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackGravity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackAngle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackMass)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackLength)).EndInit();
            this.buttonPanel.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem newCalculationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveToIniToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem loadFromIniToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem exportToExcelToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveToTxtToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exportGraphToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem viewToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tableToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem graphToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem animationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem settingsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openHelpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private System.Windows.Forms.Panel inputPanel;
        private System.Windows.Forms.TrackBar trackDamping;
        private System.Windows.Forms.TextBox txtDamping;
        private System.Windows.Forms.Label lblDamping;
        private System.Windows.Forms.TrackBar trackGravity;
        private System.Windows.Forms.TextBox txtGravity;
        private System.Windows.Forms.Label lblGravity;
        private System.Windows.Forms.TrackBar trackAngle;
        private System.Windows.Forms.TextBox txtAngle;
        private System.Windows.Forms.Label lblAngle;
        private System.Windows.Forms.TrackBar trackMass;
        private System.Windows.Forms.TextBox txtMass;
        private System.Windows.Forms.Label lblMass;
        private System.Windows.Forms.TrackBar trackLength;
        private System.Windows.Forms.TextBox txtLength;
        private System.Windows.Forms.Label lblLength;
        private System.Windows.Forms.TextBox txtTimeStep;
        private System.Windows.Forms.Label lblTimeStep;
        private System.Windows.Forms.TextBox txtDuration;
        private System.Windows.Forms.Label lblDuration;
        private System.Windows.Forms.Panel buttonPanel;
        private System.Windows.Forms.Button btnStartAnimation;
        private System.Windows.Forms.Button btnShowData;
        private System.Windows.Forms.Button btnCalculate;
    }
}