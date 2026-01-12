using System.Net;
using System.Net.Http.Json;
using Bogus;
using CustomerApi.DTOs;
using CustomerApi.ViewModels;
using FluentAssertions;

namespace Customer.Api.Tests.Integration.Endpoints.Users;

public class DeleteUserTests : IClassFixture<CustomerApiFactory>
{
    private readonly HttpClient _client;
    private readonly Faker<CreateUserDto>  _userGenerator = new Faker<CreateUserDto>()
        .RuleFor(x => x.FirstName, f => f.Person.FirstName)
        .RuleFor(x => x.LastName, f => f.Person.LastName)
        .RuleFor(x => x.MiddleName, f => f.Person.LastName)
        .RuleFor(x => x.Email, f => f.Internet.Email())
        .RuleFor(x=> x.Password, f => f.Internet.Password())
        .RuleFor(x => x.DateOfBirth, f => DateOnly.FromDateTime(f.Date.Between(DateTime.Today.AddYears(-100), DateTime.Today.AddYears(-18))))
        .RuleFor(x => x.Username, f => f.Internet.UserName());
    
    public DeleteUserTests(CustomerApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task DeleteUser_ReturnsNoContent_WhenUserExists_AndUserIsAdmin()
    {
        //Arrange
        _client.DefaultRequestHeaders.Add("TestRoles", "Administrator");
        var user = _userGenerator.Generate();
        var createdResponse = await _client.PostAsJsonAsync("/users", user);
        var createdUser = await createdResponse.Content.ReadFromJsonAsync<UserVM>();   
        
        //Act
        var response = await _client.DeleteAsync($"/users/{createdUser.Id}");
        
        //Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task DeleteUser_ReturnsNotFound_WhenUserDoesNotExist_AndUserIsAdmin()
    {
        //Arrange
        _client.DefaultRequestHeaders.Add("TestRoles", "Administrator");
        
        //Act
        var response = await _client.DeleteAsync($"/users/{Guid.NewGuid()}");
        
        //Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task DeleteUser_ReturnsFobidden_WhenUserUserIsNotAdmin()
    {
        //Arrange
        _client.DefaultRequestHeaders.Add("TestRoles", "Customer");
        
        //Act
        var response = await _client.DeleteAsync($"/users/{Guid.NewGuid()}");
        
        //Assert
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task DeleteUser_ReturnsUnauthorized_WhenUserRoleDoesNotExist()
    {
        //Act
        var response = await _client.DeleteAsync($"/users/{Guid.NewGuid()}");
        
        //Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}