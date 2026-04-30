using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Management_Library.Domain.Entities;
using Management_Library.Domain.Interfaces;
using static System.Reflection.Metadata.BlobBuilder;

namespace Management_Library.Data.Repositories
{
    public class UserRepository : IRepository<User>
    {
        private readonly string filePath = Path.Combine(AppContext.BaseDirectory, "Data", "Database", "users.json");

        public List<User> GetAll()
        {
            if (!File.Exists(filePath)) return new List<User>();
            var json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
        }

        public void Save(List<User> users)
        {
            File.WriteAllText(filePath, JsonSerializer.Serialize(users));
        }


        public void Add(User user)
        {
            var users = GetAll();
            user.ID = users.Any() ? users.Max(b => b.ID) + 1 : 1;
            users.Add(user);
            Save(users);

        }

        public void Delete(int id)
        {
            var users = GetAll();
            users.RemoveAll(user => user.ID == id);
            Save(users);
        }

        public User? GetById(int id)
        {
            return GetAll().FirstOrDefault(user => user.ID == id);

        }

        public void Update(User user)
        {
            var users = GetAll();
            var index = users.FindIndex(item => item.ID == user.ID);
            if (index == -1) return;
            users[index] = user;
            Save(users);
        }
    }
}
