using LibrarayWindowsForm.Config;
using LibrarayWindowsForm.Interface;
using LibrarayWindowsForm.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarayWindowsForm.Repositories
{

    public class BookRepository : IBookRepository
    {
        private readonly string _connectionString;

        public BookRepository()
        {
            _connectionString = AppConfig.ConnectionString;
        }

        private SqlCommand CreateCommand(SqlConnection conn, int flag, object obj = null)
        {
            var cmd = new SqlCommand("sp_Books", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Flag", flag);

            if (obj != null)
            {
                string json = JsonConvert.SerializeObject(obj);
                cmd.Parameters.AddWithValue("@JsonData", json);
            }

            return cmd;
        }

        public async Task<List<Book>> GetAllAsync()
        {
            var books = new List<Book>();
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = CreateCommand(conn, 1))
            {
                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        books.Add(new Book
                        {
                            Id = (int)reader["Id"],
                            Title = reader["Title"].ToString(),
                            Author = reader["Author"].ToString(),
                            Year = (int)reader["Year"],

                        });
                    }
                }
            }
            return books;
        }

        public async Task<Book> GetByIdAsync(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = CreateCommand(conn, 4, new { Id = id }))
            {
                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        return new Book
                        {
                            Id = (int)reader["Id"],
                            Title = reader["Title"].ToString(),
                            Author = reader["Author"].ToString(),
                            Year = (int)reader["Year"],

                        };
                    }
                }
            }
            return null;
        }

        public async Task InsertAsync(Book book)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = CreateCommand(conn, 2, book))
            {
                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }

        public async Task UpdateAsync(Book book)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = CreateCommand(conn, 3, book))
            {
                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }

        public async Task DeleteAsync(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = CreateCommand(conn, 5, new { Id = id }))
            {
                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }
    }
}
