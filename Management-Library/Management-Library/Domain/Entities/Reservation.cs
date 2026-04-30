using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Management_Library.Domain.Entities
{
    public class Reservation
    {
        public int BookId { get; set; }
        public Queue<int> MemberIdsQueue { get; set; }
        public Queue<int> MemberIds { get; set; } = new();

        public Reservation(int bookId, int memberId)
        {
            BookId = bookId;
            MemberIds.Enqueue(memberId);
        }
    }
}
