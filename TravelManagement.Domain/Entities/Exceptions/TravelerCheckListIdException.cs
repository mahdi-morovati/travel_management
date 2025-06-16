using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelManagement.Shared.Abstractions.Exceptions;

namespace TravelManagement.Domain.Entities.Exceptions
{
    public class TravelerCheckListIdException : TravelerCheckListException
    {
        public TravelerCheckListIdException() : base("Traveler CheckLis ID cannot be empty.")
        {

        }
    }
}
