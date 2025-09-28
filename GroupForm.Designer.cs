namespace UniversitySchedule
{
    partial class GroupForm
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
            this.groupNumberToAddTextBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.numberOfStudentsTextBox = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.addGroup = new System.Windows.Forms.Button();
            this.groupNumberToDeleteTextBox = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.deleteGroup = new System.Windows.Forms.Button();
            this.showGroups = new System.Windows.Forms.Button();
            this.groupsDataGridView = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.groupsDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // groupNumberToAddTextBox
            // 
            this.groupNumberToAddTextBox.Location = new System.Drawing.Point(76, 128);
            this.groupNumberToAddTextBox.Name = "groupNumberToAddTextBox";
            this.groupNumberToAddTextBox.Size = new System.Drawing.Size(98, 20);
            this.groupNumberToAddTextBox.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(73, 100);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(101, 15);
            this.label1.TabIndex = 2;
            this.label1.Text = "Номер группы";
            // 
            // numberOfStudentsTextBox
            // 
            this.numberOfStudentsTextBox.Location = new System.Drawing.Point(76, 214);
            this.numberOfStudentsTextBox.Name = "numberOfStudentsTextBox";
            this.numberOfStudentsTextBox.Size = new System.Drawing.Size(156, 20);
            this.numberOfStudentsTextBox.TabIndex = 5;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(73, 186);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(159, 15);
            this.label2.TabIndex = 4;
            this.label2.Text = "Количество студентов";
            // 
            // addGroup
            // 
            this.addGroup.Location = new System.Drawing.Point(94, 265);
            this.addGroup.Name = "addGroup";
            this.addGroup.Size = new System.Drawing.Size(123, 23);
            this.addGroup.TabIndex = 8;
            this.addGroup.Text = "Добавить группу";
            this.addGroup.UseVisualStyleBackColor = true;
            this.addGroup.Click += new System.EventHandler(this.AddGroup_Click);
            // 
            // groupNumberToDeleteTextBox
            // 
            this.groupNumberToDeleteTextBox.Location = new System.Drawing.Point(307, 214);
            this.groupNumberToDeleteTextBox.Name = "groupNumberToDeleteTextBox";
            this.groupNumberToDeleteTextBox.Size = new System.Drawing.Size(98, 20);
            this.groupNumberToDeleteTextBox.TabIndex = 10;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(304, 186);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(101, 15);
            this.label3.TabIndex = 9;
            this.label3.Text = "Номер группы";
            // 
            // deleteGroup
            // 
            this.deleteGroup.Location = new System.Drawing.Point(307, 265);
            this.deleteGroup.Name = "deleteGroup";
            this.deleteGroup.Size = new System.Drawing.Size(123, 23);
            this.deleteGroup.TabIndex = 11;
            this.deleteGroup.Text = "Удалить группу";
            this.deleteGroup.UseVisualStyleBackColor = true;
            this.deleteGroup.Click += new System.EventHandler(this.DeleteGroup_Click);
            // 
            // showGroups
            // 
            this.showGroups.Location = new System.Drawing.Point(603, 275);
            this.showGroups.Name = "showGroups";
            this.showGroups.Size = new System.Drawing.Size(123, 23);
            this.showGroups.TabIndex = 14;
            this.showGroups.Text = "Просмотр групп";
            this.showGroups.UseVisualStyleBackColor = true;
            this.showGroups.Click += new System.EventHandler(this.ShowGroups_Click);
            // 
            // groupsDataGridView
            // 
            this.groupsDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.groupsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.groupsDataGridView.Location = new System.Drawing.Point(533, 12);
            this.groupsDataGridView.Name = "groupsDataGridView";
            this.groupsDataGridView.Size = new System.Drawing.Size(255, 245);
            this.groupsDataGridView.TabIndex = 13;
            // 
            // GroupForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.showGroups);
            this.Controls.Add(this.groupsDataGridView);
            this.Controls.Add(this.deleteGroup);
            this.Controls.Add(this.groupNumberToDeleteTextBox);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.addGroup);
            this.Controls.Add(this.numberOfStudentsTextBox);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.groupNumberToAddTextBox);
            this.Controls.Add(this.label1);
            this.Name = "GroupForm";
            this.Text = "Группы";
            ((System.ComponentModel.ISupportInitialize)(this.groupsDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox groupNumberToAddTextBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox numberOfStudentsTextBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button addGroup;
        private System.Windows.Forms.TextBox groupNumberToDeleteTextBox;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button deleteGroup;
        private System.Windows.Forms.Button showGroups;
        private System.Windows.Forms.DataGridView groupsDataGridView;
    }
}