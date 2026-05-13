using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoLinguagem2026_1.DAO
{
    public class ConnectionSQL
    {
        private static string connectionSTRING = "Server=localhost\\SQLEXPRESS;Database=Locadora;Integrated Security=True;Encrypt=No";
        public SqlConnection conn = new SqlConnection(connectionSTRING);

        public SqlCommand MountQuery(string query)
        {
            conn.Open();
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = query;
            conn.Close();
            return cmd;
        }

        public SqlDataAdapter MountQueryDataTable(string query)
        {
            conn.Open();
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = query;
            SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd.CommandText, conn);
            conn.Close();
            return dataAdapter;
        }
    }
}
