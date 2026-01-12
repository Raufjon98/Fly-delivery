using CustomerApi.DTOs;
using CustomerApi.Infrastructure;
using CustomerApi.Interfaces;

namespace CustomerApi.Endpoints;

public class Authentication : EndpointGroupBase
{
    public override string Prefix => "authentication";
    public override void Map(WebApplication app)
    {
        var group = app.MapGroup(Prefix);
        group.MapPost("/Register", Register);
        group.MapPost("/Login", Login);
    }

    public async Task<IResult> Register(RegisterDto  registerDto, IUserService userService)
    {
       var result = await userService.RegisterAsync(registerDto);
       return result;
    }

    public async Task<IResult> Login(LoginDto loginDto, IUserService userService)
    {
        var result = await userService.LoginAsync(loginDto);
        return result;
    }
}