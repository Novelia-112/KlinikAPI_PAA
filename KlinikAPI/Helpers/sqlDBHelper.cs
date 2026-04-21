using Npgsql;
using System.Data;

namespace KlinikAPI.Helpers
{
    public class sqlDBHelper
    {
        private NpgsqlConnection _connection;
        private string _constr;

        public sqlDBHelper(string pCOnstr)
        {
            _constr = pCOnstr;
            _connection = new NpgsqlConnection(_constr);
        }

        public NpgsqlCommand getCommand(string query)
        {
            _connection.Open();
            NpgsqlCommand cmd = new NpgsqlCommand();
            cmd.Connection = _connection;
            cmd.CommandText = query;
            cmd.CommandType = CommandType.Text;
            return cmd;
        }

        public NpgsqlCommand getCommandWithParams(string query)
        {
            _connection.Open();
            NpgsqlCommand cmd = new NpgsqlCommand(query, _connection);
            return cmd;
        }

        public void closeConnection()
        {
            if (_connection.State == System.Data.ConnectionState.Open)
                _connection.Close();
        }
    }
}