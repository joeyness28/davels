using davels.Interface;
using davels.models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Text;
using davels.datacon;
namespace davels.repository
{
    public class PatientRepository : IPatientRepository
    {
        private readonly DbConnection _db;

        public PatientRepository()
        {
            _db = new DbConnection();
        }

        public void Add(Patient p)
        {
            using var conn = _db.GetConnection();
            conn.Open();

            string query = @"INSERT INTO patient (Name, Age, Gender, Diagnosis, ContactNo, Address)
                             VALUES (@Name, @Age, @Gender, @Diagnosis, @ContactNo, @Address)";

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Name", p.Name);
            cmd.Parameters.AddWithValue("@Age", p.Age);
            cmd.Parameters.AddWithValue("@Gender", p.Gender);
            cmd.Parameters.AddWithValue("@Diagnosis", p.Diagnosis);
            cmd.Parameters.AddWithValue("@ContactNo", p.ContactNo);
            cmd.Parameters.AddWithValue("@Address", p.Address);

            cmd.ExecuteNonQuery();
        }

        public void Update(Patient p)
        {
            using var conn = _db.GetConnection();
            conn.Open();

            string query = @"UPDATE patient SET
                                Name=@Name, Age=@Age, Gender=@Gender,
                                Diagnosis=@Diagnosis, ContactNo=@ContactNo, Address=@Address
                             WHERE PatientID=@Id";

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", p.PatientID);
            cmd.Parameters.AddWithValue("@Name", p.Name);
            cmd.Parameters.AddWithValue("@Age", p.Age);
            cmd.Parameters.AddWithValue("@Gender", p.Gender);
            cmd.Parameters.AddWithValue("@Diagnosis", p.Diagnosis);
            cmd.Parameters.AddWithValue("@ContactNo", p.ContactNo);
            cmd.Parameters.AddWithValue("@Address", p.Address);

            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var conn = _db.GetConnection();
            conn.Open();

            string query = "DELETE FROM patient WHERE PatientID=@Id";

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);

            cmd.ExecuteNonQuery();
        }

        public List<Patient> GetAll()
        {
            List<Patient> list = new();

            using var conn = _db.GetConnection();
            conn.Open();

            string query = "SELECT * FROM patient";

            using var cmd = new MySqlCommand(query, conn);
            using var dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                list.Add(new Patient
                {
                    PatientID = dr.GetInt32("PatientID"),
                    Name = dr.GetString("Name"),
                    Age = dr.GetInt32("Age"),
                    Gender = dr.GetString("Gender"),
                    Diagnosis = dr.GetString("Diagnosis"),
                    ContactNo = dr.GetString("ContactNo"),
                    Address = dr.GetString("Address")
                });
            }

            return list;
        }
    }
}
