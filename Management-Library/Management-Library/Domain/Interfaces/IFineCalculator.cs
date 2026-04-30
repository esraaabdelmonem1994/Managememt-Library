using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Management_Library.Domain.Interfaces
{
    public interface IFineCalculator
    {
        double CalculateFine(DateTime dueDate, DateTime returnDate);
    }
}
