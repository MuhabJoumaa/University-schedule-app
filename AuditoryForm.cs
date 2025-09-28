using Npgsql;
using System;
using System.Text;
using System.Windows.Forms;

namespace UniversitySchedule
{
    public partial class AuditoryForm : Form
    {
        private readonly DatabaseManager databaseManager;
        private readonly string addQuery = @"INSERT INTO Auditory (auditory_number, ""type"", subject_priority, priority_level) VALUES (@auditoryNumber, @type, @subjectPriority, @priorityLevel);",
            deleteQuery = @"DELETE FROM Auditory WHERE auditory_number = @auditoryNumber;",
            showQuery = "SELECT * FROM Auditory;";
        public AuditoryForm(DatabaseManager databaseManager)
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

        private void AddAuditory_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(this.auditoryNumberToAddTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, введите номер аудитории.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (this.auditoryTypeCheckedListBox.CheckedItems.Count == 0)
            {
                MessageBox.Show("Пожалуйста, выберите тип аудитории.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (this.auditoryTypeCheckedListBox.CheckedItems.Count > 1)
            {
                MessageBox.Show("Пожалуйста, выберите только один тип аудитории.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrEmpty(this.subjectPriorityTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, введите приоритет предмета.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrEmpty(this.priorityLevelTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, введите уровень приоритености.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int priorityLevel;
            if (!int.TryParse(this.priorityLevelTextBox.Text, out priorityLevel) || priorityLevel < 0)
            {
                MessageBox.Show("Пожалуйста, введите корректный уровень приоритености.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string auditoryNumber = this.auditoryNumberToAddTextBox.Text;
            if (this.databaseManager.CheckIfRowExist("Auditory", "auditory_number", auditoryNumber))
            {
                MessageBox.Show("Аудитория уже существует.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string auditoryType = this.GetSelectedItemsAsString(this.auditoryTypeCheckedListBox).Trim(),
                subjectPriority = this.subjectPriorityTextBox.Text;
            NpgsqlParameter[] addAuditoryParameters = new NpgsqlParameter[]
            {
                new NpgsqlParameter("@auditoryNumber", auditoryNumber),
                new NpgsqlParameter("@type", auditoryType),
                new NpgsqlParameter("@subjectPriority", subjectPriority),
                new NpgsqlParameter("@priorityLevel", priorityLevel)
            };
            this.databaseManager.ExecuteQuery(this.addQuery, addAuditoryParameters);
            MessageBox.Show("Аудитория успешно добавлена.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void DeleteAuditory_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(this.auditoryNumberToDeleteTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, введите номер аудитории.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string auditoryNumber = this.auditoryNumberToDeleteTextBox.Text;
            if (this.databaseManager.CheckIfRowExist("Auditory", "auditory_number", auditoryNumber))
            {
                NpgsqlParameter[] deleteAuditoryParameters = new NpgsqlParameter[]
                {
                    new NpgsqlParameter("@auditoryNumber", auditoryNumber)
                };
                this.databaseManager.ExecuteQuery(this.deleteQuery, deleteAuditoryParameters);
                MessageBox.Show("Аудитория успешно удалена.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Аудитория не найдена.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowAuditoriums_Click(object sender, EventArgs e)
        {
            this.databaseManager.LoadDataIntoDataGridView(this.auditoriumsDataGridView, this.showQuery);
        }
    }
}
