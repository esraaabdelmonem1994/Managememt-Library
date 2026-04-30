using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Management_Library.Domain.Interfaces
{
    public interface IReservationService
    {
        void ReserveBook(int BookId, int MemberId);
    }
}
