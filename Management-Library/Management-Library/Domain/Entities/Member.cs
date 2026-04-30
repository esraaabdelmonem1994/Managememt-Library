using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Management_Library.Domain.Entities
{
    public class Member : User
    {
        public string Email { get; set; }

        public bool IsActive { get; set; } = true;
        public List<int> BorrowedBookIds { get; set; } = new List<int>();

        public Member() { }
        public Member(string name, string userName, string email)
        {
            FullName = name;
            UserName = userName;
            Email = email;
            Role = "Member";
        }
    }
}
