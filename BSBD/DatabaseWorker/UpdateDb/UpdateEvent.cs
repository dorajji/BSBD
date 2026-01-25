using BSBD.DatabaseWorker;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;

namespace BSBD.DatabaseWorker.UpdateDb
{
    internal class UpdateEvent
    {
        public static void UpdateEventName(int eventId, string newValue)
        {
            var parameters = new[]
            {
                new SqlParameter("@EventID", eventId),
                new SqlParameter("@NewName", newValue ?? (object)DBNull.Value)
            };
            DynamicDatabaseHelper.ExecuteProcedure("dbo.UpdateEventName", parameters);
        }
        public static void UpdateEventDate(int eventId, DateTime newValue)
        {
            var parameters = new[]
            {
                new SqlParameter("@EventID", eventId),
                new SqlParameter("@NewDate", System.Data.SqlDbType.Date)
            };
            parameters[1].Value = newValue;

            DynamicDatabaseHelper.ExecuteProcedure("dbo.UpdateEventDate", parameters);
        }
        public static void UpdateEventTime(int eventId, TimeSpan newValue)
        {
            var parameters = new[]
            {
                new SqlParameter("@EventID", eventId),
                new SqlParameter("@NewTime", (TimeSpan)newValue)
            };

            DynamicDatabaseHelper.ExecuteProcedure("dbo.UpdateEventTime", parameters);
        }
        public static void UpdateEventLocation(int eventId, string newValue)
        {
            var parameters = new[]
            {
                new SqlParameter("@EventID", eventId),
                new SqlParameter("@NewLocation", newValue ?? (object)DBNull.Value)
            };

            DynamicDatabaseHelper.ExecuteProcedure("dbo.UpdateEventLocation", parameters);
        }
        public static void UpdateEventNote(int eventId, string newValue)
        {
            var parameters = new[]
            {
                new SqlParameter("@EventID", eventId),
                new SqlParameter("@NewNote", newValue ?? (object)DBNull.Value)
            };

            DynamicDatabaseHelper.ExecuteProcedure("dbo.UpdateEventNote", parameters);
        }
    }
}
