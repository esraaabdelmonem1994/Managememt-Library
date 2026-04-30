using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Management_Library.Application.DTOs;
using Management_Library.Domain.Entities;

namespace Management_Library.Domain.Interfaces
{
    public interface ILibraryService
    {
        void AddBook(Book book);

        void UpdateBook(Book book);
        void RemoveBook(int id);

        List<Book> GetAllBooks();

        List<Book> BookSearch(string searchText);

        void RegisterMember(Member member);
        void UpdateMember(Member member);

        void DeactivateMember(int id);

        List<Member> GetAllMembers();


        List<MemberBorrowingHistory> ViewMemberBorrowingHistory(int id);
    }
}
