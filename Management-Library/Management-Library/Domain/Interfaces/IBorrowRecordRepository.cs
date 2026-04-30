using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Management_Library.Domain.Entities;

namespace Management_Library.Domain.Interfaces
{
    public interface IBorrowRecordRepository
    {
        void Add(BorrowRecord row);
        void Update(BorrowRecord row);
        BorrowRecord? GetById(int bookId, int memberId);
        List<BorrowRecord> GetAllByMemberId(int memberId);

        List<int> GetAllBorrowBooks();

        List<int> GetOverDueBooks();
    }
}
