using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Management_Library.Domain.Entities
{
    public class Admin : User
    {
        public Admin(string fullName, string userName)
        {
            FullName = fullName;
            UserName = userName;
            Role = "Admin";
        }
    }
}
