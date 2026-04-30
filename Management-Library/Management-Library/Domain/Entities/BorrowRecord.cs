using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualBasic;

namespace Management_Library.Domain.Entities
{
    public class BorrowRecord
    {
        public int BookID { get; set; }
        public int MemberId { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        public BorrowRecord(int bookId, int memberId)
        {
            BookID = bookId;
            MemberId = memberId;
            BorrowDate = new DateTime();
            DueDate = DateTime.Now.AddDays(7); // 7 days as due date
        }
    }
}
