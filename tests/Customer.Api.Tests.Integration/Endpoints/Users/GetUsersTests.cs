using System.Net;
using System.Net.Http.Json;
using Bogus;
using CustomerApi.DTOs;
using CustomerApi.ViewModels;
using FluentAssertions;

namespace Customer.Api.Tests.Integration.Endpoints.Users;

public class GetUsersTests :  IClassFixture<CustomerApiFactory>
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

    public GetUsersTests(CustomerApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetUsers_ReturnsAllUsers_WhenUsersExist()
    {
        //Arrange
        var user = _userGenerator.Generate();
        var createdResponse = await _client.PostAsJsonAsync("/users", user);
        var createdUser = await createdResponse.Content.ReadFromJsonAsync<UserVM>();   
        
        //Act
        var response = await _client.GetAsync($"/users");
        
        //Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var usersResponse = await response.Content.ReadFromJsonAsync<List<UserVM>>(); 
        usersResponse.Should().NotBeNull();
        usersResponse.Single().Should().BeEquivalentTo(createdUser);
        
        //Cleanup
        await _client.DeleteAsync($"/users/{createdUser!.Id}");
    }

    [Fact]
    public async Task GetUsers_ReturnsEmptyResult_WhenNoUsersExist()
    {
        //Act
        var response = await _client.GetAsync("/customers");

        //Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}