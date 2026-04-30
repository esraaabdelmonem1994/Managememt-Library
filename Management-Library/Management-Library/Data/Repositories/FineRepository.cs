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
    public class FineRepository : IFineRepository
    {
        private readonly string filePath = Path.Combine(AppContext.BaseDirectory, "Data", "Database", "fines.json");

        public List<Fine> GetAll()
        {
            if (!File.Exists(filePath)) return new List<Fine>();
            var json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<Fine>>(json) ?? new List<Fine>();
        }

        public void Save(List<Fine> fines)
        {
            File.WriteAllText(filePath, JsonSerializer.Serialize(fines));
        }
        public Fine? GetById(int bookId, int memberId)
        {
            return GetAll().FirstOrDefault(fine => fine.BookID == bookId && fine.MemberId == memberId);
        }

        public void Add(Fine fine)
        {
            var fines = GetAll();
            fines.Add(fine);
            Save(fines);
        }
        public void Update(Fine fine)
        {
            var fines = GetAll();
            var index = fines.FindIndex(row => row.BookID == fine.BookID && row.MemberId == fine.MemberId);
            fines[index] = fine;
            Save(fines);
        }

        public void Delete(int bookId, int memberId)
        {
            var fines = GetAll();
            fines.RemoveAll(row => row.BookID == bookId && row.MemberId == memberId);
            Save(fines);
        }

        public double GetTotalFine()
        {
            return GetAll().Select(row => row.Amount).Sum();
        }
    }
}
