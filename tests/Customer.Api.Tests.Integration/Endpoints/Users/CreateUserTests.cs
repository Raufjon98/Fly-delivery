

using System.Net;
using System.Net.Http.Json;
using Bogus;
using CustomerApi.DTOs;
using CustomerApi.ViewModels;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;

namespace Customer.Api.Tests.Integration.Endpoints.Users;

public class CreateUserTests : IClassFixture<CustomerApiFactory>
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
        
    public CreateUserTests(CustomerApiFactory apiFactory)
    {
        _client = apiFactory.CreateClient();
    }

    [Fact]
    public async Task CreateUser_ReturnsCreatedUser()
    {
        //Arrange
        var user = _userGenerator.Generate();
       
        //Act
        var response = await _client.PostAsJsonAsync("/users", user);
        
        //Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var userResponse = await response.Content.ReadFromJsonAsync<UserVM>();
        userResponse.Should().NotBeNull();
        userResponse.Id.Should().NotBeEmpty();
        userResponse.UserName.Should().Be(user.Username);
        userResponse.FirstName.Should().Be(user.FirstName);
        userResponse.LastName.Should().Be(user.LastName);
        response.Headers.Location!.ToString().Should().Be($"/users/{userResponse.Id}");
    }
}