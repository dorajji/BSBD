using System.Data;
using Microsoft.Data.SqlClient;

namespace BSBD.DatabaseWorker.InsertDb
{
    internal class InsertOperation
    {
        public static int Insert(int accountId, DateTime date, decimal? amount, string category, string type, string note)
        {
            using var conn = new SqlConnection(AppSession.ConnectionString);
            using var cmd = new SqlCommand("dbo.AddOperation", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@AccountID", SqlDbType.Int).Value = accountId;
            cmd.Parameters.Add("@Date", SqlDbType.Date).Value = date;
            cmd.Parameters.Add("@Amount", SqlDbType.Decimal).Value = (object)amount ?? DBNull.Value;
            cmd.Parameters.Add("@Category", SqlDbType.NVarChar, 255).Value = category;
            cmd.Parameters.Add("@Type", SqlDbType.NVarChar, 255).Value = type;
            cmd.Parameters.Add("@Note", SqlDbType.NVarChar, -1).Value = note ?? (object)DBNull.Value;

            conn.Open();
            return (int)cmd.ExecuteScalar();
        }
    }
}
