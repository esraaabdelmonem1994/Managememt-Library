using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Management_Library.Application.DTOs
{
    public class MemberBorrowingHistory
    {
        public int MemberId { get; set; }
        public string MemberName { get; set; }
        public int BookId { get; set; }
        public string BookName { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
    }
}
