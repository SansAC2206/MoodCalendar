using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using TestPr.Data;
using TestPr.Models;

namespace TestPr.Services
{
    class NotesService
    {
        private readonly int _userId;

        public NotesService(int userId)
        {
            _userId = userId;
        }

        public Dictionary<string, DayNote> Load()
        {
            var notes = new Dictionary<string, DayNote>();
            using (var conn = DatabaseInitializer.CreateConnection())
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT Date, Smiley, Note FROM DayNotes WHERE UserId = @userId";
                    cmd.Parameters.AddWithValue("@userId", _userId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var date = reader.GetDateTime(0);
                            var smiley = reader.IsDBNull(1) ? null : reader.GetString(1);
                            var note = reader.IsDBNull(2) ? null : reader.GetString(2);
                            string key = date.ToString("yyyy-MM-dd");
                            notes[key] = new DayNote { Smiley = smiley, Note = note };
                        }
                    }
                }
            }
            return notes;
        }

        public void SaveAll(Dictionary<string, DayNote> data)
        {
            using (var conn = DatabaseInitializer.CreateConnection())
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // Удаляем все старые записи пользователя
                        using (var deleteCmd = conn.CreateCommand())
                        {
                            deleteCmd.Transaction = transaction;
                            deleteCmd.CommandText = "DELETE FROM DayNotes WHERE UserId = @userId";
                            deleteCmd.Parameters.AddWithValue("@userId", _userId);
                            deleteCmd.ExecuteNonQuery();
                        }

                        // Вставляем текущие
                        foreach (var kvp in data)
                        {
                            var date = DateTime.Parse(kvp.Key);
                            var noteObj = kvp.Value;
                            using (var insertCmd = conn.CreateCommand())
                            {
                                insertCmd.Transaction = transaction;
                                insertCmd.CommandText = @"
                                    INSERT INTO DayNotes (UserId, Date, Smiley, Note)
                                    VALUES (@userId, @date, @smiley, @note)";
                                insertCmd.Parameters.AddWithValue("@userId", _userId);
                                insertCmd.Parameters.AddWithValue("@date", date.Date);
                                insertCmd.Parameters.AddWithValue("@smiley", (object)noteObj.Smiley ?? DBNull.Value);
                                insertCmd.Parameters.AddWithValue("@note", (object)noteObj.Note ?? DBNull.Value);
                                insertCmd.ExecuteNonQuery();
                            }
                        }
                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
