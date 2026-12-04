using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Shoes
{
    internal static class ActionJournal
    {
        public static void EnsureTable(SqlConnection conn)
        {
            const string ddl =
                "IF OBJECT_ID(N'dbo.ActionJournal', N'U') IS NULL " +
                "BEGIN " +
                "    CREATE TABLE dbo.ActionJournal ( " +
                "        id INT IDENTITY(1,1) PRIMARY KEY, " +
                "        [Time] DATETIME2(0) NOT NULL CONSTRAINT DF_ActionJournal_Time DEFAULT SYSDATETIME(), " +
                "        [User] NVARCHAR(150) NOT NULL, " +
                "        Operation NVARCHAR(50) NOT NULL, " +
                "        Entity NVARCHAR(50) NOT NULL, " +
                "        EntityId INT NULL, " +
                "        Details NVARCHAR(400) NULL " +
                "    ); " +
                "    CREATE INDEX IX_ActionJournal_Time ON dbo.ActionJournal([Time]); " +
                "END";

            using (var cmd = new SqlCommand(ddl, conn))
            {
                cmd.ExecuteNonQuery();
            }
        }

        public static void Log(SqlConnection conn, string user, string operation, string entity, int? entityId, string details)
        {
            try
            {
                if (details != null && details.Length > 400)
                    details = details.Substring(0, 400);

                using (var cmd = new SqlCommand(
                    "INSERT INTO ActionJournal ([User], Operation, Entity, EntityId, Details) VALUES (@user, @op, @entity, @id, @details)", conn))
                {
                    cmd.Parameters.AddWithValue("@user", user);
                    cmd.Parameters.AddWithValue("@op", operation);
                    cmd.Parameters.AddWithValue("@entity", entity);
                    cmd.Parameters.AddWithValue("@id", entityId.HasValue ? (object)entityId.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@details", (object)details ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
            catch
            {
            }
        }

        public static DataTable Load(SqlConnection conn, string user, string operation, DateTime from, DateTime to)
        {
            string sql = "SELECT [Time], [User], Operation, Entity, EntityId, Details FROM ActionJournal " +
                         "WHERE [Time] >= @from AND [Time] < @to";
            if (!string.IsNullOrEmpty(user))
                sql += " AND [User] = @user";
            if (!string.IsNullOrEmpty(operation))
                sql += " AND Operation = @op";
            sql += " ORDER BY id DESC";

            var table = new DataTable();
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@from", from);
                cmd.Parameters.AddWithValue("@to", to);
                if (!string.IsNullOrEmpty(user))
                    cmd.Parameters.AddWithValue("@user", user);
                if (!string.IsNullOrEmpty(operation))
                    cmd.Parameters.AddWithValue("@op", operation);

                using (var adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(table);
                }
            }
            return table;
        }

        public static List<string> LoadUsers(SqlConnection conn)
        {
            var users = new List<string>();
            using (var cmd = new SqlCommand("SELECT DISTINCT [User] FROM ActionJournal ORDER BY [User]", conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    users.Add(reader["User"].ToString());
                }
            }
            return users;
        }
    }
}
