using Dapper;
using MyApp.Core.Entities;
using MyApp.Core.Interfaces.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;
using TodoApp.Data.Context;

namespace TodoApp.Data.Repositories
{
    /// <summary>
    /// Dapper implementation for Todo persistence.
    /// </summary>
    public class TodoRepository : ITodoRepository
    {
        public async Task AddAsync(TodoItem entity)
        {
            using (var connection = SqliteConnectionFactory.CreateConnection())
            {
                var sql = @"
                    INSERT INTO TodoItems
                    (Title, Description, IsCompleted, Priority, CreatedAt, DueDate)
                    VALUES
                    (@Title, @Description, @IsCompleted, @Priority, @CreatedAt, @DueDate)";

                await connection.ExecuteAsync(sql, entity);
            }
        }

        public async Task UpdateAsync(TodoItem entity)
        {
            using (var connection = SqliteConnectionFactory.CreateConnection())
            {
                var sql = @"
                    UPDATE TodoItems
                    SET
                    Title = @Title,
                    Description = @Description,
                    IsCompleted = @IsCompleted,
                    Priority = @Priority,
                    DueDate = @DueDate
                    WHERE Id = @Id";

                await connection.ExecuteAsync(sql, entity);
            }
        }

        public async Task DeleteAsync(int id)
        {
            using (var connection = SqliteConnectionFactory.CreateConnection())
            {
                var sql = "DELETE FROM TodoItems WHERE Id = @Id";

                await connection.ExecuteAsync(sql, new { Id = id });
            }
        }

        public async Task<IEnumerable<TodoItem>> GetAllAsync()
        {
            using (var connection = SqliteConnectionFactory.CreateConnection())
            {
                var sql = "SELECT * FROM TodoItems ORDER BY CreatedAt DESC";

                return await connection.QueryAsync<TodoItem>(sql);
            }
        }

        public async Task<TodoItem> GetByIdAsync(int id)
        {
            using (var connection = SqliteConnectionFactory.CreateConnection())
            {
                var sql = "SELECT * FROM TodoItems WHERE Id = @Id";

                return await connection.QueryFirstOrDefaultAsync<TodoItem>(sql, new { Id = id });
            }
        }

        public async Task<IEnumerable<TodoItem>> GetCompletedAsync()
        {
            using (var connection = SqliteConnectionFactory.CreateConnection())
            {
                var sql = "SELECT * FROM TodoItems WHERE IsCompleted = 1";

                return await connection.QueryAsync<TodoItem>(sql);
            }
        }
    }
}