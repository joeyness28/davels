using System;
using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;
namespace davels.datacon
{
    public class DbConnection
    {
        private readonly string connectionString =
            "Server=localhost;Database=hospital_db;Uid=root;Pwd=0000a;";

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}
