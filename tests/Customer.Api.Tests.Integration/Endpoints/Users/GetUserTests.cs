using System.Net;
using System.Net.Http.Json;
using Bogus;
using CustomerApi.DTOs;
using CustomerApi.ViewModels;
using FluentAssertions;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Customer.Api.Tests.Integration.Endpoints.Users;

public class GetUserTests : IClassFixture<CustomerApiFactory>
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

    public GetUserTests(CustomerApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Get_ReturnsUser_WhenUserExists()
    {   
        //Arrange
        var user = _userGenerator.Generate();
        var createdResponse = await _client.PostAsJsonAsync("/users", user);
        var createdUser = await createdResponse.Content.ReadFromJsonAsync<UserVM>();   
            
        //Act
        var response = await _client.GetAsync($"/users/{createdUser.Id}");
        
        //Assert
        var retrievedUser = await response.Content.ReadFromJsonAsync<UserVM>(); 
        retrievedUser.Should().BeEquivalentTo(createdUser);
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Get_ReturnsNotFound_WhenUserDoesNotExist()
    {
        //Act
        var response = await _client.GetAsync($"/users/{Guid.NewGuid() }");
        
        //Assert
       response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}