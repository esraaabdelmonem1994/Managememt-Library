using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Management_Library.Domain.Entities;

namespace Management_Library.Domain.Interfaces
{
    public interface IFineRepository
    {
        void Add(Fine row);
        void Update(Fine row);
        void Delete(int bookId, int memberId);
        Fine? GetById(int bookId, int memberId);
        double GetTotalFine();
    }
}
