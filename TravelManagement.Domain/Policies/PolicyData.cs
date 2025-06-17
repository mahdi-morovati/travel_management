using TravelManagement.Domain.ValueObjects;

namespace TravelManagement.Domain.Policies
{
    public record PolicyData(TravelDays Days, Consts.Gender Gender, Temperature Temperature, Destination Destination);
}
