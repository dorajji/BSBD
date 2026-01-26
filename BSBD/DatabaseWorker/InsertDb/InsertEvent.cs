using System.Data;
using Microsoft.Data.SqlClient;

namespace BSBD.DatabaseWorker.InsertDb
{
    internal class InsertEvent
    {
        public static int Insert(string name, DateTime date, TimeSpan? time, string location, string note)
        {
            using var conn = new SqlConnection(AppSession.ConnectionString);
            using var cmd = new SqlCommand("dbo.AddEvent", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@User", SqlDbType.NVarChar, 255).Value = User.Login;
            cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 255).Value = name;
            cmd.Parameters.Add("@Date", SqlDbType.Date).Value = date;
            cmd.Parameters.Add("@Time", SqlDbType.Time).Value = (object)time ?? DBNull.Value;
            cmd.Parameters.Add("@Location", SqlDbType.NVarChar, 255).Value = location;
            cmd.Parameters.Add("@Note", SqlDbType.NVarChar, -1).Value = note ?? (object)DBNull.Value;

            conn.Open();
            return (int)cmd.ExecuteScalar();
        }
    }
}
