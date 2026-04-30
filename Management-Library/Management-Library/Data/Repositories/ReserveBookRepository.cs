using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Management_Library.Domain.Entities;
using Management_Library.Domain.Interfaces;

namespace Management_Library.Data.Repositories
{
    public class ReserveBookRepository : IRepository<Reservation>
    {

        private readonly string filePath = Path.Combine(AppContext.BaseDirectory, "Data", "Database", "reservations.json");

        public List<Reservation> GetAll()
        {
            if (!File.Exists(filePath)) return new List<Reservation>();
            var json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<Reservation>>(json) ?? new List<Reservation>();
        }

        public void Save(List<Reservation> reservations)
        {
            File.WriteAllText(filePath, JsonSerializer.Serialize(reservations));
        }

        public void Add(Reservation reservation)
        {
            var reservations = GetAll();
            reservations.Add(reservation);
            Save(reservations);
        }

        public Reservation? GetById(int bookId)
        {
            return GetAll().FirstOrDefault(reservation => reservation.BookId == bookId);
        }

        public void Update(Reservation reservation)
        {
            var reservations = GetAll();
            var index = reservations.FindIndex(row => row.BookId == reservation.BookId);
            reservations[index] = reservation;
            Save(reservations);
        }

        public void Delete(int id)
        {
            var reservations = GetAll();
            reservations.RemoveAll(reservation => reservation.BookId == id);
            Save(reservations);
        }
    }
}
