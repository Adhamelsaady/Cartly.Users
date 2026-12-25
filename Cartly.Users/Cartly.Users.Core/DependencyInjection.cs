using Cartly.Users.Core.ServiceContracts;
using Cartly.Users.Core.Services;
using Cartly.Users.Core.Validators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Cartly.Users.Core;

public static class DependencyInjection
{
    public static IServiceCollection AddCore(this IServiceCollection services)
    {
        services.AddSingleton<IUserService, UserService>();
        
        services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();
        return services;
    }
}