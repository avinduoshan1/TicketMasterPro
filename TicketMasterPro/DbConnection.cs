using MySql.Data.MySqlClient;
using System.Data;

namespace TicketMasterPro
{
    class DbConnection
    {
        
        private string connectionString = "Server=localhost; Database=TicketMasterPro; Uid=root; Pwd=;";

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        
        public DataTable GetData(string query)
        {
            MySqlConnection con = GetConnection();
            MySqlCommand cmd = new MySqlCommand(query, con);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        
        public void ExecuteQuery(string query)
        {
            MySqlConnection con = GetConnection();
            MySqlCommand cmd = new MySqlCommand(query, con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }
    }
}