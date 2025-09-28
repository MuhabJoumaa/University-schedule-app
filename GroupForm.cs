using Npgsql;
using System;
using System.Windows.Forms;

namespace UniversitySchedule
{
    public partial class GroupForm : Form
    {
        private readonly DatabaseManager databaseManager;
        private readonly string addQuery = @"INSERT INTO ""Group"" (group_number , number_of_students) VALUES (@groupNumber, @numberOfStudents);",
            deleteQuery = @"DELETE FROM ""Group"" WHERE group_number = @groupNumber;",
            showQuery = "SELECT * FROM \"Group\";";
        public GroupForm(DatabaseManager databaseManager)
        {
            InitializeComponent();
            this.databaseManager = databaseManager;
        }

        private void AddGroup_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(this.groupNumberToAddTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, введите номер группы.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrEmpty(this.numberOfStudentsTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, введите количество студентов.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int numberOfStudents;
            if (!int.TryParse(this.numberOfStudentsTextBox.Text, out numberOfStudents) || numberOfStudents <= 0)
            {
                MessageBox.Show("Пожалуйста, введите корректное количество студентов.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string groupNumber = this.groupNumberToAddTextBox.Text;
            if (this.databaseManager.CheckIfRowExist("\"Group\"", "group_number", groupNumber))
            {
                MessageBox.Show("Группа уже существует.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            NpgsqlParameter[] addGroupParameters = new NpgsqlParameter[]
            {
                new NpgsqlParameter("@groupNumber", groupNumber),
                new NpgsqlParameter("@numberOfStudents", numberOfStudents)
            };
            this.databaseManager.ExecuteQuery(this.addQuery, addGroupParameters);
            MessageBox.Show("Группа успешно добавлена.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void DeleteGroup_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(this.groupNumberToDeleteTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, введите номер группы.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string groupNumber = this.groupNumberToDeleteTextBox.Text;
            if (this.databaseManager.CheckIfRowExist("\"Group\"", "group_number", groupNumber))
            {
                NpgsqlParameter[] deleteGroupParameters = new NpgsqlParameter[]
                {
                    new NpgsqlParameter("@groupNumber", groupNumber)
                };
                this.databaseManager.ExecuteQuery(this.deleteQuery, deleteGroupParameters);
                MessageBox.Show("Группа успешно удалена.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Группа не найдена.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowGroups_Click(object sender, EventArgs e)
        {
            this.databaseManager.LoadDataIntoDataGridView(this.groupsDataGridView, this.showQuery);
        }
    }
}
