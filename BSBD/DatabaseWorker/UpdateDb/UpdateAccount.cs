using BSBD.DatabaseWorker;
using Microsoft.Data.SqlClient;

namespace BSBD.DatabaseWorker.UpdateDb
{
    internal class UpdateAccount
    {
        public static void UpdateAccountName(int accountId, string newValue)
        {
            var parameters = new[]
            {
                new SqlParameter("@AccountID", accountId),
                new SqlParameter("@NewName", newValue ?? (object)DBNull.Value)
            };
            DynamicDatabaseHelper.ExecuteProcedure("dbo.UpdateAccountName", parameters);
        }

        public static void UpdateAccountAmount(int accountId, decimal newValue)
        {
            var parameters = new[]
            {
                new SqlParameter("@AccountID", accountId),
                new SqlParameter("@NewAmount", newValue)
            };

            DynamicDatabaseHelper.ExecuteProcedure("dbo.UpdateAccountAmount", parameters);
        }

        public static void UpdateAccountNote(int accountId, string newValue)
        {
            var parameters = new[]
            {
                new SqlParameter("@AccountID", accountId),
                new SqlParameter("@NewNote", newValue ?? (object)DBNull.Value)
            };

            DynamicDatabaseHelper.ExecuteProcedure("dbo.UpdateAccountNote", parameters);
        }
    }
}
