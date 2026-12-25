using Cartly.Users.Core.RepositoryContracts;
using Cartly.Users.Infrastructure.DbContext;
using Cartly.Users.Infrastructure.Repository;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Cartly.Users.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IUserRepository, UserRepository>();
        services.AddSingleton<DapperDbContext>();
        return services;
    }
}