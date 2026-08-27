using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class RefreshToken
    {
        public int Id { get; set; }

        public string Token { get; set; } = string.Empty;

        public int UserId { get; set; }

        public DateTime ExpiresOn { get; set; }

        public bool IsRevoked { get; set; }

        public DateTime CreatedOn { get; set; }

      
        public User User { get; set; } 
    }
}
