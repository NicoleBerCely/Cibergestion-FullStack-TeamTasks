using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NpsSystem.Domain.Entities
{
    public class Vote
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int Score { get; set; } 
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
