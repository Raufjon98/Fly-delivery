using CustomerApi.Domain;

namespace CustomerApi.Interfaces;

public interface ITokenService
{
    Task<string> CreateTokenAsync(User user);
}