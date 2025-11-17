using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;

namespace PatientManagmant
{
    public static class DatabaseHelper
    {
        private static string CS = "Data Source=.\\patientmanagement.db;Version=3;";

        public static void AddPatient(Patient patient)
        {
            using (var con = new SQLiteConnection(CS))
            {
                con.Execute("insert into Patient(FullName , PhoneNumber , PatientCode) values(@FullName, @PhoneNumber ,@PatientCode)", patient);
            }
        }
        public static List<Patient> GetPatients()
        {
            using (var con = new SQLiteConnection(CS))
            {
                return con.Query<Patient>("select * from Patient").ToList();
            }
        }
        public static void DeletePatient(string code)
        {
            using (var con = new SQLiteConnection(CS))
            {
                con.Execute("delete from Patient where PatientCode=@code", new {code});
            }
        }
    }
}
