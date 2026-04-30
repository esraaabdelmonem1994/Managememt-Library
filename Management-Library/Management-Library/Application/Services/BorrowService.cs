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
    public class BorrowService : IBorrowService
    {
        IBookRepository bookRepository = new BookRepository();
        IBorrowRecordRepository borrowRecordRepository = new BorrowRecordRepository();
        IFineRepository fineRepository = new FineRepository();
        IRepository<Reservation> reserveBookRepository = new ReserveBookRepository();
        INotificationService consoleNotification = new ConsoleNotification();

        public void BorrowBook(int bookId, int memberId)
        {
            List<BorrowRecord> borrowRecords = borrowRecordRepository.GetAllByMemberId(memberId);
            int borrowedCount = 0;
            foreach (var borrowRecord in borrowRecords)
            {
                if (!borrowRecord.ReturnDate.HasValue)
                {
                    borrowedCount += 1;
                }
            }
            if (borrowedCount > 3)
            {
                throw new Exception("You can't borrow greater than 3 Books.");
            }

            Book book = bookRepository.GetById(bookId);
            if (book.IsAvailable)
            {
                BorrowRecord borrowRecord = new BorrowRecord(bookId, memberId);
                borrowRecordRepository.Add(borrowRecord);
                book.IsAvailable = false;
                bookRepository.Update(book);
            }
            else
            {
                throw new Exception("This Book Isn't available");

            }
        }

        public List<Book> GetAvailableBooks()
        {
            return bookRepository.GetAvailableBooks();
        }

        public void ReturnBorrowedBook(int bookId, int memberId)
        {
            BorrowRecord borrowRecord = borrowRecordRepository.GetById(bookId, memberId);

            if (borrowRecord == null)
            {
                throw new Exception("This Book doesn't exist");
            }

            DateTime returnDate = new DateTime();
            if (returnDate > borrowRecord.DueDate)
            {
                FineService fineService = new FineService();
                double fineAmount = fineService.CalculateFine(borrowRecord.DueDate, returnDate);
                fineRepository.Add(new Fine { BookID = bookId, MemberId = memberId, Amount = fineAmount });
                //Notify members for Due date reminders 
                consoleNotification.Send("You already missed the due date, and now you need to pay the fine", memberId);
            }

            borrowRecord.ReturnDate = returnDate;
            borrowRecordRepository.Update(borrowRecord);

            Book book = bookRepository.GetById(bookId);
            book.IsAvailable = true;
            bookRepository.Update(book);

            //Notify members for Book availability after reservation
            Reservation reserveBook = reserveBookRepository.GetById(bookId);
            if (reserveBook != null)
            {
                foreach (var id in reserveBook.MemberIdsQueue)
                {
                    consoleNotification.Send($"{book.Title}: This book be available now", id);
                }

            }
        }
    }
}
