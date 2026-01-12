using CustomerApi.Domain;
using CustomerApi.DTOs;
using CustomerApi.Interfaces;
using CustomerApi.ViewModels;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CustomerApi.Services;

public class UserService : IUserService
{
    private readonly UserManager<User> _userManager;
    private readonly ITokenService _tokenService;
    private readonly SignInManager<User> _signInManager;

    public UserService(
        UserManager<User> userManager,
        ITokenService tokenService,
        SignInManager<User> signInManager)
    {
        _userManager = userManager;
        _tokenService = tokenService;
        _signInManager = signInManager;
    }

    public async Task<IResult> RegisterAsync(RegisterDto registerDto)
    {
        var user = new User()
        {
            Email = registerDto.Email,
            UserName = registerDto.Username,
            LastName = registerDto.Lastname,
            FirstName = registerDto.Firstname,
            PasswordHash = registerDto.Password,
            DateOfBirth = registerDto.DateOfBirth
        };

        var createdUser = await _userManager.CreateAsync(user, registerDto.Password);
        if (createdUser.Succeeded)
        {
            var roleResult = await _userManager.AddToRoleAsync(user, registerDto.Role);
            if (roleResult.Succeeded)
            {
                return TypedResults.Ok($"{registerDto.Role} created successfully!");
            }
            else
            {
                return TypedResults.Problem(
                    title: "Failed to assign role",
                    statusCode: StatusCodes.Status500InternalServerError,
                    detail: string.Join(", ", roleResult.Errors.Select(e => e.Description))
                );
            }
        }
        else
        {
            return TypedResults.Problem(
                title: "User creation failed",
                statusCode: StatusCodes.Status500InternalServerError,
                detail: string.Join(", ", createdUser.Errors.Select(e => e.Description))
            );
        }
    }

    public async Task<IResult> LoginAsync(LoginDto loginDto)
    {
        var normalizedUsername = loginDto.Username.ToUpper();
        var user = await _userManager.Users.FirstOrDefaultAsync(u => u.NormalizedUserName == normalizedUsername);
        if (user == null) return TypedResults.Unauthorized();
        var result = await _signInManager.CheckPasswordSignInAsync(user, loginDto.Password, false);
        if (!result.Succeeded)
        {
            return TypedResults.Unauthorized();
        }
        return TypedResults.Ok(new LoginVM()
        {
            Username = user.UserName,
            Email = user.Email,
            Token = await _tokenService.CreateTokenAsync(user)
        });
    }
}