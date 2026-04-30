using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Management_Library.Application.DTOs;
using Management_Library.Data.Repositories;
using Management_Library.Domain.Entities;
using Management_Library.Domain.Interfaces;

namespace Management_Library.Application.Services
{
    public class LibraryService : ILibraryService
    {
        IBookRepository bookRepository = new BookRepository();
        IMemberRepository memberRepository = new MemberRepository();
        IBorrowRecordRepository borrowRecordRepository = new BorrowRecordRepository();

        public void AddBook(Book book)
        {
            bookRepository.Add(book);
        }

        public void UpdateBook(Book book)
        {
            bookRepository.Update(book);
        }

        public void RemoveBook(int id)
        {
            bookRepository.Delete(id);
        }

        public List<Book> GetAllBooks()
        {
            return bookRepository.GetAll();
        }

        public List<Book> BookSearch(string searchText)
        {
            return bookRepository.Search(searchText);
        }

        public void RegisterMember(Member member)
        {
            memberRepository.Add(member);
        }

        public void UpdateMember(Member member)
        {
            memberRepository.Update(member);
        }

        public void DeactivateMember(int id)
        {
            memberRepository.Deactivate(id);
        }

        public List<MemberBorrowingHistory> ViewMemberBorrowingHistory(int id)
        {
            var member = memberRepository.GetById(id);
            var books = bookRepository.GetBooksByIds(member.BorrowedBookIds);
            var borrowRecords = borrowRecordRepository.GetAllByMemberId(id);

            var memberBorrowingHistory = new List<MemberBorrowingHistory>();

            borrowRecords.ForEach(b =>
            {
                memberBorrowingHistory.Add(
                        new MemberBorrowingHistory
                        {
                            MemberId = id,
                            MemberName = member.FullName,
                            BookId = b.BookID,
                            BookName = books.FirstOrDefault(row => row.ID == b.BookID).Title,
                            BorrowDate = b.BorrowDate,
                            DueDate = b.DueDate,
                            ReturnDate = b.ReturnDate
                        }
                        );
            });
            return memberBorrowingHistory;
        }

        public List<Member> GetAllMembers()
        {
            return memberRepository.GetAll();
        }
    }
}
