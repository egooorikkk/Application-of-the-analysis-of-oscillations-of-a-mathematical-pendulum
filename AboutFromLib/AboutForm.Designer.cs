namespace PendulumAnalyzer
{
    partial class AboutForm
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
            this.lblUniversity = new System.Windows.Forms.Label();
            this.lblFaculty = new System.Windows.Forms.Label();
            this.lblDepartment = new System.Windows.Forms.Label();
            this.lblCourseProject = new System.Windows.Forms.Label();
            this.lblTopic = new System.Windows.Forms.Label();
            this.pictureBoxPendulum = new System.Windows.Forms.PictureBox();
            this.lblStudent = new System.Windows.Forms.Label();
            this.lblSupervisor = new System.Windows.Forms.Label();
            this.lblLocationYear = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPendulum)).BeginInit();
            this.SuspendLayout();
            // 
            // lblUniversity
            // 
            this.lblUniversity.AutoSize = true;
            this.lblUniversity.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblUniversity.Location = new System.Drawing.Point(249, 29);
            this.lblUniversity.Name = "lblUniversity";
            this.lblUniversity.Size = new System.Drawing.Size(517, 25);
            this.lblUniversity.TabIndex = 0;
            this.lblUniversity.Text = "Белорусский национальный технический университет";
            this.lblUniversity.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblFaculty
            // 
            this.lblFaculty.AutoSize = true;
            this.lblFaculty.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblFaculty.Location = new System.Drawing.Point(223, 67);
            this.lblFaculty.Name = "lblFaculty";
            this.lblFaculty.Size = new System.Drawing.Size(569, 25);
            this.lblFaculty.TabIndex = 1;
            this.lblFaculty.Text = "Факультет информационных технологий и робототехники";
            this.lblFaculty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDepartment
            // 
            this.lblDepartment.AutoSize = true;
            this.lblDepartment.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblDepartment.Location = new System.Drawing.Point(135, 103);
            this.lblDepartment.Name = "lblDepartment";
            this.lblDepartment.Size = new System.Drawing.Size(744, 25);
            this.lblDepartment.TabIndex = 2;
            this.lblDepartment.Text = "Кафедра программного обеспечения информационных систем и технологий";
            this.lblDepartment.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCourseProject
            // 
            this.lblCourseProject.AutoSize = true;
            this.lblCourseProject.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblCourseProject.Location = new System.Drawing.Point(157, 211);
            this.lblCourseProject.Name = "lblCourseProject";
            this.lblCourseProject.Size = new System.Drawing.Size(698, 22);
            this.lblCourseProject.TabIndex = 3;
            this.lblCourseProject.Text = "Курсовой проект по дисциплине «Разработка приложений в визуальных средах»";
            this.lblCourseProject.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTopic
            // 
            this.lblTopic.AutoSize = true;
            this.lblTopic.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTopic.Location = new System.Drawing.Point(109, 266);
            this.lblTopic.Name = "lblTopic";
            this.lblTopic.Size = new System.Drawing.Size(796, 22);
            this.lblTopic.TabIndex = 4;
            this.lblTopic.Text = "на тему: Разработка приложения анализа колебаний математического маятника";
            this.lblTopic.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pictureBoxPendulum
            // 
            this.pictureBoxPendulum.Location = new System.Drawing.Point(25, 357);
            this.pictureBoxPendulum.Name = "pictureBoxPendulum";
            this.pictureBoxPendulum.Size = new System.Drawing.Size(356, 160);
            this.pictureBoxPendulum.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxPendulum.TabIndex = 5;
            this.pictureBoxPendulum.TabStop = false;
            // 
            // lblStudent
            // 
            this.lblStudent.AutoSize = true;
            this.lblStudent.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblStudent.Location = new System.Drawing.Point(502, 422);
            this.lblStudent.Name = "lblStudent";
            this.lblStudent.Size = new System.Drawing.Size(450, 20);
            this.lblStudent.TabIndex = 6;
            this.lblStudent.Text = "Выполнил: студент группы 10701323 Кардович Е.А.";
            this.lblStudent.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSupervisor
            // 
            this.lblSupervisor.AutoSize = true;
            this.lblSupervisor.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblSupervisor.Location = new System.Drawing.Point(502, 482);
            this.lblSupervisor.Name = "lblSupervisor";
            this.lblSupervisor.Size = new System.Drawing.Size(450, 20);
            this.lblSupervisor.TabIndex = 7;
            this.lblSupervisor.Text = "Преподаватель: к.ф.-м.н., доц. Гурский";
            this.lblSupervisor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblLocationYear
            // 
            this.lblLocationYear.AutoSize = true;
            this.lblLocationYear.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblLocationYear.Location = new System.Drawing.Point(456, 546);
            this.lblLocationYear.Name = "lblLocationYear";
            this.lblLocationYear.Size = new System.Drawing.Size(102, 20);
            this.lblLocationYear.TabIndex = 8;
            this.lblLocationYear.Text = "Минск 2025";
            this.lblLocationYear.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnClose.Location = new System.Drawing.Point(457, 576);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 30);
            this.btnClose.TabIndex = 9;
            this.btnClose.Text = "Закрыть";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // AboutForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1015, 611);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblLocationYear);
            this.Controls.Add(this.lblSupervisor);
            this.Controls.Add(this.lblStudent);
            this.Controls.Add(this.pictureBoxPendulum);
            this.Controls.Add(this.lblTopic);
            this.Controls.Add(this.lblCourseProject);
            this.Controls.Add(this.lblDepartment);
            this.Controls.Add(this.lblFaculty);
            this.Controls.Add(this.lblUniversity);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AboutForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Об авторе";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPendulum)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblUniversity;
        private System.Windows.Forms.Label lblFaculty;
        private System.Windows.Forms.Label lblDepartment;
        private System.Windows.Forms.Label lblCourseProject;
        private System.Windows.Forms.Label lblTopic;
        private System.Windows.Forms.PictureBox pictureBoxPendulum;
        private System.Windows.Forms.Label lblStudent;
        private System.Windows.Forms.Label lblSupervisor;
        private System.Windows.Forms.Label lblLocationYear;
        private System.Windows.Forms.Button btnClose;
    }
}