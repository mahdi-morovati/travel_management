using TravelManagement.Domain.ValueObjects;

namespace TravelManagement.Domain.Policies.Temperature
{
    internal sealed class HightTempraturePolicy : ITravelerItemsPolicy
    {
        public bool IsApplicable(PolicyData data) => data.Temperature > 25D;
        public IEnumerable<TravelerItem> GenerateItems(PolicyData data) => new List<TravelerItem>
        {
            new("Hat",1),
            new("Sunglassess",1),
            new("Cream with UV filter",1)
        };


    }
}
