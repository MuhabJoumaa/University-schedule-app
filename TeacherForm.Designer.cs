namespace UniversitySchedule
{
    partial class TeacherForm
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
            this.teacherFullNameToAddTextBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.numberOfWorkingHoursTextBox = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.addTeacher = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.teacherFullNameToAddSubjectTextBox = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.subjectNameTextBox = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.addSubjectToTeacher = new System.Windows.Forms.Button();
            this.deleteTeacher = new System.Windows.Forms.Button();
            this.teacherFullNameToDeleteTextBox = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.showTeachers = new System.Windows.Forms.Button();
            this.teachersDataGridView = new System.Windows.Forms.DataGridView();
            this.lessonTypesCheckedListBox = new System.Windows.Forms.CheckedListBox();
            ((System.ComponentModel.ISupportInitialize)(this.teachersDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // teacherFullNameToAddTextBox
            // 
            this.teacherFullNameToAddTextBox.Location = new System.Drawing.Point(31, 37);
            this.teacherFullNameToAddTextBox.Name = "teacherFullNameToAddTextBox";
            this.teacherFullNameToAddTextBox.Size = new System.Drawing.Size(144, 20);
            this.teacherFullNameToAddTextBox.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(28, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(147, 15);
            this.label1.TabIndex = 6;
            this.label1.Text = "ФИО преподавателя";
            // 
            // numberOfWorkingHoursTextBox
            // 
            this.numberOfWorkingHoursTextBox.Location = new System.Drawing.Point(31, 102);
            this.numberOfWorkingHoursTextBox.Name = "numberOfWorkingHoursTextBox";
            this.numberOfWorkingHoursTextBox.Size = new System.Drawing.Size(183, 20);
            this.numberOfWorkingHoursTextBox.TabIndex = 11;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(28, 74);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(186, 15);
            this.label3.TabIndex = 10;
            this.label3.Text = "Количество рабочих часов";
            // 
            // addTeacher
            // 
            this.addTeacher.Location = new System.Drawing.Point(49, 223);
            this.addTeacher.Name = "addTeacher";
            this.addTeacher.Size = new System.Drawing.Size(145, 23);
            this.addTeacher.TabIndex = 18;
            this.addTeacher.Text = "Добавить преподавателя";
            this.addTeacher.UseVisualStyleBackColor = true;
            this.addTeacher.Click += new System.EventHandler(this.AddTeacher_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(28, 138);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(150, 15);
            this.label2.TabIndex = 19;
            this.label2.Text = "Какие занятия ведет";
            // 
            // teacherFullNameToAddSubjectTextBox
            // 
            this.teacherFullNameToAddSubjectTextBox.Location = new System.Drawing.Point(31, 293);
            this.teacherFullNameToAddSubjectTextBox.Name = "teacherFullNameToAddSubjectTextBox";
            this.teacherFullNameToAddSubjectTextBox.Size = new System.Drawing.Size(144, 20);
            this.teacherFullNameToAddSubjectTextBox.TabIndex = 22;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(28, 265);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(147, 15);
            this.label4.TabIndex = 21;
            this.label4.Text = "ФИО преподавателя";
            // 
            // subjectNameTextBox
            // 
            this.subjectNameTextBox.Location = new System.Drawing.Point(31, 359);
            this.subjectNameTextBox.Name = "subjectNameTextBox";
            this.subjectNameTextBox.Size = new System.Drawing.Size(139, 20);
            this.subjectNameTextBox.TabIndex = 24;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(28, 331);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(142, 15);
            this.label5.TabIndex = 23;
            this.label5.Text = "Название предмета";
            // 
            // addSubjectToTeacher
            // 
            this.addSubjectToTeacher.Location = new System.Drawing.Point(31, 397);
            this.addSubjectToTeacher.Name = "addSubjectToTeacher";
            this.addSubjectToTeacher.Size = new System.Drawing.Size(203, 23);
            this.addSubjectToTeacher.TabIndex = 25;
            this.addSubjectToTeacher.Text = "Добавить предмет к преподавателю";
            this.addSubjectToTeacher.UseVisualStyleBackColor = true;
            this.addSubjectToTeacher.Click += new System.EventHandler(this.AddSubjectToTeacher_Click);
            // 
            // deleteTeacher
            // 
            this.deleteTeacher.Location = new System.Drawing.Point(294, 397);
            this.deleteTeacher.Name = "deleteTeacher";
            this.deleteTeacher.Size = new System.Drawing.Size(145, 23);
            this.deleteTeacher.TabIndex = 30;
            this.deleteTeacher.Text = "Удалить преподавателя";
            this.deleteTeacher.UseVisualStyleBackColor = true;
            this.deleteTeacher.Click += new System.EventHandler(this.DeleteTeacher_Click);
            // 
            // teacherFullNameToDeleteTextBox
            // 
            this.teacherFullNameToDeleteTextBox.Location = new System.Drawing.Point(294, 359);
            this.teacherFullNameToDeleteTextBox.Name = "teacherFullNameToDeleteTextBox";
            this.teacherFullNameToDeleteTextBox.Size = new System.Drawing.Size(144, 20);
            this.teacherFullNameToDeleteTextBox.TabIndex = 27;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(291, 331);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(147, 15);
            this.label7.TabIndex = 26;
            this.label7.Text = "ФИО преподавателя";
            // 
            // showTeachers
            // 
            this.showTeachers.Location = new System.Drawing.Point(602, 391);
            this.showTeachers.Name = "showTeachers";
            this.showTeachers.Size = new System.Drawing.Size(123, 35);
            this.showTeachers.TabIndex = 32;
            this.showTeachers.Text = "Просмотр преподавателей";
            this.showTeachers.UseVisualStyleBackColor = true;
            this.showTeachers.Click += new System.EventHandler(this.ShowTeachers_Click);
            // 
            // teachersDataGridView
            // 
            this.teachersDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.teachersDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.teachersDataGridView.Location = new System.Drawing.Point(533, 12);
            this.teachersDataGridView.Name = "teachersDataGridView";
            this.teachersDataGridView.Size = new System.Drawing.Size(255, 357);
            this.teachersDataGridView.TabIndex = 31;
            // 
            // lessonTypesCheckedListBox
            // 
            this.lessonTypesCheckedListBox.FormattingEnabled = true;
            this.lessonTypesCheckedListBox.Items.AddRange(new object[] {
            "Лекции",
            "Практики",
            "ЛР"});
            this.lessonTypesCheckedListBox.Location = new System.Drawing.Point(31, 168);
            this.lessonTypesCheckedListBox.Name = "lessonTypesCheckedListBox";
            this.lessonTypesCheckedListBox.Size = new System.Drawing.Size(120, 49);
            this.lessonTypesCheckedListBox.TabIndex = 33;
            // 
            // TeacherForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lessonTypesCheckedListBox);
            this.Controls.Add(this.showTeachers);
            this.Controls.Add(this.teachersDataGridView);
            this.Controls.Add(this.deleteTeacher);
            this.Controls.Add(this.teacherFullNameToDeleteTextBox);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.addSubjectToTeacher);
            this.Controls.Add(this.subjectNameTextBox);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.teacherFullNameToAddSubjectTextBox);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.addTeacher);
            this.Controls.Add(this.numberOfWorkingHoursTextBox);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.teacherFullNameToAddTextBox);
            this.Controls.Add(this.label1);
            this.Name = "TeacherForm";
            this.Text = "Преподаватели";
            ((System.ComponentModel.ISupportInitialize)(this.teachersDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox teacherFullNameToAddTextBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox numberOfWorkingHoursTextBox;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button addTeacher;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox teacherFullNameToAddSubjectTextBox;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox subjectNameTextBox;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button addSubjectToTeacher;
        private System.Windows.Forms.Button deleteTeacher;
        private System.Windows.Forms.TextBox teacherFullNameToDeleteTextBox;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button showTeachers;
        private System.Windows.Forms.DataGridView teachersDataGridView;
        private System.Windows.Forms.CheckedListBox lessonTypesCheckedListBox;
    }
}