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
    public class MemberRepository : IMemberRepository
    {
        private readonly string filePath = Path.Combine(AppContext.BaseDirectory, "Data", "Database", "users.json");

        public List<Member> GetAll()
        {
            if (!File.Exists(filePath)) return new List<Member>();
            var json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<Member>>(json) ?? new List<Member>();
        }

        public void Save(List<Member> membrs)
        {
            File.WriteAllText(filePath, JsonSerializer.Serialize(membrs));
        }


        public void Add(Member member)
        {
            var membrs = GetAll();
            member.ID = membrs.Any() ? membrs.Max(b => b.ID) + 1 : 1;
            membrs.Add(member);
            Save(membrs);
        }

        public void Deactivate(int id)
        {
            var members = GetAll();
            var index = members.FindIndex(member => member.ID == id);
            members[index].IsActive = false;
            Save(members);
        }

        public void Delete(int id)
        {
            var members = GetAll();
            members.RemoveAll(member => member.ID == id);
            Save(members);
        }

        public Member? GetById(int id)
        {
            return GetAll().FirstOrDefault(member => member.ID == id);

        }

        public void Update(Member member)
        {
            var members = GetAll();
            var index = members.FindIndex(item => item.ID == member.ID);
            if (index == -1) return;
            members[index] = member;
            Save(members);
        }

        public List<Member> GetActiveMembers()
        {
            return GetAll().Where(member => member.IsActive).ToList();
        }
    }
}
