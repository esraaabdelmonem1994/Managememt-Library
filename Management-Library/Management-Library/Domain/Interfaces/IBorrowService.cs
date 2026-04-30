using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Management_Library.Domain.Entities;

namespace Management_Library.Domain.Interfaces
{
    public interface IBorrowService
    {
        List<Book> GetAvailableBooks();

        void BorrowBook(int bookId, int memberId);

        void ReturnBorrowedBook(int bookId, int memberId);

    }
}
