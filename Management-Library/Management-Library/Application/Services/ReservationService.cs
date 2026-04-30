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
    public class ReservationService : IReservationService
    {
        IRepository<Reservation> reserveBookRepository = new ReserveBookRepository();

        public void ReserveBook(int bookId, int memberId)
        {
            Reservation reserveBook = reserveBookRepository.GetById(bookId);
            if (reserveBook == null)
            {
                Reservation reservation = new Reservation(bookId, memberId);
                reserveBookRepository.Add(reserveBook);
            }
            else
            {
                reserveBook.MemberIds.Enqueue(memberId);
                reserveBookRepository.Update(reserveBook);
            }
        }
    }
}
