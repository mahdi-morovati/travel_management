using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelManagement.Shared.Abstractions.Exceptions;

namespace TravelManagement.Application.Exceptions
{
    public class TraclereCheckListAlreadyExsitsException : TravelerCheckListException
    {
        public string Name { get; }
        public TraclereCheckListAlreadyExsitsException(string name) : base($"Traveler Check List with name {name} already exists.")
        {
            Name = name;
        }
    }
}
