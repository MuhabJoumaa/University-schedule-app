using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace UniversitySchedule
{
    public class DatabaseManager
    {
        private NpgsqlConnection connection;
        public void Connect(string connectionString)
        {
            this.connection = new NpgsqlConnection(connectionString);
            this.connection.Open();
        }

        public void ExecuteQuery(string query, NpgsqlParameter[] parameters)
        {
            using (NpgsqlCommand command = new NpgsqlCommand(query, this.connection))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    command.Parameters.AddRange(parameters);
                }
                command.ExecuteNonQuery();
            }
        }

        public List<string> RetrieveAuditoriums()
        {
            List<string> auditoryData = new List<string>();
            using (NpgsqlCommand command = new NpgsqlCommand("SELECT * FROM Auditory;", this.connection))
            {
                using (NpgsqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string auditoryNumber = reader.GetString(0);
                        string type = reader.GetString(1);
                        string subjectPriority = reader.GetString(2);
                        int priorityLevel = reader.GetInt32(3);
                        auditoryData.Add($"{auditoryNumber}; {type}; {subjectPriority}; {priorityLevel}");
                    }
                }
            }
            return auditoryData;
        }

        public List<string> RetrieveSubjects()
        {
            List<string> subjectData = new List<string>();
            using (NpgsqlCommand command = new NpgsqlCommand("SELECT * FROM Subject;", this.connection))
            {
                using (NpgsqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string subjectName = reader.GetString(0);
                        int numberOfLectures = reader.GetInt32(1);
                        int numberOfPractices = reader.GetInt32(2);
                        int numberOfLabs = reader.GetInt32(3);
                        string gradeType = reader.GetString(4);
                        string timePriority = reader.GetString(5);
                        subjectData.Add($"{subjectName}; {numberOfLectures}; {numberOfPractices}; {numberOfLabs}; {gradeType}; {timePriority}");
                    }
                }
            }
            return subjectData;
        }

        public List<string> RetrieveTeachers()
        {
            List<string> teacherData = new List<string>();
            using (NpgsqlCommand command = new NpgsqlCommand("SELECT * FROM Teacher;", this.connection))
            {
                using (NpgsqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string teacherName = reader.GetString(0);
                        int workingHours = reader.GetInt32(1);
                        string pairTypes = reader.GetString(2);
                        teacherData.Add($"{teacherName}; {workingHours}; {pairTypes}");
                    }
                }
            }
            return teacherData;
        }

        public Dictionary<string, List<string>> RetrieveSubjectGroupAssociations()
        {
            Dictionary<string, List<string>> subjectGroupMap = new Dictionary<string, List<string>>();
            using (NpgsqlCommand command = new NpgsqlCommand("SELECT * FROM Subject_Group;", this.connection))
            {
                using (NpgsqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string subjectName = reader.GetString(0);
                        string groupNumber = reader.GetString(1);
                        if (!subjectGroupMap.ContainsKey(subjectName))
                        {
                            subjectGroupMap[subjectName] = new List<string>();
                        }
                        subjectGroupMap[subjectName].Add(groupNumber);
                    }
                }
            }
            return subjectGroupMap;
        }

        public Dictionary<string, List<string>> RetrieveTeacherSubjectAssociations()
        {
            Dictionary<string, List<string>> teacherSubjectMap = new Dictionary<string, List<string>>();
            using (NpgsqlCommand command = new NpgsqlCommand("SELECT * FROM Teacher_Subject", this.connection))
            {
                using (NpgsqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string teacher = reader.GetString(0);
                        string subject = reader.GetString(1);
                        if (!teacherSubjectMap.ContainsKey(teacher))
                        {
                            teacherSubjectMap[teacher] = new List<string>();
                        }
                        teacherSubjectMap[teacher].Add(subject);
                    }
                }
            }
            return teacherSubjectMap;
        }

        public int GetSubjectPairNumber(string subjectName)
        {
            using (NpgsqlCommand command = new NpgsqlCommand("SELECT time_priority FROM Subject WHERE subject_name = @subjectName;", this.connection))
            {
                command.Parameters.AddWithValue("@subjectName", subjectName);
                int pairNumber = (command.ExecuteScalar().ToString().Split(',')[0])[0] - '0';
                return pairNumber;
            }
        }

        public void LoadDataIntoDataGridView(DataGridView dataGridView, string query)
        {
            using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(query, this.connection))
            {
                DataSet dataSet = new DataSet();
                adapter.Fill(dataSet);
                dataGridView.DataSource = dataSet.Tables[0];
            }
        }

        public bool CheckIfRowExist(string table, string pk_column, string value)
        {
            using (NpgsqlCommand command = new NpgsqlCommand($"SELECT COUNT(*) FROM {table} WHERE {pk_column} = @value;", this.connection))
            {
                command.Parameters.AddWithValue("@value", value);
                int rowCount = Convert.ToInt32(command.ExecuteScalar());
                return rowCount > 0;
            }
        }

        public bool CheckIfRowExist(string table, string fk_column1, string value1, string fk_column2, string value2)
        {
            using (NpgsqlCommand command = new NpgsqlCommand($"SELECT COUNT(*) FROM {table} WHERE {fk_column1} = @value1 AND {fk_column2} = @value2;", this.connection))
            {
                command.Parameters.AddWithValue("@value1", value1);
                command.Parameters.AddWithValue("@value2", value2);
                int rowCount = Convert.ToInt32(command.ExecuteScalar());
                return rowCount > 0;
            }
        }

        public void CloseConnection()
        {
            this.connection.Close();
            this.connection.Dispose();
        }
    }
}
