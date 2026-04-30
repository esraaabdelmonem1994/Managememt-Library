using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Management_Library.Domain.Entities
{
    public class Fine
    {
        public int BookID { get; set; }
        public int MemberId { get; set; }
        public double Amount { get; set; }

    }
}
