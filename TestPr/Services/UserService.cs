using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using TestPr.Data;
using TestPr.Models;

namespace TestPr.Services
{
    class UserService
    {
        public int? Register(string login, string password)
        {
            string hash = ComputeHash(login, password);
            using (var conn = DatabaseInitializer.CreateConnection())
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        INSERT INTO Users (Login, PasswordHash)
                        OUTPUT INSERTED.Id
                        VALUES (@login, @hash)";
                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@hash", hash);
                    try
                    {
                        return (int)cmd.ExecuteScalar();
                    }
                    catch (SqlException)
                    {
                        return null;
                    }
                }
            }
        }

        public int? Authenticate(string login, string password)
        {
            string hash = ComputeHash(login, password);
            using (var conn = DatabaseInitializer.CreateConnection())
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT Id FROM Users WHERE Login = @login AND PasswordHash = @hash";
                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@hash", hash);
                    var result = cmd.ExecuteScalar();
                    return result as int?;
                }
            }
        }

        public static string ComputeHash(string login, string password)
        {
            using var sha = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(login + password);
            var hash = sha.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }
}
