using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Management_Library.Domain.Entities
{
    public class User
    {
        public int ID { get; set; }
        public string FullName { get; set; }

        public string UserName { get; set; }
        public string Password { get; set; }  // hashed later (important)
        public string Role { get; set; }

    }
}
