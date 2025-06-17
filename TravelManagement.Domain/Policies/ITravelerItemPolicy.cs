using TravelManagement.Domain.ValueObjects;

namespace TravelManagement.Domain.Policies
{
    public interface ITravelerItemPolicy
    {
        bool IsApplicable(PolicyData data);
        IEnumerable<TravelerItem> GenerateItems(PolicyData data);
    }
}
