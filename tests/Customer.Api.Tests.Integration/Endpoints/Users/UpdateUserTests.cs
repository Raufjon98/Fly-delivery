using System.Net;
using System.Net.Http.Json;
using Bogus;
using CustomerApi.DTOs;
using CustomerApi.ViewModels;
using FluentAssertions;

namespace Customer.Api.Tests.Integration.Endpoints.Users;

public class UpdateUserTests : IClassFixture<CustomerApiFactory>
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
    
    public UpdateUserTests(CustomerApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task UpdateUser_UpdatesUser_WhenDataIsValid()
    {
        //Arrange 
        var user = _userGenerator.Generate();
        var createdResponse = await _client.PostAsJsonAsync("/users", user);
        var createdUser = await createdResponse.Content.ReadFromJsonAsync<UserVM>();   
        user = _userGenerator.Generate();
        
        //Act
        var response = await _client.PutAsJsonAsync($"/users/{createdUser!.Id}", user);
        
        //Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var userResponse = await response.Content.ReadFromJsonAsync<UserVM>();
        userResponse.Should().NotBeNull();
        userResponse.Id.Should().NotBeEmpty();
        userResponse.Id.Should().Be(createdUser.Id);
        userResponse.UserName.Should().Be(user.Username);
        userResponse.FirstName.Should().Be(user.FirstName);
        userResponse.LastName.Should().Be(user.LastName);
    }

    [Fact]
    public async Task UpdateUser_ReturnsNotFound_WhenUserDoesNotExist()
    {
        //Arrange 
        var user = _userGenerator.Generate();
        var createdResponse = await _client.PostAsJsonAsync("/users", user);
        var createdUser = await createdResponse.Content.ReadFromJsonAsync<UserVM>();   
        
        //Act
        var response = await _client.PutAsJsonAsync($"/users/{Guid.NewGuid()}", user);
        
        //Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}