using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestPr.Data
{
    class DatabaseInitializer
    {
        private static string MasterConnectionString =>
            "Server=localhost,1433;Database=master;User Id=sa;Password=YourStrong!Passw0rd;TrustServerCertificate=True";

        private static string AppConnectionString =>
            "Server=localhost,1433;Database=MoodCalendar;User Id=sa;Password=YourStrong!Passw0rd;TrustServerCertificate=True";

        public static void Initialize()
        {
            using (var conn = new SqlConnection(MasterConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'MoodCalendar')
                        CREATE DATABASE MoodCalendar";
                    cmd.ExecuteNonQuery();
                }
            }

            using (var conn = new SqlConnection(AppConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' AND xtype='U')
                        CREATE TABLE Users (
                            Id INT IDENTITY PRIMARY KEY,
                            Login NVARCHAR(50) UNIQUE NOT NULL,
                            PasswordHash NVARCHAR(64) NOT NULL
                        );

                        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='DayNotes' AND xtype='U')
                        CREATE TABLE DayNotes (
                            Id INT IDENTITY PRIMARY KEY,
                            UserId INT FOREIGN KEY REFERENCES Users(Id),
                            Date DATE NOT NULL,
                            Smiley NVARCHAR(20) NULL,
                            Note NVARCHAR(MAX) NULL,
                            CONSTRAINT UQ_User_Date UNIQUE (UserId, Date)
                        );";
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(AppConnectionString);
        }
    }
}
