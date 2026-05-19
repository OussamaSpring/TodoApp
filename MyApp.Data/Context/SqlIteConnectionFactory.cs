using System;
using System.Configuration;
using System.Data.SQLite;
using System.IO;

namespace TodoApp.Data.Context
{
    public static class SqliteConnectionFactory
    {
        private static readonly string ConnectionString = BuildConnectionString();

        public static SQLiteConnection CreateConnection()
        {
            return new SQLiteConnection(ConnectionString);
        }

        private static string BuildConnectionString()
        {
            var baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            var databasePath = FindDatabasePath(baseDirectory, "database", "Todo.db");
            return $"Data Source={databasePath};Version=3;";
        }

        private static string FindDatabasePath(string baseDirectory, string folderName, string fileName)
        {
            var current = new DirectoryInfo(baseDirectory);

            while (current != null)
            {
                var candidate = Path.Combine(current.FullName, folderName, fileName);
                if (File.Exists(candidate))
                {
                    return candidate;
                }

                current = current.Parent;
            }

            return Path.Combine(baseDirectory, folderName, fileName);
        }
    }
}