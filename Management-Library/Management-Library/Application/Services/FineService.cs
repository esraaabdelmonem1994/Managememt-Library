using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Management_Library.Domain.Interfaces;

namespace Management_Library.Application.Services
{
    public class FineService : IFineCalculator
    {
        public double CalculateFine(DateTime dueDate, DateTime returnDate)
        {
            if (returnDate <= dueDate) return 0;

            int daysLate = (returnDate - dueDate).Days;
            return daysLate * 2; // 2$ per day

        }
    }
}
