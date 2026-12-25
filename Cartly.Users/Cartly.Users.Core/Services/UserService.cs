using AutoMapper;
using Cartly.Users.Core.DTO;
using Cartly.Users.Core.Entites;
using Cartly.Users.Core.RepositoryContracts;
using Cartly.Users.Core.ServiceContracts;

namespace Cartly.Users.Core.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;
    
    public UserService(IUserRepository userRepository , IMapper mapper)
    {
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public async Task<AuthenticationResponse?> Login(LoginRequest loginRequest)
    {
        var user =
            await _userRepository.GetUserByEmailAndPassword(loginRequest.Email, loginRequest.Password);
        if (user == null)
        {
            return null;
        }
        return _mapper.Map<AuthenticationResponse>(user) with {Success = true , Token = "token"};
    }

    public  async Task<AuthenticationResponse?> Register(RegisterRequest registerRequest)
    {
        var applicationUser = _mapper.Map<ApplicationUser>(registerRequest);
        var registeredUser = await _userRepository.AddUser(applicationUser);
        if (registeredUser == null)
        {
            return null;
        }
        return _mapper.Map<AuthenticationResponse>(registeredUser) with {Success = true , Token = "token"};
    }
}