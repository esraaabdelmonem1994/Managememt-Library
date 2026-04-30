using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Management_Library.Domain.Entities;

namespace Management_Library.Domain.Interfaces
{
    public interface IMemberRepository: IRepository<Member>
    {
        void Deactivate(int id);

        List<Member> GetActiveMembers();
    }
}
