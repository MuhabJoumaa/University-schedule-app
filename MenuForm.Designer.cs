namespace UniversitySchedule
{
    partial class MenuForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.teachers = new System.Windows.Forms.Button();
            this.groups = new System.Windows.Forms.Button();
            this.auditoriums = new System.Windows.Forms.Button();
            this.subjects = new System.Windows.Forms.Button();
            this.createSchedule = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // teachers
            // 
            this.teachers.Location = new System.Drawing.Point(109, 76);
            this.teachers.Name = "teachers";
            this.teachers.Size = new System.Drawing.Size(130, 50);
            this.teachers.TabIndex = 0;
            this.teachers.Text = "Преподаватели";
            this.teachers.UseVisualStyleBackColor = true;
            this.teachers.Click += new System.EventHandler(this.Teachers_Click);
            // 
            // groups
            // 
            this.groups.Location = new System.Drawing.Point(245, 76);
            this.groups.Name = "groups";
            this.groups.Size = new System.Drawing.Size(130, 50);
            this.groups.TabIndex = 1;
            this.groups.Text = "Группы";
            this.groups.UseVisualStyleBackColor = true;
            this.groups.Click += new System.EventHandler(this.Groups_Click);
            // 
            // auditoriums
            // 
            this.auditoriums.Location = new System.Drawing.Point(109, 132);
            this.auditoriums.Name = "auditoriums";
            this.auditoriums.Size = new System.Drawing.Size(130, 50);
            this.auditoriums.TabIndex = 2;
            this.auditoriums.Text = "Аудитории";
            this.auditoriums.UseVisualStyleBackColor = true;
            this.auditoriums.Click += new System.EventHandler(this.Auditoriums_Click);
            // 
            // subjects
            // 
            this.subjects.Location = new System.Drawing.Point(245, 132);
            this.subjects.Name = "subjects";
            this.subjects.Size = new System.Drawing.Size(130, 50);
            this.subjects.TabIndex = 3;
            this.subjects.Text = "Предметы";
            this.subjects.UseVisualStyleBackColor = true;
            this.subjects.Click += new System.EventHandler(this.Subjects_Click);
            // 
            // createSchedule
            // 
            this.createSchedule.Location = new System.Drawing.Point(109, 217);
            this.createSchedule.Name = "createSchedule";
            this.createSchedule.Size = new System.Drawing.Size(266, 45);
            this.createSchedule.TabIndex = 4;
            this.createSchedule.Text = "Создать расписание";
            this.createSchedule.UseVisualStyleBackColor = true;
            this.createSchedule.Click += new System.EventHandler(this.CreateSchedule_Click);
            // 
            // MenuForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(484, 461);
            this.Controls.Add(this.createSchedule);
            this.Controls.Add(this.subjects);
            this.Controls.Add(this.auditoriums);
            this.Controls.Add(this.groups);
            this.Controls.Add(this.teachers);
            this.Name = "MenuForm";
            this.Text = "Приложение расписаний";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MenuForm_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.MenuForm_FormClosed);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button teachers;
        private System.Windows.Forms.Button groups;
        private System.Windows.Forms.Button auditoriums;
        private System.Windows.Forms.Button subjects;
        private System.Windows.Forms.Button createSchedule;
    }
}

