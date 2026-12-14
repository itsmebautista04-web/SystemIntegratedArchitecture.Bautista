using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Text;

namespace EDP_FINAL_PROJECT
{
    public static class DbConfig
    {
        public static string ConnectionString { get; } =
            "Server=127.0.0.1;Port=3305;Database=edp_final_db;Uid=root;Pwd=;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(ConnectionString);
        }
    }
}
