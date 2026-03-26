using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NpsSystem.Domain.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = "Votante";
        public int AccessFailedCount { get; set; } // Punto h: 3 intentos
        public bool IsBlocked { get; set; } // Punto h: Bloqueo
        public bool HasVoted { get; set; } // Punto e: Solo una vez
        public string? RefreshToken { get; set; } // Punto j
        public DateTime? RefreshTokenExpiryTime { get; set; }
    }
}
