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
    public class BorrowRecordRepository : IBorrowRecordRepository
    {

        private readonly string filePath = Path.Combine(AppContext.BaseDirectory, "Data", "Database", "borrowRecords.json");

        public List<BorrowRecord> GetAll()
        {
            if (!File.Exists(filePath)) return new List<BorrowRecord>();
            var json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<BorrowRecord>>(json) ?? new List<BorrowRecord>();
        }

        public void Save(List<BorrowRecord> borrowRecords)
        {
            File.WriteAllText(filePath, JsonSerializer.Serialize(borrowRecords));
        }

        public void Add(BorrowRecord borrowRecord)
        {
            var borrowRecords = GetAll();
            borrowRecords.Add(borrowRecord);
            Save(borrowRecords);
        }

        public BorrowRecord? GetById(int bookId, int memberId)
        {
            return GetAll().FirstOrDefault(borrowRecord => borrowRecord.BookID == bookId && borrowRecord.MemberId == memberId);
        }

        public void Update(BorrowRecord borrowRecord)
        {
            var borrowRecords = GetAll();
            var index = borrowRecords.FindIndex(row => row.BookID == borrowRecord.BookID && row.MemberId == borrowRecord.MemberId);
            borrowRecords[index] = borrowRecord;
            Save(borrowRecords);
        }

        public List<BorrowRecord> GetAllByMemberId(int memberId)
        {
            var borrowRecords = GetAll();
            var filteredRecord = borrowRecords.Where(row => row.MemberId == memberId).ToList();
            return filteredRecord;
        }

        public List<int> GetAllBorrowBooks()
        {
            List<int> bookIds = GetAll().Select(row => row.BookID).ToList();
            return bookIds.Distinct().ToList();
        }

        public List<int> GetOverDueBooks()
        {
            List<int> bookIds = GetAll().Where(row => row.ReturnDate > row.DueDate).Select(row => row.BookID).ToList();
            return bookIds.Distinct().ToList();
        }
    }
}
