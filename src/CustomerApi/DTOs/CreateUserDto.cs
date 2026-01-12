using CustomerApi.Domain;
using Microsoft.AspNetCore.Identity;

namespace CustomerApi.DTOs;

public class CreateUserDto
{
   public string? Username { get; set; }
   public string? FirstName { get; set; } 
   public string? LastName { get; set; } 
   public string? MiddleName { get; set; }
   public string? Email { get; set; }
   public string? Password { get; set; }
   public DateOnly DateOfBirth { get; set; }
} 