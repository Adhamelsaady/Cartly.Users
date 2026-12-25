using Cartly.Users.Core.Entites;
using Cartly.Users.Core.RepositoryContracts;
using Cartly.Users.Infrastructure.DbContext;
using Dapper;

namespace Cartly.Users.Infrastructure.Repository;

public class UserRepository : IUserRepository
{
    private readonly DapperDbContext _dbContext;

    public UserRepository(DapperDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task<ApplicationUser?> AddUser(ApplicationUser user)
    {
        user.UserId = Guid.NewGuid();
        string query =
            "INSERT INTO public.\"Users\" (\"UserId\" , \"Email\" , \"PersonName\" , \"Gender\" , \"Password\") " +
            "VALUES (@UserId , @Email , @PersonName , @Gender , @Password)";
       int affected = await _dbContext.Connection.ExecuteAsync(query , user);
       if (affected > 0) return user;
       return null;
    }
    
    public async Task<ApplicationUser> GetUserByEmailAndPassword(string? email, string? password)
    {
        string query = "SELECT * FROM public. \"Users\" WHERE \"Email\" = @Email AND \"Password\" = @Password";
        var result = await _dbContext.Connection.QueryFirstOrDefaultAsync<ApplicationUser>(query , new {Email = email , Password = password});
        return result;
    }
}