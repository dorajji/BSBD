using BSBD.DatabaseWorker;
using Microsoft.Data.SqlClient;

namespace BSBD.DatabaseWorker.UpdateDb
{
    internal class UpdateTask
    {
        public static void UpdateTaskName(int taskId, string newValue)
        {
            var parameters = new[]
            {
                new SqlParameter("@TaskID", taskId),
                new SqlParameter("@NewName", newValue ?? (object)DBNull.Value)
            };
            DynamicDatabaseHelper.ExecuteProcedure("dbo.UpdateTaskName", parameters);
        }

        public static void UpdateTaskDeadline(int taskId, DateTime newValue)
        {
            var parameters = new[]
            {
                new SqlParameter("@TaskID", taskId),
                new SqlParameter("@NewDeadline", System.Data.SqlDbType.Date)
            };
            parameters[1].Value = newValue;

            DynamicDatabaseHelper.ExecuteProcedure("dbo.UpdateTaskDeadline", parameters);
        }

        public static void UpdateTaskCompleteness(int taskId, string newValue)
        {
            var parameters = new[]
            {
                new SqlParameter("@TaskID", taskId),
                new SqlParameter("@NewCompleteness", newValue ?? (object)DBNull.Value)
            };

            DynamicDatabaseHelper.ExecuteProcedure("dbo.UpdateTaskCompleteness", parameters);
        }

        public static void UpdateTaskNote(int taskId, string newValue)
        {
            var parameters = new[]
            {
                new SqlParameter("@TaskID", taskId),
                new SqlParameter("@NewNote", newValue ?? (object)DBNull.Value)
            };

            DynamicDatabaseHelper.ExecuteProcedure("dbo.UpdateTaskNote", parameters);
        }
    }
}
