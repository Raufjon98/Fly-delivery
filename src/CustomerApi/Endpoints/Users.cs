using CustomerApi.DTOs;
using CustomerApi.Infrastructure;
using CustomerApi.Interfaces;
using CustomerApi.Domain;
using CustomerApi.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;

namespace CustomerApi.Endpoints;

public class Users : EndpointGroupBase
{
    public override string Prefix => "users";
    public override void Map(WebApplication app)
    {
        var group = app.MapGroup(Prefix);
        group.MapPost("/", CreateUser);
        group.MapGet("/", GetUsers);
        group.MapGet("/{userId}", GetUser);
        group.MapPut("/{userId}", UpdateUser);
        group.MapDelete("/{userId}", DeleteUser);
    }
  
    /// Should Add validation per methods!
    public async Task<Results<Ok<List<UserVM>>, NotFound>> GetUsers(IUserRepository userRepository)
    {
        var users = await userRepository.GetUsersAsync();
        List<UserVM> result = new List<UserVM>();
        foreach (var user in users)
        {
            UserVM userVm = new  UserVM()
            {   
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                UserName = user.UserName,
                Age =  DateTime.Now.Year - user.DateOfBirth.Year,
            };
            result.Add(userVm);
        }
        return result.Any() ? TypedResults.Ok(result) : TypedResults.NotFound();;
    }
    
    public async Task<Results<Ok<UserVM>, NotFound>> GetUser(string userId, IUserRepository userRepository)
    {
        var user = await userRepository.GetUserAsync(userId);
        if (user == null)
        {
            return TypedResults.NotFound();
        }

        var userVM = new UserVM()
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            UserName = user.UserName,
            Age = DateTime.Now.Year - user.DateOfBirth.Year,
        };
        return TypedResults.Ok(userVM);
    }
    
    public async Task<Results<Created<UserVM>, ValidationProblem>> CreateUser(IUserRepository userRepository, CreateUserDto userDto)
    {
        var user = new User()
        {
            UserName = userDto.Username,
            DateOfBirth = userDto.DateOfBirth,
            FirstName = userDto.FirstName,
            LastName = userDto.LastName,
            MiddleName = userDto.MiddleName,
            Email = userDto.Email,
            PasswordHash = userDto.Password
        };
        var result = await userRepository.CreateUserAsync(user);
        UserVM userVm = new UserVM()
        {
            Id = result.Id,
            FirstName = result.FirstName,
            LastName = result.LastName,
            UserName = result.UserName,
            Age = DateTime.Now.Year - user.DateOfBirth.Year
        };
        return TypedResults.Created($"/{Prefix}/{result.Id}", userVm);
    }

    [Authorize]
    public async Task<Results<Ok<UserVM>, NotFound, ValidationProblem>> UpdateUser(string userId, UpdateUserDto userDto, IUserRepository userRepository)
    {
        var user = await userRepository.GetUserAsync(userId);
        if (user == null)
        {
            return TypedResults.NotFound();
        }
        
        if (string.IsNullOrWhiteSpace(userDto.FirstName))
        {
            return TypedResults.ValidationProblem(new Dictionary<string, string[]>
            {
                ["FirstName"] = new[] { "First name is required" }
            });
        }
        user.UserName = userDto.Username;
        user.FirstName = userDto.FirstName;
        user.LastName = userDto.LastName;
        user.MiddleName = userDto.MiddleName;
        user.Email = userDto.Email;
        user.PhoneNumber = userDto.Phone;
        user.PasswordHash =  userDto.Password;
        var result =  await userRepository.UpdateUserAsync(user);
        UserVM userVm = new UserVM()
        {
            Id = result.Id,
            FirstName = result.FirstName,
            LastName = result.LastName,
            UserName = result.UserName,
            Age = DateTime.Now.Year - user.DateOfBirth.Year
        };
        return TypedResults.Ok(userVm);
    }
       
    [Authorize(Roles = "Administrator")]
    public async Task<Results<NoContent, NotFound>> DeleteUser(string userId, IUserRepository userRepository)
    {
        var user = await userRepository.GetUserAsync(userId);
        if (user == null)
        {
            return TypedResults.NotFound();
        }
        
        await userRepository.DeleteUserAsync(user);
        return TypedResults.NoContent();
    }
}