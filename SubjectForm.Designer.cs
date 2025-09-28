namespace UniversitySchedule
{
    partial class SubjectForm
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
            this.subjectNameToAddTextBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupNumberTextBox = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.numberOfLecturesTextBox = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.numberOfPracticesTextBox = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.numberOfLWTextBox = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.gradeTypeCheckedListBox = new System.Windows.Forms.CheckedListBox();
            this.label6 = new System.Windows.Forms.Label();
            this.timePriorityCheckedListBox = new System.Windows.Forms.CheckedListBox();
            this.addSubject = new System.Windows.Forms.Button();
            this.subjectNameToDeleteTextBox = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.deleteSubject = new System.Windows.Forms.Button();
            this.showSubjects = new System.Windows.Forms.Button();
            this.subjectsDataGridView = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.subjectsDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // subjectNameToAddTextBox
            // 
            this.subjectNameToAddTextBox.Location = new System.Drawing.Point(29, 37);
            this.subjectNameToAddTextBox.Name = "subjectNameToAddTextBox";
            this.subjectNameToAddTextBox.Size = new System.Drawing.Size(139, 20);
            this.subjectNameToAddTextBox.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(26, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(142, 15);
            this.label1.TabIndex = 4;
            this.label1.Text = "Название предмета";
            // 
            // groupNumberTextBox
            // 
            this.groupNumberTextBox.Location = new System.Drawing.Point(29, 99);
            this.groupNumberTextBox.Name = "groupNumberTextBox";
            this.groupNumberTextBox.Size = new System.Drawing.Size(98, 20);
            this.groupNumberTextBox.TabIndex = 7;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(26, 71);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(101, 15);
            this.label2.TabIndex = 6;
            this.label2.Text = "Номер группы";
            // 
            // numberOfLecturesTextBox
            // 
            this.numberOfLecturesTextBox.Location = new System.Drawing.Point(29, 166);
            this.numberOfLecturesTextBox.Name = "numberOfLecturesTextBox";
            this.numberOfLecturesTextBox.Size = new System.Drawing.Size(134, 20);
            this.numberOfLecturesTextBox.TabIndex = 9;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(26, 138);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(137, 15);
            this.label3.TabIndex = 8;
            this.label3.Text = "Количество лекций";
            // 
            // numberOfPracticesTextBox
            // 
            this.numberOfPracticesTextBox.Location = new System.Drawing.Point(29, 232);
            this.numberOfPracticesTextBox.Name = "numberOfPracticesTextBox";
            this.numberOfPracticesTextBox.Size = new System.Drawing.Size(141, 20);
            this.numberOfPracticesTextBox.TabIndex = 11;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(26, 204);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(144, 15);
            this.label4.TabIndex = 10;
            this.label4.Text = "Количество практик";
            // 
            // numberOfLWTextBox
            // 
            this.numberOfLWTextBox.Location = new System.Drawing.Point(29, 296);
            this.numberOfLWTextBox.Name = "numberOfLWTextBox";
            this.numberOfLWTextBox.Size = new System.Drawing.Size(105, 20);
            this.numberOfLWTextBox.TabIndex = 13;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(26, 268);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(108, 15);
            this.label5.TabIndex = 12;
            this.label5.Text = "Количество ЛР";
            // 
            // gradeTypeCheckedListBox
            // 
            this.gradeTypeCheckedListBox.FormattingEnabled = true;
            this.gradeTypeCheckedListBox.Items.AddRange(new object[] {
            "Зачёт",
            "Экзамен"});
            this.gradeTypeCheckedListBox.Location = new System.Drawing.Point(29, 336);
            this.gradeTypeCheckedListBox.Name = "gradeTypeCheckedListBox";
            this.gradeTypeCheckedListBox.Size = new System.Drawing.Size(105, 34);
            this.gradeTypeCheckedListBox.TabIndex = 14;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(26, 386);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(143, 15);
            this.label6.TabIndex = 15;
            this.label6.Text = "Приоритет времени";
            // 
            // timePriorityCheckedListBox
            // 
            this.timePriorityCheckedListBox.FormattingEnabled = true;
            this.timePriorityCheckedListBox.Items.AddRange(new object[] {
            "1 пара",
            "2 пара",
            "3 пара",
            "4 пара"});
            this.timePriorityCheckedListBox.Location = new System.Drawing.Point(29, 415);
            this.timePriorityCheckedListBox.Name = "timePriorityCheckedListBox";
            this.timePriorityCheckedListBox.Size = new System.Drawing.Size(141, 64);
            this.timePriorityCheckedListBox.TabIndex = 16;
            // 
            // addSubject
            // 
            this.addSubject.Location = new System.Drawing.Point(33, 499);
            this.addSubject.Name = "addSubject";
            this.addSubject.Size = new System.Drawing.Size(130, 23);
            this.addSubject.TabIndex = 17;
            this.addSubject.Text = "Добавить дисциплину";
            this.addSubject.UseVisualStyleBackColor = true;
            this.addSubject.Click += new System.EventHandler(this.AddSubject_Click);
            // 
            // subjectNameToDeleteTextBox
            // 
            this.subjectNameToDeleteTextBox.Location = new System.Drawing.Point(230, 37);
            this.subjectNameToDeleteTextBox.Name = "subjectNameToDeleteTextBox";
            this.subjectNameToDeleteTextBox.Size = new System.Drawing.Size(139, 20);
            this.subjectNameToDeleteTextBox.TabIndex = 19;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(227, 9);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(142, 15);
            this.label7.TabIndex = 18;
            this.label7.Text = "Название предмета";
            // 
            // deleteSubject
            // 
            this.deleteSubject.Location = new System.Drawing.Point(238, 80);
            this.deleteSubject.Name = "deleteSubject";
            this.deleteSubject.Size = new System.Drawing.Size(123, 23);
            this.deleteSubject.TabIndex = 20;
            this.deleteSubject.Text = "Удалить дисциплину";
            this.deleteSubject.UseVisualStyleBackColor = true;
            this.deleteSubject.Click += new System.EventHandler(this.DeleteSubject_Click);
            // 
            // showSubjects
            // 
            this.showSubjects.Location = new System.Drawing.Point(601, 456);
            this.showSubjects.Name = "showSubjects";
            this.showSubjects.Size = new System.Drawing.Size(123, 23);
            this.showSubjects.TabIndex = 22;
            this.showSubjects.Text = "Просмотр дисциплин";
            this.showSubjects.UseVisualStyleBackColor = true;
            this.showSubjects.Click += new System.EventHandler(this.ShowSubjects_Click);
            // 
            // subjectsDataGridView
            // 
            this.subjectsDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.subjectsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.subjectsDataGridView.Location = new System.Drawing.Point(533, 12);
            this.subjectsDataGridView.Name = "subjectsDataGridView";
            this.subjectsDataGridView.Size = new System.Drawing.Size(255, 422);
            this.subjectsDataGridView.TabIndex = 21;
            // 
            // SubjectForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 534);
            this.Controls.Add(this.showSubjects);
            this.Controls.Add(this.subjectsDataGridView);
            this.Controls.Add(this.deleteSubject);
            this.Controls.Add(this.subjectNameToDeleteTextBox);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.addSubject);
            this.Controls.Add(this.timePriorityCheckedListBox);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.gradeTypeCheckedListBox);
            this.Controls.Add(this.numberOfLWTextBox);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.numberOfPracticesTextBox);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.numberOfLecturesTextBox);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.groupNumberTextBox);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.subjectNameToAddTextBox);
            this.Controls.Add(this.label1);
            this.Name = "SubjectForm";
            this.Text = "Предметы";
            ((System.ComponentModel.ISupportInitialize)(this.subjectsDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox subjectNameToAddTextBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox groupNumberTextBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox numberOfLecturesTextBox;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox numberOfPracticesTextBox;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox numberOfLWTextBox;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.CheckedListBox gradeTypeCheckedListBox;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.CheckedListBox timePriorityCheckedListBox;
        private System.Windows.Forms.Button addSubject;
        private System.Windows.Forms.TextBox subjectNameToDeleteTextBox;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button deleteSubject;
        private System.Windows.Forms.Button showSubjects;
        private System.Windows.Forms.DataGridView subjectsDataGridView;
    }
}