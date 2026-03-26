using Dapper;                             // Para ExecuteAsync y Query
using Microsoft.Data.SqlClient;           // Para SqlConnection
using Microsoft.Extensions.Configuration; // Para IConfiguration
using NpsSystem.Application;
using NpsSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NpsSystem.Infrastructure.Repositories
{

    public class VoteRepository : IVoteRepository
    {
        private readonly string _connectionString;
        public VoteRepository(IConfiguration configuration)
        {
            // Buscamos "DefaultConnection" en el appsettings.json
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                                ?? throw new ArgumentNullException("No se encontró 'DefaultConnection' en appsettings.json");
        }
        public async Task<bool> SaveVoteAsync(Vote vote)
        {
            using var db = new SqlConnection(_connectionString);
            var sql = @"
                        INSERT INTO Votes (UserId, Score, CreatedAt) 
                        VALUES (@UserId, @Score, @CreatedAt);
                        UPDATE Users 
                        SET HasVoted = 1 
                        WHERE Id = @UserId;";
            var filasAfectadas = await db.ExecuteAsync(sql, vote);
            return filasAfectadas > 0;
        }

        public async Task<double> GetNpsScoreAsync()
        {
            using var db = new SqlConnection(_connectionString);
            var sql = "SELECT * FROM Votes";
            return await db.QueryFirstOrDefaultAsync<double>(sql);
        }
    }
}
