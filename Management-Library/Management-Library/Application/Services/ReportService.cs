using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Management_Library.Data.Repositories;
using Management_Library.Domain.Entities;
using Management_Library.Domain.Interfaces;

namespace Management_Library.Application.Services
{
    public class ReportService : IReportGenerator
    {
        IBookRepository bookRepository = new BookRepository();
        IMemberRepository memberRepository = new MemberRepository();
        IBorrowRecordRepository borrowRecordRepository = new BorrowRecordRepository();
        IFineRepository fineRepository = new FineRepository();

        public List<Member> GetActiveMembers()
        {
            return memberRepository.GetActiveMembers();
        }

        public List<Book> GetBorrowedBooks()
        {
            List<int> bookIds = borrowRecordRepository.GetAllBorrowBooks();
            return bookRepository.GetBooksByIds(bookIds);
        }

        public List<Book> GetOverDueBooks()
        {
            List<int> bookIds = borrowRecordRepository.GetOverDueBooks();
            return bookRepository.GetBooksByIds(bookIds);
        }

        public double GetTotalCollectedFines()
        {
            return fineRepository.GetTotalFine();
        }
    }
}
