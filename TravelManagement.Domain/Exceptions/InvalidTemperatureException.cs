using TravelManagement.Shared.Abstractions.Exceptions;

namespace TravelManagement.Domain.Exceptions
{
    internal class InvalidTemperatureException : TravelerCheckListException
    {
        public double Value { get; }
        public InvalidTemperatureException(double value) : base($"Value '{value}' is invalid temperature") => Value = value;
    }
}
