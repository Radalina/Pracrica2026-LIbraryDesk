using MySql.Data.MySqlClient;
using System;

namespace Library.Data
{
    public class DbConnection
    {
        // Varianta corectă fără SslMode
        private string connectionString = "Server=localhost;Database=libraryapp;Uid=root;Pwd=Ra230428;AllowPublicKeyRetrieval=True;";

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}