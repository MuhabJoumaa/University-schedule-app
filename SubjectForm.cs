using Npgsql;
using System;
using System.Text;
using System.Windows.Forms;

namespace UniversitySchedule
{
    public partial class SubjectForm : Form
    {
        private readonly DatabaseManager databaseManager;
        private readonly string addQuery = @"INSERT INTO Subject (subject_name, number_of_lectures, number_of_practices, number_of_labs, grade_type, time_priority) VALUES (@subjectName, @numberOfLectures, @numberOfPractices, @numberOfLabs, @gradeType, @timePriority);",
            addSubjectToGroupQuery = @"INSERT INTO Subject_Group (subject_name, group_number) VALUES (@subjectName, @groupNumber);",
            deleteQuery = @"DELETE FROM Subject WHERE subject_name = @subjectName;",
            showQuery = "SELECT * FROM Subject;";
        public SubjectForm(DatabaseManager databaseManager)
        {
            InitializeComponent();
            this.databaseManager = databaseManager;
        }

        private string GetSelectedItemsAsString(CheckedListBox checkedListBox)
        {
            StringBuilder selectedItems = new StringBuilder();
            for (int i = 0; i < checkedListBox.CheckedItems.Count; i++)
            {
                if (i > 0 && i < checkedListBox.CheckedItems.Count)
                {
                    selectedItems.Append(", ");
                }
                selectedItems.Append(checkedListBox.CheckedItems[i].ToString());
            }
            return selectedItems.ToString();
        }

        private void AddSubject_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(this.subjectNameToAddTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, введите название предмета.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrEmpty(this.groupNumberTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, введите номер группы.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrEmpty(this.numberOfLecturesTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, введите количество лекций.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int numberOfLectures;
            if (!int.TryParse(this.numberOfLecturesTextBox.Text, out numberOfLectures) || numberOfLectures <= 0)
            {
                MessageBox.Show("Пожалуйста, введите корректное количество лекций.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrEmpty(this.numberOfPracticesTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, введите количество практик.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int numberOfPractices;
            if (!int.TryParse(this.numberOfPracticesTextBox.Text, out numberOfPractices) || numberOfPractices <= 0)
            {
                MessageBox.Show("Пожалуйста, введите корректное количество практик.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrEmpty(this.numberOfLWTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, введите количество ЛР.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int numberOfLabs;
            if (!int.TryParse(this.numberOfLWTextBox.Text, out numberOfLabs) || numberOfLabs <= 0)
            {
                MessageBox.Show("Пожалуйста, введите корректное количество ЛР.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (this.gradeTypeCheckedListBox.CheckedItems.Count == 0)
            {
                MessageBox.Show("Пожалуйста, выберите тип оценки (зачёт, экзамен или оба).", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (this.timePriorityCheckedListBox.CheckedItems.Count == 0)
            {
                MessageBox.Show("Пожалуйста, выберите хотя бы одну пару.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string groupNumber = this.groupNumberTextBox.Text;
            if (!this.databaseManager.CheckIfRowExist("\"Group\"", "group_number", groupNumber))
            {
                MessageBox.Show("Группа не найдена.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string subjectName = this.subjectNameToAddTextBox.Text;
            if (this.databaseManager.CheckIfRowExist("Subject_Group", "subject_name", subjectName, "group_number", groupNumber))
            {
                MessageBox.Show($"Предмет уже существует для группы {groupNumber}.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!this.databaseManager.CheckIfRowExist("Subject", "subject_name", subjectName))
            {
                string gradeType = this.GetSelectedItemsAsString(this.gradeTypeCheckedListBox).Trim(),
                timePriority = this.GetSelectedItemsAsString(this.timePriorityCheckedListBox).Trim();
                NpgsqlParameter[] addSubjectParameters = new NpgsqlParameter[]
                {
                    new NpgsqlParameter("@subjectName", subjectName),
                    new NpgsqlParameter("@numberOfLectures", numberOfLectures),
                    new NpgsqlParameter("@numberOfPractices", numberOfPractices),
                    new NpgsqlParameter("@numberOfLabs", numberOfLabs),
                    new NpgsqlParameter("@gradeType", (gradeType.Split(',').Length == 2) ? "Зачёт и экзамен" : ((gradeType.Split(',')[0] == "Зачёт") ? "Зачёт" : "Экзамен")),
                    new NpgsqlParameter("@timePriority", timePriority)
                };
                this.databaseManager.ExecuteQuery(this.addQuery, addSubjectParameters);
            }
            NpgsqlParameter[] addSubjectToGroupParameters = new NpgsqlParameter[]
            {
                new NpgsqlParameter("@subjectName", subjectName),
                new NpgsqlParameter("@groupNumber", groupNumber)
            };
            this.databaseManager.ExecuteQuery(this.addSubjectToGroupQuery, addSubjectToGroupParameters);
            MessageBox.Show("Предмет успешно добавлен.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void DeleteSubject_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(this.subjectNameToDeleteTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, введите название предмета.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string subjectName = this.subjectNameToDeleteTextBox.Text;
            if (this.databaseManager.CheckIfRowExist("Subject", "subject_name", subjectName))
            {
                NpgsqlParameter[] deleteSubjectParameters = new NpgsqlParameter[]
                {
                    new NpgsqlParameter("@subjectName", subjectName)
                };
                this.databaseManager.ExecuteQuery(this.deleteQuery, deleteSubjectParameters);
                MessageBox.Show("Предмет успешно удален.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Предмет не найден.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowSubjects_Click(object sender, EventArgs e)
        {
            this.databaseManager.LoadDataIntoDataGridView(this.subjectsDataGridView, this.showQuery);
        }
    }
}
