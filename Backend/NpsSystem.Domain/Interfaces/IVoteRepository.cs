using NpsSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NpsSystem.Application
{
    public interface IVoteRepository
    {
        Task<bool> SaveVoteAsync(Vote vote);
        Task<double> GetNpsScoreAsync();
    }
}
