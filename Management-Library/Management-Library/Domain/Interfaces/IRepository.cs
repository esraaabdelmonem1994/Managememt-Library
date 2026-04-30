using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Management_Library.Domain.Entities;

namespace Management_Library.Domain.Interfaces
{
    public interface IRepository<T>
    {
        void Add(T row);
        void Update(T row);
        void Delete(int id);
        T? GetById(int id);
        List<T> GetAll();
    }
}
