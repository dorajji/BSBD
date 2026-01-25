using BSBD.DatabaseWorker;
using Microsoft.Data.SqlClient;

namespace BSBD.DatabaseWorker.UpdateDb
{
    internal class UpdateGoal
    {
        public static void UpdateGoalName(int goalId, string newValue)
        {
            var parameters = new[]
            {
                new SqlParameter("@GoalID", goalId),
                new SqlParameter("@NewName", newValue ?? (object)DBNull.Value)
            };
            DynamicDatabaseHelper.ExecuteProcedure("dbo.UpdateGoalName", parameters);
        }

        public static void UpdateGoalDeadline(int goalId, DateTime newValue)
        {
            var parameters = new[]
            {
                new SqlParameter("@GoalID", goalId),
                new SqlParameter("@NewDeadline", System.Data.SqlDbType.Date)
            };
            parameters[1].Value = newValue;

            DynamicDatabaseHelper.ExecuteProcedure("dbo.UpdateGoalDeadline", parameters);
        }

        public static void UpdateGoalCompleteness(int goalId, string newValue)
        {
            var parameters = new[]
            {
                new SqlParameter("@GoalID", goalId),
                new SqlParameter("@NewCompleteness", newValue ?? (object)DBNull.Value)
            };

            DynamicDatabaseHelper.ExecuteProcedure("dbo.UpdateGoalCompleteness", parameters);
        }

        public static void UpdateGoalNote(int goalId, string newValue)
        {
            var parameters = new[]
            {
                new SqlParameter("@GoalID", goalId),
                new SqlParameter("@NewNote", newValue ?? (object)DBNull.Value)
            };

            DynamicDatabaseHelper.ExecuteProcedure("dbo.UpdateGoalNote", parameters);
        }
    }
}
