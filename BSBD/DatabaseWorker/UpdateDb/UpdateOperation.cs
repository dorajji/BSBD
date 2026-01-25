using BSBD.DatabaseWorker;
using Microsoft.Data.SqlClient;

namespace BSBD.DatabaseWorker.UpdateDb
{
    internal class UpdateOperation
    {
        public static void UpdateOperationType(int operationId, string newValue)
        {
            var parameters = new[]
            {
                new SqlParameter("@OperationID", operationId),
                new SqlParameter("@NewType", newValue ?? (object)DBNull.Value)
            };
            DynamicDatabaseHelper.ExecuteProcedure("dbo.UpdateOperationType", parameters);
        }

        public static void UpdateOperationDate(int operationId, DateTime newValue)
        {
            var parameters = new[]
            {
                new SqlParameter("@OperationID", operationId),
                new SqlParameter("@NewDate", System.Data.SqlDbType.Date)
            };
            parameters[1].Value = newValue;

            DynamicDatabaseHelper.ExecuteProcedure("dbo.UpdateOperationDate", parameters);
        }

        public static void UpdateOperationAmount(int operationId, decimal newValue)
        {
            var parameters = new[]
            {
                new SqlParameter("@OperationID", operationId),
                new SqlParameter("@NewAmount", newValue)
            };

            DynamicDatabaseHelper.ExecuteProcedure("dbo.UpdateOperationAmount", parameters);
        }

        public static void UpdateOperationCategory(int operationId, string newValue)
        {
            var parameters = new[]
            {
                new SqlParameter("@OperationID", operationId),
                new SqlParameter("@NewCategory", newValue ?? (object)DBNull.Value)
            };

            DynamicDatabaseHelper.ExecuteProcedure("dbo.UpdateOperationCategory", parameters);
        }

        public static void UpdateOperationNote(int operationId, string newValue)
        {
            var parameters = new[]
            {
                new SqlParameter("@OperationID", operationId),
                new SqlParameter("@NewNote", newValue ?? (object)DBNull.Value)
            };

            DynamicDatabaseHelper.ExecuteProcedure("dbo.UpdateOperationNote", parameters);
        }
    }
}
