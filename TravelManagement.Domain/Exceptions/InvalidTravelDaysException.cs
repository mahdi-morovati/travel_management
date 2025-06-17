using TravelManagement.Shared.Abstractions.Exceptions;

namespace TravelManagement.Domain.Exceptions
{
    public class InvalidTravelDaysException : TravelerCheckListException
    {
        public ushort Days { get; set; }

        public InvalidTravelDaysException(ushort days) : base($"Value '{days}' is invalid travel days") => Days = days;
    }
}
