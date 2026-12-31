using Marraia.MongoDb.Configurations;
using PetShoes.Stock.Api.Core.Repository;
using PetShoes.Stock.Domain.Repositories;

namespace PetShoes.Stock.Api.Core.Infrastructure.IoC.Repository
{
    internal class RepositoryBootstrapper
    {
        internal void ChildServiceRegister(IServiceCollection service)
        {
            service.AddMongoDb();
            service.AddScoped<IStockRepository, StockRepository>();
        }
    }
}
