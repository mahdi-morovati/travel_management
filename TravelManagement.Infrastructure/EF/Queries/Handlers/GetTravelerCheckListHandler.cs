using TravelManagement.Application.DTO;
using TravelManagement.Application.Queries;
using TravelManagement.Domain.Repositories;
using TravelManagement.Shared.Abstractions.Queries;

namespace TravelManagement.Infrastructure.EF.Queries.Handlers
{
    public class GetTravelerCheckListHandler : IQueryHandler<GetTravelerCheckList, TravelerCheckListDto>
    {
        private readonly ITravelerCheckListRepository _repository;

        public GetTravelerCheckListHandler(ITravelerCheckListRepository repository)
        {
            _repository = repository;
        }

        public async Task<TravelerCheckListDto> HandleAsync(GetTravelerCheckList query)
        {
            var travelerCheckList = await _repository.GetAsync(query.Id);
            /*TODO: we needs mapping */
            return null;
        }
    }
}
