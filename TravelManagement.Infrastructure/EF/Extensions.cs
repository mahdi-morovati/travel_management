using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TravelManagement.Shared.Options;
using Microsoft.EntityFrameworkCore;
using TravelManagement.Infrastructure.EF.Contexts;
using TravelManagement.Domain.Repositories;
using TravelManagement.Application.Services;
using TravelManagement.Infrastructure.EF.Respositories;
using TravelManagement.Infrastructure.EF.Services;
using TravelManagement.Infrastructure.EF.Options;
using TravelManagement.Application.DTO;
using TravelManagement.Application.Queries;
using TravelManagement.Infrastructure.EF.Queries.Handlers;
using TravelManagement.Shared.Abstractions.Queries;


namespace TravelManagement.Infrastructure.EF
{
    internal static class Extensions
    {
        public static IServiceCollection AddSQLDB(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<ITravelerCheckListRepository, TravelerCheckListRepository>();
            services.AddScoped<ITravelerCheckListReadService, TravelerCheckListReadService>();

        //    services.AddScoped<IQueryHandler<SearchTravelerCheckList, IEnumerable<TravelerCheckListDto>>,
        //SearchTravelerCheckListHandler>();

            var options = configuration.GetOptions<DataBaseOptions>("DataBaseConnectionString");
            services.AddDbContext<ReadDbContext>(ctx =>
            ctx.UseSqlServer(options.ConnectionString));
            services.AddDbContext<WriteDbContext>(ctx =>
            ctx.UseSqlServer(options.ConnectionString));

            return services;
        }
    }
}
