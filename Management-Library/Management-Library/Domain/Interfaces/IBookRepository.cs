using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Management_Library.Domain.Entities;

namespace Management_Library.Domain.Interfaces
{
    public interface IBookRepository : IRepository<Book>

    {
        List<Book> Search(string text);

        List<Book>? GetBooksByIds(List<int> ids);

        List<Book> GetAvailableBooks();
    }
}
