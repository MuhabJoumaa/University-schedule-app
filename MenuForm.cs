using System;
using System.Windows.Forms;

namespace UniversitySchedule
{
    public partial class MenuForm : Form
    {
        private readonly DatabaseManager databaseManager;
        private readonly string connectionString = "Server=isilo.db.elephantsql.com;Port=5432;User Id=rworixmz;Password=SdNfTGzyyj2KKRZ7rGNNdRAu0bpDfuuL;Database=rworixmz";
        public MenuForm()
        {
            InitializeComponent();
            this.databaseManager = new DatabaseManager();
            this.databaseManager.Connect(this.connectionString);
        }

        private void Teachers_Click(object sender, EventArgs e)
        {
            TeacherForm teacherForm = new TeacherForm(this.databaseManager);
            teacherForm.Show();
        }

        private void Groups_Click(object sender, EventArgs e)
        {
            GroupForm groupForm = new GroupForm(this.databaseManager);
            groupForm.Show();
        }

        private void Auditoriums_Click(object sender, EventArgs e)
        {
            AuditoryForm auditoryForm = new AuditoryForm(this.databaseManager);
            auditoryForm.Show();
        }

        private void Subjects_Click(object sender, EventArgs e)
        {
            SubjectForm subjectForm = new SubjectForm(this.databaseManager);
            subjectForm.Show();
        }

        private void CreateSchedule_Click(object sender, EventArgs e)
        {
            ScheduleForm scheduleForm = new ScheduleForm(this.databaseManager);
            scheduleForm.Show();
        }

        private void MenuForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.databaseManager.CloseConnection();
        }

        private void MenuForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
