using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BIL.DTOs
{
    public class TokenDTO
    {
        public string Key { get; set; }
        public int UId { get; set; }
        public string Uname { get; set; }
        public string Role { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ExpiredAt { get; set; }
    }
}
