using System.Data;
using Microsoft.Data.SqlClient;

namespace BSBD.DatabaseWorker.InsertDb
{
    internal class InsertTask
    {
        public static int Insert(int goalId, string name, DateTime deadline, string completeness, string note)
        {
            using var conn = new SqlConnection(AppSession.ConnectionString);
            using var cmd = new SqlCommand("dbo.AddTask", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@GoalID", SqlDbType.Int).Value = goalId;
            cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 255).Value = name;
            cmd.Parameters.Add("@Deadline", SqlDbType.Date).Value = deadline;
            cmd.Parameters.Add("@Completeness", SqlDbType.NVarChar, 50).Value = completeness ?? (object)DBNull.Value;
            cmd.Parameters.Add("@Note", SqlDbType.NVarChar, -1).Value = note ?? (object)DBNull.Value;

            conn.Open();
            return (int)cmd.ExecuteScalar();
        }
    }
}
