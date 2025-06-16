using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelManagement.Shared.Abstractions.Exceptions;

namespace TravelManagement.Domain.Entities.Exceptions
{
    public class TravelItemAlreadyExistsException : TravelerCheckListException
    {
        public string ListName { get; set; }
        public string ItemName { get; set; }

        public TravelItemAlreadyExistsException(string listName, string itemName) : base($"Traveler Check List: '{listName}' already defined item '{itemName}'")
        {
            ListName = listName;
            ItemName = itemName;
        }
    }
}
