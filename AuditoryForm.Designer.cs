namespace UniversitySchedule
{
    partial class AuditoryForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.auditoryNumberToAddTextBox = new System.Windows.Forms.TextBox();
            this.auditoryTypeCheckedListBox = new System.Windows.Forms.CheckedListBox();
            this.subjectPriorityTextBox = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.priorityLevelTextBox = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.addAuditory = new System.Windows.Forms.Button();
            this.auditoryNumberToDeleteTextBox = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.deleteAuditory = new System.Windows.Forms.Button();
            this.auditoriumsDataGridView = new System.Windows.Forms.DataGridView();
            this.showAuditoriums = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.auditoriumsDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(59, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(125, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "Номер аудитории";
            // 
            // auditoryNumberToAddTextBox
            // 
            this.auditoryNumberToAddTextBox.Location = new System.Drawing.Point(62, 54);
            this.auditoryNumberToAddTextBox.Name = "auditoryNumberToAddTextBox";
            this.auditoryNumberToAddTextBox.Size = new System.Drawing.Size(122, 20);
            this.auditoryNumberToAddTextBox.TabIndex = 1;
            // 
            // auditoryTypeCheckedListBox
            // 
            this.auditoryTypeCheckedListBox.FormattingEnabled = true;
            this.auditoryTypeCheckedListBox.Items.AddRange(new object[] {
            "Лекционная",
            "Лабораторная",
            "Для практик"});
            this.auditoryTypeCheckedListBox.Location = new System.Drawing.Point(62, 89);
            this.auditoryTypeCheckedListBox.Name = "auditoryTypeCheckedListBox";
            this.auditoryTypeCheckedListBox.Size = new System.Drawing.Size(120, 49);
            this.auditoryTypeCheckedListBox.TabIndex = 2;
            // 
            // subjectPriorityTextBox
            // 
            this.subjectPriorityTextBox.Location = new System.Drawing.Point(62, 182);
            this.subjectPriorityTextBox.Name = "subjectPriorityTextBox";
            this.subjectPriorityTextBox.Size = new System.Drawing.Size(148, 20);
            this.subjectPriorityTextBox.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(59, 154);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(151, 15);
            this.label2.TabIndex = 3;
            this.label2.Text = "Приоритет предмета";
            // 
            // priorityLevelTextBox
            // 
            this.priorityLevelTextBox.Location = new System.Drawing.Point(62, 251);
            this.priorityLevelTextBox.Name = "priorityLevelTextBox";
            this.priorityLevelTextBox.Size = new System.Drawing.Size(168, 20);
            this.priorityLevelTextBox.TabIndex = 6;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(59, 223);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(171, 15);
            this.label3.TabIndex = 5;
            this.label3.Text = "Уровень приоритености";
            // 
            // addAuditory
            // 
            this.addAuditory.Location = new System.Drawing.Point(87, 289);
            this.addAuditory.Name = "addAuditory";
            this.addAuditory.Size = new System.Drawing.Size(123, 23);
            this.addAuditory.TabIndex = 7;
            this.addAuditory.Text = "Добавить аудиторию";
            this.addAuditory.UseVisualStyleBackColor = true;
            this.addAuditory.Click += new System.EventHandler(this.AddAuditory_Click);
            // 
            // auditoryNumberToDeleteTextBox
            // 
            this.auditoryNumberToDeleteTextBox.Location = new System.Drawing.Point(287, 251);
            this.auditoryNumberToDeleteTextBox.Name = "auditoryNumberToDeleteTextBox";
            this.auditoryNumberToDeleteTextBox.Size = new System.Drawing.Size(122, 20);
            this.auditoryNumberToDeleteTextBox.TabIndex = 9;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(284, 223);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(125, 15);
            this.label4.TabIndex = 8;
            this.label4.Text = "Номер аудитории";
            // 
            // deleteAuditory
            // 
            this.deleteAuditory.Location = new System.Drawing.Point(287, 289);
            this.deleteAuditory.Name = "deleteAuditory";
            this.deleteAuditory.Size = new System.Drawing.Size(123, 23);
            this.deleteAuditory.TabIndex = 10;
            this.deleteAuditory.Text = "Удалить аудиторию";
            this.deleteAuditory.UseVisualStyleBackColor = true;
            this.deleteAuditory.Click += new System.EventHandler(this.DeleteAuditory_Click);
            // 
            // auditoriumsDataGridView
            // 
            this.auditoriumsDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.auditoriumsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.auditoriumsDataGridView.Location = new System.Drawing.Point(533, 26);
            this.auditoriumsDataGridView.Name = "auditoriumsDataGridView";
            this.auditoriumsDataGridView.Size = new System.Drawing.Size(255, 245);
            this.auditoriumsDataGridView.TabIndex = 11;
            // 
            // showAuditoriums
            // 
            this.showAuditoriums.Location = new System.Drawing.Point(603, 289);
            this.showAuditoriums.Name = "showAuditoriums";
            this.showAuditoriums.Size = new System.Drawing.Size(123, 23);
            this.showAuditoriums.TabIndex = 12;
            this.showAuditoriums.Text = "Просмотр аудиторий";
            this.showAuditoriums.UseVisualStyleBackColor = true;
            this.showAuditoriums.Click += new System.EventHandler(this.ShowAuditoriums_Click);
            // 
            // AuditoryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 331);
            this.Controls.Add(this.showAuditoriums);
            this.Controls.Add(this.auditoriumsDataGridView);
            this.Controls.Add(this.deleteAuditory);
            this.Controls.Add(this.auditoryNumberToDeleteTextBox);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.addAuditory);
            this.Controls.Add(this.priorityLevelTextBox);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.subjectPriorityTextBox);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.auditoryTypeCheckedListBox);
            this.Controls.Add(this.auditoryNumberToAddTextBox);
            this.Controls.Add(this.label1);
            this.Name = "AuditoryForm";
            this.Text = "Аудитории";
            ((System.ComponentModel.ISupportInitialize)(this.auditoriumsDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox auditoryNumberToAddTextBox;
        private System.Windows.Forms.CheckedListBox auditoryTypeCheckedListBox;
        private System.Windows.Forms.TextBox subjectPriorityTextBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox priorityLevelTextBox;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button addAuditory;
        private System.Windows.Forms.TextBox auditoryNumberToDeleteTextBox;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button deleteAuditory;
        private System.Windows.Forms.DataGridView auditoriumsDataGridView;
        private System.Windows.Forms.Button showAuditoriums;
    }
}