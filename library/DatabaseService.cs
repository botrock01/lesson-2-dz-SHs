using System;
using System.Data;
using Microsoft.Data.SqlClient;
using Dapper;



namespace lesson_2_dz_SHs.library
{
    public class DatabaseService : IDisposable
    {
        private readonly string _connectionString;

        public DatabaseService(string connectionString)
        {
            _connectionString = connectionString;
        }

        private IDbConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public void Create(User user)
        {
            using var connection = CreateConnection();
            string sql = "INSERT INTO Users (Name, Email) VALUES (@Name, @Email)";
            connection.Execute(sql, user);
        }

        public User Read(int id)
        {
            using var connection = CreateConnection();
            string sql = "SELECT * FROM Users WHERE Id = @Id";
            return connection.QueryFirstOrDefault<User>(sql, new { Id = id });
        }

        public void Update(User user)
        {
            using var connection = CreateConnection();
            string sql = "UPDATE Users SET Name = @Name, Email = @Email WHERE Id = @Id";
            connection.Execute(sql, user);
        }

        public void Delete(int id)
        {
            using var connection = CreateConnection();
            string sql = "DELETE FROM Users WHERE Id = @Id";
            connection.Execute(sql, new { Id = id });
        }

        public void Dispose()
        {
        }
    }
}
