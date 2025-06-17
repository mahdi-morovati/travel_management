using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelManagement.Domain.ValueObjects;

namespace TravelManagement.Domain.Policies.Universal
{
    internal sealed class BasicPolicy : ITravelerItemPolicy
    {
        private const uint MaximumQuantityOfClothes = 7;
        public bool IsApplicable(PolicyData _) => true;

        public IEnumerable<TravelerItem> GenerateItems(PolicyData data) => new List<TravelerItem>
        {
            new("Pants", Math.Min(data.Days, MaximumQuantityOfClothes)),
            new("Shampoo", 1),
            new("Passport", 1),
        };

    }
}
