
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using NpsSystem.Application;
using NpsSystem.Domain.Entities;

namespace NpsSystem.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;
        public UserRepository(IConfiguration configuration)
        {
            // Buscamos "DefaultConnection" en el appsettings.json
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                                ?? throw new ArgumentNullException("No se encontró 'DefaultConnection' en appsettings.json");
        }
        public async Task<User?> GetByUsernameAsync(string username)
        {
            using var db = new SqlConnection(_connectionString);
            return await db.QueryFirstOrDefaultAsync<User>("SELECT * FROM Users WHERE Username = @username", new { username });
        }

        public async Task UpdateAsync(User user)
        {
            using var db = new SqlConnection(_connectionString);
            var sql = @"UPDATE Users SET AccessFailedCount = @AccessFailedCount, IsBlocked = @IsBlocked, 
                    HasVoted = @HasVoted, RefreshToken = @RefreshToken, 
                    RefreshTokenExpiryTime = @RefreshTokenExpiryTime WHERE Id = @Id";
            await db.ExecuteAsync(sql, user);
        }
    }
}
