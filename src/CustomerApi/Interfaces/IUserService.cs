using CustomerApi.DTOs;

namespace CustomerApi.Interfaces;

public interface IUserService
{ 
    public Task<IResult> RegisterAsync(RegisterDto registerDto);
    public Task<IResult> LoginAsync(LoginDto loginDto);
}