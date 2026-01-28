using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Citas1.Shared.Models
{
    public class AdminUser
    {
        public int Id { get; set; }

        public string Username { get; set; } = default!;
        public string PasswordHash { get; set; } = default!;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
