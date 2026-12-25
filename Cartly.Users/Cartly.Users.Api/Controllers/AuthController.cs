using Cartly.Users.Core.DTO;
using Cartly.Users.Core.ServiceContracts;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Cartly.Users.Api.Controllers;

[Route("api/auth")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;

    public AuthController(IUserService userService)
    {
        _userService = userService;
    }
    
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest registerRequest)
    {
        if (registerRequest == null)
            return BadRequest("Invalid Registration Request");
        var result = await _userService.Register(registerRequest);
        if (result == null || !result.Success) return BadRequest("Invalid Registration Request");
        return Ok(result);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest loginRequest)
    {
        if (loginRequest == null)
        {
            return BadRequest("Invalid Login Attempt");
        }

        var result = await _userService.Login(loginRequest);
        if (result == null || result.Success == false)
        {
            return Unauthorized(result);
        }

        return Ok(result);
    }
}