using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Xml.Linq;

namespace UniversitySchedule
{
    public partial class ScheduleForm : Form
    {
        private DatabaseManager databaseManager;
        private readonly string[] days = { "Понедельник", "Вторник", "Среда", "Четверг", "Пятница" };
        private readonly Random random = new Random();
        private List<string> auditoriums, teachers;
        private Dictionary<string, List<string>> subjectGroupMap, teacherSubjectMap;
        public ScheduleForm(DatabaseManager databaseManager)
        {
            InitializeComponent();
            this.databaseManager = databaseManager;
        }

        private string GetRandomElement(List<string> list)
        {
            return list[this.random.Next(list.Count)];
        }

        private void GenerateSchedule()
        {
            this.scheduleDataGridView.Columns.Add("DayColumn", "День");
            this.scheduleDataGridView.Columns.Add("PairColumn", "Пара");
            this.scheduleDataGridView.Columns.Add("SubjectColumn", "Предмет");
            this.scheduleDataGridView.Columns.Add("TeacherColumn", "Преподаватель");
            this.scheduleDataGridView.Columns.Add("GroupColumn", "Группа");
            this.scheduleDataGridView.Columns.Add("AuditoryColumn", "Аудитория");
            foreach (string day in this.days)
            {
                int numberOfPairs = this.random.Next(5);
                for (int i = 0; i < numberOfPairs; i++)
                {
                    string auditory = this.GetRandomElement(this.auditoriums),
                        teacherFullName = this.GetRandomElement(this.teachers).Split(';')[0],
                        subjectName = this.GetRandomElement(this.teacherSubjectMap[teacherFullName]).Split(';')[0],
                        groupNumber = this.GetRandomElement(this.subjectGroupMap[subjectName]);
                    this.scheduleDataGridView.Rows.Add(day, $"{i + 1} пара", subjectName, teacherFullName, groupNumber, "Номер аудитории: " + auditory);
                }
            }
        }

        private void ScheduleForm_Load(object sender, EventArgs e)
        {
            this.auditoriums = this.databaseManager.RetrieveAuditoriums();
            this.teachers = this.databaseManager.RetrieveTeachers();
            this.subjectGroupMap = this.databaseManager.RetrieveSubjectGroupAssociations();
            this.teacherSubjectMap = this.databaseManager.RetrieveTeacherSubjectAssociations();
            this.GenerateSchedule();
        }
    }
}
