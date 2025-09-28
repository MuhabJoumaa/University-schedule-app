using Npgsql;
using System;
using System.Text;
using System.Windows.Forms;

namespace UniversitySchedule
{
    public partial class TeacherForm : Form
    {
        private DatabaseManager databaseManager;
        private readonly string addQuery = @"INSERT INTO Teacher (teacher_name, working_hours, lesson_types) VALUES (@teacherFullName, @workingHours, @lessonTypes);",
            addSubjectToTeacherQuery = @"INSERT INTO Teacher_Subject (teacher_name, subject_name) VALUES (@teacherFullName, @subjectName);",
            deleteQuery = @"DELETE FROM Teacher WHERE teacher_name = @teacherFullName;",
            showQuery = "SELECT * FROM Teacher;";
        public TeacherForm(DatabaseManager databaseManager)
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

        private void AddTeacher_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(this.teacherFullNameToAddTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, введите ФИО преподавателя.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrEmpty(this.numberOfWorkingHoursTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, введите количество рабочих часов.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int workingHours;
            if (!int.TryParse(this.numberOfWorkingHoursTextBox.Text, out workingHours) || workingHours <= 0)
            {
                MessageBox.Show("Пожалуйста, введите корректное количество рабочих часов.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (this.lessonTypesCheckedListBox.CheckedItems.Count == 0)
            {
                MessageBox.Show("Пожалуйста, выберите хотя бы один тип занятий (Лекции, Практики или ЛР).", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string teacherFullName = this.teacherFullNameToAddTextBox.Text;
            if (this.databaseManager.CheckIfRowExist("Teacher", "teacher_name", teacherFullName))
            {
                MessageBox.Show("Преподаватель уже существует.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string lessonTypes = this.GetSelectedItemsAsString(this.lessonTypesCheckedListBox).Trim();
            NpgsqlParameter[] addTeacherParameters = new NpgsqlParameter[]
            {
                new NpgsqlParameter("@teacherFullName", teacherFullName),
                new NpgsqlParameter("@workingHours", workingHours),
                new NpgsqlParameter("@lessonTypes", lessonTypes)
            };
            this.databaseManager.ExecuteQuery(this.addQuery, addTeacherParameters);
            MessageBox.Show("Преподаватель успешно добавлен.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void AddSubjectToTeacher_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(this.teacherFullNameToAddSubjectTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, введите ФИО преподавателя.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrEmpty(this.subjectNameTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, введите название предмета.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string teacherFullName = this.teacherFullNameToAddSubjectTextBox.Text;
            if (!this.databaseManager.CheckIfRowExist("Teacher", "teacher_name", teacherFullName))
            {
                MessageBox.Show("Преподаватель не найден.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string subjectName = this.subjectNameTextBox.Text;
            if (!this.databaseManager.CheckIfRowExist("Subject", "subject_name", subjectName))
            {
                MessageBox.Show("Предмет не найден.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (this.databaseManager.CheckIfRowExist("Teacher_Subject", "teacher_name", teacherFullName, "subject_name", subjectName))
            {
                MessageBox.Show("Этот предмет уже добавлен к этому преподавателю.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            NpgsqlParameter[] addSubjectToTeacherParameters = new NpgsqlParameter[]
            {
                new NpgsqlParameter("@teacherFullName", teacherFullName),
                new NpgsqlParameter("@subjectName", subjectName)
            };
            this.databaseManager.ExecuteQuery(this.addSubjectToTeacherQuery, addSubjectToTeacherParameters);
            MessageBox.Show("Предмет успешно добавлен к преподавателю.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void DeleteTeacher_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(this.teacherFullNameToDeleteTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, введите ФИО преподавателя.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string teacherFullName = this.teacherFullNameToDeleteTextBox.Text;
            if (this.databaseManager.CheckIfRowExist("Teacher", "teacher_name", teacherFullName))
            {
                NpgsqlParameter[] deleteTeacherParameters = new NpgsqlParameter[]
                {
                    new NpgsqlParameter("@teacherFullName", teacherFullName)
                };
                this.databaseManager.ExecuteQuery(this.deleteQuery, deleteTeacherParameters);
                MessageBox.Show("Преподаватель успешно удален.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Преподаватель не найден.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowTeachers_Click(object sender, EventArgs e)
        {
            this.databaseManager.LoadDataIntoDataGridView(this.teachersDataGridView, this.showQuery);
        }
    }
}
