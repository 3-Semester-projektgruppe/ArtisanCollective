using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using IConfiguration = Microsoft.Extensions.Configuration.IConfiguration;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Data.SqlClient;
public class TryConnect{

        private SqlConnection? conn;

        public List<ConnectionState>? TryConnection(IConfiguration config) {
            List<ConnectionState>? connStates = null;

            string? connectionString = config.GetConnectionString("ConnectMsSqlString");
            //string? connectionString = config["ConnectMsSqlStringEnv"]?.ToString();

            conn = new SqlConnection(connectionString);
            if (conn != null) {
                conn.Open();
                ConnectionState connState1 = conn.State;
                conn.Close();
                ConnectionState connState2 = conn.State;
                connStates = new List<ConnectionState>() {
                    connState1, connState2
                };
            }
            return connStates;
        }

}
