using Microsoft.Data.SqlClient;
using BSBD.DatabaseWorker;

namespace BSBD.DatabaseWorker
{
    internal class UserService
    {
        public static string GetUserEmail(string userName)
        {
            using var connection = new SqlConnection(AppSession.ConnectionString);
            connection.Open();

            using var cmd = new SqlCommand("SELECT dbo.GetUserEmail(@UserName)", connection);
            cmd.Parameters.AddWithValue("@UserName", userName);

            var result = cmd.ExecuteScalar();

            if (result == null || result == DBNull.Value)
                return string.Empty; // или throw new InvalidOperationException("Пользователь не найден");

            return result.ToString();
        }

        public static string GetUserPassword(string userName)
        {
            using var connection = new SqlConnection(AppSession.ConnectionString);
            connection.Open();

            using var cmd = new SqlCommand("SELECT dbo.GetUserPassword(@UserName)", connection);
            cmd.Parameters.AddWithValue("@UserName", userName);

            var result = cmd.ExecuteScalar();

            if (result == null || result == DBNull.Value)
                return string.Empty; // или throw new InvalidOperationException("Пользователь не найден");

            return result.ToString();
        }

        public static string GetUserAccountLevel(string userName)
        {
            using var connection = new SqlConnection(AppSession.ConnectionString);
            connection.Open();

            using var cmd = new SqlCommand("SELECT dbo.GetUserAccountLevel(@UserName)", connection);
            cmd.Parameters.AddWithValue("@UserName", userName);

            var result = cmd.ExecuteScalar();

            if (result == null || result == DBNull.Value)
                return string.Empty; // или throw new InvalidOperationException("Пользователь не найден");

            return result.ToString();
        }

        public static void UpdateLogin(string oldLogin, string newLogin)
        {
            var parameters = new[]
            {
            new SqlParameter("@OldLogin", System.Data.SqlDbType.NVarChar, 255) { Value = oldLogin ?? (object)DBNull.Value },
            new SqlParameter("@NewLogin", System.Data.SqlDbType.NVarChar, 255) { Value = newLogin ?? (object)DBNull.Value }
            };

            DynamicDatabaseHelper.ExecuteProcedure("dbo.UpdateUserLogin", parameters);
        }

        public static void UpdateEmail(string login, string newEmail)
        {
            var parameters = new[]
            {
                new SqlParameter("@Login", System.Data.SqlDbType.NVarChar, 255) { Value = login ?? (object)DBNull.Value },
                new SqlParameter("@NewEmail", System.Data.SqlDbType.NVarChar, 255) { Value = newEmail ?? (object)DBNull.Value }
            };

            DynamicDatabaseHelper.ExecuteProcedure("dbo.UpdateUserEmail", parameters);
        }

        public static void UpdatePassword(string login, string oldPassword, string newPassword)
        {
            var parameters = new[]
            {
            new SqlParameter("@Login", System.Data.SqlDbType.NVarChar, 255) { Value = login ?? (object)DBNull.Value },
            new SqlParameter("@OldPassword", System.Data.SqlDbType.NVarChar, 255) { Value = oldPassword ?? (object)DBNull.Value },
            new SqlParameter("@NewPassword", System.Data.SqlDbType.NVarChar, 255) { Value = newPassword ?? (object)DBNull.Value }
        };
            DynamicDatabaseHelper.ExecuteProcedure("dbo.UpdateUserPassword", parameters);
        }

        public static void UpdateLevel(string login, string newLevel)
        {
            var parameters = new[]
            {
            new SqlParameter("@Login", System.Data.SqlDbType.NVarChar, 255) { Value = login ?? (object)DBNull.Value },
            new SqlParameter("@NewLevel", System.Data.SqlDbType.NVarChar, 50) { Value = newLevel ?? (object)DBNull.Value }
        };
            DynamicDatabaseHelper.ExecuteProcedure("dbo.UpdateUserAccountLevel", parameters);
        }
    }
}
