using System.Data;
using Microsoft.Data.SqlClient;

namespace BSBD.DatabaseWorker.InsertDb
{
    internal class InsertAccount
    {
        public static int Insert(string name, decimal? amount, string note)
        {
            using var conn = new SqlConnection(AppSession.ConnectionString);
            using var cmd = new SqlCommand("dbo.AddAccount", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@User", SqlDbType.NVarChar, 255).Value = User.Login;
            cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 255).Value = name;
            cmd.Parameters.Add("@Amount", SqlDbType.Decimal).Value = (object)amount ?? DBNull.Value;
            cmd.Parameters.Add("@Note", SqlDbType.NVarChar, -1).Value = note ?? (object)DBNull.Value;

            conn.Open();
            return (int)cmd.ExecuteScalar();
        }
    }
}
